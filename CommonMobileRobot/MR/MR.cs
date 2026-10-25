using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AML
{
    public class MR
    {
        private RouteData _currentRoute;
        private MQTT _mqtt;
        private AML_LogTab _log;

        // ===== 初始化：注入 MQTT 和 Log =====
        public void Initial(MQTT mqtt, AML_LogTab log = null)
        {
            _mqtt = mqtt;
            _log = log;

            // ★ 訂閱機器人回應（可選）
            if (_mqtt != null)
            {
                _mqtt.OnMessageReceived += OnMqttMessageReceived;
            }
        }

        // ===== 接收 MQTT 回應 =====
        private void OnMqttMessageReceived(string topic, string payload)
        {

            // 只處理機器人回應的 topic
            if (topic.StartsWith("robot/") && topic.Contains("response"))
            {
                _log?.WriteSystemLog("MR",
                    $"Robot response [{topic}]: {payload}");
                System.Diagnostics.Debug.WriteLine(
                    $"[MR] Robot Response: {payload}");
            }
        }

        // ===== Step 1: 接收路線 =====
        public bool SetRoute(RouteData route)
        {
            if (route == null || !route.Success)
                return false;

            _currentRoute = route;
            return true;
        }

        // ===== Step 2: 產生 Mission ID =====
        public string GenerateMissionId()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string random = new Random().Next(1000, 9999).ToString();
            return $"MISSION-{timestamp}-{random}";
        }

        // ===== Step 3: 組裝完整 Payload =====
        public string ConstructPayload(RouteData route = null)
        {
            var target = route ?? _currentRoute;
            if (target == null || !target.Success)
                return null;

            string missionId = GenerateMissionId();
            var planItems = BuildMissionPlan(target);

            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine($"  \"command_type\": \"MissionByPlan\",");
            sb.AppendLine($"  \"mission_id\": \"{missionId}\",");
            sb.AppendLine($"  \"mission_plan\": [");

            for (int i = 0; i < planItems.Count; i++)
            {
                string comma = (i < planItems.Count - 1) ? "," : "";
                sb.AppendLine($"    {planItems[i]}{comma}");
            }

            sb.AppendLine("  ]");
            sb.Append("}");

            return sb.ToString();
        }

        // ===== Step 4: 送 MQTT（async） =====
        public async Task<bool> SendPayloadAsync(string payload, string topic = "robot/mission")
        {
            if (string.IsNullOrEmpty(payload))
            {
                _log?.WriteSystemLog("MR", "Payload is empty, cannot send.");
                return false;
            }

            if (_mqtt == null)
            {
                _log?.WriteSystemLog("MR", "MQTT not initialized.");
                return false;
            }

            if (!_mqtt.IsConnected)
            {
                _log?.WriteSystemLog("MR", "MQTT not connected.");
                return false;
            }

            try
            {
                await _mqtt.PublishMessageAsync(topic, payload);
                _log?.WriteSystemLog("MR",
                    $"Payload sent to [{topic}], length={payload.Length}");
                return true;
            }
            catch (Exception ex)
            {
                _log?.WriteSystemLog("MR", $"MQTT send failed: {ex.Message}");
                return false;
            }
        }

        // ===== 一鍵執行: 組裝 + 發送 =====
        public async Task<bool> ConstructAndSendAsync(
            RouteData route = null, string topic = "robot/mission")
        {
            string payload = ConstructPayload(route);
            if (payload == null) return false;
            return await SendPayloadAsync(payload, topic);
        }

        // ===== 訂閱機器人回應 Topic =====
        public async Task SubscribeResponseAsync(string topic = "robot/mission/response")
        {
            if (_mqtt == null || !_mqtt.IsConnected) return;
            await _mqtt.SubscribeAsync(topic, 0);
            _log?.WriteSystemLog("MR", $"Subscribed to [{topic}]");
        }

        // ===== 建構 mission_plan 陣列 =====
        private List<string> BuildMissionPlan(RouteData route)
        {
            var items = new List<string>();

            for (int i = 0; i < route.RouteArray.Length; i++)
            {
                string pointId = route.RouteArray[i];
                string pointName = (i < route.FullPathNames.Count)
                    ? route.FullPathNames[i]
                    : pointId;

                if (i == 0)
                {
                    items.Add(BuildRecipeEntry($"Recipe_Start_{pointName}"));
                }

                items.Add(BuildStationEntry(pointName));

                if (i == route.RouteArray.Length - 1)
                {
                    items.Add(BuildActionEntry("transfer",
                        route.StartName, route.EndName, $"carrier_{pointId}"));
                }
            }

            return items;
        }

        private string BuildStationEntry(string stationName)
        {
            return $"{{\"type\": \"station\", \"value\": \"{stationName}\"}}";
        }

        private string BuildRecipeEntry(string recipeName)
        {
            return $"{{\"type\": \"recipe\", \"value\": \"{recipeName}\"}}";
        }

        private string BuildActionEntry(
            string action, string source, string dest, string carrierId)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"type\": \"action\", ");
            sb.Append($"\"value\": \"{action}\", ");
            sb.Append($"\"parameters\": {{");
            sb.Append($"\"source\": \"{source}\", ");
            sb.Append($"\"dest\": \"{dest}\", ");
            sb.Append($"\"carrier_id\": \"{carrierId}\"");
            sb.Append("}}");
            return sb.ToString();
        }

        // ===== 對外查詢 =====
        public RouteData CurrentRoute => _currentRoute;
        public bool HasRoute => _currentRoute != null && _currentRoute.Success;
        public bool IsMqttReady => _mqtt != null && _mqtt.IsConnected;
    }
}