using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AML;
using AML.E84;
using Newtonsoft.Json;

namespace MobileRobot
{
    public partial class MRControl : UserControl
    {
        // ==========================================
        // 核心屬性與外部相依
        // ==========================================
        //private MQTT mqtt;
        private MqttClient mqttClient;
        public AML_LogPage Log = new AML_LogPage();

        public enum MobileRobotVendor
        {
            GT,
            GPM,
        }

        //========狀態========
        private bool _connect;
        private string _brokerip;
        private int _brokerport;
        private string _clientid;
        private double _position_x;
        private double _position_y;
        private double _theta;
        private int _orderSeq;

        //========設定========
        private bool Connect
        {
            set
            {
                _connect = value;
                RunOnUI(() =>
                {
                    lblTopicStatusVal.Text = value ? "Active / Receiving" : "Disconnected / Idle";
                    lblTopicStatusVal.ForeColor = value ? Color.LimeGreen : Color.OrangeRed;
                });
            }
            get { return _connect; }
        }
        private string BrokerIP
        {
            set { _brokerip = value; }
            get { return _brokerip; }
        }
        private int BrokerPort
        {
            set { _brokerport = value; }
            get { return _brokerport; }
        }
        private string ClientId
        {
            set { _clientid = value; }
            get { return _clientid; }
        }
        private double Position_X
        {
            set
            {
                _position_x = value;
                RunOnUI(() => lblPosXVal.Text = value.ToString("F4"));
            }
            get { return _position_x; }
        }
        private double Position_Y
        {
            set
            {
                _position_y = value;
                RunOnUI(() => lblPosYVal.Text = value.ToString("F4"));
            }
            get { return _position_y; }
        }
        private double Theta
        {
            set
            {
                _theta = value;
                RunOnUI(() => lblThetaVal.Text = (value * 180.0 / Math.PI).ToString("F4") + "°"); // 將弧度轉換為角度顯示
            }
            get { return _theta; }
        }
        /// <summary>MQTT 是否已連線</summary>
        public bool IsConnected => mqttClient != null && mqttClient.IsConnected;
        /// <summary>MR 目前姿態 (x, y [m], theta [rad])</summary>
        public double PoseX => _position_x;
        public double PoseY => _position_y;
        public double PoseTheta => _theta;
        /// <summary>VDA connection 最近回報的狀態 (ONLINE / OFFLINE / CONNECTIONBROKEN)，尚未收到為 null</summary>
        public string MrConnectionState => _hasConnectionState ? _lastConnectionState : null;

        private void RunOnUI(Action action)
        {
            if (InvokeRequired)
            {
                if (IsHandleCreated && !IsDisposed)
                    this.BeginInvoke(action);
            }
            else
                action();
        }


        // ============ 變數 ============
        /// <summary>
        /// 當前控制的機器人 ID (例如 "AMR_01")
        /// </summary>
        public MobileRobotVendor MRVendor { get; private set; } = MobileRobotVendor.GT;
        public string RobotId { get; private set; } = "GT_MR001";
        public string RobotName { get; private set; } = "MR001";
        public string ModuleName = "Mobile_Robot";
        private string Manufacturer = "GreenTrans";
        private string SerialNumber = "carter01";
        private string MapId = "Building_B";

        // ==========================================
        // Topic 定義
        // ==========================================
        public string TopicCommandMission => $"mrmp/{RobotId}/remote_command/mission";
        public string TopicReportMissionStatus => $"mrmp/{RobotId}/report/mission/status";
        public string TopicReportRobotLoc => $"mrmp/{RobotId}/report/robot/loc";

        private string TopicCommandOrder => $"uagv/v2/{Manufacturer}/{SerialNumber}/order";
        private string TopicCommandInstantActions => $"uagv/v2/{Manufacturer}/{SerialNumber}/instantActions";
        private string TopicReportState => $"uagv/v2/{Manufacturer}/{SerialNumber}/state";
        private string TopicReportVisualization => $"uagv/v2/{Manufacturer}/{SerialNumber}/visualization";
        private string TopicReportConnection => $"uagv/v2/{Manufacturer}/{SerialNumber}/connection";
        private string TopicReportFactsheet => $"uagv/v2/{Manufacturer}/{SerialNumber}/factsheet";



        // ==========================================
        // 對外提供的 Event (通知 Core)
        // ==========================================
        public event Action<MissionStatusReport> OnMissionStatusUpdated;
        public event Action<RobotLocationReport> OnRobotLocationUpdated;
        /// <summary>MR 即時姿態 (x, y, theta[rad])，來源為 VDA state.agvPosition</summary>
        public event Action<double, double, double> OnPoseUpdated;
        /// <summary>收到 VDA state (含 orderId / lastNodeId / nodeStates / driving，供 Core 判斷到點)</summary>
        public event Action<VdaStateMessage> OnVdaStateUpdated;
        /// <summary>UR Robot Alarm (Code, Description)</summary>
        public event AlarmEvent Alarm;
        /// <summary>UR Robot GoBarcode/Get End 回報 (Action, Target, Slot, Barcode1, Barcode2)</summary>
        public event UR_Robot.BarcodeReportEvent OnURBarcodeReported;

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
        public void Initial()
        {
            string MapPath = XML.Read("Setting", "Setting/AGVMap/MapPath", "GT_Map1104.txt");
            string LogPath = XML.Read("Setting", "Setting/Form1/Logfolder", "C:\\AML");
            int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));
            BrokerIP = XML.Read("Setting", "Setting/MQTT/Broker", "127.0.0.1"); // 192.168.68.60
            BrokerPort = int.TryParse(XML.Read("Setting", "Setting/MQTT/Port", "1883"), out int port) ? port : 1883;
            ClientId = XML.Read("Setting", "Setting/MQTT/ClientId", "MR001");
            Manufacturer = XML.Read("Setting", "Setting/MQTT/Manufacturer", "GreenTrans");
            SerialNumber = XML.Read("Setting", "Setting/MQTT/SerialNumber", "carter01");
            WaypointDeviation = double.TryParse(XML.Read("Setting", "Setting/MQTT/WaypointDeviation", "0.1"), out double dev) ? dev : 0.1;
            UndockTimeoutMs = int.TryParse(XML.Read("Setting", "Setting/MQTT/UndockTimeoutMs", "60000"), out int ut) ? ut : 60000;
            TranslateMode = XML.Read("Setting", "Setting/MQTT/TranslateMode", "EdgeOrientation");
            VdaActionTypes.TranslateKeepingYaw = XML.Read("Setting", "Setting/MQTT/TranslateActionType", "translateKeepingYaw");
            RobotId = XML.Read("Setting/MRMP/RobotId", "");
            RobotName = XML.Read("Setting/MRMP/RobotName", "MR001");
            string vendorName = XML.Read("Setting/MRMP/VendorName", MobileRobotVendor.GT.ToString());

