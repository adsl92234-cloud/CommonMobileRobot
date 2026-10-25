using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AML;
using Newtonsoft.Json;

namespace MobileRobot
{
    public partial class MRControl : UserControl
    {
        // ==========================================
        // 核心屬性與外部相依
        // ==========================================
        private MQTT mqtt;
        public AML_LogPage Log = new AML_LogPage();

        /// <summary>
        /// 當前控制的機器人 ID (例如 "AMR_01")
        /// </summary>
        public string RobotId { get; private set; } = "AGV_001";
        // ============ 變數 ============
        public string ModuleName = "Mobile_Robot";

        // ==========================================
        // Topic 定義
        // ==========================================
        public string TopicCommandMission => $"mrmp/{RobotId}/remote_command/mission";
        public string TopicReportMissionStatus => $"mrmp/{RobotId}/report/mission/status";
        public string TopicReportRobotLoc => $"mrmp/{RobotId}/report/robot/loc";

        // ==========================================
        // 對外提供的 Event (通知 Core)
        // ==========================================
        public event Action<MissionStatusReport> OnMissionStatusUpdated;
        public event Action<RobotLocationReport> OnRobotLocationUpdated;

        public MRControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Core 引用此 UserControl 時的初始化方法
        /// </summary>
        /// <param name="_mqtt">MQTT 管理實例</param>
        /// <param name="robotId">機器人 ID</param>
        /// <param name="log">日誌實例 (可選)</param>
        public void Initial(MQTT _mqtt)
        {
            mqtt = _mqtt;
            string MapPath = XML.Read("Setting", "Setting/AGVMap/MapPath", "3FDemoRoom.json");
            string LogPath = XML.Read("Setting", "Setting/Form1/Logfolder", "C:\\AML");
            int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));

            // 初始化 Log（不輸出Console, 輸出檔案, 路徑, 單檔行數上限, 資料夾數量上限）
            Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);

            if (mqtt != null)
            {
                // 1. 掛載接收事件
                mqtt.OnMessageReceived += OnMqttMessageReceived;

                // 2. 自動訂閱這台機器人的相關 Topic
                SubscribeRobotTopics();
            }

            UpdateTopicStatus(false);
        }

        /// <summary>
        /// 訂閱此機器人的相關主題
        /// </summary>
        private async void SubscribeRobotTopics()
        {
            if (mqtt == null) return;

            // 使用參數化的 ConnectAsync（不依賴 MQTT 控件上的 TextBox）
            string brokerIP = "127.0.0.1";   // ← 改為你的 Broker IP
            int brokerPort = 1883;            // ← 改為你的 Broker Port
            string clientId = $"MR_CycleTest_{Environment.MachineName}";

            

            await mqtt.ConnectAsync(brokerIP, brokerPort, clientId);
            Log?.WriteSystemLog($"Connecting to {brokerIP}:{brokerPort}...");

            Log?.WriteSystemLog($" MRControl 正在訂閱機器人 ({RobotId}) 主題...");

            // 訂閱 3.5.4 任務狀態回報
            await mqtt.Subscribe(TopicReportMissionStatus);
            // 訂閱 3.5.2 機器人位置回報
            await mqtt.Subscribe(TopicReportRobotLoc);
        }

        // ==========================================
        // 對 Core 開放的命令介面 (Command 3.2.2)
        // ==========================================
        public async Task<bool> SendMissionByPlanAsync(string missionId, List<MissionPlanItem> planList)
        {
            if (mqtt == null)
            {
                Log?.WriteSystemLog($"[MRControl] 發送失敗: MQTT 未初始化");
                return false;
            }

            var cmd = new MissionByPlanCommand
            {
                CommandType = "MissionByPlan",
                MissionId = missionId,
                MissionPlan = planList
            };

            string topic = TopicCommandMission;
            string payload = JsonConvert.SerializeObject(cmd, Formatting.None);

            Log?.Write($"[MRControl] 下發任務: Topic={topic}, MissionId={missionId}, Planlist={planList}");
            return await mqtt.PublishAsync(topic, payload);
        }

        // ==========================================
        // MQTT 訊息接收與路由處理 (Event 3.5.4 & 3.5.2)
        // ==========================================
        private void OnMqttMessageReceived(string topic, string payload)
        {
            try
            {
                // UI 跨執行緒安全呼叫
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => ProcessMessage(topic, payload)));
                }
                else
                {
                    ProcessMessage(topic, payload);
                }
            }
            catch (Exception ex)
            {
                Log?.WriteSystemLog($"[MRControl] 處理訊息例外: {ex.Message}");
            }
        }

        private void ProcessMessage(string topic, string payload)
        {
            // 判斷是否為此機器人的主題
            if (topic == TopicReportMissionStatus)
            {
                UpdateTopicStatus(true);
                var report = JsonConvert.DeserializeObject<MissionStatusReport>(payload);
                if (report != null)
                {
                    UpdateMissionStatusUI(report);
                    OnMissionStatusUpdated?.Invoke(report);
                }
            }
            else if (topic == TopicReportRobotLoc)
            {
                UpdateTopicStatus(true);
                var report = JsonConvert.DeserializeObject<RobotLocationReport>(payload);
                if (report != null)
                {
                    UpdateLocationUI(report);
                    OnRobotLocationUpdated?.Invoke(report);
                }
            }
        }

        // ==========================================
        // UI 更新方法
        // ==========================================
        private void UpdateMissionStatusUI(MissionStatusReport report)
        {
            lblMissionIdVal.Text = report.MissionId;
            lblMissionStatusVal.Text = $"{report.MissionStatusCode} ({report.MissionStatusMessage})";
            lblStartPointVal.Text = report.StartPoint ?? "-";
            lblCurrentTargetVal.Text = report.CurrentTarget ?? "-";
            lblRemainingTimeVal.Text = report.RemainingTime.HasValue ? $"{report.RemainingTime:F1} m" : "-";
        }

        private void UpdateLocationUI(RobotLocationReport report)
        {
            lblPosXVal.Text = $"{report.RobotPosX:F2}";
            lblPosYVal.Text = $"{report.RobotPosY:F2}";
            lblThetaVal.Text = $"{report.RobotTheta:F1}°";
            lblMapIdVal.Text = report.MapId ?? "-";
            lblCurrentPointVal.Text = report.CurrentPoint ?? "-";
        }

        public void UpdateTopicStatus(bool isConnected)
        {
            lblTopicStatusVal.Text = isConnected ? "Active / Receiving" : "Disconnected / Idle";
            lblTopicStatusVal.ForeColor = isConnected ? Color.LimeGreen : Color.OrangeRed;
        }

        // ==========================================
        // 控制按鈕事件
        // ==========================================
        private void btnStart_Click(object sender, EventArgs e) => Log?.WriteSystemLog("[UI] Start Clicked");
        private void btnPause_Click(object sender, EventArgs e) => Log?.WriteSystemLog("[UI] Pause Clicked");
        private void btnResume_Click(object sender, EventArgs e) => Log?.WriteSystemLog("[UI] Resume Clicked");
        private void btnStop_Click(object sender, EventArgs e) => Log?.WriteSystemLog("[UI] Stop Clicked");
        private void btnReset_Click(object sender, EventArgs e) => Log?.WriteSystemLog("[UI] Reset Clicked");
        private void btnHome_Click(object sender, EventArgs e) => Log?.WriteSystemLog("[UI] Home Clicked");
    }
}