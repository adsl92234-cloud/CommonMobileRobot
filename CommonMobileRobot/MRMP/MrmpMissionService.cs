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
        public int MaxCarrier = 2;

        public static int DefaultMaxCarrier()
        {
            int parsedValue;
            return int.TryParse(XML.Read("Setting/MRMP/MaxCarrier", "2"), out parsedValue) && parsedValue > 0 ? parsedValue : 2;
        }

        public event Action<string> Log;
        public event Action<MrMission> MissionAccepted;

        public MrmpMissionService(MrmpClient client)
        {
            _client = client;
            int parsedValue;
            if (int.TryParse(XML.Read("Setting/MRMP/MaxCarrier", "2"), out parsedValue) && parsedValue > 0) MaxCarrier = parsedValue;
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

            try
            {
                if (MrmpDb.MissionExists(missionId))
                    return MrmpReply.Fail(missionId, cmd, RcDuplicate, "Duplicate mission_id.");

                string error;
                int code;
                var steps = Expand(plan, missionId, out error);
                if (steps == null) return MrmpReply.Fail(missionId, cmd, RcBadRequest, error);

                if (!ValidateStations(steps, out error, out code)) return MrmpReply.Fail(missionId, cmd, code, error);
                if (!ValidateCapacity(steps, MaxCarrier, out error)) return MrmpReply.Fail(missionId, cmd, RcCapacity, error);
                if (!ValidateSlots(steps, out error)) return MrmpReply.Fail(missionId, cmd, RcBadRequest, error);

                int priority;
                if (!TryGetPriority(body, msg, out priority)) return MrmpReply.Fail(missionId, cmd, RcBadRequest, "priority must be an integer.");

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
                MissionAccepted?.Invoke(mission);

                Task.Run(async () =>
                {
                    await Task.Delay(300);
                    await _client.ReportMissionStatusAsync(mission.MissionId, MissionState.Pending, steps[0].StationId);
                });

                return MrmpReply.Ok(missionId, cmd, "Mission accepted and queued for execution.");
            }
            catch (Exception ex)
            {
                WriteLog("Mission 處理失敗 " + missionId + ": " + ex.Message);
                return MrmpReply.Fail(missionId, cmd, 500, "Internal error: " + ex.Message);
            }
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
                            string carrier = (string)prm["material_id"] ?? (string)prm["carrier_id"];                            if (string.IsNullOrEmpty(carrier)) { error = "material_id is required for " + actionId; return null; }
                            StepAction act;
                            if (actionId == MrmpAction.StationAcquire) act = StepAction.Acquire;
                            else if (actionId == MrmpAction.StationDeposit) act = StepAction.Deposit;
                            else { error = "Unsupported action_id: " + actionId; return null; }
                            steps.Add(NewStep(missionId, stationId, act, carrier, actionId, prm));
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

        /// <summary>
        /// TRANSFER_SWAP 展開。transfer_info 1 筆：A 取 t1、B 放 t1。2 筆 (t2.source == t1.dest)：A 取 t1、B 取 t2、B 放 t1、A 放 t2。
        /// </summary>
        private static bool ExpandTransferSwap(JToken item, string missionId, List<MrStep> steps, out string error)
        {
            error = null;
            var prm = item["parameters"] as JObject;
            var info = prm?["transfer_info"] as JArray;
            if (info == null || info.Count < 1 || info.Count > 2) { error = "TRANSFER_SWAP requires 1~2 transfer_info."; return false; }

            var tasks = new List<JObject>();
            foreach (var token in info)
            {
                var task = token as JObject;
                if (task == null) { error = "Invalid transfer_info."; return false; }
                string material = (string)task["material_id"] ?? (string)task["carrier_id"];
                if (string.IsNullOrEmpty(material) || string.IsNullOrEmpty((string)task["source"]) || string.IsNullOrEmpty((string)task["dest"]))
                { error = "transfer_info requires material_id, source and dest."; return false; }
                tasks.Add(task);
            }
            var t1 = tasks[0];
            if (tasks.Count == 2 && (string)tasks[1]["source"] == (string)t1["source"] && (string)tasks[1]["dest"] == (string)t1["dest"])
            {
                // 同源同目的：A 取 t1、A 取 t2、B 放 t1、B 放 t2
                steps.Add(NewSwapStep(missionId, t1, StepAction.Acquire, prm));
                steps.Add(NewSwapStep(missionId, tasks[1], StepAction.Acquire, prm));
                steps.Add(NewSwapStep(missionId, t1, StepAction.Deposit, prm));
                steps.Add(NewSwapStep(missionId, tasks[1], StepAction.Deposit, prm));
                return true;
            }
            if (tasks.Count == 2 && (string)tasks[1]["source"] != (string)t1["dest"])
            { error = "transfer_info[1].source must equal transfer_info[0].dest, or both transfers share the same source and dest."; return false; }
            steps.Add(NewSwapStep(missionId, t1, StepAction.Acquire, prm));
            if (tasks.Count == 2) steps.Add(NewSwapStep(missionId, tasks[1], StepAction.Acquire, prm));
            steps.Add(NewSwapStep(missionId, t1, StepAction.Deposit, prm));
            if (tasks.Count == 2) steps.Add(NewSwapStep(missionId, tasks[1], StepAction.Deposit, prm));
            return true;
        }

        private static MrStep NewSwapStep(string missionId, JObject task, StepAction act, JObject prm)
        {
            bool acquire = act == StepAction.Acquire;
            string material = (string)task["material_id"] ?? (string)task["carrier_id"];
            var step = NewStep(missionId, (string)task[acquire ? "source" : "dest"], act, material, MrmpAction.TransferSwap, prm);
            step.SourceToolPort = ToolPort(task["source_tool_port"]);
            step.TargetToolPort = ToolPort(task["target_tool_port"]);
            return step;
        }

        private static int? ToolPort(JToken token)
        {
            int value;
            return token != null && token.Type != JTokenType.Null && int.TryParse(token.ToString(), out value) ? value : (int?)null;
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

        /// <summary>station_slot (1~StationSlotMax)、buffer_slot (1~MR 實體 Buffer 數) 若有指定須在範圍內</summary>
        public static bool ValidateSlots(List<MrStep> steps, out string error)
        {
            error = null;
            int maxBuffer = MobileRobot.MR_Buffer.SlotCount;
            foreach (var step in steps)
            {
                JObject prm;
                try { prm = JObject.Parse(string.IsNullOrEmpty(step.ActionParamJson) ? "{}" : step.ActionParamJson); }
                catch { continue; }
                if (!CheckSlot(prm["station_slot"], StationSlotMax)) { error = "station_slot out of range (1~" + StationSlotMax + ") at step " + step.Seq; return false; }
                if (!CheckSlot(prm["buffer_slot"], maxBuffer)) { error = "buffer_slot out of range (1~" + maxBuffer + ") at step " + step.Seq; return false; }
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