            // 初始化 Log（不輸出Console, 輸出檔案, 路徑, 單檔行數上限, 資料夾數量上限）
            Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
            if (!Enum.TryParse(vendorName, true, out MobileRobotVendor vendor) ||
                !Enum.IsDefined(typeof(MobileRobotVendor), vendor) ||
                !string.Equals(vendorName.Trim(), vendor.ToString(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("MRMP VendorName 設定無效：" + vendorName + "，請設定 GT 或 GPM");
            if (string.IsNullOrWhiteSpace(RobotName))
                throw new InvalidOperationException("MRMP RobotName 未設定");
            MRVendor = vendor;

            // 每個 Topic 各自一個 Log 檔
            _topicLogs.Clear();
            foreach (var kv in new Dictionary<string, string>
            {
                { TopicReportMissionStatus, "MissionStatus" },
                { TopicReportRobotLoc, "RobotLoc" },
                { TopicReportState, "State" },
                { TopicReportVisualization, "Visualization" },
                { TopicReportConnection, "Connection" },
                { TopicReportFactsheet, "Factsheet" },
                { TopicCommandOrder, "Order" },
                { TopicCommandInstantActions, "InstantActions" },
            })
            {
                var topicLog = new AML_LogPage();
                topicLog.Initial($"{ModuleName}_{kv.Value}", false, true, LogPath, LogCounterLimit, LogFolderLimit);
                _topicLogs[kv.Key] = topicLog;
            }
            _stateIdleLog = new AML_LogPage();
            _stateIdleLog.Initial($"{ModuleName}_StateIdle", false, true, LogPath, LogCounterLimit, LogFolderLimit);

            UpdateTopicStatus(false);
            mqttClient = new MqttClient();
            mqttClient.DataArrival += (topic, payload) => OnMqttMessageReceived(topic, payload);
            mqttClient.OnError += msg => Log.Write(ModuleName, $"[MQTT] {msg}");
            mqttClient.ConnectionChanged += (isConnected) => UpdateTopicStatus(isConnected);
            _ = MQTTClientConnectAsync(BrokerIP, BrokerPort, ClientId);

            urRobot1.Alarm += ForwardAlarm;
            urRobot1.BarcodeReport += URRobot_BarcodeReport;
            urRobot1.BufferPresentReceived += URRobot_BufferPresentReceived;
            mrBuffer1.Initial();
            urRobot1.RobotBeforeAction += URRobot_BeforeTransfer;
            urRobot1.RobotAfterAction += URRobot_AfterTransfer;
            urRobot1.Initial();

            e84Panel1.Alarm += ForwardAlarm;
            e84Panel1.Init();
            LoadBatterySettings();
        }

        private void URRobot_BarcodeReport(string Action, string Target, string Slot, string Barcode1, string Barcode2)
        {
            Log.Write(ModuleName, $"UR {Action} {Target},{Slot} Barcode1={Barcode1}, Barcode2={Barcode2}");
            OnURBarcodeReported?.Invoke(Action, Target, Slot, Barcode1, Barcode2);
        }

        private void URRobot_BufferPresentReceived(MR_Buffer.BufferState[] states)
        {
            for (int slot = 1; slot <= states.Length && slot <= MR_Buffer.SlotCount; slot++)
                mrBuffer1.SetState(slot, states[slot - 1], "UR QRY PRESENT");
        }

        private async Task MQTTClientConnectAsync(string brokerIP, int brokerPort, string clientId)
        {
            if (mqttClient == null) return;
            try
            {
                Log.Write(ModuleName, $"Connecting to {brokerIP}:{brokerPort}...");
                if (!await mqttClient.ConnectAsync(brokerIP, brokerPort, clientId))
                {
                    Log.WriteSystemLog(ModuleName, $"MR MQTT 連線失敗：{brokerIP}:{brokerPort}");
                    return;
                }
                await SubscribeRobotTopicsAsync();
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog($"[MRControl] MQTT 連線失敗: {ex.Message}");
            }
        }

        public async Task DisconnectMqttAsync()
        {
            if (mqttClient != null)
                await mqttClient.DisconnectAsync();
        }

        public async Task<bool> ReconnectMqttAsync()
        {
            if (mqttClient == null)
                return false;

            await mqttClient.DisconnectAsync();
            await Task.Delay(500);
            await MQTTClientConnectAsync(BrokerIP, BrokerPort, ClientId);
            return mqttClient.IsConnected;
        }

        /// <summary>
        /// 訂閱此機器人的相關主題
        /// </summary>
        private async Task SubscribeRobotTopicsAsync()
        {
            if (mqttClient == null || !mqttClient.IsConnected) return;

            Log.Write(ModuleName, $"正在訂閱機器人 ({MRVendor}) 資訊，車號{RobotName}");

            if (MRVendor == MobileRobotVendor.GPM)
            {
                Connect = await mqttClient.SubscribeAsync(TopicReportMissionStatus) &&          // 訂閱 3.5.4 任務狀態回報
                          await mqttClient.SubscribeAsync(TopicReportRobotLoc);                 // 訂閱 3.5.2 機器人位置回報
            }
            else if (MRVendor == MobileRobotVendor.GT)
            {
                // 訂閱 GT 的相關主題 (例如 Order, State, Visualization 等)
                Connect = await mqttClient.SubscribeAsync(TopicReportState) &&
                          await mqttClient.SubscribeAsync(TopicReportVisualization) &&
                          await mqttClient.SubscribeAsync(TopicReportConnection) &&
                          await mqttClient.SubscribeAsync(TopicReportFactsheet);
            }
            if (!Connect) Log.WriteSystemLog(ModuleName, "MR 資訊訂閱失敗，請查看 Mobile_Robot 記錄");
        }

        // ==========================================
        // 對 Core 開放的命令介面 (Command 3.2.2)
        // ==========================================
        /// <summary>
        /// GPM 下發任務給機器人 (3.2.2)
        public async Task<bool> SendMissionByPlanAsync(string missionId, List<MissionPlanItem> planList)
        {
            if (mqttClient == null)
            {
                Log.WriteSystemLog($"[MRControl] 發送失敗: MQTT 未初始化");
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

            Log.Write($"[MRControl] 下發任務: Topic={topic}, MissionId={missionId}, Planlist={JsonConvert.SerializeObject(planList, Formatting.None)}");
            return await mqttClient.SendAsync(topic, payload).ConfigureAwait(false);
        }

        /// <summary>
        /// GT Command 放這裡，未來可擴充其他命令
        /// // ==========================================
        // VDA 5050 專用 Command 發送介面 (Order & InstantActions)
        // ==========================================

        /// <summary>
        /// 發送 VDA 5050 標準 Order 派車指令 (對應 TopicCommandOrder)
        /// 將內部的 RouteData 轉換為標準的 Node 與 Edge 陣列
        /// </summary>
        /// <param name="routeData">由 AGVMap 計算出的路徑資料</param>
        /// <returns>發送是否成功</returns>
        /// 應該要重寫 routeData 不是 GT 的 map 結果
        public async Task<bool> SendVdaOrderAsync(RouteData routeData)
        {
            if (mqttClient == null)
            {
                Log.WriteSystemLog($"[MRControl] 發送 Order 失敗: MQTT 未初始化");
                return false;
            }

            if (routeData == null || !routeData.Success || routeData.FullPath == null || routeData.FullPath.Count == 0)
            {
                Log.WriteSystemLog($"[MRControl] 發送 Order 失敗: 路線資料無效或為空");
                return false;
            }

            // 1. 建立標準 VDA 訂單外框
            var vdaOrder = new VdaOrderMessage
            {
                headerId = NextVdaHeaderId(),
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                manufacturer = Manufacturer,
                serialNumber = SerialNumber,
                orderId = "ORD_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + System.Threading.Interlocked.Increment(ref _orderSeq),
                orderUpdateId = 0
            };

            int seqId = 0; // VDA 規定 sequenceId 必須從 0 開始遞增，Node 為偶數，Edge 為奇數

            // 2. 走訪內部計算好的 RouteData.FullPath 來產生 Nodes 與 Edges
            for (int i = 0; i < routeData.FullPath.Count; i++)
            {
                string currentNodeStr = routeData.FullPath[i].ToString();

                // 建立 Node (偶數 SequenceId)
                vdaOrder.nodes.Add(new VdaNode
                {
                    nodeId = currentNodeStr,
                    sequenceId = seqId++,
                    released = true // 授權車子可以駛入該節點
                });

                // 建立 Edge (奇數 SequenceId) - 連接當前節點與下一個節點
                if (i < routeData.FullPath.Count - 1)
                {
                    string nextNodeStr = routeData.FullPath[i + 1].ToString();

                    vdaOrder.edges.Add(new VdaEdge
                    {
                        edgeId = $"Edge_{currentNodeStr}_{nextNodeStr}",
                        sequenceId = seqId++,
                        released = true, // 授權車子可以行駛該路徑
                        startNodeId = currentNodeStr,
                        endNodeId = nextNodeStr
                    });
                }
            }

            string topic = TopicCommandOrder;
            string payload = JsonConvert.SerializeObject(vdaOrder, Formatting.None);

            Log.Write(ModuleName, $"發送 VDA Order: Topic={topic}, OrderId={vdaOrder.orderId}, 總節點數={vdaOrder.nodes.Count}");
            LogPayload("TX", topic, payload);
            return await mqttClient.SendAsync(topic, payload).ConfigureAwait(false);
        }

        private int _vdaHeaderId = 0;

        private int NextVdaHeaderId()
        {
            return System.Threading.Interlocked.Increment(ref _vdaHeaderId);
        }

        /// <summary>
        /// 將 AGVMap 規劃出的 PathCoordinates (含繞牆轉折點) 轉為 VDA 5050 Order 並發送。
        /// 起點/終點 nodeId 為站點 Tag，中間轉折點為 WP_n，座標沿用地圖座標單位。
        /// </summary>
        /// <param name="dockId">非空時於終點掛 dock_robot (地圖 station_info.id)；空則僅移動</param>
        /// <param name="dockType">終點 station_info.type，dock 完成後記錄供 undock 使用</param>
        public async Task<bool> SendVdaOrderAsync(MapRouteData route, double metersPerUnit = 1.0, string dockId = null, string dockType = null, bool reportSystemStatus = false)
        {
            if (mqttClient == null)
            {
                Log.WriteSystemLog("[MRControl] 發送 Order 失敗: MQTT 未初始化");
                return false;
            }

            if (route == null || !route.Success || route.PathCoordinates == null || route.PathCoordinates.Count < 2)
            {
                Log.WriteSystemLog("[MRControl] 發送 Order 失敗: 路徑座標無效或為空");
                return false;
            }

            var coords = route.PathCoordinates;
            var vdaOrder = new VdaOrderMessage
            {
                headerId = NextVdaHeaderId(),
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                manufacturer = Manufacturer,
                serialNumber = SerialNumber,
                orderId = "ORD_" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                orderUpdateId = 0
            };

            var nodeIds = new List<string>();
            bool useCustomIds = route.PathNodeIds != null && route.PathNodeIds.Count == coords.Count;
            for (int i = 0; i < coords.Count; i++)
            {
                string id = useCustomIds && route.PathNodeIds[i] != null ? route.PathNodeIds[i]
                          : i == 0 ? (route.StartID > 0 ? route.StartID.ToString() : "START")
                          : i == coords.Count - 1 ? route.EndID.ToString()
                          : "WP_" + i;
                nodeIds.Add(id);
            }

            VdaAction dockAction = null;
            VdaAction translateAction = null;
            var finalMove = route.FinalMove;
            if (finalMove == VdaFinalMoveType.None && !string.IsNullOrEmpty(dockId)) finalMove = VdaFinalMoveType.Dock;
            if (finalMove == VdaFinalMoveType.Dock && string.IsNullOrEmpty(dockId)) finalMove = VdaFinalMoveType.None;
            bool translateByAction = string.Equals(TranslateMode, "Action", StringComparison.OrdinalIgnoreCase);
            int seqId = 0; //  VDA
            bool hasNodeTheta = route.NodeThetas != null && route.NodeThetas.Count == coords.Count;
            bool hasEo = route.EdgeOrientations != null && route.EdgeOrientations.Count == coords.Count - 1;
            for (int i = 0; i < coords.Count; i++)
            {
                // theta 取該點沿路徑的切線方向 (弧度)；最後一點沿用前一段方向，若操作者指定終點朝向則優先使用
                int segmentIndex = i < coords.Count - 1 ? i : i - 1;
                double theta = Math.Atan2(coords[segmentIndex + 1].Y - coords[segmentIndex].Y, coords[segmentIndex + 1].X - coords[segmentIndex].X);
                if (hasEo && route.EdgeOrientations[segmentIndex].HasValue) theta = route.EdgeOrientations[segmentIndex].Value;
                if (hasNodeTheta && route.NodeThetas[i].HasValue) theta = route.NodeThetas[i].Value;
                if (i == coords.Count - 1 && route.EndTheta.HasValue) theta = route.EndTheta.Value;

                var nodePosition = ToVdaPosition(coords[i], theta, metersPerUnit);
                if (i == coords.Count - 1 && route.EndThetaIsVda && route.EndTheta.HasValue)
                    nodePosition.theta = NormalizeAngle(route.EndTheta.Value);
                if (i > 0)
                {
                    double incomingTheta = Math.Atan2(coords[i].Y - coords[i - 1].Y, coords[i].X - coords[i - 1].X);
                    if (hasEo && route.EdgeOrientations[i - 1].HasValue)
                        incomingTheta = route.EdgeOrientations[i - 1].Value;
                    if (NeedsHeadingAlignment(ToVdaTheta(incomingTheta), nodePosition.theta))
                        nodePosition.allowedDeviationTheta = 0;
                }
                var node = new VdaNode
                {
                    nodeId = nodeIds[i],
                    sequenceId = seqId++,
                    released = true,
                    nodePosition = nodePosition
                };
                if (i == 0) ApplyCurrentPose(node.nodePosition);
                // 一般中間點以 XY 容差連續導航；轉向點另以 allowedDeviationTheta=0 要求對準角度。
                if (i > 0 && i < coords.Count - 1)
                    node.nodePosition.allowedDeviationXY = WaypointDeviation;
                if (i == coords.Count - 1 && finalMove == VdaFinalMoveType.Dock)
                {
                    dockAction = VdaActionFactory.DockById(dockId);
                    node.actions.Add(dockAction);
                }
                else if (i == coords.Count - 1 && finalMove == VdaFinalMoveType.TranslateKeepingYaw && translateByAction)
                {
                    translateAction = VdaActionFactory.TranslateKeepingYaw(node.nodePosition.theta);
                    node.actions.Add(translateAction);
                }
                vdaOrder.nodes.Add(node);

                if (i < coords.Count - 1)
                {
                    double? eo = hasEo ? route.EdgeOrientations[i] : null;
                    if (eo.HasValue && _hasMapFrame) eo = NormalizeAngle(-eo.Value);
                    vdaOrder.edges.Add(new VdaEdge
                    {
                        edgeId = $"Edge_{nodeIds[i]}_{nodeIds[i + 1]}",
                        sequenceId = seqId++,
                        released = true,
                        startNodeId = nodeIds[i],
                        endNodeId = nodeIds[i + 1],
                        //orientation = eo,
                        //orientationType = eo.HasValue ? "GLOBAL" : null
                    });
                }
            }

            if (finalMove == VdaFinalMoveType.TranslateKeepingYaw && !translateByAction && vdaOrder.edges.Count > 0)
            {
                //var lastEdge = vdaOrder.edges[vdaOrder.edges.Count - 1];
                //lastEdge.orientation = vdaOrder.nodes[vdaOrder.nodes.Count - 1].nodePosition.theta;
                //lastEdge.orientationType = "GLOBAL";
            }

            string payload = JsonConvert.SerializeObject(vdaOrder, Formatting.None);
            LogPayload("TX", TopicCommandOrder, payload);

            // 先設定追蹤欄位再 Publish，避免 PUBACK 晚到時 state 被忽略
            LastOrderId = vdaOrder.orderId;
            LastOrderEndNodeId = nodeIds[nodeIds.Count - 1];
            _orderEndSequenceId = vdaOrder.nodes[vdaOrder.nodes.Count - 1].sequenceId;
            _orderFailureReason = null;
            _orderAccepted = _orderStarted = _orderCompleted = false;
            _orderNodeCount = vdaOrder.nodes.Count;
            _orderSentTime = DateTime.Now;
            _orderArrived = false;
            _pendingDockActionId = dockAction?.actionId;
            _pendingDockType = dockType;
            DockState = dockAction != null ? VdaDockState.Running : VdaDockState.None;
            if (dockAction != null) DockFailReason = null;
            LastFinalMove = finalMove;
            _pendingTranslateActionId = translateAction?.actionId;
            TranslateDone = false;
            TranslateFailed = false;
            TranslateFailReason = null;
            _trackOrderId = vdaOrder.orderId;
            _reportedOrderId = reportSystemStatus ? vdaOrder.orderId : null;
            _reportedOrderDestination = reportSystemStatus ? (string.IsNullOrEmpty(route.EndName) ? LastOrderEndNodeId : route.EndName) : null;
            var end = vdaOrder.nodes[vdaOrder.nodes.Count - 1].nodePosition;
            Log.Write(ModuleName, $"送出 Order {vdaOrder.orderId}：{route.StartName} → {route.EndName}，節點 {_orderNodeCount}，終點 X={end.x:F3} m, Y={end.y:F3} m");
            if (reportSystemStatus) Log.WriteSystemLog(ModuleName, $"MR 前往地圖目的地 {_reportedOrderDestination}");

            // Order 送出即視為離站，SELECT 先於車輛移動 ON
            UpdateE84Select("Order 移動中");
            bool sent = await mqttClient.SendAsync(TopicCommandOrder, payload).ConfigureAwait(false);
            if (!sent)
            {
                _trackOrderId = null;
                if (dockAction != null) DockState = VdaDockState.None;
                UpdateE84Select("Order 送出失敗");
                Log.WriteSystemLog(ModuleName, $"送出 Order {vdaOrder.orderId} 失敗 (MQTT)");
            }
            return sent;
        }

        /// <summary>
        /// 以 VDA 世界座標
        /// translateAction 非 null 時納入完成追蹤 (TranslateDone / TranslateFailed)。
        /// </summary>
        public async Task<bool> SendVdaOrderAsync(List<VdaNode> nodes, List<VdaEdge> edges, VdaAction translateAction = null)
        {
            if (mqttClient == null)
            {
                Log.WriteSystemLog("[MRControl] 發送 Order 失敗: MQTT 未初始化");
                return false;
            }
            if (nodes == null || nodes.Count == 0)
            {
                Log.WriteSystemLog("[MRControl] 發送 Order 失敗: 節點為空");
                return false;
            }
            edges = edges ?? new List<VdaEdge>();

            var vdaOrder = new VdaOrderMessage
            {
                headerId = NextVdaHeaderId(),
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                manufacturer = Manufacturer,
                serialNumber = SerialNumber,
                orderId = "ORD_" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                orderUpdateId = 0,
                nodes = nodes,
                edges = edges
            };
            for (int i = 0; i < nodes.Count; i++)
            {
                nodes[i].sequenceId = i * 2;
                if (i < edges.Count) edges[i].sequenceId = i * 2 + 1;
            }

            string payload = JsonConvert.SerializeObject(vdaOrder, Formatting.None);
            LogPayload("TX", TopicCommandOrder, payload);

            LastOrderId = vdaOrder.orderId;
            LastOrderEndNodeId = nodes[nodes.Count - 1].nodeId;
            _orderEndSequenceId = nodes[nodes.Count - 1].sequenceId;
            _orderFailureReason = null;
            _orderAccepted = _orderStarted = _orderCompleted = false;
            _orderNodeCount = nodes.Count;
            _orderSentTime = DateTime.Now;
            _orderArrived = false;
            _pendingDockActionId = null;
            _pendingDockType = null;
            if (DockState == VdaDockState.Running) DockState = VdaDockState.None;
            LastFinalMove = translateAction != null ? VdaFinalMoveType.TranslateKeepingYaw : VdaFinalMoveType.None;
            _pendingTranslateActionId = translateAction?.actionId;
            _extraTranslateActionIds = _nextExtraTranslateIds;
            _nextExtraTranslateIds = null;
            TranslateDone = false;
            TranslateFailed = false;
            TranslateFailReason = null;
            _trackOrderId = vdaOrder.orderId;
            _reportedOrderId = null;
            _reportedOrderDestination = null;
            var end = nodes[nodes.Count - 1].nodePosition;
            Log.Write(ModuleName, $"送出 Order {vdaOrder.orderId}：終點 {LastOrderEndNodeId}，節點 {_orderNodeCount}" + (end != null ? $"，X={end.x:F3} m, Y={end.y:F3} m" : ""));

            UpdateE84Select("Order 移動中");
            bool sent = await mqttClient.SendAsync(TopicCommandOrder, payload).ConfigureAwait(false);
            if (!sent)
            {
                _trackOrderId = null;
                UpdateE84Select("Order 送出失敗");
                Log.WriteSystemLog(ModuleName, $"送出 Order {vdaOrder.orderId} 失敗 (MQTT)");
            }
            return sent;
        }

        //=====Alarm=====
        private void ForwardAlarm(string Code, string Description)
        {
            Log.Write("Alarm " + Code + ": " + Description);
            if (Alarm != null)
                Alarm(Code, Description);
        }

        private void SendAlarm(int ALID)
        {
            ForwardAlarm(ALID.ToString(), AlarmTable.GetDescription(ALID));
        }

        // ===== Cycle
        private static double ReadDouble(string path, double def)
        {
            return double.TryParse(XML.Read("Setting", path, def.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : def;
        }

        private static VdaNode NewWorldNode(string nodeId, double x, double y, double theta, string mapId, double? devXY)
        {
            return new VdaNode
            {
                nodeId = nodeId,
                released = true,
                nodePosition = new VdaNodePosition
                {
                    x = x, y = y, theta = theta, mapId = mapId,
                    allowedDeviationXY = devXY,
                    allowedDeviationTheta = devXY.HasValue ? Math.PI : (double?)null
                }
            };
        }

        /// <summary>目前所在、需要 interaction chain 的站點 ID (null 表示不在站內)，由 CoreControl 進出站流程維護</summary>
        public string CurrentInteractionStation { get; set; }

        /// <summary>translate 路徑上的一個目標點 (世界座標 m；HeadingDeg 為終點 yaw，null 則沿用目前朝向)</summary>
        public class TranslateTarget
        {
            public double X, Y;
            public double? HeadingDeg;
        }

        /// <summary>以 translateKeepingYaw 平移到世界座標 (m) 的絕對位置 (單點)</summary>
        public Task<bool> SendTranslateOrderAsync(double targetX, double targetY, double? headingDeg = null)
        {
            return SendTranslatePathAsync(new List<TranslateTarget> { new TranslateTarget { X = targetX, Y = targetY, HeadingDeg = headingDeg } });
        }

        /// <summary>單一 Order 以目前 MR 位置為首 Node，依序執行掛在該 Node 上的多個 translateKeepingYaw Action</summary>
        public Task<bool> SendTranslatePathAsync(IList<TranslateTarget> targets)
        {
            var position = LastState?.agvPosition;
            if (position == null)
            {
                Log.WriteSystemLog(ModuleName, "Translate Order 失敗：尚未收到 MR 位置");
                return Task.FromResult(false);
            }
            if (targets == null || targets.Count == 0) return Task.FromResult(false);
            string mapId = XML.Read("Setting", "Setting/CycleTest/MapId", "Building_B");

            string startId = $"tmp_{SerialNumber}_start";
            var startNode = NewWorldNode(startId, position.x, position.y, position.theta, mapId, WaypointDeviation);
            var nodes = new List<VdaNode> { startNode };
            var actionIds = new List<string>();
            VdaAction lastAction = null;
            foreach (var target in targets)
            {
                double heading = target.HeadingDeg ?? position.theta * 180.0 / Math.PI;
                lastAction = VdaActionFactory.TranslateKeepingYaw(target.X, target.Y, "absolute", heading, mapId, true);
                startNode.actions.Add(lastAction);
                actionIds.Add(lastAction.actionId);
            }
            actionIds.Remove(lastAction.actionId);
            _nextExtraTranslateIds = actionIds.Count > 0 ? actionIds : null;
            return SendVdaOrderAsync(nodes, new List<VdaEdge>(), lastAction);
        }

        // ==========================================
        // 地圖座標 → VDA 世界座標
        // ==========================================
        private bool _hasMapFrame;
        private double _mapMinX;
        private double _mapMaxY;
        private double _metersPerUnit = 1.0;

        /// <summary>最後一筆成功送出的 VDA orderId</summary>
        public string LastOrderId { get; private set; }
        /// <summary>最後一筆 Order 的終點 nodeId</summary>
        public string LastOrderEndNodeId { get; private set; }
        /// <summary>最新一筆 VDA state</summary>
        public VdaStateMessage LastState { get; private set; }

        /// <summary>設定地圖座標與世界座標的轉換 (地圖影像 Y 向下，世界座標原點在左下)</summary>
        public void SetMapFrame(double metersPerUnit, double mapMinX, double mapMaxY)
        {
            _metersPerUnit = metersPerUnit;
            _mapMinX = mapMinX;
            _mapMaxY = mapMaxY;
            _hasMapFrame = true;
        }

        private VdaNodePosition ToVdaPosition(PointF point, double mapTheta, double metersPerUnit)
        {
            if (!_hasMapFrame)
                return new VdaNodePosition { x = point.X * metersPerUnit, y = point.Y * metersPerUnit, theta = ToVdaTheta(mapTheta), mapId = MapId };
            return new VdaNodePosition
            {
                x = (point.X - _mapMinX) * metersPerUnit,
                y = (_mapMaxY - point.Y) * metersPerUnit,
                theta = ToVdaTheta(mapTheta),
                mapId = MapId
            };
        }

        private double ToVdaTheta(double mapTheta)
        {
            return _hasMapFrame ? NormalizeAngle(-mapTheta) : mapTheta;
        }

        private static bool NeedsHeadingAlignment(double incomingTheta, double targetTheta)
        {
            const double toleranceRad = 0.001;
            return Math.Abs(NormalizeAngle(targetTheta - incomingTheta)) > toleranceRad;
        }

        private static double NormalizeAngle(double angle)
        {
            while (angle > Math.PI) angle -= 2 * Math.PI;
            while (angle < -Math.PI) angle += 2 * Math.PI;
            return angle;
        }

        /// <summary>Order 起點改用 MR 目前實際位姿，避免格點化座標或路徑方向與 MR 位置不一致</summary>
        private void ApplyCurrentPose(VdaNodePosition start)
        {
            var pose = LastState?.agvPosition;
            if (start == null || pose == null || !pose.positionInitialized) return;
            double dist = Math.Sqrt((pose.x - start.x) * (pose.x - start.x) + (pose.y - start.y) * (pose.y - start.y));
            if (dist > 0.3)
            {
                Log.Write(ModuleName, $"Order 起點與 MR 位置相差 {dist:F3} m (規劃 X={start.x:F3}, Y={start.y:F3}；MR X={pose.x:F3}, Y={pose.y:F3})，改用 MR 位置");
                Log.WriteSystemLog(ModuleName, $"規劃起點與 MR 位置不同，已採用 MR 目前位置（差距 {dist:F3} 公尺）");
            }
            start.x = pose.x;
            start.y = pose.y;
            start.theta = NormalizeAngle(pose.theta);
        }

        /// <summary>派送路徑並回傳是否送出成功 (供背景流程使用)</summary>
        public Task<bool> DispatchRouteAsync(MapRouteData route)
        {
            return SendVdaOrderAsync(route, _metersPerUnit, route.DockId, route.DockType);
        }

        /// <summary>派送路徑並等待 Order 完成 (到站 + Dock/Translate 完成)。失敗、逾時回傳 false</summary>
        public async Task<bool> MoveAsync(MapRouteData route, int timeoutMs = 300000)
        {
            var tcs = new TaskCompletionSource<bool>();
            bool sent = false;
            Action<string> handler = id =>
            {
                if (sent && id == _trackOrderId)
                    tcs.TrySetResult(true);
            };
            OnOrderCompleted += handler;
            try
            {
                if (!await DispatchRouteAsync(route).ConfigureAwait(false))
                    return false;
                sent = true;

                int waited = 0;
                while (!tcs.Task.IsCompleted && waited < timeoutMs)
                {
                    if (OrderFailureReason != null || DockState == VdaDockState.Failed || TranslateFailed)
                        return false;
                    await Task.Delay(100).ConfigureAwait(false);
                    waited += 100;
                }
                return OrderFailureReason == null && tcs.Task.IsCompleted && tcs.Task.Result;
            }
            finally
            {
                OnOrderCompleted -= handler;
            }
        }

        /// <summary>
        /// Core RouteDispatch 事件處理
        /// </summary>
        public async void DispatchRoute(MapRouteData route)
        {
            try
            {
                await SendVdaOrderAsync(route, _metersPerUnit, route.DockId, route.DockType, reportSystemStatus: true);
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, $"派送路徑例外: {ex.Message}");
            }
        }

        /// <summary>
        /// 將 JSON payload 縮排後寫入 log (多行，便於閱讀)；非 JSON 則原樣輸出。
        /// </summary>
        private void LogPayload(string direction, string topic, string payload)
        {
            if (!_topicLogs.TryGetValue(topic, out var topicLog)) return;
            string body;
            try
            {
                body = Newtonsoft.Json.Linq.JToken.Parse(payload).ToString(Formatting.Indented);
            }
            catch
            {
                body = payload;
            }
            topicLog.WriteFile(direction, $"Topic={topic}{Environment.NewLine}{body}");
        }

        /// <summary>
        /// 發送 VDA 5050 標準 InstantActions 即時動作指令 (對應 TopicCommandInstantActions)
        /// </summary>
        /// <param name="actionId">動作唯一識別碼</param>
        /// <param name="actionType">動作類型 (如: cancelOrder, pause, resume)</param>
        /// <returns>發送是否成功</returns>
        public async Task<bool> SendVdaInstantActionsAsync(string actionId, string actionType)
        {
            if (mqttClient == null)
            {
                Log.WriteSystemLog($"[MRControl] 發送 InstantActions 失敗: MQTT 未初始化");
                return false;
            }

            // 使用強型別 VdaInstantActionsMessage
            var instantActionsCmd = new VdaInstantActionsMessage
            {
                headerId = NextVdaHeaderId(),
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                manufacturer = Manufacturer,
                serialNumber = SerialNumber
            };

            // 加入動作
            instantActionsCmd.actions.Add(new VdaAction
            {
                actionId = actionId,
                actionType = actionType,
                blockingType = "HARD" // 即時動作通常不阻擋當前路徑運算，依需求可改為 HARD 或 SOFT
            });

            string topic = TopicCommandInstantActions;
            string payload = JsonConvert.SerializeObject(instantActionsCmd, Formatting.None);
            LogPayload("InstantActions", topic, payload);

            bool actionSent = await mqttClient.SendAsync(topic, payload).ConfigureAwait(false);
            if (actionSent && string.Equals(actionType, "cancelOrder", StringComparison.OrdinalIgnoreCase))
            {
                // Order 已取消，不再追蹤到站，避免 SELECT 停在 ON
                _orderCompleted = true;
                UpdateE84Select("Order 已取消");
            }
            return actionSent;
        }

        // ==========================================
        // MQTT 訊息接收與路由處理 (Event 3.5.4 & 3.5.2)
        // ==========================================
        private void OnMqttMessageReceived(string topic, string payload)
        {
            //LogPayload("RX", topic, payload);
            try
            {
                // UI 已建立走 UI 執行緒；否則丟 ThreadPool，絕不在 MQTTnet 接收執行緒同步處理 (避免卡住 PUBACK)
                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(new Action(() => ProcessMessage(topic, payload)));
                else
                    System.Threading.ThreadPool.QueueUserWorkItem(_ => ProcessMessage(topic, payload));
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog($"[MRControl] 處理訊息例外: {ex.Message}");
            }
        }

        private readonly Dictionary<string, AML_LogPage> _topicLogs = new Dictionary<string, AML_LogPage>();
        private AML_LogPage _stateIdleLog;

        /// <summary>靜止判斷：(Vx, Vy) 皆為 0；無 velocity 時以 !driving 判斷</summary>
        private static bool IsStationary(VdaStateMessage st)
        {
            if (st.velocity != null)
                return Math.Abs(st.velocity.vx) < 1e-4 && Math.Abs(st.velocity.vy) < 1e-4;
            return !st.driving;
        }

        private void ProcessMessage(string topic, string payload)
        {
            try
            {
                ProcessMessageCore(topic, payload);
            }
            catch (Exception ex)
            {
                LogOnceError($"[MRControl] 處理 {topic} 例外: {ex.Message}");
            }
        }

        private string _lastParseError;
        private void LogOnceError(string msg)
        {
            if (_lastParseError == msg) return;
            _lastParseError = msg;
            Log.WriteSystemLog(ModuleName, msg);
        }

        /// <summary>解析 VDA state；失敗時補上字串結尾引號再試一次</summary>
        private bool TryParseState(string payload, out VdaStateMessage state)
        {
            state = null;
            try { state = JsonConvert.DeserializeObject<VdaStateMessage>(payload); return state != null; }
            catch (JsonException) { }
            try
            {
                state = JsonConvert.DeserializeObject<VdaStateMessage>(RepairJson(payload));
                if (state != null) LogOnceError("[MRControl] State JSON 格式錯誤，已修補後解析");
                return state != null;
            }
            catch (JsonException ex)
            {
                LogOnceError($"[MRControl] State JSON 解析失敗，略過: {ex.Message}");
                return false;
            }
        }

        private static readonly System.Text.RegularExpressions.Regex UnterminatedString =
            new System.Text.RegularExpressions.Regex("^(\\s*\"[^\"]*\"\\s*:\\s*\"[^\"]*?)(,?)\\s*$", System.Text.RegularExpressions.RegexOptions.Compiled);

        /// <summary>逐行修補 `"key": "值` 沒有收尾引號的情況 (MR 一行一個欄位)</summary>
        private static string RepairJson(string payload)
        {
            var lines = payload.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                var match = UnterminatedString.Match(lines[i]);
                if (match.Success)
                    lines[i] = match.Groups[1].Value + "\"" + match.Groups[2].Value;
            }
            return string.Join("\n", lines);
        }

        private void ProcessMessageCore(string topic, string payload)
        {
            VdaStateMessage stateReport = null;
            bool stateParsed = topic == TopicReportState && TryParseState(payload, out stateReport);

            if (_topicLogs.TryGetValue(topic, out var topicLog))
            {
                string body;
                try { body = Newtonsoft.Json.Linq.JToken.Parse(payload).ToString(Formatting.Indented); }
                catch { body = payload; }
                if (stateParsed && _stateIdleLog != null && IsStationary(stateReport))
                    topicLog = _stateIdleLog;
                topicLog.WriteFile("RX", $"Topic={topic}{Environment.NewLine}{body}");
            }

            // 判斷是否為此機器人的主題
            switch (topic)
            {
                case string t when t == TopicReportMissionStatus:
                    var locationStatus = JsonConvert.DeserializeObject<MissionStatusReport>(payload);
                    if (locationStatus != null)
                    {
                        Log.Write(ModuleName, $"收到任務狀態: {locationStatus.MissionId}, 狀態碼 {locationStatus.MissionStatusCode}");
                        UpdateMissionStatusUI(locationStatus);
                        OnMissionStatusUpdated?.Invoke(locationStatus);
                    }
                    break;
                case string t when t == TopicReportRobotLoc:
                    var locationReport = JsonConvert.DeserializeObject<RobotLocationReport>(payload);
                    if (locationReport != null)
                    {
                        UpdateLocationUI(locationReport);
                        OnRobotLocationUpdated?.Invoke(locationReport);
                    }
                    break;
                case string t when t == TopicReportState:
                    if (stateParsed)
                    {
                        LogStateTransitions(stateReport);
                        LastState = stateReport;
                        UpdateStateUI(stateReport);
                        TrackOrderState(stateReport);
                        UpdateE84Select(null);
                        OnVdaStateUpdated?.Invoke(stateReport);
                    }
                    break;
                case string t when t == TopicReportVisualization:
                    var visReport = JsonConvert.DeserializeObject<VdaVisualizationMessage>(payload);
                    if (visReport?.agvPosition != null)
                    {
                        Position_X = visReport.agvPosition.x;
                        Position_Y = visReport.agvPosition.y;
                        Theta = visReport.agvPosition.theta;
                        if (!string.IsNullOrEmpty(visReport.agvPosition.mapId))
                            lblMapIdVal.Text = visReport.agvPosition.mapId;
                        OnPoseUpdated?.Invoke(Position_X, Position_Y, Theta);
                    }
                    break;
                case string t when t == TopicReportConnection:
                    var connReport = JsonConvert.DeserializeObject<VdaConnectionMessage>(payload);
                    if (connReport != null)
                        UpdateConnectionUI(connReport);
                    break;
                case string t when t == TopicReportFactsheet:
                    UpdateFactsheetUI(payload);
                    break;
                default:
                    Log.Write(ModuleName, $"收到未知主題訊息: Topic={topic}, Payload={payload}");
                    Log.WriteSystemLog(ModuleName, $"MR 收到未知通訊主題：{topic}");
                    return;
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
        }

        private void UpdateLocationUI(RobotLocationReport report)
        {
            lblPosXVal.Text = $"{report.RobotPosX:F2}";
            lblPosYVal.Text = $"{report.RobotPosY:F2}";
            lblThetaVal.Text = $"{report.RobotTheta:F1}°";
            lblMapIdVal.Text = report.MapId ?? "-";
            lblCurrentPointVal.Text = report.CurrentPoint ?? "-";
        }

        private void UpdateStateUI(VdaStateMessage stateMsg)
        {
            if (stateMsg?.agvPosition != null)
            {
                Position_X = stateMsg.agvPosition.x;
                Position_Y = stateMsg.agvPosition.y;
                Theta = stateMsg.agvPosition.theta; // 順便取得車頭角度（若需要）

                OnPoseUpdated?.Invoke(Position_X, Position_Y, Theta);

                lblMapIdVal.Text = string.IsNullOrEmpty(stateMsg.agvPosition.mapId) ? "-" : stateMsg.agvPosition.mapId;
            }
            if (stateMsg == null) return;

            // Mission / Order
            lblMissionIdVal.Text = string.IsNullOrEmpty(stateMsg.orderId) ? "-" : $"{stateMsg.orderId} (#{stateMsg.orderUpdateId})";
            lblMissionStatusVal.Text = $"{stateMsg.operatingMode} / {(stateMsg.paused ? "Paused" : stateMsg.driving ? "Driving" : "Idle")}";
            lblCurrentPointVal.Text = string.IsNullOrEmpty(stateMsg.lastNodeId) ? "-" : $"{stateMsg.lastNodeId} (seq {stateMsg.lastNodeSequenceId})";
            lblStartPointVal.Text = lblCurrentPointVal.Text;
            var nextNode = stateMsg.nodeStates != null && stateMsg.nodeStates.Count > 0 ? stateMsg.nodeStates[stateMsg.nodeStates.Count - 1] : null;
            lblCurrentTargetVal.Text = nextNode != null ? nextNode.nodeId : "-";

            // Temperature 欄位沿用既有行為顯示 Distance (既存命名與實際用途不符，暫不在此次調整範圍內修正)
            lblTemperatureTitle.Text = "Distance :";
            lblTemperatureVal.Text = $"{stateMsg.distanceSinceLastNode:F2} m (since last node)";

            // Battery
            if (stateMsg.batteryState != null)
            {
                var battery = stateMsg.batteryState;
                lblBatteryVal.Text = $"{battery.batteryCharge:F1} % / {battery.batteryVoltage:F1} V / {battery.current:F2} A / Health {battery.batteryHealth} %";
                lblBatteryVal.ForeColor = battery.batteryCharge < 20 ? Color.OrangeRed : battery.batteryCharge < 50 ? Color.DarkOrange : Color.ForestGreen;
                lblChargingVal.Text = battery.charging ? "● Charging" : "● Not Charging";
                lblChargingVal.ForeColor = battery.charging ? Color.DodgerBlue : SystemColors.ControlText;
            }

            // Errors
            if (stateMsg.errors == null || stateMsg.errors.Count == 0)
            {
                lblErrorCodeVal.Text = "None";
                lblErrorCodeVal.ForeColor = Color.ForestGreen;
            }
            else
            {
                var error = stateMsg.errors[0];
                lblErrorCodeVal.Text = $"[{error.errorLevel}] {error.errorType}" + (stateMsg.errors.Count > 1 ? $" (+{stateMsg.errors.Count - 1})" : "");
                lblErrorCodeVal.ForeColor = error.errorLevel == "FATAL" ? Color.Red : Color.DarkOrange;
            }

            if (!string.IsNullOrEmpty(stateMsg.serialNumber))
                lblMrNumberVal.Text = $"{stateMsg.manufacturer} / {stateMsg.serialNumber}";
        }

        private string _lastConnectionState;
        private bool _hasConnectionState;

        private void UpdateConnectionUI(VdaConnectionMessage conn)
        {
            string state = string.IsNullOrWhiteSpace(conn.connectionState) ? "-" : conn.connectionState.Trim();
            lblTopicStatusVal.Text = $"MR {state}";
            lblTopicStatusVal.ForeColor = state == "ONLINE" ? Color.LimeGreen : Color.OrangeRed;
            if (!_hasConnectionState || !string.Equals(_lastConnectionState, state, StringComparison.Ordinal))
            {
                _hasConnectionState = true;
                _lastConnectionState = state;
                string message;
                switch (state)
                {
                    case "ONLINE": message = "MR 已上線"; break;
                    case "OFFLINE": message = "MR 已離線"; break;
                    case "CONNECTIONBROKEN": message = "MR 連線中斷"; break;
                    default: message = "MR 連線狀態未知：" + state; break;
                }
                Log.WriteSystemLog(ModuleName, message);
            }
        }

        private void UpdateFactsheetUI(string payload)
        {
            try
            {
                var fs = Newtonsoft.Json.Linq.JObject.Parse(payload);
                string serial = (string)fs["serialNumber"];
                string manufacturer = (string)fs["manufacturer"];
                string series = (string)fs.SelectToken("typeSpecification.seriesName");
                if (!string.IsNullOrEmpty(serial))
                    lblMrNumberVal.Text = $"{manufacturer} / {serial}";
                string version = (string)fs["version"];
                lblFirmwareVal.Text = string.IsNullOrEmpty(series) ? (version ?? "-") : $"{series} (VDA {version})";
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog($"[MRControl] Factsheet 解析失敗: {ex.Message}");
            }
        }

        // ==========================================
        // Order 生命週期追蹤：只在狀態轉換時寫 System log (即時座標等明細寫在 State topic log)
        // ==========================================
        private string _trackOrderId;
        private string _reportedOrderId;
        private string _reportedOrderDestination;
        private bool _orderAccepted;
        private bool _orderStarted;
        private bool _orderCompleted;
        private int _orderNodeCount;
        private int _orderEndSequenceId;
        private volatile string _orderFailureReason;
        /// <summary>最後一筆追蹤中 Order 的致命錯誤，送出新 Order 時清除。</summary>
        public string OrderFailureReason => _orderFailureReason;
        private DateTime _orderSentTime;
        private bool _orderArrived;
        private string _pendingDockActionId;
        private string _pendingDockType;

        /// <summary>中間點及 translate 起點的 allowedDeviationXY (Setting/MQTT/WaypointDeviation，預設 0.1 m)</summary>
        public double WaypointDeviation { get; set; } = 0.1;
        /// <summary>Undock 等待逾時 (Setting/MQTT/UndockTimeoutMs，預設 60000 ms)</summary>
        public int UndockTimeoutMs { get; set; } = 60000;
        /// <summary>Dock 狀態</summary>
        public VdaDockState DockState { get; private set; } = VdaDockState.None;
        /// <summary>目前 Dock 的 station type (undock_robot dock_type)</summary>
        public string CurrentDockType { get; private set; }
        /// <summary>最近一次 Dock 失敗原因</summary>
        public string DockFailReason { get; private set; }

        private string _pendingTranslateActionId;
        private List<string> _extraTranslateActionIds;
        private List<string> _nextExtraTranslateIds;
        /// <summary>平移下發方式 (Setting/MQTT/TranslateMode)：EdgeOrientation 或 Action</summary>
        public string TranslateMode { get; set; } = "EdgeOrientation";
        /// <summary>最後一筆 Order 的終點最後一動</summary>
        public VdaFinalMoveType LastFinalMove { get; private set; } = VdaFinalMoveType.None;
        /// <summary>最後一筆 Order 的 translateKeepingYaw 是否完成</summary>
        public bool TranslateDone { get; private set; }
        /// <summary>最後一筆 Order 的 translateKeepingYaw 是否失敗</summary>
        public bool TranslateFailed { get; private set; }
        /// <summary>最近一次平移失敗原因</summary>
        public string TranslateFailReason { get; private set; }

        /// <summary>目前 Order 完成 (MR 已到達終點並停止)，參數為 orderId</summary>
        public event Action<string> OnOrderCompleted;

        private void TrackOrderState(VdaStateMessage st)
        {
            if (string.IsNullOrEmpty(_trackOrderId) || _orderCompleted) return;
            if (st.orderId != _trackOrderId) return;

            var fatalError = st.errors?.Find(error => error != null &&
                string.Equals(error.errorLevel, "FATAL", StringComparison.OrdinalIgnoreCase));
            if (fatalError != null)
            {
                _orderFailureReason = $"{fatalError.errorType} ({fatalError.errorLevel}) {fatalError.errorDescription}";
                _orderCompleted = true;
                Log.Write(ModuleName, $"Order {_trackOrderId} 失敗：{_orderFailureReason}");
                Log.WriteSystemLog(ModuleName, $"MR Order {_trackOrderId} 失敗：{_orderFailureReason}");
                WriteStateSeparator($"==================== Order {_trackOrderId} END (FATAL) ====================");
                return;
            }

            int remain = st.nodeStates?.Count ?? 0;
            if (!_orderAccepted)
            {
                _orderAccepted = true;
                WriteStateSeparator($"==================== Order {_trackOrderId} START ====================");
                Log.Write(ModuleName, $"MR 已接收 Order {_trackOrderId}");
            }
            if (!_orderStarted && st.driving)
            {
                _orderStarted = true;
                Log.Write(ModuleName, $"MR 開始移動 (Order {_trackOrderId})");
            }
            if (!_orderArrived && st.nodeStates != null && remain == 0 && !st.driving
                && st.lastNodeId == LastOrderEndNodeId && st.lastNodeSequenceId == _orderEndSequenceId)
            {
                _orderArrived = true;
                double sec = (DateTime.Now - _orderSentTime).TotalSeconds;
                var position = st.agvPosition;
                string pos = position != null ? $"，位置 X={position.x:F3} m, Y={position.y:F3} m, θ={position.theta * 180.0 / Math.PI:F1}°" : "";
                Log.Write(ModuleName, $"MR 到達終點 {st.lastNodeId} (Order {_trackOrderId})，耗時 {sec:F1} s{pos}");
            }

            if (!string.IsNullOrEmpty(_pendingDockActionId) && DockState == VdaDockState.Running)
            {
                var actionState = st.actionStates?.Find(x => x.actionId == _pendingDockActionId);
                if (actionState != null && actionState.actionStatus == "FINISHED")
                {
                    DockState = VdaDockState.Docked;
                    CurrentDockType = _pendingDockType;
                    Log.Write(ModuleName, $"Dock 完成 (Order {_trackOrderId}, action {_pendingDockActionId})");
                }
                else if (actionState != null && actionState.actionStatus == "FAILED")
                {
                    DockState = VdaDockState.Failed;
                    DockFailReason = actionState.resultDescription;
                    _orderCompleted = true;
                    Log.Write(ModuleName, $"Dock 失敗 (Order {_trackOrderId})：{actionState.resultDescription}");
                    Log.WriteSystemLog(ModuleName, $"MR 對接失敗：{actionState.resultDescription}");
                    WriteStateSeparator($"==================== Order {_trackOrderId} END (DOCK FAILED) ====================");
                    SendAlarm(AlarmTable.MRDockFail);
                    return;
                }
            }

            if (_extraTranslateActionIds != null && !TranslateDone && !TranslateFailed)
            {
                foreach (var extraId in _extraTranslateActionIds)
                {
                    var extraState = st.actionStates?.Find(x => x.actionId == extraId);
                    if (extraState == null || extraState.actionStatus != "FAILED") continue;
                    TranslateFailed = true;
                    TranslateFailReason = extraState.resultDescription;
                    _orderCompleted = true;
                    Log.Write(ModuleName, $"translateKeepingYaw 失敗 (Order {_trackOrderId}, action {extraId})：{extraState.resultDescription}");
                    Log.WriteSystemLog(ModuleName, $"MR 平移失敗：{extraState.resultDescription}");
                    WriteStateSeparator($"==================== Order {_trackOrderId} END (TRANSLATE FAILED) ====================");
                    SendAlarm(AlarmTable.MRTranslateFail);
                    return;
                }
            }

            if (!string.IsNullOrEmpty(_pendingTranslateActionId) && !TranslateDone)
            {
                var actionState = st.actionStates?.Find(x => x.actionId == _pendingTranslateActionId);
                if (actionState != null && actionState.actionStatus == "FINISHED"
                    && (_extraTranslateActionIds == null || _extraTranslateActionIds.TrueForAll(id => st.actionStates?.Find(x => x.actionId == id)?.actionStatus == "FINISHED")))
                {
                    TranslateDone = true;
                    Log.Write(ModuleName, $"translateKeepingYaw 完成 (Order {_trackOrderId}, action {_pendingTranslateActionId})");
                }
                else if (actionState != null && actionState.actionStatus == "FAILED")
                {
                    TranslateFailed = true;
                    TranslateFailReason = actionState.resultDescription;
                    _orderCompleted = true;
                    Log.Write(ModuleName, $"translateKeepingYaw 失敗 (Order {_trackOrderId})：{actionState.resultDescription}");
                    Log.WriteSystemLog(ModuleName, $"MR 平移失敗：{actionState.resultDescription}");
                    WriteStateSeparator($"==================== Order {_trackOrderId} END (TRANSLATE FAILED) ====================");
                    SendAlarm(AlarmTable.MRTranslateFail);
                    return;
                }
            }

            bool dockDone = string.IsNullOrEmpty(_pendingDockActionId) || DockState == VdaDockState.Docked;
            bool translateDone = string.IsNullOrEmpty(_pendingTranslateActionId) || TranslateDone;
            bool actionsDone = st.actionStates == null || st.actionStates.TrueForAll(action => action == null
                || string.Equals(action.actionStatus, "FINISHED", StringComparison.OrdinalIgnoreCase));
            if (_orderArrived && dockDone && translateDone && actionsDone)
            {
                if (LastFinalMove == VdaFinalMoveType.TranslateKeepingYaw) TranslateDone = true;
                _orderCompleted = true;
                Log.Write(ModuleName, $"MR 已完成 Order {_trackOrderId}");
                if (_reportedOrderId == _trackOrderId)
                    Log.WriteSystemLog(ModuleName, $"MR 已到達地圖目的地 {_reportedOrderDestination}");
                WriteStateSeparator($"==================== Order {_trackOrderId} END (COMPLETED) ====================");
                OnOrderCompleted?.Invoke(_trackOrderId);
            }
        }

        /// <summary>於 State / StateIdle log 寫入 Order 區隔線</summary>
        private void WriteStateSeparator(string text)
        {
            if (_topicLogs.TryGetValue(TopicReportState, out var stateLog))
                stateLog.WriteFile("====", text);
            _stateIdleLog?.WriteFile("====", text);
        }

        private VdaStateMessage _prevState;

        /// <summary>比對狀態，細節寫入 MR log，異常變化另外通知操作人員。</summary>
        private void LogStateTransitions(VdaStateMessage st)
        {
            var prev = _prevState;
            _prevState = st;
            if (prev == null)
                Log.Write(ModuleName, $"[State] 初始: orderId={st.orderId}, lastNodeId={st.lastNodeId}, driving={st.driving}, operatingMode={st.operatingMode}");
            else
            {
                if (prev.orderId != st.orderId)
                    Log.Write(ModuleName, $"[State] orderId: {prev.orderId} → {st.orderId}");
                if (prev.lastNodeId != st.lastNodeId)
                    Log.Write(ModuleName, $"[State] lastNodeId: {prev.lastNodeId} → {st.lastNodeId}");
                if (prev.driving != st.driving)
                    Log.Write(ModuleName, $"[State] driving: {prev.driving} → {st.driving}");
                if (prev.operatingMode != st.operatingMode)
                    Log.Write(ModuleName, $"[State] operatingMode: {prev.operatingMode} → {st.operatingMode}");

                var prevActions = new Dictionary<string, string>();
                foreach (var actionState in prev.actionStates ?? new List<VdaActionState>())
                    if (actionState?.actionId != null) prevActions[actionState.actionId] = actionState.actionStatus;
                foreach (var actionState in st.actionStates ?? new List<VdaActionState>())
                {
                    if (actionState?.actionId == null) continue;
                    prevActions.TryGetValue(actionState.actionId, out var old);
                    if (old != actionState.actionStatus)
                        Log.Write(ModuleName, $"[State] action {actionState.actionType}({actionState.actionId}): {old ?? "-"} → {actionState.actionStatus}");
                }
            }

            var prevErrors = new HashSet<string>();
            foreach (var error in prev?.errors ?? new List<VdaError>())
                if (error != null) prevErrors.Add($"{error.errorType}|{error.errorLevel}");
            var curErrors = new HashSet<string>();
            foreach (var error in st.errors ?? new List<VdaError>())
            {
                if (error == null) continue;
                string key = $"{error.errorType}|{error.errorLevel}";
                if (curErrors.Add(key) && !prevErrors.Contains(key))
                {
                    Log.Write(ModuleName, $"[State] Error 出現: {error.errorType} ({error.errorLevel}) {error.errorDescription}");
                    Log.WriteSystemLog(ModuleName, $"MR 發生異常：{error.errorType} ({error.errorLevel}) {error.errorDescription}");
                }
            }
            foreach (var key in prevErrors)
                if (!curErrors.Contains(key))
                {
                    Log.Write(ModuleName, $"[State] Error 消失: {key.Replace("|", " (")})");
                    Log.WriteSystemLog(ModuleName, $"MR 異常已解除：{key.Replace("|", " (")})");
                }
        }

        /// <summary>目前是否仍在 Dock 狀態 (下一趟出發前需 Undock)</summary>
        public bool IsDocked => DockState == VdaDockState.Docked;

        /// <summary>MR 是否移動中 (driving 或速度不為 0)；尚未收到 State 為 false</summary>
        public bool IsMoving
        {
            get
            {
                var state = LastState;
                return state != null && (state.driving || !IsStationary(state));
            }
        }

        /// <summary>車上 UR 手臂 (Socket)</summary>
        public UR_Robot UR => urRobot1;
        public MR_Buffer Buffer => mrBuffer1;

        public void Shutdown()
        {
            try { urRobot1?.Shutdown(); } catch { }
            try { mqttClient?.DisconnectAsync().Wait(2000); } catch { }
            try { mqttClient?.Dispose(); } catch { }
        }

        // ==========================================
        // E84 交握 (Robot 動作前先完成交握)
        // ==========================================
        /// <summary>E84 模組 (#1 為標準交握，#2 為儲位 STN/VALID2/GO2)；所有操作統一由 e84Panel1 進入，本屬性僅轉傳底層唯一實例供既有外部呼叫端 (CoreControl 等) 讀取使用</summary>
        public E84_Cantops E84Cantops { get { return e84Panel1.E84Cantops; } }
        private const int E84Index = 0;

        /// <summary>取料(Unload)交握：回傳 true 表示 E84 Ready (L/U_REQ、READY 已完成)，可開始 Robot 動作</summary>
        public Task<bool> E84UnloadStartAsync(int station)
        {
            return e84Panel1.UnloadStartAsync(E84Index, station);
        }

        /// <summary>放料(Load)交握：回傳 true 表示 E84 Ready</summary>
        public Task<bool> E84LoadStartAsync(int station)
        {
            return e84Panel1.LoadStartAsync(E84Index, station);
        }

        /// <summary>連續取放(Swap)：先取料再放料，CONT 由 E84 狀態機管理。回傳 true 表示取料輪 E84 Ready</summary>
        public Task<bool> E84SwapStartAsync(int unloadStation, int loadStation)
        {
            return e84Panel1.SwapStartAsync(E84Index, unloadStation, loadStation);
        }

        /// <summary>Robot 要開始動作時呼叫 (BUSY ON)</summary>
        public Task<bool> E84TransferStartAsync()
        {
            return e84Panel1.TransferStartAsync(E84Index);
        }

        /// <summary>Robot 動作完成後呼叫 (BUSY OFF、COMPT ON)</summary>
        public Task<bool> E84TransferFinishAsync()
        {
            return e84Panel1.TransferFinishAsync(E84Index);
        }

        /// <summary>已完成 Carrier 偵測 (Present Sensor 變化，L/U_REQ OFF)</summary>
        public bool E84CarrierDone()
        {
            return e84Panel1.TransferCarrierCheck(E84Index);
        }

        /// <summary>E84 RS232 設定。SELECT 共用，一律 SELECT ON -> 設定全部 E84 -> SELECT OFF</summary>
        public Task<bool> E84SetChannelAsync(int index)
        {
            return e84Panel1.SetChannelAsync(index);
        }

        public Task<bool> E84SetChannelAllAsync()
        {
            return e84Panel1.SetChannelAllAsync();
        }

        public Task<bool> E84ClearOutputsExceptSelectAsync()
        {
            return e84Panel1.ClearOutputsExceptSelectAsync();
        }

        /// <summary>依站點切換各 E84 的 RS232 ID/CH (mr_station.e84_1_id / e84_1_ch、e84_2_id / e84_2_ch)，同一次 SELECT ON 內整組設定</summary>
        public Task<bool> E84SetStationChannelsAsync(string[] ids, int?[] chs)
        {
            return e84Panel1.SetStationChannelsAsync(ids, chs);
        }

        public Task<bool> E84SetSelectAllAsync(bool on)
        {
            return e84Panel1.SetSelectAllAsync(on);
        }

        // ==========================================
        // E84 SELECT 隨 MR 移動同步 (SELECT ON = E84 不可交握，行走/人員操作期間必須 ON)
        // ==========================================
        /// <summary>是否讓 SELECT 隨 Order 與 operatingMode 同步 (Core 依 E84Enable 設定)</summary>
        public bool E84SelectFollowMove { get; set; }

        private volatile bool _e84SelectStationEnabled = true;
        /// <summary>MR 目前所在站點的 SQL e84_enable (充電站為 0 → SELECT 不 ON)；未知站點預設 true</summary>
        public bool E84SelectStationEnabled
        {
            get { return _e84SelectStationEnabled; }
            set
            {
                if (_e84SelectStationEnabled == value) return;
                _e84SelectStationEnabled = value;
                UpdateE84Select(value ? "站點 e84_enable=1" : "站點 e84_enable=0");
            }
        }
        private readonly object _e84SelectSync = new object();
        private bool _e84SelectDesired;
        private bool _e84SelectApplied;
        private bool _e84SelectApplying;

        /// <summary>
        /// VDA5050 state.operatingMode：AUTOMATIC / SEMIAUTOMATIC 仍由 master control 派工；
        /// MANUAL (人員手動操作)、SERVICE、TEACHIN 皆為 master control 不接管，車輛可能被人員移動
        /// </summary>
        public static bool IsManualOperation(VdaStateMessage state)
        {
            string mode = state?.operatingMode;
            return string.Equals(mode, "MANUAL", StringComparison.OrdinalIgnoreCase)
                || string.Equals(mode, "SERVICE", StringComparison.OrdinalIgnoreCase)
                || string.Equals(mode, "TEACHIN", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Order 進行中 (已送出且未到站/失敗/取消) 或人員操作時 SELECT ON；到站且回到 AUTOMATIC 才 OFF。只在需求變化時才寫 ADAM</summary>
        private void UpdateE84Select(string reason)
        {
            if (!E84SelectFollowMove || e84Panel1.E84Cantops == null) return;
            bool orderTravel = !string.IsNullOrEmpty(_trackOrderId) && !_orderCompleted;
            var state = LastState;
            bool manual = IsManualOperation(state);
            bool desired = _e84SelectStationEnabled && (orderTravel || manual);
            if (reason == null)
                reason = manual ? "人員操作 operatingMode=" + state.operatingMode : (desired ? "Order 移動中" : "Order 完成且 AUTOMATIC");

            bool startApplying = false;
            lock (_e84SelectSync)
            {
                _e84SelectDesired = desired;
                if (!_e84SelectApplying)
                {
                    _e84SelectApplying = true;
                    startApplying = true;
                }
            }
            if (startApplying)
                Task.Run(() => ApplyE84Select(reason));
        }

        private void ApplyE84Select(string reason)
        {
            while (true)
            {
                bool on;
                lock (_e84SelectSync)
                {
                    on = _e84SelectDesired;
                    if (on == _e84SelectApplied)
                    {
                        _e84SelectApplying = false;
                        return;
                    }
                }

                bool ok;
                try
                {
                    ok = e84Panel1.SetSelectAll(on);
                }
                catch (Exception ex)
                {
                    lock (_e84SelectSync)
                    {
                        _e84SelectDesired = _e84SelectApplied;
                        _e84SelectApplying = false;
                    }
                    Log.WriteSystemLog(ModuleName, $"E84 SELECT {(on ? "ON" : "OFF")} 例外: {ex.Message}");
                    return;
                }

                lock (_e84SelectSync)
                {
                    if (ok) _e84SelectApplied = on;
                    else
                    {
                        _e84SelectDesired = _e84SelectApplied;
                        _e84SelectApplying = false;
                    }
                }
                Log.Write(ModuleName, $"E84 SELECT {(on ? "ON" : "OFF")} ({reason}){(ok ? "" : " 失敗")}");
                if (!ok) return;
            }
        }

        /// <summary>站點取放要跑標準交握的 E84 數量 (Station 模式只有 #1，#2 為 STN/VALID2 儲位輸出)</summary>
        public int E84StationUnitCount
        {
            get { return e84Panel1.HandshakeCount; }
        }

        /// <summary>指定 E84 的取/放交握；#1 (index 0) 另輸出 STN。cont=true 表示後面還有連續取放 (CONT 保持 ON)</summary>
        public Task<bool> E84StationStartAsync(int index, bool unload, int station, bool cont = false)
        {
            if (index == 0)
                return unload ? e84Panel1.UnloadStartAsync(index, station, cont) : e84Panel1.LoadStartAsync(index, station, cont);
            return unload ? e84Panel1.UnloadStartAsync(index) : e84Panel1.LoadStartAsync(index);
        }

        public Task<bool> E84TransferStartAsync(int index)
        {
            return e84Panel1.TransferStartAsync(index);
        }

        public Task<bool> E84TransferFinishAsync(int index)
        {
            return e84Panel1.TransferFinishAsync(index);
        }

        /// <summary>等待本輪交握完整結束 (回到 Idle)</summary>
        public Task<bool> E84WaitHandoverAsync(int index, int timeoutMs)
        {
            return e84Panel1.WaitHandoverFinishAsync(index, timeoutMs);
        }

        /// <summary>確認所有交握單元的 CONT 已解除；中斷時可能需要人工復歸</summary>
        public bool E84ReleaseCont()
        {
            bool success = true;
            for (int i = 0; i < e84Panel1.HandshakeCount; i++)
                if (!e84Panel1.ReleaseCont(i)) success = false;
            return success;
        }

        /// <summary>人工復歸：所有 E84 DO 歸零</summary>
        public void E84Reset()
        {
            for (int i = 0; i < e84Panel1.E84Count; i++)
                e84Panel1.Reset(i);
        }

        // ==========================================
        // 搬運任務：派車前檢查 / 電量 / 取放交握
        // ==========================================
        /// <summary>低於此電量 (%) 觸發自動充電 (Setting/MR/LowBatteryPercent)</summary>
        public double LowBatteryPercent { get; private set; } = 30;
        /// <summary>充電達此電量 (%) 後恢復接任務 (Setting/MR/ChargeResumePercent)</summary>
        public double ChargeResumePercent { get; private set; } = 80;
        /// <summary>充電站點名稱 (Setting/MR/ChargeStation)</summary>
        public string ChargeStation { get; private set; } = "Charger";
        /// <summary>MR 車上暫存 slot (Setting/MR/BufferSlot)</summary>
        public int MrBufferSlot { get; private set; } = 1;

        private void LoadBatterySettings()
        {
            LowBatteryPercent = ReadDouble("Setting/MR/LowBatteryPercent", 30);
            ChargeResumePercent = ReadDouble("Setting/MR/ChargeResumePercent", 80);
            ChargeStation = XML.Read("Setting", "Setting/MR/ChargeStation", "Charger");
            MrBufferSlot = (int)ReadDouble("Setting/MR/BufferSlot", 1);
        }

        /// <summary>目前電量 (%)；尚未收到 State 回傳 -1</summary>
        public double BatteryPercent
        {
            get { return LastState?.batteryState == null ? -1 : LastState.batteryState.batteryCharge; }
        }
        public bool IsCharging { get { return LastState?.batteryState != null && LastState.batteryState.charging; } }
        public bool IsLowBattery { get { return BatteryPercent >= 0 && BatteryPercent <= LowBatteryPercent && !IsCharging; } }
        public bool IsChargedEnough { get { return IsCharging && BatteryPercent >= ChargeResumePercent; } }

        /// <summary>派車前檢查 MR State，回傳 null 表示可派車</summary>
        public string CheckReadyForDispatch()
        {
            var state = LastState;
            if (state == null) return "尚未收到 MR State";
            if (!IsConnected) return "MQTT 未連線";
            if (state.agvPosition == null || !state.agvPosition.positionInitialized) return "MR 定位未初始化";
            if (state.safetyState != null && (state.safetyState.fieldViolation
                || (!string.IsNullOrEmpty(state.safetyState.eStop)
                    && !string.Equals(state.safetyState.eStop, "NONE", StringComparison.OrdinalIgnoreCase))))
            //    return "安全狀態異常 eStop=" + state.safetyState.eStop;
            //if (state.errors != null && state.errors.Exists(e => e != null && string.Equals(e.errorLevel, "FATAL", StringComparison.OrdinalIgnoreCase)))
            //    return "MR 有 FATAL 錯誤";
            if (state.driving) return "MR 行駛中";
            if (state.paused) return "MR 暫停中";
            return null;
        }

        /// <summary>
        /// 發送 undock_robot instantAction，等待 FINISHED (或 FAILED/逾時)。未 Dock 時直接回傳 true。
        /// </summary>
        public async Task<bool> UndockAsync(int timeoutMs = 0)
        {
            if (timeoutMs <= 0) timeoutMs = UndockTimeoutMs;
            if (!IsDocked) return true;
            if (mqttClient == null) return false;

            var action = VdaActionFactory.Undock(CurrentDockType);
            var msg = new VdaInstantActionsMessage
            {
                headerId = NextVdaHeaderId(),
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                manufacturer = Manufacturer,
                serialNumber = SerialNumber
            };
            msg.actions.Add(action);
            string payload = JsonConvert.SerializeObject(msg, Formatting.None);
            LogPayload("InstantActions", TopicCommandInstantActions, payload);
            if (!await mqttClient.SendAsync(TopicCommandInstantActions, payload).ConfigureAwait(false))
            {
                Log.WriteSystemLog(ModuleName, "Undock 發送失敗 (MQTT)");
                return false;
            }
            Log.Write(ModuleName, $"送出 Undock (dock_type={CurrentDockType}, action {action.actionId})");

            var start = DateTime.Now;
            while ((DateTime.Now - start).TotalMilliseconds < timeoutMs)
            {
                var actionState = LastState?.actionStates?.Find(x => x.actionId == action.actionId);
                if (actionState != null && actionState.actionStatus == "FINISHED")
                {
                    DockState = VdaDockState.None;
                    CurrentDockType = null;
                    Log.Write(ModuleName, "Undock 完成");
                    return true;
                }
                if (actionState != null && actionState.actionStatus == "FAILED")
                {
                    Log.WriteSystemLog(ModuleName, $"Undock 失敗：{actionState.resultDescription}");
                    SendAlarm(AlarmTable.MRUndockFail);
                    return false;
                }
                await Task.Delay(200).ConfigureAwait(false);
            }
            Log.WriteSystemLog(ModuleName, "Undock 逾時");
            SendAlarm(AlarmTable.MRUndockTimeout);
            return false;
        }

        private bool _lastMqttConnected;

        private void UpdateTopicStatus(bool isConnected)
        {
            bool wasConnected = Connect;
            Connect = isConnected;
            if (_lastMqttConnected != isConnected)
            {
                _lastMqttConnected = isConnected;
                Log.WriteSystemLog(ModuleName, isConnected ? "MR MQTT 已連線" : "MR MQTT 已斷線");
            }
            if (wasConnected && !isConnected)
                SendAlarm(AlarmTable.MRDisconnect);
        }

        // ==========================================
        // UR Before / After Transfer
        // ==========================================
        private bool URRobot_BeforeTransfer(UR_Robot.URCommand Action, UR_Robot.RobotStageType Stage, int PositionNumber, string Info = "")
        {
            return mrBuffer1.CheckBeforeTransfer(Action, Stage, PositionNumber, Info);
        }

        private bool URRobot_AfterTransfer(UR_Robot.URCommand Action, UR_Robot.RobotStageType Stage, int PositionNumber, string Info = "")
        {
            return mrBuffer1.UpdateAfterTransfer(Action, Stage, PositionNumber, Info);
        }

        private async void BT_MqttReconnect_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("點選 MR 重新連線...");
            await mqttClient.DisconnectAsync();
            await Task.Delay(1000); // 等待一秒再重新連線   
            await MQTTClientConnectAsync(BrokerIP, BrokerPort, ClientId);
        }

        private async void BT_MqttDisconnect_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("點選 MR 切斷連線...");
            await mqttClient.DisconnectAsync();
        }

        private async void BT_OrderTest_Click(object sender, EventArgs e)
        {
            // 測試點位 (x, y, theta)，起點為目前 MR 位置，依序前往 P1~P5
            var waypoints = new List<(double x, double y, double theta)>
            {
                //(7.3795, 8.5448, 0.064), // Point 1
                //(9.6, 7.3, 1.57),        // Point 6
                (9.217, 12.05, 0),          // Point 3
                (12.988, 13.68, 1.70),   // Point 5
                (9.6, 7.3, -2.5),        // Point 6

                //(2.00, 3.00, 1.57)
            };
            var testOrder = BuildVdaOrder(waypoints);
            await SendTestOrderAsync(testOrder);
        }

        /// <summary>
        /// 以目前 MR 位置為起點 (Node 0)，依序加入多個點位，轉換成 VDA5050 Order。
        /// </summary>
        private VdaOrderMessage BuildVdaOrder(IList<(double x, double y, double theta)> points)
        {
            var order = new VdaOrderMessage
            {
                headerId = NextVdaHeaderId(),
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                orderId = "TEST_" + DateTime.Now.ToString("HHmmss"),
                orderUpdateId = 0,
                manufacturer = Manufacturer,
                serialNumber = SerialNumber
            };

            order.nodes.Add(new VdaNode
            {
                nodeId = "Station_Start",
                sequenceId = 0,
                released = true,
                nodePosition = new VdaNodePosition { x = Position_X, y = Position_Y, theta = Theta, mapId = MapId }
                //nodePosition = new VdaNodePosition { x = 9.61, y = 6.31, theta = -2.71, mapId = MapId }
            });

            string prevNodeId = "Station_Start";
            int seq = 1;
            for (int i = 0; i < points.Count; i++)
            {
                string nodeId = $"P{i + 1}";
                string edgeId = $"Edge_{prevNodeId}_To_{nodeId}";

                order.edges.Add(new VdaEdge
                {
                    edgeId = edgeId,
                    sequenceId = seq++,
                    released = true,
                    startNodeId = prevNodeId,
                    endNodeId = nodeId
                });
                order.nodes.Add(new VdaNode
                {
                    nodeId = nodeId,
                    sequenceId = seq++,
                    released = true,
                    nodePosition = new VdaNodePosition { x = points[i].x, y = points[i].y, theta = points[i].theta, mapId = MapId }
                });
                prevNodeId = nodeId;
            }
            return order;
        }

        private async Task SendTestOrderAsync(VdaOrderMessage testOrder)
        {

            // 5. 序列化為 JSON 字串
            string payload = JsonConvert.SerializeObject(testOrder, Formatting.None);
            LogPayload("TX", TopicCommandOrder, payload);
            // 6. 透過 MQTT 發送
            if (mqttClient != null)
            {
                bool result = await mqttClient.SendAsync(TopicCommandOrder, payload);
                if (result)
                {
                    MessageBox.Show("完整的 Node-Edge-Node 派車指令發送成功！", "通知");
                }
                else
                {
                    MessageBox.Show("發送失敗，請檢查 MQTT 連線。", "錯誤");
                }
            }
        }

        private async void BT_InstantTest_Click(object sender, EventArgs e)
        {
            // 1. 動態產生一個獨立的 Action ID (VDA 要求每次發送的 Action ID 最好不重複)
            string testActionId = "ACT_" + DateTime.Now.ToString("HHmmss");

            // 2. 寫死你要測試的 VDA 動作類型 (例如取消任務)
            string testActionType = "cancelOrder"; // 你也可以改成 "pause" 或 "resume" 測試車子反應

            // 3. 呼叫發送 Function
            bool result = await SendVdaInstantActionsAsync(testActionId, testActionType);

            if (result)
            {
                MessageBox.Show($"InstantAction ({testActionType}) 指令發送成功！", "通知");
            }
            else
            {
                MessageBox.Show("InstantAction 指令發送失敗，請檢查 MQTT 連線。", "錯誤");
            }
        }
    }
}
