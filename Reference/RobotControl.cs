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
        public enum RobotStageType { Shelf, Port1, Port2, Stocker, Robot };
        public enum RobotTransType { Put_Standby, Put_Home, Put_NoHome };
        public enum RobotJogType { Tool, Robot, Joint_1, Joint_2, Joint_3, Joint_4, Joint_5, Joint_6 }
        public enum RobotMotionType { P2P, Line };
        public enum RobotDevelopType { HomeDirectly, Zup2Safe, Zdw2Target, h_trigger, Cart1Safe, Cart2Safe }
        public enum RobotMappingState { Upper, Layer, Lower, Empty, Unknown = 99 };
        public enum RobotActionItem
        {
            Transfer, Get, Put, TeachGet, Home, Mapping, Jog, Clamp, CalibCamera, Developer, Servo,
            StopMotion, RunMotion, ResetError, PoseData, HeartBeat
        };

        public delegate void RobotActionEvent(RobotActionItem Action, string Info);
        public event RobotActionEvent RobotAction;
        public event AlarmEvent Alarm;
        public event MotionEvent Event;
        public event MotionWithValueEvent EventWithValue;

        public AML_LogPage Log = new AML_LogPage();
        public Object MotionLock = new Object();
        public Button TsRobotBtn = new Button();
        public Label ConnectLabel = new Label();
        public TS_Robot TsRobot;
        public GTRS_FoupInfo Foup, Board;

        private CoreControl Core;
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
        /////////////////////////////////////////////////////////////////// 2022/0320 JAY For cycle test
        private string CyclePicture;
        /////////////////////////////////////////////////////////////////// 2022/0320 JAY For cycle test
        public string CurrentRobotPose;
        public int BusyTime;
        public int ModuleNumber = 9;
        public string ModuleName = "Robot";
        public RobotMappingState MappingState = RobotMappingState.Unknown;

        //====Reply Flag====
        public bool TransCycleStop = true;
        public bool RunMotionFlag = true;
        public bool GetRobotReply = false;
        private bool HeartBeatFlag = false;
        private bool RobotInitialEnd = false;
        public bool MappingRetryFlag = false;
        //========狀態========
        private bool _sysConnect;
        private bool _movConnect;
        private bool _usonicConnect;
        private bool _connect;
        private bool _lock;
        private bool _busy;
        private bool _servoOn;
        private bool _alarm;
        private bool _home;
        private bool _showHeartBeat;
        private bool _present;
        private string _version;
        private string _info;
        private int _speedsetpoint;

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
                _info = value;
            }
            get
            {
                if (Foup.CarrierPresent)
                    return Foup.CarrierInfo;
                else if (Board.CarrierPresent)
                    return Board.CarrierInfo;
                else
                    return string.Empty;
            }
        }
        public bool Present
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Present = value; }));
                    return;
                }
                _present = value;
            }
            get { return (Foup.CarrierPresent || Board.CarrierPresent); }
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
                    ConnectLabel.BackColor = (value ? Color.LightGreen : Color.Red);
            }
            get { return _connect; }
        }
        public bool Lock
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Lock = value; }));
                    return;
                }
                LockLabel.Visible = value;
                _lock = value;
            }
            get { return _lock; }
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
                BusyLabel.Visible = value;
                _busy = value;
            }
            get { return _busy; }
        }
        public bool ServoOn
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { ServoOn = value; }));
                    return;
                }
                _servoOn = value;
            }
            get { return _servoOn; }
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
                AlarmLabel.Visible = value;
                _alarm = value;
            }
            get { return _alarm; }
        }
        public bool Home
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { Home = value; }));
                    return;
                }
                HomeLabel.Visible = value;
                _home = value;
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
        public int Speed;

        #region SECS Item
        private string ALID_Robot_HeartBeatDisconnect = "7000000";
        private string ALID_Robot_RunMotionIsStopped = "7000001";
        private string ALID_Robot_CommandStatusTimeout = "7000002";
        private string ALID_Robot_SystemDisconnect = "7010000";
        private string ALID_Robot_MotionDisconnect = "7020000";
        private string ALID_Robot_UltraSonicDisconnect = "7030000";
        #endregion
        #region Robot Event Item
        enum RobotEvt
        {
            transferStart,
            transferEnd,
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
            robotHome,

            InitialEnd,
        }
        #endregion

        private string mapping_result = string.Empty;

        //=====Initial=====
        public RobotControl()
        {
            InitializeComponent();
            UI_Initial();
        }
        public void Initial(CoreControl Ref_Core)
        {
            Core = Ref_Core;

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
            BusyTime = Convert.ToInt32(XML.Read(XmlNode + "BusyTime", "30"));
            ModuleName = XML.Read(XmlNode + "Name", "Unknown");
            Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
            Log.Write(ModuleName, "System SocketIP: " + Robot_SystemIP + ", SocketPort: " + Robot_SystemPort + ",BusyTime: " + BusyTime);
            Log.Write(ModuleName, "Motion SocketIP: " + Robot_MotionIP + ", SocketPort: " + Robot_MotionPort + ",BusyTime: " + BusyTime);
            #endregion
            /////////////////////////////////////////////////////////////////// 2022/0320 JAY For cycle test
            CyclePicture = XML.Read(XmlNode + "CycleImage", "value", "False");
            /////////////////////////////////////////////////////////////////// 2022/0320 JAY For cycle test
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
            }
            catch (Exception ex)
            { Log.WriteSystemLog(ModuleName, ModuleName + " Socket Initial Fail: " + ex.Message); }
            //===== Tool TS Initial =====
            try
            {
                TsRobot = new TS_Robot(this);
                TsRobotBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
                TsRobotBtn.Size = new System.Drawing.Size(147, 59);
                TsRobotBtn.Text = "Robot Command";
                TsRobotBtn.Click += new System.EventHandler(TsRobotBtn_Click);
                TsRobot.Initial();
            }
            catch (Exception ex)
            { Log.WriteSystemLog(ModuleName, ModuleName + " TroubleShooting Initial Fail: " + ex.Message); }

        }
        public void UI_Initial()
        {
            Foup = new GTRS_FoupInfo(panFoup, picFoup, lblFoupId, lblFoupInfo);
            Board = new GTRS_FoupInfo(panBoard, picBoard, lblBoardId, lblBoardInfo);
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
                        Log.WriteSystemLog(ModuleName + " -> UI", Received_data[i]);
                    else
                    {
                        try
                        {
                            if (!Received_data[i].Contains(RobotActionItem.HeartBeat.ToString()))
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
        private void UpdateConnectStatus()
        {
            Connect = MovConnect; // (SysConnect && MovConnect && USonicConnect) ? true : false;
            if (!MovConnect)
            {
                HeartBeatFlag = false;
                RobotInitialEnd = false;
            }
        }

        //=====通訊處理=====
        private void RobotRecHandler(string[] Received)
        {
            int Port;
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
                        case "robotstatus":  //YYYYYY
                            //Status 列項順序未出來
                            Busy = (Received[2] != "Idle");
                            AlarmStatus = (Received[3] == "Alarm");
                            Home = (Received[4] == "Home");
                            ServoOn = (Received[5] == "1");
                            Present = (RobotSensorStatus[3] == '1' || RobotSensorStatus[4] == '1');
                            Info = (Present) ? _info : string.Empty;
                            Log.WriteSystemLog(ModuleName, "RobotStatus: " + Received[2]);
                            break;
                        case "CurrentPose":
                            Log.WriteSystemLog(ModuleName, "RobotCurrentPose: " + Received[2]);
                            CurrentRobotPose = Received[2];
                            SendRobotAction(RobotActionItem.PoseData, Received[2]);
                            GetRobotReply = true;
                            break;
                        case "RobotPose":
                            Log.WriteSystemLog(ModuleName, "詢問" + Received[2] + "_" + Received[3] + " RobotPose: (" + Received[4] + ")");
                            break;
                        case "HeartBeat":
                            bool Motion = (Received[2].Split('=')[1] == "1");
                            Version = Received[3].Split('=')[1];
                            HeartBeatFlag = true;
                            if (RunMotionFlag != Motion)
                            {
                                Log.WriteSystemLog(ModuleName, "Robot Motion is " + ((Motion) ? "Running" : "Stopped"));
                                if (!Motion)
                                    SendAlarm(ALID_Robot_RunMotionIsStopped, "Robot Run Motion is Stopped");
                                RunMotionFlag = Motion;
                            }
                            if (Received.Length > 5)
                                RobotSensorStatus = Received[5].ToCharArray();

                            if (ShowHeartBeat)
                                SendRobotAction(RobotActionItem.HeartBeat, Received[4]);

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
                            case RobotEvt.InitialEnd:
                                Version = Received[2];
                                HeartBeatFlag = true;
                                RobotInitialEnd = true;

                                Thread HeartBeat = new Thread(RobotHeartBeat);
                                HeartBeat.IsBackground = true;
                                HeartBeat.Start();
                                break;
                            case RobotEvt.transferStart:
                            case RobotEvt.transferEnd:
                                Received[2] = TI.ToTitleCase(Received[2]);
                                Received[5] = TI.ToTitleCase(Received[5]);
                                bool[] TransSTK = new bool[2];
                                TransSTK[0] = (Received[2] == RobotStageType.Stocker.ToString());
                                TransSTK[1] = (Received[6] == RobotStageType.Stocker.ToString());
                                if (TransSTK.Contains(true))
                                {
                                    Port = (Array.IndexOf(TransSTK, true) == 1) ? Convert.ToInt16(Received[3]) : Convert.ToInt16(Received[6]);
                                    if (Core.STK.Connect)
                                        Core.STK.CmdSetDO_Access(Port, Evt == RobotEvt.transferStart);
                                }
                                if (Evt == RobotEvt.transferEnd)
                                    SendRobotAction(RobotActionItem.Transfer, Received[5] + "," + Received[6]);
                                break;
                            case RobotEvt.getStart:
                            case RobotEvt.getEnd:
                                Received[2] = TI.ToTitleCase(Received[2]);
                                if (Received[2] == RobotStageType.Stocker.ToString())
                                {
                                    Port = Convert.ToInt16(Received[3]);
                                    if (Core.STK.Connect)
                                        Core.STK.CmdSetDO_Access(Port, Evt == RobotEvt.getStart);
                                }
                                if (Evt == RobotEvt.getEnd)
                                    SendRobotAction(RobotActionItem.Get, Received[2] + "," + Received[3]);
                                break;
                            case RobotEvt.putStart:
                            case RobotEvt.putEnd:
                                Received[2] = TI.ToTitleCase(Received[2]);
                                if (Received[2] == RobotStageType.Stocker.ToString())
                                {
                                    Port = Convert.ToInt16(Received[3]);
                                    if (Core.STK.Connect)
                                        Core.STK.CmdSetDO_Access(Port, Evt == RobotEvt.putStart);
                                }
                                if (Evt == RobotEvt.putEnd)
                                    SendRobotAction(RobotActionItem.Put, Received[2] + "," + Received[3]);
                                break;
                            case RobotEvt.mappingEnd:
                                Received[2] = TI.ToTitleCase(Received[2]);
                                if (!MappingRetryFlag)
                                    SendRobotAction(RobotActionItem.Mapping, Received[2] + "," + Received[3]);
                                else
                                {
                                    MappingRetry(Received[2], Convert.ToInt16(Received[3]));
                                    MappingRetryFlag = false;
                                }

                                break;
                            case RobotEvt.robotPresent:
                                Received[2] = TI.ToTitleCase(Received[2]);
                                SendRobotAction(RobotActionItem.Get, Received[2] + "," + Received[3]);
                                break;
                            case RobotEvt.robotHome:
                                Home = true;
                                break;
                        }
                    }
                    if (Received[1].Substring(Received[1].Length - 3, 3).ToUpper() == "END")
                        Busy = false;
                    #endregion
                    break;
                case "Alm":    // Alm,800001,Z axis moving error
                    SendAlarm(Received[1], Received[2]);
                    break;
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

                //if (!Connect)
                //{
                //    Log.WriteSystemLog(ModuleName, ModuleName + " motion is disconnect");
                //    continue;
                //}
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
        private void RobotHeartBeat() //timeout: 5s
        {
            //每秒接收 Robot HearBeat Event
            //漏收直接發Alarm，等人員處理 reconnect
            Thread.Sleep(2000);
            int i = 0;
            int timeout = 5;
            int time = timeout * 10;
            while (i < time && MovConnect)
            {
                if (!HeartBeatFlag)
                {
                    Thread.Sleep(100);
                    i++;
                    continue;
                }
                else
                {
                    i = 0;
                    HeartBeatFlag = false;
                }
            }
            SendAlarm(ALID_Robot_HeartBeatDisconnect, "Robot Heartbeat discoonnect");
            return;
        }
        private void WaitRobot(int timeout)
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
                double Vol = Math.Round((DataVal / 65535.0) * 10.0, 3, MidpointRounding.AwayFromZero);
                // 0V (150mm) - 10V (1300mm) 比例換算
                Distance = Math.Round(Vol / 10 * (1300 - 150) + 150, 3, MidpointRounding.AwayFromZero);
                Log.WriteSystemLog(ModuleName, "UltraSonic Read Register: " + Register + "成功: " + DataVal + "(" + Vol + "V) = " + Distance + "mm");
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "UltraSonic Read Register: " + Register + "失敗");
                Log.WriteSystemLog(ModuleName, "Exception: " + ex.Message);
            }
            return Distance;
        }
        public RobotMappingState QryCartStatus(RobotStageType Stage)
        {
            try
            {
                double Distance = QryUltraSonicValue();
                switch (Stage)
                {
                    case RobotStageType.Stocker:
                        if (Distance < 0)
                            throw new Exception("UltraSonic Distance Value Error");
                        if (Distance < USonicSTK[0])
                            throw new Exception("UltraSonic Distance 'Upper' Threshold Setting Error");
                        if (Distance > USonicSTK[0] && Distance < USonicSTK[1])
                            return RobotMappingState.Upper;
                        else
                            return RobotMappingState.Empty;
                        throw new Exception("UltraSonic Distance 'Upper' Threshold Setting Error");

                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        if (Distance < 0)
                            throw new Exception("UltraSonic Distance Value Error");
                        if (Distance < USonicThres[0])
                            throw new Exception("UltraSonic Distance 'Upper' Threshold Setting Error");
                        for (int i = USonicThres.Length - 1; i >= 0; i--)
                        {
                            if (Distance < USonicThres[i])
                                continue;
                            else
                                return (RobotMappingState)i;
                        }
                        throw new Exception("UltraSonic Distance 'Upper' Threshold Setting Error");
                    default:
                        throw new Exception("UltraSonic Unknown Stage");
                }
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "Mapping Result Error: " + ex.Message);
                SendAlarm(ALID_Robot_UltraSonicDisconnect, ModuleName + " UltraSonic Distance Error");
                return RobotMappingState.Unknown;
            }
        }

        //===== Cmd System List =====
        public void CmdSetRobotSpeed(int Speed)
        {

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
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            SendMotionQueue.EnQueue("Qry,RobotStatus,");
            Log.WriteSystemLog(ModuleName, "正在取得 Robot 目前狀態");
        }
        public void QryRobotCurrentPose(bool Wait)
        {
            // 問真空開啟/有無片狀態/home點位置/Alarm/ServoOn
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            GetRobotReply = false;
            CurrentRobotPose = null;
            SendMotionQueue.EnQueue("Qry,CurrentPose,");
            Log.WriteSystemLog(ModuleName, "正在取得 Robot 目前狀態");
            if (Wait)
                WaitRobot(10);
        }
        public void QryRobotPose(RobotStageType Stage, int Index)
        {
            // 問真空開啟/有無片狀態/home點位置/Alarm/ServoOn
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " GetIndex/PutIndex 指定位置錯誤，無法執行動作"));
            }
            SendMotionQueue.EnQueue("Qry,RobotPose," + Stage.ToString() + "," + Index.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在取得 Robot 目前點位數值");
        }

        public void CmdTransfer_Offset(RobotStageType GetStage, int GetIndex, RobotStageType PutStage, int PutIndex, RobotTransType TransType)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if ((GetIndex < 1 || GetIndex > 9) || (PutIndex < 1 || PutIndex > 9))
            {
                throw (new Exception(ModuleName + " GetIndex/PutIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            //if (GetStage == RobotStageType.Port1 || PutStage == RobotStageType.Port1)
            //{
            //    if (!Core.FoupCart.LPs[0].CartPlacement || !Core.FoupCart.LPs[0].CartStageUp || !Core.FoupCart.LPs[0].CartOpen)
            //        throw new Exception("Station Port1 Cart Status is NOT able to execute robot transfer");
            //}
            //if (GetStage == RobotStageType.Port2 || PutStage == RobotStageType.Port2)
            //{
            //    if (!Core.FoupCart.LPs[1].CartPlacement || !Core.FoupCart.LPs[1].CartStageUp || !Core.FoupCart.LPs[1].CartOpen)
            //        throw new Exception("Station Port2 Cart Status is NOT able to execute robot transfer");
            //}

            //Thread Motion = new Thread(()=>
            //{
            double[] NewGetPose = null;
            double[] NewPutPose = null;
            switch (GetStage)
            {
                case RobotStageType.Port1:
                case RobotStageType.Port2:
                    int GetPort = (int)GetStage;
                    string GetPose = GetSqlRobotPoseSV(GetStage, GetIndex);
                    double[] BaseGetPose = GetPose.Split(',').Select(Double.Parse).ToArray();
                    if (!Core.AOI.GetNewGraspPoseFromCartImage(GetPort, BaseGetPose, out NewGetPose))
                    {
                        Log.WriteSystemLog(ModuleName, "Robot Can't get mark grasp pose");
                        //NewGetPose = GetSqlRobotPoseEC(GetStage, GetIndex).Split(',').Select(Double.Parse).ToArray();
                    }
                    break;
            }
            switch (PutStage)
            {
                case RobotStageType.Port1:
                case RobotStageType.Port2:
                    int PutPort = (int)PutStage;
                    string PutPose = GetSqlRobotPoseSV(PutStage, PutIndex);
                    double[] BasePutPose = PutPose.Split(',').Select(Double.Parse).ToArray();
                    if (!Core.AOI.GetNewGraspPoseFromCartImage(PutPort, BasePutPose, out NewPutPose))
                    {
                        Log.WriteSystemLog(ModuleName, "Robot Can't get mark grasp pose");
                        //NewPutPose = GetSqlRobotPoseEC(PutStage, PutIndex).Split(',').Select(Double.Parse).ToArray();
                    }
                    break;
            }
            string strNewGetPose = (NewGetPose == null) ? string.Empty : string.Join(",", NewGetPose);
            string strNewPutPose = (NewPutPose == null) ? string.Empty : string.Join(",", NewPutPose);
            CmdTransfer(GetStage, GetIndex, PutStage, PutIndex, TransType, strNewGetPose, strNewPutPose);
            //});
            //Motion.Start();
            //Thread.Sleep(5000);
        }
        public void CmdGet_Offset(RobotStageType Stage, int Index)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " GetIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));

            Thread Motion = new Thread(() =>
            {
                double[] NewPose = null;
                switch (Stage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        int GetPort = (int)Stage;
                        string GetPose = GetSqlRobotPoseSV(Stage, Index);
                        double[] BaseGetPose = GetPose.Split(',').Select(Double.Parse).ToArray();
                        if (!Core.AOI.GetNewGraspPoseFromCartImage(GetPort, BaseGetPose, out NewPose))
                        {
                            NewPose = GetSqlRobotPoseEC(Stage, Index).Split(',').Select(Double.Parse).ToArray();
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
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " PutIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));

            Thread Motion = new Thread(() =>
            {
                double[] NewPose = null;
                switch (Stage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        int GetPort = (int)Stage;
                        string GetPose = GetSqlRobotPoseSV(Stage, Index);
                        double[] BaseGetPose = GetPose.Split(',').Select(Double.Parse).ToArray();
                        if (!Core.AOI.GetNewGraspPoseFromCartImage(GetPort, BaseGetPose, out NewPose))
                        {
                            NewPose = GetSqlRobotPoseEC(Stage, Index).Split(',').Select(Double.Parse).ToArray();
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
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " TeachGetIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));

            Thread Motion = new Thread(() =>
            {
                double[] NewPose = null;
                switch (Stage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        int GetPort = (int)Stage;
                        string GetPose = GetSqlRobotPoseSV(Stage, Index);
                        double[] BaseGetPose = GetPose.Split(',').Select(Double.Parse).ToArray();
                        if (!Core.AOI.GetNewGraspPoseFromCartImage(GetPort, BaseGetPose, out NewPose))
                        {
                            NewPose = GetSqlRobotPoseEC(Stage, Index).Split(',').Select(Double.Parse).ToArray();
                        }
                        break;
                }
                string strNewPose = (NewPose == null) ? string.Empty : string.Join(",", NewPose);
                CmdTeachGet(Stage, Index, strNewPose);
            });
            Motion.Start();
        }
        public void CmdMapping_Offset(RobotStageType Stage, int Index)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " TeachGetIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));

            Thread Motion = new Thread(() =>
            {
                double[] NewPose = null;
                switch (Stage)
                {
                    case RobotStageType.Port1:
                    case RobotStageType.Port2:
                        int GetPort = (int)Stage;
                        string GetPose = GetSqlRobotPoseSV(Stage, Index);
                        double[] BaseGetPose = GetPose.Split(',').Select(Double.Parse).ToArray();
                        if (!Core.AOI.GetNewGraspPoseFromCartImage(GetPort, BaseGetPose, out NewPose))
                        {
                            NewPose = GetSqlRobotPoseEC(Stage, Index).Split(',').Select(Double.Parse).ToArray();
                        }
                        break;
                }
                string strNewPose = (NewPose == null) ? string.Empty : string.Join(",", NewPose);
                CmdMapping(Stage, Index, strNewPose);
            });
            Motion.Start();
        }

        public void CmdTransfer(RobotStageType GetStage, int GetIndex, RobotStageType PutStage, int PutIndex, RobotTransType TransType, string NewGetPose = "", string NewPutPose = "")
        {
            //if (!Connect)
            //{
            //    Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
            //    throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            //}
            if ((GetIndex < 1 || GetIndex > 9) || (PutIndex < 1 || PutIndex > 9))
            {
                throw (new Exception(ModuleName + " GetIndex/PutIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            //if (GetStage == RobotStageType.Port1 || PutStage == RobotStageType.Port1)
            //{
            //    if (!Core.FoupCart.LPs[0].CartPlacement || !Core.FoupCart.LPs[0].CartStageUp || !Core.FoupCart.LPs[0].CartOpen)
            //        throw new Exception("Station Port1 Cart Status is NOT able to execute robot transfer");
            //}
            //if (GetStage == RobotStageType.Port2 || PutStage == RobotStageType.Port2)
            //{
            //    if (!Core.FoupCart.LPs[1].CartPlacement || !Core.FoupCart.LPs[1].CartStageUp || !Core.FoupCart.LPs[1].CartOpen)
            //        throw new Exception("Station Port2 Cart Status is NOT able to execute robot transfer");
            //}
            Busy = true;
            /////////////////////////////////////////////////////////////////// 2022/0320 JAY For cycle test
            bool GetFlag = true;
            bool PutFlag = true;
            if (!(NewGetPose == string.Empty))
            {
                try
                {
                    string SqlGetPoseString = GetSqlRobotPoseSV(GetStage, GetIndex);
                    float SqlGetPoseFloatX = float.Parse(SqlGetPoseString.Split(',')[0]);
                    float SqlGetPoseFloatY = float.Parse(SqlGetPoseString.Split(',')[1]);
                    float SqlGetPoseFloatRZ = float.Parse(SqlGetPoseString.Split(',')[5]);
                    float NewGetPoseX = float.Parse(NewGetPose.Split(',')[0]);
                    float NewGetPoseY = float.Parse(NewGetPose.Split(',')[1]);
                    float NewGetPoseRZ = float.Parse(NewGetPose.Split(',')[5]);
                    if (Math.Abs(SqlGetPoseFloatX - NewGetPoseX) < 2.0 && Math.Abs(SqlGetPoseFloatY - NewGetPoseY) < 2.0)
                    {
                        if (Math.Abs(SqlGetPoseFloatRZ - NewGetPoseRZ) < 1.0)
                            GetFlag = false;
                    }
                }
                catch (Exception ex) { Log.WriteSystemLog(ModuleName, "Get String to Float Fail : " + ex.ToString()); }

            }
            if (!(NewPutPose == string.Empty))
            {
                try
                {
                    string SqlPutPose = GetSqlRobotPoseSV(PutStage, PutIndex);
                    float SqlPutPoseFloatX = float.Parse(SqlPutPose.Split(',')[0]);
                    float SqlPutPoseFloatY = float.Parse(SqlPutPose.Split(',')[1]);
                    float SqlPutPoseFloatRZ = float.Parse(SqlPutPose.Split(',')[5]);
                    float NewPutPoseX = float.Parse(NewPutPose.Split(',')[0]);
                    float NewPutPoseY = float.Parse(NewPutPose.Split(',')[1]);
                    float NewPutPoseRZ = float.Parse(NewPutPose.Split(',')[5]);
                    if (Math.Abs(SqlPutPoseFloatX - NewPutPoseX) < 2.0 && Math.Abs(SqlPutPoseFloatY - NewPutPoseY) < 2.0)
                    {
                        if (Math.Abs(SqlPutPoseFloatRZ - NewPutPoseRZ) < 1.0)
                            PutFlag = false;
                    }
                }
                catch (Exception ex) { Log.WriteSystemLog(ModuleName, "Put String to Float Fail : " + ex.ToString()); }
            }
            if (GetFlag || PutFlag)
                Log.WriteSystemLog(ModuleName, "Robot" + ((!GetFlag) ? "Get" : "Put") + "Offset Error, SPEC XY:2mm, RZ:1.0(degree)");

            if (CyclePicture.ToUpper() == "False")
            {
                GetFlag = true;
                PutFlag = true;
            }
            /////////////////////////////////////////////////////////////////// 2022/0320 JAY For cycle test
            string GetPose = ((NewGetPose == string.Empty) || GetFlag) ? GetSqlRobotPoseSV(GetStage, GetIndex) : NewGetPose;
            string PutPose = ((NewPutPose == string.Empty) || PutFlag) ? GetSqlRobotPoseSV(PutStage, PutIndex) : NewPutPose;
            string GetRobotCmd = GetStage.ToString() + "," + GetIndex.ToString() + ",(" + GetPose + ")";
            string PutRobotCmd = PutStage.ToString() + "," + PutIndex.ToString() + ",(" + PutPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Transfer.ToString() + "," + GetRobotCmd + "," + PutRobotCmd + "," + TransType.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Transfer.ToString() + " 動作 (" + GetStage.ToString() + "," + GetIndex + " to " + PutStage.ToString() + "," + PutIndex + ")");
        }
        public void CmdGet(RobotStageType Stage, int Index, string NewPose = "")
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " GetIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            if (Stage == RobotStageType.Port1 || Stage == RobotStageType.Port2)
            {
                int port = (Stage == RobotStageType.Port1) ? 1 : 2;
                //if (!Core.FoupCart.LPs[port - 1].CartPlacement || !Core.FoupCart.LPs[port - 1].CartStageUp || !Core.FoupCart.LPs[port - 1].CartOpen)
                //    throw new Exception("Station Port" + port + " Cart Status is NOT able to execute robot get");
            }
            Busy = true;
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Index) : NewPose;
            string RobotCmd = Stage.ToString() + "," + Index.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Get.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Get.ToString() + " 動作");

        }
        public void CmdPut(RobotStageType Stage, int Index, string NewPose = "")
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " PutIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            if (Stage == RobotStageType.Port1 || Stage == RobotStageType.Port2)
            {
                int port = (Stage == RobotStageType.Port1) ? 1 : 2;
                //if (!Core.FoupCart.LPs[port - 1].CartPlacement || !Core.FoupCart.LPs[port - 1].CartStageUp || !Core.FoupCart.LPs[port - 1].CartOpen)
                //    throw new Exception("Station Port" + port + " Cart Status is NOT able to execute robot put");
            }
            Busy = true;
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Index) : NewPose;
            string RobotCmd = Stage.ToString() + "," + Index.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Put.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Put.ToString() + " 動作");
        }
        public void CmdTeachGet(RobotStageType Stage, int Index, string NewPose = "")
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " TeachGetIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            if (Stage == RobotStageType.Port1 || Stage == RobotStageType.Port2)
            {
                int port = (Stage == RobotStageType.Port1) ? 1 : 2;
                if (!Core.FoupCart.LPs[port - 1].CartPlacement || !Core.FoupCart.LPs[port - 1].CartStageUp || !Core.FoupCart.LPs[port - 1].CartOpen)
                    throw new Exception("Station Port" + port + " Cart Status is NOT able to execute robot get");
            }
            Busy = true;
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Index) : NewPose;
            string RobotCmd = Stage.ToString() + "," + Index.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.TeachGet.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.TeachGet.ToString() + " 動作");
        }
        public void CmdHome(bool AutoRun)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Home.ToString() + "," + (AutoRun ? "Fast" : "Slow") + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Home.ToString() + " 動作");
        }
        public void CmdMapping(RobotStageType Stage, int Index, string NewPose = "")
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Index < 1 || Index > 9)
            {
                throw (new Exception(ModuleName + " TeachGetIndex 指定位置錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            string RobotPose = (NewPose == string.Empty) ? GetSqlRobotPoseSV(Stage, Index) : NewPose;
            string ConvertMapPose = (Index % 3 == 0) ? "3" : (Index % 3).ToString();
            string RobotCmd = Stage.ToString() + "," + ConvertMapPose + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Mapping.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Mapping.ToString() + " 動作");
        }
        public void CmdCartesianJog(RobotJogType JogType, RobotMotionType MovType, string movPose)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            string RobotCmd = JogType.ToString() + "," + MovType.ToString() + ",(" + movPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Jog.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Jog.ToString() + " 動作");
        }
        public void CmdJointJog(RobotJogType JogType, double Theta)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            string RobotPose = "0,0,0,0,0,0";
            string RobotCmd = JogType.ToString() + "," + Theta.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Jog.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Jog.ToString() + " 動作");
        }
        public void CmdClamp(bool OnOff)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Clamp.ToString() + "," + (OnOff ? "Close" : "Open") + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Clamp.ToString() + " " + (OnOff ? "Close" : "Open") + "動作");
        }
        public void CmdClampLock(bool OnOff)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Clamp.ToString() + "," + (OnOff ? "Lock" : "Unlock") + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Clamp.ToString() + " " + (OnOff ? "Lock" : "Unlock") + "動作");
        }
        public void CmdServo(bool OnOff)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Servo.ToString() + "," + (OnOff ? "On" : "Off") + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.Servo.ToString() + " " + (OnOff ? "On" : "Off") + "動作");
        }
        public void CmdStopMotion()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            //Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.StopMotion.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.StopMotion.ToString() + " 動作");
        }
        public void CmdRunMotion()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (RunMotionFlag)
            {
                Log.WriteSystemLog(ModuleName, "Robot " + RobotActionItem.RunMotion.ToString() + " 狀態中");
                return;
            }
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            //Busy = true;
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.RunMotion.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.RunMotion.ToString() + " 動作");
        }
        public void CmdResetError()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.ResetError.ToString() + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.ResetError.ToString() + " 動作");
        }
        public void CmdCalibCamera(AoiUnitLocate CamName, int PoseNo)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (PoseNo < 1 || PoseNo > 14)
            {
                throw (new Exception(ModuleName + " CalibCamera PoseNo 輸入錯誤，無法執行動作"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (!Core.FoupCart.TeachingMode)
                throw new Exception(Core.FoupCart.ModuleName + " is NOT CameraTeachingMode，無法執行Robot CalibCamera動作");
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            if (CamName.ToString().Contains("Port"))
            {
                int port = (CamName.ToString().Contains("Port1")) ? 1 : 2;
                if (Core.FoupCart.LPs[port - 1].CartPresent || Core.FoupCart.LPs[port - 1].CartPlacement)
                    throw new Exception("Station Port" + port + " Cart Status is NOT able to execute robot CalibCamera");
            }
            Busy = true;
            RobotStageType CamStage = (CamName.ToString().Contains("Port1") ? RobotStageType.Port1 : RobotStageType.Port2);
            int CamIndex = (CamName.ToString().Contains("STK")) ? 100 : 200;
            string RobotPose = GetSqlRobotPoseSV(CamStage, CamIndex);
            string RobotCmd = CamName.ToString() + "," + PoseNo.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.CalibCamera.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.CalibCamera.ToString() + " 動作");
        }
        public void CmdCalibCameraEnd(AoiUnitLocate CamName)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (!Core.FoupCart.TeachingMode)
                throw new Exception(Core.FoupCart.ModuleName + " is NOT CameraTeachingMode，無法執行Robot CalibCamera動作");
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            if (CamName.ToString().Contains("Port"))
            {
                int port = (CamName.ToString().Contains("Port1")) ? 1 : 2;
                if (Core.FoupCart.LPs[port - 1].CartPresent || Core.FoupCart.LPs[port - 1].CartPlacement)
                    throw new Exception("Station Port" + port + " Cart Status is NOT able to execute robot CalibCamera");
            }
            Busy = true;
            RobotStageType CamStage = (CamName.ToString().Contains("Port1") ? RobotStageType.Port1 : RobotStageType.Port2);
            int CamIndex = (CamName.ToString().Contains("STK")) ? 100 : 200;
            string RobotPose = GetSqlRobotPoseSV(CamStage, CamIndex);
            string RobotCmd = CamName.ToString() + ",end,(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.CalibCamera.ToString() + "," + RobotCmd + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + RobotActionItem.CalibCamera.ToString() + " 動作");
        }
        public void CmdCartSafe(int Port)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            string RobotPose = "0,0,0,0,0,0";
            RobotDevelopType CmdType = (Port == 1) ? RobotDevelopType.Cart1Safe : RobotDevelopType.Cart2Safe;
            RobotMotionType MovType = (Home) ? RobotMotionType.P2P : RobotMotionType.Line;
            string RobotCmd = ((MovType == RobotMotionType.Line) ? "line" : "p2p") + "," + CmdType.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Developer.ToString() + "," + RobotCmd);
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + CmdType.ToString() + " 動作");
        }
        public void CmdDeveloper(RobotDevelopType CmdType, string Var)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            if (!RunMotionFlag)
                throw (new Exception(ModuleName + " Robot為StopMotion狀態中，無法執行動作"));
            if (Busy || Lock)
                throw (new Exception(ModuleName + " Robot為Busy/Lock運作狀態中，無法執行動作"));
            Busy = true;
            string RobotPose = "0,0,0,0,0,0";
            string RobotCmd = Var.ToString() + ",(" + RobotPose + ")";
            SendMotionQueue.EnQueue("Cmd," + RobotActionItem.Developer.ToString() + "," + CmdType.ToString() + "," + RobotCmd);
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + CmdType.ToString() + " 動作");
        }
        public void CmdUserDefined(string CmdStr)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                throw (new Exception(ModuleName + " is Disconnect 無法接受指令"));
            }
            Busy = true;
            SendMotionQueue.EnQueue(CmdStr + ",");
            Log.WriteSystemLog(ModuleName, "正在執行 Robot " + CmdStr + " 動作");
        }
        public void CmdMappingRetry(RobotStageType Stage, int Index, string ExceptionResult)
        {
            MappingRetryFlag = true;
            mapping_result = ExceptionResult;
            CmdMapping(Stage, Index);
        }

        //=====Setting Job=====
        public void BusyFlash(bool Flash)
        {
            if (InvokeRequired)
                this.Invoke(new MethodInvoker(delegate() { BusyLabel.BackColor = Flash ? Color.Yellow : Color.WhiteSmoke; }));
            else
                BusyLabel.BackColor = Flash ? Color.Yellow : Color.WhiteSmoke;
        }
        public void LockFlash(bool Flash)
        {
            if (InvokeRequired)
                this.Invoke(new MethodInvoker(delegate() { LockLabel.BackColor = Flash ? Color.LightPink : Color.WhiteSmoke; }));
            else
                LockLabel.BackColor = Flash ? Color.LightPink : Color.WhiteSmoke;
        }

        //===== Send Alarm =====
        private void SendAlarm(string Code, string Description)
        {
            if (Alarm != null)
                Alarm(Code, Description);
        }
        private void SendRobotAction(RobotActionItem action, string info)
        {
            if (RobotAction != null)
                RobotAction(action, info);
        }

        public void TroubleShootingBtn(bool visible)
        {
            TsRobotBtn.Visible = visible;
        }
        public void TroubleShootingPannel()
        {
            TsRobot.Hide();
        }
        private void TsRobotBtn_Click(object sender, EventArgs e)
        {
            if (!TsRobot.Visible)
            {
                TsRobot.Location = new System.Drawing.Point(500, 300);
                TsRobot.Show();
            }
            else
                TsRobot.Hide();
        }

        //=====  Function  =====
        private void MappingRetry(string stage, int Index)
        {
            try
            {
                RobotStageType port = RobotStageType.Port1;
                Enum.TryParse<RobotStageType>(stage, out port);

                bool[] stageIdx = new bool[] { false, false, false }; //上、中、下
                int mapping_times = 0;
                int retry = 5;

                while (mapping_times <= retry)
                {
                    mapping_times++;
                    RobotMappingState mapping_state = QryCartStatus(port);
                    string[] mapping_array = mapping_result.Split(',');
                    bool top_true = (mapping_state == RobotMappingState.Upper || mapping_state == RobotMappingState.Unknown);
                    bool top_false = (((mapping_state == RobotMappingState.Empty || mapping_state == RobotMappingState.Layer)) || mapping_state == RobotMappingState.Lower);
                    bool middle_true = (((mapping_state == RobotMappingState.Layer || mapping_state == RobotMappingState.Upper)) || mapping_state == RobotMappingState.Unknown);
                    bool middle_false = (mapping_state == RobotMappingState.Lower || mapping_state == RobotMappingState.Empty);
                    bool down_false = mapping_state == RobotMappingState.Empty;
                    bool down_true = !down_false;
                    stageIdx[0] = (mapping_array[0] == "0") ? top_false : top_true;
                    stageIdx[1] = (mapping_array[1] == "0") ? middle_false : middle_true;
                    stageIdx[2] = (mapping_array[2] == "0") ? down_false : down_true;
                    if (!stageIdx.Contains(false))
                    {
                        Log.WriteSystemLog(ModuleName, "Mapping Retry 第" + mapping_times + "次 Success");
                        return;
                    }
                    Log.WriteSystemLog(ModuleName, "Mapping Retry 第" + mapping_times + "次 Fail");
                }
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName, "Retry Fail: " + ex.Message);
            }
        }
    }
}
