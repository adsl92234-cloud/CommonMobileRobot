using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace MRMPHostSimulator
{
    /// <summary>
    /// 依 Scenarios\*.json 腳本依序派送，比對 return_code 與終態，輸出 PASS / FAIL。
    /// 視窗的「批次執行」與命令列模式共用。
    /// </summary>
    public static class ScenarioRunner
    {
        public class Result
        {
            public int Pass, Fail, Total;
        }

        public static string Str(JToken t, string defaultValue)
        {
            return t == null || t.Type == JTokenType.Null ? defaultValue : (string)t;
        }

        public static JObject BuildBody(string missionId, JToken mission)
        {
            var body = new JObject
            {
                ["command_type"] = "MissionByPlan",
                ["mission_id"] = missionId,
                ["mission_plan"] = mission["mission_plan"] != null ? mission["mission_plan"].DeepClone() : new JArray()
            };
            if (mission["priority"] != null) body["priority"] = mission["priority"];
            return body;
        }

        public static async Task<Result> RunAsync(HostSession session, JObject scenario, Action<string> log, CancellationToken cancel)
        {
            var result = new Result();
            string stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            foreach (JObject m in (JArray)scenario["missions"] ?? new JArray())
            {
                cancel.ThrowIfCancellationRequested();
                int index = ++result.Total;
                string name = Str(m["name"], "mission" + index);
                string missionId = Str(m["mission_id"], name + "_{ts}").Replace("{ts}", stamp + "_" + index);
                string jobId = Str(m["job_id"], "JOB_" + missionId);
                int expectCode = Describe.Int(m["expect_return_code"], 0);
                int expectStatus = Describe.Int(m["expect_status"], HostSession.StatusCompleted);
                int timeoutSec = Describe.Int(m["timeout_sec"], 300);
                int delaySec = Describe.Int(m["delay_after_sec"], 0);

                if (m["repeat_mission_id"] != null && (bool)m["repeat_mission_id"])
                {
                    log("[" + index + "] 先派送一次 (重複 mission_id 測試) " + missionId);
                    var first = await session.DispatchAsync(BuildBody(missionId, m), jobId);
                    await WaitAsync(first.Reply.Task, 10000, cancel);
                }

                log("[" + index + "] 派送 " + name + " (" + missionId + ")");
                var trace = await session.DispatchAsync(BuildBody(missionId, m), jobId);

                string reason = null;
                if (!await WaitAsync(trace.Reply.Task, 10000, cancel)) reason = "10 秒內未收到回覆";
                else
                {
                    int code = Describe.Int(trace.Reply.Task.Result["return_code"], -1);
                    if (code != expectCode) reason = "return_code=" + code + " 預期 " + expectCode;
                    else if (code == 0)
                    {
                        if (!await WaitAsync(trace.Final.Task, timeoutSec * 1000, cancel)) reason = "Mission 逾時 " + timeoutSec + " 秒";
                        else if (trace.Final.Task.Result != expectStatus) reason = "終態=" + trace.Final.Task.Result + " 預期 " + expectStatus;
                    }
                }

                int fail, warn;
                trace.CountIssues(out fail, out warn);
                log("    => " + (reason == null ? "PASS" : "FAIL " + reason) + "（規格檢查：不符 " + fail + "、提示 " + warn + "）");
                if (reason == null) result.Pass++; else result.Fail++;
                if (delaySec > 0) await Task.Delay(delaySec * 1000, cancel);
            }
            log("===== 結果：PASS " + result.Pass + " / FAIL " + result.Fail + " / 共 " + result.Total + " =====");
            return result;
        }

        /// <summary>等待 task 完成，逾時回傳 false；取消時丟出 OperationCanceledException</summary>
        private static async Task<bool> WaitAsync(Task task, int timeoutMs, CancellationToken cancel)
        {
            var done = await Task.WhenAny(task, Task.Delay(timeoutMs, cancel));
            cancel.ThrowIfCancellationRequested();
            return done == task;
        }
    }
}
