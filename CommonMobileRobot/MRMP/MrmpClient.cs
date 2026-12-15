using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AML
{
    /// <summary>MRMP 指令回覆</summary>
    public class MrmpReply
    {
        public string MissionId = string.Empty;
        public string CommandType = string.Empty;
        public int ReturnCode;
        public string Description = string.Empty;
        /// <summary>回覆送出後才執行 (PENDING 回報、啟動任務)，確保順序為 回覆 → PENDING → STARTED</summary>
        public Func<Task> AfterSent;

        public static MrmpReply Ok(string missionId, string commandType, string desc)
        {
            return new MrmpReply { MissionId = missionId, CommandType = commandType, ReturnCode = 0, Description = desc };
        }

        public static MrmpReply Fail(string missionId, string commandType, int code, string desc)
        {
            return new MrmpReply { MissionId = missionId, CommandType = commandType, ReturnCode = code, Description = desc };
        }
    }

    public struct MrmpPose
    {
        public double X, Y, Theta;
        public string MapId;
    }

    /// <summary>MRMP (Host) MQTT 5.0 通訊：接收 remote_command、回覆、發佈 report。</summary>
    public class MrmpClient : IDisposable
    {
        public delegate MrmpReply CommandHandler(MqttMessageInfo msg, JObject body);

        private MqttClient _mqtt;
        private readonly ConcurrentDictionary<string, CommandHandler> _handlers =
            new ConcurrentDictionary<string, CommandHandler>(StringComparer.OrdinalIgnoreCase);

        public string Broker { get; private set; }
        public int Port { get; private set; }
        public string ClientId { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string RobotId { get; private set; }
        public string RobotName { get; private set; }
        public string VendorName { get; private set; }
        public string TopicRoot { get; private set; }
        public MqttQualityOfServiceLevel Qos { get; private set; } = MqttQualityOfServiceLevel.AtLeastOnce;
        public bool Enabled { get; private set; }
        public bool IsConnected { get { return _mqtt != null && _mqtt.IsConnected; } }

        public Func<MrmpPose> PoseProvider;

        public event Action<bool> ConnectionChanged;
        public event Action<string> Log;
        public event Action<string, JObject> MessageLog;
        public event Action<string> Error;

        public void Initial()
        {
            Enabled = XML.Read("Setting/MRMP/Enable", "1") == "1";
            Broker = XML.Read("Setting/MRMP/Broker", "127.0.0.1");
            Port = ParseInt(XML.Read("Setting/MRMP/Port", "1883"), 1883);
            ClientId = XML.Read("Setting/MRMP/ClientId", "MR_MRMP_01");
            Username = XML.Read("Setting/MRMP/Username", "");
            Password = XML.Read("Setting/MRMP/Password", "");
            RobotId = XML.Read("Setting/MRMP/RobotId", "");
            RobotName = XML.Read("Setting/MRMP/RobotName", "MR001");
            VendorName = XML.Read("Setting/MRMP/VendorName", MobileRobot.MRControl.MobileRobotVendor.GT.ToString());
            TopicRoot = XML.Read("Setting/MRMP/TopicRoot", "mrmp");
            int qosValue = ParseInt(XML.Read("Setting/MRMP/Qos", "1"), 1);
            Qos = qosValue <= 0 ? MqttQualityOfServiceLevel.AtMostOnce : qosValue == 1 ? MqttQualityOfServiceLevel.AtLeastOnce : MqttQualityOfServiceLevel.ExactlyOnce;

            _mqtt = new MqttClient();
            _mqtt.MessageReceived += OnMessageReceived;
            _mqtt.ConnectionChanged += c =>
            {
                WriteLog(c ? "MRMP 已連線" : "MRMP 已斷線");
                ConnectionChanged?.Invoke(c);
            };
            _mqtt.OnError += msg => WriteLog("MRMP MQTT Error: " + msg);
        }

        public void RegisterHandler(string commandName, CommandHandler handler)
        {
            _handlers[commandName] = handler;
        }

        public async Task<bool> StartAsync()
        {
            if (!Enabled) { WriteLog("MRMP MQTT 未啟用 (Setting/MRMP/Enable)"); return false; }
            if (string.IsNullOrEmpty(RobotId)) { WriteLog("MRMP RobotId 未設定"); return false; }
            bool ok = await _mqtt.ConnectAsync(Broker, Port, ClientId, Username, Password, MqttProtocolVersion.V500);
            if (ok && !await _mqtt.SubscribeAsync(TopicRemoteCommandAll(), Qos))
                Error?.Invoke("MRMP 指令訂閱失敗，請查看 MRMP 記錄");
            return ok;
        }

        public async Task StopAsync()
        {
            if (_mqtt != null) await _mqtt.DisconnectAsync();
        }

        private string Base { get { return TopicRoot + "/" + RobotId; } }
        public string TopicRemoteCommandAll() { return Base + "/remote_command/#"; }
        public string TopicReport(string path) { return Base + "/report/" + path; }

        private void OnMessageReceived(MqttMessageInfo msg)
        {
            string prefix = Base + "/remote_command/";
            if (msg.Topic == null || !msg.Topic.StartsWith(prefix, StringComparison.Ordinal)) return;
            string name = msg.Topic.Substring(prefix.Length);
            JToken loggedPayload;
            try { loggedPayload = msg.Payload == null ? JValue.CreateNull() : JToken.Parse(msg.Payload); }
            catch (JsonReaderException) { loggedPayload = new JValue(msg.Payload); }
            LogMessage(null, "received", msg.Topic, loggedPayload, msg.UserProperties, null, msg.ResponseTopic);

            Task.Run(async () =>
            {
                MrmpReply reply;
                JObject body = null;
                try
                {
                    body = JObject.Parse(msg.Payload);
                    CommandHandler h;
                    if (!_handlers.TryGetValue(name, out h))
                        reply = MrmpReply.Fail(Str(body, "mission_id"), Str(body, "command_type"), 404, "Unsupported command: " + name);
                    else
                        reply = h(msg, body);
                }
                catch (Exception ex)
                {
                    reply = MrmpReply.Fail(Str(body, "mission_id"), Str(body, "command_type"), 400, "Invalid command: " + ex.Message);
                }
                await SendReplyAsync(name, msg, reply);
            });
        }

        private async Task SendReplyAsync(string name, MqttMessageInfo req, MrmpReply reply)
        {
            string topic = !string.IsNullOrEmpty(req.ResponseTopic) ? req.ResponseTopic : Base + "/resp/remote_command/" + name;
            var payload = new JObject
            {
                ["mission_id"] = reply.MissionId,
                ["command_type"] = reply.CommandType,
                ["return_code"] = reply.ReturnCode,
                ["description"] = reply.Description
            };
            string json = payload.ToString(Formatting.None);
            var properties = UserProps(reply.MissionId);
            bool ok = await _mqtt.SendAsync(topic, json, properties, null, Qos);
            LogMessage(null, "sent", topic, payload, properties, ok);
            if (!ok) Error?.Invoke("MRMP 指令回覆失敗：" + name);
            else if (reply.ReturnCode != 0) Error?.Invoke("MRMP 指令未受理：" + reply.Description);
            if (reply.AfterSent != null)
            {
                try { await reply.AfterSent(); }
                catch (Exception ex) { WriteLog("MRMP 回覆後處理失敗 " + name + ": " + ex.Message); }
            }
        }

        public Task<bool> ReportMissionStatusAsync(string missionId, MissionState state, string currentTarget, int? remainingTime = null)
        {
            var payload = new JObject
            {
                ["mission_id"] = missionId,
                ["mission_status_code"] = (int)state,
                ["mission_status_message"] = state.ToString().ToUpper(),
                ["current_target"] = currentTarget ?? string.Empty
            };
            if (remainingTime.HasValue) payload["remaining_time"] = remainingTime.Value;
            return PublishAsync("mission/status", missionId, payload);
        }

        public Task<bool> ReportLocationAsync(string missionId)
        {
            var pose = GetPose();
            var payload = new JObject
            {
                ["robot_pos_x"] = pose.X,
                ["robot_pos_y"] = pose.Y,
                ["robot_theta"] = pose.Theta,
                ["map_id"] = pose.MapId ?? string.Empty
            };
            return PublishAsync("robot/loc", missionId, payload);
        }

        public Task<bool> ReportBatteryAsync(string missionId, int percentage, string chargingStatus, int? timeToEmptyMin = null)
        {
            var payload = new JObject
            {
                ["battery_percentage"] = percentage,
                ["charging_status"] = chargingStatus
            };
            if (timeToEmptyMin.HasValue) payload["time_to_empty_min"] = timeToEmptyMin.Value;
            return PublishAsync("robot/battery", missionId, payload);
        }

        public async Task<bool> ReportEventAsync(string missionId, string eventType, string locationId, string carrierId,
            string message, string actionId, JToken actionParam, string currentTarget, int? bufferSlot = null, string carrierKey = null)
        {
            var pose = GetPose();
            var details = new JObject
            {
                ["action_id"] = actionId ?? string.Empty,
                ["action_param"] = actionParam ?? new JObject(),
                ["current_target"] = currentTarget ?? string.Empty,
                ["robot_pos_x"] = pose.X,
                ["robot_pos_y"] = pose.Y,
                ["robot_theta"] = pose.Theta
            };
            if (bufferSlot.HasValue) details["buffer_slot"] = bufferSlot.Value;
            var payload = new JObject { ["event_type"] = eventType };
            if (!string.IsNullOrEmpty(carrierId)) payload[string.IsNullOrEmpty(carrierKey) ? "material_id" : carrierKey] = carrierId;
            payload["location_id"] = locationId ?? string.Empty;
            payload["message"] = message ?? string.Empty;
            payload["details"] = details;

            long logId = 0;
            try
            {
                logId = MrmpDb.InsertEvent(new MrEventRecord
                {
                    MissionId = missionId,
                    EventType = eventType,
                    LocationId = locationId,
                    CarrierId = carrierId,
                    DetailsJson = details.ToString(Formatting.None)
                });
            }
            catch (Exception ex)
            {
                WriteLog("mr_event_log 寫入失敗: " + ex.Message);
                Error?.Invoke("任務事件記錄寫入失敗：" + ex.Message);
            }

            bool ok = await PublishAsync("mission/event", missionId, payload);
            if (ok && logId > 0)
            {
                try { MrmpDb.MarkEventSent(logId); } catch { }
            }
            return ok;
        }

        private async Task<bool> PublishAsync(string reportPath, string missionId, JObject payload)
        {
            string topic = TopicReport(reportPath), json = payload.ToString(Formatting.None);
            var properties = UserProps(missionId);
            bool ok = await _mqtt.SendAsync(topic, json, properties, null, Qos);
            LogMessage(reportPath, "sent", topic, payload, properties, ok);
            return ok;
        }

        private void LogMessage(string reportPath, string direction, string topic, JToken payload,
            Dictionary<string, string> properties, bool? success, string responseTopic = null)
        {
            var entry = new JObject
            {
                ["direction"] = direction,
                ["topic"] = topic,
                ["payload"] = payload == null ? JValue.CreateNull() : payload.DeepClone(),
                ["user_properties"] = properties == null ? new JObject() : JObject.FromObject(properties)
            };
            if (success.HasValue) entry["success"] = success.Value;
            if (!string.IsNullOrEmpty(responseTopic)) entry["response_topic"] = responseTopic;
            MessageLog?.Invoke(reportPath, entry);
        }

        private Dictionary<string, string> UserProps(string missionId)
        {
            return new Dictionary<string, string>
            {
                ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
                ["uuid"] = Guid.NewGuid().ToString(),
                ["robot_id"] = RobotId ?? string.Empty,
                ["mission_id"] = missionId ?? string.Empty
            };
        }

        private MrmpPose GetPose()
        {
            try { if (PoseProvider != null) return PoseProvider(); } catch { }
            return new MrmpPose();
        }

        private static string Str(JObject jsonObject, string key)
        {
            JToken token;
            return jsonObject != null && jsonObject.TryGetValue(key, out token) ? token.ToString() : string.Empty;
        }

        private static int ParseInt(string text, int defaultValue)
        {
            int parsedValue;
            return int.TryParse(text, out parsedValue) ? parsedValue : defaultValue;
        }

        private void WriteLog(string msg)
        {
            Log?.Invoke(msg);
        }

        public void Dispose()
        {
            if (_mqtt != null) _mqtt.Dispose();
        }
    }
}
