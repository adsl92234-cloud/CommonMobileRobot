using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MRMPHostSimulator
{
    /// <summary>依 mission_plan 推導的預期事件 (TRANSFER_SWAP_example.md 第 3 / 6 節)</summary>
    public class ExpectedEvent
    {
        public string Type, Material, Location, Target, ActionId, CarrierKey;
        public JToken ActionParam;

        public override string ToString()
        {
            return Type + (string.IsNullOrEmpty(Material) ? "" : " (" + Material + ")") + " @ " + Location;
        }
    }

    /// <summary>
    /// 以 Reference\TRANSFER_SWAP_example.md / ACQUIRE_DEPOSIT_example.md 為準，逐則檢查 Robot 的回應與 Report。
    /// 預期事件由下發的 mission_plan 推導，不寫死站點與載具。
    /// </summary>
    public class MissionChecker
    {
        private const string RobotBuffer = "robot_buffer";
        private static readonly Dictionary<int, string> MdStatus = new Dictionary<int, string> { { 1, "PENDING" }, { 2, "STARTED" }, { 3, "EXECUTING" }, { 5, "COMPLETED" } };
        private static readonly HashSet<string> EventKeys = new HashSet<string> { "event_type", "material_id", "carrier_id", "location_id", "message", "details" };
        private static readonly string[] DetailKeys = { "action_id", "action_param", "current_target", "robot_pos_x", "robot_pos_y", "robot_theta" };

        private static readonly Regex BufferLocation = new Regex("^robot_buffer(_\\d+)?$");

        private class PlanStep
        {
            public string Station, Material, ActionId, CarrierKey;
            public bool Acquire;
            public JToken ActionParam;
        }

        private class SwapTask
        {
            public string Material, CarrierKey, Source, Dest;
            public int? SourcePort, DestPort;
            public bool Deposited;
        }

        private readonly Dictionary<string, string> _bufferOf = new Dictionary<string, string>();
        private readonly string _missionId;
        private readonly string _robotId;
        private readonly string _expectCommandType;
        private readonly string _firstStation, _lastStation;
        private int _next;
        private int _lastStatus;
        private bool _ended;

        /// <summary>null = mission_plan 無法展開，略過事件順序檢查</summary>
        public List<ExpectedEvent> Expected { get; private set; }

        public MissionChecker(string missionId, string robotId, JArray plan)
        {
            _missionId = missionId;
            _robotId = robotId;
            _expectCommandType = "MissionByPlan";
            try
            {
                if (plan != null && plan.Count > 0 && (string)plan[0]["type"] == "action") _expectCommandType = (string)plan[0]["value"] ?? _expectCommandType;
                var steps = Expand(plan);
                if (steps == null || steps.Count == 0) return;
                _firstStation = steps[0].Station;
                _lastStation = steps[steps.Count - 1].Station;
                Expected = BuildExpected(steps);
            }
            catch { Expected = null; }
        }

        //===== mission_plan → 預期事件 =====
        private static List<PlanStep> Expand(JArray plan)
        {
            if (plan == null) return null;
            var steps = new List<PlanStep>();
            foreach (var item in plan)
            {
                string type = (string)item["type"];
                if (type == "station")
                {
                    string station = (string)item["station_id"];
                    var actions = item["action_list"] as JArray;
                    if (string.IsNullOrEmpty(station) || actions == null) return null;
                    foreach (var action in actions)
                    {
                        string id = (string)action["action_id"];
                        if (id != "STATION_ACQUIRE" && id != "STATION_DEPOSIT") return null;
                        var prm = action["parameters"] as JObject ?? new JObject();
                        string material = Material(prm);
                        if (string.IsNullOrEmpty(material)) return null;
                        steps.Add(new PlanStep { Station = station, Material = material, CarrierKey = CarrierKey(prm), ActionId = id, Acquire = id == "STATION_ACQUIRE", ActionParam = prm });
                    }
                }
                else if (type == "action" && (string)item["value"] == "TRANSFER_SWAP")
                {
                    var prm = item["parameters"] as JObject;
                    var info = prm == null ? null : prm["transfer_info"] as JArray;
                    if (info == null || info.Count < 1) return null;
                    var tasks = new List<SwapTask>();
                    foreach (var t in info)
                    {
                        var task = new SwapTask { Material = Material(t), CarrierKey = CarrierKey(t) };
                        string source = (string)t["source"], dest = (string)t["dest"];
                        if (string.IsNullOrEmpty(task.Material) || string.IsNullOrEmpty(source) || string.IsNullOrEmpty(dest)) return null;
                        task.Source = SplitLocation(source, out task.SourcePort);
                        task.Dest = SplitLocation(dest, out task.DestPort);
                        tasks.Add(task);
                    }
                    if (!ExpandSwap(tasks, prm, steps)) return null;
                }
                else return null;
            }
            return steps;
        }

        /// <summary>與 Robot 相同的展開：先放目的格空閒的載具，再取回程載具並放入騰出的目的格。</summary>
        private static bool ExpandSwap(List<SwapTask> tasks, JObject prm, List<PlanStep> steps)
        {
            string origin = tasks[0].Source;
            var forward = tasks.Where(t => t.Source == origin).ToList();
            var back = tasks.Where(t => t.Source != origin).ToList();
            if (back.Any(b => !forward.Any(f => f.Dest == b.Source))) return false;
            foreach (var f in forward) steps.Add(SwapStep(f, true, prm));
            foreach (var station in forward.Select(f => f.Dest).Distinct().ToList())
            {
                foreach (var f in forward.Where(x => !x.Deposited && x.Dest == station &&
                    !back.Any(b => b.Source == station && b.SourcePort == x.DestPort)).ToList())
                {
                    f.Deposited = true;
                    steps.Add(SwapStep(f, false, prm));
                }
                foreach (var b in back.Where(x => x.Source == station))
                {
                    steps.Add(SwapStep(b, true, prm));
                    var pair = forward.FirstOrDefault(f => !f.Deposited && f.Dest == station && f.DestPort.HasValue && f.DestPort == b.SourcePort);
                    if (pair != null) { pair.Deposited = true; steps.Add(SwapStep(pair, false, prm)); }
                }
                foreach (var f in forward.Where(x => !x.Deposited && x.Dest == station).ToList())
                {
                    f.Deposited = true;
                    steps.Add(SwapStep(f, false, prm));
                }
            }
            foreach (var b in back) steps.Add(SwapStep(b, false, prm));
            return true;
        }

        private static PlanStep SwapStep(SwapTask task, bool acquire, JObject prm)
        {
            return new PlanStep { Station = acquire ? task.Source : task.Dest, Material = task.Material, CarrierKey = task.CarrierKey, ActionId = "TRANSFER_SWAP", Acquire = acquire, ActionParam = prm };
        }

        /// <summary>location「站點_port」拆成站點與 port；無數字尾碼則 port 為 null</summary>
        private static string SplitLocation(string location, out int? port)
        {
            port = null;
            location = location.Trim();
            int index = location.LastIndexOf('_');
            int value;
            if (index > 0 && index < location.Length - 1 && int.TryParse(location.Substring(index + 1), System.Globalization.NumberStyles.None, null, out value))
            {
                port = value;
                return location.Substring(0, index);
            }
            return location;
        }

        private static string Material(JToken t)
        {
            return (string)t["material_id"] ?? (string)t["carrier_id"];
        }

        /// <summary>請求使用的載具鍵 (Robot 事件須原樣回)</summary>
        private static string CarrierKey(JToken t)
        {
            return t["material_id"] != null ? "material_id" : "carrier_id";
        }

        private static List<ExpectedEvent> BuildExpected(List<PlanStep> steps)
        {
            // TRANSFER_SWAP：INSTALLED current_target = 目前所在站；station plan：INSTALLED = 載具的下一個目的站
            bool swap = steps.Any(s => s.ActionId == "TRANSFER_SWAP");
            var list = new List<ExpectedEvent>();
            for (int i = 0; i < steps.Count; i++)
            {
                var s = steps[i];
                if (i == 0 || steps[i - 1].Station != s.Station)
                {
                    if (i > 0) list.Add(New("ROBOT_DEPARTED", null, steps[i - 1].Station, s.Station, steps[i - 1]));
                    list.Add(New("ROBOT_ARRIVED", null, s.Station, s.Station, s));
                }
                if (s.Acquire)
                {
                    string depositStation = null;
                    for (int k = i + 1; k < steps.Count && depositStation == null; k++)
                        if (!steps[k].Acquire && steps[k].Material == s.Material) depositStation = steps[k].Station;
                    list.Add(New("CARRIER_ACQUIRED", s.Material, s.Station, s.Station, s));
                    list.Add(New("CARRIER_INSTALLED", s.Material, RobotBuffer, swap ? s.Station : depositStation ?? s.Station, s));
                }
                else
                {
                    list.Add(New("CARRIER_UNINSTALLED", s.Material, RobotBuffer, s.Station, s));
                    list.Add(New("CARRIER_DEPOSITED", s.Material, s.Station, s.Station, s));
                }
            }
            // 結尾 ROBOT_DEPARTED：沒有下一個目標，current_target 為空
            var last = steps[steps.Count - 1];
            list.Add(New("ROBOT_DEPARTED", null, last.Station, string.Empty, last));
            return list;
        }

        private static ExpectedEvent New(string type, string material, string location, string target, PlanStep step)
        {
            return new ExpectedEvent { Type = type, Material = material, Location = location, Target = target, ActionId = step.ActionId, ActionParam = step.ActionParam, CarrierKey = material == null ? null : step.CarrierKey };
        }

        //===== 檢查 =====
        public void Check(TraceEntry e, HashSet<string> seenUuids)
        {
            bool missionScoped = e.Kind == EntryKind.Response || e.Kind == EntryKind.Status || e.Kind == EntryKind.Event;
            CheckUserProps(e, _robotId, missionScoped ? _missionId : null, seenUuids);
            if (e.Json == null) { e.Fail("Payload 不是合法的 JSON 物件"); return; }
            switch (e.Kind)
            {
                case EntryKind.Response: CheckResponse(e); break;
                case EntryKind.Status: CheckStatus(e); break;
                case EntryKind.Event: CheckEvent(e); break;
                case EntryKind.Location: CheckLocation(e); break;
                case EntryKind.Battery: CheckBattery(e); break;
            }
        }

        /// <summary>不屬於任何已派送 Mission 的訊息：只做與任務無關的檢查</summary>
        public static void CheckGeneric(TraceEntry e, string robotId, HashSet<string> seenUuids)
        {
            CheckUserProps(e, robotId, null, seenUuids);
            if (e.Json == null) { e.Fail("Payload 不是合法的 JSON 物件"); return; }
            if (e.Kind == EntryKind.Location) CheckLocation(e);
            else if (e.Kind == EntryKind.Battery) CheckBattery(e);
        }

        private static void CheckUserProps(TraceEntry e, string robotId, string missionId, HashSet<string> seenUuids)
        {
            long ms;
            string timestamp = e.Prop("timestamp"), uuid = e.Prop("uuid"), robot = e.Prop("robot_id"), mission = e.Prop("mission_id");
            if (timestamp == null) e.Fail("User Properties 缺少 timestamp");
            else if (!long.TryParse(timestamp, out ms)) e.Fail("User Properties timestamp 不是 Unix ms：" + timestamp);
            if (string.IsNullOrEmpty(uuid)) e.Fail("User Properties 缺少 uuid");
            else if (!seenUuids.Add(uuid)) e.Fail("User Properties uuid 重複：" + uuid);
            if (robot == null) e.Fail("User Properties 缺少 robot_id");
            else if (robot != robotId) e.Fail("User Properties robot_id 應為 " + robotId + "，實際 \"" + robot + "\"");
            if (mission == null) e.Fail("User Properties 缺少 mission_id");
            else if (missionId != null && mission != missionId) e.Fail("User Properties mission_id 應為 " + missionId + "，實際 \"" + mission + "\"");
        }

        private void CheckResponse(TraceEntry e)
        {
            var j = e.Json;
            if (Str(j["mission_id"]) != _missionId) e.Fail("mission_id 應為 " + _missionId + "，實際 \"" + Str(j["mission_id"]) + "\"");
            if (j["return_code"] == null || j["return_code"].Type != JTokenType.Integer) { e.Fail("缺少整數 return_code"); return; }
            if (j["description"] == null) e.Warn("md 範例帶 description，實際沒有");
            if ((int)j["return_code"] == 0 && Str(j["command_type"]) != _expectCommandType)
                e.Fail("command_type 應為 " + _expectCommandType + "（md 命令回應範例），實際 \"" + Str(j["command_type"]) + "\"");
        }

        private void CheckStatus(TraceEntry e)
        {
            var j = e.Json;
            int code = j["mission_status_code"] != null && j["mission_status_code"].Type == JTokenType.Integer ? (int)j["mission_status_code"] : 0;
            string message = Str(j["mission_status_message"]), name;
            if (code == 0) e.Fail("缺少整數 mission_status_code");
            if (Str(j["mission_id"]) != _missionId) e.Fail("mission_id 應為 " + _missionId + "，實際 \"" + Str(j["mission_id"]) + "\"");
            if (MdStatus.TryGetValue(code, out name) && message != name) e.Fail("mission_status_message 應為 " + name + "，實際 \"" + message + "\"");

            bool repeat = code == _lastStatus;
            if (_ended) e.Fail("任務已回報終態後又收到狀態");
            else if (repeat) e.Fail("重複回報 " + message + "（md 時間序每個狀態只回報一次）");
            else if (code < _lastStatus) e.Fail("狀態順序倒退");
            else if (MdStatus.ContainsKey(code))
                for (int k = _lastStatus + 1; k < code && k <= 3; k++) e.Fail("缺少狀態 " + MdStatus[k] + "（應在 " + message + " 之前）");

            if (!repeat && MdStatus.ContainsKey(code) && _firstStation != null)
            {
                string target = code == 5 ? _lastStation : _firstStation;
                if (Str(j["current_target"]) != target) e.Fail("current_target 應為 " + target + "，實際 \"" + Str(j["current_target"]) + "\"");
            }
            if (code == 5)
            {
                if (j["remaining_time"] == null) e.Warn("md 範例帶 remaining_time，實際沒有");
                else if (Str(j["remaining_time"]) != "0") e.Fail("COMPLETED 的 remaining_time 應為 0，實際 " + Str(j["remaining_time"]));
            }

            if (code > _lastStatus) _lastStatus = code;
            if (code >= 5 && !_ended)
            {
                _ended = true;
                if (code == 5 && Expected != null)
                    for (int k = _next; k < Expected.Count; k++) e.Fail("缺少事件：" + Expected[k]);
            }
        }

        private void CheckEvent(TraceEntry e)
        {
            var j = e.Json;
            string type = Str(j["event_type"]), location = Str(j["location_id"]);
            string material = (string)j["material_id"] ?? (string)j["carrier_id"];
            if (j["material_id"] != null && j["carrier_id"] != null) e.Warn("material_id 與 carrier_id 同時出現");
            if (_ended) e.Fail("任務已回報終態後仍收到事件");
            else if (_lastStatus < 3) e.Fail("尚未回報 EXECUTING 就收到事件（md 的事件都在 EXECUTING 之後）");
            if (string.IsNullOrEmpty(Str(j["message"]))) e.Warn("message 為空");
            foreach (var p in j.Properties())
                if (!EventKeys.Contains(p.Name)) e.Warn(p.Name + " 不在 md 範例欄位內");

            var d = j["details"] as JObject;
            if (d == null) e.Fail("缺少 details");
            else
            {
                foreach (string key in DetailKeys)
                    if (d[key] == null) e.Fail("details 缺少 " + key);
                CheckPose(e, d, "details.");
                foreach (var p in d.Properties())
                    if (Array.IndexOf(DetailKeys, p.Name) < 0) e.Warn("details." + p.Name + " 不在 md 範例欄位內");
            }

            if (Expected == null) return;
            int index = -1;
            for (int k = _next; k < Expected.Count; k++)
                if (Expected[k].Type == type && (Expected[k].Material ?? "") == (material ?? "") && LocationMatches(Expected[k].Location, location)) { index = k; break; }
            if (index < 0)
            {
                e.Fail("md 時間序無此事件（多出），" + (_next < Expected.Count ? "預期下一個為 " + Expected[_next] : "預期事件已全部收完"));
                return;
            }
            for (int k = _next; k < index; k++) e.Fail("缺少事件：" + Expected[k] + "（應在本事件之前）");
            _next = index + 1;
            if (Expected[index].Location == RobotBuffer) CheckBufferLocation(e, type, material, location);
            if (Expected[index].CarrierKey != null && j[Expected[index].CarrierKey] == null)
                e.Warn("載具欄位應原樣回 " + Expected[index].CarrierKey + "（請求使用的鍵）");
            if (d == null) return;

            var expected = Expected[index];
            if (Str(d["action_id"]) != expected.ActionId) e.Fail("details.action_id 應為 " + expected.ActionId + "，實際 \"" + Str(d["action_id"]) + "\"");
            if (!JToken.DeepEquals(d["action_param"], expected.ActionParam))
                e.Fail("details.action_param 應為下發的完整 parameters，實際 " + Short(d["action_param"]));
            if (Str(d["current_target"]) != expected.Target) e.Fail("details.current_target 應為 " + expected.Target + "，實際 \"" + Str(d["current_target"]) + "\"");
        }

        private static bool LocationMatches(string expected, string actual)
        {
            return expected == RobotBuffer ? BufferLocation.IsMatch(actual ?? "") : expected == actual;
        }

        /// <summary>車上 Buffer location_id 應為 robot_buffer_N，且同一載具 INSTALLED / UNINSTALLED 的槽位一致 (槽位順序由 Robot 決定)</summary>
        private void CheckBufferLocation(TraceEntry e, string type, string material, string location)
        {
            if (location == RobotBuffer) e.Warn("location_id 建議帶槽位，例如 robot_buffer_1");
            if (type == "CARRIER_INSTALLED") _bufferOf[material ?? ""] = location;
            else
            {
                string installed;
                if (_bufferOf.TryGetValue(material ?? "", out installed) && installed != location)
                    e.Fail("UNINSTALLED 的 location_id (" + location + ") 與 INSTALLED (" + installed + ") 不同");
            }
        }

        private static void CheckLocation(TraceEntry e)
        {
            var j = e.Json;
            foreach (string key in new[] { "robot_pos_x", "robot_pos_y", "robot_theta", "map_id" })
                if (j[key] == null) e.Fail("缺少 " + key);
            CheckPose(e, j, "");
            if (j["map_id"] != null && Str(j["map_id"]) == "") e.Warn("map_id 為空字串");
        }

        private static void CheckBattery(TraceEntry e)
        {
            var j = e.Json;
            if (!IsNumber(j["battery_percentage"])) e.Fail("缺少數值 battery_percentage");
            else if ((double)j["battery_percentage"] < 0 || (double)j["battery_percentage"] > 100) e.Fail("battery_percentage 超出 0~100");
            string status = Str(j["charging_status"]);
            if (j["charging_status"] == null) e.Fail("缺少 charging_status");
            else if (status != "DISCHARGING" && status != "CHARGING") e.Warn("charging_status=\"" + status + "\"，md 範例為 DISCHARGING（請對照 mqttSpec 4.5.3 列舉值）");
        }

        /// <summary>座標慣例 (mqttSpec 5.9.1)：theta 為 [0,360) 度</summary>
        private static void CheckPose(TraceEntry e, JObject j, string prefix)
        {
            foreach (string key in new[] { "robot_pos_x", "robot_pos_y", "robot_theta" })
                if (j[key] != null && !IsNumber(j[key])) e.Fail(prefix + key + " 不是數值");
            if (IsNumber(j["robot_theta"]))
            {
                double theta = (double)j["robot_theta"];
                if (theta < 0 || theta >= 360) e.Fail(prefix + "robot_theta 應在 [0,360) 度，實際 " + theta);
            }
        }

        private static bool IsNumber(JToken t)
        {
            return t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float);
        }

        private static string Str(JToken t)
        {
            return t == null || t.Type == JTokenType.Null ? "" : t.ToString();
        }

        private static string Short(JToken t)
        {
            string text = t == null ? "(無)" : t.ToString(Formatting.None);
            return text.Length > 100 ? text.Substring(0, 100) + "..." : text;
        }
    }
}
