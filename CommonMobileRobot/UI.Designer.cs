namespace AML
{
    partial class UI
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UI));
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.ButtonSplit = new System.Windows.Forms.SplitContainer();
            this.MainSplit = new System.Windows.Forms.SplitContainer();
            this.ControlModeSplit = new System.Windows.Forms.SplitContainer();
            this.StatusSplit = new System.Windows.Forms.SplitContainer();
            this.lblControlModeStatus = new System.Windows.Forms.PictureBox();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.SystemLogOnTop = new AML.AML_LogPage();
            this.ToolBarSplit = new System.Windows.Forms.SplitContainer();
            this.SystemPanel = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.LoginSplit = new System.Windows.Forms.SplitContainer();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.LGAccessTab = new System.Windows.Forms.TabControl();
            this.Guest = new System.Windows.Forms.TabPage();
            this.LGLoginMessage = new System.Windows.Forms.Label();
            this.LGLoginGB = new System.Windows.Forms.GroupBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.LGAccount = new System.Windows.Forms.TextBox();
            this.LGPassword = new System.Windows.Forms.TextBox();
            this.LGLoginBtn = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabPage();
            this.Optab = new System.Windows.Forms.TabControl();
            this.PageMon = new System.Windows.Forms.TabPage();
            this.picMonitorRobot = new System.Windows.Forms.PictureBox();
            this.panelMonitorState = new System.Windows.Forms.Panel();
            this.lblMonFeederTitle = new System.Windows.Forms.Label();
            this.lblMonFeederValue = new System.Windows.Forms.Label();
            this.lblMonArmTitle = new System.Windows.Forms.Label();
            this.lblMonArmValue = new System.Windows.Forms.Label();
            this.lblMonMoveTitle = new System.Windows.Forms.Label();
            this.lblMonMoveValue = new System.Windows.Forms.Label();
            this.panelMonitorStatus = new System.Windows.Forms.Panel();
            this._monChargingLabel = new System.Windows.Forms.Label();
            this.gbBattery = new System.Windows.Forms.GroupBox();
            this.progressBattery = new System.Windows.Forms.ProgressBar();
            this.lblBatteryPercent = new System.Windows.Forms.Label();
            this.gbStatus = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.lblCurrentLocation = new System.Windows.Forms.Label();
            this.lblCurrentLocationValue = new System.Windows.Forms.Label();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblSpeedValue = new System.Windows.Forms.Label();
            this.gbDispatchList = new System.Windows.Forms.GroupBox();
            this.dgvDispatchList = new System.Windows.Forms.DataGridView();
            this.colTaskID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriority = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbPlannedRoute = new System.Windows.Forms.GroupBox();
            this.lstPlannedRoute = new System.Windows.Forms.ListBox();
            this.PageOp = new System.Windows.Forms.TabPage();
            this.operationPage1 = new AML.OperationPage();
            this.PageRobotDetail = new System.Windows.Forms.TabPage();
            this.mrControl1 = new MobileRobot.MRControl();
            this.PageDispatchDetail = new System.Windows.Forms.TabPage();
            this.agvMapControl1 = new AGVMap.AGVMapControl();
            this.PageCycle = new System.Windows.Forms.TabPage();
            this.lblCycleTitle = new System.Windows.Forms.Label();
            this.btnCycleStart = new System.Windows.Forms.Button();
            this.btnCycleStop = new System.Windows.Forms.Button();
            this.btnCycleBack = new System.Windows.Forms.Button();
            this.grpCycleStations = new System.Windows.Forms.GroupBox();
            this.clbCycleStations = new System.Windows.Forms.CheckedListBox();
            this.btnCycleUp = new System.Windows.Forms.Button();
            this.btnCycleDown = new System.Windows.Forms.Button();
            this.btnCycleApply = new System.Windows.Forms.Button();
            this.btnCycleSave = new System.Windows.Forms.Button();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.LogListSplit = new System.Windows.Forms.SplitContainer();
            this.LogRefreshBtn = new System.Windows.Forms.Button();
            this.LogOpenFolderBtn = new System.Windows.Forms.Button();
            this.GB_LogDataLoad = new System.Windows.Forms.GroupBox();
            this.HistorylogEnd = new System.Windows.Forms.DateTimePicker();
            this.HistorylogStart = new System.Windows.Forms.DateTimePicker();
            this.LabelLogDueDate = new System.Windows.Forms.Label();
            this.LabelLogDateFrom = new System.Windows.Forms.Label();
            this.LogTree = new System.Windows.Forms.TreeView();
            this.Log = new AML.AML_LogTab();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.tabSetting = new System.Windows.Forms.TabPage();
            this.SettingSplit = new System.Windows.Forms.SplitContainer();
            this.connectionGroup = new System.Windows.Forms.GroupBox();
            this.connectionTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.cmbConnection = new System.Windows.Forms.ComboBox();
            this.btnConnectionDisconnect = new System.Windows.Forms.Button();
            this.btnConnectionReconnect = new System.Windows.Forms.Button();
            this.Core = new AML.CoreControl();
            this.tabAbout = new System.Windows.Forms.TabPage();
            this.TimeSplit = new System.Windows.Forms.SplitContainer();
            this.ShowTime = new System.Windows.Forms.TextBox();
            this.lblRobotConnect = new System.Windows.Forms.Label();
            this.lblMobileRobotConnect = new System.Windows.Forms.Label();
            this.lblMrmpConnect = new System.Windows.Forms.Label();
            this.LOGOSplit = new System.Windows.Forms.SplitContainer();
            this.TopRightLogo = new System.Windows.Forms.Panel();
            this.AMLLogo = new System.Windows.Forms.PictureBox();
            this.VersionLabel = new System.Windows.Forms.Label();
            this.BtExit = new System.Windows.Forms.Button();
            this.BtAbout = new System.Windows.Forms.Button();
            this.BtLogin = new System.Windows.Forms.Button();
            this.BtSetting = new System.Windows.Forms.Button();
            this.BtHistory = new System.Windows.Forms.Button();
            this.BtRefreshSEQ = new System.Windows.Forms.Button();
            this.BtOperation = new System.Windows.Forms.Button();
            this.BtMonitor = new System.Windows.Forms.Button();
            this.trash = new AML.CoreControl();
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
            this.StatusSplit.Panel1.SuspendLayout();
            this.StatusSplit.Panel2.SuspendLayout();
            this.StatusSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblControlModeStatus)).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.LGAccessTab.SuspendLayout();
            this.Guest.SuspendLayout();
            this.LGLoginGB.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.Optab.SuspendLayout();
            this.PageMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMonitorRobot)).BeginInit();
            this.panelMonitorState.SuspendLayout();
            this.panelMonitorStatus.SuspendLayout();
            this.gbBattery.SuspendLayout();
            this.gbStatus.SuspendLayout();
            this.gbDispatchList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDispatchList)).BeginInit();
            this.gbPlannedRoute.SuspendLayout();
            this.PageOp.SuspendLayout();
            this.PageRobotDetail.SuspendLayout();
            this.PageDispatchDetail.SuspendLayout();
            this.PageCycle.SuspendLayout();
            this.grpCycleStations.SuspendLayout();
            this.tabLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogListSplit)).BeginInit();
            this.LogListSplit.Panel1.SuspendLayout();
            this.LogListSplit.Panel2.SuspendLayout();
            this.LogListSplit.SuspendLayout();
            this.GB_LogDataLoad.SuspendLayout();
            this.tabSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SettingSplit)).BeginInit();
            this.SettingSplit.Panel1.SuspendLayout();
            this.SettingSplit.Panel2.SuspendLayout();
            this.SettingSplit.SuspendLayout();
            this.connectionGroup.SuspendLayout();
            this.connectionTableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TimeSplit)).BeginInit();
            this.TimeSplit.Panel1.SuspendLayout();
            this.TimeSplit.Panel2.SuspendLayout();
            this.TimeSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LOGOSplit)).BeginInit();
            this.LOGOSplit.Panel1.SuspendLayout();
            this.LOGOSplit.Panel2.SuspendLayout();
            this.LOGOSplit.SuspendLayout();
            this.TopRightLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AMLLogo)).BeginInit();
            this.SuspendLayout();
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
            this.ButtonSplit.Size = new System.Drawing.Size(1920, 1080);
            this.ButtonSplit.SplitterDistance = 1750;
            this.ButtonSplit.TabIndex = 0;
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
            this.MainSplit.Size = new System.Drawing.Size(1750, 1080);
            this.MainSplit.SplitterDistance = 120;
            this.MainSplit.TabIndex = 0;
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
            this.ControlModeSplit.SplitterDistance = 350;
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
            // StatusSplit.Panel1
            // 
            this.StatusSplit.Panel1.Controls.Add(this.lblControlModeStatus);
            // 
            // StatusSplit.Panel2
            // 
            this.StatusSplit.Panel2.Controls.Add(this.lblConnectionStatus);
            this.StatusSplit.Size = new System.Drawing.Size(350, 120);
            this.StatusSplit.SplitterDistance = 55;
            this.StatusSplit.TabIndex = 0;
            // 
            // lblControlModeStatus
            // 
            this.lblControlModeStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblControlModeStatus.Location = new System.Drawing.Point(0, 0);
            this.lblControlModeStatus.Name = "lblControlModeStatus";
            this.lblControlModeStatus.Size = new System.Drawing.Size(346, 51);
            this.lblControlModeStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.lblControlModeStatus.TabIndex = 0;
            this.lblControlModeStatus.TabStop = false;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnectionStatus.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.Red;
            this.lblConnectionStatus.Location = new System.Drawing.Point(0, 0);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(346, 57);
            this.lblConnectionStatus.TabIndex = 0;
            this.lblConnectionStatus.Text = "● Disconnected";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SystemLogOnTop
            // 
            this.SystemLogOnTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SystemLogOnTop.FolderLimit = 0;
            this.SystemLogOnTop.FolderPath = null;
            this.SystemLogOnTop.Location = new System.Drawing.Point(0, 0);
            this.SystemLogOnTop.LogLimit = 0;
            this.SystemLogOnTop.LogName = null;
            this.SystemLogOnTop.Name = "SystemLogOnTop";
            this.SystemLogOnTop.ReadOnly = true;
            this.SystemLogOnTop.SimpleTime = false;
            this.SystemLogOnTop.Size = new System.Drawing.Size(1392, 116);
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
            this.ToolBarSplit.Size = new System.Drawing.Size(1750, 956);
            this.ToolBarSplit.SplitterDistance = 922;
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
            this.SystemPanel.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.SystemPanel.ItemSize = new System.Drawing.Size(100, 29);
            this.SystemPanel.Location = new System.Drawing.Point(0, 0);
            this.SystemPanel.Name = "SystemPanel";
            this.SystemPanel.SelectedIndex = 0;
            this.SystemPanel.Size = new System.Drawing.Size(1746, 918);
            this.SystemPanel.TabIndex = 0;
            // 
            // tabLogin
            // 
            this.tabLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabLogin.Controls.Add(this.LoginSplit);
            this.tabLogin.Location = new System.Drawing.Point(4, 33);
            this.tabLogin.Name = "tabLogin";
            this.tabLogin.Size = new System.Drawing.Size(1738, 881);
            this.tabLogin.TabIndex = 0;
            this.tabLogin.Text = "Login";
            // 
            // LoginSplit
            // 
            this.LoginSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginSplit.IsSplitterFixed = true;
            this.LoginSplit.Location = new System.Drawing.Point(0, 0);
            this.LoginSplit.Name = "LoginSplit";
            // 
            // LoginSplit.Panel1
            // 
            this.LoginSplit.Panel1.Controls.Add(this.picLogo);
            // 
            // LoginSplit.Panel2
            // 
            this.LoginSplit.Panel2.Controls.Add(this.LGAccessTab);
            this.LoginSplit.Size = new System.Drawing.Size(1738, 881);
            this.LoginSplit.SplitterDistance = 998;
            this.LoginSplit.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(264, 100);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(500, 500);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // LGAccessTab
            // 
            this.LGAccessTab.Controls.Add(this.Guest);
            this.LGAccessTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LGAccessTab.Location = new System.Drawing.Point(0, 0);
            this.LGAccessTab.Name = "LGAccessTab";
            this.LGAccessTab.SelectedIndex = 0;
            this.LGAccessTab.Size = new System.Drawing.Size(736, 881);
            this.LGAccessTab.TabIndex = 0;
            // 
            // Guest
            // 
            this.Guest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.Guest.Controls.Add(this.LGLoginMessage);
            this.Guest.Controls.Add(this.LGLoginGB);
            this.Guest.Location = new System.Drawing.Point(4, 29);
            this.Guest.Name = "Guest";
            this.Guest.Size = new System.Drawing.Size(728, 848);
            this.Guest.TabIndex = 0;
            this.Guest.Text = "Guest";
            // 
            // LGLoginMessage
            // 
            this.LGLoginMessage.Font = new System.Drawing.Font("微軟正黑體", 16F);
            this.LGLoginMessage.Location = new System.Drawing.Point(147, 219);
            this.LGLoginMessage.Name = "LGLoginMessage";
            this.LGLoginMessage.Size = new System.Drawing.Size(400, 28);
            this.LGLoginMessage.TabIndex = 0;
            this.LGLoginMessage.Text = "Please Login";
            // 
            // LGLoginGB
            // 
            this.LGLoginGB.Controls.Add(this.label23);
            this.LGLoginGB.Controls.Add(this.label24);
            this.LGLoginGB.Controls.Add(this.LGAccount);
            this.LGLoginGB.Controls.Add(this.LGPassword);
            this.LGLoginGB.Controls.Add(this.LGLoginBtn);
            this.LGLoginGB.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.LGLoginGB.Location = new System.Drawing.Point(152, 260);
            this.LGLoginGB.Name = "LGLoginGB";
            this.LGLoginGB.Size = new System.Drawing.Size(414, 235);
            this.LGLoginGB.TabIndex = 0;
            this.LGLoginGB.TabStop = false;
            this.LGLoginGB.Text = "Account";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(23, 39);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(93, 20);
            this.label23.TabIndex = 0;
            this.label23.Text = "User Name";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(23, 103);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(80, 20);
            this.label24.TabIndex = 1;
            this.label24.Text = "Password";
            // 
            // LGAccount
            // 
            this.LGAccount.Location = new System.Drawing.Point(27, 62);
            this.LGAccount.MaxLength = 40;
            this.LGAccount.Name = "LGAccount";
            this.LGAccount.Size = new System.Drawing.Size(364, 29);
            this.LGAccount.TabIndex = 1;
            // 
            // LGPassword
            // 
            this.LGPassword.Location = new System.Drawing.Point(27, 126);
            this.LGPassword.MaxLength = 12;
            this.LGPassword.Name = "LGPassword";
            this.LGPassword.PasswordChar = '*';
            this.LGPassword.Size = new System.Drawing.Size(364, 29);
            this.LGPassword.TabIndex = 2;
            this.LGPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LGPassword_KeyDown);
            // 
            // LGLoginBtn
            // 
            this.LGLoginBtn.Location = new System.Drawing.Point(27, 176);
            this.LGLoginBtn.Name = "LGLoginBtn";
            this.LGLoginBtn.Size = new System.Drawing.Size(364, 34);
            this.LGLoginBtn.TabIndex = 3;
            this.LGLoginBtn.Text = "Login";
            this.LGLoginBtn.UseVisualStyleBackColor = true;
            this.LGLoginBtn.Click += new System.EventHandler(this.LGLoginBtn_Click);
            // 
            // tabMain
            // 
            this.tabMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabMain.Controls.Add(this.Optab);
            this.tabMain.Location = new System.Drawing.Point(4, 33);
            this.tabMain.Name = "tabMain";
            this.tabMain.Size = new System.Drawing.Size(1738, 881);
            this.tabMain.TabIndex = 1;
            this.tabMain.Text = "Main";
            // 
            // Optab
            // 
            this.Optab.Controls.Add(this.PageMon);
            this.Optab.Controls.Add(this.PageOp);
            this.Optab.Controls.Add(this.PageRobotDetail);
            this.Optab.Controls.Add(this.PageDispatchDetail);
            this.Optab.Controls.Add(this.PageCycle);
            this.Optab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Optab.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.Optab.Location = new System.Drawing.Point(0, 0);
            this.Optab.Name = "Optab";
            this.Optab.SelectedIndex = 0;
            this.Optab.Size = new System.Drawing.Size(1738, 881);
            this.Optab.TabIndex = 0;
            // 
            // PageMon
            // 
            this.PageMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageMon.Controls.Add(this.picMonitorRobot);
            this.PageMon.Controls.Add(this.panelMonitorState);
            this.PageMon.Controls.Add(this.panelMonitorStatus);
            this.PageMon.Location = new System.Drawing.Point(4, 29);
            this.PageMon.Name = "PageMon";
            this.PageMon.Size = new System.Drawing.Size(1730, 848);
            this.PageMon.TabIndex = 0;
            this.PageMon.Text = "Monitor";
            // 
            // picMonitorRobot
            // 
            this.picMonitorRobot.BackColor = System.Drawing.Color.White;
            this.picMonitorRobot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMonitorRobot.Location = new System.Drawing.Point(10, 10);
            this.picMonitorRobot.Name = "picMonitorRobot";
            this.picMonitorRobot.Size = new System.Drawing.Size(900, 700);
            this.picMonitorRobot.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMonitorRobot.TabIndex = 0;
            this.picMonitorRobot.TabStop = false;
            // 
            // panelMonitorState
            // 
            this.panelMonitorState.BackColor = System.Drawing.Color.White;
            this.panelMonitorState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMonitorState.Controls.Add(this.lblMonFeederTitle);
            this.panelMonitorState.Controls.Add(this.lblMonFeederValue);
            this.panelMonitorState.Controls.Add(this.lblMonArmTitle);
            this.panelMonitorState.Controls.Add(this.lblMonArmValue);
            this.panelMonitorState.Controls.Add(this.lblMonMoveTitle);
            this.panelMonitorState.Controls.Add(this.lblMonMoveValue);
            this.panelMonitorState.Location = new System.Drawing.Point(10, 718);
            this.panelMonitorState.Name = "panelMonitorState";
            this.panelMonitorState.Size = new System.Drawing.Size(900, 120);
            this.panelMonitorState.TabIndex = 1;
            // 
            // lblMonFeederTitle
            // 
            this.lblMonFeederTitle.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lblMonFeederTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblMonFeederTitle.Location = new System.Drawing.Point(10, 8);
            this.lblMonFeederTitle.Name = "lblMonFeederTitle";
            this.lblMonFeederTitle.Size = new System.Drawing.Size(285, 24);
            this.lblMonFeederTitle.TabIndex = 0;
            this.lblMonFeederTitle.Text = "MR 上的 Feeder";
            // 
            // lblMonFeederValue
            // 
            this.lblMonFeederValue.AutoEllipsis = true;
            this.lblMonFeederValue.BackColor = System.Drawing.Color.Gainsboro;
            this.lblMonFeederValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMonFeederValue.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold);
            this.lblMonFeederValue.Location = new System.Drawing.Point(10, 36);
            this.lblMonFeederValue.Name = "lblMonFeederValue";
            this.lblMonFeederValue.Size = new System.Drawing.Size(285, 72);
            this.lblMonFeederValue.TabIndex = 1;
            this.lblMonFeederValue.Text = "-";
            this.lblMonFeederValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMonArmTitle
            // 
            this.lblMonArmTitle.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lblMonArmTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblMonArmTitle.Location = new System.Drawing.Point(305, 8);
            this.lblMonArmTitle.Name = "lblMonArmTitle";
            this.lblMonArmTitle.Size = new System.Drawing.Size(285, 24);
            this.lblMonArmTitle.TabIndex = 2;
            this.lblMonArmTitle.Text = "MR Robot (手臂)";
            // 
            // lblMonArmValue
            // 
            this.lblMonArmValue.AutoEllipsis = true;
            this.lblMonArmValue.BackColor = System.Drawing.Color.Gainsboro;
            this.lblMonArmValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMonArmValue.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold);
            this.lblMonArmValue.Location = new System.Drawing.Point(305, 36);
            this.lblMonArmValue.Name = "lblMonArmValue";
            this.lblMonArmValue.Size = new System.Drawing.Size(285, 72);
            this.lblMonArmValue.TabIndex = 3;
            this.lblMonArmValue.Text = "-";
            this.lblMonArmValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMonMoveTitle
            // 
            this.lblMonMoveTitle.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lblMonMoveTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblMonMoveTitle.Location = new System.Drawing.Point(600, 8);
            this.lblMonMoveTitle.Name = "lblMonMoveTitle";
            this.lblMonMoveTitle.Size = new System.Drawing.Size(285, 24);
            this.lblMonMoveTitle.TabIndex = 4;
            this.lblMonMoveTitle.Text = "MR 移動";
            // 
            // lblMonMoveValue
            // 
            this.lblMonMoveValue.AutoEllipsis = true;
            this.lblMonMoveValue.BackColor = System.Drawing.Color.Gainsboro;
            this.lblMonMoveValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMonMoveValue.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold);
            this.lblMonMoveValue.Location = new System.Drawing.Point(600, 36);
            this.lblMonMoveValue.Name = "lblMonMoveValue";
            this.lblMonMoveValue.Size = new System.Drawing.Size(285, 72);
            this.lblMonMoveValue.TabIndex = 5;
            this.lblMonMoveValue.Text = "-";
            this.lblMonMoveValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMonitorStatus
            // 
            this.panelMonitorStatus.Controls.Add(this._monChargingLabel);
            this.panelMonitorStatus.Controls.Add(this.gbBattery);
            this.panelMonitorStatus.Controls.Add(this.gbStatus);
            this.panelMonitorStatus.Controls.Add(this.gbDispatchList);
            this.panelMonitorStatus.Controls.Add(this.gbPlannedRoute);
            this.panelMonitorStatus.Location = new System.Drawing.Point(920, 10);
            this.panelMonitorStatus.Name = "panelMonitorStatus";
            this.panelMonitorStatus.Size = new System.Drawing.Size(800, 828);
            this.panelMonitorStatus.TabIndex = 0;
            // 
            // _monChargingLabel
            // 
            this._monChargingLabel.AutoSize = true;
            this._monChargingLabel.ForeColor = System.Drawing.Color.ForestGreen;
            this._monChargingLabel.Location = new System.Drawing.Point(0, 0);
            this._monChargingLabel.Name = "_monChargingLabel";
            this._monChargingLabel.Size = new System.Drawing.Size(99, 20);
            this._monChargingLabel.TabIndex = 0;
            this._monChargingLabel.Text = "● Charging";
            this._monChargingLabel.Visible = false;
            // 
            // gbBattery
            // 
            this.gbBattery.Controls.Add(this.progressBattery);
            this.gbBattery.Controls.Add(this.lblBatteryPercent);
            this.gbBattery.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.gbBattery.Location = new System.Drawing.Point(5, 5);
            this.gbBattery.Name = "gbBattery";
            this.gbBattery.Size = new System.Drawing.Size(785, 80);
            this.gbBattery.TabIndex = 0;
            this.gbBattery.TabStop = false;
            this.gbBattery.Text = "🔋 Battery";
            // 
            // progressBattery
            // 
            this.progressBattery.Location = new System.Drawing.Point(15, 35);
            this.progressBattery.Name = "progressBattery";
            this.progressBattery.Size = new System.Drawing.Size(620, 30);
            this.progressBattery.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBattery.TabIndex = 0;
            // 
            // lblBatteryPercent
            // 
            this.lblBatteryPercent.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold);
            this.lblBatteryPercent.ForeColor = System.Drawing.Color.Gray;
            this.lblBatteryPercent.Location = new System.Drawing.Point(645, 30);
            this.lblBatteryPercent.Name = "lblBatteryPercent";
            this.lblBatteryPercent.Size = new System.Drawing.Size(130, 35);
            this.lblBatteryPercent.TabIndex = 0;
            this.lblBatteryPercent.Text = "-";
            this.lblBatteryPercent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbStatus
            // 
            this.gbStatus.Controls.Add(this.lblStatus);
            this.gbStatus.Controls.Add(this.lblStatusValue);
            this.gbStatus.Controls.Add(this.lblCurrentLocation);
            this.gbStatus.Controls.Add(this.lblCurrentLocationValue);
            this.gbStatus.Controls.Add(this.lblSpeed);
            this.gbStatus.Controls.Add(this.lblSpeedValue);
            this.gbStatus.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.gbStatus.Location = new System.Drawing.Point(5, 90);
            this.gbStatus.Name = "gbStatus";
            this.gbStatus.Size = new System.Drawing.Size(785, 130);
            this.gbStatus.TabIndex = 0;
            this.gbStatus.TabStop = false;
            this.gbStatus.Text = "📊 Status";
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lblStatus.Location = new System.Drawing.Point(15, 30);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(150, 25);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Robot State :";
            // 
            // lblStatusValue
            // 
            this.lblStatusValue.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lblStatusValue.ForeColor = System.Drawing.Color.Gray;
            this.lblStatusValue.Location = new System.Drawing.Point(170, 28);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Size = new System.Drawing.Size(600, 25);
            this.lblStatusValue.TabIndex = 1;
            this.lblStatusValue.Text = "-";
            // 
            // lblCurrentLocation
            // 
            this.lblCurrentLocation.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lblCurrentLocation.Location = new System.Drawing.Point(15, 62);
            this.lblCurrentLocation.Name = "lblCurrentLocation";
            this.lblCurrentLocation.Size = new System.Drawing.Size(150, 25);
            this.lblCurrentLocation.TabIndex = 2;
            this.lblCurrentLocation.Text = "Location :";
            // 
            // lblCurrentLocationValue
            // 
            this.lblCurrentLocationValue.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.lblCurrentLocationValue.Location = new System.Drawing.Point(170, 62);
            this.lblCurrentLocationValue.Name = "lblCurrentLocationValue";
            this.lblCurrentLocationValue.Size = new System.Drawing.Size(600, 25);
            this.lblCurrentLocationValue.TabIndex = 3;
            this.lblCurrentLocationValue.Text = "-";
            // 
            // lblSpeed
            // 
            this.lblSpeed.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lblSpeed.Location = new System.Drawing.Point(15, 94);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(150, 25);
            this.lblSpeed.TabIndex = 4;
            this.lblSpeed.Text = "Speed :";
            // 
            // lblSpeedValue
            // 
            this.lblSpeedValue.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.lblSpeedValue.Location = new System.Drawing.Point(170, 94);
            this.lblSpeedValue.Name = "lblSpeedValue";
            this.lblSpeedValue.Size = new System.Drawing.Size(600, 25);
            this.lblSpeedValue.TabIndex = 5;
            this.lblSpeedValue.Text = "-";
            // 
            // gbDispatchList
            // 
            this.gbDispatchList.Controls.Add(this.dgvDispatchList);
            this.gbDispatchList.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.gbDispatchList.Location = new System.Drawing.Point(5, 225);
            this.gbDispatchList.Name = "gbDispatchList";
            this.gbDispatchList.Size = new System.Drawing.Size(785, 330);
            this.gbDispatchList.TabIndex = 0;
            this.gbDispatchList.TabStop = false;
            this.gbDispatchList.Text = "📋 Dispatch List";
            // 
            // dgvDispatchList
            // 
            this.dgvDispatchList.AllowUserToAddRows = false;
            this.dgvDispatchList.AllowUserToDeleteRows = false;
            this.dgvDispatchList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDispatchList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDispatchList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTaskID,
            this.colFrom,
            this.colTo,
            this.colPriority,
            this.colTaskStatus});
            this.dgvDispatchList.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.dgvDispatchList.Location = new System.Drawing.Point(10, 30);
            this.dgvDispatchList.Name = "dgvDispatchList";
            this.dgvDispatchList.ReadOnly = true;
            this.dgvDispatchList.RowHeadersVisible = false;
            this.dgvDispatchList.RowHeadersWidth = 62;
            this.dgvDispatchList.RowTemplate.Height = 28;
            this.dgvDispatchList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDispatchList.Size = new System.Drawing.Size(765, 290);
            this.dgvDispatchList.TabIndex = 0;
            // 
            // colTaskID
            // 
            this.colTaskID.HeaderText = "Task ID";
            this.colTaskID.MinimumWidth = 8;
            this.colTaskID.Name = "colTaskID";
            this.colTaskID.ReadOnly = true;
            // 
            // colFrom
            // 
            this.colFrom.HeaderText = "From";
            this.colFrom.MinimumWidth = 8;
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            // 
            // colTo
            // 
            this.colTo.HeaderText = "To";
            this.colTo.MinimumWidth = 8;
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            // 
            // colPriority
            // 
            this.colPriority.HeaderText = "Priority";
            this.colPriority.MinimumWidth = 8;
            this.colPriority.Name = "colPriority";
            this.colPriority.ReadOnly = true;
            // 
            // colTaskStatus
            // 
            this.colTaskStatus.HeaderText = "Status";
            this.colTaskStatus.MinimumWidth = 8;
            this.colTaskStatus.Name = "colTaskStatus";
            this.colTaskStatus.ReadOnly = true;
            // 
            // gbPlannedRoute
            // 
            this.gbPlannedRoute.Controls.Add(this.lstPlannedRoute);
            this.gbPlannedRoute.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.gbPlannedRoute.Location = new System.Drawing.Point(5, 560);
            this.gbPlannedRoute.Name = "gbPlannedRoute";
            this.gbPlannedRoute.Size = new System.Drawing.Size(785, 260);
            this.gbPlannedRoute.TabIndex = 0;
            this.gbPlannedRoute.TabStop = false;
            this.gbPlannedRoute.Text = "🗺️ Planned Route";
            // 
            // lstPlannedRoute
            // 
            this.lstPlannedRoute.Font = new System.Drawing.Font("Consolas", 11F);
            this.lstPlannedRoute.HorizontalScrollbar = true;
            this.lstPlannedRoute.ItemHeight = 18;
            this.lstPlannedRoute.Location = new System.Drawing.Point(10, 28);
            this.lstPlannedRoute.Name = "lstPlannedRoute";
            this.lstPlannedRoute.Size = new System.Drawing.Size(765, 220);
            this.lstPlannedRoute.TabIndex = 0;
            // 
            // PageOp
            // 
            this.PageOp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageOp.Controls.Add(this.operationPage1);
            this.PageOp.Location = new System.Drawing.Point(4, 29);
            this.PageOp.Name = "PageOp";
            this.PageOp.Size = new System.Drawing.Size(1730, 848);
            this.PageOp.TabIndex = 1;
            this.PageOp.Text = "Operation";
            // 
            // operationPage1
            // 
            this.operationPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.operationPage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.operationPage1.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.operationPage1.Location = new System.Drawing.Point(0, 0);
            this.operationPage1.Name = "operationPage1";
            this.operationPage1.Size = new System.Drawing.Size(1730, 848);
            this.operationPage1.TabIndex = 0;
            // 
            // PageRobotDetail
            // 
            this.PageRobotDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageRobotDetail.Controls.Add(this.mrControl1);
            this.PageRobotDetail.Location = new System.Drawing.Point(4, 29);
            this.PageRobotDetail.Name = "PageRobotDetail";
            this.PageRobotDetail.Size = new System.Drawing.Size(1730, 848);
            this.PageRobotDetail.TabIndex = 2;
            this.PageRobotDetail.Text = "RobotDetail";
            // 
            // mrControl1
            // 
            this.mrControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.mrControl1.CurrentInteractionStation = null;
            this.mrControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mrControl1.E84SelectFollowMove = false;
            this.mrControl1.E84SelectStationEnabled = true;
            this.mrControl1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mrControl1.Location = new System.Drawing.Point(0, 0);
            this.mrControl1.Name = "mrControl1";
            this.mrControl1.Size = new System.Drawing.Size(1730, 848);
            this.mrControl1.TabIndex = 5;
            this.mrControl1.TranslateMode = "EdgeOrientation";
            this.mrControl1.UndockTimeoutMs = 60000;
            this.mrControl1.WaypointDeviation = 0.1D;
            // 
            // PageDispatchDetail
            // 
            this.PageDispatchDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageDispatchDetail.Controls.Add(this.agvMapControl1);
            this.PageDispatchDetail.Location = new System.Drawing.Point(4, 29);
            this.PageDispatchDetail.Name = "PageDispatchDetail";
            this.PageDispatchDetail.Padding = new System.Windows.Forms.Padding(3);
            this.PageDispatchDetail.Size = new System.Drawing.Size(1730, 848);
            this.PageDispatchDetail.TabIndex = 3;
            this.PageDispatchDetail.Text = "DispatchDetail";
            // 
            // agvMapControl1
            // 
            this.agvMapControl1.AStarMaxNodes = 3000000;
            this.agvMapControl1.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.agvMapControl1.Location = new System.Drawing.Point(23, 6);
            this.agvMapControl1.MmPerPixel = 30D;
            this.agvMapControl1.Name = "agvMapControl1";
            this.agvMapControl1.Size = new System.Drawing.Size(1674, 815);
            this.agvMapControl1.TabIndex = 0;
            this.agvMapControl1.UnknownCostFactor = 3D;
            // 
            // PageCycle
            // 
            this.PageCycle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.PageCycle.Controls.Add(this.lblCycleTitle);
            this.PageCycle.Controls.Add(this.btnCycleStart);
            this.PageCycle.Controls.Add(this.btnCycleStop);
            this.PageCycle.Controls.Add(this.btnCycleBack);
            this.PageCycle.Controls.Add(this.grpCycleStations);
            this.PageCycle.Location = new System.Drawing.Point(4, 29);
            this.PageCycle.Name = "PageCycle";
            this.PageCycle.Padding = new System.Windows.Forms.Padding(3);
            this.PageCycle.Size = new System.Drawing.Size(1730, 848);
            this.PageCycle.TabIndex = 4;
            this.PageCycle.Text = "Cycle";
            // 
            // lblCycleTitle
            // 
            this.lblCycleTitle.AutoSize = true;
            this.lblCycleTitle.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold);
            this.lblCycleTitle.Location = new System.Drawing.Point(20, 16);
            this.lblCycleTitle.Name = "lblCycleTitle";
            this.lblCycleTitle.Size = new System.Drawing.Size(188, 28);
            this.lblCycleTitle.TabIndex = 0;
            this.lblCycleTitle.Text = "∞ Cycle 循環搬運";
            // 
            // btnCycleStart
            // 
            this.btnCycleStart.BackColor = System.Drawing.Color.SeaGreen;
            this.btnCycleStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCycleStart.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.btnCycleStart.ForeColor = System.Drawing.Color.White;
            this.btnCycleStart.Location = new System.Drawing.Point(24, 64);
            this.btnCycleStart.Name = "btnCycleStart";
            this.btnCycleStart.Size = new System.Drawing.Size(200, 64);
            this.btnCycleStart.TabIndex = 1;
            this.btnCycleStart.Text = "開始 Cycle";
            this.btnCycleStart.UseVisualStyleBackColor = false;
            // 
            // btnCycleStop
            // 
            this.btnCycleStop.BackColor = System.Drawing.Color.Firebrick;
            this.btnCycleStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCycleStop.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.btnCycleStop.ForeColor = System.Drawing.Color.White;
            this.btnCycleStop.Location = new System.Drawing.Point(240, 64);
            this.btnCycleStop.Name = "btnCycleStop";
            this.btnCycleStop.Size = new System.Drawing.Size(200, 64);
            this.btnCycleStop.TabIndex = 2;
            this.btnCycleStop.Text = "結束 Cycle";
            this.btnCycleStop.UseVisualStyleBackColor = false;
            // 
            // btnCycleBack
            // 
            this.btnCycleBack.Font = new System.Drawing.Font("微軟正黑體", 14F);
            this.btnCycleBack.Location = new System.Drawing.Point(456, 64);
            this.btnCycleBack.Name = "btnCycleBack";
            this.btnCycleBack.Size = new System.Drawing.Size(200, 64);
            this.btnCycleBack.TabIndex = 3;
            this.btnCycleBack.Text = "返回";
            this.btnCycleBack.UseVisualStyleBackColor = true;
            // 
            // grpCycleStations
            // 
            this.grpCycleStations.Controls.Add(this.clbCycleStations);
            this.grpCycleStations.Controls.Add(this.btnCycleUp);
            this.grpCycleStations.Controls.Add(this.btnCycleDown);
            this.grpCycleStations.Controls.Add(this.btnCycleApply);
            this.grpCycleStations.Controls.Add(this.btnCycleSave);
            this.grpCycleStations.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.grpCycleStations.Location = new System.Drawing.Point(24, 152);
            this.grpCycleStations.Name = "grpCycleStations";
            this.grpCycleStations.Size = new System.Drawing.Size(640, 560);
            this.grpCycleStations.TabIndex = 4;
            this.grpCycleStations.TabStop = false;
            this.grpCycleStations.Text = "Cycle 站點 (勾選並依順序執行，來源：mr_station)";
            // 
            // clbCycleStations
            // 
            this.clbCycleStations.CheckOnClick = true;
            this.clbCycleStations.Font = new System.Drawing.Font("微軟正黑體", 14F);
            this.clbCycleStations.FormattingEnabled = true;
            this.clbCycleStations.IntegralHeight = false;
            this.clbCycleStations.Location = new System.Drawing.Point(16, 32);
            this.clbCycleStations.Name = "clbCycleStations";
            this.clbCycleStations.Size = new System.Drawing.Size(500, 440);
            this.clbCycleStations.TabIndex = 0;
            // 
            // btnCycleUp
            // 
            this.btnCycleUp.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnCycleUp.Location = new System.Drawing.Point(530, 32);
            this.btnCycleUp.Name = "btnCycleUp";
            this.btnCycleUp.Size = new System.Drawing.Size(96, 56);
            this.btnCycleUp.TabIndex = 1;
            this.btnCycleUp.Text = "▲ 上移";
            this.btnCycleUp.UseVisualStyleBackColor = true;
            // 
            // btnCycleDown
            // 
            this.btnCycleDown.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnCycleDown.Location = new System.Drawing.Point(530, 100);
            this.btnCycleDown.Name = "btnCycleDown";
            this.btnCycleDown.Size = new System.Drawing.Size(96, 56);
            this.btnCycleDown.TabIndex = 2;
            this.btnCycleDown.Text = "▼ 下移";
            this.btnCycleDown.UseVisualStyleBackColor = true;
            // 
            // btnCycleApply
            // 
            this.btnCycleApply.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnCycleApply.Location = new System.Drawing.Point(16, 488);
            this.btnCycleApply.Name = "btnCycleApply";
            this.btnCycleApply.Size = new System.Drawing.Size(240, 56);
            this.btnCycleApply.TabIndex = 3;
            this.btnCycleApply.Text = "套用 (本次執行)";
            this.btnCycleApply.UseVisualStyleBackColor = true;
            // 
            // btnCycleSave
            // 
            this.btnCycleSave.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.btnCycleSave.Location = new System.Drawing.Point(276, 488);
            this.btnCycleSave.Name = "btnCycleSave";
            this.btnCycleSave.Size = new System.Drawing.Size(240, 56);
            this.btnCycleSave.TabIndex = 4;
            this.btnCycleSave.Text = "存為預設 (Setting.xml)";
            this.btnCycleSave.UseVisualStyleBackColor = true;
            // 
            // tabLog
            // 
            this.tabLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabLog.Controls.Add(this.splitContainer1);
            this.tabLog.Location = new System.Drawing.Point(4, 33);
            this.tabLog.Name = "tabLog";
            this.tabLog.Size = new System.Drawing.Size(1738, 881);
            this.tabLog.TabIndex = 2;
            this.tabLog.Text = "Log";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.LogListSplit);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.Log);
            this.splitContainer1.Size = new System.Drawing.Size(1738, 881);
            this.splitContainer1.SplitterDistance = 320;
            this.splitContainer1.TabIndex = 0;
            // 
            // LogListSplit
            // 
            this.LogListSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogListSplit.Location = new System.Drawing.Point(0, 0);
            this.LogListSplit.Name = "LogListSplit";
            this.LogListSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // LogListSplit.Panel1
            // 
            this.LogListSplit.Panel1.Controls.Add(this.LogRefreshBtn);
            this.LogListSplit.Panel1.Controls.Add(this.LogOpenFolderBtn);
            this.LogListSplit.Panel1.Controls.Add(this.GB_LogDataLoad);
            // 
            // LogListSplit.Panel2
            // 
            this.LogListSplit.Panel2.Controls.Add(this.LogTree);
            this.LogListSplit.Size = new System.Drawing.Size(320, 881);
            this.LogListSplit.SplitterDistance = 150;
            this.LogListSplit.TabIndex = 0;
            // 
            // LogRefreshBtn
            // 
            this.LogRefreshBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LogRefreshBtn.Location = new System.Drawing.Point(163, 101);
            this.LogRefreshBtn.Margin = new System.Windows.Forms.Padding(4);
            this.LogRefreshBtn.Name = "LogRefreshBtn";
            this.LogRefreshBtn.Size = new System.Drawing.Size(145, 32);
            this.LogRefreshBtn.TabIndex = 18;
            this.LogRefreshBtn.Text = "Refresh Range";
            this.LogRefreshBtn.UseVisualStyleBackColor = true;
            this.LogRefreshBtn.Click += new System.EventHandler(this.LogRefreshBtn_Click);
            // 
            // LogOpenFolderBtn
            // 
            this.LogOpenFolderBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LogOpenFolderBtn.Location = new System.Drawing.Point(6, 101);
            this.LogOpenFolderBtn.Name = "LogOpenFolderBtn";
            this.LogOpenFolderBtn.Size = new System.Drawing.Size(150, 32);
            this.LogOpenFolderBtn.TabIndex = 17;
            this.LogOpenFolderBtn.Text = "Open Log Folder";
            this.LogOpenFolderBtn.UseVisualStyleBackColor = true;
            this.LogOpenFolderBtn.Click += new System.EventHandler(this.LogOpenFolderBtn_Click);
            // 
            // GB_LogDataLoad
            // 
            this.GB_LogDataLoad.Controls.Add(this.HistorylogEnd);
            this.GB_LogDataLoad.Controls.Add(this.HistorylogStart);
            this.GB_LogDataLoad.Controls.Add(this.LabelLogDueDate);
            this.GB_LogDataLoad.Controls.Add(this.LabelLogDateFrom);
            this.GB_LogDataLoad.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.GB_LogDataLoad.Location = new System.Drawing.Point(6, 3);
            this.GB_LogDataLoad.Name = "GB_LogDataLoad";
            this.GB_LogDataLoad.Size = new System.Drawing.Size(308, 92);
            this.GB_LogDataLoad.TabIndex = 16;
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
            this.LogTree.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LogTree.Location = new System.Drawing.Point(2, 4);
            this.LogTree.Margin = new System.Windows.Forms.Padding(4);
            this.LogTree.Name = "LogTree";
            this.LogTree.Size = new System.Drawing.Size(314, 715);
            this.LogTree.TabIndex = 18;
            this.LogTree.AfterCollapse += new System.Windows.Forms.TreeViewEventHandler(this.LogTree_AfterCollapse);
            this.LogTree.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.LogTree_BeforeExpand);
            this.LogTree.DoubleClick += new System.EventHandler(this.LogTree_DoubleClick);
            // 
            // Log
            // 
            this.Log.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Log.FolderPath = null;
            this.Log.Location = new System.Drawing.Point(0, 0);
            this.Log.Name = "Log";
            this.Log.SelectedIndex = 0;
            this.Log.Size = new System.Drawing.Size(1414, 881);
            this.Log.TabIndex = 0;
            this.Log.UserName = null;
            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabHistory.Location = new System.Drawing.Point(4, 33);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Size = new System.Drawing.Size(1738, 881);
            this.tabHistory.TabIndex = 3;
            this.tabHistory.Text = "History";
            // 
            // tabSetting
            // 
            this.tabSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabSetting.Controls.Add(this.SettingSplit);
            this.tabSetting.Location = new System.Drawing.Point(4, 33);
            this.tabSetting.Name = "tabSetting";
            this.tabSetting.Size = new System.Drawing.Size(1738, 881);
            this.tabSetting.TabIndex = 4;
            this.tabSetting.Text = "Setting";
            // 
            // SettingSplit
            // 
            this.SettingSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SettingSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.SettingSplit.IsSplitterFixed = true;
            this.SettingSplit.Location = new System.Drawing.Point(0, 0);
            this.SettingSplit.Name = "SettingSplit";
            this.SettingSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // SettingSplit.Panel1
            // 
            this.SettingSplit.Panel1.Controls.Add(this.connectionGroup);
            // 
            // SettingSplit.Panel2
            // 
            this.SettingSplit.Panel2.Controls.Add(this.Core);
            this.SettingSplit.Size = new System.Drawing.Size(1738, 881);
            this.SettingSplit.SplitterDistance = 72;
            this.SettingSplit.TabIndex = 0;
            // 
            // connectionGroup
            // 
            this.connectionGroup.Controls.Add(this.connectionTableLayout);
            this.connectionGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.connectionGroup.Location = new System.Drawing.Point(0, 0);
            this.connectionGroup.Name = "connectionGroup";
            this.connectionGroup.Padding = new System.Windows.Forms.Padding(8);
            this.connectionGroup.Size = new System.Drawing.Size(1738, 72);
            this.connectionGroup.TabIndex = 0;
            this.connectionGroup.TabStop = false;
            this.connectionGroup.Text = "Connection";
            // 
            // connectionTableLayout
            // 
            this.connectionTableLayout.ColumnCount = 3;
            this.connectionTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.connectionTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.connectionTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.connectionTableLayout.Controls.Add(this.cmbConnection, 0, 0);
            this.connectionTableLayout.Controls.Add(this.btnConnectionDisconnect, 1, 0);
            this.connectionTableLayout.Controls.Add(this.btnConnectionReconnect, 2, 0);
            this.connectionTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionTableLayout.Location = new System.Drawing.Point(8, 30);
            this.connectionTableLayout.Name = "connectionTableLayout";
            this.connectionTableLayout.Padding = new System.Windows.Forms.Padding(2);
            this.connectionTableLayout.RowCount = 1;
            this.connectionTableLayout.Size = new System.Drawing.Size(1722, 34);
            this.connectionTableLayout.TabIndex = 0;
            // 
            // cmbConnection
            // 
            this.cmbConnection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbConnection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConnection.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.cmbConnection.Location = new System.Drawing.Point(6, 6);
            this.cmbConnection.Margin = new System.Windows.Forms.Padding(4);
            this.cmbConnection.Name = "cmbConnection";
            this.cmbConnection.Size = new System.Drawing.Size(576, 27);
            this.cmbConnection.TabIndex = 0;
            this.cmbConnection.SelectedIndexChanged += new System.EventHandler(this.cmbConnection_SelectedIndexChanged);
            // 
            // btnConnectionDisconnect
            // 
            this.btnConnectionDisconnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConnectionDisconnect.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.btnConnectionDisconnect.Location = new System.Drawing.Point(590, 6);
            this.btnConnectionDisconnect.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnectionDisconnect.Name = "btnConnectionDisconnect";
            this.btnConnectionDisconnect.Size = new System.Drawing.Size(558, 27);
            this.btnConnectionDisconnect.TabIndex = 1;
            this.btnConnectionDisconnect.Text = "Disconnect";
            this.btnConnectionDisconnect.UseVisualStyleBackColor = true;
            this.btnConnectionDisconnect.Click += new System.EventHandler(this.btnConnectionDisconnect_Click);
            // 
            // btnConnectionReconnect
            // 
            this.btnConnectionReconnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConnectionReconnect.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.btnConnectionReconnect.Location = new System.Drawing.Point(1156, 6);
            this.btnConnectionReconnect.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnectionReconnect.Name = "btnConnectionReconnect";
            this.btnConnectionReconnect.Size = new System.Drawing.Size(560, 27);
            this.btnConnectionReconnect.TabIndex = 2;
            this.btnConnectionReconnect.Text = "Reconnect";
            this.btnConnectionReconnect.UseVisualStyleBackColor = true;
            this.btnConnectionReconnect.Click += new System.EventHandler(this.btnConnectionReconnect_Click);
            // 
            // Core
            // 
            this.Core.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Core.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Core.Location = new System.Drawing.Point(0, 0);
            this.Core.Margin = new System.Windows.Forms.Padding(5);
            this.Core.Name = "Core";
            this.Core.Size = new System.Drawing.Size(1738, 805);
            this.Core.TabIndex = 0;
            // 
            // tabAbout
            // 
            this.tabAbout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.tabAbout.Location = new System.Drawing.Point(4, 33);
            this.tabAbout.Name = "tabAbout";
            this.tabAbout.Size = new System.Drawing.Size(1738, 881);
            this.tabAbout.TabIndex = 5;
            this.tabAbout.Text = "About";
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
            // 
            // TimeSplit.Panel2
            // 
            this.TimeSplit.Panel2.Controls.Add(this.lblRobotConnect);
            this.TimeSplit.Panel2.Controls.Add(this.lblMobileRobotConnect);
            this.TimeSplit.Panel2.Controls.Add(this.lblMrmpConnect);
            this.TimeSplit.Size = new System.Drawing.Size(1746, 26);
            this.TimeSplit.SplitterDistance = 250;
            this.TimeSplit.TabIndex = 0;
            // 
            // ShowTime
            // 
            this.ShowTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ShowTime.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.ShowTime.Location = new System.Drawing.Point(0, 0);
            this.ShowTime.Name = "ShowTime";
            this.ShowTime.ReadOnly = true;
            this.ShowTime.Size = new System.Drawing.Size(250, 27);
            this.ShowTime.TabIndex = 0;
            this.ShowTime.Text = "yyyy-MM-dd HH:mm:ss";
            this.ShowTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblRobotConnect
            // 
            this.lblRobotConnect.BackColor = System.Drawing.Color.Red;
            this.lblRobotConnect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRobotConnect.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblRobotConnect.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Bold);
            this.lblRobotConnect.ForeColor = System.Drawing.Color.White;
            this.lblRobotConnect.Location = new System.Drawing.Point(360, 0);
            this.lblRobotConnect.Name = "lblRobotConnect";
            this.lblRobotConnect.Size = new System.Drawing.Size(180, 26);
            this.lblRobotConnect.TabIndex = 3;
            this.lblRobotConnect.Text = "Robot";
            this.lblRobotConnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMobileRobotConnect
            // 
            this.lblMobileRobotConnect.BackColor = System.Drawing.Color.Red;
            this.lblMobileRobotConnect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMobileRobotConnect.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblMobileRobotConnect.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Bold);
            this.lblMobileRobotConnect.ForeColor = System.Drawing.Color.White;
            this.lblMobileRobotConnect.Location = new System.Drawing.Point(180, 0);
            this.lblMobileRobotConnect.Name = "lblMobileRobotConnect";
            this.lblMobileRobotConnect.Size = new System.Drawing.Size(180, 26);
            this.lblMobileRobotConnect.TabIndex = 2;
            this.lblMobileRobotConnect.Text = "MobileRobot";
            this.lblMobileRobotConnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMrmpConnect
            // 
            this.lblMrmpConnect.BackColor = System.Drawing.Color.Red;
            this.lblMrmpConnect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMrmpConnect.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblMrmpConnect.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Bold);
            this.lblMrmpConnect.ForeColor = System.Drawing.Color.White;
            this.lblMrmpConnect.Location = new System.Drawing.Point(0, 0);
            this.lblMrmpConnect.Name = "lblMrmpConnect";
            this.lblMrmpConnect.Size = new System.Drawing.Size(180, 26);
            this.lblMrmpConnect.TabIndex = 1;
            this.lblMrmpConnect.Text = "MRMP";
            this.lblMrmpConnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.LOGOSplit.Panel2.Controls.Add(this.BtRefreshSEQ);
            this.LOGOSplit.Panel2.Controls.Add(this.BtOperation);
            this.LOGOSplit.Panel2.Controls.Add(this.BtMonitor);
            this.LOGOSplit.Size = new System.Drawing.Size(166, 1080);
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
            this.TopRightLogo.TabIndex = 0;
            // 
            // AMLLogo
            // 
            this.AMLLogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("AMLLogo.BackgroundImage")));
            this.AMLLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AMLLogo.Location = new System.Drawing.Point(22, 15);
            this.AMLLogo.Name = "AMLLogo";
            this.AMLLogo.Size = new System.Drawing.Size(120, 49);
            this.AMLLogo.TabIndex = 0;
            this.AMLLogo.TabStop = false;
            // 
            // VersionLabel
            // 
            this.VersionLabel.AutoSize = true;
            this.VersionLabel.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.VersionLabel.Location = new System.Drawing.Point(15, 72);
            this.VersionLabel.Name = "VersionLabel";
            this.VersionLabel.Size = new System.Drawing.Size(136, 19);
            this.VersionLabel.TabIndex = 1;
            this.VersionLabel.Text = "V1.0.20261015.09";
            // 
            // BtExit
            // 
            this.BtExit.AutoSize = true;
            this.BtExit.BackColor = System.Drawing.SystemColors.Control;
            this.BtExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtExit.BackgroundImage")));
            this.BtExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtExit.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtExit.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtExit.Location = new System.Drawing.Point(0, 833);
            this.BtExit.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtExit.Name = "BtExit";
            this.BtExit.Size = new System.Drawing.Size(162, 119);
            this.BtExit.TabIndex = 0;
            this.BtExit.TabStop = false;
            this.BtExit.Text = "Exit";
            this.BtExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtExit.UseVisualStyleBackColor = false;
            this.BtExit.Click += new System.EventHandler(this.BtExit_Click);
            // 
            // BtAbout
            // 
            this.BtAbout.AutoSize = true;
            this.BtAbout.BackColor = System.Drawing.SystemColors.Control;
            this.BtAbout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtAbout.BackgroundImage")));
            this.BtAbout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtAbout.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtAbout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtAbout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtAbout.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtAbout.Location = new System.Drawing.Point(0, 714);
            this.BtAbout.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtAbout.Name = "BtAbout";
            this.BtAbout.Size = new System.Drawing.Size(162, 119);
            this.BtAbout.TabIndex = 1;
            this.BtAbout.TabStop = false;
            this.BtAbout.Text = "About";
            this.BtAbout.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtAbout.UseVisualStyleBackColor = false;
            this.BtAbout.Click += new System.EventHandler(this.BtAbout_Click);
            // 
            // BtLogin
            // 
            this.BtLogin.AutoSize = true;
            this.BtLogin.BackColor = System.Drawing.SystemColors.Control;
            this.BtLogin.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtLogin.BackgroundImage")));
            this.BtLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtLogin.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtLogin.Location = new System.Drawing.Point(0, 595);
            this.BtLogin.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtLogin.Name = "BtLogin";
            this.BtLogin.Size = new System.Drawing.Size(162, 119);
            this.BtLogin.TabIndex = 2;
            this.BtLogin.TabStop = false;
            this.BtLogin.Text = "Login";
            this.BtLogin.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtLogin.UseVisualStyleBackColor = false;
            this.BtLogin.Click += new System.EventHandler(this.BtLogin_Click);
            // 
            // BtSetting
            // 
            this.BtSetting.AutoSize = true;
            this.BtSetting.BackColor = System.Drawing.SystemColors.Control;
            this.BtSetting.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtSetting.BackgroundImage")));
            this.BtSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtSetting.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtSetting.Enabled = false;
            this.BtSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtSetting.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtSetting.Location = new System.Drawing.Point(0, 476);
            this.BtSetting.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtSetting.Name = "BtSetting";
            this.BtSetting.Size = new System.Drawing.Size(162, 119);
            this.BtSetting.TabIndex = 3;
            this.BtSetting.TabStop = false;
            this.BtSetting.Text = "Setting";
            this.BtSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtSetting.UseVisualStyleBackColor = false;
            this.BtSetting.Click += new System.EventHandler(this.BtSetting_Click);
            // 
            // BtHistory
            // 
            this.BtHistory.AutoSize = true;
            this.BtHistory.BackColor = System.Drawing.SystemColors.Control;
            this.BtHistory.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtHistory.BackgroundImage")));
            this.BtHistory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtHistory.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtHistory.Location = new System.Drawing.Point(0, 357);
            this.BtHistory.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtHistory.Name = "BtHistory";
            this.BtHistory.Size = new System.Drawing.Size(162, 119);
            this.BtHistory.TabIndex = 4;
            this.BtHistory.TabStop = false;
            this.BtHistory.Text = "History";
            this.BtHistory.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtHistory.UseVisualStyleBackColor = false;
            this.BtHistory.Click += new System.EventHandler(this.BtHistory_Click);
            // 
            // BtRefreshSEQ
            // 
            this.BtRefreshSEQ.AutoSize = true;
            this.BtRefreshSEQ.BackColor = System.Drawing.SystemColors.Control;
            this.BtRefreshSEQ.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtRefreshSEQ.BackgroundImage")));
            this.BtRefreshSEQ.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtRefreshSEQ.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtRefreshSEQ.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtRefreshSEQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtRefreshSEQ.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtRefreshSEQ.Location = new System.Drawing.Point(0, 238);
            this.BtRefreshSEQ.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtRefreshSEQ.Name = "BtRefreshSEQ";
            this.BtRefreshSEQ.Size = new System.Drawing.Size(162, 119);
            this.BtRefreshSEQ.TabIndex = 5;
            this.BtRefreshSEQ.TabStop = false;
            this.BtRefreshSEQ.Text = "Log";
            this.BtRefreshSEQ.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtRefreshSEQ.UseVisualStyleBackColor = false;
            this.BtRefreshSEQ.Click += new System.EventHandler(this.BtLog_Click);
            // 
            // BtOperation
            // 
            this.BtOperation.AutoSize = true;
            this.BtOperation.BackColor = System.Drawing.SystemColors.Control;
            this.BtOperation.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtOperation.BackgroundImage")));
            this.BtOperation.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtOperation.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtOperation.Enabled = false;
            this.BtOperation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtOperation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtOperation.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtOperation.Location = new System.Drawing.Point(0, 119);
            this.BtOperation.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtOperation.Name = "BtOperation";
            this.BtOperation.Size = new System.Drawing.Size(162, 119);
            this.BtOperation.TabIndex = 6;
            this.BtOperation.TabStop = false;
            this.BtOperation.Text = "Operation";
            this.BtOperation.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtOperation.UseVisualStyleBackColor = false;
            this.BtOperation.Click += new System.EventHandler(this.BtOperation_Click);
            // 
            // BtMonitor
            // 
            this.BtMonitor.AutoSize = true;
            this.BtMonitor.BackColor = System.Drawing.SystemColors.Control;
            this.BtMonitor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtMonitor.BackgroundImage")));
            this.BtMonitor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtMonitor.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtMonitor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtMonitor.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.BtMonitor.Location = new System.Drawing.Point(0, 0);
            this.BtMonitor.MinimumSize = new System.Drawing.Size(120, 0);
            this.BtMonitor.Name = "BtMonitor";
            this.BtMonitor.Size = new System.Drawing.Size(162, 119);
            this.BtMonitor.TabIndex = 7;
            this.BtMonitor.TabStop = false;
            this.BtMonitor.Text = "Monitor";
            this.BtMonitor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtMonitor.UseVisualStyleBackColor = false;
            this.BtMonitor.Click += new System.EventHandler(this.BtMonitor_Click);
            // 
            // trash
            // 
            this.trash.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.trash.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.trash.Location = new System.Drawing.Point(40, 40);
            this.trash.Margin = new System.Windows.Forms.Padding(5);
            this.trash.MaximumSize = new System.Drawing.Size(100, 100);
            this.trash.Name = "trash";
            this.trash.Size = new System.Drawing.Size(100, 80);
            this.trash.TabIndex = 0;
            this.trash.TabStop = false;
            // 
            // UI
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.ButtonSplit);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1920, 1080);
            this.MinimumSize = new System.Drawing.Size(1362, 726);
            this.Name = "UI";
            this.Text = "Mobile Robot Control System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MobileRobotUI_Load);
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
            this.StatusSplit.Panel1.ResumeLayout(false);
            this.StatusSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.StatusSplit)).EndInit();
            this.StatusSplit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lblControlModeStatus)).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.LGAccessTab.ResumeLayout(false);
            this.Guest.ResumeLayout(false);
            this.LGLoginGB.ResumeLayout(false);
            this.LGLoginGB.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.Optab.ResumeLayout(false);
            this.PageMon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMonitorRobot)).EndInit();
            this.panelMonitorState.ResumeLayout(false);
            this.panelMonitorStatus.ResumeLayout(false);
            this.panelMonitorStatus.PerformLayout();
            this.gbBattery.ResumeLayout(false);
            this.gbStatus.ResumeLayout(false);
            this.gbDispatchList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDispatchList)).EndInit();
            this.gbPlannedRoute.ResumeLayout(false);
            this.PageOp.ResumeLayout(false);
            this.PageRobotDetail.ResumeLayout(false);
            this.PageDispatchDetail.ResumeLayout(false);
            this.PageCycle.ResumeLayout(false);
            this.PageCycle.PerformLayout();
            this.grpCycleStations.ResumeLayout(false);
            this.tabLog.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.LogListSplit.Panel1.ResumeLayout(false);
            this.LogListSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LogListSplit)).EndInit();
            this.LogListSplit.ResumeLayout(false);
            this.GB_LogDataLoad.ResumeLayout(false);
            this.GB_LogDataLoad.PerformLayout();
            this.tabSetting.ResumeLayout(false);
            this.SettingSplit.Panel1.ResumeLayout(false);
            this.SettingSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SettingSplit)).EndInit();
            this.SettingSplit.ResumeLayout(false);
            this.connectionGroup.ResumeLayout(false);
            this.connectionTableLayout.ResumeLayout(false);
            this.TimeSplit.Panel1.ResumeLayout(false);
            this.TimeSplit.Panel1.PerformLayout();
            this.TimeSplit.Panel2.ResumeLayout(false);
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

        // ===== 全域控制項宣告 =====
        private System.Windows.Forms.Timer Timer1;
        private System.Windows.Forms.SplitContainer ButtonSplit;
        private System.Windows.Forms.SplitContainer MainSplit;
        private System.Windows.Forms.SplitContainer ControlModeSplit;
        private System.Windows.Forms.SplitContainer StatusSplit;
        private System.Windows.Forms.PictureBox lblControlModeStatus;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.SplitContainer ToolBarSplit;
        private System.Windows.Forms.SplitContainer TimeSplit;
        private System.Windows.Forms.TextBox ShowTime;
        private System.Windows.Forms.Label lblMrmpConnect;
        private System.Windows.Forms.Label lblMobileRobotConnect;
        private System.Windows.Forms.Label lblRobotConnect;

        private System.Windows.Forms.TabControl SystemPanel;
        private System.Windows.Forms.TabPage tabMain;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.TabPage tabAbout;

        private System.Windows.Forms.TabControl Optab;
        private System.Windows.Forms.TabPage PageMon;
        private System.Windows.Forms.TabPage PageOp;
        private AML.OperationPage operationPage1;
        private System.Windows.Forms.TabPage PageRobotDetail;

        // Monitor
        private System.Windows.Forms.PictureBox picMonitorRobot;
        private System.Windows.Forms.Panel panelMonitorState;
        private System.Windows.Forms.Label lblMonFeederTitle;
        private System.Windows.Forms.Label lblMonFeederValue;
        private System.Windows.Forms.Label lblMonArmTitle;
        private System.Windows.Forms.Label lblMonArmValue;
        private System.Windows.Forms.Label lblMonMoveTitle;
        private System.Windows.Forms.Label lblMonMoveValue;
        private System.Windows.Forms.Panel panelMonitorStatus;
        private System.Windows.Forms.Label _monChargingLabel;
        private System.Windows.Forms.GroupBox gbBattery;
        private System.Windows.Forms.ProgressBar progressBattery;
        private System.Windows.Forms.Label lblBatteryPercent;
        private System.Windows.Forms.GroupBox gbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Label lblCurrentLocation;
        private System.Windows.Forms.Label lblCurrentLocationValue;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblSpeedValue;
        private System.Windows.Forms.GroupBox gbDispatchList;
        private System.Windows.Forms.DataGridView dgvDispatchList;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriority;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskStatus;
        private System.Windows.Forms.GroupBox gbPlannedRoute;
        private System.Windows.Forms.ListBox lstPlannedRoute;

        // Login
        private System.Windows.Forms.SplitContainer LoginSplit;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.TabControl LGAccessTab;
        private System.Windows.Forms.TabPage Guest;
        private System.Windows.Forms.GroupBox LGLoginGB;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox LGAccount;
        private System.Windows.Forms.TextBox LGPassword;
        private System.Windows.Forms.Button LGLoginBtn;
        private System.Windows.Forms.Label LGLoginMessage;

        // 右側按鈕列
        private System.Windows.Forms.SplitContainer LOGOSplit;
        private System.Windows.Forms.Panel TopRightLogo;
        private System.Windows.Forms.PictureBox AMLLogo;
        private System.Windows.Forms.Label VersionLabel;
        private System.Windows.Forms.Button BtMonitor;
        private System.Windows.Forms.Button BtOperation;
        private System.Windows.Forms.Button BtRefreshSEQ;
        private System.Windows.Forms.Button BtHistory;
        private System.Windows.Forms.Button BtSetting;
        private System.Windows.Forms.Button BtLogin;
        private System.Windows.Forms.Button BtAbout;
        private System.Windows.Forms.Button BtExit;
        private System.Windows.Forms.TabPage PageDispatchDetail;
        private System.Windows.Forms.TabPage PageCycle;
        private System.Windows.Forms.Label lblCycleTitle;
        private System.Windows.Forms.Button btnCycleStart;
        private System.Windows.Forms.Button btnCycleStop;
        private System.Windows.Forms.Button btnCycleBack;
        private System.Windows.Forms.GroupBox grpCycleStations;
        private System.Windows.Forms.CheckedListBox clbCycleStations;
        private System.Windows.Forms.Button btnCycleUp;
        private System.Windows.Forms.Button btnCycleDown;
        private System.Windows.Forms.Button btnCycleApply;
        private System.Windows.Forms.Button btnCycleSave;
        private CoreControl trash;
        private System.Windows.Forms.TabPage tabSetting;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer LogListSplit;
        private System.Windows.Forms.Button LogOpenFolderBtn;
        private System.Windows.Forms.GroupBox GB_LogDataLoad;
        private System.Windows.Forms.DateTimePicker HistorylogEnd;
        private System.Windows.Forms.DateTimePicker HistorylogStart;
        private System.Windows.Forms.Label LabelLogDueDate;
        private System.Windows.Forms.Label LabelLogDateFrom;
        private System.Windows.Forms.SplitContainer SettingSplit;
        private System.Windows.Forms.GroupBox connectionGroup;
        private System.Windows.Forms.TableLayoutPanel connectionTableLayout;
        private System.Windows.Forms.ComboBox cmbConnection;
        private System.Windows.Forms.Button btnConnectionDisconnect;
        private System.Windows.Forms.Button btnConnectionReconnect;
        private CoreControl Core;

        private AGVMap.AGVMapControl agvMapControl1;
        private MobileRobot.MRControl mrControl1;
        private System.Windows.Forms.Button LogRefreshBtn;
        private System.Windows.Forms.TreeView LogTree;
        private AML_LogTab Log;
        private AML_LogPage SystemLogOnTop;
    }
}
