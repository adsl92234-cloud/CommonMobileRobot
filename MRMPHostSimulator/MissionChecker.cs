using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MRMPHostSimulator
{
    /// <summary>依 mission_plan 推導的預期事件 (TRANSFER_SWAP_example.md 第 3 / 6 節)</summary>
    public class ExpectedEvent
    {
        public string Type, Material, Location, Target, ActionId;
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

        private class PlanStep
        {
            public string Station, Material, ActionId;
            public bool Acquire;
            public JToken ActionParam;
        }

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
                        steps.Add(new PlanStep { Station = station, Material = material, ActionId = id, Acquire = id == "STATION_ACQUIRE", ActionParam = prm });
                    }
                }
                else if (type == "action" && (string)item["value"] == "TRANSFER_SWAP")
                {
                    var prm = item["parameters"] as JObject;
                    var info = prm == null ? null : prm["transfer_info"] as JArray;
                    if (info == null || info.Count < 1 || info.Count > 2) return null;
                    foreach (var t in info)
                        if (string.IsNullOrEmpty(Material(t)) || string.IsNullOrEmpty((string)t["source"]) || string.IsNullOrEmpty((string)t["dest"])) return null;
                    // 交換：先取完再放 (md 6.1：先取第 2 筆、再放第 1 筆)
                    foreach (var t in info) steps.Add(SwapStep(t, true, prm));
                    foreach (var t in info) steps.Add(SwapStep(t, false, prm));
                }
                else return null;
            }
            return steps;
        }

        private static PlanStep SwapStep(JToken task, bool acquire, JObject prm)
        {
            return new PlanStep { Station = (string)task[acquire ? "source" : "dest"], Material = Material(task), ActionId = "TRANSFER_SWAP", Acquire = acquire, ActionParam = prm };
        }

        private static string Material(JToken t)
        {
            return (string)t["material_id"] ?? (string)t["carrier_id"];
        }

        private static List<ExpectedEvent> BuildExpected(List<PlanStep> steps)
        {
            var list = new List<ExpectedEvent>();
            for (int i = 0; i < steps.Count; i++)
            {
                var s = steps[i];
                if (i == 0 || steps[i - 1].Station != s.Station)
                {
                    if (i > 0) list.Add(New("ROBOT_DEPARTED", null, steps[i - 1].Station, s.Station, steps[i - 1]));
                    list.Add(New("ROBOT_ARRIVED", null, s.Station, s.Station, s));
                }
                string nextStation = s.Station;
                for (int k = i + 1; k < steps.Count; k++)
                    if (steps[k].Station != s.Station) { nextStation = steps[k].Station; break; }
                if (s.Acquire)
                {
                    list.Add(New("CARRIER_ACQUIRED", s.Material, s.Station, s.Station, s));
                    list.Add(New("CARRIER_INSTALLED", s.Material, RobotBuffer, nextStation, s));
                }
                else
                {
                    list.Add(New("CARRIER_UNINSTALLED", s.Material, RobotBuffer, s.Station, s));
                    list.Add(New("CARRIER_DEPOSITED", s.Material, s.Station, nextStation, s));
                }
            }
            return list;
        }

        private static ExpectedEvent New(string type, string material, string location, string target, PlanStep step)
        {
            return new ExpectedEvent { Type = type, Material = material, Location = location, Target = target, ActionId = step.ActionId, ActionParam = step.ActionParam };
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
            if (code == 3 || code == 5)
            {
                if (j["remaining_time"] == null) e.Warn("md 範例帶 remaining_time，實際沒有");
                else if (code == 5 && Str(j["remaining_time"]) != "0") e.Fail("COMPLETED 的 remaining_time 應為 0，實際 " + Str(j["remaining_time"]));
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
            if (j["material_id"] == null && j["carrier_id"] != null) e.Fail("載具欄位為 carrier_id，應為 material_id");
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
                if (Expected[k].Type == type && (Expected[k].Material ?? "") == (material ?? "") && Expected[k].Location == location) { index = k; break; }
            if (index < 0)
            {
                e.Fail("md 時間序無此事件（多出），" + (_next < Expected.Count ? "預期下一個為 " + Expected[_next] : "預期事件已全部收完"));
                return;
            }
            for (int k = _next; k < index; k++) e.Fail("缺少事件：" + Expected[k] + "（應在本事件之前）");
            _next = index + 1;
            if (d == null) return;

            var expected = Expected[index];
            if (Str(d["action_id"]) != expected.ActionId) e.Fail("details.action_id 應為 " + expected.ActionId + "，實際 \"" + Str(d["action_id"]) + "\"");
            if (!JToken.DeepEquals(d["action_param"], expected.ActionParam))
                e.Fail("details.action_param 應為下發的完整 parameters，實際 " + Short(d["action_param"]));
            if (Str(d["current_target"]) != expected.Target) e.Fail("details.current_target 應為 " + expected.Target + "，實際 \"" + Str(d["current_target"]) + "\"");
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
            if (j["time_to_empty_min"] == null) e.Warn("md 範例帶 time_to_empty_min，實際沒有");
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
