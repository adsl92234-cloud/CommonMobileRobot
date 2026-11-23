using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AML;
using MobileRobot;
using Newtonsoft.Json;

namespace MRSimulator
{
    /// <summary>
    /// VDA 5050 車端 (client)：訂閱 order / instantActions，執行全向輪運動模擬，
    /// 發布 state (1 Hz + 狀態變更立即) 與自訂 lidar topic (10 Hz)。
    /// </summary>
    public class VdaVehicleClient : IDisposable
    {
        public string Manufacturer = "GreenTrans";
        public string SerialNumber = "carter01";
        public string MapId = "L1";
        public double CycleSec = 0.05;
        /// <summary>終點 action (dock_robot) 模擬執行時間 (ms)</summary>
        public int DockDelayMs = 2000;
        /// <summary>終點 action 失敗機率 (0~1)</summary>
        public double DockFailRate = 0;
        private readonly Random _dockRnd = new Random();
        public double StatePeriodSec = 1.0;
        public double LidarPeriodSec = 0.1;
        public double PosTolerance = 0.03;
        public double ThetaTolerance = 0.03;
        public double PassTolerance = 0.10;
        public double Kp = 1.5;
        public double KTheta = 2.0;

        public OmniRobotModel Robot { get; }
        public LidarSimulator Lidar { get; }
        public OccupancyMap Map { get; }

        public event Action<string> OnLog;
        /// <summary>每個模擬週期後觸發 (供 UI 重繪)</summary>
        public event Action OnTick;
        public event Action<bool> OnConnectionChanged;

        public List<double> LastScan { get; private set; }
        public bool Paused { get; private set; }
        public bool Driving { get; private set; }
        public string OrderId { get; private set; } = "";
        public string LastNodeId { get; private set; } = "";

        private string TopicOrder => $"uagv/v2/{Manufacturer}/{SerialNumber}/order";
        private string TopicInstant => $"uagv/v2/{Manufacturer}/{SerialNumber}/instantActions";
        private string TopicState => $"uagv/v2/{Manufacturer}/{SerialNumber}/state";
        private string TopicLidar => $"uagv/v2/{Manufacturer}/{SerialNumber}/lidar";
        private string TopicConnection => $"uagv/v2/{Manufacturer}/{SerialNumber}/connection";

        private readonly object _lock = new object();
        private readonly MqttClient _mqtt = new MqttClient();
        private readonly List<VdaNode> _nodes = new List<VdaNode>();
        private readonly List<VdaEdge> _edges = new List<VdaEdge>();
        private readonly List<VdaActionState> _actionStates = new List<VdaActionState>();
        private int _orderUpdateId;
        private int _lastNodeSeq;
        private int _stateHeader, _lidarHeader;
        private volatile bool _stateDirty;
        private Thread _thread;
        private volatile bool _running;

        public VdaVehicleClient(OccupancyMap map, Random rnd)
        {
            Map = map;
            Robot = new OmniRobotModel(rnd);
            Lidar = new LidarSimulator(map, rnd);
            _mqtt.DataArrival += HandleMessage;
            _mqtt.ConnectionChanged += c => OnConnectionChanged?.Invoke(c);
            _mqtt.OnError += m => Log("MQTT: " + m);
        }

        public bool IsConnected => _mqtt.IsConnected;

        public async Task<bool> ConnectAsync(string broker, int port)
        {
            bool ok = await _mqtt.ConnectAsync(broker, port, $"SIM_{SerialNumber}_{Guid.NewGuid().ToString("N").Substring(0, 6)}");
            if (!ok) { Log($"MQTT 連線失敗 {broker}:{port}"); return false; }
            await _mqtt.SubscribeAsync(TopicOrder);
            await _mqtt.SubscribeAsync(TopicInstant);
            await _mqtt.SendAsync(TopicConnection, JsonConvert.SerializeObject(new
            {
                headerId = 0,
                timestamp = Now(),
                version = "2.0.0",
                manufacturer = Manufacturer,
                serialNumber = SerialNumber,
                connectionState = "ONLINE"
            }));
            Log($"MQTT 已連線 {broker}:{port}，訂閱 {TopicOrder}");
            _stateDirty = true;
            return true;
        }

