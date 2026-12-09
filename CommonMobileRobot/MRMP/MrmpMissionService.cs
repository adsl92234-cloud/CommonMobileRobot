using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AML
{
    /// <summary>
    /// MRMP MissionByPlan 處理：驗證、展開成 mr_step、寫入 SQL、回覆 Host。
    /// 支援 type:"station" (STATION_ACQUIRE / STATION_DEPOSIT)；同站 swap 以 action_list 順序表達。
    /// </summary>
    public class MrmpMissionService
    {
        // return_code (mqttSpec.md 缺失，以下為暫定值)
        public const int RcOk = 0;
        public const int RcBadRequest = 400;
        public const int RcStationNotFound = 404;
        public const int RcDuplicate = 409;
        public const int RcCapacity = 422;

        private readonly MrmpClient _client;
        public int MaxCarrier = DefaultMaxCarrierValue;
        private const int DefaultMaxCarrierValue = 4;

        public static int DefaultMaxCarrier()
        {
            int parsedValue;
            return int.TryParse(XML.Read("Setting/MRMP/MaxCarrier", DefaultMaxCarrierValue.ToString()), out parsedValue) && parsedValue > 0 ? parsedValue : DefaultMaxCarrierValue;
        }

        public event Action<string> Log;
        public event Action<MrMission> MissionAccepted;

        public MrmpMissionService(MrmpClient client)
        {
            _client = client;
            MaxCarrier = DefaultMaxCarrier();
        }

        /// <summary>註冊至 MrmpClient (remote_command/mission)</summary>
        public void Register()
        {
            _client.RegisterHandler("mission", Handle);
        }

        //===== 指令處理 =====
        public MrmpReply Handle(MqttMessageInfo msg, JObject body)
        {
            string cmd = (string)body["command_type"] ?? string.Empty;
            string missionId = (string)body["mission_id"] ?? string.Empty;

            if (cmd != MrmpAction.CommandMissionByPlan)
                return MrmpReply.Fail(missionId, cmd, RcBadRequest, "Unsupported command_type: " + cmd);
            if (string.IsNullOrEmpty(missionId))
                return MrmpReply.Fail(missionId, cmd, RcBadRequest, "mission_id is required.");

            var plan = body["mission_plan"] as JArray;
            if (plan == null || plan.Count == 0)
                return MrmpReply.Fail(missionId, cmd, RcBadRequest, "mission_plan is empty.");

            // 回覆 command_type：plan 第一項為 action 時回其 value (例如 TRANSFER_SWAP)，其余回 MissionByPlan
            string replyCmd = ReplyCommandType(plan, cmd);

            try
            {
                if (MrmpDb.MissionExists(missionId))
                    return MrmpReply.Fail(missionId, replyCmd, RcDuplicate, "Duplicate mission_id.");

                string error;
                int code;
                var steps = Expand(plan, missionId, out error);
                if (steps == null) return MrmpReply.Fail(missionId, replyCmd, RcBadRequest, error);

                if (!ValidateStations(steps, out error, out code)) return MrmpReply.Fail(missionId, replyCmd, code, error);
                if (!ValidateCapacity(steps, MaxCarrier, out error)) return MrmpReply.Fail(missionId, replyCmd, RcCapacity, error);
                if (!ValidateSlots(steps, out error)) return MrmpReply.Fail(missionId, replyCmd, RcBadRequest, error);
                if (!ValidatePorts(steps, out error)) return MrmpReply.Fail(missionId, replyCmd, RcBadRequest, error);

                int priority;
                if (!TryGetPriority(body, msg, out priority)) return MrmpReply.Fail(missionId, replyCmd, RcBadRequest, "priority must be an integer.");

                string jobId = msg.UserProperties != null && msg.UserProperties.ContainsKey("job_id") ? msg.UserProperties["job_id"] : string.Empty;
                var mission = new MrMission
                {
                    MissionId = missionId,
                    JobId = jobId,
                    CommandType = cmd,
                    State = MissionState.Pending,
                    Priority = priority,
                    PlanJson = plan.ToString(Formatting.None),
                    Steps = steps
                };
                MrmpDb.InsertMission(mission);
                WriteLog("Mission 受理 " + missionId + "，共 " + steps.Count + " 步");

                var reply = MrmpReply.Ok(missionId, replyCmd, "Mission accepted and queued for execution.");
                // 順序：回覆 → PENDING → 啟動任務
                reply.AfterSent = async () =>
                {
                    await _client.ReportMissionStatusAsync(mission.MissionId, MissionState.Pending, steps[0].StationId);
                    MissionAccepted?.Invoke(mission);
                };
                return reply;
            }
            catch (Exception ex)
            {
                WriteLog("Mission 處理失敗 " + missionId + ": " + ex.Message);
                return MrmpReply.Fail(missionId, replyCmd, 500, "Internal error: " + ex.Message);
            }
        }

        private static string ReplyCommandType(JArray plan, string defaultType)
        {
            var first = plan[0];
            string value = (string)first["value"];
            return (string)first["type"] == "action" && !string.IsNullOrEmpty(value) ? value : defaultType;
        }

        //===== 展開 =====
        public static List<MrStep> Expand(JArray plan, string missionId, out string error)
        {
            error = null;
            var steps = new List<MrStep>();
            try
            {
                foreach (var item in plan)
                {
                    string type = (string)item["type"];
                    if (type == "station")
                    {
                        string stationId = (string)item["station_id"];
                        var actions = item["action_list"] as JArray;
                        if (string.IsNullOrEmpty(stationId) || actions == null || actions.Count == 0)
                        { error = "station step requires station_id and action_list."; return null; }

                        foreach (var actionItem in actions)
                        {
                            string actionId = (string)actionItem["action_id"];
                            var prm = actionItem["parameters"] as JObject ?? new JObject();
                            string carrier = (string)prm["material_id"] ?? (string)prm["carrier_id"];
                            if (string.IsNullOrEmpty(carrier)) { error = "material_id or carrier_id is required for " + actionId; return null; }
                            StepAction act;
                            if (actionId == MrmpAction.StationAcquire) act = StepAction.Acquire;
                            else if (actionId == MrmpAction.StationDeposit) act = StepAction.Deposit;
                            else { error = "Unsupported action_id: " + actionId; return null; }
                            int? port;
                            if (!TryPort(prm["port"] ?? prm["station_slot"], out port)) { error = "port must be an integer for " + actionId; return null; }
                            var stationStep = NewStep(missionId, stationId, act, carrier, actionId, prm);
                            stationStep.SourceToolPort = port;
                            stationStep.TargetToolPort = port;
                            stationStep.FeederId = (string)prm["feeder_id"];
                            steps.Add(stationStep);
                        }
                    }
                    else if (type == "action" && (string)item["value"] == MrmpAction.TransferSwap)
                    {
                        if (!ExpandTransferSwap(item, missionId, steps, out error)) return null;
                    }
                    else
                    {
                        error = "Unsupported plan type: " + type;
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Invalid mission_plan: " + ex.Message;
                return null;
            }

            if (steps.Count == 0) { error = "No executable step."; return null; }
            for (int i = 0; i < steps.Count; i++) steps[i].Seq = i + 1;
            return steps;
        }

        private class SwapTask
        {
            public string Material, FeederId, Source, Dest;
            public int? SourcePort, DestPort;
            public bool Deposited;
        }

        /// <summary>
        /// TRANSFER_SWAP 展開 (transfer_info 1~MR Buffer 格數 筆)。起點 A = transfer_info[0].source：
        /// A 依序取所有 source=A 的載具；到中途站 B 後，每筆 source=B 的載具先取，再放 dest port 等於其 source port 的載具 (同 port 配對先取後放)，
        /// 配不到的在 B 最後放；最後回到各 dest 放 source=B 的載具。與舊版 1~2 筆的展開順序相容。
        /// source / dest 採 location 格式「站點_port」(例如 LOHBM1_2)；無 _port 尾碼時視為只有站點、不指定 port。
        /// </summary>
        private static bool ExpandTransferSwap(JToken item, string missionId, List<MrStep> steps, out string error)
        {
            error = null;
            var prm = item["parameters"] as JObject;
            var info = prm?["transfer_info"] as JArray;
            int maxInfo = MobileRobot.MR_Buffer.SlotCount;
            if (info == null || info.Count < 1 || info.Count > maxInfo) { error = "TRANSFER_SWAP requires 1~" + maxInfo + " transfer_info."; return false; }

            var tasks = new List<SwapTask>();
            foreach (var token in info)
            {
                var json = token as JObject;
                if (json == null) { error = "Invalid transfer_info."; return false; }
                var task = new SwapTask
                {
                    Material = (string)json["material_id"] ?? (string)json["carrier_id"],
                    FeederId = (string)json["feeder_id"]
                };
                string source = (string)json["source"], dest = (string)json["dest"];
                if (string.IsNullOrEmpty(task.Material) || string.IsNullOrEmpty(source) || string.IsNullOrEmpty(dest))
                { error = "transfer_info requires material_id (or carrier_id), source and dest."; return false; }
                task.Source = SplitLocation(source, out task.SourcePort);
                task.Dest = SplitLocation(dest, out task.DestPort);
                tasks.Add(task);
            }

            string origin = tasks[0].Source;
            var forward = tasks.Where(t => t.Source == origin).ToList();
            var back = tasks.Where(t => t.Source != origin).ToList();
            foreach (var b in back)
            {
                if (!forward.Any(f => f.Dest == b.Source))
                { error = "transfer_info source of " + b.Material + " (" + b.Source + ") must equal the first source or the dest of a transfer from the first source."; return false; }
            }

            foreach (var f in forward) steps.Add(NewSwapStep(missionId, f, StepAction.Acquire, prm));
            foreach (var station in forward.Select(f => f.Dest).Distinct().ToList())
            {
                foreach (var b in back.Where(x => x.Source == station))
                {
                    steps.Add(NewSwapStep(missionId, b, StepAction.Acquire, prm));
                    var pair = forward.FirstOrDefault(f => !f.Deposited && f.Dest == station && f.DestPort.HasValue && f.DestPort == b.SourcePort);
                    if (pair != null)
                    {
                        pair.Deposited = true;
                        steps.Add(NewSwapStep(missionId, pair, StepAction.Deposit, prm));
                    }
                }
                foreach (var f in forward.Where(x => !x.Deposited && x.Dest == station).ToList())
                {
                    f.Deposited = true;
                    steps.Add(NewSwapStep(missionId, f, StepAction.Deposit, prm));
                }
            }
            foreach (var b in back) steps.Add(NewSwapStep(missionId, b, StepAction.Deposit, prm));
            return true;
        }

        private static MrStep NewSwapStep(string missionId, SwapTask task, StepAction act, JObject prm)
        {
            var step = NewStep(missionId, act == StepAction.Acquire ? task.Source : task.Dest, act, task.Material, MrmpAction.TransferSwap, prm);
            step.SourceToolPort = task.SourcePort;
            step.TargetToolPort = task.DestPort;
            step.FeederId = task.FeederId;
            return step;
        }

        /// <summary>location「站點_port」拆成站點與 port (取最後一個底線且尾碼全為數字)；無尾碼則 port 為 null</summary>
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

        /// <summary>port 欄位 (數字或數字字串) 轉整數；未提供/空字串為 null，無法轉成整數回傳 false</summary>
        private static bool TryPort(JToken token, out int? port)
        {
            port = null;
            if (token == null || token.Type == JTokenType.Null) return true;
            string text = token.ToString().Trim();
            if (text.Length == 0) return true;
            int value;
            if (!int.TryParse(text, out value)) return false;
            port = value;
            return true;
        }

        /// <summary>事件回報要原樣使用請求的載具鍵 (carrier_id / material_id)，由 action_param 判斷，預設 material_id</summary>
        public static string CarrierKeyOf(MrStep step)
        {
            try
            {
                var prm = JObject.Parse(string.IsNullOrEmpty(step.ActionParamJson) ? "{}" : step.ActionParamJson);
                var candidates = new List<JToken> { prm };
                var info = prm["transfer_info"] as JArray;
                if (info != null) candidates.AddRange(info);
                foreach (var candidate in candidates)
                {
                    if ((string)candidate["material_id"] == step.CarrierId) return "material_id";
                    if ((string)candidate["carrier_id"] == step.CarrierId) return "carrier_id";
                }
            }
            catch { }
            return "material_id";
        }

        private static MrStep NewStep(string missionId, string stationId, StepAction act, string carrier, string mrmpAction, JObject prm)
        {
            return new MrStep
            {
                MissionId = missionId,
                StationId = stationId,
                Action = act,
                CarrierId = carrier,
                MrmpActionId = mrmpAction,
                ActionParamJson = prm == null ? "{}" : prm.ToString(Formatting.None)
            };
        }

        //===== 驗證 =====
        public static bool ValidateStations(List<MrStep> steps, out string error, out int code)
        {
            error = null; code = RcOk;
            foreach (var id in steps.Select(step => step.StationId).Distinct())
            {
                var station = MrmpDb.GetStation(id);
                if (station == null)
                {
                    error = "Unknown station_id: " + id;
                    code = RcStationNotFound;
                    return false;
                }
                if (!station.Enable)
                {
                    error = "station_id " + id + " is disabled.";
                    code = RcBadRequest;
                    return false;
                }
                if (!station.IsWorkStation)
                {
                    error = "station_id " + id + " is " + station.Type + ", only " + MrStationType.WorkStation + " supports acquire/deposit.";
                    code = RcBadRequest;
                    return false;
                }
            }
            return true;
        }

        /// <summary>模擬 robot buffer：取 +1、放 -1，不可超過 MaxCarrier，放的 carrier 必須在車上，結束時需為空</summary>
        public static bool ValidateCapacity(List<MrStep> steps, int maxCarrier, out string error)
        {
            error = null;
            var held = new HashSet<string>();
            foreach (var step in steps)
            {
                if (step.Action == StepAction.Acquire)
                {
                    if (!held.Add(step.CarrierId)) { error = "Carrier already on robot: " + step.CarrierId; return false; }
                    if (held.Count > maxCarrier) { error = "Robot buffer capacity exceeded (" + maxCarrier + ") at step " + step.Seq; return false; }
                }
                else
                {
                    if (!held.Remove(step.CarrierId)) { error = "Carrier not on robot at deposit: " + step.CarrierId; return false; }
                }
            }
            if (held.Count > 0) { error = "Carrier still on robot at end: " + string.Join(",", held); return false; }
            return true;
        }

        public const int StationSlotMax = 50;

        /// <summary>priority：先讀 body，其次 User Properties，皆無為 0</summary>
        private static bool TryGetPriority(JObject body, MqttMessageInfo msg, out int priority)
        {
            priority = 0;
            JToken token = body["priority"];
            if (token != null && token.Type != JTokenType.Null)
                return token.Type == JTokenType.Integer && int.TryParse(token.ToString(), out priority);
            if (msg.UserProperties != null && msg.UserProperties.ContainsKey("priority"))
                return int.TryParse(msg.UserProperties["priority"], out priority);
            return true;
        }

        /// <summary>port / station_slot (1~StationSlotMax)、buffer_slot (1~MR 實體 Buffer 數) 若有指定須在範圍內</summary>
        public static bool ValidateSlots(List<MrStep> steps, out string error)
        {
            error = null;
            int maxBuffer = MobileRobot.MR_Buffer.SlotCount;
            foreach (var step in steps)
            {
                int? port = step.StationPort;
                if (port.HasValue && (port.Value < 1 || port.Value > StationSlotMax)) { error = "port out of range (1~" + StationSlotMax + ") at step " + step.Seq; return false; }
                JObject prm;
                try { prm = JObject.Parse(string.IsNullOrEmpty(step.ActionParamJson) ? "{}" : step.ActionParamJson); }
                catch { continue; }
                if (!CheckSlot(prm["buffer_slot"], maxBuffer)) { error = "buffer_slot out of range (1~" + maxBuffer + ") at step " + step.Seq; return false; }
            }
            return true;
        }

        /// <summary>同一任務內同站同 port：已放入後不可再放、已取空後不可再取 (未提供 port 的步驟不檢查)</summary>
        public static bool ValidatePorts(List<MrStep> steps, out string error)
        {
            error = null;
            var portHasCarrier = new Dictionary<string, bool>();
            foreach (var step in steps)
            {
                int? port = step.StationPort;
                if (!port.HasValue) continue;
                string key = step.StationId + " port " + port.Value;
                bool hasCarrier;
                bool known = portHasCarrier.TryGetValue(key, out hasCarrier);
                if (step.Action == StepAction.Acquire)
                {
                    if (known && !hasCarrier) { error = "Nothing to acquire at " + key + " (already emptied) at step " + step.Seq; return false; }
                    portHasCarrier[key] = false;
                }
                else
                {
                    if (known && hasCarrier) { error = "Cannot deposit to " + key + " (already occupied) at step " + step.Seq; return false; }
                    portHasCarrier[key] = true;
                }
            }
            return true;
        }

        private static bool CheckSlot(JToken token, int max)
        {
            if (token == null || token.Type == JTokenType.Null) return true;
            int value;
            return int.TryParse(token.ToString(), out value) && value >= 1 && value <= max;
        }

        private void WriteLog(string msg)
        {
            Log?.Invoke(msg);
        }
    }
}
