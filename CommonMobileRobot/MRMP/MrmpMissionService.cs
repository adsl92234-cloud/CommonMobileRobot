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
    /// 支援 type:"station" (STATION_ACQUIRE / STATION_DEPOSIT) 與 type:"action" (TRANSFER_SWAP)。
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
            int v;
            return int.TryParse(XML.Read("Setting/MRMP/MaxCarrier", "2"), out v) && v > 0 ? v : 2;
        }

        public event Action<string> Log;
        public event Action<MrMission> MissionAccepted;

        public MrmpMissionService(MrmpClient client)
        {
            _client = client;
            int v;
            if (int.TryParse(XML.Read("Setting/MRMP/MaxCarrier", "2"), out v) && v > 0) MaxCarrier = v;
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

                string jobId = msg.UserProperties != null && msg.UserProperties.ContainsKey("job_id") ? msg.UserProperties["job_id"] : string.Empty;
                var m = new MrMission
                {
                    MissionId = missionId,
                    JobId = jobId,
                    CommandType = cmd,
                    State = MissionState.Pending,
                    CurrentTarget = steps[0].StationId,
                    PlanJson = plan.ToString(Formatting.None),
                    Steps = steps
                };
                MrmpDb.InsertMission(m);
                WriteLog("Mission 受理 " + missionId + "，共 " + steps.Count + " 步");
                MissionAccepted?.Invoke(m);

                Task.Run(async () =>
                {
                    await Task.Delay(300);
                    await _client.ReportMissionStatusAsync(m.MissionId, MissionState.Pending, m.CurrentTarget);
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

                        foreach (var a in actions)
                        {
                            string actionId = (string)a["action_id"];
                            var prm = a["parameters"] as JObject ?? new JObject();
                            string carrier = (string)prm["carrier_id"];
                            if (string.IsNullOrEmpty(carrier)) { error = "carrier_id is required for " + actionId; return null; }
                            StepAction act;
                            if (actionId == MrmpAction.StationAcquire) act = StepAction.Acquire;
                            else if (actionId == MrmpAction.StationDeposit) act = StepAction.Deposit;
                            else { error = "Unsupported action_id: " + actionId; return null; }
                            steps.Add(NewStep(missionId, stationId, act, carrier, actionId, prm));
                        }
                    }
                    else if (type == "action")
                    {
                        string value = (string)item["value"];
                        if (value != MrmpAction.TransferSwap) { error = "Unsupported action: " + value; return null; }
                        var prm = item["parameters"] as JObject;
                        if (!ExpandSwap(prm, missionId, steps, out error)) return null;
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
        /// TRANSFER_SWAP 展開：站點依首次出現順序排列；同站先取(ACQUIRE)再放(DEPOSIT)。
        /// 例：A→B(0001)、B→C(0002) => A取0001 / B取0002、放0001 / C放0002
        /// </summary>
        private static bool ExpandSwap(JObject prm, string missionId, List<MrStep> steps, out string error)
        {
            error = null;
            var info = prm == null ? null : prm["transfer_info"] as JArray;
            if (info == null || info.Count == 0) { error = "transfer_info is required."; return false; }

            var order = new List<string>();
            var acquires = new Dictionary<string, List<string>>();
            var deposits = new Dictionary<string, List<string>>();
            Action<string> touch = s =>
            {
                if (!order.Contains(s)) { order.Add(s); acquires[s] = new List<string>(); deposits[s] = new List<string>(); }
            };

            var list = new List<Tuple<string, string, string>>();
            foreach (var t in info)
            {
                string carrier = (string)t["carrier_id"], src = (string)t["source"], dst = (string)t["dest"];
                if (string.IsNullOrEmpty(carrier) || string.IsNullOrEmpty(src) || string.IsNullOrEmpty(dst))
                { error = "transfer_info requires carrier_id, source, dest."; return false; }
                if (src == dst) { error = "source and dest are identical for " + carrier; return false; }
                touch(src); touch(dst);
                acquires[src].Add(carrier);
                deposits[dst].Add(carrier);
                list.Add(Tuple.Create(carrier, src, dst));
            }
            foreach (var t in list)
                if (order.IndexOf(t.Item2) > order.IndexOf(t.Item3))
                { error = "Cannot order stops: " + t.Item1 + " is deposited before it is acquired."; return false; }

            foreach (var s in order)
            {
                foreach (var c in acquires[s]) steps.Add(NewStep(missionId, s, StepAction.Acquire, c, MrmpAction.TransferSwap, prm));
                foreach (var c in deposits[s]) steps.Add(NewStep(missionId, s, StepAction.Deposit, c, MrmpAction.TransferSwap, prm));
            }
            return true;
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
            foreach (var id in steps.Select(s => s.StationId).Distinct())
            {
                if (MrmpDb.GetStation(id) == null)
                {
                    error = "Unknown station_id: " + id;
                    code = RcStationNotFound;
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
            foreach (var s in steps)
            {
                if (s.Action == StepAction.Acquire)
                {
                    if (!held.Add(s.CarrierId)) { error = "Carrier already on robot: " + s.CarrierId; return false; }
                    if (held.Count > maxCarrier) { error = "Robot buffer capacity exceeded (" + maxCarrier + ") at step " + s.Seq; return false; }
                }
                else
                {
                    if (!held.Remove(s.CarrierId)) { error = "Carrier not on robot at deposit: " + s.CarrierId; return false; }
                }
            }
            if (held.Count > 0) { error = "Carrier still on robot at end: " + string.Join(",", held); return false; }
            return true;
        }

        private void WriteLog(string msg)
        {
            Log?.Invoke(msg);
        }
    }
}