        public void Start()
        {
            if (_running) return;
            _running = true;
            _thread = new Thread(Loop) { IsBackground = true, Name = "MRSim" };
            _thread.Start();
        }

        public void Stop()
        {
            _running = false;
            _thread?.Join(500);
        }

        public void ResetPose(Pose2D pose)
        {
            lock (_lock)
            {
                Robot.Reset(pose);
                ClearOrder();
            }
            _stateDirty = true;
        }

        // ==========================================
        // 主迴圈：50 ms 運動、10 Hz Lidar、1 Hz state
        // ==========================================
        private void Loop()
        {
            var sw = Stopwatch.StartNew();
            double next = 0, nextState = 0, nextLidar = 0;
            while (_running)
            {
                double now = sw.Elapsed.TotalSeconds;
                if (now < next) { Thread.Sleep(Math.Max(1, (int)((next - now) * 1000))); continue; }
                next += CycleSec;
                if (now - next > 1.0) next = now + CycleSec;

                try
                {
                    lock (_lock) StepControl(CycleSec);

                    if (now >= nextLidar)
                    {
                        nextLidar = now + LidarPeriodSec;
                        Pose2D truth;
                        lock (_lock) truth = Robot.TruePose;
                        LastScan = Lidar.Scan(truth);
                        PublishLidar(LastScan);
                    }
                    if (now >= nextState || _stateDirty)
                    {
                        nextState = now + StatePeriodSec;
                        _stateDirty = false;
                        PublishState();
                    }
                    OnTick?.Invoke();
                }
                catch (Exception ex)
                {
                    Log("模擬例外: " + ex.Message);
                }
            }
        }

        private void StepControl(double dt)
        {
            if (Paused || _nodes.Count == 0)
            {
                Robot.Step(dt, 0, 0, 0);
                SetDriving(Math.Abs(Robot.Vx) + Math.Abs(Robot.Vy) + Math.Abs(Robot.Omega) > 1e-3);
                return;
            }

            var target = _nodes[0];
            var p = target.nodePosition;
            var est = Robot.OdomPose;
            bool isLast = _nodes.Count == 1;

            double ex = p.x - est.X, ey = p.y - est.Y;
            double dist = Math.Sqrt(ex * ex + ey * ey);
            double eth = OmniRobotModel.NormalizeAngle(p.theta - est.Theta);

            double tolPos = isLast ? PosTolerance : PassTolerance;
            double tolTh = isLast ? ThetaTolerance : 0.2;
            if (dist <= tolPos && Math.Abs(eth) <= tolTh)
            {
                ReachNode(target);
                return;
            }

            // 世界座標速度 (P 控制 + 速度上限 + 終點前減速)
            double vmax = Math.Min(Robot.MaxVx, isLast ? Math.Sqrt(2 * Robot.MaxAccel * dist) : Robot.MaxVx);
            double speed = Math.Min(vmax, Kp * dist);
            if (!isLast) speed = Math.Max(speed, Math.Min(Robot.MaxVx, 0.3));
            double wvx = dist > 1e-6 ? ex / dist * speed : 0;
            double wvy = dist > 1e-6 ? ey / dist * speed : 0;

            // 轉成車體座標
            double c = Math.Cos(est.Theta), s = Math.Sin(est.Theta);
            double bvx = c * wvx + s * wvy;
            double bvy = -s * wvx + c * wvy;
            double w = OmniRobotModel.Clamp(KTheta * eth, -Robot.MaxOmega, Robot.MaxOmega);

            Robot.Step(dt, bvx, bvy, w);
            SetDriving(true);
        }

