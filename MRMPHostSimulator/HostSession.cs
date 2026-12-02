using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MRMPHostSimulator
{
    /// <summary>
    /// 模擬 MRMP Host 的 MQTT 5.0 通訊：下發 remote_command/mission、接收回應與 report，並依 Mission 整理成紀錄。
    /// </summary>
    public class HostSession : IDisposable
    {
        public const int StatusCompleted = 5, StatusFailed = 6, StatusAborted = 7;

        private readonly MqttFactory _factory = new MqttFactory();
        private readonly object _sync = new object();
        private readonly Dictionary<string, MissionTrace> _byRequest = new Dictionary<string, MissionTrace>();
        private readonly Dictionary<string, MissionTrace> _byMission = new Dictionary<string, MissionTrace>();
        private readonly HashSet<string> _uuids = new HashSet<string>();
        private IMqttClient _client;
        private int _requestSeq;

        public string Broker { get; private set; }
        public int Port { get; private set; }
        public string TopicRoot { get; private set; }
        public string RobotId { get; private set; }
        public int ReplyTimeoutMs = 10000;

        public string BaseTopic { get { return TopicRoot + "/" + RobotId; } }
        public bool IsConnected { get { return _client != null && _client.IsConnected; } }

        public event Action<TraceEntry> EntryAdded;
        public event Action<MissionTrace> MissionStarted;
        /// <summary>Mission 被拒絕 (return_code != 0) 或回報終態</summary>
        public event Action<MissionTrace> MissionFinished;
        public event Action<bool> ConnectionChanged;
        public event Action<string> Log;

        public async Task ConnectAsync(string broker, int port, string topicRoot, string robotId)
        {
            await DisconnectAsync();
            Broker = broker; Port = port; TopicRoot = topicRoot; RobotId = robotId;

            var client = _factory.CreateMqttClient();
            client.ApplicationMessageReceivedAsync += e =>
            {
                try { OnMessage(e.ApplicationMessage); }
                catch (Exception ex) { WriteLog("處理訊息失敗：" + ex.Message); }
                return Task.CompletedTask;
            };
            client.DisconnectedAsync += e =>
            {
                if (e.ClientWasConnected) { WriteLog("已斷線 " + broker + ":" + port); ConnectionChanged?.Invoke(false); }
                return Task.CompletedTask;
            };

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(broker, port)
                .WithClientId("MRMP_HOST_SIM_" + DateTime.Now.ToString("yyyyMMddHHmmssfff"))
                .WithProtocolVersion(MqttProtocolVersion.V500)
                .Build();
            using (var cts = new CancellationTokenSource(5000))
            {
                await client.ConnectAsync(options, cts.Token);
                await client.SubscribeAsync(_factory.CreateSubscribeOptionsBuilder()
                    .WithTopicFilter(f => f.WithTopic(BaseTopic + "/resp/remote_command/#").WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce))
                    .WithTopicFilter(f => f.WithTopic(BaseTopic + "/report/#").WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce))
                    .Build(), cts.Token);
            }
            _client = client;
            WriteLog("已連線 " + broker + ":" + port + " robot=" + robotId);
            ConnectionChanged?.Invoke(true);
        }

        public async Task DisconnectAsync()
        {
            var client = _client;
            _client = null;
            if (client == null) return;
            try { if (client.IsConnected) await client.DisconnectAsync(); } catch { }
            client.Dispose();
        }

        /// <summary>下發 MissionByPlan (mqttSpec 4.2.2)。body 需含 mission_id / mission_plan。</summary>
        public async Task<MissionTrace> DispatchAsync(JObject body, string jobId)
        {
            var client = _client;
            if (client == null || !client.IsConnected) throw new InvalidOperationException("尚未連線 Broker");
            string missionId = (string)body["mission_id"] ?? string.Empty;
            string payload = body.ToString(Formatting.None);
            var trace = new MissionTrace
            {
                MissionId = missionId,
                JobId = jobId ?? string.Empty,
                RobotId = RobotId,
                Body = body,
                Checker = new MissionChecker(missionId, RobotId, body["mission_plan"] as JArray)
            };
            var entry = new TraceEntry { Kind = EntryKind.Command, Trace = trace, Topic = BaseTopic + "/remote_command/mission", Payload = payload, Json = body, MissionId = missionId };
            entry.UserProperties.Add(new KeyValuePair<string, string>("timestamp", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()));
            entry.UserProperties.Add(new KeyValuePair<string, string>("uuid", Guid.NewGuid().ToString()));
            entry.UserProperties.Add(new KeyValuePair<string, string>("robot_id", RobotId));
            entry.UserProperties.Add(new KeyValuePair<string, string>("mission_id", missionId));
            if (!string.IsNullOrEmpty(jobId)) entry.UserProperties.Add(new KeyValuePair<string, string>("job_id", jobId));
            entry.Summary = Describe.Summary(entry);

            lock (_sync)
            {
                trace.RequestId = "req-" + (++_requestSeq).ToString("0000");
                entry.ResponseTopic = BaseTopic + "/resp/remote_command/mission/" + trace.RequestId;
                entry.Time = trace.SentTime = DateTime.Now;
                _byRequest[trace.RequestId] = trace;
                // 同一個 mission_id 重複派送時，Report 歸給第一筆 (被受理的那筆)
                if (missionId != string.Empty && !_byMission.ContainsKey(missionId)) _byMission[missionId] = trace;
                lock (trace.Entries) trace.Entries.Add(entry);
            }
            MissionStarted?.Invoke(trace);
            EntryAdded?.Invoke(entry);

            var builder = new MqttApplicationMessageBuilder()
                .WithTopic(entry.Topic)
                .WithPayload(payload)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithResponseTopic(entry.ResponseTopic);
            foreach (var kv in entry.UserProperties) builder = builder.WithUserProperty(kv.Key, kv.Value);
            await client.PublishAsync(builder.Build(), CancellationToken.None);

            var ignore = WatchReplyAsync(trace);
            return trace;
        }

        private async Task WatchReplyAsync(MissionTrace trace)
        {
            if (await Task.WhenAny(trace.Reply.Task, Task.Delay(ReplyTimeoutMs)) != trace.Reply.Task)
                WriteLog("Mission " + trace.MissionId + "：" + (ReplyTimeoutMs / 1000) + " 秒內未收到回應 (" + trace.RequestId + ")");
        }

        private void OnMessage(MqttApplicationMessage message)
        {
            var entry = new TraceEntry { Time = DateTime.Now, Topic = message.Topic, Payload = string.Empty };
            var segment = message.PayloadSegment;
            if (segment.Count > 0) entry.Payload = Encoding.UTF8.GetString(segment.Array, segment.Offset, segment.Count);
            if (message.UserProperties != null)
                foreach (var p in message.UserProperties) entry.UserProperties.Add(new KeyValuePair<string, string>(p.Name, p.Value));
            try { entry.Json = JObject.Parse(entry.Payload); } catch { }

            string respPrefix = BaseTopic + "/resp/remote_command/", reportPrefix = BaseTopic + "/report/";
            bool isResponse = entry.Topic.StartsWith(respPrefix, StringComparison.Ordinal);
            if (isResponse) entry.Kind = EntryKind.Response;
            else if (entry.Topic.StartsWith(reportPrefix, StringComparison.Ordinal))
            {
                switch (entry.Topic.Substring(reportPrefix.Length))
                {
                    case "mission/status": entry.Kind = EntryKind.Status; break;
                    case "mission/event": entry.Kind = EntryKind.Event; break;
                    case "robot/loc": entry.Kind = EntryKind.Location; break;
                    case "robot/battery": entry.Kind = EntryKind.Battery; break;
                    default: entry.Kind = EntryKind.Other; break;
                }
            }
            else entry.Kind = EntryKind.Other;

            string missionId = entry.Prop("mission_id");
            if (string.IsNullOrEmpty(missionId) && entry.Json != null) missionId = (string)entry.Json["mission_id"] ?? string.Empty;

            MissionTrace trace = null;
            bool finished = false;
            lock (_sync)
            {
                if (isResponse) _byRequest.TryGetValue(entry.Topic.Substring(entry.Topic.LastIndexOf('/') + 1), out trace);
                if (trace == null && !string.IsNullOrEmpty(missionId)) _byMission.TryGetValue(missionId, out trace);
                entry.Trace = trace;
                entry.MissionId = trace != null ? trace.MissionId : missionId ?? string.Empty;
                entry.Summary = Describe.Summary(entry);
                if (trace == null) MissionChecker.CheckGeneric(entry, RobotId, _uuids);
                else
                {
                    if (!isResponse) entry.Seq = ++trace.ReportCount;
                    trace.Checker.Check(entry, _uuids);
                    lock (trace.Entries) trace.Entries.Add(entry);
                    if (entry.Json != null && isResponse && !trace.ReturnCode.HasValue)
                    {
                        trace.ReturnCode = Describe.Int(entry.Json["return_code"], -1);
                        finished = trace.ReturnCode.Value != 0;
                    }
                    else if (entry.Json != null && entry.Kind == EntryKind.Status && trace.FinalCode == 0)
                    {
                        int code = Describe.Int(entry.Json["mission_status_code"], 0);
                        if (code == StatusCompleted || code == StatusFailed || code == StatusAborted)
                        {
                            trace.FinalCode = code;
                            trace.FinalMessage = (string)entry.Json["mission_status_message"] ?? string.Empty;
                            finished = true;
                        }
                    }
                }
            }

            EntryAdded?.Invoke(entry);
            if (trace == null) return;
            if (isResponse && entry.Json != null) trace.Reply.TrySetResult(entry.Json);
            if (trace.FinalCode != 0) trace.Final.TrySetResult(trace.FinalCode);
            if (finished) MissionFinished?.Invoke(trace);
        }

        private void WriteLog(string message)
        {
            Log?.Invoke(message);
        }

        public void Dispose()
        {
            try { Task.Run(() => DisconnectAsync()).Wait(2000); } catch { }
        }
    }
}
