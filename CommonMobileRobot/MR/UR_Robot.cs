using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AML;
using AML_Library;

namespace MobileRobot
{
    public partial class UR_Robot : UserControl
    {
        public enum ToolControlState { Offline, Remote, Local };
        public enum URCommand { Remote = 1, Local, Standby, AlmClear, GoBarcode, Get, Put, Clamp, Unclamp, Transfer, Home};
        public enum RobotProcessState { Busy, Idle, Alarm };
        public enum RobotStageType { MR, STATION, Tool1, Buffer1 ,TOOL};

        public delegate void BarcodeReportEvent(string Action, string Target, string Slot, string Barcode1, string Barcode2);
        public event AlarmEvent Alarm;
        public event BarcodeReportEvent BarcodeReport;
        public event Action<MR_Buffer.BufferState[]> BufferPresentReceived;

        public AML_LogPage Log = new AML_LogPage();
        public string ModuleName = "UR_Robot";
        public int TimeOut = 600;

        private SocketServer ToolSocket;
        private Thread SendTool_CmdThread;
        private BlockQueue<string> SendCmdQueue = new BlockQueue<string>();
        private readonly StringBuilder RecvBuffer = new StringBuilder();
        private readonly object RecvLock = new object();
        private readonly object CmdLock = new object();
        private readonly List<PendingCmd> PendingCmds = new List<PendingCmd>();
        private readonly Dictionary<URCommand, KeyValuePair<bool, string>> LastResults = new Dictionary<URCommand, KeyValuePair<bool, string>>();
        private string _transferFeederId;
        private string _transferCarrierId;
        private int _transferCodeCount;
        private const int RecvBufferLimit = 8192;

        private string UR_IP;
        private int UR_Port;

        //========System Server (Port 29999)========
        private SocketClient DashboardSocket = new SocketClient();
        private BlockQueue<string> DashboardReplyQueue = new BlockQueue<string>();
        private readonly StringBuilder DashboardRecvBuffer = new StringBuilder();
        private readonly object DashboardLock = new object();
        private volatile bool _motionConnect;
        private volatile bool _systemConnect;
        private readonly ToolTip _connectTip = new ToolTip();
        private int _dashboardFlowRunning;
        private string Dashboard_IP;
        private int Dashboard_Port;
        private string Dashboard_Program;
        private int DashboardTimeOut = 60;
        private const int DashboardReplyTimeOut = 5000;
        private const int DashboardConnectTimeOut = 3000;
        private const string DashboardGreeting = "Connected: Universal Robots Dashboard Server";
        private volatile bool _toolConnectionEnabled = true;

        /// <summary>Motion Socket (3001) 是否連線</summary>
        public bool MotionConnect { get { return _motionConnect; } }
        /// <summary>System Socket (29999) 是否連線</summary>
        public bool SystemConnect { get { return _systemConnect; } }
        /// <summary>Motion 與 System 都連線時才成立</summary>
        public bool Connect { get { return MotionConnect && SystemConnect; } }
        /// <summary>相容舊名稱：System Socket 是否連線</summary>
        public bool DashboardConnect { get { return SystemConnect; } }
        public bool DashboardConfigured { get { return !string.IsNullOrWhiteSpace(Dashboard_IP); } }

        private class PendingCmd
        {
            public URCommand Cmd;
            public string EndEvtId;
            public string Target;
            public string Slot;
            public bool AckReceived;
            public bool Completing;
            public List<ActionStage> Stages = new List<ActionStage>();
            public System.Threading.Timer Timer;
        }

        private class ActionStage
        {
            public URCommand Action;
            public RobotStageType Stage;
            public int PositionNumber;
        }

        /// <summary>AfterTransfer Info：動作取消 (未送出指令)</summary>
        public const string ActionCancel = "Cancel";

        /// <summary>動作前檢查 (Get 來源 / Put 目的地)，回傳 false 則不執行</summary>
        public delegate bool RobotBeforeTransferEvent(URCommand Action, RobotStageType Stage, int PositionNumber, string Info = "");
        /// <summary>動作結束通知；Info 為空代表成功，否則為失敗原因 (UrAckFail / UrDisconnect / Cancel)</summary>
        public delegate bool RobotAfterTransferEvent(URCommand Action, RobotStageType Stage, int PositionNumber, string Info = "");
        public event RobotBeforeTransferEvent RobotBeforeAction;
        public event RobotAfterTransferEvent RobotAfterAction;

        //========狀態========
        private bool _connect;
        private bool _busy;
        private bool _lock;
        private string _currentAction = "Idle";
        private ToolControlState _controlState = ToolControlState.Offline;
        private bool? _gripperClosed;
        private volatile int _homeState = HomeUnknown;
        private volatile int _standbyState = HomeUnknown;
        private const int HomeUnknown = -1;
        private const int HomeNo = 0;
        private const int HomeYes = 1;

        #region Tool EventID
        private const string EVT_StandbyEnd = "20001";
        private const string EVT_AlmClearAll = "10001";
        private const string EVT_GoBarcodeStart = "20000";
        private const string EVT_GoBarcodeEnd = "20002";
        private const string EVT_HomeEnd = "20003";
        private const string EVT_GetEnd = "20004";
        private const string EVT_PutStart = "20005";
        private const string EVT_PutEnd = "20006";
        private const string EVT_RobotStart = "20020";
        private const string EVT_RobotEnd = "20021";
        private const string EVT_2DCode = "20031";
        private const string EVT_ClampOpen = "20101";
        private const string EVT_ClampClose = "20102";
        private const string EVT_CCDAligment = "20201";
        #endregion

        /// <summary>夾爪是否夾持，尚未收到 Clamp 事件為 null</summary>
        public bool? GripperClosed => _gripperClosed;
        /// <summary>手臂是否在 Home 點，尚未確認 (剛連線/斷線/UR 回報 Unknown) 為 null</summary>
        public bool? IsHome => _homeState == HomeUnknown ? (bool?)null : _homeState == HomeYes;
        /// <summary>手臂是否在 Standby 點，尚未確認 (剛連線/斷線/UR 回報 Unknown) 為 null</summary>
        public bool? IsStandby => _standbyState == HomeUnknown ? (bool?)null : _standbyState == HomeYes;

        public static readonly string[] Targets = { "Tool", "MR", "Station", "Buffer" };
        public const int SlotMin = 1;
        public const int SlotMax = 108;

