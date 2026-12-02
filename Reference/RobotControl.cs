using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using EasyModbus;
using AML_Library;
using System.Globalization;

namespace AML
{
    public partial class RobotControl : UserControl
    {
        public enum RobotProcessState { Busy, Idle, Alarm };
        public enum RobotStageType { Shelf, Port1, Port2, Stocker, Robot, Unknown };
        public enum RobotTransType { Put_Standby, Put_Home, Put_NoHome };
        public enum RobotJogType { Tool, Robot, Joint_1, Joint_2, Joint_3, Joint_4, Joint_5, Joint_6 }
        public enum RobotMotionType { P2P, Line };
        public enum RobotDevelopType { Zup2Safe, h_trigger }
        public enum RobotMappingState { Upper, Layer, Lower, Empty, Unknown = 99 };
        public enum RobotActionItem
        {
            Initial, Transfer, TransferGetEnd, RobotPresent, RobotAbsent, Transfer_PutCheck, Get, Put, TeachGet, Home, Mapping, Jog, Clamp, CalibCamera, Developer, Servo,
            StopMotion, RunMotion, ResetError, PoseData, HeartBeat, CameraEnd, Zup2Safe,
            put, Unknown, RobotStatus
        };
        public enum RobotTrafficType { Ready, Busy, Alarm, Unknown };
        public struct RobotInfo
        {
            public RobotActionItem Motion;
            public RobotStageType Position;
            public string index;
        }
        public delegate bool RobotBeforeTransferEvent(RobotActionItem Action, RobotStageType Stage, int PositionNumber, string Info = "");
        public delegate bool RobotAfterTransferEvent(RobotActionItem Action, RobotStageType Stage, int PositionNumber, string Info = "");
        public delegate bool RobotNeedAOIOffsetEvent(RobotStageType Stage, double[] BasePose, ref double[] NewPose);
        public event RobotBeforeTransferEvent RobotBeforeAction;
        public event RobotAfterTransferEvent RobotAfterAction;
        public event RobotNeedAOIOffsetEvent RobotNeedAOIOffset;
        public event AlarmEvent Alarm;
        public event MotionEvent Event;
        public event MotionWithValueEvent EventWithValue;

        public AML_LogPage Log = new AML_LogPage();
        public Object MotionLock = new Object();

        public Label ConnectLabel = new Label();


        private ModbusClient UltraSonic;
        private SocketServer SocketMotion;
        private SocketClient SocketSystem;
        private Thread SendMotion_CmdThread;
        private Thread SendSystem_CmdThread;
        private BlockQueue<string> SendMotionQueue = new BlockQueue<string>();
        private BlockQueue<string> SendSystemQueue = new BlockQueue<string>();

        private char[] RobotSensorStatus = new char[5]; //Clamp,Lock,Trigger,PL,PS
        private double[] USonicThres = new double[4];
        private double[] USonicSTK = new double[2];
        private string Robot_MotionIP, Robot_SystemIP, Robot_USonicIP;
        private int Robot_MotionPort, Robot_SystemPort, Robot_USonicPort;
        private double UltraSonicRange;

        public double[] MaxCameraOffset = new double[3];
        public string CurrentRobotPose;
        public int BusyTime;
        public int ModuleNumber = 9;
        public string ModuleName = "Robot";
        public RobotMappingState MappingState = RobotMappingState.Unknown;
        //private RobotActionItem LastMotion = RobotActionItem.Unknown;
        RobotInfo LastRobotInfo = new RobotInfo();
        //====Reply Flag====
        public bool TransCycleStop = true;
        public bool GetRobotReply = false;
        private bool HeartBeatFlag = false;
        private bool HeartBeatConnect = true;
        public bool MappingRetryFlag = false;
        public bool FirstQryStatus = true;
        public bool MappingAllExcuting = false;
        private bool Ultrasonic_Current_Flag = true;
        //========狀態========
        private bool _sysConnect;
        private bool _movConnect;
        private bool _usonicConnect;
        private bool _connect;
        private bool _busy;
        private bool _runMotion;
        private bool _alarm;
        private bool _home;
        private bool _showHeartBeat;
        private string _version;
        private RobotTrafficType _status;

