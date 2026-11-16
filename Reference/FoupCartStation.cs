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
using AML_Library;

namespace AML
{
    public partial class FoupCartStation : UserControl
    {
        public enum ToolControlState { Offline, Remote, Local };
        public enum ToolPowerState { Unknown, ToolOn, ToolOff };
        public enum ToolActionItem { LoadComplete, UnloadComplete };

        public delegate void CartStationActionEvent(ToolActionItem Action, string CartInfo);
        public event CartStationActionEvent ToolAction;
        public event AlarmEvent Alarm;
        public event MotionEvent Event;
        public event MotionWithValueEvent EventWithValue;

        public AML_LogPage Log = new AML_LogPage();
        public Object MotionLock = new Object();
        public Label ConnectLabel = new Label();
        public Button TsCartBtn = new Button();
        public TS_Cart TsCart;
        public GTRS_Port[] LPs = new GTRS_Port[2];
        public GTRS_FoupInfo[] P1_Foups = new GTRS_FoupInfo[9];
        public GTRS_FoupInfo[] P2_Foups = new GTRS_FoupInfo[9];
        public BoardInfo[] ShelfBoards;
        public FoupCartMonitor[] CartMonitors;

        private RfidReader Rfid = new RfidReader();
        private SocketClient ToolSocket = new SocketClient();
        private Thread SendTool_CmdThread;
        private BlockQueue<string> SendCmdQueue = new BlockQueue<string>();

        private string Cart_IP;
        private int Cart_Port;
        private int CurrentPort;
        private int AirPressured;
        private bool CmdRFID = false;
        private bool RFID_ReadReply = false;
        private bool RFID_WriteReply = false;
        public int BusyTime, PressuredTime;
        public int ModuleNumber;
        public string ModuleName = "FoupCart";


        //====Reply Flag====
        public bool TS_CmdReply = false;
        public bool GetToolStatusReply = false;

        //========狀態========
        private bool _connect;
        private bool _teachingMode;
        private string _version;
        private string _shelfPort;
        private string _shelfCartId;
        private ToolControlState _controlState;
        private ToolPowerState _powerState;