        private void ReachNode(VdaNode node)
        {
            Robot.CorrectOdometry();
            LastNodeId = node.nodeId;
            _lastNodeSeq = node.sequenceId;
            _nodes.RemoveAt(0);
            if (_edges.Count > 0 && _edges[0].endNodeId == node.nodeId) _edges.RemoveAt(0);
            else _edges.RemoveAll(e => e.sequenceId < node.sequenceId);
            if (_nodes.Count == 0)
            {
                Log($"到達終點 {node.nodeId} (Order {OrderId})");
                var running = _actionStates.Where(a => a.actionStatus == "WAITING").ToList();
                foreach (var a in running) a.actionStatus = "RUNNING";
                if (running.Count > 0)
                {
                    bool fail = DockFailRate > 0 && _dockRnd.NextDouble() < DockFailRate;
                    int delay = Math.Max(0, DockDelayMs);
                    Task.Run(async () =>
                    {
                        await Task.Delay(delay);
                        lock (_lock)
                        {
                            foreach (var a in running.Where(a => a.actionStatus == "RUNNING"))
                            {
                                a.actionStatus = fail ? "FAILED" : "FINISHED";
                                if (fail) a.resultDescription = "Simulated dock failure";
                            }
                            _stateDirty = true;
                        }
                        Log(fail ? "模擬 Dock 失敗" : "模擬 Dock 完成");
                    });
                }
            }
            _stateDirty = true;
        }

        private void SetDriving(bool d)
        {
            if (Driving == d) return;
            Driving = d;
            _stateDirty = true;
        }

        // ==========================================
        // MQTT 訊息處理
        // ==========================================
        private void HandleMessage(string topic, string payload)
        {
            try
            {
                if (topic == TopicOrder) HandleOrder(JsonConvert.DeserializeObject<VdaOrderMessage>(payload));
                else if (topic == TopicInstant) HandleInstant(JsonConvert.DeserializeObject<VdaInstantActionsMessage>(payload));
            }
            catch (Exception ex)
            {
                Log($"解析 {topic} 失敗: {ex.Message}");
            }
        }

        private void HandleOrder(VdaOrderMessage order)
        {
            if (order == null || order.nodes == null || order.nodes.Count == 0) { Log("收到空 Order，忽略"); return; }
            lock (_lock)
            {
                bool sameOrder = order.orderId == OrderId;
                if (sameOrder && order.orderUpdateId <= _orderUpdateId)
                {
                    Log($"Order {order.orderId} updateId {order.orderUpdateId} 不大於目前 {_orderUpdateId}，忽略");
                    return;
                }
                ClearOrder();
                OrderId = order.orderId;
                _orderUpdateId = order.orderUpdateId;

                var nodes = order.nodes.OrderBy(n => n.sequenceId).Where(n => n.released).ToList();
                // 起點即目前位置時直接視為已通過
                if (nodes.Count > 1 && nodes[0].nodePosition != null)
                {
                    var p0 = nodes[0].nodePosition;
                    double dx = p0.x - Robot.OdomPose.X, dy = p0.y - Robot.OdomPose.Y;
                    if (Math.Sqrt(dx * dx + dy * dy) <= PassTolerance * 3)
                    {
                        LastNodeId = nodes[0].nodeId;
                        _lastNodeSeq = nodes[0].sequenceId;
                        nodes.RemoveAt(0);
                    }
                }
                _nodes.AddRange(nodes.Where(n => n.nodePosition != null));
                _edges.AddRange((order.edges ?? new List<VdaEdge>()).Where(e => e.released).OrderBy(e => e.sequenceId));
                foreach (var n in order.nodes)
                    foreach (var a in n.actions ?? new List<VdaAction>())
                        _actionStates.Add(new VdaActionState { actionId = a.actionId, actionType = a.actionType, actionStatus = "WAITING" });
            }
            Log($"收到 Order {order.orderId} (update {order.orderUpdateId})，節點 {order.nodes.Count}");
            _stateDirty = true;
        }