        //========設定========
        public string Version
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Version = value; }));
                    return;
                }
                VersionLabel.Text = value;
                _version = value;
            }
            get { return _version; }
        }
        public string Info
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Info = value; }));
                    return;
                }
                Object.Info = value;
            }
            get { return Object.Info; }
        }
        public string Id
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Id = value; }));
                    return;
                }
                Object.Id = value;
            }
            get { return Object.Id; }
        }
        public ObjPresentState Present
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Present = value; }));
                    return;
                }
                Object.Present = value;
            }
            get { return Object.Present; }
        }
        public bool SysConnect
        {
            set
            {
                _sysConnect = value;
                if (InvokeRequired)
                    this.Invoke(new MethodInvoker(delegate() { picSysConnect.Image = (value ? AML.Properties.Resources.Green_On : AML.Properties.Resources.Green_Off); }));
                else
                    picSysConnect.Image = (value ? AML.Properties.Resources.Green_On : AML.Properties.Resources.Green_Off);
            }
            get { return _sysConnect; }
        }
        public bool MovConnect
        {
            set
            {
                _movConnect = value;
                if (InvokeRequired)
                    this.Invoke(new MethodInvoker(delegate() { picMovConnect.Image = (value ? AML.Properties.Resources.Green_On : AML.Properties.Resources.Green_Off); }));
                else
                    picMovConnect.Image = (value ? AML.Properties.Resources.Green_On : AML.Properties.Resources.Green_Off);
            }
            get { return _movConnect; }
        }
        public bool USonicConnect
        {
            set
            {
                _usonicConnect = value;
                if (InvokeRequired)
                    this.Invoke(new MethodInvoker(delegate() { picUSonic.Image = (value ? AML.Properties.Resources.Green_On : AML.Properties.Resources.Green_Off); }));
                else
                    picUSonic.Image = (value ? AML.Properties.Resources.Green_On : AML.Properties.Resources.Green_Off);
            }
            get { return _usonicConnect; }
        }
        public bool Connect
        {
            set
            {
                _connect = value;
                if (InvokeRequired)
                    this.Invoke(new MethodInvoker(delegate() { ConnectLabel.BackColor = (value ? Color.LightGreen : Color.Red); }));
                else
                {
                    ConnectLabel.BackColor = (value ? Color.LightGreen : Color.Red);
                    Status = value ? Status : RobotTrafficType.Alarm;
                }

                if (!value)
                    SetRobotNOThomeAndUnknown();
            }
            get { return _connect; }
        }
        public bool Busy
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Busy = value; }));
                    return;
                }
                //BusyLabel.Visible = value;
                if (value)
                    Home = false;

                _busy = value;
                Status = value ? RobotTrafficType.Busy : Status;
            }
            get { return _busy; }
        }
        public bool RunMotion
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { RunMotion = value; }));
                    return;
                }
                _runMotion = value;
                //StopMotionLabel.Text = value?"Normal":"STOP";
                //StopMotionLabel.BackColor =  value?Color.LightGreen:Color.LightPink;
                Status = value ? Status : RobotTrafficType.Alarm;
            }
            get { return _runMotion; }
        }
        public bool AlarmStatus
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { AlarmStatus = value; }));
                    return;
                }
                //AlarmLabel.Visible = value;
                _alarm = value;
                Status = value ? RobotTrafficType.Alarm : Status;
            }
            get { return _alarm; }
        }
        public bool Home
        {
            set
            {
                _home = value;
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate()
                    {
                        picHome.Image = (value ? AML.Properties.Resources.Home : AML.Properties.Resources.NotHome);
                        picHomelabel.Text = (value ? "Home" : "NotHome");
                        //Status = value ? RobotTrafficType.Ready : Status;
                    }));
                    return;
                }

                else
                {
                    picHome.Image = (value ? AML.Properties.Resources.Home : AML.Properties.Resources.NotHome);
                    picHomelabel.Text = (value ? "Home" : "NotHome");
                    Status = value ? RobotTrafficType.Ready : Status;
                }

            }
            get { return _home; }
        }
        public bool ShowHeartBeat
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { ShowHeartBeat = value; }));
                    return;
                }
                _showHeartBeat = value;
            }
            get { return _showHeartBeat; }
        }
        public string Speed
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Speed = value; }));
                    return;
                }
                txtRobotSpeed.Text = value;
            }
            get { return txtRobotSpeed.Text; }
        }
        public RobotTrafficType Status
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Status = value; }));
                    return;
                }
                _status = value;
                switch (value)
                {
                    case RobotTrafficType.Ready:
                        pictraffic.Image = AML.Properties.Resources.traffic_green;
                        trafficlabel.Text = "Ready";
                        break;
                    case RobotTrafficType.Busy:
                        pictraffic.Image = AML.Properties.Resources.traffic_yellow;
                        trafficlabel.Text = "Busy";
                        break;
                    case RobotTrafficType.Alarm:
                        pictraffic.Image = AML.Properties.Resources.traffic_red;
                        trafficlabel.Text = "Alarm";
                        break;
                    default:
                        pictraffic.Image = AML.Properties.Resources.traffic_red;
                        trafficlabel.Text = "Unknown";
                        break;
                }
            }
            get { return _status; }
        }

        #region SECS Item
        private string ALID_Robot_HeartBeatDisconnect = "7000000";
        private string ALID_Robot_RunMotionIsStopped = "7000001";
        private string ALID_Robot_CommandStatusTimeout = "7000002";     //先別砍 但Core有一樣的
        private string ALID_Robot_MappingUnknown = "7000003";
        private string ALID_Robot_StatusDisconnect = "7000004";
        private string ALID_Robot_StatusAlarm = "7000005";
        private string ALID_Robot_Busy = "7000006";
        private string ALID_Robot_ServoOff = "7000007";
        private string ALID_Robot_NotHome = "7000008";
        private string ALID_Robot_MappingING = "7000009";
        private string ALID_Robot_ClampAndLockDiff = "7000010";
        private string ALID_Robot_HandIsNotEmpty = "7000011";
        private string ALID_Robot_InitialPositionError = "7000012";
        private string ALID_Robot_FoupToBoardStorage = "7000013";
        private string ALID_Robot_CrossoverLP = "7000014";
        private string ALID_Robot_ShelftoShelf = "7000015";
        private string ALID_Robot_HandIsEmptyOrUnknown = "7000016";
        private string ALID_Robot_SystemDisconnect = "7010000";
        private string ALID_Robot_MotionDisconnect = "7020000";
        private string ALID_Robot_UltraSonicDisconnect = "7030000";
        #endregion
        #region Robot Event Item
        enum RobotEvt
        {
            transferStart,
            transferEnd,
            transferGetEnd,
            getStart,
            getEnd,
            putStart,
            putEnd,
            teachgetStart,
            teachgetEnd,
            homeStart,
            homeEnd,
            mappingStart,
            mappingEnd,
            jogStart,
            jogEnd,
            clampStart,
            clampEnd,
            calibcameraStart,
            calibcameraEnd,
            developerStart,
            developerEnd,
            servoStart,
            servoEnd,
            stopmotionStart,
            stopMotionEnd,
            runMotionStart,
            runMotionEnd,
            resetErrorStart,
            resetErrorEnd,
            robotPresent,
            robotAbsent,
            InitialEnd,
        }
        #endregion

        private string mapping_result = string.Empty;


        //=====Initial=====
        public RobotControl()
        {
            InitializeComponent();
        }
        public void Initial()
        {
            #region Log / Seting.xml Initial
            string LogPath = XML.Read("Setting/Form1/Logfolder", "D:\\AML");
            int LogCounterLimit = Convert.ToInt32(XML.Read("Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToInt32(XML.Read("Setting/Form1/LogFolderLimit", "30"));

            string XmlNode = "Setting/Robot/Robot_";
            Robot_SystemIP = XML.Read(XmlNode + "SystemSocket", "IP", "127.0.0.1");
            Robot_SystemPort = Convert.ToInt32(XML.Read(XmlNode + "SystemSocket", "Port", "1000"));
            Robot_MotionIP = XML.Read(XmlNode + "MotionSocket", "IP", "127.0.0.1");
            Robot_MotionPort = Convert.ToInt32(XML.Read(XmlNode + "MotionSocket", "Port", "1000"));
            Robot_USonicIP = XML.Read(XmlNode + "SensorSocket", "IP", "127.0.0.1");
            Robot_USonicPort = Convert.ToInt32(XML.Read(XmlNode + "SensorSocket", "Port", "1000"));
            USonicThres[0] = Convert.ToDouble(XML.Read(XmlNode + "SensorThreshold", "Upper", "0"));
            USonicThres[1] = Convert.ToDouble(XML.Read(XmlNode + "SensorThreshold", "Layer", "0"));
            USonicThres[2] = Convert.ToDouble(XML.Read(XmlNode + "SensorThreshold", "Lower", "0"));
            USonicThres[3] = Convert.ToDouble(XML.Read(XmlNode + "SensorThreshold", "Empty", "0"));
            USonicSTK[0] = Convert.ToDouble(XML.Read(XmlNode + "SensorSTK", "Upper", "0"));
            USonicSTK[1] = Convert.ToDouble(XML.Read(XmlNode + "SensorSTK", "Empty", "0"));
            MaxCameraOffset[0] = Convert.ToDouble(XML.Read(XmlNode + "MaxCameraOffset", "X", "3"));
            MaxCameraOffset[1] = Convert.ToDouble(XML.Read(XmlNode + "MaxCameraOffset", "Y", "3"));
            MaxCameraOffset[2] = Convert.ToDouble(XML.Read(XmlNode + "MaxCameraOffset", "RZ", "0.5"));
            BusyTime = Convert.ToInt32(XML.Read(XmlNode + "BusyTime", "30"));
            UltraSonicRange = Convert.ToDouble(XML.Read(XmlNode + "Ultrasonic_range", "6"));
            ModuleName = XML.Read(XmlNode + "Name", "Unknown");
            Ultrasonic_Current_Flag = XML.Read("Setting/Robot/Robot_Ultrasonic_current", "False").ToUpper() == "TRUE" ? true : false;
            Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
            Log.Write(ModuleName, "System SocketIP: " + Robot_SystemIP + ", SocketPort: " + Robot_SystemPort + ",BusyTime: " + BusyTime);
            Log.Write(ModuleName, "Motion SocketIP: " + Robot_MotionIP + ", SocketPort: " + Robot_MotionPort + ",BusyTime: " + BusyTime);
            #endregion

            //===== Tool Socket Initial =====
            try
            {
                VersionLabel.Text = "SW : Unknown";
                ConnectLabel.BackColor = System.Drawing.Color.Red;
                ConnectLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                ConnectLabel.Dock = System.Windows.Forms.DockStyle.Right;
                ConnectLabel.Text = ModuleName;
                ConnectLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

                SocketSystem = new SocketClient(Robot_SystemIP, Robot_SystemPort);
                SocketSystem.ConnectEvent += SocketSystem_ConnectEvent;
                SocketSystem.DataArrivalEvent += SocketSystem_DataArrivalEvent;
                SocketSystem.DisconnectEvent += SocketSystem_DisconnectEvent;
                SocketSystem.ErrorEvent += SocketSystem_ErrorEvent;
                SocketSystem.CloseEvent += SocketSystem_CloseEvent;

                SocketMotion = new SocketServer(Robot_MotionIP, Robot_MotionPort);
                SocketMotion.ConnectEvent += SocketMotion_ConnectEvent;
                SocketMotion.DataArrivalEvent += SocketMotion_DataArrivalEvent;
                SocketMotion.DisconnectEvent += SocketMotion_DisconnectEvent;
                SocketMotion.ErrorEvent += SocketMotion_ErrorEvent;
                SocketMotion.CloseEvent += SocketMotion_CloseEvent;

                UltraSonic = new ModbusClient(Robot_USonicIP, Robot_USonicPort);
                UltraSonic.ConnectedChanged += UltraSonic_ConnectedChanged;

                SendSystem_CmdThread = new Thread(SendSystemThread_Dowork);
                SendSystem_CmdThread.IsBackground = true;
                SendSystem_CmdThread.Start();

                SendMotion_CmdThread = new Thread(SendMotionThread_Dowork);
                SendMotion_CmdThread.IsBackground = true;
                SendMotion_CmdThread.Start();

                //Robot_HeartBeatThread = new Thread(RobotHeartBeat);
                //Robot_HeartBeatThread.IsBackground = false;

                SocketMotion.Listening(Robot_MotionIP, Robot_MotionPort);
                SocketSystem.Socket_Connect();
                UltraSonic.Connect();

                LastRobotInfo.Motion = RobotActionItem.Unknown;
                LastRobotInfo.Position = RobotStageType.Unknown;
                LastRobotInfo.index = string.Empty;

                Thread JAY = new Thread(() =>
                {
                    RobotHeartBeat();
                });
                JAY.Start();
            }
            catch (Exception ex)
            { Log.WriteSystemLog(ModuleName, ModuleName + " Socket Initial Fail: " + ex.Message); }


        }

        public string GetSqlRobotPoseEC(RobotStageType Stage, int BinNumber)
        {
            string ECID = "90" + ((int)Stage).ToString() + BinNumber.ToString().PadLeft(4, '0');
            string[] PoseEC = MySQL.ReadEC(ECID).Split(','); PoseEC[2] = "600";  //固定 Z=600，以免撞車

            return string.Join(",", PoseEC);
        }
        public string GetSqlRobotPoseSV(RobotStageType Stage, int BinNumber)
        {
            string SVID = "90" + ((int)Stage).ToString() + BinNumber.ToString().PadLeft(4, '0');
            string SV_Value = MySQL.ReadSV(SVID);
            if (SV_Value != "0,0,0,0,0,0" && SV_Value != string.Empty && SV_Value != null)
                return SV_Value;
            else
                return GetSqlRobotPoseEC(Stage, BinNumber);
        }
        public void SetSqlRobotPoseSV(RobotStageType Stage, int BinNumber, string Pose)
        {
            string SVID = "90" + ((int)Stage).ToString() + BinNumber.ToString().PadLeft(4, '0');
            MySQL.SetSV(SVID, Pose);
        }

        private void UpdateConnectStatus()
        {
            Connect = SysConnect && MovConnect && USonicConnect;
            if (!MovConnect)
            {
                HeartBeatFlag = false;
            }
            if (Connect)
            {

                QryRobotStatus();
            }
            else
                FirstQryStatus = true;
        }
        private void SetRobotNOThomeAndUnknown()
        {
            Home = false;
            Present = ObjPresentState.Unknown;
            Speed = string.Empty;
            Status = RobotTrafficType.Unknown;
        }
        private bool RobotMotion_SelfPrecheck(bool CheckMustHome = true, bool CheckMustRunmotion = true, bool CheckMappingExcuting = true, bool CheckMustInterlock = true)
        {
            if (!Connect)//包含 RobotMotion + Robot System + Ultrasonic 三個連線狀態
            {
                string alarm_description = ALID_Robot_StatusDisconnect + ",Robot Status is disconnect. Command Fail";
                throw new Exception("Robot Motion Precheck Error : Robot is Disconnect 無法接受指令," + alarm_description);
            }
            if (AlarmStatus)
            {
                string alarm_description = ALID_Robot_StatusAlarm + ",Robot Status is Alarm. Command Fail";
                throw new Exception("Robot Motion Precheck Error : Robot 為Alarm狀態，請現場確認 Robot 狀態後，使用左下角清除錯誤," + alarm_description);
            }
            if (Busy)
            {
                string alarm_description = ALID_Robot_Busy + ",Robot is Busy. Command Fail";
                throw new Exception("Robot Motion Precheck Error : Robot Busy，請現場確認 Robot 狀態後，使用左下角清除錯誤," + alarm_description);
            }
            if (CheckMustRunmotion && !RunMotion)
            {
                string alarm_description = ALID_Robot_ServoOff + ",Robot Servo Off. Command Fail";
                throw new Exception("Robot Motion Precheck Error : Robot Servo Off，請現場確認 Robot 狀態後，使用左下角清除錯誤," + alarm_description);
            }
            if (CheckMustHome && !Home)
            {
                string alarm_description = ALID_Robot_NotHome + ",Robot is not Home. Command Fail";
                throw new Exception("Robot Motion Precheck Error : Robot is not Home，請現場確認 Robot 狀態後，下Home," + alarm_description);
            }
            if (CheckMappingExcuting && MappingAllExcuting)
            {
                string alarm_description = ALID_Robot_MappingING + ",Robot is Mapping. Command Fail";
                throw new Exception("Robot Motion Precheck Error : Robot 尚在執行 Mapping，請現場確認 Robot 狀態後下Home," + alarm_description);
            }
            char[] Status = UpdateRobotSensorStatus();
            if (Status[0] != Status[1] && CheckMustInterlock)
            {
                string alarm_description = ALID_Robot_ClampAndLockDiff + ",Robot Clamp and Lock is different. Command Fail";
                throw new Exception("Robot Motion Precheck Error : Robot Clamp 跟 lock狀態不一致，請現場確認Robot狀態," + alarm_description);
            }

            return true;
        }
        private void UltraSonic_ConnectedChanged(object sender)
        {
            if (UltraSonic.Connected)
            {
                USonicConnect = true;
                Log.Write(ModuleName, ModuleName + " UltraSonic connect successful");
                Log.WriteSystemLog(ModuleName, ModuleName + " UltraSonic connect successful");
            }
            else
            {
                USonicConnect = false;
                Log.Write(ModuleName, ModuleName + " UltraSonic disconnect");
                Log.WriteSystemLog(ModuleName, ModuleName + " UltraSonic disconnect");
                SendAlarm(ALID_Robot_UltraSonicDisconnect, ModuleName + " UltraSonic disconnect");
            }
            UpdateConnectStatus();
            //throw new NotImplementedException();
        }

        //=====Socket=====
        public void SocketConnect()
        {
            if (!SysConnect)
                SocketSystem.Socket_Connect();
            if (!MovConnect)
                SocketMotionConnect();
            if (!USonicConnect)
                UltraSonic.Connect();
        }
        public void SocketDisconnect()
        {
            SocketSystem.Socket_Close();
            SocketMotionDisConnect();
            if (UltraSonic != null)
                UltraSonic.Disconnect();
        }
        public void SocketMotionConnect()     // Form1 手動重連
        {
            MovConnect = false;
            SocketMotion.Socket_Close();
            SocketMotion.Listening();
            Thread ConnectCheck = new Thread(() =>
            {
                Thread.Sleep(3000);
                if (!MovConnect)
                    SendAlarm(ALID_Robot_MotionDisconnect, ModuleName + " motion disconnect");
            });
            ConnectCheck.Start();
        }
        public void SocketMotionDisConnect()  // Form1 手動斷線
        {
            MovConnect = false;
            SocketMotion.Socket_Close();
            UpdateConnectStatus();
        }
        public void SocketUltraSonicConnect()
        {
            if (USonicConnect)
                UltraSonic.Disconnect();
            UltraSonic.Connect();
        }
        public void SocketUltraSonicDisconnect()
        {
            UltraSonic.Disconnect();
        }

        private void SocketMotion_ConnectEvent()
        {
            MovConnect = true;
            Log.Write(ModuleName, ModuleName + " motion connect successful");
            Log.WriteSystemLog(ModuleName, ModuleName + " motion connect successful");
            UpdateConnectStatus();
        }
        private void SocketMotion_CloseEvent()
        {
            MovConnect = false;
            Log.Write(ModuleName, ModuleName + " motion disconnect");
            Log.WriteSystemLog(ModuleName, ModuleName + " motion disconnect");
            UpdateConnectStatus();
        }
        private void SocketMotion_ErrorEvent(string ex)
        {
            MovConnect = false;
            Log.Write(ModuleName, ex);
            Log.WriteSystemLog(ModuleName, ModuleName + " motion disconnect:" + ex);
            SendAlarm(ALID_Robot_MotionDisconnect, ModuleName + " motion disconnect");
            UpdateConnectStatus();
        }
        private void SocketMotion_DisconnectEvent()
        {
            MovConnect = false;
            Log.Write(ModuleName, ModuleName + " motion disconnect");
            Log.WriteSystemLog(ModuleName, ModuleName + " motion disconnect");
            SendAlarm(ALID_Robot_MotionDisconnect, ModuleName + " motion disconnect");
            //Thread ConnectCheck = new Thread(() =>
            //{
            //    Thread.Sleep(3000);
            //    if (!MovConnect)
            //        SendAlarm(ALID_Disconnect, ModuleName + " motion disconnect");
            //});
            //ConnectCheck.Start();
            UpdateConnectStatus();
        }
        private void SocketMotion_DataArrivalEvent(string Data)
        {
            string[] Received_data;
            string[] token;
            string[] Seperators = new string[] { "\r\n" };
            Received_data = Data.ToString().Split(new char[] { '@' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < Received_data.Length; i++)
            {
                if (Received_data[i].StartsWith("~"))
                {
                    token = Received_data[i].Substring(1).Split(',');
                    if (token.Length < 1)
                        Log.WriteSystemLog(ModuleName + " -> AML", Received_data[i]);
                    else
                    {
                        try
                        {
                            if (!Received_data[i].Contains(RobotActionItem.HeartBeat.ToString()))
                                Log.Write(ModuleName + " -> AML", Received_data[i] + "@\r\n");   // 先寫Log再進 Handler
                            RobotRecHandler(Received_data[i].Substring(1).Split(','));
                        }
                        catch (Exception ex)
                        {
                            Log.Write(ModuleName + " -> AML", ex.ToString());
                        }
                    }
                }
                //Log.Write("Robot1 -> UI", Received_data[i] + "\r\n");
            }
        }

        private void SocketSystem_ConnectEvent()
        {
            SysConnect = true;
            Log.Write(ModuleName, ModuleName + " system connect successful");
            Log.WriteSystemLog(ModuleName, ModuleName + " system connect successful");
            UpdateConnectStatus();
        }
        private void SocketSystem_CloseEvent()
        {
            SysConnect = false;
            Log.Write(ModuleName, ModuleName + " system disconnect");
            Log.WriteSystemLog(ModuleName, ModuleName + " system disconnect");
            UpdateConnectStatus();
        }
        private void SocketSystem_ErrorEvent(string ex)
        {
            SysConnect = false;
            Log.Write(ModuleName, ex);
            Log.WriteSystemLog(ModuleName, ModuleName + " system disconnect:" + ex);
            SendAlarm(ALID_Robot_SystemDisconnect, ModuleName + " system disconnect");
            UpdateConnectStatus();
        }
        private void SocketSystem_DisconnectEvent()
        {
            SysConnect = false;
            Log.Write(ModuleName, ModuleName + " system disconnect");
            Log.WriteSystemLog(ModuleName, ModuleName + " system disconnect");
            SendAlarm(ALID_Robot_SystemDisconnect, ModuleName + " system disconnect");
            //Thread ConnectCheck = new Thread(() =>
            //{
            //    Thread.Sleep(3000);
            //    if (!Connect)
            //        SendAlarm(ALID_Disconnect, ModuleName + " system disconnect");
            //});
            //ConnectCheck.Start();
            UpdateConnectStatus();
        }
        private void SocketSystem_DataArrivalEvent(string Data)
        {
            string[] Received_data;
            string[] token;
            string[] Seperators = new string[] { "\r\n" };
            //Received_data = Data.ToString().Split(Seperators, StringSplitOptions.RemoveEmptyEntries);
            Received_data = Data.ToString().Split(new char[] { '@' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < Received_data.Length; i++)
            {
                if (Received_data[i].StartsWith("~"))
                {
                    token = Received_data[i].Substring(1).Split(',');
                    if (token.Length < 1)
                        Log.WriteSystemLog(ModuleName + " -> UI", Received_data[i]);
                    else
                    {
                        try
                        {
                            Log.Write(ModuleName + " -> UI", Received_data[i] + "@\r\n");   // 先寫Log再進 Handler
                            RobotRecHandler(Received_data[i].Substring(1).Split(','));
                        }
                        catch (Exception ex)
                        {
                            Log.Write(ModuleName + " -> UI", ex.ToString());
                        }
                    }
                }
                //Log.Write("Robot1 -> UI", Received_data[i] + "\r\n");
            }
        }
        private void SendAfterTransfer(RobotActionItem Action, RobotStageType StageType, int number, string info = "")
        {
            if (RobotAfterAction != null)
                RobotAfterAction(Action, StageType, number, info);
        }


        //=====通訊處理=====
        private void RobotRecHandler(string[] Received)
        {
            int Port;
            int tempIndex;
            RobotControl.RobotStageType tempStage;
            try
            {
                HeartBeatFlag = true; // test robot connect OK or not
                switch (Received[0])
                {
                    case "Ack":
                        #region Ack
                        if (Received[Received.Length - 2] != "0")
                        {
                            Log.WriteSystemLog(ModuleName, "機台拒絕" + Received[1] + " 指令");
                            return;
                        }
                        #endregion
                        break;
                    case "Ans":
                        #region Ans
                        switch (Received[1])
                        {
                            case "robotstatus":
                                //Status 列項順序未出來
                                //Busy = (Received[2] != "Idle");
                                AlarmStatus = (Received[3] == "Alarm");
                                Home = (Received[4] == "Home");
                                bool ServoOn = (Received[5] == "Servo_On");
                                switch (Received[6])
                                {
                                    case "ObjOnHand":
                                        if (Present == ObjPresentState.Absent || Present == ObjPresentState.Unknown)
                                            Present = ObjPresentState.Unknown;
                                        break;
                                    case "HandEmpty":
                                        Present = ObjPresentState.Absent;
                                        break;
                                    case "Unknown":
                                        Present = ObjPresentState.Unknown;
                                        break;
                                    default:
                                        Log.WriteSystemLog(ModuleName, "Robot reply present status undefined");
                                        break;
                                }
                                Busy = (Received[2] != "Idle");
                                Status = ((Received[2] == "Idle" && Received[3] != "Alarm") && ServoOn) ? RobotTrafficType.Ready : Status;
                                Speed = Received[7];
                                Log.WriteSystemLog(ModuleName, "RobotStatus: " + Received[2]);

                                SendAfterTransfer(RobotActionItem.RobotStatus, RobotStageType.Robot, -1);

                                GetRobotReply = true;
                                break;
                            case "CurrentPose":
                                Log.WriteSystemLog(ModuleName, "RobotCurrentPose: " + Received[2]);
                                CurrentRobotPose = Received[2];
                                if (RobotAfterAction != null)
                                    RobotAfterAction(RobotActionItem.PoseData, RobotStageType.Robot, 0, Received[2]);
                                GetRobotReply = true;
                                break;
                            case "RobotPose":
                                Log.WriteSystemLog(ModuleName, "詢問" + Received[2] + "_" + Received[3] + " RobotPose: (" + Received[4] + ")");
                                break;
                            case "HeartBeat":
                                bool Motion = (Received[2].Split('=')[1] == "1");
                                Version = Received[3].Split('=')[1];
                                if (RunMotion != Motion)
                                {
                                    Log.WriteSystemLog(ModuleName, "Robot Motion is " + ((Motion) ? "Running" : "Stopped"));
                                    if (!Motion)
                                        SendAlarm(ALID_Robot_RunMotionIsStopped, "Robot Run Motion is Stopped");
                                    RunMotion = Motion;
                                }
                                if (Received.Length > 5)
                                    RobotSensorStatus = Received[5].ToCharArray();

                                if (ShowHeartBeat)
                                    Check_RobotAfterTransfer(RobotActionItem.HeartBeat, RobotStageType.Robot, 0, Received[4]);

                                #region Keep Adam Alive
                                int DataVal;
                                if (UltraSonic.Connected)  //Keep Adam Alive
                                    DataVal = UltraSonic.ReadHoldingRegisters(4, 1)[0];  //Register = 4;
                                #endregion

                                break;
                        }
                        #endregion
                        break;
                    case "Evt":
                        #region Evt
                        if (Received[1].Substring(Received[1].Length - 5, 5).ToUpper() == "START")
                        {
                            Busy = true;
                            Home = false;
                        }
                        RobotEvt Evt;
                        if (Enum.TryParse<RobotEvt>(Received[1], out Evt))
                        {
                            TextInfo TI = CultureInfo.CurrentCulture.TextInfo;
                            switch (Evt)
                            {
                                //case RobotEvt.InitialEnd:
                                //    Version = Received[2];
                                //    HeartBeatFlag = true;
                                //    RobotInitialEnd = true;

                                //    Thread HeartBeat = new Thread(RobotHeartBeat);
                                //    HeartBeat.IsBackground = true;
                                //    HeartBeat.Start();
                                //    break;

                                //case RobotEvt.transferStart:
                                case RobotEvt.transferEnd:
                                    Received[2] = TI.ToTitleCase(Received[2]);
                                    Received[5] = TI.ToTitleCase(Received[5]);
                                    Enum.TryParse<RobotControl.RobotStageType>(Received[5], out tempStage);
                                    tempIndex = Convert.ToInt16(Received[6]);
                                    if (Evt == RobotEvt.transferEnd && RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.Transfer, tempStage, tempIndex, string.Empty);
                                    Home = true;
                                    Busy = false;
                                    Status = RobotTrafficType.Ready;
                                    break;
                                case RobotEvt.transferGetEnd:
                                    Received[2] = TI.ToTitleCase(Received[2]);
                                    Enum.TryParse<RobotControl.RobotStageType>(Received[2], out tempStage);
                                    tempIndex = Convert.ToInt16(Received[3]);
                                    if (Evt == RobotEvt.transferGetEnd && RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.TransferGetEnd, tempStage, tempIndex, string.Empty);
                                    break;
                                case RobotEvt.getEnd:
                                    Received[2] = TI.ToTitleCase(Received[2]);
                                    Enum.TryParse<RobotControl.RobotStageType>(Received[2], out tempStage);
                                    tempIndex = Convert.ToInt16(Received[3]);
                                    if (Evt == RobotEvt.getEnd && RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.Get, tempStage, tempIndex, string.Empty);
                                    Home = true;
                                    Busy = false;
                                    break;
                                //case RobotEvt.putStart:
                                case RobotEvt.putEnd:
                                    Received[2] = TI.ToTitleCase(Received[2]);
                                    Enum.TryParse<RobotControl.RobotStageType>(Received[2], out tempStage);
                                    tempIndex = Convert.ToInt16(Received[3]);
                                    if (Evt == RobotEvt.putEnd && RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.Put, tempStage, tempIndex, string.Empty);
                                    Home = true;
                                    Busy = false;
                                    break;
                                case RobotEvt.mappingEnd:
                                    Received[2] = TI.ToTitleCase(Received[2]);
                                    Enum.TryParse<RobotControl.RobotStageType>(Received[2], out tempStage);
                                    tempIndex = Convert.ToInt16(Received[3]);

                                    char[] Mapped = new char[] { '2', '2', '2' };            //char[] {上層, 層板, 下層};
                                    for (int mapping_time = 0; mapping_time < 5; mapping_time++)
                                    {
                                        if (!QryMappingColumnResult(tempStage, out Mapped)) //超音波 0:無, 1:有, 2:未知
                                        {
                                            Log.WriteSystemLog(ModuleName, "Robot 動作指令 CmdMapping Fail");
                                            return;
                                        }
                                        if (mapping_time > 1) //retry超過一次還是要記錄Log
                                            Mapped = new char[] { '2', '2', '2' };

                                        if (Mapped[1] != '2')
                                            break;

                                        Thread.Sleep(3000);
                                        Log.WriteSystemLog(ModuleName, "Robot 動作指令 CmdMappingRetry Fail");
                                    }

                                    if (Mapped[1] == '2')
                                        SendAlarm(ALID_Robot_MappingUnknown, "Robot mapping result Shelf Unknown");

                                    if (RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.Mapping, tempStage, tempIndex, new string(Mapped));
                                    //Busy = false;
                                    break;
                                case RobotEvt.robotPresent:
                                    Received[2] = TI.ToTitleCase(Received[2]);
                                    Enum.TryParse<RobotControl.RobotStageType>(Received[2], out tempStage);
                                    tempIndex = Convert.ToInt16(Received[3]);
                                    if (RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.RobotPresent, tempStage, tempIndex, string.Empty);
                                    break;
                                case RobotEvt.robotAbsent:
                                    Received[2] = TI.ToTitleCase(Received[2]);
                                    Enum.TryParse<RobotControl.RobotStageType>(Received[2], out tempStage);
                                    tempIndex = Convert.ToInt16(Received[3]);
                                    if (RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.RobotAbsent, tempStage, tempIndex, string.Empty);
                                    break;
                                case RobotEvt.homeEnd:
                                    Home = true;
                                    MappingAllExcuting = false;
                                    if (RobotAfterAction != null)
                                        RobotAfterAction(RobotActionItem.Home, RobotStageType.Robot, 0);

                                    //Busy = false;                        
                                    Thread.Sleep(200); // 等待Robot處理
                                    QryRobotStatus();
                                    break;
                                case RobotEvt.resetErrorEnd:
                                    AlarmStatus = false;
                                    Thread.Sleep(2000);
                                    CmdRunMotion();
                                    break;
                                case RobotEvt.developerEnd:
                                    if (Received[2].ToUpper() == "ZUP2SAFE")
                                    {
                                        if (RobotAfterAction != null)//不解 lock
                                            RobotAfterAction(RobotActionItem.Zup2Safe, RobotStageType.Robot, 0, Received[2]);
                                        Busy = false;
                                    }
                                    break;
                                case RobotEvt.runMotionEnd:
                                    QryRobotStatus();
                                    break;
                                case RobotEvt.clampEnd:
                                    Busy = false;
                                    break;
                            }
                        }
                        #endregion
                        break;
                    case "Alm":    // Alm,800001,Z axis moving error
                        AlarmStatus = true;
                        SendAlarm(Received[1], Received[2]);
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "RobotRecHandler Error: " + ex.Message);
            }

        }
        private void SendSystemThread_Dowork()
        {
            string Cmd;
            while (true)
            {
                Cmd = SendSystemQueue.DeQueue();
                if (!Connect)
                {
                    Log.WriteSystemLog(ModuleName, ModuleName + " system is disconnect");
                    continue;
                }
                try
                {
                    Cmd = "~" + Cmd.ToLower() + "@";
                    Log.Write("AML -> " + ModuleName, Cmd);
                    SocketSystem.SendData(Cmd);
                    Thread.Sleep(100);
                }
                catch (Exception ex)
                {
                    Log.WriteSystemLog(ModuleName, ModuleName + " Send Data Fail: " + ex.ToString());
                }
            }
        }
        private void SendMotionThread_Dowork()
        {
            string Cmd;
            while (true)
            {
                Cmd = SendMotionQueue.DeQueue();

                if (!MovConnect)
                {
                    Log.WriteSystemLog(ModuleName, ModuleName + " motion is disconnect");
                    continue;
                }
                try
                {
                    if (Cmd.Split(',')[0].ToUpper() == "CMD")
                    {
                        Enum.TryParse<RobotActionItem>(Cmd.Split(',')[1], out LastRobotInfo.Motion);
                        Enum.TryParse<RobotStageType>(Cmd.Split(',')[2], out LastRobotInfo.Position);
                        LastRobotInfo.index = Cmd.Split(',')[3].ToString();
                    }
                }
                catch
                {
                    LastRobotInfo.Motion = RobotActionItem.Unknown;
                    LastRobotInfo.Position = RobotStageType.Unknown;
                    LastRobotInfo.index = string.Empty;
                }
                try
                {
                    Cmd = "~" + Cmd.ToLower() + "@";
                    Log.Write("AML -> " + ModuleName, Cmd);
                    SocketMotion.SendData(Cmd);
                    Thread.Sleep(100);
                }
                catch (Exception ex)
                {
                    Log.WriteSystemLog(ModuleName, ModuleName + " Send Data Fail: " + ex.ToString());
                }
            }
        }
        private void RobotHeartBeat() //timeout: 2s
        {
            //每秒接收 Robot HearBeat Event
            //漏收直接發Alarm，等人員處理 reconnect
            Thread.Sleep(10000);
            int i = 0;
            int timeout = 2;
            int time = timeout * 10;
            while (true)
            {
                Thread.Sleep(1000);

                while (MovConnect)
                {
                    if (!HeartBeatFlag)
                    {
                        if (i > time)
                        {
                            if (HeartBeatConnect)
                                Log.WriteSystemLog("HeartBeat", "Robot Heart Beat Disconnect 2 sec");
                            HeartBeatConnect = false;
                            i = 0;
                        }
                        Thread.Sleep(100);
                        i++;
                        continue;
                    }
                    else
                    {
                        i = 0;
                        HeartBeatFlag = false;
                        HeartBeatConnect = true;
                    }
                }
            }
            //SendAlarm(ALID_Robot_HeartBeatDisconnect, "Robot Heartbeat discoonnect");
            return;
        }
        private void WaitRobotReply(int timeout)
        {
            int i = 0;
            int time = timeout * 10;
            while (i < time)
            {
                if (GetRobotReply)
                    return;
                Thread.Sleep(100);
                i++;
            }
            Log.WriteSystemLog(ModuleName, "WaitRobot timeout: " + timeout + "s");
            SendAlarm(ALID_Robot_CommandStatusTimeout, "Robot command/status timeout");
        }

        //===== Qry Sensor Value ===
        public double QryUltraSonicValue()
        {
            //UltraSonic 接在Adam腳位4
            int Register = 4;
            double Distance = -1;
            try
            {
                if (!USonicConnect)
                    throw new Exception("UltraSonic is Disconnected.");
                int DataVal = UltraSonic.ReadHoldingRegisters(Register, 1)[0];
                if (DataVal < 0)
                    DataVal = 65534 + DataVal;
                //else
                //    DataVal = 32768 + DataVal;
                // 0V (150mm) - 10V (1300mm) 比例換算
                double Vol = 0;
                if (Ultrasonic_Current_Flag)
                {
                    Vol = Math.Round((DataVal / 65535.0) * 16 + 4, 3, MidpointRounding.AwayFromZero); //電流型
                    Distance = Math.Round((Vol - 4) / 16 * (1300 - 150) + 150, 3, MidpointRounding.AwayFromZero); //電流型
                    Log.WriteSystemLog(ModuleName, "UltraSonic Read Register: " + Register + "成功: " + DataVal + "(" + Vol + "mA) = " + Distance + "mm");// 電流型
                }

                else
                {
                    Vol = Math.Round((DataVal / 65535.0) * 10.0, 3, MidpointRounding.AwayFromZero);
                    Distance = Math.Round(Vol / 10 * (1300 - 150) + 150, 3, MidpointRounding.AwayFromZero);
                    Log.WriteSystemLog(ModuleName, "UltraSonic Read Register: " + Register + "成功: " + DataVal + "(" + Vol + "V) = " + Distance + "mm");
                }
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "UltraSonic Read Register: " + Register + "失敗");
                Log.WriteSystemLog(ModuleName, "Exception: " + ex.Message);
            }
            return Distance;
        }
        private bool QryMappingColumnResult(RobotStageType Stage, out char[] MapResult)
        {
            //超音波 0:無, 1:有, 2:未知
            MapResult = new char[] { '2', '2', '2' };
            try
            {
                double Distance = QryUltraSonicValue();
                switch (Stage)
                {
                    //case RobotStageType.Stocker:
                    //    if (Distance <= USonicSTK[0] + 6.5 && USonicSTK[0] - 6.5 <= Distance)
                    //        MapResult = new char[] { '1' };
                    //    else if (Distance <= USonicSTK[1] + 6.5 && USonicSTK[1] - 6.5 <= Distance)
                    //        MapResult = new char[] { '0' };
                    //    else
                    //        MapResult = new char[] { '2' };
                    //    break;
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        if (Distance <= USonicThres[0] + UltraSonicRange && USonicThres[0] - UltraSonicRange <= Distance)
                            MapResult = new char[] { '1', '1', '2' };
                        else if (Distance <= USonicThres[1] + UltraSonicRange && USonicThres[1] - UltraSonicRange <= Distance)
                            MapResult = new char[] { '0', '1', '2' };
                        else if (Distance <= USonicThres[2] + UltraSonicRange && USonicThres[2] - UltraSonicRange <= Distance)
                            MapResult = new char[] { '0', '0', '1' };
                        else if (Distance <= USonicThres[3] + UltraSonicRange && USonicThres[3] - UltraSonicRange <= Distance)
                            MapResult = new char[] { '0', '0', '0' };
                        else
                            MapResult = new char[] { '2', '2', '2' };
                        break;
                    default:
                        throw new Exception("UltraSonic Unknown Result");
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "Mapping Result Error: " + ex.Message);
                SendAlarm(ALID_Robot_UltraSonicDisconnect, ModuleName + " UltraSonic Distance Error");
                return false;
            }
        }

        //===== Cmd System List =====
        private ObjPresentState ObjectType(RobotStageType GetStage, int PositionNumber)
        {
            switch (GetStage)
            {
                case RobotStageType.Stocker:
                    return ObjPresentState.FoupPresent;
                case RobotStageType.Shelf:
                    return ObjPresentState.BoardPresent;
                case RobotStageType.Port1:
                case RobotStageType.Port2:
                    if (PositionNumber >= 1 && PositionNumber <= 6)
                        return ObjPresentState.FoupPresent;
                    else if (PositionNumber >= 7 && PositionNumber <= 9)
                        return ObjPresentState.BoardPresent;
                    else
                        return ObjPresentState.Unknown;
                default:
                    return ObjPresentState.Unknown;
            }
        }

        //===== Cmd Motion List =====
        public char[] UpdateRobotSensorStatus()
        {
            return RobotSensorStatus;
        }
        public void QryRobotStatus()
        {
            // 問真空開啟/有無片狀態/home點位置/Alarm/ServoOn
            if (!Connect)
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令，請執行Reconnect重新連線"));

            SendMotionQueue.EnQueue("Qry,RobotStatus,");
            Log.WriteSystemLog(ModuleName, "正在取得 Robot 目前狀態");
        }
        public bool QryRobotStatus_WaitReply()
        {
            GetRobotReply = false;
            QryRobotStatus();
            WaitRobotReply(30);
            return GetRobotReply;
        }
        public void QryRobotCurrentPose(bool Wait)
        {
            // 問真空開啟/有無片狀態/home點位置/Alarm/ServoOn
            if (!Connect)
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令，請執行Reconnect重新連線"));
            GetRobotReply = false;
            CurrentRobotPose = null;
            SendMotionQueue.EnQueue("Qry,CurrentPose,");
            Log.WriteSystemLog(ModuleName, "正在取得 Robot 目前狀態");
            if (Wait)
                WaitRobotReply(10);
        }
        public void QryRobotPose(RobotStageType Stage, int Index)
        {
            // 問真空開啟/有無片狀態/home點位置/Alarm/ServoOn
            if (!Connect)
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令，請執行Reconnect重新連線"));
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " GetIndex/PutIndex 指定位置錯誤，無法執行動作"));
            }
            SendMotionQueue.EnQueue("Qry,RobotPose," + Stage.ToString() + "," + Index.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在取得 Robot 目前點位數值");
        }

        #region offset function
        public void CmdTransfer_Offset(RobotStageType GetStage, int GetIndex, RobotStageType PutStage, int PutIndex, RobotTransType TransType)
        {
            if (!RobotMotion_SelfPrecheck())
                return;

            if (Present != ObjPresentState.Absent)
            {
                Log.WriteSystemLog(ModuleName, "Robot 手臂帳籍不為空，無法執行 Transfer_Offset");
                return;
            }
            if (ObjectType(GetStage, GetIndex) != ObjectType(PutStage, PutIndex))
            {
                Log.WriteSystemLog(ModuleName, "Robot 動作 FOUP <-> Board 儲位，無法執行 Transfer");
                return;
            }
            if (!Check_RobotBeforeTransfer(RobotActionItem.Get, GetStage, GetIndex))
                return;

            if (!Check_RobotBeforeTransfer(RobotActionItem.Put, PutStage, PutIndex))
                return;

            Thread Motion = new Thread(() =>
            {
                double[] NewGetPose = null;
                double[] NewPutPose = null;
                switch (GetStage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        string GetPose = GetSqlRobotPoseSV(GetStage, GetIndex);
                        double[] BaseGetPose = GetPose.Split(',').Select(Double.Parse).ToArray();
                        if (!Check_RobotAOIOffset(GetStage, BaseGetPose, ref NewGetPose))
                        {
                            Log.WriteSystemLog(ModuleName, "Robot 獲取 Get AOI Offset 值失敗");
                            return;
                        }
                        break;
                }
                switch (PutStage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        string PutPose = GetSqlRobotPoseSV(PutStage, PutIndex);
                        double[] BasePutPose = PutPose.Split(',').Select(Double.Parse).ToArray();
                        if (!Check_RobotAOIOffset(PutStage, BasePutPose, ref NewPutPose))
                        {
                            Log.WriteSystemLog(ModuleName, "Robot 獲取 Put AOI Offset 值失敗");
                            return;
                        }
                        break;
                }
                string strNewGetPose = (NewGetPose == null) ? string.Empty : string.Join(",", NewGetPose);
                string strNewPutPose = (NewPutPose == null) ? string.Empty : string.Join(",", NewPutPose);
                if (!CmdTransfer(GetStage, GetIndex, PutStage, PutIndex, TransType, strNewGetPose, strNewPutPose))
                    return;
            });
            Motion.Start();
        }
        public void CmdGet_Offset(RobotStageType Stage, int Index)
        {
            if (!RobotMotion_SelfPrecheck())
                return;

            if (Object.Present != ObjPresentState.Absent)
            {
                Log.WriteSystemLog(ModuleName, "Robot 手臂帳籍不為空，無法執行 Get_Offset");
                return;
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Get, Stage, Index))
                return;

            Thread Motion = new Thread(() =>
            {
                double[] NewPose = null;
                switch (Stage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        string Pose = GetSqlRobotPoseSV(Stage, Index);
                        double[] BasePose = Pose.Split(',').Select(Double.Parse).ToArray();
                        if (!Check_RobotAOIOffset(Stage, BasePose, ref NewPose))
                        {
                            Log.WriteSystemLog(ModuleName, "Robot 獲取 Get AOI Offset 值失敗");
                            return;
                        }
                        break;
                }
                string strNewPose = (NewPose == null) ? string.Empty : string.Join(",", NewPose);
                CmdGet(Stage, Index, strNewPose);
            });
            Motion.Start();
        }
        public void CmdPut_Offset(RobotStageType Stage, int Index)
        {
            if (!RobotMotion_SelfPrecheck())
                return;


            if (Object.Present == ObjPresentState.Absent || Object.Present == ObjPresentState.Unknown)
            {
                Log.WriteSystemLog(ModuleName, "Robot 手臂帳籍為空 or 未知，無法執行 Put");
                return;
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Put, Stage, Index))
                return;

            Thread Motion = new Thread(() =>
            {
                double[] NewPose = null;
                switch (Stage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        string Pose = GetSqlRobotPoseSV(Stage, Index);
                        double[] BasePose = Pose.Split(',').Select(Double.Parse).ToArray();
                        if (!Check_RobotAOIOffset(Stage, BasePose, ref NewPose))
                        {
                            Log.WriteSystemLog(ModuleName, "Robot 獲取 Put AOI Offset 值失敗");
                            return;
                        }
                        break;
                }
                string strNewPose = (NewPose == null) ? string.Empty : string.Join(",", NewPose);
                CmdPut(Stage, Index, strNewPose);
            });
            Motion.Start();
        }
        public void CmdTeachGet_Offset(RobotStageType Stage, int Index)
        {
            if (!RobotMotion_SelfPrecheck())
                return;

            if (Object.Present != ObjPresentState.Absent)
            {
                Log.WriteSystemLog(ModuleName, "Robot 手臂帳籍不為空，無法執行 TeachGet_Offset");
                return;
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Get, Stage, Index))
                return;

            Thread Motion = new Thread(() =>
            {
                double[] NewPose = null;
                switch (Stage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        string Pose = GetSqlRobotPoseSV(Stage, Index);
                        double[] BasePose = Pose.Split(',').Select(Double.Parse).ToArray();
                        if (!Check_RobotAOIOffset(Stage, BasePose, ref NewPose))
                        {
                            Log.WriteSystemLog(ModuleName, "Robot 獲取 TeachGet AOI Offset 值失敗");
                            return;
                        }
                        break;
                }
                string strNewPose = (NewPose == null) ? string.Empty : string.Join(",", NewPose);
                CmdTeachGet(Stage, Index, strNewPose);
            });
            Motion.Start();
        }
        #endregion

        public bool CmdMappingAll(RobotStageType Stage, bool CompleteBackToHome = true)
        {

            if (!RobotMotion_SelfPrecheck(LastRobotInfo.Motion != RobotActionItem.Mapping))
            {
                Log.WriteSystemLog("Robot Motion Precheck Fail");
                return false;
            }

            if (Present != ObjPresentState.Absent)
            {
                string alarm_description = ALID_Robot_HandIsNotEmpty + ",Robot Hand is not empty. Command Fail";
                throw new Exception("Mapping時 Robot 手臂帳籍不為空," + alarm_description);
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Mapping, Stage, 3))
                return false;

            MappingAllExcuting = true;
            Thread Motion = new Thread(() =>
            {
                for (int j = 3; j >= 1; j--)
                {
                    int i = 0;
                    if (!CmdMapping(Stage, j))
                        return;
                    while (Busy)
                    {
                        if (i > 300)
                        {
                            Log.WriteSystemLog(ModuleName, ModuleName + " Mapping All timeout: 30s");
                            return;
                        }
                        Thread.Sleep(100);
                        i++;
                    }
                }

                if (CompleteBackToHome)
                    CmdHome_Mapping(true);

                int t = 0;
                while (Busy)
                {
                    if (t > 200)
                    {
                        Log.WriteSystemLog(ModuleName, ModuleName + " After Mapping All, Home timeout: 20s");
                        return;
                    }
                    Thread.Sleep(100);
                    t++;
                }
                MappingAllExcuting = false;
            });
            Motion.Start();
            return true;
        }
        public bool CmdTransfer(RobotStageType GetStage, int GetIndex, RobotStageType PutStage, int PutIndex, RobotTransType TransType = RobotTransType.Put_Home, string NewGetPose = "", string NewPutPose = "")
        {
            if (!RobotMotion_SelfPrecheck(LastRobotInfo.Motion != RobotActionItem.Mapping))
                return false;

            if (LastRobotInfo.Motion == RobotActionItem.Mapping && GetStage != LastRobotInfo.Position)
            {
                string alarm_description = ALID_Robot_InitialPositionError + ",After Mapping , Robot initial position Fail. Command Fail";
                throw new Exception("Transfer失敗 : Mapping後 Robot 動作起始位置非" + LastRobotInfo.Position.ToString() + "，無法執行Transfer," + alarm_description);
            }

            if (Present != ObjPresentState.Absent)
            {
                string alarm_description = ALID_Robot_HandIsNotEmpty + ",Robot Hand is not empty. Command Fail";
                throw new Exception("Transfer失敗 : Robot 手臂帳籍不為空，無法執行 Transfer," + alarm_description);
            }
            if (ObjectType(GetStage, GetIndex) != ObjectType(PutStage, PutIndex))
            {
                string alarm_description = ALID_Robot_FoupToBoardStorage + ",Robot Hand is FOUP but destination is Board storage. Command Fail";
                throw new Exception("Robot 動作 FOUP <-> Board 儲位，無法執行 Transfer," + alarm_description);
            }
            if ((GetStage == RobotStageType.Port1 || GetStage == RobotStageType.Port2) && (PutStage == RobotStageType.Port1 || PutStage == RobotStageType.Port2))
            {
                string alarm_description = ALID_Robot_CrossoverLP + ",Robot path crossover LP1 and LP2. Command Fail";
                throw new Exception("Robot 動作 Port1 <-> Port2 儲位，無法執行 Transfer," + alarm_description);
            }
            if (GetStage == RobotStageType.Shelf && PutStage == RobotStageType.Shelf)
            {
                string alarm_description = ALID_Robot_ShelftoShelf + ",Robot cmd is shelf to shelf. Command Fail";
                throw new Exception("Robot 動作 Shelf <-> Shelf 儲位，無法執行 Transfer," + alarm_description);
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Get, GetStage, GetIndex))
                return false;

            if (!Check_RobotBeforeTransfer(RobotActionItem.Transfer_PutCheck, PutStage, PutIndex)) //不用檢查 Robot 手上在籍
                return false;


            if (NewGetPose != "")
            {
                //檢察NewPose合理性
            }

            if (NewPutPose != "")
            {
                //檢察NewPose合理性
            }

            Busy = true;
            string GetPose = (NewGetPose == string.Empty) ? GetSqlRobotPoseSV(GetStage, GetIndex) : NewGetPose;
            string PutPose = (NewPutPose == string.Empty) ? GetSqlRobotPoseSV(PutStage, PutIndex) : NewPutPose;
            string GetRobotCmd = GetStage.ToString() + "," + GetIndex.ToString() + ",(" + GetPose + ")";
            string PutRobotCmd = PutStage.ToString() + "," + PutIndex.ToString() + ",(" + PutPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Transfer.ToString() + "," + GetRobotCmd + "," + PutRobotCmd + "," + TransType.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Transfer.ToString() + " 動作 (" + GetStage.ToString() + "," + GetIndex + " to " + PutStage.ToString() + "," + PutIndex + ")");
            return true;
        }
        public bool CmdGet(RobotStageType Stage, int Index, string NewPose = "")
        {
            if (!RobotMotion_SelfPrecheck())
                return false;

            if (Present != ObjPresentState.Absent)
            {
                string alarm_description = ALID_Robot_HandIsNotEmpty + ",Robot Hand is not empty. Command Fail";
                throw new Exception("Transfer失敗 : Robot 手臂帳籍不為空，無法執行 Get," + alarm_description);
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Get, Stage, Index))
                return false;

            if (NewPose != "")
            {
                //檢察NewPose合理性
            }

            Busy = true;
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Index) : NewPose;
            string RobotCmd = Stage.ToString() + "," + Index.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Get.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Get.ToString() + " 動作");
            return true;
        }
        public bool CmdPut(RobotStageType Stage, int Index, string NewPose = "")
        {
            if (!RobotMotion_SelfPrecheck())
                return false;

            if (Present == ObjPresentState.Absent || Present == ObjPresentState.Unknown)
            {
                string alarm_description = ALID_Robot_HandIsEmptyOrUnknown + ",Robot Hand is empty or Unknown. Command Fail";
                throw new Exception("Robot 手臂帳籍為空 or 未知，無法執行 Put," + alarm_description);
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Put, Stage, Index))
                return false;

            if (NewPose != "")
            {
                //檢察NewPose合理性
            }

            Busy = true;
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Index) : NewPose;
            string RobotCmd = Stage.ToString() + "," + Index.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Put.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Put.ToString() + " 動作");
            return false;
        }
        public void CmdTeachGet(RobotStageType Stage, int Index, string NewPose = "")
        {
            if (!RobotMotion_SelfPrecheck())
                return;

            if (Present != ObjPresentState.Absent)
            {
                Log.WriteSystemLog(ModuleName, "Robot 手臂帳籍不為空，無法執行 TeachGet");
                return;
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Get, Stage, Index))
                return;

            if (NewPose != "")
            {
                //檢察NewPose合理性
            }

            Busy = true;
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Index) : NewPose;
            string RobotCmd = Stage.ToString() + "," + Index.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.TeachGet.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.TeachGet.ToString() + " 動作");
        }
        public bool CmdMapping(RobotStageType Stage, int Index, string NewPose = "")//Robot單一儲位Mapping
        {
            if (!RobotMotion_SelfPrecheck(LastRobotInfo.Motion != RobotActionItem.Mapping, true, false))
                return false;

            if (Present != ObjPresentState.Absent)
            {
                Log.WriteSystemLog(ModuleName, "Robot 手臂帳籍不為空，無法執行 Mapping");
                return false;
            }

            if (!Check_RobotBeforeTransfer(RobotActionItem.Mapping, Stage, Index))
                return false;

            if (NewPose != "")
            {
                //檢察NewPose合理性
            }

            Busy = true;
            string ConvertMapPose = (Index % 3 == 0) ? "3" : (Index % 3).ToString();
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Convert.ToInt16(ConvertMapPose)) : NewPose;
            string RobotCmd = Stage.ToString() + "," + ConvertMapPose + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Mapping.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Mapping.ToString() + " 動作");
            return true;
        }

        public bool CmdHome(bool FastMotion)
        {
            if (!RobotMotion_SelfPrecheck(false))
                return false;

            if (!Check_RobotBeforeTransfer(RobotActionItem.Home, RobotStageType.Robot, 0))
                return false;

            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Home.ToString() + "," + (FastMotion ? "Fast" : "Slow") + ",");//最後一個逗號是否可移除
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Home.ToString() + " 動作");
            return true;
        }
        public bool CmdHome_Mapping(bool FastMotion)    // mapping 完回Home
        {
            if (!RobotMotion_SelfPrecheck(false, true, false))
                return false;

            if (!Check_RobotBeforeTransfer(RobotActionItem.Home, RobotStageType.Robot, 0))
                return false;

            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Home.ToString() + "," + (FastMotion ? "Fast" : "Slow") + ",");//最後一個逗號是否可移除
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Home.ToString() + " 動作");
            return true;
        }
        public void CmdCartesianJog(RobotJogType JogType, RobotMotionType MovType, string movPose)
        {
            if (!RobotMotion_SelfPrecheck(false))
                return;

            if (!CheckJogValueResonable(movPose))
                return;

            Busy = true;
            string RobotCmd = JogType.ToString() + "," + MovType.ToString() + ",(" + movPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Jog.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Jog.ToString() + " 動作");
        }
        public void CmdJointJog(RobotJogType JogType, double Theta)
        {
            if (!RobotMotion_SelfPrecheck(false))
                return;

            if (Theta > 3 || Theta < -3)
            {
                Log.WriteSystemLog(ModuleName, "Robot Jog Joint6 選轉角度過大(+-3)，無法接受指令");
                return;
            }

            Busy = true;
            string RobotPose = "0,0,0,0,0,0";//需固定填死參數
            string RobotCmd = JogType.ToString() + "," + Theta.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Jog.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Jog.ToString() + " 動作");
        }

        public void CmdClamp(bool OnOff)//Teach 會使用
        {
            if (!RobotMotion_SelfPrecheck(false, false, true, false))
                return;

            //還需要卡啥?

            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Clamp.ToString() + "," + (OnOff ? "Close" : "Open") + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Clamp.ToString() + " " + (OnOff ? "Close" : "Open") + "動作");
        }
        public void CmdGripperLock(bool OnOff)
        {
            if (!RobotMotion_SelfPrecheck(false, false, true, false))
                return;

            //還需要卡啥?

            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Clamp.ToString() + "," + (OnOff ? "Lock" : "Unlock") + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Clamp.ToString() + " " + (OnOff ? "Lock" : "Unlock") + "動作");
        }

        public void CmdRunMotion()
        {
            if (!RobotMotion_SelfPrecheck(false, false, true, false))
                return;

            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.RunMotion.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.RunMotion.ToString() + " 動作");
        }
        public void CmdStopMotion()
        {
            if (!RobotMotion_SelfPrecheck(false))
                return;

            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.StopMotion.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.StopMotion.ToString() + " 動作");
        }
        public void CmdResetError()
        {
            if (!Connect)
            {
                Log.WriteSystemLog("Core", "Robot未連線，無法 Reset Error");
                return;
            }

            //需卡關 robot busy?b

            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.ResetError.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.ResetError.ToString() + " 動作");
        }

        public void CmdCalibCamera(AoiUnitLocate CamName, int PoseNo)
        {
            if (PoseNo < 1 || PoseNo > 14)
            {
                throw (new Exception(ModuleName + " CalibCamera PoseNo 輸入錯誤，無法執行動作"));
            }
            RobotStageType CamStage = (CamName.ToString().Contains("Port1") ? RobotStageType.Port1 : RobotStageType.Port2);

            if (!RobotMotion_SelfPrecheck(LastRobotInfo.Motion != RobotActionItem.CalibCamera))
                return;
            else
            {
                if (CamStage != LastRobotInfo.Position)
                {
                    Log.WriteSystemLog(ModuleName, "Mapping後 Robot 動作起始位置非" + LastRobotInfo.Position.ToString() + "，無法執行CalibCamera");
                    return;
                }
            }
            if (!Check_RobotBeforeTransfer(RobotActionItem.CalibCamera, CamStage, 0))
                return;

            Busy = true;
            int CamIndex = (CamName.ToString().Contains("STK")) ? 100 : 200;
            string RobotPose = GetSqlRobotPoseSV(CamStage, CamIndex);
            string RobotCmd = CamName.ToString() + "," + PoseNo.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.CalibCamera.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.CalibCamera.ToString() + " 動作");
        }
        public void CmdCalibCameraEnd(AoiUnitLocate CamName)
        {
            if (!RobotMotion_SelfPrecheck(false))
                return;
            RobotStageType CamStage = (CamName.ToString().Contains("Port1") ? RobotStageType.Port1 : RobotStageType.Port2);
            if (!Check_RobotBeforeTransfer(RobotActionItem.CameraEnd, CamStage, 0))
                return;

            Busy = true;
            int CamIndex = (CamName.ToString().Contains("STK")) ? 100 : 200;
            string RobotPose = GetSqlRobotPoseSV(CamStage, CamIndex);
            string RobotCmd = CamName.ToString() + ",end,(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.CameraEnd.ToString() + "," + RobotCmd + ",");//確認是否 camera end 
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.CameraEnd.ToString() + " 動作");
        }
        public void CmdDeveloper(RobotDevelopType CmdType, string Var)   //討論怎麼卡
        {
            if (!RobotMotion_SelfPrecheck(false))
                return;

            //討論怎麼卡

            Busy = true;
            string RobotPose = "0,0,0,0,0,0";
            string RobotCmd = Var.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Developer.ToString() + "," + CmdType.ToString() + "," + RobotCmd);
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + CmdType.ToString() + " 動作");
        }

        public void CmdUserDefined(string CmdStr)//人豪輸入密碼使用 only  之後需要拿掉
        {
            if (!RobotMotion_SelfPrecheck(false))
                return;
            Busy = true;
            SendMotionQueue.EnQueue(CmdStr + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + CmdStr + " 動作");
        }
        //=====Setting Job=====
        public void BusyFlash(bool Flash)
        {
            if (InvokeRequired)
                this.Invoke(new MethodInvoker(delegate() { BusyLabel.BackColor = Flash ? Color.Yellow : Color.WhiteSmoke; }));
            else
                BusyLabel.BackColor = Flash ? Color.Yellow : Color.WhiteSmoke;
        }

        //===== Send Alarm =====
        private void SendAlarm(string Code, string Description)
        {
            if (Alarm != null)
                Alarm(Code, Description);
        }
        //public void TroubleShootingBtn(bool visible)
        //{
        //    //TsRobotBtn.Visible = visible;
        //}
        //public void TroubleShootingPannel()
        //{
        //    //TsRobot.Hide();
        //}
        //private void TsRobotBtn_Click(object sender, EventArgs e)
        //{
        //    if (!TsRobot.Visible)
        //    {
        //        TsRobot.Location = new System.Drawing.Point(500, 300);
        //        TsRobot.Show();
        //    }
        //    else
        //        TsRobot.Hide();
        //}

        //=====  Function  =====


        public bool Check_RobotBeforeTransfer(RobotActionItem Action, RobotStageType Stage, int PositionNumber, string Infomation = "")
        {
            if (RobotBeforeAction == null)
            {
                Log.WriteSystemLog(ModuleName, "沒註冊 Check_RobotBeforeTransfer 不能用 Robot 唷");
                return false;
            }

            return RobotBeforeAction(Action, Stage, PositionNumber, Infomation);
        }
        public bool Check_RobotAfterTransfer(RobotActionItem Action, RobotStageType Stage, int PositionNumber, string Infomation = "")
        {
            if (RobotAfterAction == null)
            {
                Log.WriteSystemLog(ModuleName, "沒註冊 Check_RobotAfterTransfer 不能用 Robot 唷");
                return false;
            }

            return RobotAfterAction(Action, Stage, PositionNumber, Infomation);
        }
        public bool Check_RobotAOIOffset(RobotStageType Stage, double[] BasePose, ref double[] NewPos)
        {
            if (RobotNeedAOIOffset == null)
            {
                Log.WriteSystemLog(ModuleName, "沒註冊 RobotStokerTransferAction 不能用 Robot 唷");
                return false;
            }
            return RobotNeedAOIOffset(Stage, BasePose, ref NewPos);
        }
        private bool CheckJogValueResonable(string movPose)
        {
            try
            {
                string[] tocken = movPose.Split(',');
                if (tocken.Length != 6)
                {
                    Log.WriteSystemLog(ModuleName, "Jog 參數數量異常 (需六個參數)");
                    return false;
                }
                for (int i = 0; i < tocken.Length; i++)
                {
                    if (i < 3)
                    {
                        if (Math.Abs(int.Parse(tocken[i])) > 30)
                        {
                            Log.WriteSystemLog(ModuleName, "Jog 第" + (i + 1).ToString() + "個參數超過 30 (mm)");
                            return false;
                        }

                    }
                    if (i >= 3)
                    {
                        if (Math.Abs(int.Parse(tocken[i])) > 3)
                        {
                            Log.WriteSystemLog(ModuleName, "Jog 第" + (i + 1).ToString() + "個參數超過 3 (degree)");
                            return false;
                        }

                    }

                }
                return true;
            }
            catch
            {
                Log.WriteSystemLog(ModuleName, "Jog 參數數量異常");
                return false;
            }

        }

        private void AlarmLabel_Click(object sender, EventArgs e)
        {

        }

        private void RobotControl_Load(object sender, EventArgs e)
        {

        }

    }
}