        //========設定========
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
        public bool TeachingMode
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { TeachingMode = value; }));
                    return;
                }
                TeachingModeLabel.Visible = value;
                _teachingMode = value;
            }
            get { return _teachingMode; }
        }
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
        public string ShelfPort
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { ShelfPort = value; }));
                    return;
                }
                txtShelfPort.Text = value;
                _shelfPort = value;
            }
            get { return _shelfPort; }
        }
        public string ShelfCartId
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { ShelfCartId = value; }));
                    return;
                }
                txtShelfCartId.Text = value;
                _shelfCartId = value;
            }
            get { return _shelfCartId; }
        }
        public ToolControlState ControlState
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { ControlState = value; }));
                    return;
                }
                _controlState = value;
                ControlStateLabel.Text = value.ToString();
                switch (value)
                {
                    case ToolControlState.Offline:
                        ControlStateLabel.BackColor = Color.LightPink;
                        break;
                    case ToolControlState.Remote:
                        ControlStateLabel.BackColor = Color.LightGreen;
                        break;
                    case ToolControlState.Local:
                        ControlStateLabel.BackColor = Color.LightYellow;
                        break;
                }
            }
            get { return _controlState; }
        }
        public ToolPowerState PowerState
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { PowerState = value; }));
                    return;
                }
                _powerState = value;
                PowerStateLabel.Text = value.ToString();
                switch (value)
                {
                    case ToolPowerState.Unknown:
                    case ToolPowerState.ToolOff:
                        PowerStateLabel.BackColor = Color.LightPink;
                        break;
                    case ToolPowerState.ToolOn:
                        PowerStateLabel.BackColor = Color.LightGreen;
                        break;
                }
            }
            get { return _powerState; }
        }

        #region SECS Item
        private string ALID_FoupCartDisconnect = "1000000";
        private string ALID_RFID_Disconnected = "8020100";
        private string ALID_RFID_Port1ReadFail = "8020101";
        private string ALID_RFID_Port2ReadFail = "8020102";
        #endregion

        #region Tool EventID
        enum Tool_EventID
        {
            //Tool State
            Remote = 30001,
            Local = 30002,
            Init = 30003,
            Idle = 30004,
            Ready = 30005,
            Running = 30006,
            Alarm = 30007,

            NormalMode = 30008,
            CameraTeachingMode = 30009,

            //Tool Process
            CartPresent = 31001,
            CartPlaced = 31002,
            CartRemoved = 31003,
            CartDock = 31004,
            CartUnDock = 31005,
            CartUp = 31006,
            CartDown = 31007,
            CartOpen = 31008,
            CartClose = 31009,
            LoadCompleted = 31010,
            UnloadCompleted = 31011,
            CartPressuredCompleted = 31012,
            CartRestartCompleted= 31013,
            CartPressureReleaseStart = 31014,
            CartPressureReleaseEnd = 31015,
            ResetAlarm = 31099,   //Tool Reset

            GetMonitorDataStart = 50001,
            GetMonitorData = 50002,
            GetMonitorDataEnd = 50003,

        }
        #endregion

        //=====Initial=====
        public FoupCartStation()
        {
            InitializeComponent();
            UI_Initial();
        }
        public void Initial()
        {
            
            CartMonitors = new FoupCartMonitor[] {new FoupCartMonitor(), new FoupCartMonitor()};
            ShelfBoards = new BoardInfo[] { boardInfo1, boardInfo2, boardInfo3 };
            LPs[0].Initial(1, BusyLabel1, LockLabel1, P1_Foups);
            LPs[1].Initial(2, BusyLabel2, LockLabel2, P2_Foups);

            for (int i = 0; i < LPs.Length; i++)
            {
                CartMonitors[i].Initial(i + 1);
                CartMonitors[i].CartMonitorState += CartMonitorEventHandler;
            }

            #region Log / Seting.xml Initial
            string LogPath = XML.Read("Setting/Form1/Logfolder", "D:\\AML");
            int LogCounterLimit = Convert.ToInt32(XML.Read("Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToInt32(XML.Read("Setting/Form1/LogFolderLimit", "30"));

            string XmlNode = "Setting/CartStation/Cart_";
            Cart_IP = XML.Read(XmlNode + "Socket", "IP", "127.0.0.1");
            Cart_Port = Convert.ToInt32(XML.Read(XmlNode + "Socket", "Port", "1000"));
            BusyTime = Convert.ToInt32(XML.Read(XmlNode + "BusyTime", "30"));
            AirPressured = Convert.ToInt32(XML.Read(XmlNode + "AirPressured", "500"));
            PressuredTime = Convert.ToInt32(XML.Read(XmlNode + "PressuredTime", "300"));
            ModuleName = XML.Read(XmlNode + "Name", "Unknown");
            Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
            Log.Write(ModuleName, "SocketIP: " + Cart_IP + ", SocketPort: " + Cart_Port + ",BusyTime: " + BusyTime + ",AirPressValue: " + AirPressured + ",PressuredTime: " + PressuredTime);
            #endregion

            //===== Tool Socket Initial =====
            try
            {
                VersionLabel.Text = "PLC : Unknown";
                ConnectLabel.BackColor = System.Drawing.Color.Red;
                ConnectLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                ConnectLabel.Dock = System.Windows.Forms.DockStyle.Right;
                ConnectLabel.Text = ModuleName;
                ConnectLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

                ToolSocket.ConnectEvent += ConnectEvent;
                ToolSocket.DisconnectEvent += DisconnetEvent;
                ToolSocket.DataArrivalEvent += DataArrivalEvent;
                ToolSocket.CloseEvent += CloseEvent;
                ToolSocket.ErrorEvent += ErrorEvent;

                SendTool_CmdThread = new Thread(SendCmdThread_Dowork);
                SendTool_CmdThread.IsBackground = true;
                SendTool_CmdThread.Start();

                SocketConnect();
            }
            catch
            { Log.WriteSystemLog(ModuleName, ModuleName + " PLC Initial Fail"); }

            //===== RFID Reader Intial =====
            try
            {
                string RfidCOM = XML.Read(XmlNode + "RfidCOM", "COM1");
                Rfid.Intial(RfidReader.RfidReaderType.Brillian, "00", RfidCOM);
                Rfid.ReadComplete += Rfid_ReadComplete;
                Rfid.WriteComplete += Rfid_WriteComplete;
                for (int i = 0; i < LPs.Length; i++)
                    Rfid.WriteEnable(true, (i + 1).ToString().PadLeft(2, '0'));                
            }
            catch
            { Log.WriteSystemLog(ModuleName, "RFID Initial Fail"); }

            //===== Tool TS Initial =====
            try
            {
                TsCart = new TS_Cart(this);
                TsCartBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
                TsCartBtn.Size = new System.Drawing.Size(147, 59);
                TsCartBtn.Text = "Cart Command";
                TsCartBtn.Click += new System.EventHandler(TsCartBtn_Click);
            }
            catch
            { Log.WriteSystemLog(ModuleName, ModuleName + " TroubleShooting Initial Fail"); }
        }
        public void UI_Initial()
        {
            GTRS_Port Port1 = new GTRS_Port(GB_Port1, PortStateLabel1, PortStatusLabel1, StatusLabel1, PresentLabel1, ClampLabel1, StageUpLabel1, CartOpenLabel1, CartIdLabel1, RfidLabel1, picCart1, picCartLid1);
            GTRS_Port Port2 = new GTRS_Port(GB_Port2, PortStateLabel2, PortStatusLabel2, StatusLabel2, PresentLabel2, ClampLabel2, StageUpLabel2, CartOpenLabel2, CartIdLabel2, RfidLabel2, picCart2, picCartLid2);

            GTRS_FoupInfo P1Foup1 = new GTRS_FoupInfo(panP1Foup1, picP1Foup1, lblP1Id1, lblP1Info1);
            GTRS_FoupInfo P1Foup2 = new GTRS_FoupInfo(panP1Foup2, picP1Foup2, lblP1Id2, lblP1Info2);
            GTRS_FoupInfo P1Foup3 = new GTRS_FoupInfo(panP1Foup3, picP1Foup3, lblP1Id3, lblP1Info3);
            GTRS_FoupInfo P1Foup4 = new GTRS_FoupInfo(panP1Foup4, picP1Foup4, lblP1Id4, lblP1Info4);
            GTRS_FoupInfo P1Foup5 = new GTRS_FoupInfo(panP1Foup5, picP1Foup5, lblP1Id5, lblP1Info5);
            GTRS_FoupInfo P1Foup6 = new GTRS_FoupInfo(panP1Foup6, picP1Foup6, lblP1Id6, lblP1Info6);
            GTRS_FoupInfo P1Board1 = new GTRS_FoupInfo(panP1Board1, picP1Board1, lblP1Board1, new Label());
            GTRS_FoupInfo P1Board2 = new GTRS_FoupInfo(panP1Board2, picP1Board2, lblP1Board2, new Label());
            GTRS_FoupInfo P1Board3 = new GTRS_FoupInfo(panP1Board3, picP1Board3, lblP1Board3, new Label());

            GTRS_FoupInfo P2Foup1 = new GTRS_FoupInfo(panP2Foup1, picP2Foup1, lblP2Id1, lblP2Info1);
            GTRS_FoupInfo P2Foup2 = new GTRS_FoupInfo(panP2Foup2, picP2Foup2, lblP2Id2, lblP2Info2);
            GTRS_FoupInfo P2Foup3 = new GTRS_FoupInfo(panP2Foup3, picP2Foup3, lblP2Id3, lblP2Info3);
            GTRS_FoupInfo P2Foup4 = new GTRS_FoupInfo(panP2Foup4, picP2Foup4, lblP2Id4, lblP2Info4);
            GTRS_FoupInfo P2Foup5 = new GTRS_FoupInfo(panP2Foup5, picP2Foup5, lblP2Id5, lblP2Info5);
            GTRS_FoupInfo P2Foup6 = new GTRS_FoupInfo(panP2Foup6, picP2Foup6, lblP2Id6, lblP2Info6);
            GTRS_FoupInfo P2Board1 = new GTRS_FoupInfo(panP2Board1, picP2Board1, lblP2Board1, new Label());
            GTRS_FoupInfo P2Board2 = new GTRS_FoupInfo(panP2Board2, picP2Board2, lblP2Board2, new Label());
            GTRS_FoupInfo P2Board3 = new GTRS_FoupInfo(panP2Board3, picP2Board3, lblP2Board3, new Label());

            LPs = new GTRS_Port[] { Port1, Port2 };
            P1_Foups = new GTRS_FoupInfo[] { P1Foup1, P1Foup2, P1Foup3, P1Foup4, P1Foup5, P1Foup6, P1Board1, P1Board2, P1Board3 };
            P2_Foups = new GTRS_FoupInfo[] { P2Foup1, P2Foup2, P2Foup3, P2Foup4, P2Foup5, P2Foup6, P2Board1, P2Board2, P2Board3 };
            
            //LPs[0] = new GTRS_Port(GB_Port1, StatusLabel1, PresentLabel1, ClampLabel1, StageUpLabel1, WithLidLabel1, CartIdLabel1, RfidLabel1, picCart1, picCartLid1);
            //LPs[1] = new GTRS_Port(GB_Port2, StatusLabel2, PresentLabel2, ClampLabel2, StageUpLabel2, WithLidLabel2, CartIdLabel2, RfidLabel2, picCart2, picCartLid2);

        }

        //====RFID====
        public void ReadRFID_ManualTest(int port, string testID)
        {
            if (testID != string.Empty && testID != null)
            {
                LPs[port - 1].CartId = testID;
                LPs[port - 1].CartIDReadEvent(true, testID);
                Log.WriteSystemLog(ModuleName, "取得 Stage RFID : " + testID);
            }
            else
            {
                LPs[port - 1].CartIDReadEvent(false);
                LPs[port - 1].CartId = "Fail-" + DateTime.Now.ToString("ddHHmmss");
                Log.WriteSystemLog(ModuleName, "無法取得 Stage RFID");
                SendAlarm((port == 1) ? ALID_RFID_Port1ReadFail : ALID_RFID_Port2ReadFail, ModuleName + " Port" + CurrentPort + " RFID Fail.");
            }
        }
        public bool ReadRFID(int Port)
        {
            CmdRFID = true;
            RFID_ReadReply = false;
            CurrentPort = Port;
            Rfid.ReadRfid(Port.ToString().PadLeft(2, '0'));
            Log.WriteSystemLog(ModuleName, "正在取得 Stage RFID");            
            return true;
        }
        public bool WriteRFID(int Port, string ID)
        {
            CmdRFID = true;
            RFID_ReadReply = false;
            CurrentPort = Port;
            Rfid.WriteRfid(Port.ToString().PadLeft(2, '0'), ID);
            Log.WriteSystemLog(ModuleName, "正在寫入 Stage RFID");
            return true;
        }
        public bool ReadRFID_WaitReply(int Port)
        {
            int i = 0;
            int timeout = 5; //5s timeout
            int time = timeout * 10;
            ReadRFID(Port);
            while (i < time)
            {
                i++;
                Thread.Sleep(100);
                if (RFID_ReadReply)
                    return true;
            }
            return false;  
        }
        public bool WriteRFID_WaitReply(int Port, string ID)
        {
            int i = 0;
            int timeout = 5; //5s timeout
            int time = timeout * 10;
            WriteRFID(Port, ID);
            while (i < time)
            {
                i++;
                Thread.Sleep(100);
                if (RFID_WriteReply)
                    return true;
            }
            return false;
        }
        private void Rfid_ReadComplete(string ID, bool Result)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { Rfid_ReadComplete(ID, Result); }));
            } 
            if (!CmdRFID || CurrentPort <0)
                return;

            if (Result)
            {
                if (ID == null || ID == string.Empty)
                {
                    LPs[CurrentPort - 1].CartIDReadEvent(false);
                    LPs[CurrentPort - 1].CartId = "Fail-" + DateTime.Now.ToString("ddHHmmss");
                    Log.WriteSystemLog(ModuleName, "無法取得 Stage RFID");
                    SendAlarm((CurrentPort == 1) ? ALID_RFID_Port1ReadFail : ALID_RFID_Port2ReadFail, ModuleName + " Port" + CurrentPort + " RFID Fail.");
                    return;
                }
                LPs[CurrentPort - 1].CartId = ID; 
                LPs[CurrentPort - 1].CartIDReadEvent(true, ID);
                Log.WriteSystemLog(ModuleName, "取得 Stage RFID : " + ID);
            }
            else
            {
                LPs[CurrentPort - 1].CartIDReadEvent(false);
                //LPs[Port - 1].CartId = "Fail-" + DateTime.Now.ToString("ddHHmmss");
                Log.WriteSystemLog(ModuleName, "無法取得 Stage RFID");
                SendAlarm((CurrentPort == 1) ? ALID_RFID_Port1ReadFail : ALID_RFID_Port2ReadFail, ModuleName + " Port" + CurrentPort + " RFID Fail.");
            }
            CmdRFID = false;
            RFID_ReadReply = true;
            CurrentPort = -1;
        }
        private void Rfid_WriteComplete(string ID, bool Result)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { Rfid_WriteComplete(ID, Result); }));
            }
            if (!CmdRFID || CurrentPort < 0)
                return;

            if (Result)
            {
                if (ID == null || ID == string.Empty)
                {
                    LPs[CurrentPort - 1].CartId = "Fail-" + DateTime.Now.ToString("ddHHmmss");
                    Log.WriteSystemLog(ModuleName, "無法寫入 Stage RFID");
                    SendAlarm((CurrentPort == 1) ? ALID_RFID_Port1ReadFail : ALID_RFID_Port2ReadFail, ModuleName + " Port" + CurrentPort + " RFID Fail.");
                    return;
                }
                LPs[CurrentPort - 1].CartId = ID;
                Log.WriteSystemLog(ModuleName, "寫入 Stage RFID : " + ID);
            }
            else
            {
                Log.WriteSystemLog(ModuleName, "無法寫入 Stage RFID");
                SendAlarm((CurrentPort == 1) ? ALID_RFID_Port1ReadFail : ALID_RFID_Port2ReadFail, ModuleName + " Port" + CurrentPort + " RFID Fail.");
            }
            CmdRFID = false;
            RFID_WriteReply = true;
            CurrentPort = -1;
        }

        //==== Tool Socket Event ====        
        private void ToolReceiveHandler(string[] Received)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { ToolReceiveHandler(Received); }));
                return;
            }
            int PortNumber = 0;
            string CartId;
            switch (Received[0])
            {
                case "Ack":
                    #region Ack
                    if (Received[Received.Length - 1] != "0")
                    {
                        Log.WriteSystemLog(ModuleName, "機台拒絕" + Received[1] + " 指令");
                        return;
                    }
                    switch (Received[1])
                    {
                        case "Restart":
                            PortNumber = Convert.ToInt16(Received[2].Substring(2));
                            LPs[PortNumber - 1].Busy = false;
                            break;
                        case "ReadyToLoad":
                            PortNumber = Convert.ToInt16(Received[2].Substring(2));
                            LPs[PortNumber - 1].ReadyToLoadEvent();
                            LPs[PortNumber - 1].Status = LoadportState.RdyToLoad;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + Received[2] + " 狀態 " + Received[1]);
                            break;
                        case "ReadyToUnload":
                            PortNumber = Convert.ToInt16(Received[2].Substring(2));
                            LPs[PortNumber - 1].ReadyToUnloadEvent();
                            LPs[PortNumber - 1].Status = LoadportState.RdyToUnload;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + Received[2] + " 狀態 " + Received[1]);
                            break;
                        case "TransferBlock":
                            PortNumber = Convert.ToInt16(Received[2].Substring(2));
                            LPs[PortNumber - 1].TransferBlockedEvent();
                            LPs[PortNumber - 1].Status = LoadportState.TransBlock;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + Received[2] + " 狀態 " + Received[1]);
                            break;
                    }
                    break;
                    #endregion
                case "Ans":
                    #region Ans
                    switch (Received[1])
                    {
                        case "Version":
                            Version = Received[2];
                            break;
                        case "ToolStatus":    //Ans,Status,Local/Remote,ToolOn/Off
                            ToolControlState TempState;
                            if (!Enum.TryParse<ToolControlState>(Received[2], out TempState))
                            {
                                Log.WriteSystemLog(ModuleName, "機台回報狀態有誤:" + Received[2]);
                                return;
                            }
                            ToolPowerState TempPowerState;
                            if (!Enum.TryParse<ToolPowerState>(Received[3], out TempPowerState))
                            {
                                Log.WriteSystemLog(ModuleName, "機台回報狀態有誤:" + Received[3]);
                                return;
                            }
                            ControlState = TempState;
                            PowerState = TempPowerState;
                            TeachingMode = (Received[4] == "CameraTeachingMode");
                            GetToolStatusReply = true;
                            Log.WriteSystemLog(ModuleName, "機台回報狀態:" + Received[2] + "," + Received[3]);
                            break;
                        case "PortStatus":                            
                            for (int i = 0; i < LPs.Length; i++)
                            {
                                string[] PortStatus = Received[2+i].Split(':');
                                LPs[i].CartPresent = (PortStatus[1] == "Present");
                                LPs[i].CartClamp = (PortStatus[2] == "Clamp");
                                LPs[i].CartStageUp = (PortStatus[3] == "StageUp");
                                LPs[i].CartOpen = (PortStatus[4] == "CartOpen");
                                GTRS_Port.PortProcessState TempPortState;
                                if (!Enum.TryParse<GTRS_Port.PortProcessState>(PortStatus[0], out TempPortState))
                                {
                                    Log.WriteSystemLog(ModuleName, "機台回報Port狀態有誤:" + PortStatus[0]);
                                    return;
                                }
                                LPs[i].ProcessState = TempPortState;
                                if (!LPs[i].CartPresent)
                                {
                                    GTRS_FoupInfo[] PortFoups = (PortNumber == 1) ? P1_Foups : P2_Foups;
                                    foreach (GTRS_FoupInfo Foup in PortFoups)
                                        Foup.CarrierPresent = false;
                                }
                                if (LPs[i].CartStageUp)
                                {
                                    ReadRFID(i + 1);
                                    if (!LPs[i].CartOpen)
                                        CartMonitors[i].State = FoupCartMonitor.MonitorState.MCU_Ready;
                                }
                            }
                            GetToolStatusReply = true;
                            break;
                        case "LayerBoard":
                            //要確認層板是屬於哪一個Port的車子 來的
                            Char[] Present = Received[2].ToCharArray();
                            for(int i=0;i<Present.Length;i++)
                                ShelfBoards[i].Present = (Present[i] == '1');
                            if (!Present.Contains('1'))
                            {
                                ShelfPort = string.Empty;
                                ShelfCartId = string.Empty;
                            }
                            GetToolStatusReply = true;
                            break;
                        case "CartStatus":
                            for (int i = 0; i < LPs.Length; i++)
                            {
                                string[] CartStatus = Received[2 + i].Split(':');
                                if (CartStatus.Length >= 4)
                                    CartMonitors[i].UpdateCartStatus(CartStatus);
                            }
                            GetToolStatusReply = true;
                            break;
                    }
                    #endregion
                    break;
                case "Evt":
                    #region Evt
                    switch ((Tool_EventID)(Convert.ToInt32(Received[1])))
                    {
                        #region ControlState / ProcessState
                        case Tool_EventID.Remote:
                            ControlState = ToolControlState.Remote;
                            Log.WriteSystemLog(ModuleName, "機台狀態切換為Remote");
                            break;
                        case Tool_EventID.Local:
                            ControlState = ToolControlState.Local;
                            Log.WriteSystemLog(ModuleName, "機台狀態切換為Local");
                            break;
                        case Tool_EventID.Init:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].ProcessState = GTRS_Port.PortProcessState.Init;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + PortNumber.ToString() + "狀態轉換為Init");
                            break;
                        case Tool_EventID.Idle:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].ProcessState = GTRS_Port.PortProcessState.Idle;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + PortNumber.ToString() + "狀態轉換為Idle");
                            break;
                        case Tool_EventID.Ready:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].ProcessState = GTRS_Port.PortProcessState.Ready;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + PortNumber.ToString() + "狀態轉換為Ready");
                            break;
                        case Tool_EventID.Running:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].ProcessState = GTRS_Port.PortProcessState.Running;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + PortNumber.ToString() + "狀態轉換為Running");
                            break;
                        case Tool_EventID.Alarm:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].ProcessState = GTRS_Port.PortProcessState.Alarm;
                            Log.WriteSystemLog(ModuleName, "機台 Port" + PortNumber.ToString() + "狀態轉換為Alarm");
                            break;
                        case Tool_EventID.NormalMode:
                            TeachingMode = false;
                            break;
                        case Tool_EventID.CameraTeachingMode:
                            TeachingMode = true;
                            break;
                        #endregion

                        case Tool_EventID.CartPresent:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].CartPresent = true;
                            CmdTransferBlock(PortNumber);
                            break;
                        case Tool_EventID.CartPlaced:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].PlacementCompletedEvent();
                            CmdTransferBlock(PortNumber);
                            ReadRFID_ManualTest(PortNumber, "CART00" + PortNumber.ToString());
                            //ReadRFID(PortNumber);
                            break;
                        case Tool_EventID.CartDock:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].CartDockEvent();
                            if (LPs[PortNumber - 1].TS_CmdRunning)
                            {
                                LPs[PortNumber - 1].Busy = false;
                                LPs[PortNumber - 1].TS_CmdRunning = false;                                
                            }
                            break;
                        case Tool_EventID.CartUnDock:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].CartUnDockEvent();
                            if (LPs[PortNumber - 1].TS_CmdRunning)
                            {
                                LPs[PortNumber - 1].Busy = false;
                                LPs[PortNumber - 1].TS_CmdRunning = false;
                            }
                            break;
                        case Tool_EventID.CartRemoved:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].UnloadCompleteEvent();
                            GTRS_FoupInfo[] PortFoups = (PortNumber == 1) ? P1_Foups : P2_Foups;
                            foreach (GTRS_FoupInfo Foup in PortFoups)
                                Foup.CarrierPresent = false;
                            SendToolActionEvent(ToolActionItem.UnloadComplete, Received[3]);
                            CartMonitors[PortNumber - 1].State = FoupCartMonitor.MonitorState.No_Cart;
                            CmdReadyToLoad(PortNumber);
                            break;
                        case Tool_EventID.CartUp:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].CartStageUp = true;
                            if (LPs[PortNumber - 1].TS_CmdRunning)
                            {
                                LPs[PortNumber - 1].Busy = false;
                                LPs[PortNumber - 1].TS_CmdRunning = false;
                            }
                            CartMonitors[PortNumber - 1].State = FoupCartMonitor.MonitorState.MCU_Ready;
                            break;
                        case Tool_EventID.CartDown:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].CartStageUp = false;
                            if (LPs[PortNumber - 1].TS_CmdRunning)
                            {
                                LPs[PortNumber - 1].Busy = false;
                                LPs[PortNumber - 1].TS_CmdRunning = false;
                            }
                            CartMonitors[PortNumber - 1].State = FoupCartMonitor.MonitorState.No_Cart;
                            break;
                        case Tool_EventID.CartOpen:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].Busy = false;
                            LPs[PortNumber - 1].CartOpenEvent();
                            break;
                        case Tool_EventID.CartClose:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].Busy = false;
                            LPs[PortNumber - 1].CartMapped = false;
                            LPs[PortNumber - 1].CartCloseEvent();
                            break;
                        case Tool_EventID.LoadCompleted:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            string[] LoadVals = Received[4].Split(':');
                            //記錄壓差
                            CartMonitors[PortNumber - 1].State = FoupCartMonitor.MonitorState.MCU_Ready;
                            if (LoadVals.Length >= 4)
                                CartMonitors[PortNumber - 1].UpdateCartStatus(LoadVals);
                            LPs[PortNumber - 1].LoadCompleteEvent(string.Join(",", LoadVals));
                            LPs[PortNumber - 1].Busy = false;
                            break;
                        case Tool_EventID.UnloadCompleted:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            LPs[PortNumber - 1].Busy = false;
                            CmdReadyToUnload(PortNumber);
                            break;
                        case Tool_EventID.CartPressuredCompleted:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            string[] UnloadVals = Received[4].Split(':');
                            //記錄壓差
                            if (UnloadVals.Length >= 4)
                                CartMonitors[PortNumber - 1].UpdateCartStatus(UnloadVals);                            
                            LPs[PortNumber - 1].Busy = false;
                            break;
                        case Tool_EventID.CartRestartCompleted:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            CartMonitors[PortNumber - 1].State = FoupCartMonitor.MonitorState.No_Cart;
                            break;
                        case Tool_EventID.CartPressureReleaseStart:
                            Log.WriteSystemLog(ModuleName, "Cart Pressure Release Start");
                            break;
                        case Tool_EventID.CartPressureReleaseEnd:
                            Log.WriteSystemLog(ModuleName, "Cart Pressure Release End");
                            break;
                        case Tool_EventID.GetMonitorDataStart:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            CartId = "Cart"+ PortNumber + DateTime.Now.ToString("HHmmss"); //LPs[PortNumber - 1].CartId;
                            CartMonitors[PortNumber - 1].StartFileLog(PortNumber, CartId);
                            break;
                        case Tool_EventID.GetMonitorData:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            string LogData = DateTime.Now.ToString("yyyyMMddHHmmss") + "\t" + string.Join(",", Received);
                            CartMonitors[PortNumber - 1].MonitorEvtLog(LogData);
                            break;
                        case Tool_EventID.GetMonitorDataEnd:
                            PortNumber = Convert.ToInt16(Received[3].Substring(2));
                            CartId = "Cart"+ PortNumber + DateTime.Now.ToString("HHmmss"); //LPs[PortNumber - 1].CartId;
                            CartMonitors[PortNumber - 1].EndFileLog(PortNumber, CartId);
                            break;
                        case Tool_EventID.ResetAlarm:
                            Log.WriteSystemLog(ModuleName,ModuleName + " ResetAlarm 完成");
                            break;
                        default:
                            Log.WriteSystemLog(ModuleName,ModuleName + " 回報Unknown Event");
                            break;
                    }
                    #endregion
                    break;
                case "Alm":    // Alm,1010000,Z axis moving error
                    int ALID = Convert.ToInt32(ALID_FoupCartDisconnect) + Convert.ToInt32(Received[1]);
                    SendAlarm(ALID.ToString(), Received[2]);
                    break;
            }
        }
        private void SendCmdThread_Dowork()
        {
            string Cmd;
            while (true)
            {
                Cmd = SendCmdQueue.DeQueue();
                if (!Connect)
                {
                    Log.WriteSystemLog(ModuleName,ModuleName + " is disconnect");
                    continue;
                }
                try
                {
                    Cmd = "~" + Cmd + "@";
                    Log.Write("AML -> Tool", Cmd);
                    ToolSocket.SendData(Cmd);
                    Thread.Sleep(100);
                }
                catch (Exception ex)
                {
                    Log.WriteSystemLog(ModuleName,ModuleName + " Send Data Fail: " + ex.ToString());
                }
            }
        }
        private void CartMonitorEventHandler(FoupCartMonitor.MonitorState Action, int port, string Info)
        {
            switch (Action)
            {
                case FoupCartMonitor.MonitorState.Alarm:
                    Log.WriteSystemLog(ModuleName, "Port" + port + "CartMonitor Error: " + Info);
                    break;
                case FoupCartMonitor.MonitorState.Complete:
                    string filename = Info;
                    Log.WriteSystemLog(ModuleName, "Port" + port + "CartMonitor Complete: " + filename);
                    break;
            }
        }

        public void SocketConnect()
        {
            if (ToolSocket.SckState == ClientState.Connect)
                ToolSocket.Socket_Close();
            ToolSocket.Socket_Connect(Cart_IP, Cart_Port);
        }
        public void SocketDisconnect()
        {
            Connect = false;
            ControlState = ToolControlState.Offline;
            ToolSocket.Socket_Close();
        }
        private void ConnectEvent()
        {
            Connect = true;
            QryVersion();
            QryLayerBoard();
            QryToolStatus();
            QryPortStatus();
            Log.WriteSystemLog("System", ModuleName + " connect successful");
        }
        private void DisconnetEvent()
        {
            Connect = false;
            ControlState = ToolControlState.Offline;
            Log.Write(ModuleName, ModuleName + " disconnect");
            Log.WriteSystemLog(ModuleName, ModuleName + " disconnect");
            SendAlarm(ALID_FoupCartDisconnect, ModuleName + " disconnect");
        }
        private void CloseEvent()
        {
            Connect = false;
            Log.WriteSystemLog("System", "Stop " + ModuleName + " connection");
        }
        private void DataArrivalEvent(string Data)
        {
            string[] Received_data;
            Received_data = Data.ToString().Split(new char[] { '@' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < Received_data.Length; i++)
            {
                if (Received_data[i].StartsWith("~"))
                {
                    if (!Received_data[i].Contains("50002,GetMonitorData"))
                        Log.Write("Tool -> AML", Received_data[i] + "@");
                    try
                    {
                        ToolReceiveHandler(Received_data[i].Substring(1).Split(','));
                    }
                    catch (Exception ex)
                    {
                        Log.Write("Tool -> AML", ex.Message);
                    }
                }
            }
        }
        private void ErrorEvent(string EX)
        {
            Connect = false;
            Log.WriteSystemLog("System", ModuleName + " disconnect:" + EX);
            SendAlarm(ALID_FoupCartDisconnect, ModuleName + " disconnect");
        }

        //=====Tool 指令集=====
        public bool QryVersion()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            SendCmdQueue.EnQueue("Qry,Version");
            Log.WriteSystemLog(ModuleName, "正在取得Tool軟體版本號");
            return true;
        }
        public bool QryToolStatus()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            GetToolStatusReply = false;
            SendCmdQueue.EnQueue("Qry,ToolStatus");
            Log.WriteSystemLog(ModuleName, "正在取得Tool狀態");
            return true;
        }
        public bool QryPortStatus()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            GetToolStatusReply = false;
            SendCmdQueue.EnQueue("Qry,PortStatus");
            Log.WriteSystemLog(ModuleName, "正在取得Tool Port狀態");
            return true;
        }
        public bool QryLayerBoard()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            GetToolStatusReply = false;
            SendCmdQueue.EnQueue("Qry,LayerBoard");
            Log.WriteSystemLog(ModuleName, "正在取得Tool LayerBoard狀態");
            return true;
        }
        public bool QryCartStatus()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            GetToolStatusReply = false;
            SendCmdQueue.EnQueue("Qry,CartStatus");
            Log.WriteSystemLog(ModuleName, "正在取得Tool Cart狀態");
            return true;
        }

        public bool QryLayerBoard_WaitReply()
        {
            GetToolStatusReply = false;
            QryLayerBoard();

            return WaitQryReply(ref GetToolStatusReply);
        }
        private bool WaitQryReply(ref bool Flag)
        {
            int i = 0;
            int timeout = 10;
            int time = timeout * 10;
            while (i < time)
            {
                if (Flag)
                    return true;
                Thread.Sleep(100);
                i++;
            }
            Log.WriteSystemLog(ModuleName, ModuleName + " status/command timeout:" + timeout.ToString() + "s");
            return false;
        }

        public bool CmdInit(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Init指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName,ModuleName + " is NOT Remote 無法接受Init指令");
                return false;
            }
            //LPs[Loadport - 1].Busy = true;
            Log.WriteSystemLog(ModuleName,ModuleName + " LP" + Loadport + "進行原點復歸");
            SendCmdQueue.EnQueue("Cmd,Initial,LP" + Loadport);
            return true;
        }
        public bool CmdRemote()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Remote指令");
                return false;
            }
            Log.WriteSystemLog(ModuleName,ModuleName + "設定為Remote狀態");
            SendCmdQueue.EnQueue("Cmd,Remote");
            return true;
        }
        public bool CmdLocal()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Local指令");
                return false;
            }
            Log.WriteSystemLog(ModuleName,ModuleName + "設定為Local狀態");
            SendCmdQueue.EnQueue("Cmd,Local");
            return true;
        }

        public bool CmdRestart(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Start指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Start指令");
                return false;
            }
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,Restart,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName,ModuleName + " 開始 Restart LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdLoad(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Load指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Load指令");
                return false;
            }
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,Load,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName,ModuleName + " 開始 Load LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdUnload(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Unload指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Unload指令");
                return false;
            }
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,Unload,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName,ModuleName + " 開始 Unload LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdCartOpen(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Load指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Load指令");
                return false;
            }
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,CartOpen,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName,ModuleName + " 開始 CartOpen LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdCartClose(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Load指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Load指令");
                return false;
            }
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,CartClose,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName,ModuleName + " 開始 CartClose LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdCartUp(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Load指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Load指令");
                return false;
            }
            LPs[Loadport - 1].TS_CmdRunning = true;
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,CartUp,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName,ModuleName + " 開始 CartUp LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdCartDown(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Load指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Load指令");
                return false;
            }
            LPs[Loadport - 1].TS_CmdRunning = true;
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,CartDown,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName,ModuleName + " 開始 CartDown LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdCartDock(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Load指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Load指令");
                return false;
            }
            LPs[Loadport - 1].TS_CmdRunning = true;
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,CartDock,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName, ModuleName + " 開始 CartDock LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdCartUnDock(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受Load指令");
                return false;
            }
            if (ControlState != ToolControlState.Remote)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT Remote 無法接受Load指令");
                return false;
            }
            LPs[Loadport - 1].TS_CmdRunning = true;
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,CartUnDock,LP" + Loadport.ToString());
            Log.WriteSystemLog(ModuleName, ModuleName + " 開始 CartUnDock LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdMonitorCalib(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            if (!LPs[Loadport - 1].CartStageUp)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT CartUp 無法接受指令");
                return false;
            }
            string Time = DateTime.Now.ToString("yyyyMMddHHmmss");
            LPs[Loadport - 1].Busy = true;
            SendCmdQueue.EnQueue("Cmd,MonitorCalib,LP" + Loadport.ToString() + "," + Time + "," + AirPressured.ToString().PadLeft(4, '0'));
            Log.WriteSystemLog(ModuleName, ModuleName + " 開始 MonitorCalib LP" + Loadport.ToString() + " 指令");
            return true;
        }
        public bool CmdMonitorFileRead(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令");
                return false;
            }
            if (!LPs[Loadport-1].CartStageUp)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is NOT CartUp 無法接受指令");
                return false;
            }
            SendCmdQueue.EnQueue("Cmd,MonitorFileRead,LP" + Loadport.ToString() );
            Log.WriteSystemLog(ModuleName, ModuleName + " 開始 MonitorFileRead LP" + Loadport.ToString() + " 指令");
            return true;
        }

        public bool CmdResetAlarm()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令動作");
                return false;
            }
            Log.WriteSystemLog(ModuleName, ModuleName + " 執行機台 ResetAlarm");
            SendCmdQueue.EnQueue("Cmd,ResetAlarm");
            return true;
        }
        public bool CmdBuzzAlarm()
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令動作");
                return false;
            }
            Log.WriteSystemLog(ModuleName, ModuleName + " 執行機台 BuzzAlarm");
            SendCmdQueue.EnQueue("Cmd,BuzzAlarm");
            return true;
        }
        public bool CmdReadyToLoad(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令動作");
                return false;
            }
            Log.WriteSystemLog(ModuleName, ModuleName + " 執行機台 CmdReadyToLoad");
            SendCmdQueue.EnQueue("Cmd,ReadyToLoad,LP" + Loadport.ToString());
            return true;
        }
        public bool CmdReadyToUnload(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令動作");
                return false;
            }
            Log.WriteSystemLog(ModuleName, ModuleName + " 執行機台 CmdReadyToUnload");
            SendCmdQueue.EnQueue("Cmd,ReadyToUnload,LP" + Loadport.ToString());
            return true;
        }
        public bool CmdTransferBlock(int Loadport)
        {
            if (!Connect)
            {
                Log.WriteSystemLog(ModuleName, ModuleName + " is Disconnect 無法接受指令動作");
                return false;
            }
            Log.WriteSystemLog(ModuleName, ModuleName + " 執行機台 CmdTransferblock");
            SendCmdQueue.EnQueue("Cmd,TransferBlock,LP" + Loadport.ToString());
            return true;
        }

        public void ResetAll()
        {
            for (int i = 0; i < LPs.Length; i++)
                LPs[i].Busy = false;
            CmdResetAlarm();
        }
        public void ClearPortBusy(int Loadport)
        {
            LPs[Loadport - 1].Busy = false;
        }
        public void BusyFlash(bool Flash)
        {
            //if (InvokeRequired)
            //    this.Invoke(new MethodInvoker(delegate() { BusyLabel.BackColor = Flash ? Color.Yellow : Color.WhiteSmoke; }));
            //else
            //    BusyLabel.BackColor = Flash ? Color.Yellow : Color.WhiteSmoke;
        }
        public void LockFlash(bool Flash)
        {
            //if (InvokeRequired)
            //    this.Invoke(new MethodInvoker(delegate() { LockLabel.BackColor = Flash ? Color.Yellow : Color.WhiteSmoke; }));
            //else
            //    LockLabel.BackColor = Flash ? Color.LightPink : Color.WhiteSmoke;
        }

        //=====Event=====
        private void SendAlarm(string Code, string Description)
        {
            if (Alarm != null)
                Alarm(Code, Description);
        }
        private void SendEvent(string CEID)
        {
            if (Event != null)
                Event(CEID);
        }
        private void SendEvent(string CEID, string[] SVIDList, string[] ValueList)
        {
            if (EventWithValue != null)
                EventWithValue(CEID, SVIDList, ValueList);
        }
        private void SendToolActionEvent(ToolActionItem action, string foupInfo)
        {
            if (ToolAction != null)
                ToolAction(action, foupInfo);
        }

        //=====Trouble Shooting=====
        public void TroubleShootingBtn(bool visible)
        {
            TsCartBtn.Visible = visible;
        }
        public void TroubleShootingPannel()
        {
            TsCart.Hide();
        }
        private void TsCartBtn_Click(object sender, EventArgs e)
        {
            if (!TsCart.Visible)
            {
                TsCart.Location = new System.Drawing.Point(500, 300);
                TsCart.Show();
            }
            else
                TsCart.Hide();
        }


    }
}