        private void HandleInstant(VdaInstantActionsMessage msg)
        {
            if (msg?.actions == null) return;
            lock (_lock)
            {
                foreach (var a in msg.actions)
                {
                    string status = "FINISHED";
                    switch (a.actionType)
                    {
                        case "cancelOrder": ClearOrder(); break;
                        case "startPause": Paused = true; break;
                        case "stopPause": Paused = false; break;
                        case "undock_robot": break;
                        default: status = "FAILED"; break;
                    }
                    _actionStates.Add(new VdaActionState { actionId = a.actionId, actionType = a.actionType, actionStatus = status });
                    Log($"InstantAction {a.actionType} -> {status}");
                }
            }
            _stateDirty = true;
        }

        private void ClearOrder()
        {
            _nodes.Clear();
            _edges.Clear();
            _actionStates.Clear();
        }

        // ==========================================
        // 發布
        // ==========================================
        private void PublishState()
        {
            if (!_mqtt.IsConnected) return;
            VdaStateMessage st;
            lock (_lock)
            {
                var odom = Robot.OdomPose;
                st = new VdaStateMessage
                {
                    headerId = _stateHeader++,
                    timestamp = Now(),
                    manufacturer = Manufacturer,
                    serialNumber = SerialNumber,
                    orderId = OrderId,
                    orderUpdateId = _orderUpdateId,
                    lastNodeId = LastNodeId,
                    lastNodeSequenceId = _lastNodeSeq,
                    driving = Driving,
                    paused = Paused,
                    nodeStates = _nodes.Select(n => new VdaNodeState { nodeId = n.nodeId, sequenceId = n.sequenceId, released = n.released, nodePosition = n.nodePosition }).ToList(),
                    edgeStates = _edges.Select(e => new VdaEdgeState { edgeId = e.edgeId, sequenceId = e.sequenceId, released = e.released }).ToList(),
                    actionStates = _actionStates.ToList(),
                    safetyState = new SafetyState { eStop = "NONE", fieldViolation = false },
                    agvPosition = new AgvPosition { x = Math.Round(odom.X, 4), y = Math.Round(odom.Y, 4), theta = Math.Round(odom.Theta, 4), mapId = MapId },
                    velocity = new VdaVelocity { vx = Robot.Vx, vy = Robot.Vy, omega = Robot.Omega },
                    batteryState = new BatteryState { batteryCharge = 100, charging = false }
                };
            }
            _ = _mqtt.SendAsync(TopicState, JsonConvert.SerializeObject(st));
        }

        private void PublishLidar(List<double> ranges)
        {
            if (!_mqtt.IsConnected) return;
            Pose2D odom;
            lock (_lock) odom = Robot.OdomPose;
            var msg = new VdaLidarMessage
            {
                headerId = _lidarHeader++,
                timestamp = Now(),
                manufacturer = Manufacturer,
                serialNumber = SerialNumber,
                mapId = MapId,
                sensorPose = new AgvPosition { x = odom.X, y = odom.Y, theta = odom.Theta, mapId = MapId },
                angleMin = Lidar.AngleMin,
                angleMax = Lidar.AngleMax,
                angleIncrement = Lidar.AngleIncrement,
                rangeMin = Lidar.RangeMin,
                rangeMax = Lidar.RangeMax,
                ranges = ranges
            };
            _ = _mqtt.SendAsync(TopicLidar, JsonConvert.SerializeObject(msg), MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce);
        }

        public List<VdaNode> SnapshotNodes()
        {
            lock (_lock) return _nodes.ToList();
        }

        private static string Now() => DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);

        private void Log(string msg) => OnLog?.Invoke(msg);

        public void Dispose()
        {
            Stop();
            try { _mqtt.DisconnectAsync().Wait(500); } catch { }
            _mqtt.Dispose();
        }
    }
}