        //========設定========
        private void UpdateConnectionDisplay()
        {
            bool connected = MotionConnect && SystemConnect;
            _connect = connected;
            RunOnUI(() =>
            {
                lblConnect.BackColor = connected ? Color.LightGreen : Color.Red;
                picMotionConnect.Image = MotionConnect ? CommonMobileRobot.Properties.Resources.E84_Green_On : CommonMobileRobot.Properties.Resources.E84_Green_Off;
                picSystemConnect.Image = SystemConnect ? CommonMobileRobot.Properties.Resources.E84_Green_On : CommonMobileRobot.Properties.Resources.E84_Green_Off;
                UpdateRobotDisplay();
            });
        }
        public bool Busy
        {
            set
            {
                _busy = value;
                RunOnUI(() =>
                {
                    UpdateRobotDisplay();
                });
            }
            get { return _busy; }
        }
        public bool Lock
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate () { Lock = value; }));
                    return;
                }
                //LockLabel.Visible = value;
                _lock = value;
            }
            get { return _lock; }
        }
        public string CurrentAction
        {
            set
            {
                _currentAction = value;
                RunOnUI(() =>
                {
                    lblAction.Text = value;
                    UpdateRobotDisplay();
                });
            }
            get { return _currentAction; }
        }
        public ToolControlState ControlState
        {
            set
            {
                _controlState = value;
                RunOnUI(() =>
                {
                    lblControlState.Text = value.ToString();
                    switch (value)
                    {
                        case ToolControlState.Offline:
                            lblControlState.BackColor = Color.LightPink;
                            break;
                        case ToolControlState.Remote:
                            lblControlState.BackColor = Color.LightGreen;
                            break;
                        case ToolControlState.Local:
                            lblControlState.BackColor = Color.LightYellow;
                            break;
                    }
                });
            }
            get { return _controlState; }
        }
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

        public UR_Robot()
        {
            InitializeComponent();
            UpdateRobotDisplay();
        }

        public void Initial()
        {
            #region Setting
            string LogPath = XML.Read("Setting", "Setting/Form1/Logfolder", "C:\\AML");
            int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));
            string XmlNode = "Setting/UR_Robot/";
            UR_IP = XML.Read("Setting", XmlNode + "ListenIP", "0.0.0.0");
            UR_Port = Convert.ToInt32(XML.Read("Setting", XmlNode + "Port", "3001"));
            TimeOut = Convert.ToInt32(XML.Read("Setting", XmlNode + "TimeOut", "60"));
            Dashboard_IP = XML.Read("Setting", XmlNode + "DashboardIP", "").Trim();
            Dashboard_Port = Convert.ToInt32(XML.Read("Setting", XmlNode + "DashboardPort", "29999"));
            Dashboard_Program = XML.Read("Setting", XmlNode + "DashboardProgram", "Main.urp").Trim();
            DashboardTimeOut = Convert.ToInt32(XML.Read("Setting", XmlNode + "DashboardTimeOut", "60"));
            RunOnUI(() =>
            {
                string motionTip = "Motion (" + UR_Port + ")";
                string systemTip = "System (" + Dashboard_Port + ")";
                _connectTip.SetToolTip(picMotionConnect, motionTip);
                _connectTip.SetToolTip(lblMotionConnect, motionTip);
                _connectTip.SetToolTip(picSystemConnect, systemTip);
                _connectTip.SetToolTip(lblSystemConnect, systemTip);
            });
            Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
            Log.Write("MotionIP: " + UR_IP + ", MotionPort: " + UR_Port + ", TimeOut: " + TimeOut + "s");
            Log.Write("SystemIP: " + Dashboard_IP + ", SystemPort: " + Dashboard_Port + ", SystemProgram: " + Dashboard_Program + ", SystemTimeOut: " + DashboardTimeOut + "s");
            #endregion

            //===== Tool Socket Initial =====
            try
            {
                lblConnect.Text = ModuleName;
                ToolSocket = new SocketServer(UR_IP, UR_Port);
                ToolSocket.ConnectEvent += ConnectEvent;
                ToolSocket.DisconnectEvent += DisconnectEvent;
                ToolSocket.DataArrivalEvent += DataArrivalEvent;
                ToolSocket.CloseEvent += CloseEvent;
                ToolSocket.ErrorEvent += ErrorEvent;

                SendTool_CmdThread = new Thread(SendCmdThread_Dowork);
                SendTool_CmdThread.IsBackground = true;
                SendTool_CmdThread.Start();

                ToolSocket.Listening(UR_IP, UR_Port);
                Log.Write("Socket Server listening " + UR_IP + ":" + UR_Port);
            }
            catch (Exception ex)
            { Log.WriteSystemLog(ModuleName + " Socket Initial Fail: " + ex.Message); }

            //===== Dashboard Socket Initial =====
            try
            {
                DashboardSocket.ConnectEvent += Dashboard_ConnectEvent;
                DashboardSocket.DisconnectEvent += Dashboard_DisconnectEvent;
                DashboardSocket.DataArrivalEvent += Dashboard_DataArrivalEvent;
                DashboardSocket.CloseEvent += Dashboard_CloseEvent;
                DashboardSocket.ErrorEvent += Dashboard_ErrorEvent;

                if (string.IsNullOrEmpty(Dashboard_IP))
                    Log.Write("DashboardIP 未設定，不連線 Dashboard Server");
                else
                    DashboardSocketConnect();
            }
            catch (Exception ex)
            { Log.WriteSystemLog(ModuleName + " Dashboard Socket Initial Fail: " + ex.Message); }
        }

        //=====Socket=====
        public bool SocketListen()
        {
            if (ToolSocket == null || !_toolConnectionEnabled || _shutdown)
                return false;
            try
            {
                ToolSocket.Socket_Close();
                ToolSocket.Listening();
                Log.Write("Socket Server re-listening " + UR_IP + ":" + UR_Port);
                return true;
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Socket Server re-listen fail: " + ex.Message);
                return false;
            }
        }
        private volatile bool _shutdown;
        public void Shutdown()
        {
            _shutdown = true;
            try { ToolSocket?.Socket_Close(); } catch { }
            SystemSocketDisconnect();
        }
        public void MotionSocketDisconnect()
        {
            _toolConnectionEnabled = false;
            ToolSocket?.Socket_Close();
            ConnectionLost();
            Log.WriteSystemLog(ModuleName, "手動中斷 UR Motion Socket");
        }
        public async Task<bool> MotionSocketReconnectAsync()
        {
            if (ToolSocket == null || _shutdown)
                return false;

            _toolConnectionEnabled = false;
            ToolSocket.Socket_Close();
            ConnectionLost();
            await Task.Delay(500);
            if (_shutdown)
                return false;

            _toolConnectionEnabled = true;
            return SocketListen();
        }
        [Obsolete("請改用 MotionSocketDisconnect")]
        public void ToolSocketDisconnect() { MotionSocketDisconnect(); }
        [Obsolete("請改用 MotionSocketReconnectAsync")]
        public Task<bool> ToolSocketReconnectAsync() { return MotionSocketReconnectAsync(); }
        private void RestartListen()
        {
            if (_shutdown || !_toolConnectionEnabled) return;
            Thread th = new Thread(() =>
            {
                Thread.Sleep(500);
                if (_shutdown) return;
                SocketListen();
            });
            th.IsBackground = true;
            th.Start();
        }
        private void ConnectEvent()
        {
            lock (RecvLock)
                RecvBuffer.Clear();
            _motionConnect = true;
            UpdateConnectionDisplay();
            QryBufferStatus();
            QryRobotStatus();
            Log.WriteSystemLog(ModuleName, "UR Motion 已連線");
            CmdRemote();
        }
        private void DisconnectEvent()
        {
            bool inMotion = Busy;
            ConnectionLost();
            Log.WriteSystemLog(ModuleName, "UR 手臂已斷線");
            if (inMotion)
                SendAlarm(AlarmTable.URDisconnectInMotion);
            RestartListen();
        }
        private void ErrorEvent(string EX)
        {
            bool inMotion = Busy;
            ConnectionLost();
            Log.WriteSystemLog(ModuleName, "UR 手臂異常斷線：" + EX);
            if (inMotion)
                SendAlarm(AlarmTable.URDisconnectInMotion);
            else
                SendAlarm(AlarmTable.URDisconnect);
            //RestartListen();
        }
        private void CloseEvent()
        {
            Log.WriteSystemLog("Stop " + ModuleName + " connection");
        }
        private void ConnectionLost()
        {
            _motionConnect = false;
            UpdateConnectionDisplay();
            ControlState = ToolControlState.Offline;
            SetRobotPosition(null, null);
            ClearPending();
            SendCmdQueue.Clear();
            lock (RecvLock)
                RecvBuffer.Clear();
        }

        //=====Receive=====
        private void DataArrivalEvent(string Data)
        {
            List<string> messages = new List<string>();
            lock (RecvLock)
            {
                RecvBuffer.Append(Data);
                string buffer = RecvBuffer.ToString();
                int end;
                while ((end = buffer.IndexOf('@')) >= 0)
                {
                    string segment = buffer.Substring(0, end);
                    buffer = buffer.Substring(end + 1);
                    int start = segment.LastIndexOf('~');
                    if (start < 0)
                    {
                        if (segment.Trim().Length > 0)
                            Log.Write("UR -> AML discard: " + segment.Trim());
                        continue;
                    }
                    messages.Add(segment.Substring(start + 1).Trim());
                }
                if (buffer.Length > RecvBufferLimit)
                {
                    Log.Write("UR -> AML buffer overflow, discard " + buffer.Length + " chars");
                    buffer = string.Empty;
                }
                RecvBuffer.Clear();
                RecvBuffer.Append(buffer);
            }

            foreach (string msg in messages)
            {
                Log.Write("UR -> AML", "~" + msg + "@");
                try
                {
                    ToolReceiveHandler(msg.Split(',').Select(s => s.Trim()).ToArray());
                }
                catch (Exception ex)
                {
                    Log.Write("UR -> AML handle fail: " + ex.Message);
                }
            }
        }
        private void ToolReceiveHandler(string[] Received)
        {
            switch (Received[0])
            {
                case "Ack":     // Ack,Action,[Param1],rslt
                    AckHandler(Received);
                    break;
                case "Evt":     // Evt,EventID,Action,...
                    EvtHandler(Received);
                    break;
                case "Ans":     // Ans,RobotStatus,State,Speed,Clamp,Home
                    AnsHandler(Received);
                    break;
                case "Alm":     // Alm,code,description
                    string code = Received.Length > 1 ? Received[1] : string.Empty;
                    string desc = Received.Length > 2 ? string.Join(",", Received.Skip(2)) : string.Empty;
                    SendDeviceAlarm(code, desc);
                    break;
                default:
                    Log.WriteSystemLog(ModuleName + " 回報 Unknown Message: " + string.Join(",", Received));
                    break;
            }
        }
        private void AckHandler(string[] Received)
        {
            if (Received.Length < 3)
            {
                Log.Write("Ack format error: " + string.Join(",", Received));
                return;
            }
            URCommand cmd;
            if (!Enum.TryParse(Received[1], out cmd))
            {
                Log.Write("Ack unknown action: " + Received[1]);
                return;
            }
            string rslt = Received[Received.Length - 1];

            PendingCmd pending;
            lock (CmdLock)
            {
                pending = PendingCmds.FirstOrDefault(p => p.Cmd == cmd && !p.AckReceived && !p.Completing);
                if (pending == null)
                {
                    Log.Write("Ack without pending command: " + cmd);
                    return;
                }
                pending.AckReceived = true;
            }

            if (rslt != "0")
            {
                CompletePending(pending, false, "UrAckFail");
                Log.WriteSystemLog(ModuleName + " " + cmd + " Ack fail, rslt=" + rslt);
                SendAlarm(AlarmTable.URAckFailBase + (int)cmd);
                return;
            }

            switch (cmd)
            {
                case URCommand.Remote:
                    ControlState = ToolControlState.Remote;
                    break;
                case URCommand.Local:
                    ControlState = ToolControlState.Local;
                    break;
            }

            if (pending.EndEvtId == null)
                CompletePending(pending);
            else
                Log.Write(cmd + " Ack OK, wait Evt " + pending.EndEvtId);
        }
        private void AnsHandler(string[] Received)
        {
            if (Received.Length >= 6 && string.Equals(Received[1], "RobotStatus", StringComparison.OrdinalIgnoreCase))
            {
                // ~Ans,RobotStatus,Ready,100,Unclamp,Home@；狀態欄沿用舊協定的 Home / Unknown
                string home = Received[5];
                bool? standby = string.Equals(home, "Home", StringComparison.OrdinalIgnoreCase) ? true
                    : string.Equals(home, "Unknown", StringComparison.OrdinalIgnoreCase) ? (bool?)null
                    : false;
                SetStandby(standby);
                Log.Write("RobotStatus: " + string.Join(",", Received.Skip(2)));
                return;
            }

            if (Received.Length == MR_Buffer.SlotCount + 1)
            {
                var states = new MR_Buffer.BufferState[MR_Buffer.SlotCount];
                for (int i = 0; i < states.Length; i++)
                {
                    switch (Received[i + 1])
                    {
                        case "0": states[i] = MR_Buffer.BufferState.Empty; break;
                        case "1": states[i] = MR_Buffer.BufferState.Loaded; break;
                        case "2": states[i] = MR_Buffer.BufferState.Unknown; break;
                        default:
                            Log.WriteSystemLog(ModuleName + " PRESENT 回覆格式錯誤: " + string.Join(",", Received));
                            return;
                    }
                }

                Log.Write("PRESENT: " + string.Join(",", states));
                BufferPresentReceived?.Invoke(states);
                return;
            }

            Log.WriteSystemLog(ModuleName + " 回報 Unknown Answer: " + string.Join(",", Received));
        }
        private void EvtHandler(string[] Received)
        {
            if (Received.Length < 2)
            {
                Log.Write("Evt format error: " + string.Join(",", Received));
                return;
            }
            string evtId = Received[1];
            switch (evtId)
            {
                case EVT_RobotStart:
                    SetRobotPosition(false, false);
                    Busy = true;
                    CurrentAction = Received.Length > 2 && !string.IsNullOrEmpty(Received[2])
                        ? Received[2] + " Start"
                        : "Busy";
                    Log.Write("UR Robot Start");
                    break;
                case EVT_RobotEnd:
                    bool transferEnded = Received.Length > 3
                        && string.Equals(Received[2], "Transfer", StringComparison.OrdinalIgnoreCase)
                        && string.Equals(Received[3], "End", StringComparison.OrdinalIgnoreCase);
                    CompleteMotionCommands(transferEnded);
                    Log.Write("UR Robot End: " + string.Join(",", Received.Skip(2)));
                    break;
                case EVT_2DCode:
                    {
                        string feeder = Received.Length > 3 ? Received[3].Trim() : string.Empty;
                        string carrier = Received.Length > 4 ? Received[4].Trim() : string.Empty;
                        bool valid = Received.Length > 2 && string.Equals(Received[2].Trim(), "2D Code", StringComparison.OrdinalIgnoreCase);
                        bool associated;
                        lock (CmdLock)
                        {
                            associated = valid && PendingCmds.Any(p => p.Cmd == URCommand.Transfer && !p.Completing);
                            if (associated)
                            {
                                _transferFeederId = feeder;
                                _transferCarrierId = carrier;
                                _transferCodeCount++;
                            }
                        }
                        SetBarcodeLabel(feeder, carrier);
                        Log.Write("2D Code: feeder_id=" + feeder + ", carrier_id=" + carrier + (associated ? "" : " (無對應 Transfer)"));
                    }
                    break;
                case EVT_GoBarcodeStart:
                case EVT_PutStart:
                    CurrentAction = Received[2] + " Start";
                    Log.Write(Received[2] + " Start");
                    break;
                case EVT_GoBarcodeEnd:
                case EVT_GetEnd:
                    {
                        string barcode1 = Received.Length > 4 ? Received[4] : string.Empty;
                        string barcode2 = Received.Length > 5 ? Received[5] : string.Empty;
                        URCommand cmd = evtId == EVT_GetEnd ? URCommand.Get : URCommand.GoBarcode;
                        PendingCmd pending = CompleteByEvt(evtId);
                        SetBarcodeLabel(barcode1, barcode2);
                        Log.Write(cmd + " End, Barcode1=" + barcode1 + ", Barcode2=" + barcode2);
                        if (BarcodeReport != null)
                            BarcodeReport(cmd.ToString(), pending?.Target ?? string.Empty, pending?.Slot ?? string.Empty, barcode1, barcode2);
                    }
                    break;
                case EVT_StandbyEnd:
                case EVT_HomeEnd:
                case EVT_PutEnd:
                case EVT_ClampOpen:
                case EVT_ClampClose:
                    if (evtId == EVT_StandbyEnd)
                        SetStandby(true);
                    else if (evtId == EVT_HomeEnd)
                        SetRobotPosition(true, false);
                    if (evtId == EVT_ClampOpen || evtId == EVT_ClampClose)
                    {
                        _gripperClosed = evtId == EVT_ClampClose;
                        RunOnUI(UpdateRobotDisplay);
                    }
                    CompleteByEvt(evtId);
                    Log.Write("Evt " + evtId + " " + string.Join(",", Received.Skip(2)));
                    break;
                case EVT_AlmClearAll:
                    CompleteByEvt(evtId);
                    Log.WriteSystemLog("UR Alarm Clear All");
                    break;
                case EVT_CCDAligment:
                    Log.Write("CCDAligment: " + string.Join(",", Received.Skip(3)));
                    break;
                default:
                    Log.WriteSystemLog(ModuleName + " 回報 Unknown Event: " + string.Join(",", Received));
                    break;
            }
        }

        //=====Pending=====
        private void CompleteMotionCommands(bool transferEnded)
        {
            List<PendingCmd> motionCommands;
            lock (CmdLock)
                motionCommands = PendingCmds.Where(p => IsMotionCommand(p.Cmd)).ToList();

            if (motionCommands.Count == 0)
            {
                Busy = false;
                CurrentAction = "Idle";
                return;
            }

            foreach (PendingCmd pending in motionCommands)
            {
                if (pending.Cmd == URCommand.Home || pending.Cmd == URCommand.Standby) continue;
                if (pending.Cmd != URCommand.Transfer || transferEnded) CompletePending(pending);
            }
        }

        private PendingCmd CompleteByEvt(string evtId)
        {
            PendingCmd pending;
            lock (CmdLock)
                pending = PendingCmds.FirstOrDefault(p => p.EndEvtId == evtId && !p.Completing);

            if (pending == null)
            {
                Log.WriteSystemLog("Evt " + evtId + " without pending command");
                return null;
            }
            return CompletePending(pending);
        }
        private PendingCmd CompletePending(PendingCmd pending, bool success = true, string reason = null)
        {
            URCommand cmd = pending.Cmd;
            bool motionLeft;
            lock (CmdLock)
            {
                if (!PendingCmds.Contains(pending) || pending.Completing)
                    return null;
                pending.Completing = true;
            }
            // 先更新帳籍，再移除 Pending，避免 Core 看到指令結束時帳籍尚未更新
            SendAfterTransfer(pending, success ? "" : (string.IsNullOrEmpty(reason) ? "Fail" : reason));
            lock (CmdLock)
            {
                LastResults[cmd] = new KeyValuePair<bool, string>(success, reason);
                PendingCmds.Remove(pending);
                pending.Timer?.Dispose();
                motionLeft = PendingCmds.Any(p => IsMotionCommand(p.Cmd));
            }
            if (cmd == URCommand.Home && success)
                SetRobotPosition(true, false);
            else if (cmd == URCommand.Standby && success)
                SetStandby(true);
            if (IsMotionCommand(cmd) && !motionLeft)
            {
                Busy = false;
                CurrentAction = "Idle";
            }
            Log.Write(cmd + (success ? " complete" : " fail: " + reason));
            if (IsMotionCommand(cmd))
                Log.WriteSystemLog(ModuleName, "UR 手臂動作" + (success ? "完成" : "失敗：" + reason));
            else if (!success)
                Log.WriteSystemLog(ModuleName, "UR 手臂指令失敗：" + cmd + "，" + reason);
            CommandCompleted?.Invoke(cmd, success, reason);
            return pending;
        }
        private void ClearPending()
        {
            List<PendingCmd> cleared;
            lock (CmdLock)
            {
                cleared = PendingCmds.Where(p => !p.Completing).ToList();
                foreach (var pending in cleared)
                    pending.Completing = true;
            }
            foreach (var pending in cleared)
                SendAfterTransfer(pending, "UrDisconnect");
            lock (CmdLock)
            {
                foreach (var pending in cleared)
                {
                    pending.Timer?.Dispose();
                    LastResults[pending.Cmd] = new KeyValuePair<bool, string>(false, "UrDisconnect");
                    PendingCmds.Remove(pending);
                }
            }
            Busy = false;
            CurrentAction = "Idle";
            foreach (var pending in cleared)
                CommandCompleted?.Invoke(pending.Cmd, false, "UrDisconnect");
        }
        private static bool IsMotionCommand(URCommand cmd)
        {
            switch (cmd)
            {
                case URCommand.Home:
                case URCommand.Standby:
                case URCommand.GoBarcode:
                case URCommand.Get:
                case URCommand.Put:
                case URCommand.Transfer:
                case URCommand.Clamp:
                case URCommand.Unclamp:
                    return true;
                default:
                    return false;
            }
        }

        //=====Send=====
        private void SendCmdThread_Dowork()
        {
            string Cmd;
            while (!_shutdown)
            {
                Cmd = SendCmdQueue.DeQueue(500);
                if (Cmd == null)
                    continue;                      // 逾時，重新檢查佇列
                if (!Connect)
                {
                    Log.WriteSystemLog(ModuleName + " is disconnect");
                    continue;
                }
                try
                {
                    Cmd = "~" + Cmd.ToUpperInvariant() + "@";
                    Log.Write("AML -> UR", Cmd);
                    ToolSocket.SendData(Cmd);
                    Thread.Sleep(100);
                }
                catch (Exception ex)
                {
                    Log.WriteSystemLog(ModuleName + " Send Data Fail: " + ex.Message);
                }
            }
        }

        //=====Dashboard Socket (Port 29999)=====
        public void DashboardSocketConnect()
        {
            if (string.IsNullOrEmpty(Dashboard_IP))
            {
                Log.WriteSystemLog(ModuleName, "SystemIP 未設定，無法連線 UR System Server");
                return;
            }
            try
            {
                if (DashboardSocket.SckState == ClientState.Connect)
                    DashboardSocket.Socket_Close();
                DashboardSocket.Socket_Connect(Dashboard_IP, Dashboard_Port);
                Log.Write("System connecting " + Dashboard_IP + ":" + Dashboard_Port);
            }
            catch (Exception ex)
            { Log.WriteSystemLog(ModuleName + " System connect fail: " + ex.Message); }
        }
        public void SystemSocketDisconnect()
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            try { DashboardSocket.Socket_Close(); } catch { }
        }
        public async Task<bool> SystemSocketReconnectAsync()
        {
            if (!DashboardConfigured)
            {
                Log.WriteSystemLog(ModuleName, "SystemIP 未設定，無法重新連線");
                return false;
            }

            SystemSocketDisconnect();
            await Task.Delay(500);
            DashboardSocketConnect();
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(DashboardConnectTimeOut);
            while (!SystemConnect && !_shutdown && DateTime.UtcNow < deadline)
                await Task.Delay(50);
            return SystemConnect;
        }
        [Obsolete("請改用 SystemSocketDisconnect")]
        public void DashboardSocketDisconnect() { SystemSocketDisconnect(); }
        [Obsolete("請改用 SystemSocketReconnectAsync")]
        public Task<bool> DashboardSocketReconnectAsync() { return SystemSocketReconnectAsync(); }
        private void Dashboard_ConnectEvent()
        {
            lock (DashboardRecvBuffer)
                DashboardRecvBuffer.Clear();
            _systemConnect = true;
            UpdateConnectionDisplay();
            Log.WriteSystemLog(ModuleName, "UR System 已連線");
        }
        private void Dashboard_DisconnectEvent()
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            Log.WriteSystemLog(ModuleName, "UR System 已斷線");
        }
        private void Dashboard_ErrorEvent(string EX)
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            Log.WriteSystemLog(ModuleName, "UR System 異常斷線：" + EX);
        }
        private void Dashboard_CloseEvent()
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            Log.Write("Stop UR System connection");
        }
        private void Dashboard_DataArrivalEvent(string Data)
        {
            List<string> lines = new List<string>();
            lock (DashboardRecvBuffer)
            {
                DashboardRecvBuffer.Append(Data);
                string buffer = DashboardRecvBuffer.ToString();
                int end;
                while ((end = buffer.IndexOf('\n')) >= 0)
                {
                    string line = buffer.Substring(0, end).Trim();
                    buffer = buffer.Substring(end + 1);
                    if (line.Length > 0)
                        lines.Add(line);
                }
                if (buffer.Length > RecvBufferLimit)
                {
                    Log.Write("UR System -> AML buffer overflow, discard " + buffer.Length + " chars");
                    buffer = string.Empty;
                }
                DashboardRecvBuffer.Clear();
                DashboardRecvBuffer.Append(buffer);
            }

            foreach (string line in lines)
            {
                Log.Write("UR System -> AML", line);
                if (line.StartsWith(DashboardGreeting, StringComparison.OrdinalIgnoreCase))
                    continue;
                DashboardReplyQueue.EnQueue(line);
            }
        }

        /// <summary>
        /// 送出 Dashboard 指令 (自動補 \n) 並等待一行回覆；未連線或逾時回傳 null。
        /// 會阻塞等待回覆，請勿在 UI 執行緒呼叫。
        /// </summary>
        public string DashboardQuery(string Cmd)
        {
            if (IsOnUIThread)
            {
                Log.WriteSystemLog(ModuleName, "UR System 指令需等待回覆，不可在 UI 執行緒呼叫：" + Cmd);
                return null;
            }
            lock (DashboardLock)
            {
                if (!WaitDashboardConnect())
                {
                    Log.WriteSystemLog(ModuleName, "UR System 未連線，無法送出：" + Cmd);
                    return null;
                }
                DashboardReplyQueue.Clear();
                Log.Write("AML -> UR System", Cmd);
                if (!DashboardSocket.SendData(Cmd + "\n"))
                {
                    Log.WriteSystemLog(ModuleName, "UR System 送出失敗：" + Cmd);
                    return null;
                }
                string reply = DashboardReplyQueue.DeQueue(DashboardReplyTimeOut);
                if (reply == null)
                {
                    Log.WriteSystemLog(ModuleName, "UR System 回覆逾時：" + Cmd);
                    // 斷線重連，避免遲到的回覆被下一個指令誤收
                    SystemSocketDisconnect();
                }
                return reply;
            }
        }
        private bool WaitDashboardConnect()
        {
            if (SystemConnect)
                return true;
            DashboardSocketConnect();
            DateTime deadline = DateTime.Now.AddMilliseconds(DashboardConnectTimeOut);
            while (!SystemConnect && !_shutdown && DateTime.Now < deadline)
                Thread.Sleep(50);
            return SystemConnect;
        }

        /// <summary>
        /// 啟動主程式：Remote → Safety NORMAL → load → 核對程式 → 上電/解煞車 (RUNNING) → play → PLAYING。
        /// 會阻塞直到完成或逾時，請在背景執行緒呼叫。
        /// </summary>
        public bool DashboardStartProgram()
        {
            if (!BeginDashboardFlow("Start"))
                return false;
            try
            {
                if (!DashboardCheckRemoteAndSafety())
                    return false;

                string state = DashboardQryProgramState();
                if (state == null)
                    return false;
                if (state == "PLAYING")
                {
                    if (!DashboardCheckLoadedProgram())
                        return false;
                    Log.WriteSystemLog(ModuleName, "UR 主程式已在執行中：" + Dashboard_Program);
                    return true;
                }
                if (state != "STOPPED")
                {
                    Log.WriteSystemLog(ModuleName, "UR 程式狀態為 " + state + "，請確認後再啟動");
                    return false;
                }

                //if (!DashboardCheckReply("load " + Dashboard_Program, "Loading program"))
                //    return false;
                //if (!DashboardCheckLoadedProgram())
                //    return false;
                if (!DashboardWaitRobotRunning())
                    return false;
                if (!DashboardCheckReply("play", "Starting program"))
                    return false;
                if (!DashboardWaitProgramState("PLAYING"))
                    return false;

                Log.WriteSystemLog(ModuleName, "UR 主程式啟動完成：" + Dashboard_Program);
                return true;
            }
            finally
            {
                EndDashboardFlow();
            }
        }
        /// <summary>停止主程式並確認 programState 為 STOPPED；會阻塞，請在背景執行緒呼叫。</summary>
        public bool DashboardStopProgram()
        {
            if (!BeginDashboardFlow("Stop"))
                return false;
            try
            {
                string state = DashboardQryProgramState();
                if (state == null)
                    return false;
                if (state != "STOPPED" && !DashboardCheckReply("stop", "Stopped"))
                    return false;
                if (!DashboardWaitProgramState("STOPPED"))
                    return false;

                Log.WriteSystemLog(ModuleName, "UR 主程式已停止");
                return true;
            }
            finally
            {
                EndDashboardFlow();
            }
        }
        /// <summary>查詢程式狀態，回傳 STOPPED / PLAYING / PAUSED；失敗回傳 null</summary>
        public string DashboardQryProgramState()
        {
            string reply = DashboardQuery("programState");
            if (reply == null)
                return null;
            // 回覆格式：STOPPED Main.urp
            return reply.Trim().Split(' ')[0].ToUpperInvariant();
        }

        private bool IsOnUIThread { get { return IsHandleCreated && !InvokeRequired; } }
        private bool BeginDashboardFlow(string Name)
        {
            if (IsOnUIThread)
            {
                Log.WriteSystemLog(ModuleName, "UR System " + Name + " 需等待手臂回覆，不可在 UI 執行緒呼叫");
                return false;
            }
            if (Interlocked.CompareExchange(ref _dashboardFlowRunning, 1, 0) != 0)
            {
                Log.WriteSystemLog(ModuleName, "UR System 流程執行中，忽略 " + Name);
                return false;
            }
            Log.Write("UR System " + Name + " begin");
            return true;
        }
        private void EndDashboardFlow()
        {
            Interlocked.Exchange(ref _dashboardFlowRunning, 0);
        }
        private bool DashboardCheckRemoteAndSafety()
        {
            string reply = DashboardQuery("is in remote control");
            if (reply == null)
                return false;
            if (!string.Equals(reply.Trim(), "true", StringComparison.OrdinalIgnoreCase))
            {
                Log.WriteSystemLog(ModuleName, "UR 不在 Remote 模式，請在教導器切換至 Remote Control");
                return false;
            }

            reply = DashboardQuery("safetystatus");
            if (reply == null)
                return false;
            if (DashboardValue(reply, "Safetystatus:") != "NORMAL")
            {
                Log.WriteSystemLog(ModuleName, "UR 安全狀態非 NORMAL：" + reply);
                return false;
            }
            return true;
        }
        private bool DashboardCheckLoadedProgram()
        {
            string reply = DashboardQuery("get loaded program");
            if (reply == null)
                return false;
            // 回覆格式：Loaded program: /programs/MR/Main.urp
            const string prefix = "Loaded program:";
            string loaded = reply.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                ? reply.Substring(prefix.Length).Trim()
                : string.Empty;
            string expected = Dashboard_Program.Replace('\\', '/');
            bool match = loaded.Length > 0
                && (loaded == expected || loaded.EndsWith("/" + expected.TrimStart('/'), StringComparison.Ordinal));
            if (!match)
                Log.WriteSystemLog(ModuleName, "UR 載入程式不符，預期 " + Dashboard_Program + "，回覆：" + reply);
            return match;
        }
        private bool DashboardWaitRobotRunning()
        {
            bool powerOnSent = false;
            bool brakeReleaseSent = false;
            DateTime deadline = DateTime.Now.AddSeconds(DashboardTimeOut);
            while (true)
            {
                string reply = DashboardQuery("robotmode");
                if (reply == null)
                    return false;
                string mode = DashboardValue(reply, "Robotmode:");
                switch (mode)
                {
                    case "RUNNING":
                        return true;
                    case "POWER_OFF":
                        if (!powerOnSent)
                        {
                            if (!DashboardCheckReply("power on", "Powering on"))
                                return false;
                            powerOnSent = true;
                        }
                        break;
                    case "IDLE":
                        if (!brakeReleaseSent)
                        {
                            if (!DashboardCheckReply("brake release", "Brake releasing"))
                                return false;
                            brakeReleaseSent = true;
                        }
                        break;
                    case "BOOTING":
                    case "POWER_ON":
                        break;
                    default:
                        Log.WriteSystemLog(ModuleName, "UR 手臂狀態異常，停止啟動：" + reply);
                        return false;
                }
                if (DateTime.Now >= deadline)
                {
                    Log.WriteSystemLog(ModuleName, "UR 等待手臂 RUNNING 逾時，目前：" + reply);
                    return false;
                }
                Thread.Sleep(1000);
                if (_shutdown)
                    return false;
            }
        }
        private bool DashboardWaitProgramState(string Expected)
        {
            DateTime deadline = DateTime.Now.AddSeconds(DashboardTimeOut);
            while (true)
            {
                string state = DashboardQryProgramState();
                if (state == null)
                    return false;
                if (state == Expected)
                    return true;
                if (DateTime.Now >= deadline)
                {
                    Log.WriteSystemLog(ModuleName, "UR 等待程式狀態 " + Expected + " 逾時，目前：" + state);
                    return false;
                }
                Thread.Sleep(500);
                if (_shutdown)
                    return false;
            }
        }
        private bool DashboardCheckReply(string Cmd, string ExpectedPrefix)
        {
            string reply = DashboardQuery(Cmd);
            if (reply == null)
                return false;
            if (!reply.StartsWith(ExpectedPrefix, StringComparison.OrdinalIgnoreCase))
            {
                Log.WriteSystemLog(ModuleName, "UR System " + Cmd + " 失敗：" + reply);
                return false;
            }
            return true;
        }
        private static string DashboardValue(string Reply, string Prefix)
        {
            string value = Reply.Trim();
            if (value.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
                value = value.Substring(Prefix.Length).Trim();
            return value.ToUpperInvariant();
        }


        //=====Tool 指令集=====
        public void QryRobotStatus()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            SendCmdQueue.EnQueue("Qry,RobotStatus");
            Log.Write(ModuleName, "正在取得 Robot 目前狀態");
        }

        /// <summary>查詢 UR 回報的 Feeder Buffer 1~4 有無槍狀態。</summary>
        public void QryBufferStatus()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw new Exception(ModuleName + " is Disconnect 無法接受指令");
            }
            SendCmdQueue.EnQueue("Qry,PRESENT");
            Log.Write(ModuleName, "正在取得 Feeder Buffer 狀態");
        }

        public bool CmdRemote()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            lock (CmdLock)
                PendingCmds.Add(new PendingCmd { Cmd = URCommand.Remote });
            SendCmdQueue.EnQueue("Cmd," + URCommand.Remote.ToString());
            Log.Write(ModuleName, "正在執行 Robot " + URCommand.Remote.ToString());
            return true;
        }
        public bool CmdStandby()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            SetStandby(false);
            Busy = true;
            lock (CmdLock)
                PendingCmds.Add(new PendingCmd { Cmd = URCommand.Standby, EndEvtId = EVT_StandbyEnd });
            SendCmdQueue.EnQueue("Cmd," + URCommand.Standby.ToString());
            Log.Write(ModuleName, "正在執行 Robot " + URCommand.Standby.ToString());
            return true;
        }
        /// <summary>移至 MR 移動前的安全點位，收到 20003 END 才完成。</summary>
        public bool CmdHome()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            if (Busy || Lock)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作");
                return false;
            }
            SetRobotPosition(false, false);
            Busy = true;
            lock (CmdLock)
                PendingCmds.Add(new PendingCmd { Cmd = URCommand.Home, EndEvtId = EVT_HomeEnd });
            SendCmdQueue.EnQueue("Cmd," + URCommand.Home.ToString());
            Log.Write(ModuleName, "正在執行 Robot " + URCommand.Home.ToString());
            return true;
        }
        public static bool IsValidTransferCarrier(string carrierId)
        {
            return carrierId != null && !carrierId.Any(c => c < ' ' || c > '~' || c == ',' || c == '@' || c == '~');
        }

        public bool CmdTransfer(RobotStageType GetStage, int GetIndex, RobotStageType PutStage, int PutIndex,string Materialid = "123",bool SkipDoorVisionFlag = false, string ContinueAction = "")
        {
            if (!IsValidTransferCarrier(Materialid))
            {
                Log.WriteSystemLog(ModuleName, "Transfer carrier_id 含有不支援的字元");
                return false;
            }
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            if (Busy || Lock)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作");
                return false;

            }
            if (!Check_RobotBeforeTransfer(URCommand.Get, GetStage, GetIndex, Materialid))
                return false;
            if (!Check_RobotBeforeTransfer(URCommand.Put, PutStage, PutIndex, Materialid))
            {
                Check_RobotAfterTransfer(URCommand.Get, GetStage, GetIndex, ActionCancel);
                return false;
            }
            Busy = true;
            SetRobotPosition(false, false);
            var pending = new PendingCmd { Cmd = URCommand.Transfer, EndEvtId = EVT_RobotEnd, Target = GetStage.ToString(), Slot = GetIndex.ToString() };
            pending.Stages.Add(new ActionStage { Action = URCommand.Get, Stage = GetStage, PositionNumber = GetIndex });
            pending.Stages.Add(new ActionStage { Action = URCommand.Put, Stage = PutStage, PositionNumber = PutIndex });
            lock (CmdLock)
            {
                _transferFeederId = null;
                _transferCarrierId = null;
                _transferCodeCount = 0;
                PendingCmds.Add(pending);
            }
            string GetRobotCmd = (GetStage == RobotStageType.TOOL ? "Tool" : GetStage.ToString()) + "," + GetIndex.ToString();
            string PutRobotCmd = (PutStage == RobotStageType.TOOL ? "Tool" : PutStage.ToString()) + "," + PutIndex.ToString();
            // SkipDoorVisionFlag=true (同站已定位，不需重複補償) 才附加標記，false 時維持原本命令字串，相容既有協定
            string skipToken = SkipDoorVisionFlag ? ",SKIP" : ",";
            SendCmdQueue.EnQueue("Cmd,Transfer," + GetRobotCmd + "," + PutRobotCmd + "," + Materialid + skipToken + "," + ContinueAction);
            Log.Write(ModuleName, $"Transfer ({GetStage},{GetIndex} to {PutStage},{PutIndex}), MaterialID: {Materialid}, Skip Door Vision: {SkipDoorVisionFlag}, Continue Action: {ContinueAction}");
            Log.WriteSystemLog(ModuleName, "UR 手臂開始搬運");
            return true;
        }

        public int GetTransferCode(out string feederId, out string carrierId)
        {
            lock (CmdLock)
            {
                feederId = _transferFeederId;
                carrierId = _transferCarrierId;
                return _transferCodeCount;
            }
        }
        public bool CmdGet(RobotStageType GetStage, int GetIndex)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            if (Busy || Lock)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作");
                return false;

            }
            if (!Check_RobotBeforeTransfer(URCommand.Get, GetStage, GetIndex))
                return false;
            Busy = true;
            SetRobotPosition(false, false);
            var pending = new PendingCmd { Cmd = URCommand.Get, EndEvtId = EVT_GetEnd, Target = GetStage.ToString(), Slot = GetIndex.ToString() };
            pending.Stages.Add(new ActionStage { Action = URCommand.Get, Stage = GetStage, PositionNumber = GetIndex });
            lock (CmdLock)
                PendingCmds.Add(pending);
            string GetRobotCmd = GetStage.ToString() + "," + GetIndex.ToString();
            //SendCmdQueue.EnQueue("Cmd," + URCommand.Get.ToString() + "," + GetRobotCmd);
            SendCmdQueue.EnQueue("Cmd,GET,TOOL"); // 特規測試
            Log.Write(ModuleName, "Get (" + GetStage + "," + GetIndex + ")");
            Log.WriteSystemLog(ModuleName, "UR 手臂開始取料");
            return true;
        }
        public bool CmdPut(RobotStageType PutStage, int PutIndex)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            if (Busy || Lock)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作");
                return false;

            }
            if (!Check_RobotBeforeTransfer(URCommand.Put, PutStage, PutIndex))
                return false;
            Busy = true;
            SetRobotPosition(false, false);
            var pending = new PendingCmd { Cmd = URCommand.Put, EndEvtId = EVT_PutEnd, Target = PutStage.ToString(), Slot = PutIndex.ToString() };
            pending.Stages.Add(new ActionStage { Action = URCommand.Put, Stage = PutStage, PositionNumber = PutIndex });
            lock (CmdLock)
                PendingCmds.Add(pending);
            string PutRobotCmd = PutStage.ToString() + "," + PutIndex.ToString();
            //SendCmdQueue.EnQueue("Cmd," + URCommand.Transfer.ToString() + "," + PutRobotCmd);
            SendCmdQueue.EnQueue("Cmd,PUT,TOOL"); // 特規測試
            Log.Write(ModuleName, "Put (" + PutStage + "," + PutIndex + ")");
            Log.WriteSystemLog(ModuleName, "UR 手臂開始放料");
            return true;
        }
        //=====Before / After Transfer=====
        public bool Check_RobotBeforeTransfer(URCommand Action, RobotStageType Stage, int PositionNumber, string Infomation = "")
        {
            if (RobotBeforeAction == null)
            {
                Log.WriteSystemLog(ModuleName, "沒註冊 Check_RobotBeforeTransfer 不能用 Robot 唷");
                return false;
            }
            try
            {
                return RobotBeforeAction(Action, Stage, PositionNumber, Infomation);
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "Check_RobotBeforeTransfer 發生例外：" + ex.Message);
                return false;
            }
        }
        public bool Check_RobotAfterTransfer(URCommand Action, RobotStageType Stage, int PositionNumber, string Infomation = "")
        {
            if (RobotAfterAction == null)
            {
                Log.WriteSystemLog(ModuleName, "沒註冊 Check_RobotAfterTransfer 不能用 Robot 唷");
                return false;
            }
            try
            {
                return RobotAfterAction(Action, Stage, PositionNumber, Infomation);
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "Check_RobotAfterTransfer 發生例外：" + ex.Message);
                return false;
            }
        }
        private void SendAfterTransfer(PendingCmd pending, string info)
        {
            foreach (ActionStage stage in pending.Stages)
                Check_RobotAfterTransfer(stage.Action, stage.Stage, stage.PositionNumber, info ?? "");
        }

        //=====同步執行 (供背景流程使用)=====
        /// <summary>指令結束通知 (cmd, 是否成功, 失敗原因)</summary>
        public event Action<URCommand, bool, string> CommandCompleted;

        /// <summary>已連線、Remote 且未執行動作</summary>
        public bool IsReady { get { return Connect && ControlState == ToolControlState.Remote && !Busy; } }

        /// <summary>重設 AML 端的 Busy 顯示狀態；不會停止 UR 手臂實際動作。</summary>
        public void ClearBusy()
        {
            Busy = false;
            CurrentAction = "Idle";
            Log.WriteSystemLog(ModuleName, "已由 Troubleshooting 手動清除 Busy 狀態；請確認 UR 手臂已停止動作");
        }

        /// <summary>指令是否仍在執行中 (尚未收到結束)</summary>
        public bool IsCommandPending(URCommand cmd)
        {
            lock (CmdLock)
                return PendingCmds.Any(p => p.Cmd == cmd);
        }

        /// <summary>取得指令最近一次的結束結果</summary>
        public bool TryGetCommandResult(URCommand cmd, out bool success, out string reason)
        {
            lock (CmdLock)
            {
                KeyValuePair<bool, string> r;
                bool has = LastResults.TryGetValue(cmd, out r);
                success = has && r.Key;
                reason = has ? r.Value : null;
                return has;
            }
        }

        /// <summary>依指令分派送出 (不等待結束，結束由 CommandCompleted 通知)</summary>
        public bool SendCommand(URCommand cmd, string target = null, int slot = 0)
        {
            switch (cmd)
            {
                case URCommand.Remote: return CmdRemote();
                //case URCommand.Local: return CmdLocal();
                //case URCommand.AlmClear: return CmdAlmClear();
                case URCommand.Home: return CmdHome();
                case URCommand.Standby: return CmdStandby();
                //case URCommand.GoBarcode: return CmdGoBarcode(target, slot);
                case URCommand.Get: return CmdGet(RobotStageType.TOOL, slot);
                case URCommand.Put: return CmdPut(RobotStageType.TOOL, slot);
                case URCommand.Transfer:
                    return string.Equals(target, "MR", StringComparison.OrdinalIgnoreCase)
                        ? CmdTransfer(RobotStageType.MR, slot, RobotStageType.TOOL, 1, string.Empty)
                        : CmdTransfer(RobotStageType.TOOL, 3, RobotStageType.MR, slot, string.Empty);
                //case URCommand.Clamp: return CmdClamp();
                //case URCommand.Unclamp: return CmdUnclamp();
                default: return false;
            }
        }

        //=====Alarm=====
        private void SendAlarm(int ALID)
        {
            SendDeviceAlarm(ALID.ToString(), AlarmTable.GetDescription(ALID));
        }
        /// <summary>UR 設備回報的 Alarm (code 無法預先定義，描述僅首次寫入 SQL)</summary>
        private void SendDeviceAlarm(string Code, string Description)
        {
            Log.Write("Alarm " + Code + ": " + Description);
            if (Alarm != null)
                Alarm(Code, Description);
        }

        //=====UI=====
        private void SetRobotPosition(bool? home, bool? standby)
        {
            int homeState = home == null ? HomeUnknown : home == true ? HomeYes : HomeNo;
            int standbyState = standby == null ? HomeUnknown : standby == true ? HomeYes : HomeNo;
            if (_homeState == homeState && _standbyState == standbyState)
                return;
            _homeState = homeState;
            _standbyState = standbyState;
            Log.Write("Home : " + HomeText() + ", Standby : " + StandbyText());
            RunOnUI(UpdateRobotDisplay);
        }
        private void SetStandby(bool? standby)
        {
            int state = standby == null ? HomeUnknown : standby == true ? HomeYes : HomeNo;
            if (_standbyState == state)
                return;
            _standbyState = state;
            Log.Write("Home : " + HomeText() + ", Standby : " + StandbyText());
            RunOnUI(UpdateRobotDisplay);
        }
        private string HomeText()
        {
            bool? home = IsHome;
            return home == null ? "Unknown" : home == true ? "Home" : "NoHome";
        }
        private string StandbyText()
        {
            bool? standby = IsStandby;
            return standby == null ? "Unknown" : standby == true ? "Standby" : "NoStandby";
        }
        private void SetBarcodeLabel(string barcode1, string barcode2)
        {
            if (InvokeRequired)
            {
                this.BeginInvoke(new MethodInvoker(delegate () { SetBarcodeLabel(barcode1, barcode2); }));
                return;
            }
            lblBarcode.Text = "Barcode : " + barcode1 + " / " + barcode2;
        }

        //=====Robot 示意圖=====
        private void UpdateRobotDisplay()
        {
            picRobot.BackgroundImage = _gripperClosed == true
                ? CommonMobileRobot.Properties.Resources.UR_RobotWithFeeder
                : CommonMobileRobot.Properties.Resources.UR_Robot;
            picLight.Image = !_connect
                ? CommonMobileRobot.Properties.Resources.UR_Red_Light
                : _busy
                    ? CommonMobileRobot.Properties.Resources.UR_Yellow_Light
                    : CommonMobileRobot.Properties.Resources.UR_Green_Light;

            lblRobotState.Text = "State : " + (!_connect ? "Offline" : _busy ? _currentAction : "Ready");
            lblRobotGripper.Text = "Gripper : " + (_gripperClosed == null ? "Unknown" : _gripperClosed == true ? "Clamp" : "Unclamp");
            picRobotHome.Image = IsHome == true
                ? CommonMobileRobot.Properties.Resources.UR_Home
                : CommonMobileRobot.Properties.Resources.UR_NotHome;
        }

        private TS_UR CommandForm;
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (CommandForm == null || CommandForm.IsDisposed)
                CommandForm = new TS_UR(this);
            CommandForm.Show();
            CommandForm.BringToFront();
        }
    }
}
