namespace AML
{
    partial class UI
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置 Managed 資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器
        /// 修改這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UI));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.UI_Icon = new System.Windows.Forms.NotifyIcon(this.components);
            this.VersionLabel = new System.Windows.Forms.Label();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.ButtonSplit = new System.Windows.Forms.SplitContainer();
            this.MainSplit = new System.Windows.Forms.SplitContainer();
            this.ControlModeSplit = new System.Windows.Forms.SplitContainer();
            this.StatusSplit = new System.Windows.Forms.SplitContainer();
            this.SA = new AML.SECSAgent();
            this.SystemLogOnTop = new AML.AML_LogPage();
            this.ToolBarSplit = new System.Windows.Forms.SplitContainer();
            this.SystemPanel = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.LoginSplit = new System.Windows.Forms.SplitContainer();
            this.TSMClogo = new System.Windows.Forms.PictureBox();
            this.LGAccessTab = new System.Windows.Forms.TabControl();
            this.Guest = new System.Windows.Forms.TabPage();
            this.LGLoginMessage = new System.Windows.Forms.Label();
            this.LGLoginGB = new System.Windows.Forms.GroupBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.LGLoginBtn = new System.Windows.Forms.Button();
            this.LGPassword = new System.Windows.Forms.TextBox();
            this.LGAccount = new System.Windows.Forms.TextBox();
            this.LGlogin = new System.Windows.Forms.TabPage();
            this.LGDeleteGB = new System.Windows.Forms.GroupBox();
            this.LGAccountTable = new System.Windows.Forms.DataGridView();
            this.LGDeleteBtn = new System.Windows.Forms.Button();
            this.LGRefresh = new System.Windows.Forms.Button();
            this.AddAccountGB = new System.Windows.Forms.GroupBox();
            this.LGAddMessage = new System.Windows.Forms.Label();
            this.label_Authority = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.LGAddNewAccountBtn = new System.Windows.Forms.Button();
            this.LGAddAuthority = new System.Windows.Forms.ComboBox();
            this.LGAddPassword2 = new System.Windows.Forms.TextBox();
            this.LGAddPassword = new System.Windows.Forms.TextBox();
            this.LGAddAccount = new System.Windows.Forms.TextBox();
            this.LGChangeGB = new System.Windows.Forms.GroupBox();
            this.LGChangePasswordBtn = new System.Windows.Forms.Button();
            this.label31 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.LGChangeNew2 = new System.Windows.Forms.TextBox();
            this.LGChangeNew = new System.Windows.Forms.TextBox();
            this.LGChangeOld = new System.Windows.Forms.TextBox();
            this.LGUserGB = new System.Windows.Forms.GroupBox();
            this.LGLogOutBtn = new System.Windows.Forms.Button();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.LGUserLastLogin = new System.Windows.Forms.Label();
            this.LGUserAccess = new System.Windows.Forms.Label();
            this.LGUserAccount = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabPage();
            this.MonitorSplit1 = new System.Windows.Forms.SplitContainer();
            this.aoiDepthCamera1 = new AML.AoiDepthCamera();
            this.aoiControl1 = new AML.AoiControl();
            this.button2 = new System.Windows.Forms.Button();
            this.GBOperation = new System.Windows.Forms.GroupBox();
            this.BtTeachMode = new System.Windows.Forms.Button();
            this.BtManualRun = new System.Windows.Forms.Button();
            this.BtCycleRun = new System.Windows.Forms.Button();
            this.BtInterrupt = new System.Windows.Forms.Button();
            this.BtContinueRun = new System.Windows.Forms.Button();
            this.BtClearSQL = new System.Windows.Forms.Button();
            this.robotControl1 = new AML.RobotControl();
            this.foupCartStation = new AML.FoupCartStation();
            this.zipStoker = new AML.ZipStoker();
            this.OpTab = new System.Windows.Forms.TabControl();
            this.PageMon = new System.Windows.Forms.TabPage();
            this.grpLoaderCmd = new System.Windows.Forms.GroupBox();
            this.RLWriteIDBtn = new System.Windows.Forms.Button();
            this.txtWriteRFID = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.RLGetCartMarkOffset = new System.Windows.Forms.Button();
            this.RLCloseLidBtn = new System.Windows.Forms.Button();
            this.RLOpenLidBtn = new System.Windows.Forms.Button();
            this.RLUnloadBtn = new System.Windows.Forms.Button();
            this.label42 = new System.Windows.Forms.Label();
            this.RLReadIDBtn = new System.Windows.Forms.Button();
            this.RLLoadBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.RLSelectPort = new System.Windows.Forms.ComboBox();
            this.ProcessingLotTitleLabel = new System.Windows.Forms.Label();
            this.DGV_LotInformation = new System.Windows.Forms.DataGridView();
            this.PageTeach = new System.Windows.Forms.TabPage();
            this.TeachingTab = new System.Windows.Forms.TabControl();
            this.PageCalibCam = new System.Windows.Forms.TabPage();
            this.panel4 = new System.Windows.Forms.Panel();
            this.BtMovCalibPoseEnd = new System.Windows.Forms.Button();
            this.DGV_RobotPoses = new System.Windows.Forms.DataGridView();
            this.BtMovCalibPose = new System.Windows.Forms.Button();
            this.btnStartGrabCalibImages = new System.Windows.Forms.Button();
            this.lblRobotPoseTitle = new System.Windows.Forms.Label();
            this.GB_CameraCalib = new System.Windows.Forms.GroupBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.picCameraView = new System.Windows.Forms.PictureBox();
            this.AoiVersionLabel = new System.Windows.Forms.Label();
            this.lblAoiVersionTitle = new System.Windows.Forms.Label();
            this.btnDetectCalibPlate = new System.Windows.Forms.Button();
            this.btnDetectAM = new System.Windows.Forms.Button();
            this.panCamManual = new System.Windows.Forms.Panel();
            this.btnLightOff = new System.Windows.Forms.Button();
            this.btnLightOn = new System.Windows.Forms.Button();
            this.btnInfo = new System.Windows.Forms.Button();
            this.btnGrab = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnOpenImageFolder = new System.Windows.Forms.Button();
            this.BtnSetCamera = new System.Windows.Forms.Button();
            this.comCameraList = new System.Windows.Forms.ComboBox();
            this.lblCameraListTitle = new System.Windows.Forms.Label();
            this.PageRobotTeach = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblPresent = new System.Windows.Forms.Label();
            this.lblPlacement = new System.Windows.Forms.Label();
            this.lblTrigger = new System.Windows.Forms.Label();
            this.lblLock = new System.Windows.Forms.Label();
            this.lblClamp = new System.Windows.Forms.Label();
            this.IO_PS = new System.Windows.Forms.PictureBox();
            this.IO_PL = new System.Windows.Forms.PictureBox();
            this.IO_Trigger = new System.Windows.Forms.PictureBox();
            this.IO_Lock = new System.Windows.Forms.PictureBox();
            this.IO_Clamp = new System.Windows.Forms.PictureBox();
            this.panRobotTeachBtns = new System.Windows.Forms.Panel();
            this.btnTeachUnclamp = new System.Windows.Forms.Button();
            this.btnTeachGet = new System.Windows.Forms.Button();
            this.btnTeachTrigger = new System.Windows.Forms.Button();
            this.btnResetError = new System.Windows.Forms.Button();
            this.btnRunMotion = new System.Windows.Forms.Button();
            this.btnTeachClamp = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.TB_CurrentRz = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.TB_CurrentRy = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.TB_CurrentRx = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.TB_CurrentZ = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.TB_CurrentY = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.TB_CurrentX = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.btnSendRobotCmd = new System.Windows.Forms.Button();
            this.txtCmdRobotStr = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnReadRecordPose = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.listJogMotion = new System.Windows.Forms.ListBox();
            this.CB_MoveType = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.BtnCW = new System.Windows.Forms.Button();
            this.CB_PointLineType = new System.Windows.Forms.ComboBox();
            this.BtnZplus = new System.Windows.Forms.Button();
            this.BtnYplus = new System.Windows.Forms.Button();
            this.BtnCCW = new System.Windows.Forms.Button();
            this.BtnXplus = new System.Windows.Forms.Button();
            this.BtnXminus = new System.Windows.Forms.Button();
            this.BtnYminus = new System.Windows.Forms.Button();
            this.BtnZminus = new System.Windows.Forms.Button();
            this.lblJogMotionTitle = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.CB_SourceIndex = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.TB_PoseRz = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TB_PoseRy = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TB_PoseRx = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.TB_PoseZ = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TB_PoseY = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TB_PoseX = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnSaveCurrentPose = new System.Windows.Forms.Button();
            this.btnTeachStart = new System.Windows.Forms.Button();
            this.CB_SourceModule = new System.Windows.Forms.ComboBox();
            this.lblMouduleStage = new System.Windows.Forms.Label();
            this.BtRunLot = new System.Windows.Forms.Button();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.LogSplit = new System.Windows.Forms.SplitContainer();
            this.LogListSplit = new System.Windows.Forms.SplitContainer();
            this.LogOpenFolderBtn = new System.Windows.Forms.Button();
            this.LogRefreshBtn = new System.Windows.Forms.Button();
            this.GB_LogDataLoad = new System.Windows.Forms.GroupBox();
            this.HistorylogEnd = new System.Windows.Forms.DateTimePicker();
            this.HistorylogStart = new System.Windows.Forms.DateTimePicker();
            this.LabelLogDueDate = new System.Windows.Forms.Label();
            this.LabelLogDateFrom = new System.Windows.Forms.Label();
            this.LogTree = new System.Windows.Forms.TreeView();
            this.Log = new AML.AML_LogTab();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.HistorySplit = new System.Windows.Forms.SplitContainer();
            this.GB_QryWaferINFO = new System.Windows.Forms.GroupBox();
            this.HistoryQryEnd = new System.Windows.Forms.DateTimePicker();
            this.HistoryQryCJID = new System.Windows.Forms.TextBox();
            this.HistoryQryCID = new System.Windows.Forms.TextBox();
            this.HistoryQryStart = new System.Windows.Forms.DateTimePicker();
            this.HistoryQryLotID = new System.Windows.Forms.TextBox();
            this.LabelDueDate = new System.Windows.Forms.Label();
            this.LabelLotID = new System.Windows.Forms.Label();
            this.LabelDateFrom = new System.Windows.Forms.Label();
            this.LabelCJID = new System.Windows.Forms.Label();
            this.HistoryQueryBtn = new System.Windows.Forms.Button();
            this.LabelCarrierID = new System.Windows.Forms.Label();
            this.HistoryBoatInfo = new System.Windows.Forms.DataGridView();
            this.tabSetting = new System.Windows.Forms.TabPage();
            this.SettingSplit = new System.Windows.Forms.SplitContainer();
            this.BG_ConnectionSetting = new System.Windows.Forms.GroupBox();
            this.BtDisconnect = new System.Windows.Forms.Button();
            this.BtReconnect = new System.Windows.Forms.Button();
            this.ConnectSelect = new System.Windows.Forms.ComboBox();
            this.BG_SECSSetting = new System.Windows.Forms.GroupBox();
            this.BtLocal = new System.Windows.Forms.Button();
            this.BtRemote = new System.Windows.Forms.Button();
            this.Core = new AML.CoreControl();
            this.tabAbout = new System.Windows.Forms.TabPage();
            this.AboutSplit = new System.Windows.Forms.SplitContainer();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.AboutEFEMManual = new System.Windows.Forms.Button();
            this.AboutToolManual = new System.Windows.Forms.Button();
            this.AboutUIManual = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.AboutMessage = new System.Windows.Forms.TextBox();
            this.TimeSplit = new System.Windows.Forms.SplitContainer();
            this.ShowTime = new System.Windows.Forms.TextBox();
            this.LOGOSplit = new System.Windows.Forms.SplitContainer();
            this.TopRightLogo = new System.Windows.Forms.Panel();
            this.AMLLogo = new System.Windows.Forms.PictureBox();
            this.BtExit = new System.Windows.Forms.Button();
            this.BtAbout = new System.Windows.Forms.Button();
            this.BtLogin = new System.Windows.Forms.Button();
            this.BtSetting = new System.Windows.Forms.Button();
            this.BtHistory = new System.Windows.Forms.Button();
            this.BtLog = new System.Windows.Forms.Button();
            this.BtOperation = new System.Windows.Forms.Button();
            this.BtMonitor = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ButtonSplit)).BeginInit();
            this.ButtonSplit.Panel1.SuspendLayout();
            this.ButtonSplit.Panel2.SuspendLayout();
            this.ButtonSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MainSplit)).BeginInit();
            this.MainSplit.Panel1.SuspendLayout();
            this.MainSplit.Panel2.SuspendLayout();
            this.MainSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ControlModeSplit)).BeginInit();
            this.ControlModeSplit.Panel1.SuspendLayout();
            this.ControlModeSplit.Panel2.SuspendLayout();
            this.ControlModeSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.StatusSplit)).BeginInit();
            this.StatusSplit.Panel2.SuspendLayout();
            this.StatusSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ToolBarSplit)).BeginInit();
            this.ToolBarSplit.Panel1.SuspendLayout();
            this.ToolBarSplit.Panel2.SuspendLayout();
            this.ToolBarSplit.SuspendLayout();
            this.SystemPanel.SuspendLayout();
            this.tabLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LoginSplit)).BeginInit();
            this.LoginSplit.Panel1.SuspendLayout();
            this.LoginSplit.Panel2.SuspendLayout();
            this.LoginSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TSMClogo)).BeginInit();
            this.LGAccessTab.SuspendLayout();
            this.Guest.SuspendLayout();
            this.LGLoginGB.SuspendLayout();
            this.LGlogin.SuspendLayout();
            this.LGDeleteGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LGAccountTable)).BeginInit();
            this.AddAccountGB.SuspendLayout();
            this.LGChangeGB.SuspendLayout();
            this.LGUserGB.SuspendLayout();
            this.tabMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MonitorSplit1)).BeginInit();
            this.MonitorSplit1.Panel1.SuspendLayout();
            this.MonitorSplit1.Panel2.SuspendLayout();
            this.MonitorSplit1.SuspendLayout();
            this.GBOperation.SuspendLayout();
            this.OpTab.SuspendLayout();
            this.PageMon.SuspendLayout();
            this.grpLoaderCmd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_LotInformation)).BeginInit();
            this.PageTeach.SuspendLayout();
            this.TeachingTab.SuspendLayout();
            this.PageCalibCam.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_RobotPoses)).BeginInit();
            this.GB_CameraCalib.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraView)).BeginInit();
            this.panCamManual.SuspendLayout();
            this.PageRobotTeach.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IO_PS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_PL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_Trigger)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_Lock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_Clamp)).BeginInit();
            this.panRobotTeachBtns.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogSplit)).BeginInit();
            this.LogSplit.Panel1.SuspendLayout();
            this.LogSplit.Panel2.SuspendLayout();
            this.LogSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogListSplit)).BeginInit();
            this.LogListSplit.Panel1.SuspendLayout();
            this.LogListSplit.Panel2.SuspendLayout();
            this.LogListSplit.SuspendLayout();
            this.GB_LogDataLoad.SuspendLayout();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistorySplit)).BeginInit();
            this.HistorySplit.Panel1.SuspendLayout();
            this.HistorySplit.Panel2.SuspendLayout();
            this.HistorySplit.SuspendLayout();
            this.GB_QryWaferINFO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistoryBoatInfo)).BeginInit();
            this.tabSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SettingSplit)).BeginInit();
            this.SettingSplit.Panel1.SuspendLayout();
            this.SettingSplit.Panel2.SuspendLayout();
            this.SettingSplit.SuspendLayout();
            this.BG_ConnectionSetting.SuspendLayout();
            this.BG_SECSSetting.SuspendLayout();
            this.tabAbout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AboutSplit)).BeginInit();
            this.AboutSplit.Panel1.SuspendLayout();
            this.AboutSplit.Panel2.SuspendLayout();
            this.AboutSplit.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TimeSplit)).BeginInit();
            this.TimeSplit.Panel1.SuspendLayout();
            this.TimeSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LOGOSplit)).BeginInit();
            this.LOGOSplit.Panel1.SuspendLayout();
            this.LOGOSplit.Panel2.SuspendLayout();
            this.LOGOSplit.SuspendLayout();
            this.TopRightLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AMLLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // UI_Icon
            // 
            this.UI_Icon.Icon = ((System.Drawing.Icon)(resources.GetObject("UI_Icon.Icon")));
            this.UI_Icon.Text = "AML UI";
            this.UI_Icon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.UI_Icon_MouseDoubleClick);
            // 
            // VersionLabel
            // 
            this.VersionLabel.AutoSize = true;
            this.VersionLabel.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.VersionLabel.Location = new System.Drawing.Point(12, 75);
            this.VersionLabel.Name = "VersionLabel";
            this.VersionLabel.Size = new System.Drawing.Size(150, 20);
            this.VersionLabel.TabIndex = 9;
            this.VersionLabel.Text = "Ver.0.0.20220318.0";
            // 
            // Timer1
            // 
            this.Timer1.Interval = 1000;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // ButtonSplit
            // 
            this.ButtonSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ButtonSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ButtonSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.ButtonSplit.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ButtonSplit.IsSplitterFixed = true;
            this.ButtonSplit.Location = new System.Drawing.Point(0, 0);
            this.ButtonSplit.Name = "ButtonSplit";
            // 
            // ButtonSplit.Panel1
            // 
            this.ButtonSplit.Panel1.Controls.Add(this.MainSplit);
            // 
            // ButtonSplit.Panel2
            // 
            this.ButtonSplit.Panel2.Controls.Add(this.LOGOSplit);
            this.ButtonSplit.Size = new System.Drawing.Size(1920, 1100);
            this.ButtonSplit.SplitterDistance = 1750;
            this.ButtonSplit.TabIndex = 9;
            // 
            // MainSplit
            // 
            this.MainSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.MainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.MainSplit.IsSplitterFixed = true;
            this.MainSplit.Location = new System.Drawing.Point(0, 0);
            this.MainSplit.Name = "MainSplit";
            this.MainSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // MainSplit.Panel1
            // 
            this.MainSplit.Panel1.Controls.Add(this.ControlModeSplit);
            // 
            // MainSplit.Panel2
            // 
            this.MainSplit.Panel2.Controls.Add(this.ToolBarSplit);
            this.MainSplit.Size = new System.Drawing.Size(1750, 1100);
            this.MainSplit.SplitterDistance = 120;
            this.MainSplit.TabIndex = 9;
            // 
            // ControlModeSplit
            // 
            this.ControlModeSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ControlModeSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ControlModeSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.ControlModeSplit.IsSplitterFixed = true;
            this.ControlModeSplit.Location = new System.Drawing.Point(0, 0);
            this.ControlModeSplit.Name = "ControlModeSplit";
            // 
            // ControlModeSplit.Panel1
            // 
            this.ControlModeSplit.Panel1.Controls.Add(this.StatusSplit);
            // 
            // ControlModeSplit.Panel2
            // 
            this.ControlModeSplit.Panel2.Controls.Add(this.SystemLogOnTop);
            this.ControlModeSplit.Size = new System.Drawing.Size(1750, 120);
            this.ControlModeSplit.SplitterDistance = 302;
            this.ControlModeSplit.TabIndex = 0;
            // 
            // StatusSplit
            // 
            this.StatusSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.StatusSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StatusSplit.Location = new System.Drawing.Point(0, 0);
            this.StatusSplit.Name = "StatusSplit";
            this.StatusSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // StatusSplit.Panel2
            // 
            this.StatusSplit.Panel2.Controls.Add(this.SA);
            this.StatusSplit.Size = new System.Drawing.Size(302, 120);
            this.StatusSplit.SplitterDistance = 62;
            this.StatusSplit.TabIndex = 0;
            // 
            // SA
            // 
            this.SA.Connect = false;
            this.SA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SA.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.SA.Location = new System.Drawing.Point(0, 0);
            this.SA.Margin = new System.Windows.Forms.Padding(5);
            this.SA.Name = "SA";
            this.SA.Size = new System.Drawing.Size(298, 50);
            this.SA.State = AML.SECSAgent.SECSState.Offline;
            this.SA.TabIndex = 0;
            // 
            // SystemLogOnTop
            // 
            this.SystemLogOnTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SystemLogOnTop.FolderLimit = 30;
            this.SystemLogOnTop.FolderPath = null;
            this.SystemLogOnTop.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.SystemLogOnTop.Location = new System.Drawing.Point(0, 0);
            this.SystemLogOnTop.LogLimit = 200;
            this.SystemLogOnTop.LogName = "System";
            this.SystemLogOnTop.Margin = new System.Windows.Forms.Padding(365972);
            this.SystemLogOnTop.Name = "SystemLogOnTop";
            this.SystemLogOnTop.SimpleTime = false;
            this.SystemLogOnTop.Size = new System.Drawing.Size(1440, 116);
            this.SystemLogOnTop.TabIndex = 0;
            this.SystemLogOnTop.Text = "";
            this.SystemLogOnTop.WriteLogFile = false;
            // 
            // ToolBarSplit
            // 
            this.ToolBarSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ToolBarSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ToolBarSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.ToolBarSplit.IsSplitterFixed = true;
            this.ToolBarSplit.Location = new System.Drawing.Point(0, 0);
            this.ToolBarSplit.Name = "ToolBarSplit";
            this.ToolBarSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // ToolBarSplit.Panel1
            // 
            this.ToolBarSplit.Panel1.Controls.Add(this.SystemPanel);
            // 
            // ToolBarSplit.Panel2
            // 
            this.ToolBarSplit.Panel2.Controls.Add(this.TimeSplit);
            this.ToolBarSplit.Size = new System.Drawing.Size(1750, 976);
            this.ToolBarSplit.SplitterDistance = 942;
            this.ToolBarSplit.TabIndex = 0;
            // 
            // SystemPanel
            // 
            this.SystemPanel.Controls.Add(this.tabLogin);
            this.SystemPanel.Controls.Add(this.tabMain);
            this.SystemPanel.Controls.Add(this.tabLog);
            this.SystemPanel.Controls.Add(this.tabHistory);
            this.SystemPanel.Controls.Add(this.tabSetting);
            this.SystemPanel.Controls.Add(this.tabAbout);
            this.SystemPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SystemPanel.ItemSize = new System.Drawing.Size(100, 29);
            this.SystemPanel.Location = new System.Drawing.Point(0, 0);
            this.SystemPanel.Multiline = true;
            this.SystemPanel.Name = "SystemPanel";
            this.SystemPanel.SelectedIndex = 0;
            this.SystemPanel.ShowToolTips = true;
            this.SystemPanel.Size = new System.Drawing.Size(1746, 938);
            this.SystemPanel.TabIndex = 4;
            this.SystemPanel.TabStop = false;
            // 
            // tabLogin
            // 
            this.tabLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabLogin.Controls.Add(this.LoginSplit);
            this.tabLogin.Location = new System.Drawing.Point(4, 33);
            this.tabLogin.Name = "tabLogin";
            this.tabLogin.Padding = new System.Windows.Forms.Padding(3);
            this.tabLogin.Size = new System.Drawing.Size(1738, 901);
            this.tabLogin.TabIndex = 4;
            this.tabLogin.Text = "Login";
            // 
            // LoginSplit
            // 
            this.LoginSplit.CausesValidation = false;
            this.LoginSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginSplit.IsSplitterFixed = true;
            this.LoginSplit.Location = new System.Drawing.Point(3, 3);
            this.LoginSplit.Name = "LoginSplit";
            // 
            // LoginSplit.Panel1
            // 
            this.LoginSplit.Panel1.Controls.Add(this.TSMClogo);
            // 
            // LoginSplit.Panel2
            // 
            this.LoginSplit.Panel2.Controls.Add(this.LGAccessTab);
            this.LoginSplit.Size = new System.Drawing.Size(1732, 895);
            this.LoginSplit.SplitterDistance = 800;
            this.LoginSplit.TabIndex = 5;
            this.LoginSplit.TabStop = false;
            // 
            // TSMClogo
            // 
            this.TSMClogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TSMClogo.Image = ((System.Drawing.Image)(resources.GetObject("TSMClogo.Image")));
            this.TSMClogo.Location = new System.Drawing.Point(21, 85);
            this.TSMClogo.Name = "TSMClogo";
            this.TSMClogo.Size = new System.Drawing.Size(783, 670);
            this.TSMClogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.TSMClogo.TabIndex = 6;
            this.TSMClogo.TabStop = false;
            // 
            // LGAccessTab
            // 
            this.LGAccessTab.Controls.Add(this.Guest);
            this.LGAccessTab.Controls.Add(this.LGlogin);
            this.LGAccessTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LGAccessTab.Location = new System.Drawing.Point(0, 0);
            this.LGAccessTab.Name = "LGAccessTab";
            this.LGAccessTab.SelectedIndex = 0;
            this.LGAccessTab.Size = new System.Drawing.Size(928, 895);
            this.LGAccessTab.TabIndex = 5;
            // 
            // Guest
            // 
            this.Guest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.Guest.Controls.Add(this.LGLoginMessage);
            this.Guest.Controls.Add(this.LGLoginGB);
            this.Guest.Location = new System.Drawing.Point(4, 29);
            this.Guest.Name = "Guest";
            this.Guest.Padding = new System.Windows.Forms.Padding(3);
            this.Guest.Size = new System.Drawing.Size(920, 862);
            this.Guest.TabIndex = 0;
            this.Guest.Text = "LGGuest";
            // 
            // LGLoginMessage
            // 
            this.LGLoginMessage.AutoSize = true;
            this.LGLoginMessage.Font = new System.Drawing.Font("微軟正黑體", 16F);
            this.LGLoginMessage.Location = new System.Drawing.Point(289, 171);
            this.LGLoginMessage.Name = "LGLoginMessage";
            this.LGLoginMessage.Size = new System.Drawing.Size(166, 28);
            this.LGLoginMessage.TabIndex = 5;
            this.LGLoginMessage.Text = "Login message";
            // 
            // LGLoginGB
            // 
            this.LGLoginGB.Controls.Add(this.label24);
            this.LGLoginGB.Controls.Add(this.label23);
            this.LGLoginGB.Controls.Add(this.LGLoginBtn);
            this.LGLoginGB.Controls.Add(this.LGPassword);
            this.LGLoginGB.Controls.Add(this.LGAccount);
            this.LGLoginGB.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGLoginGB.Location = new System.Drawing.Point(285, 236);
            this.LGLoginGB.Name = "LGLoginGB";
            this.LGLoginGB.Size = new System.Drawing.Size(414, 235);
            this.LGLoginGB.TabIndex = 4;
            this.LGLoginGB.TabStop = false;
            this.LGLoginGB.Text = "Account";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label24.Location = new System.Drawing.Point(23, 103);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(80, 20);
            this.label24.TabIndex = 3;
            this.label24.Text = "Password";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label23.Location = new System.Drawing.Point(23, 39);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(93, 20);
            this.label23.TabIndex = 3;
            this.label23.Text = "User Name";
            // 
            // LGLoginBtn
            // 
            this.LGLoginBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGLoginBtn.Location = new System.Drawing.Point(27, 176);
            this.LGLoginBtn.Name = "LGLoginBtn";
            this.LGLoginBtn.Size = new System.Drawing.Size(364, 34);
            this.LGLoginBtn.TabIndex = 3;
            this.LGLoginBtn.Text = "Login";
            this.LGLoginBtn.UseVisualStyleBackColor = true;
            this.LGLoginBtn.Click += new System.EventHandler(this.LGLoginBtn_Click);
            // 
            // LGPassword
            // 
            this.LGPassword.AcceptsTab = true;
            this.LGPassword.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGPassword.Location = new System.Drawing.Point(27, 126);
            this.LGPassword.MaxLength = 12;
            this.LGPassword.Name = "LGPassword";
            this.LGPassword.PasswordChar = '*';
            this.LGPassword.Size = new System.Drawing.Size(364, 29);
            this.LGPassword.TabIndex = 2;
            this.LGPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LGPassword_KeyDown);
            // 
            // LGAccount
            // 
            this.LGAccount.AcceptsTab = true;
            this.LGAccount.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGAccount.Location = new System.Drawing.Point(27, 62);
            this.LGAccount.MaxLength = 40;
            this.LGAccount.Name = "LGAccount";
            this.LGAccount.Size = new System.Drawing.Size(364, 29);
            this.LGAccount.TabIndex = 1;
            // 
            // LGlogin
            // 
            this.LGlogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.LGlogin.Controls.Add(this.LGDeleteGB);
            this.LGlogin.Controls.Add(this.AddAccountGB);
            this.LGlogin.Controls.Add(this.LGChangeGB);
            this.LGlogin.Controls.Add(this.LGUserGB);
            this.LGlogin.Location = new System.Drawing.Point(4, 22);
            this.LGlogin.Name = "LGlogin";
            this.LGlogin.Padding = new System.Windows.Forms.Padding(3);
            this.LGlogin.Size = new System.Drawing.Size(920, 869);
            this.LGlogin.TabIndex = 1;
            this.LGlogin.Text = "LGAdmin";
            // 
            // LGDeleteGB
            // 
            this.LGDeleteGB.Controls.Add(this.LGAccountTable);
            this.LGDeleteGB.Controls.Add(this.LGDeleteBtn);
            this.LGDeleteGB.Controls.Add(this.LGRefresh);
            this.LGDeleteGB.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGDeleteGB.Location = new System.Drawing.Point(485, 267);
            this.LGDeleteGB.Name = "LGDeleteGB";
            this.LGDeleteGB.Size = new System.Drawing.Size(369, 263);
            this.LGDeleteGB.TabIndex = 12;
            this.LGDeleteGB.TabStop = false;
            this.LGDeleteGB.Text = "Remove Account";
            // 
            // LGAccountTable
            // 
            this.LGAccountTable.AllowUserToAddRows = false;
            this.LGAccountTable.AllowUserToDeleteRows = false;
            this.LGAccountTable.AllowUserToResizeColumns = false;
            this.LGAccountTable.AllowUserToResizeRows = false;
            this.LGAccountTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.LGAccountTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.LGAccountTable.Location = new System.Drawing.Point(16, 27);
            this.LGAccountTable.MultiSelect = false;
            this.LGAccountTable.Name = "LGAccountTable";
            this.LGAccountTable.RowHeadersVisible = false;
            this.LGAccountTable.RowTemplate.Height = 24;
            this.LGAccountTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.LGAccountTable.Size = new System.Drawing.Size(338, 185);
            this.LGAccountTable.TabIndex = 1;
            // 
            // LGDeleteBtn
            // 
            this.LGDeleteBtn.Location = new System.Drawing.Point(192, 218);
            this.LGDeleteBtn.Name = "LGDeleteBtn";
            this.LGDeleteBtn.Size = new System.Drawing.Size(163, 31);
            this.LGDeleteBtn.TabIndex = 0;
            this.LGDeleteBtn.Text = "Delete Account";
            this.LGDeleteBtn.UseVisualStyleBackColor = true;
            this.LGDeleteBtn.Click += new System.EventHandler(this.LGDeleteBtn_Click);
            // 
            // LGRefresh
            // 
            this.LGRefresh.Location = new System.Drawing.Point(14, 218);
            this.LGRefresh.Name = "LGRefresh";
            this.LGRefresh.Size = new System.Drawing.Size(169, 31);
            this.LGRefresh.TabIndex = 0;
            this.LGRefresh.Text = "Refresh";
            this.LGRefresh.UseVisualStyleBackColor = true;
            this.LGRefresh.Click += new System.EventHandler(this.LGRefresh_Click);
            // 
            // AddAccountGB
            // 
            this.AddAccountGB.Controls.Add(this.LGAddMessage);
            this.AddAccountGB.Controls.Add(this.label_Authority);
            this.AddAccountGB.Controls.Add(this.label27);
            this.AddAccountGB.Controls.Add(this.label26);
            this.AddAccountGB.Controls.Add(this.label25);
            this.AddAccountGB.Controls.Add(this.LGAddNewAccountBtn);
            this.AddAccountGB.Controls.Add(this.LGAddAuthority);
            this.AddAccountGB.Controls.Add(this.LGAddPassword2);
            this.AddAccountGB.Controls.Add(this.LGAddPassword);
            this.AddAccountGB.Controls.Add(this.LGAddAccount);
            this.AddAccountGB.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.AddAccountGB.Location = new System.Drawing.Point(485, 20);
            this.AddAccountGB.Name = "AddAccountGB";
            this.AddAccountGB.Size = new System.Drawing.Size(369, 233);
            this.AddAccountGB.TabIndex = 11;
            this.AddAccountGB.TabStop = false;
            this.AddAccountGB.Text = "Add New Account";
            // 
            // LGAddMessage
            // 
            this.LGAddMessage.AutoSize = true;
            this.LGAddMessage.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGAddMessage.Location = new System.Drawing.Point(12, 204);
            this.LGAddMessage.Name = "LGAddMessage";
            this.LGAddMessage.Size = new System.Drawing.Size(75, 20);
            this.LGAddMessage.TabIndex = 6;
            this.LGAddMessage.Text = "Message";
            // 
            // label_Authority
            // 
            this.label_Authority.AutoSize = true;
            this.label_Authority.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_Authority.Location = new System.Drawing.Point(77, 135);
            this.label_Authority.Name = "label_Authority";
            this.label_Authority.Size = new System.Drawing.Size(80, 20);
            this.label_Authority.TabIndex = 4;
            this.label_Authority.Text = "Authority";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label27.Location = new System.Drawing.Point(12, 100);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(145, 20);
            this.label27.TabIndex = 4;
            this.label27.Text = "Confirm Password";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label26.Location = new System.Drawing.Point(77, 65);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(80, 20);
            this.label26.TabIndex = 4;
            this.label26.Text = "Password";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label25.Location = new System.Drawing.Point(64, 30);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(93, 20);
            this.label25.TabIndex = 4;
            this.label25.Text = "User Name";
            // 
            // LGAddNewAccountBtn
            // 
            this.LGAddNewAccountBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGAddNewAccountBtn.Location = new System.Drawing.Point(15, 165);
            this.LGAddNewAccountBtn.Name = "LGAddNewAccountBtn";
            this.LGAddNewAccountBtn.Size = new System.Drawing.Size(339, 30);
            this.LGAddNewAccountBtn.TabIndex = 5;
            this.LGAddNewAccountBtn.Text = "Add New";
            this.LGAddNewAccountBtn.UseVisualStyleBackColor = true;
            this.LGAddNewAccountBtn.Click += new System.EventHandler(this.LGAddNewAccountBtn_Click);
            // 
            // LGAddAuthority
            // 
            this.LGAddAuthority.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGAddAuthority.FormattingEnabled = true;
            this.LGAddAuthority.Location = new System.Drawing.Point(162, 132);
            this.LGAddAuthority.Name = "LGAddAuthority";
            this.LGAddAuthority.Size = new System.Drawing.Size(192, 28);
            this.LGAddAuthority.TabIndex = 4;
            // 
            // LGAddPassword2
            // 
            this.LGAddPassword2.AcceptsTab = true;
            this.LGAddPassword2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGAddPassword2.Location = new System.Drawing.Point(163, 96);
            this.LGAddPassword2.MaxLength = 12;
            this.LGAddPassword2.Name = "LGAddPassword2";
            this.LGAddPassword2.PasswordChar = '*';
            this.LGAddPassword2.Size = new System.Drawing.Size(191, 29);
            this.LGAddPassword2.TabIndex = 3;
            // 
            // LGAddPassword
            // 
            this.LGAddPassword.AcceptsTab = true;
            this.LGAddPassword.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGAddPassword.Location = new System.Drawing.Point(163, 61);
            this.LGAddPassword.MaxLength = 12;
            this.LGAddPassword.Name = "LGAddPassword";
            this.LGAddPassword.PasswordChar = '*';
            this.LGAddPassword.Size = new System.Drawing.Size(191, 29);
            this.LGAddPassword.TabIndex = 2;
            // 
            // LGAddAccount
            // 
            this.LGAddAccount.AcceptsTab = true;
            this.LGAddAccount.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGAddAccount.Location = new System.Drawing.Point(163, 27);
            this.LGAddAccount.MaxLength = 40;
            this.LGAddAccount.Name = "LGAddAccount";
            this.LGAddAccount.Size = new System.Drawing.Size(191, 29);
            this.LGAddAccount.TabIndex = 1;
            // 
            // LGChangeGB
            // 
            this.LGChangeGB.Controls.Add(this.LGChangePasswordBtn);
            this.LGChangeGB.Controls.Add(this.label31);
            this.LGChangeGB.Controls.Add(this.label30);
            this.LGChangeGB.Controls.Add(this.label29);
            this.LGChangeGB.Controls.Add(this.LGChangeNew2);
            this.LGChangeGB.Controls.Add(this.LGChangeNew);
            this.LGChangeGB.Controls.Add(this.LGChangeOld);
            this.LGChangeGB.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGChangeGB.Location = new System.Drawing.Point(6, 267);
            this.LGChangeGB.Name = "LGChangeGB";
            this.LGChangeGB.Size = new System.Drawing.Size(462, 263);
            this.LGChangeGB.TabIndex = 8;
            this.LGChangeGB.TabStop = false;
            this.LGChangeGB.Text = "Password Modify Tool";
            // 
            // LGChangePasswordBtn
            // 
            this.LGChangePasswordBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGChangePasswordBtn.Location = new System.Drawing.Point(8, 218);
            this.LGChangePasswordBtn.Name = "LGChangePasswordBtn";
            this.LGChangePasswordBtn.Size = new System.Drawing.Size(448, 29);
            this.LGChangePasswordBtn.TabIndex = 7;
            this.LGChangePasswordBtn.Text = "Modify Password";
            this.LGChangePasswordBtn.UseVisualStyleBackColor = true;
            this.LGChangePasswordBtn.Click += new System.EventHandler(this.LGChangePasswordBtn_Click);
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label31.Location = new System.Drawing.Point(8, 124);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(145, 20);
            this.label31.TabIndex = 4;
            this.label31.Text = "Confirm Password";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label30.Location = new System.Drawing.Point(35, 82);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(118, 20);
            this.label30.TabIndex = 4;
            this.label30.Text = "New Password";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label29.Location = new System.Drawing.Point(9, 36);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(144, 20);
            this.label29.TabIndex = 4;
            this.label29.Text = "Original Password";
            // 
            // LGChangeNew2
            // 
            this.LGChangeNew2.AcceptsTab = true;
            this.LGChangeNew2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGChangeNew2.Location = new System.Drawing.Point(162, 121);
            this.LGChangeNew2.MaxLength = 12;
            this.LGChangeNew2.Name = "LGChangeNew2";
            this.LGChangeNew2.PasswordChar = '*';
            this.LGChangeNew2.Size = new System.Drawing.Size(294, 29);
            this.LGChangeNew2.TabIndex = 4;
            // 
            // LGChangeNew
            // 
            this.LGChangeNew.AcceptsTab = true;
            this.LGChangeNew.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGChangeNew.Location = new System.Drawing.Point(162, 77);
            this.LGChangeNew.MaxLength = 12;
            this.LGChangeNew.Name = "LGChangeNew";
            this.LGChangeNew.PasswordChar = '*';
            this.LGChangeNew.Size = new System.Drawing.Size(294, 29);
            this.LGChangeNew.TabIndex = 3;
            // 
            // LGChangeOld
            // 
            this.LGChangeOld.AcceptsTab = true;
            this.LGChangeOld.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGChangeOld.Location = new System.Drawing.Point(162, 33);
            this.LGChangeOld.MaxLength = 12;
            this.LGChangeOld.Name = "LGChangeOld";
            this.LGChangeOld.PasswordChar = '*';
            this.LGChangeOld.Size = new System.Drawing.Size(294, 29);
            this.LGChangeOld.TabIndex = 2;
            // 
            // LGUserGB
            // 
            this.LGUserGB.Controls.Add(this.LGLogOutBtn);
            this.LGUserGB.Controls.Add(this.label33);
            this.LGUserGB.Controls.Add(this.label34);
            this.LGUserGB.Controls.Add(this.LGUserLastLogin);
            this.LGUserGB.Controls.Add(this.LGUserAccess);
            this.LGUserGB.Controls.Add(this.LGUserAccount);
            this.LGUserGB.Controls.Add(this.label32);
            this.LGUserGB.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGUserGB.Location = new System.Drawing.Point(6, 20);
            this.LGUserGB.Name = "LGUserGB";
            this.LGUserGB.Size = new System.Drawing.Size(462, 233);
            this.LGUserGB.TabIndex = 9;
            this.LGUserGB.TabStop = false;
            this.LGUserGB.Text = "User Infomation";
            // 
            // LGLogOutBtn
            // 
            this.LGLogOutBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGLogOutBtn.Location = new System.Drawing.Point(6, 165);
            this.LGLogOutBtn.Name = "LGLogOutBtn";
            this.LGLogOutBtn.Size = new System.Drawing.Size(448, 29);
            this.LGLogOutBtn.TabIndex = 6;
            this.LGLogOutBtn.Text = "Logout as Guest";
            this.LGLogOutBtn.UseVisualStyleBackColor = true;
            this.LGLogOutBtn.Click += new System.EventHandler(this.LGLogOutBtn_Click);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label33.Location = new System.Drawing.Point(41, 73);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(88, 20);
            this.label33.TabIndex = 4;
            this.label33.Text = "Authority :";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label34.Location = new System.Drawing.Point(70, 115);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(59, 20);
            this.label34.TabIndex = 4;
            this.label34.Text = "Login :";
            // 
            // LGUserLastLogin
            // 
            this.LGUserLastLogin.AutoSize = true;
            this.LGUserLastLogin.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGUserLastLogin.Location = new System.Drawing.Point(144, 115);
            this.LGUserLastLogin.Name = "LGUserLastLogin";
            this.LGUserLastLogin.Size = new System.Drawing.Size(46, 20);
            this.LGUserLastLogin.TabIndex = 4;
            this.LGUserLastLogin.Text = "Time";
            // 
            // LGUserAccess
            // 
            this.LGUserAccess.AutoSize = true;
            this.LGUserAccess.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGUserAccess.Location = new System.Drawing.Point(144, 73);
            this.LGUserAccess.Name = "LGUserAccess";
            this.LGUserAccess.Size = new System.Drawing.Size(80, 20);
            this.LGUserAccess.TabIndex = 4;
            this.LGUserAccess.Text = "Authority";
            // 
            // LGUserAccount
            // 
            this.LGUserAccount.AutoSize = true;
            this.LGUserAccount.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LGUserAccount.Location = new System.Drawing.Point(144, 31);
            this.LGUserAccount.Name = "LGUserAccount";
            this.LGUserAccount.Size = new System.Drawing.Size(53, 20);
            this.LGUserAccount.TabIndex = 4;
            this.LGUserAccount.Text = "Guest";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label32.Location = new System.Drawing.Point(78, 31);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(51, 20);
            this.label32.TabIndex = 4;
            this.label32.Text = "User :";
            // 
            // tabMain
            // 
            this.tabMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabMain.Controls.Add(this.MonitorSplit1);
            this.tabMain.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabMain.Location = new System.Drawing.Point(4, 33);
            this.tabMain.Name = "tabMain";
            this.tabMain.Padding = new System.Windows.Forms.Padding(3);
            this.tabMain.Size = new System.Drawing.Size(1738, 901);
            this.tabMain.TabIndex = 0;
            this.tabMain.Text = "Main";
            // 
            // MonitorSplit1
            // 
            this.MonitorSplit1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MonitorSplit1.IsSplitterFixed = true;
            this.MonitorSplit1.Location = new System.Drawing.Point(3, 3);
            this.MonitorSplit1.Name = "MonitorSplit1";
            // 
            // MonitorSplit1.Panel1
            // 
            this.MonitorSplit1.Panel1.Controls.Add(this.aoiDepthCamera1);
            this.MonitorSplit1.Panel1.Controls.Add(this.aoiControl1);
            this.MonitorSplit1.Panel1.Controls.Add(this.button2);
            this.MonitorSplit1.Panel1.Controls.Add(this.GBOperation);
            this.MonitorSplit1.Panel1.Controls.Add(this.robotControl1);
            this.MonitorSplit1.Panel1.Controls.Add(this.foupCartStation);
            this.MonitorSplit1.Panel1.Controls.Add(this.zipStoker);
            // 
            // MonitorSplit1.Panel2
            // 
            this.MonitorSplit1.Panel2.Controls.Add(this.OpTab);
            this.MonitorSplit1.Size = new System.Drawing.Size(1732, 895);
            this.MonitorSplit1.SplitterDistance = 1299;
            this.MonitorSplit1.TabIndex = 7;
            // 
            // aoiDepthCamera1
            // 
            this.aoiDepthCamera1.Connect = false;
            this.aoiDepthCamera1.Location = new System.Drawing.Point(15, 380);
            this.aoiDepthCamera1.Name = "aoiDepthCamera1";
            this.aoiDepthCamera1.Size = new System.Drawing.Size(190, 22);
            this.aoiDepthCamera1.TabIndex = 71;
            // 
            // aoiControl1
            // 
            this.aoiControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aoiControl1.Location = new System.Drawing.Point(9, 6);
            this.aoiControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.aoiControl1.Name = "aoiControl1";
            this.aoiControl1.ProcessState = AML.AoiControl.CameraProcessState.Unknown;
            this.aoiControl1.Size = new System.Drawing.Size(208, 564);
            this.aoiControl1.TabIndex = 69;
            this.aoiControl1.Version = null;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(231, 868);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 70;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // GBOperation
            // 
            this.GBOperation.Controls.Add(this.BtTeachMode);
            this.GBOperation.Controls.Add(this.BtManualRun);
            this.GBOperation.Controls.Add(this.BtCycleRun);
            this.GBOperation.Controls.Add(this.BtInterrupt);
            this.GBOperation.Controls.Add(this.BtContinueRun);
            this.GBOperation.Controls.Add(this.BtClearSQL);
            this.GBOperation.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.GBOperation.Location = new System.Drawing.Point(9, 564);
            this.GBOperation.Name = "GBOperation";
            this.GBOperation.Size = new System.Drawing.Size(208, 281);
            this.GBOperation.TabIndex = 63;
            this.GBOperation.TabStop = false;
            // 
            // BtTeachMode
            // 
            this.BtTeachMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BtTeachMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtTeachMode.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtTeachMode.Location = new System.Drawing.Point(6, 150);
            this.BtTeachMode.Name = "BtTeachMode";
            this.BtTeachMode.Size = new System.Drawing.Size(190, 35);
            this.BtTeachMode.TabIndex = 98;
            this.BtTeachMode.Text = "Cam/Robot Teach";
            this.BtTeachMode.UseVisualStyleBackColor = false;
            this.BtTeachMode.Click += new System.EventHandler(this.BtTeachMode_Click);
            // 
            // BtManualRun
            // 
            this.BtManualRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.BtManualRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtManualRun.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtManualRun.Location = new System.Drawing.Point(6, 19);
            this.BtManualRun.Name = "BtManualRun";
            this.BtManualRun.Size = new System.Drawing.Size(190, 35);
            this.BtManualRun.TabIndex = 96;
            this.BtManualRun.Text = "Manual Run  ";
            this.BtManualRun.UseVisualStyleBackColor = false;
            this.BtManualRun.Visible = false;
            this.BtManualRun.Click += new System.EventHandler(this.RLManualRun_Click);
            // 
            // BtCycleRun
            // 
            this.BtCycleRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.BtCycleRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtCycleRun.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtCycleRun.Location = new System.Drawing.Point(6, 107);
            this.BtCycleRun.Name = "BtCycleRun";
            this.BtCycleRun.Size = new System.Drawing.Size(190, 35);
            this.BtCycleRun.TabIndex = 97;
            this.BtCycleRun.Text = "Cycle Run";
            this.BtCycleRun.UseVisualStyleBackColor = false;
            this.BtCycleRun.Visible = false;
            this.BtCycleRun.Click += new System.EventHandler(this.RLCycleRun_Click);
            // 
            // BtInterrupt
            // 
            this.BtInterrupt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.BtInterrupt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtInterrupt.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtInterrupt.Location = new System.Drawing.Point(6, 237);
            this.BtInterrupt.Name = "BtInterrupt";
            this.BtInterrupt.Size = new System.Drawing.Size(190, 35);
            this.BtInterrupt.TabIndex = 62;
            this.BtInterrupt.Text = "Interrupt";
            this.BtInterrupt.UseVisualStyleBackColor = false;
            this.BtInterrupt.Visible = false;
            this.BtInterrupt.Click += new System.EventHandler(this.BtInterrupt_Click);
            // 
            // BtContinueRun
            // 
            this.BtContinueRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.BtContinueRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtContinueRun.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtContinueRun.Location = new System.Drawing.Point(6, 62);
            this.BtContinueRun.Name = "BtContinueRun";
            this.BtContinueRun.Size = new System.Drawing.Size(190, 35);
            this.BtContinueRun.TabIndex = 60;
            this.BtContinueRun.Text = "Continue Run";
            this.BtContinueRun.UseVisualStyleBackColor = false;
            this.BtContinueRun.Visible = false;
            this.BtContinueRun.Click += new System.EventHandler(this.BtContinueRun_Click);
            // 
            // BtClearSQL
            // 
            this.BtClearSQL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.BtClearSQL.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtClearSQL.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtClearSQL.Location = new System.Drawing.Point(6, 195);
            this.BtClearSQL.Name = "BtClearSQL";
            this.BtClearSQL.Size = new System.Drawing.Size(190, 35);
            this.BtClearSQL.TabIndex = 54;
            this.BtClearSQL.Text = "Clear SQL";
            this.BtClearSQL.UseVisualStyleBackColor = false;
            this.BtClearSQL.Visible = false;
            this.BtClearSQL.Click += new System.EventHandler(this.BtClearSQL_Click);
            // 
            // robotControl1
            // 
            this.robotControl1.AlarmStatus = false;
            this.robotControl1.Busy = false;
            this.robotControl1.Connect = false;
            this.robotControl1.Home = false;
            this.robotControl1.Info = "";
            this.robotControl1.Location = new System.Drawing.Point(619, 480);
            this.robotControl1.Lock = false;
            this.robotControl1.Margin = new System.Windows.Forms.Padding(11, 6, 11, 6);
            this.robotControl1.MovConnect = false;
            this.robotControl1.Name = "robotControl1";
            this.robotControl1.Present = false;
            this.robotControl1.ServoOn = false;
            this.robotControl1.ShowHeartBeat = false;
            this.robotControl1.Size = new System.Drawing.Size(267, 247);
            this.robotControl1.SysConnect = false;
            this.robotControl1.TabIndex = 67;
            this.robotControl1.USonicConnect = false;
            this.robotControl1.Version = null;
            // 
            // foupCartStation
            // 
            this.foupCartStation.Connect = false;
            this.foupCartStation.ControlState = AML.FoupCartStation.ToolControlState.Offline;
            this.foupCartStation.Location = new System.Drawing.Point(221, 232);
            this.foupCartStation.Margin = new System.Windows.Forms.Padding(11, 6, 11, 6);
            this.foupCartStation.Name = "foupCartStation";
            this.foupCartStation.PowerState = AML.FoupCartStation.ToolPowerState.Unknown;
            this.foupCartStation.ShelfCartId = null;
            this.foupCartStation.ShelfPort = null;
            this.foupCartStation.Size = new System.Drawing.Size(1067, 622);
            this.foupCartStation.TabIndex = 66;
            this.foupCartStation.TeachingMode = false;
            this.foupCartStation.Version = null;
            // 
            // zipStoker
            // 
            this.zipStoker.AdamConnect = false;
            this.zipStoker.Connect = false;
            this.zipStoker.ControlState = AML.ZipStoker.ToolControlState.Offline;
            this.zipStoker.Location = new System.Drawing.Point(221, 6);
            this.zipStoker.Margin = new System.Windows.Forms.Padding(11, 6, 11, 6);
            this.zipStoker.Name = "zipStoker";
            this.zipStoker.PlcConnect = false;
            this.zipStoker.ProcessState = AML.ZipStoker.ToolProcessState.Unknown;
            this.zipStoker.Size = new System.Drawing.Size(1067, 236);
            this.zipStoker.TabIndex = 65;
            this.zipStoker.Version = "Unknown";
            // 
            // OpTab
            // 
            this.OpTab.Controls.Add(this.PageMon);
            this.OpTab.Controls.Add(this.PageTeach);
            this.OpTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OpTab.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.OpTab.ItemSize = new System.Drawing.Size(73, 25);
            this.OpTab.Location = new System.Drawing.Point(0, 0);
            this.OpTab.Margin = new System.Windows.Forms.Padding(1);
            this.OpTab.Multiline = true;
            this.OpTab.Name = "OpTab";
            this.OpTab.SelectedIndex = 0;
            this.OpTab.Size = new System.Drawing.Size(429, 895);
            this.OpTab.TabIndex = 6;
            this.OpTab.SelectedIndexChanged += new System.EventHandler(this.OpTab_SelectedIndexChanged);
            // 
            // PageMon
            // 
            this.PageMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageMon.Controls.Add(this.grpLoaderCmd);
            this.PageMon.Controls.Add(this.ProcessingLotTitleLabel);
            this.PageMon.Controls.Add(this.DGV_LotInformation);
            this.PageMon.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.PageMon.Location = new System.Drawing.Point(4, 29);
            this.PageMon.Name = "PageMon";
            this.PageMon.Padding = new System.Windows.Forms.Padding(3);
            this.PageMon.Size = new System.Drawing.Size(421, 862);
            this.PageMon.TabIndex = 0;
            this.PageMon.Text = "Monitor";
            // 
            // grpLoaderCmd
            // 
            this.grpLoaderCmd.Controls.Add(this.RLWriteIDBtn);
            this.grpLoaderCmd.Controls.Add(this.txtWriteRFID);
            this.grpLoaderCmd.Controls.Add(this.button1);
            this.grpLoaderCmd.Controls.Add(this.RLGetCartMarkOffset);
            this.grpLoaderCmd.Controls.Add(this.RLCloseLidBtn);
            this.grpLoaderCmd.Controls.Add(this.RLOpenLidBtn);
            this.grpLoaderCmd.Controls.Add(this.RLUnloadBtn);
            this.grpLoaderCmd.Controls.Add(this.label42);
            this.grpLoaderCmd.Controls.Add(this.RLReadIDBtn);
            this.grpLoaderCmd.Controls.Add(this.RLLoadBtn);
            this.grpLoaderCmd.Controls.Add(this.label2);
            this.grpLoaderCmd.Controls.Add(this.RLSelectPort);
            this.grpLoaderCmd.Location = new System.Drawing.Point(18, 2);
            this.grpLoaderCmd.Name = "grpLoaderCmd";
            this.grpLoaderCmd.Size = new System.Drawing.Size(397, 311);
            this.grpLoaderCmd.TabIndex = 91;
            this.grpLoaderCmd.TabStop = false;
            // 
            // RLWriteIDBtn
            // 
            this.RLWriteIDBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RLWriteIDBtn.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.RLWriteIDBtn.Location = new System.Drawing.Point(206, 269);
            this.RLWriteIDBtn.Name = "RLWriteIDBtn";
            this.RLWriteIDBtn.Size = new System.Drawing.Size(180, 34);
            this.RLWriteIDBtn.TabIndex = 52;
            this.RLWriteIDBtn.Text = "Write Carrier ID";
            this.RLWriteIDBtn.UseVisualStyleBackColor = true;
            this.RLWriteIDBtn.Click += new System.EventHandler(this.RLWriteIDBtn_Click);
            // 
            // txtWriteRFID
            // 
            this.txtWriteRFID.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.txtWriteRFID.Location = new System.Drawing.Point(10, 273);
            this.txtWriteRFID.Name = "txtWriteRFID";
            this.txtWriteRFID.Size = new System.Drawing.Size(180, 29);
            this.txtWriteRFID.TabIndex = 51;
            this.txtWriteRFID.Text = "寫入FOUP ID";
            this.txtWriteRFID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.button1.Location = new System.Drawing.Point(10, 185);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(377, 34);
            this.button1.TabIndex = 50;
            this.button1.Text = "Grab Golden Cart Mark Image";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnGetInitMarkImage_Click);
            // 
            // RLGetCartMarkOffset
            // 
            this.RLGetCartMarkOffset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RLGetCartMarkOffset.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.RLGetCartMarkOffset.Location = new System.Drawing.Point(10, 227);
            this.RLGetCartMarkOffset.Name = "RLGetCartMarkOffset";
            this.RLGetCartMarkOffset.Size = new System.Drawing.Size(377, 34);
            this.RLGetCartMarkOffset.TabIndex = 49;
            this.RLGetCartMarkOffset.Text = "Grab Current Cart Mark Offset";
            this.RLGetCartMarkOffset.UseVisualStyleBackColor = true;
            this.RLGetCartMarkOffset.Click += new System.EventHandler(this.RLGetCartMarkOffset_Click);
            // 
            // RLCloseLidBtn
            // 
            this.RLCloseLidBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RLCloseLidBtn.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.RLCloseLidBtn.Location = new System.Drawing.Point(207, 144);
            this.RLCloseLidBtn.Name = "RLCloseLidBtn";
            this.RLCloseLidBtn.Size = new System.Drawing.Size(180, 34);
            this.RLCloseLidBtn.TabIndex = 47;
            this.RLCloseLidBtn.Text = "Cart Close";
            this.RLCloseLidBtn.UseVisualStyleBackColor = true;
            this.RLCloseLidBtn.Click += new System.EventHandler(this.RLCloseLidBtn_Click);
            // 
            // RLOpenLidBtn
            // 
            this.RLOpenLidBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RLOpenLidBtn.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.RLOpenLidBtn.Location = new System.Drawing.Point(10, 144);
            this.RLOpenLidBtn.Name = "RLOpenLidBtn";
            this.RLOpenLidBtn.Size = new System.Drawing.Size(180, 34);
            this.RLOpenLidBtn.TabIndex = 48;
            this.RLOpenLidBtn.Text = "Cart Open";
            this.RLOpenLidBtn.UseVisualStyleBackColor = true;
            this.RLOpenLidBtn.Click += new System.EventHandler(this.RLOpenLidBtn_Click);
            // 
            // RLUnloadBtn
            // 
            this.RLUnloadBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RLUnloadBtn.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.RLUnloadBtn.Location = new System.Drawing.Point(207, 102);
            this.RLUnloadBtn.Name = "RLUnloadBtn";
            this.RLUnloadBtn.Size = new System.Drawing.Size(180, 34);
            this.RLUnloadBtn.TabIndex = 44;
            this.RLUnloadBtn.Text = "Unload";
            this.RLUnloadBtn.UseVisualStyleBackColor = true;
            this.RLUnloadBtn.Click += new System.EventHandler(this.RLUnloadBtn_Click);
            // 
            // label42
            // 
            this.label42.BackColor = System.Drawing.Color.Black;
            this.label42.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label42.ForeColor = System.Drawing.Color.Yellow;
            this.label42.Location = new System.Drawing.Point(10, 20);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(377, 31);
            this.label42.TabIndex = 22;
            this.label42.Text = "Loader Command";
            this.label42.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RLReadIDBtn
            // 
            this.RLReadIDBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RLReadIDBtn.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.RLReadIDBtn.Location = new System.Drawing.Point(207, 60);
            this.RLReadIDBtn.Name = "RLReadIDBtn";
            this.RLReadIDBtn.Size = new System.Drawing.Size(180, 34);
            this.RLReadIDBtn.TabIndex = 45;
            this.RLReadIDBtn.Text = "Read Carrier ID";
            this.RLReadIDBtn.UseVisualStyleBackColor = true;
            this.RLReadIDBtn.Click += new System.EventHandler(this.RLReadIDBtn_Click);
            // 
            // RLLoadBtn
            // 
            this.RLLoadBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RLLoadBtn.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.RLLoadBtn.Location = new System.Drawing.Point(10, 101);
            this.RLLoadBtn.Name = "RLLoadBtn";
            this.RLLoadBtn.Size = new System.Drawing.Size(180, 34);
            this.RLLoadBtn.TabIndex = 46;
            this.RLLoadBtn.Text = "Load";
            this.RLLoadBtn.UseVisualStyleBackColor = true;
            this.RLLoadBtn.Click += new System.EventHandler(this.RLLoadBtn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.label2.Location = new System.Drawing.Point(8, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 20);
            this.label2.TabIndex = 43;
            this.label2.Text = "Port:";
            // 
            // RLSelectPort
            // 
            this.RLSelectPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RLSelectPort.Font = new System.Drawing.Font("微軟正黑體", 14F);
            this.RLSelectPort.FormattingEnabled = true;
            this.RLSelectPort.Location = new System.Drawing.Point(55, 60);
            this.RLSelectPort.Name = "RLSelectPort";
            this.RLSelectPort.Size = new System.Drawing.Size(133, 32);
            this.RLSelectPort.TabIndex = 42;
            // 
            // ProcessingLotTitleLabel
            // 
            this.ProcessingLotTitleLabel.AutoSize = true;
            this.ProcessingLotTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProcessingLotTitleLabel.Location = new System.Drawing.Point(22, 526);
            this.ProcessingLotTitleLabel.Name = "ProcessingLotTitleLabel";
            this.ProcessingLotTitleLabel.Size = new System.Drawing.Size(151, 20);
            this.ProcessingLotTitleLabel.TabIndex = 66;
            this.ProcessingLotTitleLabel.Text = "Processing Lot  List:";
            // 
            // DGV_LotInformation
            // 
            this.DGV_LotInformation.AllowUserToAddRows = false;
            this.DGV_LotInformation.AllowUserToDeleteRows = false;
            this.DGV_LotInformation.AllowUserToResizeRows = false;
            this.DGV_LotInformation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_LotInformation.Location = new System.Drawing.Point(26, 555);
            this.DGV_LotInformation.Name = "DGV_LotInformation";
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.DGV_LotInformation.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DGV_LotInformation.RowTemplate.Height = 24;
            this.DGV_LotInformation.Size = new System.Drawing.Size(378, 335);
            this.DGV_LotInformation.TabIndex = 64;
            // 
            // PageTeach
            // 
            this.PageTeach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageTeach.Controls.Add(this.TeachingTab);
            this.PageTeach.Controls.Add(this.BtRunLot);
            this.PageTeach.Location = new System.Drawing.Point(4, 29);
            this.PageTeach.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.PageTeach.Name = "PageTeach";
            this.PageTeach.Padding = new System.Windows.Forms.Padding(3);
            this.PageTeach.Size = new System.Drawing.Size(421, 862);
            this.PageTeach.TabIndex = 1;
            this.PageTeach.Text = "TeachMode";
            // 
            // TeachingTab
            // 
            this.TeachingTab.Controls.Add(this.PageCalibCam);
            this.TeachingTab.Controls.Add(this.PageRobotTeach);
            this.TeachingTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TeachingTab.ItemSize = new System.Drawing.Size(205, 25);
            this.TeachingTab.Location = new System.Drawing.Point(3, 3);
            this.TeachingTab.Name = "TeachingTab";
            this.TeachingTab.SelectedIndex = 0;
            this.TeachingTab.Size = new System.Drawing.Size(415, 856);
            this.TeachingTab.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.TeachingTab.TabIndex = 64;
            this.TeachingTab.SelectedIndexChanged += new System.EventHandler(this.TeachingTab_SelectedIndexChanged);
            // 
            // PageCalibCam
            // 
            this.PageCalibCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageCalibCam.Controls.Add(this.panel4);
            this.PageCalibCam.Controls.Add(this.GB_CameraCalib);
            this.PageCalibCam.Location = new System.Drawing.Point(4, 29);
            this.PageCalibCam.Name = "PageCalibCam";
            this.PageCalibCam.Padding = new System.Windows.Forms.Padding(3);
            this.PageCalibCam.Size = new System.Drawing.Size(407, 823);
            this.PageCalibCam.TabIndex = 0;
            this.PageCalibCam.Text = "CameraCalib ";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.BtMovCalibPoseEnd);
            this.panel4.Controls.Add(this.DGV_RobotPoses);
            this.panel4.Controls.Add(this.BtMovCalibPose);
            this.panel4.Controls.Add(this.btnStartGrabCalibImages);
            this.panel4.Controls.Add(this.lblRobotPoseTitle);
            this.panel4.Location = new System.Drawing.Point(1, 428);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(404, 428);
            this.panel4.TabIndex = 89;
            // 
            // BtMovCalibPoseEnd
            // 
            this.BtMovCalibPoseEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtMovCalibPoseEnd.Location = new System.Drawing.Point(345, 4);
            this.BtMovCalibPoseEnd.Name = "BtMovCalibPoseEnd";
            this.BtMovCalibPoseEnd.Size = new System.Drawing.Size(51, 38);
            this.BtMovCalibPoseEnd.TabIndex = 88;
            this.BtMovCalibPoseEnd.Text = "End";
            this.BtMovCalibPoseEnd.UseVisualStyleBackColor = true;
            this.BtMovCalibPoseEnd.Click += new System.EventHandler(this.btnMovCalibPoseEnd_Click);
            // 
            // DGV_RobotPoses
            // 
            this.DGV_RobotPoses.AllowUserToAddRows = false;
            this.DGV_RobotPoses.AllowUserToDeleteRows = false;
            this.DGV_RobotPoses.AllowUserToResizeColumns = false;
            this.DGV_RobotPoses.AllowUserToResizeRows = false;
            this.DGV_RobotPoses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_RobotPoses.Location = new System.Drawing.Point(12, 46);
            this.DGV_RobotPoses.MultiSelect = false;
            this.DGV_RobotPoses.Name = "DGV_RobotPoses";
            this.DGV_RobotPoses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_RobotPoses.Size = new System.Drawing.Size(384, 338);
            this.DGV_RobotPoses.TabIndex = 69;
            // 
            // BtMovCalibPose
            // 
            this.BtMovCalibPose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtMovCalibPose.Location = new System.Drawing.Point(198, 4);
            this.BtMovCalibPose.Name = "BtMovCalibPose";
            this.BtMovCalibPose.Size = new System.Drawing.Size(145, 38);
            this.BtMovCalibPose.TabIndex = 87;
            this.BtMovCalibPose.Text = "Move CalibPose";
            this.BtMovCalibPose.UseVisualStyleBackColor = true;
            this.BtMovCalibPose.Click += new System.EventHandler(this.btnMovCalibPose_Click);
            // 
            // btnStartGrabCalibImages
            // 
            this.btnStartGrabCalibImages.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnStartGrabCalibImages.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartGrabCalibImages.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnStartGrabCalibImages.Location = new System.Drawing.Point(12, 389);
            this.btnStartGrabCalibImages.Name = "btnStartGrabCalibImages";
            this.btnStartGrabCalibImages.Size = new System.Drawing.Size(385, 35);
            this.btnStartGrabCalibImages.TabIndex = 70;
            this.btnStartGrabCalibImages.Text = "Start Auto Grab Calib Images";
            this.btnStartGrabCalibImages.UseVisualStyleBackColor = false;
            this.btnStartGrabCalibImages.Click += new System.EventHandler(this.btnStartGrabCalibImages_Click);
            // 
            // lblRobotPoseTitle
            // 
            this.lblRobotPoseTitle.AutoSize = true;
            this.lblRobotPoseTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRobotPoseTitle.Location = new System.Drawing.Point(12, 13);
            this.lblRobotPoseTitle.Name = "lblRobotPoseTitle";
            this.lblRobotPoseTitle.Size = new System.Drawing.Size(184, 20);
            this.lblRobotPoseTitle.TabIndex = 71;
            this.lblRobotPoseTitle.Text = "Robot Calibration Poses:";
            // 
            // GB_CameraCalib
            // 
            this.GB_CameraCalib.Controls.Add(this.panel5);
            this.GB_CameraCalib.Controls.Add(this.AoiVersionLabel);
            this.GB_CameraCalib.Controls.Add(this.lblAoiVersionTitle);
            this.GB_CameraCalib.Controls.Add(this.btnDetectCalibPlate);
            this.GB_CameraCalib.Controls.Add(this.btnDetectAM);
            this.GB_CameraCalib.Controls.Add(this.panCamManual);
            this.GB_CameraCalib.Controls.Add(this.btnOpenImageFolder);
            this.GB_CameraCalib.Controls.Add(this.BtnSetCamera);
            this.GB_CameraCalib.Controls.Add(this.comCameraList);
            this.GB_CameraCalib.Controls.Add(this.lblCameraListTitle);
            this.GB_CameraCalib.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GB_CameraCalib.Location = new System.Drawing.Point(1, -4);
            this.GB_CameraCalib.Name = "GB_CameraCalib";
            this.GB_CameraCalib.Size = new System.Drawing.Size(404, 426);
            this.GB_CameraCalib.TabIndex = 90;
            this.GB_CameraCalib.TabStop = false;
            // 
            // panel5
            // 
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.picCameraView);
            this.panel5.Location = new System.Drawing.Point(13, 123);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(384, 250);
            this.panel5.TabIndex = 76;
            // 
            // picCameraView
            // 
            this.picCameraView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCameraView.Location = new System.Drawing.Point(24, -1);
            this.picCameraView.Name = "picCameraView";
            this.picCameraView.Size = new System.Drawing.Size(333, 250);
            this.picCameraView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCameraView.TabIndex = 7;
            this.picCameraView.TabStop = false;
            // 
            // AoiVersionLabel
            // 
            this.AoiVersionLabel.BackColor = System.Drawing.Color.Transparent;
            this.AoiVersionLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.AoiVersionLabel.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.AoiVersionLabel.Location = new System.Drawing.Point(306, 91);
            this.AoiVersionLabel.Name = "AoiVersionLabel";
            this.AoiVersionLabel.Size = new System.Drawing.Size(88, 22);
            this.AoiVersionLabel.TabIndex = 75;
            this.AoiVersionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAoiVersionTitle
            // 
            this.lblAoiVersionTitle.AutoSize = true;
            this.lblAoiVersionTitle.Location = new System.Drawing.Point(243, 93);
            this.lblAoiVersionTitle.Name = "lblAoiVersionTitle";
            this.lblAoiVersionTitle.Size = new System.Drawing.Size(61, 20);
            this.lblAoiVersionTitle.TabIndex = 74;
            this.lblAoiVersionTitle.Text = "AoiVer:";
            // 
            // btnDetectCalibPlate
            // 
            this.btnDetectCalibPlate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnDetectCalibPlate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetectCalibPlate.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnDetectCalibPlate.Location = new System.Drawing.Point(209, 382);
            this.btnDetectCalibPlate.Name = "btnDetectCalibPlate";
            this.btnDetectCalibPlate.Size = new System.Drawing.Size(185, 35);
            this.btnDetectCalibPlate.TabIndex = 73;
            this.btnDetectCalibPlate.Text = "Detect Plate";
            this.btnDetectCalibPlate.UseVisualStyleBackColor = false;
            this.btnDetectCalibPlate.Click += new System.EventHandler(this.btnDetectCalibPlate_Click);
            // 
            // btnDetectAM
            // 
            this.btnDetectAM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnDetectAM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetectAM.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnDetectAM.Location = new System.Drawing.Point(13, 382);
            this.btnDetectAM.Name = "btnDetectAM";
            this.btnDetectAM.Size = new System.Drawing.Size(185, 35);
            this.btnDetectAM.TabIndex = 72;
            this.btnDetectAM.Text = "Detect AM";
            this.btnDetectAM.UseVisualStyleBackColor = false;
            this.btnDetectAM.Click += new System.EventHandler(this.btnDetectMark_Click);
            // 
            // panCamManual
            // 
            this.panCamManual.Controls.Add(this.btnLightOff);
            this.panCamManual.Controls.Add(this.btnLightOn);
            this.panCamManual.Controls.Add(this.btnInfo);
            this.panCamManual.Controls.Add(this.btnGrab);
            this.panCamManual.Controls.Add(this.btnStop);
            this.panCamManual.Controls.Add(this.btnStart);
            this.panCamManual.Enabled = false;
            this.panCamManual.Location = new System.Drawing.Point(3, 49);
            this.panCamManual.Name = "panCamManual";
            this.panCamManual.Size = new System.Drawing.Size(403, 35);
            this.panCamManual.TabIndex = 72;
            // 
            // btnLightOff
            // 
            this.btnLightOff.BackgroundImage = global::AML.Properties.Resources.icon_LightOff;
            this.btnLightOff.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLightOff.Location = new System.Drawing.Point(276, 3);
            this.btnLightOff.Name = "btnLightOff";
            this.btnLightOff.Size = new System.Drawing.Size(30, 30);
            this.btnLightOff.TabIndex = 72;
            this.btnLightOff.UseVisualStyleBackColor = true;
            this.btnLightOff.Click += new System.EventHandler(this.btnLightOff_Click);
            // 
            // btnLightOn
            // 
            this.btnLightOn.BackgroundImage = global::AML.Properties.Resources.icon_LightOn;
            this.btnLightOn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLightOn.Location = new System.Drawing.Point(240, 3);
            this.btnLightOn.Name = "btnLightOn";
            this.btnLightOn.Size = new System.Drawing.Size(30, 30);
            this.btnLightOn.TabIndex = 71;
            this.btnLightOn.UseVisualStyleBackColor = true;
            this.btnLightOn.Click += new System.EventHandler(this.btnLightOn_Click);
            // 
            // btnInfo
            // 
            this.btnInfo.BackgroundImage = global::AML.Properties.Resources.icon_Info;
            this.btnInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnInfo.Location = new System.Drawing.Point(361, 3);
            this.btnInfo.Name = "btnInfo";
            this.btnInfo.Size = new System.Drawing.Size(30, 30);
            this.btnInfo.TabIndex = 70;
            this.btnInfo.UseVisualStyleBackColor = true;
            this.btnInfo.Click += new System.EventHandler(this.btnInfo_Click);
            // 
            // btnGrab
            // 
            this.btnGrab.Image = global::AML.Properties.Resources.icon_Grab;
            this.btnGrab.Location = new System.Drawing.Point(86, 3);
            this.btnGrab.Name = "btnGrab";
            this.btnGrab.Size = new System.Drawing.Size(70, 30);
            this.btnGrab.TabIndex = 4;
            this.btnGrab.UseVisualStyleBackColor = true;
            this.btnGrab.Click += new System.EventHandler(this.btnGrab_Click);
            // 
            // btnStop
            // 
            this.btnStop.Image = global::AML.Properties.Resources.icon_Stop;
            this.btnStop.Location = new System.Drawing.Point(162, 3);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(70, 30);
            this.btnStop.TabIndex = 3;
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.Image = global::AML.Properties.Resources.icon_Start;
            this.btnStart.Location = new System.Drawing.Point(10, 3);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(70, 30);
            this.btnStart.TabIndex = 2;
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnOpenImageFolder
            // 
            this.btnOpenImageFolder.Location = new System.Drawing.Point(13, 88);
            this.btnOpenImageFolder.Name = "btnOpenImageFolder";
            this.btnOpenImageFolder.Size = new System.Drawing.Size(222, 30);
            this.btnOpenImageFolder.TabIndex = 8;
            this.btnOpenImageFolder.Text = "Read Image from Folder";
            this.btnOpenImageFolder.UseVisualStyleBackColor = true;
            this.btnOpenImageFolder.Click += new System.EventHandler(this.btnOpenImageFolder_Click);
            // 
            // BtnSetCamera
            // 
            this.BtnSetCamera.Location = new System.Drawing.Point(324, 18);
            this.BtnSetCamera.Name = "BtnSetCamera";
            this.BtnSetCamera.Size = new System.Drawing.Size(70, 30);
            this.BtnSetCamera.TabIndex = 5;
            this.BtnSetCamera.Text = "Set";
            this.BtnSetCamera.UseVisualStyleBackColor = true;
            this.BtnSetCamera.Click += new System.EventHandler(this.BtnSetCamera_Click);
            // 
            // comCameraList
            // 
            this.comCameraList.FormattingEnabled = true;
            this.comCameraList.Location = new System.Drawing.Point(165, 18);
            this.comCameraList.Name = "comCameraList";
            this.comCameraList.Size = new System.Drawing.Size(153, 28);
            this.comCameraList.TabIndex = 1;
            this.comCameraList.Text = "Port2_Door";
            this.comCameraList.EnabledChanged += new System.EventHandler(this.comCameraList_EnabledChanged);
            // 
            // lblCameraListTitle
            // 
            this.lblCameraListTitle.AutoSize = true;
            this.lblCameraListTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCameraListTitle.Location = new System.Drawing.Point(12, 21);
            this.lblCameraListTitle.Name = "lblCameraListTitle";
            this.lblCameraListTitle.Size = new System.Drawing.Size(140, 20);
            this.lblCameraListTitle.TabIndex = 0;
            this.lblCameraListTitle.Text = "Camera Selected: ";
            // 
            // PageRobotTeach
            // 
            this.PageRobotTeach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageRobotTeach.Controls.Add(this.groupBox2);
            this.PageRobotTeach.Location = new System.Drawing.Point(4, 29);
            this.PageRobotTeach.Name = "PageRobotTeach";
            this.PageRobotTeach.Padding = new System.Windows.Forms.Padding(3);
            this.PageRobotTeach.Size = new System.Drawing.Size(407, 823);
            this.PageRobotTeach.TabIndex = 1;
            this.PageRobotTeach.Text = "Robot Teach";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel6);
            this.groupBox2.Controls.Add(this.panRobotTeachBtns);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.panel3);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.btnSendRobotCmd);
            this.groupBox2.Controls.Add(this.txtCmdRobotStr);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.btnReadRecordPose);
            this.groupBox2.Controls.Add(this.panel2);
            this.groupBox2.Controls.Add(this.lblJogMotionTitle);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.CB_SourceIndex);
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Controls.Add(this.btnHome);
            this.groupBox2.Controls.Add(this.btnSaveCurrentPose);
            this.groupBox2.Controls.Add(this.btnTeachStart);
            this.groupBox2.Controls.Add(this.CB_SourceModule);
            this.groupBox2.Controls.Add(this.lblMouduleStage);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(1, -1);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(404, 880);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.lblPresent);
            this.panel6.Controls.Add(this.lblPlacement);
            this.panel6.Controls.Add(this.lblTrigger);
            this.panel6.Controls.Add(this.lblLock);
            this.panel6.Controls.Add(this.lblClamp);
            this.panel6.Controls.Add(this.IO_PS);
            this.panel6.Controls.Add(this.IO_PL);
            this.panel6.Controls.Add(this.IO_Trigger);
            this.panel6.Controls.Add(this.IO_Lock);
            this.panel6.Controls.Add(this.IO_Clamp);
            this.panel6.Location = new System.Drawing.Point(13, 708);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(190, 47);
            this.panel6.TabIndex = 170;
            // 
            // lblPresent
            // 
            this.lblPresent.AutoSize = true;
            this.lblPresent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPresent.Location = new System.Drawing.Point(160, 3);
            this.lblPresent.Name = "lblPresent";
            this.lblPresent.Size = new System.Drawing.Size(26, 16);
            this.lblPresent.TabIndex = 169;
            this.lblPresent.Text = "PS";
            // 
            // lblPlacement
            // 
            this.lblPlacement.AutoSize = true;
            this.lblPlacement.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlacement.Location = new System.Drawing.Point(125, 3);
            this.lblPlacement.Name = "lblPlacement";
            this.lblPlacement.Size = new System.Drawing.Size(24, 16);
            this.lblPlacement.TabIndex = 168;
            this.lblPlacement.Text = "PL";
            // 
            // lblTrigger
            // 
            this.lblTrigger.AutoSize = true;
            this.lblTrigger.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrigger.Location = new System.Drawing.Point(84, 3);
            this.lblTrigger.Name = "lblTrigger";
            this.lblTrigger.Size = new System.Drawing.Size(35, 16);
            this.lblTrigger.TabIndex = 167;
            this.lblTrigger.Text = "Trig.";
            // 
            // lblLock
            // 
            this.lblLock.AutoSize = true;
            this.lblLock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLock.Location = new System.Drawing.Point(45, 3);
            this.lblLock.Name = "lblLock";
            this.lblLock.Size = new System.Drawing.Size(37, 16);
            this.lblLock.TabIndex = 166;
            this.lblLock.Text = "Lock";
            // 
            // lblClamp
            // 
            this.lblClamp.AutoSize = true;
            this.lblClamp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClamp.Location = new System.Drawing.Point(2, 3);
            this.lblClamp.Name = "lblClamp";
            this.lblClamp.Size = new System.Drawing.Size(47, 16);
            this.lblClamp.TabIndex = 165;
            this.lblClamp.Text = "Clamp";
            // 
            // IO_PS
            // 
            this.IO_PS.Image = global::AML.Properties.Resources.Green_Off;
            this.IO_PS.Location = new System.Drawing.Point(163, 23);
            this.IO_PS.Name = "IO_PS";
            this.IO_PS.Size = new System.Drawing.Size(20, 20);
            this.IO_PS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.IO_PS.TabIndex = 164;
            this.IO_PS.TabStop = false;
            // 
            // IO_PL
            // 
            this.IO_PL.Image = global::AML.Properties.Resources.Green_Off;
            this.IO_PL.Location = new System.Drawing.Point(126, 23);
            this.IO_PL.Name = "IO_PL";
            this.IO_PL.Size = new System.Drawing.Size(20, 20);
            this.IO_PL.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.IO_PL.TabIndex = 163;
            this.IO_PL.TabStop = false;
            // 
            // IO_Trigger
            // 
            this.IO_Trigger.Image = global::AML.Properties.Resources.Green_Off;
            this.IO_Trigger.Location = new System.Drawing.Point(89, 23);
            this.IO_Trigger.Name = "IO_Trigger";
            this.IO_Trigger.Size = new System.Drawing.Size(20, 20);
            this.IO_Trigger.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.IO_Trigger.TabIndex = 162;
            this.IO_Trigger.TabStop = false;
            // 
            // IO_Lock
            // 
            this.IO_Lock.Image = global::AML.Properties.Resources.Green_Off;
            this.IO_Lock.Location = new System.Drawing.Point(52, 23);
            this.IO_Lock.Name = "IO_Lock";
            this.IO_Lock.Size = new System.Drawing.Size(20, 20);
            this.IO_Lock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.IO_Lock.TabIndex = 161;
            this.IO_Lock.TabStop = false;
            // 
            // IO_Clamp
            // 
            this.IO_Clamp.Image = global::AML.Properties.Resources.Green_Off;
            this.IO_Clamp.Location = new System.Drawing.Point(15, 23);
            this.IO_Clamp.Name = "IO_Clamp";
            this.IO_Clamp.Size = new System.Drawing.Size(20, 20);
            this.IO_Clamp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.IO_Clamp.TabIndex = 160;
            this.IO_Clamp.TabStop = false;
            // 
            // panRobotTeachBtns
            // 
            this.panRobotTeachBtns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.panRobotTeachBtns.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panRobotTeachBtns.Controls.Add(this.btnTeachUnclamp);
            this.panRobotTeachBtns.Controls.Add(this.btnTeachGet);
            this.panRobotTeachBtns.Controls.Add(this.btnTeachTrigger);
            this.panRobotTeachBtns.Controls.Add(this.btnResetError);
            this.panRobotTeachBtns.Controls.Add(this.btnRunMotion);
            this.panRobotTeachBtns.Controls.Add(this.btnTeachClamp);
            this.panRobotTeachBtns.Enabled = false;
            this.panRobotTeachBtns.Location = new System.Drawing.Point(13, 98);
            this.panRobotTeachBtns.Name = "panRobotTeachBtns";
            this.panRobotTeachBtns.Size = new System.Drawing.Size(381, 92);
            this.panRobotTeachBtns.TabIndex = 121;
            // 
            // btnTeachUnclamp
            // 
            this.btnTeachUnclamp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnTeachUnclamp.Location = new System.Drawing.Point(254, 46);
            this.btnTeachUnclamp.Margin = new System.Windows.Forms.Padding(1);
            this.btnTeachUnclamp.Name = "btnTeachUnclamp";
            this.btnTeachUnclamp.Size = new System.Drawing.Size(116, 40);
            this.btnTeachUnclamp.TabIndex = 120;
            this.btnTeachUnclamp.Text = "UnClamp";
            this.btnTeachUnclamp.UseVisualStyleBackColor = true;
            this.btnTeachUnclamp.Click += new System.EventHandler(this.btnTeachUnclamp_Click);
            // 
            // btnTeachGet
            // 
            this.btnTeachGet.Location = new System.Drawing.Point(9, 5);
            this.btnTeachGet.Name = "btnTeachGet";
            this.btnTeachGet.Size = new System.Drawing.Size(115, 38);
            this.btnTeachGet.TabIndex = 119;
            this.btnTeachGet.Text = "TeachGet";
            this.btnTeachGet.UseVisualStyleBackColor = true;
            this.btnTeachGet.Click += new System.EventHandler(this.btnTeachGet_Click);
            // 
            // btnTeachTrigger
            // 
            this.btnTeachTrigger.Location = new System.Drawing.Point(132, 5);
            this.btnTeachTrigger.Name = "btnTeachTrigger";
            this.btnTeachTrigger.Size = new System.Drawing.Size(115, 38);
            this.btnTeachTrigger.TabIndex = 86;
            this.btnTeachTrigger.Text = "h_Trigger";
            this.btnTeachTrigger.UseVisualStyleBackColor = true;
            this.btnTeachTrigger.Click += new System.EventHandler(this.btnTeachTrigger_Click);
            // 
            // btnResetError
            // 
            this.btnResetError.Location = new System.Drawing.Point(131, 47);
            this.btnResetError.Name = "btnResetError";
            this.btnResetError.Size = new System.Drawing.Size(116, 38);
            this.btnResetError.TabIndex = 118;
            this.btnResetError.Text = "ResetError";
            this.btnResetError.UseVisualStyleBackColor = true;
            this.btnResetError.Click += new System.EventHandler(this.btnResetError_Click);
            // 
            // btnRunMotion
            // 
            this.btnRunMotion.Location = new System.Drawing.Point(9, 47);
            this.btnRunMotion.Name = "btnRunMotion";
            this.btnRunMotion.Size = new System.Drawing.Size(115, 38);
            this.btnRunMotion.TabIndex = 116;
            this.btnRunMotion.Text = "RunMotion";
            this.btnRunMotion.UseVisualStyleBackColor = true;
            this.btnRunMotion.Click += new System.EventHandler(this.btnRunMotion_Click);
            // 
            // btnTeachClamp
            // 
            this.btnTeachClamp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnTeachClamp.Location = new System.Drawing.Point(254, 4);
            this.btnTeachClamp.Margin = new System.Windows.Forms.Padding(1);
            this.btnTeachClamp.Name = "btnTeachClamp";
            this.btnTeachClamp.Size = new System.Drawing.Size(116, 40);
            this.btnTeachClamp.TabIndex = 104;
            this.btnTeachClamp.Text = "Clamp";
            this.btnTeachClamp.UseVisualStyleBackColor = true;
            this.btnTeachClamp.Click += new System.EventHandler(this.btnTeachClamp_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(12, 211);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(132, 20);
            this.label16.TabIndex = 115;
            this.label16.Text = "Real Time Pose : ";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.TB_CurrentRz);
            this.panel3.Controls.Add(this.label17);
            this.panel3.Controls.Add(this.TB_CurrentRy);
            this.panel3.Controls.Add(this.label18);
            this.panel3.Controls.Add(this.TB_CurrentRx);
            this.panel3.Controls.Add(this.label19);
            this.panel3.Controls.Add(this.TB_CurrentZ);
            this.panel3.Controls.Add(this.label20);
            this.panel3.Controls.Add(this.TB_CurrentY);
            this.panel3.Controls.Add(this.label21);
            this.panel3.Controls.Add(this.TB_CurrentX);
            this.panel3.Controls.Add(this.label22);
            this.panel3.Location = new System.Drawing.Point(13, 237);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(381, 77);
            this.panel3.TabIndex = 114;
            // 
            // TB_CurrentRz
            // 
            this.TB_CurrentRz.Enabled = false;
            this.TB_CurrentRz.Location = new System.Drawing.Point(287, 40);
            this.TB_CurrentRz.Name = "TB_CurrentRz";
            this.TB_CurrentRz.ReadOnly = true;
            this.TB_CurrentRz.Size = new System.Drawing.Size(83, 26);
            this.TB_CurrentRz.TabIndex = 11;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(250, 43);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(41, 20);
            this.label17.TabIndex = 10;
            this.label17.Text = "Rz : ";
            // 
            // TB_CurrentRy
            // 
            this.TB_CurrentRy.Enabled = false;
            this.TB_CurrentRy.Location = new System.Drawing.Point(163, 40);
            this.TB_CurrentRy.Name = "TB_CurrentRy";
            this.TB_CurrentRy.ReadOnly = true;
            this.TB_CurrentRy.Size = new System.Drawing.Size(83, 26);
            this.TB_CurrentRy.TabIndex = 9;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(128, 42);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(40, 20);
            this.label18.TabIndex = 8;
            this.label18.Text = "Ry : ";
            // 
            // TB_CurrentRx
            // 
            this.TB_CurrentRx.Enabled = false;
            this.TB_CurrentRx.Location = new System.Drawing.Point(41, 40);
            this.TB_CurrentRx.Name = "TB_CurrentRx";
            this.TB_CurrentRx.ReadOnly = true;
            this.TB_CurrentRx.Size = new System.Drawing.Size(83, 26);
            this.TB_CurrentRx.TabIndex = 7;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(5, 43);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(40, 20);
            this.label19.TabIndex = 6;
            this.label19.Text = "Rx : ";
            // 
            // TB_CurrentZ
            // 
            this.TB_CurrentZ.Enabled = false;
            this.TB_CurrentZ.Location = new System.Drawing.Point(287, 8);
            this.TB_CurrentZ.Name = "TB_CurrentZ";
            this.TB_CurrentZ.ReadOnly = true;
            this.TB_CurrentZ.Size = new System.Drawing.Size(83, 26);
            this.TB_CurrentZ.TabIndex = 5;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(259, 11);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(31, 20);
            this.label20.TabIndex = 4;
            this.label20.Text = "Z : ";
            // 
            // TB_CurrentY
            // 
            this.TB_CurrentY.Enabled = false;
            this.TB_CurrentY.Location = new System.Drawing.Point(163, 8);
            this.TB_CurrentY.Name = "TB_CurrentY";
            this.TB_CurrentY.ReadOnly = true;
            this.TB_CurrentY.Size = new System.Drawing.Size(83, 26);
            this.TB_CurrentY.TabIndex = 3;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(136, 10);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(32, 20);
            this.label21.TabIndex = 2;
            this.label21.Text = "Y : ";
            // 
            // TB_CurrentX
            // 
            this.TB_CurrentX.Enabled = false;
            this.TB_CurrentX.Location = new System.Drawing.Point(41, 8);
            this.TB_CurrentX.Name = "TB_CurrentX";
            this.TB_CurrentX.ReadOnly = true;
            this.TB_CurrentX.Size = new System.Drawing.Size(83, 26);
            this.TB_CurrentX.TabIndex = 1;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(13, 11);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(32, 20);
            this.label22.TabIndex = 0;
            this.label22.Text = "X : ";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.Location = new System.Drawing.Point(9, 820);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(278, 21);
            this.label15.TabIndex = 113;
            this.label15.Text = "* 指令內容自動帶上起始 \'~\' 結尾 \',@\'";
            // 
            // btnSendRobotCmd
            // 
            this.btnSendRobotCmd.Location = new System.Drawing.Point(301, 812);
            this.btnSendRobotCmd.Name = "btnSendRobotCmd";
            this.btnSendRobotCmd.Size = new System.Drawing.Size(92, 38);
            this.btnSendRobotCmd.TabIndex = 112;
            this.btnSendRobotCmd.Text = "SendCmd";
            this.btnSendRobotCmd.UseVisualStyleBackColor = true;
            this.btnSendRobotCmd.Click += new System.EventHandler(this.btnSendRobotCmd_Click);
            // 
            // txtCmdRobotStr
            // 
            this.txtCmdRobotStr.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtCmdRobotStr.Location = new System.Drawing.Point(13, 776);
            this.txtCmdRobotStr.Name = "txtCmdRobotStr";
            this.txtCmdRobotStr.Size = new System.Drawing.Size(380, 31);
            this.txtCmdRobotStr.TabIndex = 111;
            // 
            // label14
            // 
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label14.Location = new System.Drawing.Point(13, 762);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(380, 3);
            this.label14.TabIndex = 110;
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label12.Location = new System.Drawing.Point(13, 200);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(380, 3);
            this.label12.TabIndex = 109;
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label11.Location = new System.Drawing.Point(13, 479);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(380, 3);
            this.label11.TabIndex = 108;
            // 
            // btnReadRecordPose
            // 
            this.btnReadRecordPose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnReadRecordPose.Enabled = false;
            this.btnReadRecordPose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadRecordPose.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnReadRecordPose.Location = new System.Drawing.Point(13, 435);
            this.btnReadRecordPose.Name = "btnReadRecordPose";
            this.btnReadRecordPose.Size = new System.Drawing.Size(185, 35);
            this.btnReadRecordPose.TabIndex = 103;
            this.btnReadRecordPose.Text = "Read Record Pose";
            this.btnReadRecordPose.UseVisualStyleBackColor = false;
            this.btnReadRecordPose.Click += new System.EventHandler(this.btnReadRecordPose_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.listJogMotion);
            this.panel2.Controls.Add(this.CB_MoveType);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.BtnCW);
            this.panel2.Controls.Add(this.CB_PointLineType);
            this.panel2.Controls.Add(this.BtnZplus);
            this.panel2.Controls.Add(this.BtnYplus);
            this.panel2.Controls.Add(this.BtnCCW);
            this.panel2.Controls.Add(this.BtnXplus);
            this.panel2.Controls.Add(this.BtnXminus);
            this.panel2.Controls.Add(this.BtnYminus);
            this.panel2.Controls.Add(this.BtnZminus);
            this.panel2.Location = new System.Drawing.Point(13, 519);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(381, 183);
            this.panel2.TabIndex = 102;
            // 
            // listJogMotion
            // 
            this.listJogMotion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listJogMotion.FormattingEnabled = true;
            this.listJogMotion.ItemHeight = 20;
            this.listJogMotion.Location = new System.Drawing.Point(5, 3);
            this.listJogMotion.Margin = new System.Windows.Forms.Padding(1);
            this.listJogMotion.Name = "listJogMotion";
            this.listJogMotion.Size = new System.Drawing.Size(249, 84);
            this.listJogMotion.TabIndex = 103;
            // 
            // CB_MoveType
            // 
            this.CB_MoveType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_MoveType.FormattingEnabled = true;
            this.CB_MoveType.Location = new System.Drawing.Point(262, 28);
            this.CB_MoveType.Margin = new System.Windows.Forms.Padding(1);
            this.CB_MoveType.Name = "CB_MoveType";
            this.CB_MoveType.Size = new System.Drawing.Size(108, 28);
            this.CB_MoveType.TabIndex = 102;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(259, 4);
            this.label13.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(74, 18);
            this.label13.TabIndex = 101;
            this.label13.Text = "MovType: ";
            // 
            // BtnCW
            // 
            this.BtnCW.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnCW.Location = new System.Drawing.Point(174, 95);
            this.BtnCW.Margin = new System.Windows.Forms.Padding(1);
            this.BtnCW.Name = "BtnCW";
            this.BtnCW.Size = new System.Drawing.Size(80, 40);
            this.BtnCW.TabIndex = 100;
            this.BtnCW.Text = "CW";
            this.BtnCW.UseVisualStyleBackColor = true;
            this.BtnCW.Click += new System.EventHandler(this.BtnCW_Click);
            // 
            // CB_PointLineType
            // 
            this.CB_PointLineType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_PointLineType.FormattingEnabled = true;
            this.CB_PointLineType.Location = new System.Drawing.Point(262, 58);
            this.CB_PointLineType.Margin = new System.Windows.Forms.Padding(1);
            this.CB_PointLineType.Name = "CB_PointLineType";
            this.CB_PointLineType.Size = new System.Drawing.Size(107, 28);
            this.CB_PointLineType.TabIndex = 100;
            // 
            // BtnZplus
            // 
            this.BtnZplus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnZplus.Location = new System.Drawing.Point(290, 95);
            this.BtnZplus.Margin = new System.Windows.Forms.Padding(1);
            this.BtnZplus.Name = "BtnZplus";
            this.BtnZplus.Size = new System.Drawing.Size(80, 40);
            this.BtnZplus.TabIndex = 99;
            this.BtnZplus.Text = "Z +";
            this.BtnZplus.UseVisualStyleBackColor = true;
            this.BtnZplus.Click += new System.EventHandler(this.BtnZplus_Click);
            // 
            // BtnYplus
            // 
            this.BtnYplus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnYplus.Location = new System.Drawing.Point(5, 137);
            this.BtnYplus.Margin = new System.Windows.Forms.Padding(1);
            this.BtnYplus.Name = "BtnYplus";
            this.BtnYplus.Size = new System.Drawing.Size(80, 40);
            this.BtnYplus.TabIndex = 98;
            this.BtnYplus.Text = "Y +";
            this.BtnYplus.UseVisualStyleBackColor = true;
            this.BtnYplus.Click += new System.EventHandler(this.BtnYplus_Click);
            // 
            // BtnCCW
            // 
            this.BtnCCW.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnCCW.Location = new System.Drawing.Point(5, 95);
            this.BtnCCW.Margin = new System.Windows.Forms.Padding(1);
            this.BtnCCW.Name = "BtnCCW";
            this.BtnCCW.Size = new System.Drawing.Size(80, 40);
            this.BtnCCW.TabIndex = 96;
            this.BtnCCW.Text = "CCW";
            this.BtnCCW.UseVisualStyleBackColor = true;
            this.BtnCCW.Click += new System.EventHandler(this.BtnCCW_Click);
            // 
            // BtnXplus
            // 
            this.BtnXplus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnXplus.Location = new System.Drawing.Point(91, 95);
            this.BtnXplus.Margin = new System.Windows.Forms.Padding(1);
            this.BtnXplus.Name = "BtnXplus";
            this.BtnXplus.Size = new System.Drawing.Size(80, 40);
            this.BtnXplus.TabIndex = 97;
            this.BtnXplus.Text = "X +";
            this.BtnXplus.UseVisualStyleBackColor = true;
            this.BtnXplus.Click += new System.EventHandler(this.BtnXplus_Click);
            // 
            // BtnXminus
            // 
            this.BtnXminus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnXminus.Location = new System.Drawing.Point(91, 137);
            this.BtnXminus.Margin = new System.Windows.Forms.Padding(1);
            this.BtnXminus.Name = "BtnXminus";
            this.BtnXminus.Size = new System.Drawing.Size(80, 40);
            this.BtnXminus.TabIndex = 93;
            this.BtnXminus.Text = "X -";
            this.BtnXminus.UseVisualStyleBackColor = true;
            this.BtnXminus.Click += new System.EventHandler(this.BtnXminus_Click);
            // 
            // BtnYminus
            // 
            this.BtnYminus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnYminus.Location = new System.Drawing.Point(174, 137);
            this.BtnYminus.Margin = new System.Windows.Forms.Padding(1);
            this.BtnYminus.Name = "BtnYminus";
            this.BtnYminus.Size = new System.Drawing.Size(80, 40);
            this.BtnYminus.TabIndex = 94;
            this.BtnYminus.Text = "Y -";
            this.BtnYminus.UseVisualStyleBackColor = true;
            this.BtnYminus.Click += new System.EventHandler(this.BtnYminus_Click);
            // 
            // BtnZminus
            // 
            this.BtnZminus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.BtnZminus.Location = new System.Drawing.Point(290, 137);
            this.BtnZminus.Margin = new System.Windows.Forms.Padding(1);
            this.BtnZminus.Name = "BtnZminus";
            this.BtnZminus.Size = new System.Drawing.Size(80, 40);
            this.BtnZminus.TabIndex = 95;
            this.BtnZminus.Text = "Z -";
            this.BtnZminus.UseVisualStyleBackColor = true;
            this.BtnZminus.Click += new System.EventHandler(this.BtnZminus_Click);
            // 
            // lblJogMotionTitle
            // 
            this.lblJogMotionTitle.AutoSize = true;
            this.lblJogMotionTitle.Location = new System.Drawing.Point(12, 493);
            this.lblJogMotionTitle.Name = "lblJogMotionTitle";
            this.lblJogMotionTitle.Size = new System.Drawing.Size(99, 20);
            this.lblJogMotionTitle.TabIndex = 101;
            this.lblJogMotionTitle.Text = "Jog Motion : ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 325);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(146, 20);
            this.label8.TabIndex = 87;
            this.label8.Text = "Robot Pose Value: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 60);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 20);
            this.label7.TabIndex = 85;
            this.label7.Text = "Position Index : ";
            // 
            // CB_SourceIndex
            // 
            this.CB_SourceIndex.FormattingEnabled = true;
            this.CB_SourceIndex.Location = new System.Drawing.Point(138, 57);
            this.CB_SourceIndex.Name = "CB_SourceIndex";
            this.CB_SourceIndex.Size = new System.Drawing.Size(145, 28);
            this.CB_SourceIndex.TabIndex = 84;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.TB_PoseRz);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.TB_PoseRy);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.TB_PoseRx);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.TB_PoseZ);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.TB_PoseY);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.TB_PoseX);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Location = new System.Drawing.Point(13, 351);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(381, 77);
            this.panel1.TabIndex = 74;
            // 
            // TB_PoseRz
            // 
            this.TB_PoseRz.Enabled = false;
            this.TB_PoseRz.Location = new System.Drawing.Point(287, 40);
            this.TB_PoseRz.Name = "TB_PoseRz";
            this.TB_PoseRz.ReadOnly = true;
            this.TB_PoseRz.Size = new System.Drawing.Size(83, 26);
            this.TB_PoseRz.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(250, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Rz : ";
            // 
            // TB_PoseRy
            // 
            this.TB_PoseRy.Enabled = false;
            this.TB_PoseRy.Location = new System.Drawing.Point(163, 40);
            this.TB_PoseRy.Name = "TB_PoseRy";
            this.TB_PoseRy.ReadOnly = true;
            this.TB_PoseRy.Size = new System.Drawing.Size(83, 26);
            this.TB_PoseRy.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(128, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Ry : ";
            // 
            // TB_PoseRx
            // 
            this.TB_PoseRx.Enabled = false;
            this.TB_PoseRx.Location = new System.Drawing.Point(41, 40);
            this.TB_PoseRx.Name = "TB_PoseRx";
            this.TB_PoseRx.ReadOnly = true;
            this.TB_PoseRx.Size = new System.Drawing.Size(83, 26);
            this.TB_PoseRx.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 20);
            this.label6.TabIndex = 6;
            this.label6.Text = "Rx : ";
            // 
            // TB_PoseZ
            // 
            this.TB_PoseZ.Enabled = false;
            this.TB_PoseZ.Location = new System.Drawing.Point(287, 8);
            this.TB_PoseZ.Name = "TB_PoseZ";
            this.TB_PoseZ.ReadOnly = true;
            this.TB_PoseZ.Size = new System.Drawing.Size(83, 26);
            this.TB_PoseZ.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(259, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Z : ";
            // 
            // TB_PoseY
            // 
            this.TB_PoseY.Enabled = false;
            this.TB_PoseY.Location = new System.Drawing.Point(163, 8);
            this.TB_PoseY.Name = "TB_PoseY";
            this.TB_PoseY.ReadOnly = true;
            this.TB_PoseY.Size = new System.Drawing.Size(83, 26);
            this.TB_PoseY.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(136, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Y : ";
            // 
            // TB_PoseX
            // 
            this.TB_PoseX.Enabled = false;
            this.TB_PoseX.Location = new System.Drawing.Point(41, 8);
            this.TB_PoseX.Name = "TB_PoseX";
            this.TB_PoseX.ReadOnly = true;
            this.TB_PoseX.Size = new System.Drawing.Size(83, 26);
            this.TB_PoseX.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 11);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(32, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "X : ";
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnHome.Location = new System.Drawing.Point(209, 714);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(185, 35);
            this.btnHome.TabIndex = 73;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnSaveCurrentPose
            // 
            this.btnSaveCurrentPose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSaveCurrentPose.Enabled = false;
            this.btnSaveCurrentPose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCurrentPose.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnSaveCurrentPose.Location = new System.Drawing.Point(209, 435);
            this.btnSaveCurrentPose.Name = "btnSaveCurrentPose";
            this.btnSaveCurrentPose.Size = new System.Drawing.Size(185, 35);
            this.btnSaveCurrentPose.TabIndex = 72;
            this.btnSaveCurrentPose.Text = "Save Current Pose";
            this.btnSaveCurrentPose.UseVisualStyleBackColor = false;
            this.btnSaveCurrentPose.Click += new System.EventHandler(this.btnSaveCurrentPose_Click);
            // 
            // btnTeachStart
            // 
            this.btnTeachStart.Location = new System.Drawing.Point(292, 20);
            this.btnTeachStart.Name = "btnTeachStart";
            this.btnTeachStart.Size = new System.Drawing.Size(100, 65);
            this.btnTeachStart.TabIndex = 5;
            this.btnTeachStart.Text = "Set TeachPose";
            this.btnTeachStart.UseVisualStyleBackColor = true;
            this.btnTeachStart.Click += new System.EventHandler(this.btnTeachStart_Click);
            // 
            // CB_SourceModule
            // 
            this.CB_SourceModule.FormattingEnabled = true;
            this.CB_SourceModule.Location = new System.Drawing.Point(138, 24);
            this.CB_SourceModule.Name = "CB_SourceModule";
            this.CB_SourceModule.Size = new System.Drawing.Size(145, 28);
            this.CB_SourceModule.TabIndex = 1;
            this.CB_SourceModule.SelectedIndexChanged += new System.EventHandler(this.CB_SourceModule_SelectedIndexChanged);
            this.CB_SourceModule.EnabledChanged += new System.EventHandler(this.CB_SourceModule_EnabledChanged);
            // 
            // lblMouduleStage
            // 
            this.lblMouduleStage.AutoSize = true;
            this.lblMouduleStage.Location = new System.Drawing.Point(9, 27);
            this.lblMouduleStage.Name = "lblMouduleStage";
            this.lblMouduleStage.Size = new System.Drawing.Size(120, 20);
            this.lblMouduleStage.TabIndex = 0;
            this.lblMouduleStage.Text = "Module Stage : ";
            // 
            // BtRunLot
            // 
            this.BtRunLot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.BtRunLot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtRunLot.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtRunLot.Location = new System.Drawing.Point(26, 789);
            this.BtRunLot.Name = "BtRunLot";
            this.BtRunLot.Size = new System.Drawing.Size(190, 35);
            this.BtRunLot.TabIndex = 63;
            this.BtRunLot.Text = "Run Lot";
            this.BtRunLot.UseVisualStyleBackColor = false;
            this.BtRunLot.Visible = false;
            this.BtRunLot.Click += new System.EventHandler(this.BtRunLotPage_Click);
            // 
            // tabLog
            // 
            this.tabLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabLog.Controls.Add(this.LogSplit);
            this.tabLog.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabLog.Location = new System.Drawing.Point(4, 33);
            this.tabLog.Name = "tabLog";
            this.tabLog.Padding = new System.Windows.Forms.Padding(3);
            this.tabLog.Size = new System.Drawing.Size(1738, 901);
            this.tabLog.TabIndex = 1;
            this.tabLog.Text = "Log";
            // 
            // LogSplit
            // 
            this.LogSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LogSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogSplit.IsSplitterFixed = true;
            this.LogSplit.Location = new System.Drawing.Point(3, 3);
            this.LogSplit.Name = "LogSplit";
            // 
            // LogSplit.Panel1
            // 
            this.LogSplit.Panel1.Controls.Add(this.LogListSplit);
            // 
            // LogSplit.Panel2
            // 
            this.LogSplit.Panel2.Controls.Add(this.Log);
            this.LogSplit.Size = new System.Drawing.Size(1732, 895);
            this.LogSplit.SplitterDistance = 303;
            this.LogSplit.TabIndex = 0;
            // 
            // LogListSplit
            // 
            this.LogListSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LogListSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogListSplit.Location = new System.Drawing.Point(0, 0);
            this.LogListSplit.Name = "LogListSplit";
            this.LogListSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // LogListSplit.Panel1
            // 
            this.LogListSplit.Panel1.Controls.Add(this.LogOpenFolderBtn);
            this.LogListSplit.Panel1.Controls.Add(this.LogRefreshBtn);
            this.LogListSplit.Panel1.Controls.Add(this.GB_LogDataLoad);
            // 
            // LogListSplit.Panel2
            // 
            this.LogListSplit.Panel2.Controls.Add(this.LogTree);
            this.LogListSplit.Size = new System.Drawing.Size(303, 895);
            this.LogListSplit.SplitterDistance = 132;
            this.LogListSplit.TabIndex = 0;
            // 
            // LogOpenFolderBtn
            // 
            this.LogOpenFolderBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LogOpenFolderBtn.Location = new System.Drawing.Point(6, 107);
            this.LogOpenFolderBtn.Name = "LogOpenFolderBtn";
            this.LogOpenFolderBtn.Size = new System.Drawing.Size(150, 32);
            this.LogOpenFolderBtn.TabIndex = 13;
            this.LogOpenFolderBtn.Text = "Open Log Folder";
            this.LogOpenFolderBtn.UseVisualStyleBackColor = true;
            this.LogOpenFolderBtn.Click += new System.EventHandler(this.LogOpenFolderBtn_Click);
            // 
            // LogRefreshBtn
            // 
            this.LogRefreshBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LogRefreshBtn.Location = new System.Drawing.Point(163, 107);
            this.LogRefreshBtn.Name = "LogRefreshBtn";
            this.LogRefreshBtn.Size = new System.Drawing.Size(150, 32);
            this.LogRefreshBtn.TabIndex = 14;
            this.LogRefreshBtn.Text = "Refresh Range";
            this.LogRefreshBtn.UseVisualStyleBackColor = true;
            this.LogRefreshBtn.Click += new System.EventHandler(this.LogRefreshBtn_Click);
            // 
            // GB_LogDataLoad
            // 
            this.GB_LogDataLoad.Controls.Add(this.HistorylogEnd);
            this.GB_LogDataLoad.Controls.Add(this.HistorylogStart);
            this.GB_LogDataLoad.Controls.Add(this.LabelLogDueDate);
            this.GB_LogDataLoad.Controls.Add(this.LabelLogDateFrom);
            this.GB_LogDataLoad.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.GB_LogDataLoad.Location = new System.Drawing.Point(6, 8);
            this.GB_LogDataLoad.Name = "GB_LogDataLoad";
            this.GB_LogDataLoad.Size = new System.Drawing.Size(308, 92);
            this.GB_LogDataLoad.TabIndex = 15;
            this.GB_LogDataLoad.TabStop = false;
            this.GB_LogDataLoad.Text = "Log data Search";
            // 
            // HistorylogEnd
            // 
            this.HistorylogEnd.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HistorylogEnd.Location = new System.Drawing.Point(97, 56);
            this.HistorylogEnd.Name = "HistorylogEnd";
            this.HistorylogEnd.Size = new System.Drawing.Size(205, 29);
            this.HistorylogEnd.TabIndex = 6;
            // 
            // HistorylogStart
            // 
            this.HistorylogStart.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HistorylogStart.Location = new System.Drawing.Point(97, 23);
            this.HistorylogStart.Name = "HistorylogStart";
            this.HistorylogStart.Size = new System.Drawing.Size(205, 29);
            this.HistorylogStart.TabIndex = 6;
            // 
            // LabelLogDueDate
            // 
            this.LabelLogDueDate.AutoSize = true;
            this.LabelLogDueDate.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelLogDueDate.Location = new System.Drawing.Point(6, 62);
            this.LabelLogDueDate.Name = "LabelLogDueDate";
            this.LabelLogDueDate.Size = new System.Drawing.Size(80, 20);
            this.LabelLogDueDate.TabIndex = 4;
            this.LabelLogDueDate.Text = "Due Date";
            // 
            // LabelLogDateFrom
            // 
            this.LabelLogDateFrom.AutoSize = true;
            this.LabelLogDateFrom.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelLogDateFrom.Location = new System.Drawing.Point(6, 29);
            this.LabelLogDateFrom.Name = "LabelLogDateFrom";
            this.LabelLogDateFrom.Size = new System.Drawing.Size(85, 20);
            this.LabelLogDateFrom.TabIndex = 4;
            this.LabelLogDateFrom.Text = "Date from";
            // 
            // LogTree
            // 
            this.LogTree.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.LogTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogTree.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LogTree.Location = new System.Drawing.Point(0, 0);
            this.LogTree.Name = "LogTree";
            this.LogTree.Size = new System.Drawing.Size(299, 755);
            this.LogTree.TabIndex = 2;
            this.LogTree.AfterCollapse += new System.Windows.Forms.TreeViewEventHandler(this.LogTree_AfterCollapse);
            this.LogTree.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.LogTree_BeforeExpand);
            this.LogTree.DoubleClick += new System.EventHandler(this.LogTree_DoubleClick);
            // 
            // Log
            // 
            this.Log.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Log.FolderPath = null;
            this.Log.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.Log.Location = new System.Drawing.Point(0, 0);
            this.Log.Margin = new System.Windows.Forms.Padding(365972);
            this.Log.Name = "Log";
            this.Log.SelectedIndex = 0;
            this.Log.Size = new System.Drawing.Size(1421, 891);
            this.Log.TabIndex = 0;
            this.Log.UserName = null;
            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabHistory.Controls.Add(this.HistorySplit);
            this.tabHistory.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabHistory.Location = new System.Drawing.Point(4, 33);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tabHistory.Size = new System.Drawing.Size(1738, 901);
            this.tabHistory.TabIndex = 2;
            this.tabHistory.Text = "History";
            // 
            // HistorySplit
            // 
            this.HistorySplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.HistorySplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistorySplit.Location = new System.Drawing.Point(3, 3);
            this.HistorySplit.Name = "HistorySplit";
            this.HistorySplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // HistorySplit.Panel1
            // 
            this.HistorySplit.Panel1.Controls.Add(this.GB_QryWaferINFO);
            this.HistorySplit.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            // 
            // HistorySplit.Panel2
            // 
            this.HistorySplit.Panel2.Controls.Add(this.HistoryBoatInfo);
            this.HistorySplit.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.HistorySplit.Size = new System.Drawing.Size(1732, 895);
            this.HistorySplit.SplitterDistance = 134;
            this.HistorySplit.TabIndex = 0;
            // 
            // GB_QryWaferINFO
            // 
            this.GB_QryWaferINFO.Controls.Add(this.HistoryQryEnd);
            this.GB_QryWaferINFO.Controls.Add(this.HistoryQryCJID);
            this.GB_QryWaferINFO.Controls.Add(this.HistoryQryCID);
            this.GB_QryWaferINFO.Controls.Add(this.HistoryQryStart);
            this.GB_QryWaferINFO.Controls.Add(this.HistoryQryLotID);
            this.GB_QryWaferINFO.Controls.Add(this.LabelDueDate);
            this.GB_QryWaferINFO.Controls.Add(this.LabelLotID);
            this.GB_QryWaferINFO.Controls.Add(this.LabelDateFrom);
            this.GB_QryWaferINFO.Controls.Add(this.LabelCJID);
            this.GB_QryWaferINFO.Controls.Add(this.HistoryQueryBtn);
            this.GB_QryWaferINFO.Controls.Add(this.LabelCarrierID);
            this.GB_QryWaferINFO.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.GB_QryWaferINFO.Location = new System.Drawing.Point(7, 8);
            this.GB_QryWaferINFO.Name = "GB_QryWaferINFO";
            this.GB_QryWaferINFO.Size = new System.Drawing.Size(768, 124);
            this.GB_QryWaferINFO.TabIndex = 10;
            this.GB_QryWaferINFO.TabStop = false;
            this.GB_QryWaferINFO.Text = "Optional Search condition";
            // 
            // HistoryQryEnd
            // 
            this.HistoryQryEnd.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HistoryQryEnd.Location = new System.Drawing.Point(511, 57);
            this.HistoryQryEnd.Name = "HistoryQryEnd";
            this.HistoryQryEnd.Size = new System.Drawing.Size(238, 29);
            this.HistoryQryEnd.TabIndex = 6;
            // 
            // HistoryQryCJID
            // 
            this.HistoryQryCJID.Location = new System.Drawing.Point(120, 90);
            this.HistoryQryCJID.Name = "HistoryQryCJID";
            this.HistoryQryCJID.Size = new System.Drawing.Size(268, 29);
            this.HistoryQryCJID.TabIndex = 0;
            // 
            // HistoryQryCID
            // 
            this.HistoryQryCID.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HistoryQryCID.Location = new System.Drawing.Point(120, 57);
            this.HistoryQryCID.Name = "HistoryQryCID";
            this.HistoryQryCID.Size = new System.Drawing.Size(268, 29);
            this.HistoryQryCID.TabIndex = 5;
            // 
            // HistoryQryStart
            // 
            this.HistoryQryStart.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HistoryQryStart.Location = new System.Drawing.Point(511, 24);
            this.HistoryQryStart.Name = "HistoryQryStart";
            this.HistoryQryStart.Size = new System.Drawing.Size(238, 29);
            this.HistoryQryStart.TabIndex = 6;
            // 
            // HistoryQryLotID
            // 
            this.HistoryQryLotID.Enabled = false;
            this.HistoryQryLotID.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HistoryQryLotID.Location = new System.Drawing.Point(120, 24);
            this.HistoryQryLotID.Name = "HistoryQryLotID";
            this.HistoryQryLotID.Size = new System.Drawing.Size(268, 29);
            this.HistoryQryLotID.TabIndex = 5;
            // 
            // LabelDueDate
            // 
            this.LabelDueDate.AutoSize = true;
            this.LabelDueDate.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelDueDate.Location = new System.Drawing.Point(396, 63);
            this.LabelDueDate.Name = "LabelDueDate";
            this.LabelDueDate.Size = new System.Drawing.Size(80, 20);
            this.LabelDueDate.TabIndex = 4;
            this.LabelDueDate.Text = "Due Date";
            // 
            // LabelLotID
            // 
            this.LabelLotID.AutoSize = true;
            this.LabelLotID.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelLotID.Location = new System.Drawing.Point(42, 30);
            this.LabelLotID.Name = "LabelLotID";
            this.LabelLotID.Size = new System.Drawing.Size(50, 20);
            this.LabelLotID.TabIndex = 4;
            this.LabelLotID.Text = "LotID";
            // 
            // LabelDateFrom
            // 
            this.LabelDateFrom.AutoSize = true;
            this.LabelDateFrom.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelDateFrom.Location = new System.Drawing.Point(396, 30);
            this.LabelDateFrom.Name = "LabelDateFrom";
            this.LabelDateFrom.Size = new System.Drawing.Size(85, 20);
            this.LabelDateFrom.TabIndex = 4;
            this.LabelDateFrom.Text = "Date from";
            // 
            // LabelCJID
            // 
            this.LabelCJID.AutoSize = true;
            this.LabelCJID.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelCJID.Location = new System.Drawing.Point(49, 95);
            this.LabelCJID.Name = "LabelCJID";
            this.LabelCJID.Size = new System.Drawing.Size(43, 20);
            this.LabelCJID.TabIndex = 4;
            this.LabelCJID.Text = "CJID";
            // 
            // HistoryQueryBtn
            // 
            this.HistoryQueryBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HistoryQueryBtn.Location = new System.Drawing.Point(405, 94);
            this.HistoryQueryBtn.Name = "HistoryQueryBtn";
            this.HistoryQueryBtn.Size = new System.Drawing.Size(345, 27);
            this.HistoryQueryBtn.TabIndex = 3;
            this.HistoryQueryBtn.Text = "Search";
            this.HistoryQueryBtn.UseVisualStyleBackColor = true;
            this.HistoryQueryBtn.Click += new System.EventHandler(this.HistoryQueryBtn_Click);
            // 
            // LabelCarrierID
            // 
            this.LabelCarrierID.AutoSize = true;
            this.LabelCarrierID.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelCarrierID.Location = new System.Drawing.Point(15, 63);
            this.LabelCarrierID.Name = "LabelCarrierID";
            this.LabelCarrierID.Size = new System.Drawing.Size(77, 20);
            this.LabelCarrierID.TabIndex = 4;
            this.LabelCarrierID.Text = "CarrierID";
            // 
            // HistoryBoatInfo
            // 
            this.HistoryBoatInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.HistoryBoatInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.HistoryBoatInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistoryBoatInfo.Location = new System.Drawing.Point(0, 0);
            this.HistoryBoatInfo.Name = "HistoryBoatInfo";
            this.HistoryBoatInfo.RowHeadersVisible = false;
            this.HistoryBoatInfo.RowTemplate.Height = 24;
            this.HistoryBoatInfo.Size = new System.Drawing.Size(1728, 753);
            this.HistoryBoatInfo.TabIndex = 3;
            this.HistoryBoatInfo.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.HistoryBoatInfo_CellPainting);
            // 
            // tabSetting
            // 
            this.tabSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabSetting.Controls.Add(this.SettingSplit);
            this.tabSetting.Location = new System.Drawing.Point(4, 33);
            this.tabSetting.Name = "tabSetting";
            this.tabSetting.Padding = new System.Windows.Forms.Padding(3);
            this.tabSetting.Size = new System.Drawing.Size(1738, 901);
            this.tabSetting.TabIndex = 3;
            this.tabSetting.Text = "Setting";
            // 
            // SettingSplit
            // 
            this.SettingSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SettingSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SettingSplit.IsSplitterFixed = true;
            this.SettingSplit.Location = new System.Drawing.Point(3, 3);
            this.SettingSplit.Name = "SettingSplit";
            this.SettingSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // SettingSplit.Panel1
            // 
            this.SettingSplit.Panel1.Controls.Add(this.BG_ConnectionSetting);
            this.SettingSplit.Panel1.Controls.Add(this.BG_SECSSetting);
            // 
            // SettingSplit.Panel2
            // 
            this.SettingSplit.Panel2.Controls.Add(this.Core);
            this.SettingSplit.Size = new System.Drawing.Size(1732, 895);
            this.SettingSplit.SplitterDistance = 77;
            this.SettingSplit.TabIndex = 57;
            // 
            // BG_ConnectionSetting
            // 
            this.BG_ConnectionSetting.Controls.Add(this.BtDisconnect);
            this.BG_ConnectionSetting.Controls.Add(this.BtReconnect);
            this.BG_ConnectionSetting.Controls.Add(this.ConnectSelect);
            this.BG_ConnectionSetting.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BG_ConnectionSetting.Location = new System.Drawing.Point(592, 14);
            this.BG_ConnectionSetting.Name = "BG_ConnectionSetting";
            this.BG_ConnectionSetting.Size = new System.Drawing.Size(703, 67);
            this.BG_ConnectionSetting.TabIndex = 7;
            this.BG_ConnectionSetting.TabStop = false;
            this.BG_ConnectionSetting.Text = "Connection";
            // 
            // BtDisconnect
            // 
            this.BtDisconnect.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtDisconnect.Location = new System.Drawing.Point(237, 28);
            this.BtDisconnect.Name = "BtDisconnect";
            this.BtDisconnect.Size = new System.Drawing.Size(225, 27);
            this.BtDisconnect.TabIndex = 0;
            this.BtDisconnect.Text = "Disconnect";
            this.BtDisconnect.UseVisualStyleBackColor = true;
            this.BtDisconnect.Click += new System.EventHandler(this.BtDisconnect_Click);
            // 
            // BtReconnect
            // 
            this.BtReconnect.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtReconnect.Location = new System.Drawing.Point(468, 29);
            this.BtReconnect.Name = "BtReconnect";
            this.BtReconnect.Size = new System.Drawing.Size(225, 27);
            this.BtReconnect.TabIndex = 0;
            this.BtReconnect.Text = "Reconnect";
            this.BtReconnect.UseVisualStyleBackColor = true;
            this.BtReconnect.Click += new System.EventHandler(this.BtReconnect_Click);
            // 
            // ConnectSelect
            // 
            this.ConnectSelect.BackColor = System.Drawing.SystemColors.Window;
            this.ConnectSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ConnectSelect.FormattingEnabled = true;
            this.ConnectSelect.Location = new System.Drawing.Point(6, 28);
            this.ConnectSelect.Name = "ConnectSelect";
            this.ConnectSelect.Size = new System.Drawing.Size(225, 28);
            this.ConnectSelect.TabIndex = 3;
            // 
            // BG_SECSSetting
            // 
            this.BG_SECSSetting.Controls.Add(this.BtLocal);
            this.BG_SECSSetting.Controls.Add(this.BtRemote);
            this.BG_SECSSetting.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BG_SECSSetting.Location = new System.Drawing.Point(12, 14);
            this.BG_SECSSetting.Name = "BG_SECSSetting";
            this.BG_SECSSetting.Size = new System.Drawing.Size(559, 67);
            this.BG_SECSSetting.TabIndex = 8;
            this.BG_SECSSetting.TabStop = false;
            this.BG_SECSSetting.Text = "SECS";
            // 
            // BtLocal
            // 
            this.BtLocal.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtLocal.Location = new System.Drawing.Point(11, 29);
            this.BtLocal.Name = "BtLocal";
            this.BtLocal.Size = new System.Drawing.Size(225, 27);
            this.BtLocal.TabIndex = 1;
            this.BtLocal.Text = "Local";
            this.BtLocal.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtLocal.UseVisualStyleBackColor = true;
            this.BtLocal.Click += new System.EventHandler(this.BtLocal_Click);
            // 
            // BtRemote
            // 
            this.BtRemote.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtRemote.Location = new System.Drawing.Point(251, 29);
            this.BtRemote.Name = "BtRemote";
            this.BtRemote.Size = new System.Drawing.Size(225, 27);
            this.BtRemote.TabIndex = 1;
            this.BtRemote.Text = "Remote";
            this.BtRemote.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtRemote.UseVisualStyleBackColor = true;
            this.BtRemote.Click += new System.EventHandler(this.BtRemote_Click);
            // 
            // Core
            // 
            this.Core.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Core.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Core.Location = new System.Drawing.Point(0, 0);
            this.Core.Margin = new System.Windows.Forms.Padding(5);
            this.Core.Name = "Core";
            this.Core.Size = new System.Drawing.Size(1728, 810);
            this.Core.TabIndex = 0;
            // 
            // tabAbout
            // 
            this.tabAbout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabAbout.Controls.Add(this.AboutSplit);
            this.tabAbout.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabAbout.Location = new System.Drawing.Point(4, 33);
            this.tabAbout.Name = "tabAbout";
            this.tabAbout.Padding = new System.Windows.Forms.Padding(3);
            this.tabAbout.Size = new System.Drawing.Size(1738, 901);
            this.tabAbout.TabIndex = 5;
            this.tabAbout.Text = "About";
            // 
            // AboutSplit
            // 
            this.AboutSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AboutSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.AboutSplit.IsSplitterFixed = true;
            this.AboutSplit.Location = new System.Drawing.Point(3, 3);
            this.AboutSplit.Name = "AboutSplit";
            this.AboutSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // AboutSplit.Panel1
            // 
            this.AboutSplit.Panel1.Controls.Add(this.groupBox5);
            // 
            // AboutSplit.Panel2
            // 
            this.AboutSplit.Panel2.Controls.Add(this.groupBox6);
            this.AboutSplit.Size = new System.Drawing.Size(1732, 895);
            this.AboutSplit.SplitterDistance = 170;
            this.AboutSplit.TabIndex = 0;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.AboutEFEMManual);
            this.groupBox5.Controls.Add(this.AboutToolManual);
            this.groupBox5.Controls.Add(this.AboutUIManual);
            this.groupBox5.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox5.Location = new System.Drawing.Point(4, 5);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(269, 144);
            this.groupBox5.TabIndex = 2;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "User Manuals";
            // 
            // AboutEFEMManual
            // 
            this.AboutEFEMManual.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.AboutEFEMManual.Location = new System.Drawing.Point(6, 101);
            this.AboutEFEMManual.Name = "AboutEFEMManual";
            this.AboutEFEMManual.Size = new System.Drawing.Size(255, 33);
            this.AboutEFEMManual.TabIndex = 1;
            this.AboutEFEMManual.Text = "EFEM Manual";
            this.AboutEFEMManual.UseVisualStyleBackColor = true;
            this.AboutEFEMManual.Click += new System.EventHandler(this.AboutEFEMManual_Click);
            // 
            // AboutToolManual
            // 
            this.AboutToolManual.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.AboutToolManual.Location = new System.Drawing.Point(6, 62);
            this.AboutToolManual.Name = "AboutToolManual";
            this.AboutToolManual.Size = new System.Drawing.Size(255, 33);
            this.AboutToolManual.TabIndex = 1;
            this.AboutToolManual.Text = "Tool Manual";
            this.AboutToolManual.UseVisualStyleBackColor = true;
            this.AboutToolManual.Click += new System.EventHandler(this.AboutToolManual_Click);
            // 
            // AboutUIManual
            // 
            this.AboutUIManual.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.AboutUIManual.Location = new System.Drawing.Point(6, 26);
            this.AboutUIManual.Name = "AboutUIManual";
            this.AboutUIManual.Size = new System.Drawing.Size(255, 33);
            this.AboutUIManual.TabIndex = 1;
            this.AboutUIManual.Text = "EFEM UI Manual";
            this.AboutUIManual.UseVisualStyleBackColor = true;
            this.AboutUIManual.Click += new System.EventHandler(this.AboutUIManual_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.AboutMessage);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox6.Font = new System.Drawing.Font("微軟正黑體", 12.12F);
            this.groupBox6.Location = new System.Drawing.Point(0, 0);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(1732, 721);
            this.groupBox6.TabIndex = 3;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Notes";
            // 
            // AboutMessage
            // 
            this.AboutMessage.BackColor = System.Drawing.SystemColors.Control;
            this.AboutMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AboutMessage.Font = new System.Drawing.Font("新細明體", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.AboutMessage.Location = new System.Drawing.Point(3, 25);
            this.AboutMessage.Multiline = true;
            this.AboutMessage.Name = "AboutMessage";
            this.AboutMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.AboutMessage.Size = new System.Drawing.Size(1726, 693);
            this.AboutMessage.TabIndex = 0;
            // 
            // TimeSplit
            // 
            this.TimeSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimeSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.TimeSplit.IsSplitterFixed = true;
            this.TimeSplit.Location = new System.Drawing.Point(0, 0);
            this.TimeSplit.Name = "TimeSplit";
            // 
            // TimeSplit.Panel1
            // 
            this.TimeSplit.Panel1.Controls.Add(this.ShowTime);
            this.TimeSplit.Size = new System.Drawing.Size(1746, 26);
            this.TimeSplit.SplitterDistance = 200;
            this.TimeSplit.TabIndex = 0;
            // 
            // ShowTime
            // 
            this.ShowTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ShowTime.Location = new System.Drawing.Point(0, 0);
            this.ShowTime.Name = "ShowTime";
            this.ShowTime.Size = new System.Drawing.Size(200, 29);
            this.ShowTime.TabIndex = 12;
            this.ShowTime.Text = "yyyy-MM-dd HH:mm:ss";
            this.ShowTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // LOGOSplit
            // 
            this.LOGOSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LOGOSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LOGOSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.LOGOSplit.IsSplitterFixed = true;
            this.LOGOSplit.Location = new System.Drawing.Point(0, 0);
            this.LOGOSplit.Name = "LOGOSplit";
            this.LOGOSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // LOGOSplit.Panel1
            // 
            this.LOGOSplit.Panel1.Controls.Add(this.TopRightLogo);
            // 
            // LOGOSplit.Panel2
            // 
            this.LOGOSplit.Panel2.Controls.Add(this.BtExit);
            this.LOGOSplit.Panel2.Controls.Add(this.BtAbout);
            this.LOGOSplit.Panel2.Controls.Add(this.BtLogin);
            this.LOGOSplit.Panel2.Controls.Add(this.BtSetting);
            this.LOGOSplit.Panel2.Controls.Add(this.BtHistory);
            this.LOGOSplit.Panel2.Controls.Add(this.BtLog);
            this.LOGOSplit.Panel2.Controls.Add(this.BtOperation);
            this.LOGOSplit.Panel2.Controls.Add(this.BtMonitor);
            this.LOGOSplit.Size = new System.Drawing.Size(166, 1100);
            this.LOGOSplit.SplitterDistance = 120;
            this.LOGOSplit.TabIndex = 0;
            // 
            // TopRightLogo
            // 
            this.TopRightLogo.Controls.Add(this.AMLLogo);
            this.TopRightLogo.Controls.Add(this.VersionLabel);
            this.TopRightLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TopRightLogo.Location = new System.Drawing.Point(0, 0);
            this.TopRightLogo.Name = "TopRightLogo";
            this.TopRightLogo.Size = new System.Drawing.Size(162, 116);
            this.TopRightLogo.TabIndex = 10;
            // 
            // AMLLogo
            // 
            this.AMLLogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("AMLLogo.BackgroundImage")));
            this.AMLLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.AMLLogo.InitialImage = null;
            this.AMLLogo.Location = new System.Drawing.Point(22, 23);
            this.AMLLogo.Name = "AMLLogo";
            this.AMLLogo.Size = new System.Drawing.Size(120, 49);
            this.AMLLogo.TabIndex = 10;
            this.AMLLogo.TabStop = false;
            // 
            // BtExit
            // 
            this.BtExit.AutoSize = true;
            this.BtExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtExit.BackgroundImage")));
            this.BtExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtExit.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtExit.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtExit.Location = new System.Drawing.Point(0, 833);
            this.BtExit.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtExit.Name = "BtExit";
            this.BtExit.Size = new System.Drawing.Size(162, 119);
            this.BtExit.TabIndex = 1;
            this.BtExit.TabStop = false;
            this.BtExit.Text = "Exit";
            this.BtExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtExit.UseVisualStyleBackColor = true;
            this.BtExit.Click += new System.EventHandler(this.BtExit_Click);
            // 
            // BtAbout
            // 
            this.BtAbout.AutoSize = true;
            this.BtAbout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtAbout.BackgroundImage")));
            this.BtAbout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtAbout.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtAbout.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtAbout.Location = new System.Drawing.Point(0, 714);
            this.BtAbout.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtAbout.Name = "BtAbout";
            this.BtAbout.Size = new System.Drawing.Size(162, 119);
            this.BtAbout.TabIndex = 1;
            this.BtAbout.TabStop = false;
            this.BtAbout.Text = "About";
            this.BtAbout.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtAbout.UseVisualStyleBackColor = true;
            this.BtAbout.Click += new System.EventHandler(this.BtAbout_Click);
            // 
            // BtLogin
            // 
            this.BtLogin.AutoSize = true;
            this.BtLogin.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtLogin.BackgroundImage")));
            this.BtLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtLogin.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtLogin.Location = new System.Drawing.Point(0, 595);
            this.BtLogin.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtLogin.Name = "BtLogin";
            this.BtLogin.Size = new System.Drawing.Size(162, 119);
            this.BtLogin.TabIndex = 1;
            this.BtLogin.TabStop = false;
            this.BtLogin.Text = "Login";
            this.BtLogin.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtLogin.UseVisualStyleBackColor = true;
            this.BtLogin.Click += new System.EventHandler(this.BtLogin_Click);
            // 
            // BtSetting
            // 
            this.BtSetting.AutoSize = true;
            this.BtSetting.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtSetting.BackgroundImage")));
            this.BtSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtSetting.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtSetting.Enabled = false;
            this.BtSetting.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtSetting.Location = new System.Drawing.Point(0, 476);
            this.BtSetting.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtSetting.Name = "BtSetting";
            this.BtSetting.Size = new System.Drawing.Size(162, 119);
            this.BtSetting.TabIndex = 1;
            this.BtSetting.TabStop = false;
            this.BtSetting.Text = "Setting";
            this.BtSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtSetting.UseVisualStyleBackColor = true;
            this.BtSetting.Click += new System.EventHandler(this.BtSetting_Click);
            // 
            // BtHistory
            // 
            this.BtHistory.AutoSize = true;
            this.BtHistory.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtHistory.BackgroundImage")));
            this.BtHistory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtHistory.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtHistory.Location = new System.Drawing.Point(0, 357);
            this.BtHistory.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtHistory.Name = "BtHistory";
            this.BtHistory.Size = new System.Drawing.Size(162, 119);
            this.BtHistory.TabIndex = 1;
            this.BtHistory.TabStop = false;
            this.BtHistory.Text = "History";
            this.BtHistory.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtHistory.UseVisualStyleBackColor = true;
            this.BtHistory.Click += new System.EventHandler(this.BtHistory_Click);
            // 
            // BtLog
            // 
            this.BtLog.AutoSize = true;
            this.BtLog.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtLog.BackgroundImage")));
            this.BtLog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtLog.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtLog.Location = new System.Drawing.Point(0, 238);
            this.BtLog.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtLog.Name = "BtLog";
            this.BtLog.Size = new System.Drawing.Size(162, 119);
            this.BtLog.TabIndex = 1;
            this.BtLog.TabStop = false;
            this.BtLog.Text = "Log";
            this.BtLog.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtLog.UseVisualStyleBackColor = true;
            this.BtLog.Click += new System.EventHandler(this.BtLog_Click);
            // 
            // BtOperation
            // 
            this.BtOperation.AutoSize = true;
            this.BtOperation.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtOperation.BackgroundImage")));
            this.BtOperation.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtOperation.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtOperation.Enabled = false;
            this.BtOperation.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtOperation.Location = new System.Drawing.Point(0, 119);
            this.BtOperation.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtOperation.Name = "BtOperation";
            this.BtOperation.Size = new System.Drawing.Size(162, 119);
            this.BtOperation.TabIndex = 1;
            this.BtOperation.TabStop = false;
            this.BtOperation.Text = "Operation";
            this.BtOperation.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtOperation.UseVisualStyleBackColor = true;
            this.BtOperation.Click += new System.EventHandler(this.BtOperation_Click);
            // 
            // BtMonitor
            // 
            this.BtMonitor.AutoSize = true;
            this.BtMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.BtMonitor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtMonitor.BackgroundImage")));
            this.BtMonitor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtMonitor.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtMonitor.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BtMonitor.Location = new System.Drawing.Point(0, 0);
            this.BtMonitor.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtMonitor.Name = "BtMonitor";
            this.BtMonitor.Size = new System.Drawing.Size(162, 119);
            this.BtMonitor.TabIndex = 1;
            this.BtMonitor.TabStop = false;
            this.BtMonitor.Text = "Monitor";
            this.BtMonitor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtMonitor.UseVisualStyleBackColor = false;
            this.BtMonitor.Click += new System.EventHandler(this.BtMonitor_Click);
            // 
            // UI
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(1920, 1100);
            this.Controls.Add(this.ButtonSplit);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1920, 1280);
            this.MinimumSize = new System.Drawing.Size(1918, 1030);
            this.Name = "UI";
            this.Text = "AML_Auto";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.UI_FormClosed);
            this.Load += new System.EventHandler(this.UI_Load);
            this.ButtonSplit.Panel1.ResumeLayout(false);
            this.ButtonSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ButtonSplit)).EndInit();
            this.ButtonSplit.ResumeLayout(false);
            this.MainSplit.Panel1.ResumeLayout(false);
            this.MainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MainSplit)).EndInit();
            this.MainSplit.ResumeLayout(false);
            this.ControlModeSplit.Panel1.ResumeLayout(false);
            this.ControlModeSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ControlModeSplit)).EndInit();
            this.ControlModeSplit.ResumeLayout(false);
            this.StatusSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.StatusSplit)).EndInit();
            this.StatusSplit.ResumeLayout(false);
            this.ToolBarSplit.Panel1.ResumeLayout(false);
            this.ToolBarSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ToolBarSplit)).EndInit();
            this.ToolBarSplit.ResumeLayout(false);
            this.SystemPanel.ResumeLayout(false);
            this.tabLogin.ResumeLayout(false);
            this.LoginSplit.Panel1.ResumeLayout(false);
            this.LoginSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LoginSplit)).EndInit();
            this.LoginSplit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TSMClogo)).EndInit();
            this.LGAccessTab.ResumeLayout(false);
            this.Guest.ResumeLayout(false);
            this.Guest.PerformLayout();
            this.LGLoginGB.ResumeLayout(false);
            this.LGLoginGB.PerformLayout();
            this.LGlogin.ResumeLayout(false);
            this.LGDeleteGB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LGAccountTable)).EndInit();
            this.AddAccountGB.ResumeLayout(false);
            this.AddAccountGB.PerformLayout();
            this.LGChangeGB.ResumeLayout(false);
            this.LGChangeGB.PerformLayout();
            this.LGUserGB.ResumeLayout(false);
            this.LGUserGB.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.MonitorSplit1.Panel1.ResumeLayout(false);
            this.MonitorSplit1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MonitorSplit1)).EndInit();
            this.MonitorSplit1.ResumeLayout(false);
            this.GBOperation.ResumeLayout(false);
            this.OpTab.ResumeLayout(false);
            this.PageMon.ResumeLayout(false);
            this.PageMon.PerformLayout();
            this.grpLoaderCmd.ResumeLayout(false);
            this.grpLoaderCmd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_LotInformation)).EndInit();
            this.PageTeach.ResumeLayout(false);
            this.TeachingTab.ResumeLayout(false);
            this.PageCalibCam.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_RobotPoses)).EndInit();
            this.GB_CameraCalib.ResumeLayout(false);
            this.GB_CameraCalib.PerformLayout();
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCameraView)).EndInit();
            this.panCamManual.ResumeLayout(false);
            this.PageRobotTeach.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IO_PS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_PL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_Trigger)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_Lock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IO_Clamp)).EndInit();
            this.panRobotTeachBtns.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabLog.ResumeLayout(false);
            this.LogSplit.Panel1.ResumeLayout(false);
            this.LogSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LogSplit)).EndInit();
            this.LogSplit.ResumeLayout(false);
            this.LogListSplit.Panel1.ResumeLayout(false);
            this.LogListSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LogListSplit)).EndInit();
            this.LogListSplit.ResumeLayout(false);
            this.GB_LogDataLoad.ResumeLayout(false);
            this.GB_LogDataLoad.PerformLayout();
            this.tabHistory.ResumeLayout(false);
            this.HistorySplit.Panel1.ResumeLayout(false);
            this.HistorySplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.HistorySplit)).EndInit();
            this.HistorySplit.ResumeLayout(false);
            this.GB_QryWaferINFO.ResumeLayout(false);
            this.GB_QryWaferINFO.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistoryBoatInfo)).EndInit();
            this.tabSetting.ResumeLayout(false);
            this.SettingSplit.Panel1.ResumeLayout(false);
            this.SettingSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SettingSplit)).EndInit();
            this.SettingSplit.ResumeLayout(false);
            this.BG_ConnectionSetting.ResumeLayout(false);
            this.BG_SECSSetting.ResumeLayout(false);
            this.tabAbout.ResumeLayout(false);
            this.AboutSplit.Panel1.ResumeLayout(false);
            this.AboutSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AboutSplit)).EndInit();
            this.AboutSplit.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.TimeSplit.Panel1.ResumeLayout(false);
            this.TimeSplit.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TimeSplit)).EndInit();
            this.TimeSplit.ResumeLayout(false);
            this.LOGOSplit.Panel1.ResumeLayout(false);
            this.LOGOSplit.Panel2.ResumeLayout(false);
            this.LOGOSplit.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LOGOSplit)).EndInit();
            this.LOGOSplit.ResumeLayout(false);
            this.TopRightLogo.ResumeLayout(false);
            this.TopRightLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AMLLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtMonitor;
        private System.Windows.Forms.Button BtOperation;
        private System.Windows.Forms.Button BtLog;
        private System.Windows.Forms.NotifyIcon UI_Icon;
        private System.Windows.Forms.Timer Timer1;
        private System.Windows.Forms.Label VersionLabel;
        private System.Windows.Forms.SplitContainer ButtonSplit;
        private System.Windows.Forms.SplitContainer MainSplit;
        private System.Windows.Forms.Panel TopRightLogo;
        private System.Windows.Forms.SplitContainer ToolBarSplit;
        private System.Windows.Forms.SplitContainer ControlModeSplit;
        private System.Windows.Forms.SplitContainer LOGOSplit;
        private System.Windows.Forms.SplitContainer TimeSplit;
        private System.Windows.Forms.TextBox ShowTime;
        private System.Windows.Forms.TabControl SystemPanel;
        private System.Windows.Forms.TabPage tabMain;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.TabPage tabSetting;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.SplitContainer LoginSplit;
        private System.Windows.Forms.TabControl LGAccessTab;
        private System.Windows.Forms.TabPage Guest;
        private System.Windows.Forms.Label LGLoginMessage;
        private System.Windows.Forms.TabPage LGlogin;
        private System.Windows.Forms.GroupBox LGChangeGB;
        private System.Windows.Forms.Button LGChangePasswordBtn;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.TextBox LGChangeNew2;
        private System.Windows.Forms.TextBox LGChangeNew;
        private System.Windows.Forms.TextBox LGChangeOld;
        private System.Windows.Forms.GroupBox LGUserGB;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label LGUserLastLogin;
        private System.Windows.Forms.Label LGUserAccess;
        private System.Windows.Forms.Label LGUserAccount;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Button LGLogOutBtn;
        private System.Windows.Forms.TabPage tabAbout;
        private System.Windows.Forms.SplitContainer AboutSplit;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button AboutEFEMManual;
        private System.Windows.Forms.Button AboutToolManual;
        private System.Windows.Forms.Button AboutUIManual;
        private System.Windows.Forms.Button BtExit;
        private System.Windows.Forms.Button BtAbout;
        private System.Windows.Forms.Button BtLogin;
        private System.Windows.Forms.Button BtSetting;
        private System.Windows.Forms.Button BtHistory;
        private System.Windows.Forms.GroupBox LGLoginGB;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Button LGLoginBtn;
        private System.Windows.Forms.TextBox LGPassword;
        private System.Windows.Forms.TextBox LGAccount;
        private System.Windows.Forms.GroupBox BG_SECSSetting;
        private System.Windows.Forms.Button BtLocal;
        private System.Windows.Forms.Button BtRemote;
        private System.Windows.Forms.GroupBox BG_ConnectionSetting;
        private System.Windows.Forms.Button BtDisconnect;
        private System.Windows.Forms.Button BtReconnect;
        private System.Windows.Forms.ComboBox ConnectSelect;
        private System.Windows.Forms.GroupBox LGDeleteGB;
        private System.Windows.Forms.DataGridView LGAccountTable;
        private System.Windows.Forms.Button LGDeleteBtn;
        private System.Windows.Forms.Button LGRefresh;
        private System.Windows.Forms.GroupBox AddAccountGB;
        private System.Windows.Forms.Label label_Authority;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Button LGAddNewAccountBtn;
        private System.Windows.Forms.ComboBox LGAddAuthority;
        private System.Windows.Forms.TextBox LGAddPassword2;
        private System.Windows.Forms.TextBox LGAddPassword;
        private System.Windows.Forms.TextBox LGAddAccount;
        private System.Windows.Forms.SplitContainer LogSplit;
        private System.Windows.Forms.SplitContainer LogListSplit;
        private System.Windows.Forms.Button LogOpenFolderBtn;
        private System.Windows.Forms.Button LogRefreshBtn;
        private System.Windows.Forms.GroupBox GB_LogDataLoad;
        private System.Windows.Forms.DateTimePicker HistorylogEnd;
        private System.Windows.Forms.DateTimePicker HistorylogStart;
        private System.Windows.Forms.Label LabelLogDueDate;
        private System.Windows.Forms.Label LabelLogDateFrom;
        private System.Windows.Forms.TreeView LogTree;
        private System.Windows.Forms.SplitContainer HistorySplit;
        private System.Windows.Forms.GroupBox GB_QryWaferINFO;
        private System.Windows.Forms.DateTimePicker HistoryQryEnd;
        private System.Windows.Forms.TextBox HistoryQryCJID;
        private System.Windows.Forms.TextBox HistoryQryCID;
        private System.Windows.Forms.DateTimePicker HistoryQryStart;
        private System.Windows.Forms.TextBox HistoryQryLotID;
        private System.Windows.Forms.Label LabelDueDate;
        private System.Windows.Forms.Label LabelLotID;
        private System.Windows.Forms.Label LabelDateFrom;
        private System.Windows.Forms.Label LabelCJID;
        private System.Windows.Forms.Button HistoryQueryBtn;
        private System.Windows.Forms.Label LabelCarrierID;
        private System.Windows.Forms.DataGridView HistoryBoatInfo;
        private System.Windows.Forms.Label LGAddMessage;
        private System.Windows.Forms.SplitContainer StatusSplit;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TextBox AboutMessage;
        private System.Windows.Forms.SplitContainer MonitorSplit1;
        private System.Windows.Forms.PictureBox AMLLogo;
        private System.Windows.Forms.SplitContainer SettingSplit;
        private SECSAgent SA;
        private CoreControl Core;
        private AML.AML_LogPage SystemLogOnTop;
        private AML.AML_LogTab Log;
        private System.Windows.Forms.PictureBox TSMClogo;
        private System.Windows.Forms.TabControl OpTab;
        private System.Windows.Forms.TabPage PageMon;
        private System.Windows.Forms.TabPage PageTeach;
        private ZipStoker zipStoker;
        private FoupCartStation foupCartStation;
        private RobotControl robotControl1;
        private System.Windows.Forms.GroupBox GBOperation;
        private System.Windows.Forms.Button BtInterrupt;
        private System.Windows.Forms.Button BtContinueRun;
        private System.Windows.Forms.Button BtClearSQL;
        private System.Windows.Forms.DataGridView DGV_LotInformation;
        private System.Windows.Forms.Label ProcessingLotTitleLabel;
        private System.Windows.Forms.Button BtRunLot;
        private AoiControl aoiControl1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button BtCycleRun;
        private System.Windows.Forms.Button BtManualRun;
        private System.Windows.Forms.GroupBox grpLoaderCmd;
        private System.Windows.Forms.Button RLGetCartMarkOffset;
        private System.Windows.Forms.Button RLCloseLidBtn;
        private System.Windows.Forms.Button RLOpenLidBtn;
        private System.Windows.Forms.Button RLUnloadBtn;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Button RLReadIDBtn;
        private System.Windows.Forms.Button RLLoadBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox RLSelectPort;
        private System.Windows.Forms.Button BtTeachMode;
        private System.Windows.Forms.TabControl TeachingTab;
        private System.Windows.Forms.TabPage PageCalibCam;
        private System.Windows.Forms.TabPage PageRobotTeach;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.DataGridView DGV_RobotPoses;
        private System.Windows.Forms.Button BtMovCalibPose;
        private System.Windows.Forms.Button btnStartGrabCalibImages;
        private System.Windows.Forms.Label lblRobotPoseTitle;
        private System.Windows.Forms.GroupBox GB_CameraCalib;
        private System.Windows.Forms.Label AoiVersionLabel;
        private System.Windows.Forms.Label lblAoiVersionTitle;
        private System.Windows.Forms.Button btnDetectCalibPlate;
        private System.Windows.Forms.Button btnDetectAM;
        private System.Windows.Forms.Panel panCamManual;
        private System.Windows.Forms.Button btnLightOff;
        private System.Windows.Forms.Button btnLightOn;
        private System.Windows.Forms.Button btnInfo;
        private System.Windows.Forms.Button btnGrab;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnOpenImageFolder;
        private System.Windows.Forms.PictureBox picCameraView;
        private System.Windows.Forms.Button BtnSetCamera;
        private System.Windows.Forms.ComboBox comCameraList;
        private System.Windows.Forms.Label lblCameraListTitle;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label lblPresent;
        private System.Windows.Forms.Label lblPlacement;
        private System.Windows.Forms.Label lblTrigger;
        private System.Windows.Forms.Label lblLock;
        private System.Windows.Forms.Label lblClamp;
        private System.Windows.Forms.PictureBox IO_PS;
        private System.Windows.Forms.PictureBox IO_PL;
        private System.Windows.Forms.PictureBox IO_Trigger;
        private System.Windows.Forms.PictureBox IO_Lock;
        private System.Windows.Forms.PictureBox IO_Clamp;
        private System.Windows.Forms.Panel panRobotTeachBtns;
        private System.Windows.Forms.Button btnTeachGet;
        private System.Windows.Forms.Button btnTeachTrigger;
        private System.Windows.Forms.Button btnResetError;
        private System.Windows.Forms.Button btnRunMotion;
        private System.Windows.Forms.Button btnTeachClamp;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox TB_CurrentRz;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox TB_CurrentRy;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox TB_CurrentRx;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox TB_CurrentZ;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox TB_CurrentY;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox TB_CurrentX;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnSendRobotCmd;
        private System.Windows.Forms.TextBox txtCmdRobotStr;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnReadRecordPose;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListBox listJogMotion;
        private System.Windows.Forms.ComboBox CB_MoveType;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button BtnCW;
        private System.Windows.Forms.ComboBox CB_PointLineType;
        private System.Windows.Forms.Button BtnZplus;
        private System.Windows.Forms.Button BtnYplus;
        private System.Windows.Forms.Button BtnCCW;
        private System.Windows.Forms.Button BtnXplus;
        private System.Windows.Forms.Button BtnXminus;
        private System.Windows.Forms.Button BtnYminus;
        private System.Windows.Forms.Button BtnZminus;
        private System.Windows.Forms.Label lblJogMotionTitle;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox CB_SourceIndex;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox TB_PoseRz;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TB_PoseRy;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TB_PoseRx;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TB_PoseZ;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TB_PoseY;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_PoseX;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnSaveCurrentPose;
        private System.Windows.Forms.Button btnTeachStart;
        private System.Windows.Forms.ComboBox CB_SourceModule;
        private System.Windows.Forms.Label lblMouduleStage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnTeachUnclamp;
        private System.Windows.Forms.Button RLWriteIDBtn;
        private System.Windows.Forms.TextBox txtWriteRFID;
        private AoiDepthCamera aoiDepthCamera1;
        private System.Windows.Forms.Button BtMovCalibPoseEnd;
        private System.Windows.Forms.Panel panel5;
    }
}

