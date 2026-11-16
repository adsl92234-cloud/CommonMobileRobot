using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using System.IO.Ports;
using System.Runtime.InteropServices;

namespace AML
{
    public partial class UI : Form
    {
        //=====Other Form=====
        private AlarmPage ALM_Page = new AlarmPage();
        private WT_MsgBox MsgBox = new WT_MsgBox();
        private List<string> ModuleList = new List<string>();
        private AoiHalcon halconlib = new AoiHalcon();
        private ManualRunMsg ManualRunForm = new ManualRunMsg();

        //=====Setting=====
        private int Idle_time = 900;
        private int UserLevel = 0;
        private bool FlashType = false;
        private PictureBox[] RobotSensorStatus;

        //=====Initial=====
        public UI()
        {
            InitializeComponent();
            RobotSensorStatus = new PictureBox[] { IO_Clamp, IO_Lock, IO_Trigger, IO_PL, IO_PS };
        }
        private async void UI_Load(object sender, EventArgs e)
        {
            MsgBox.Owner = this;
            if (Check_ExeOpen())
            {
                MessageBox.Show("AML UI已開啟，請確認右下角Icon");
                Application.Exit();
                return;
            }
            Initial_config();

            SA.Alarm += new AlarmEvent(AlarmControl);
            Core.Alarm += new AlarmEvent(AlarmControl);
            Core.CoreAction += new CoreControl.CoreActionEvent(CoreActionControl);

            foupCartStation.Alarm += new AlarmEvent(AlarmControl);
            foupCartStation.LPs[0].Event += new MotionEvent(SA.SendEvent);
            foupCartStation.LPs[1].Event += new MotionEvent(SA.SendEvent);

            robotControl1.Alarm += new AlarmEvent(AlarmControl);
            robotControl1.RobotAction += new RobotControl.RobotActionEvent(RobotActionControl);

            zipStoker.Alarm += new AlarmEvent(AlarmControl);
            zipStoker.ToolAction += new ZipStoker.ToolActionEvent(ZipSTKActionControl);

            aoiControl1.Alarm += new AlarmEvent(AlarmControl);
            aoiControl1.CameraAction += new AoiControl.CameraActionEvent(AoiActionControl);

            string LogFolder = XML.Read("Setting/Form1/Logfolder","D:\\AML");
            int LogCountLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogCountLimit","200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogFolderLimit","30"));
            Log.Initial(false, true, LogFolder, LogCountLimit, LogFolderLimit);
            Log.OutputSystemLog += new AML_LogTab.SystemLogEvent(WriteTopLog);

            if (!MySQL.TestSQLConnect())
            {
                MessageBox.Show("SQL setting fail. Please check setting file", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                Application.Exit();
                return;
            }
            ALM_Page.VisibleChanged += new EventHandler(ALM_Page_VisibleChanged);
            ALM_Page.ClearAlarmBtn.Click += new EventHandler(ALM_Page_Clear_Click);
            ALM_Page.BuzzerOffBtn.Click += new EventHandler(ALM_Page_BuzzerOFF_Click);

            SA.SECSStateChange += new SECSAgent.StateChangeEvent(SECSStateControl);

            aoiDepthCamera1.Initial();
            Core.Initial(Log, SA, foupCartStation, zipStoker, robotControl1, aoiControl1, aoiDepthCamera1);
            AoiVersionLabel.Text = aoiControl1.Version;

            Log.Add(SA.Log);
            Log.Add(foupCartStation.Log);
            Log.Add(robotControl1.Log);
            Log.Add(zipStoker.Log);
            Log.Add(aoiControl1.Log);   //光源鏡組控制Log
            Log.Add(aoiDepthCamera1.Log);
            Log.Add(ALM_Page.Log);

            ModuleList.Add(SA.ModuleName);
            ModuleList.Add(foupCartStation.ModuleName);
            ModuleList.Add(zipStoker.ModuleName);
            ModuleList.Add(robotControl1.ModuleName);
            ModuleList.Add("All Camera");
            ModuleList.Add(aoiDepthCamera1.ModuleName);

            Initial_Monitor_UI();
            Initial_Monitor_Panel();
            Initial_Setting_Panel();

            Timer1.Enabled = true;
            Timer1.Interval = 1000;
            Timer1.Start();

            HidePanelTab();
            Log.WriteSystemLog("System", "=================================================");
            Log.WriteSystemLog("System", "AML UI Program Start.(" + VersionLabel.Text+ ")");

            AutoLogIn(sender, e);

            //For JAI, camera connect after UI build
            //await Task.Run(delegate()
            //{
            //    for (int i = 0; i < Enum.GetNames(typeof(AoiUnitLocate)).Count() - 1; i++)
            //        aoiControl1.CamConnect((AoiUnitLocate)i);
            //});            
        }
        private void UI_Icon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Maximized;
            UI_Icon.Visible = false;
        }
        private void HidePanelTab()
        {
            SystemPanel.SizeMode = TabSizeMode.Fixed;
            SystemPanel.Appearance = TabAppearance.FlatButtons;
            SystemPanel.ItemSize = new Size(0, 1);
            
            OpTab.SizeMode = TabSizeMode.Fixed;
            OpTab.Appearance = TabAppearance.FlatButtons;
            OpTab.ItemSize = new Size(0, 1);
            //OpTab.Region = new Region(new RectangleF(PageMon.Left, PageMon.Top, PageMon.Width, PageMon.Height));
            int HeightOfTabs = OpTab.Height - PageMon.Height;
            //OpTab.Top -= HeightOfTabs;
            //OpTab.Height += HeightOfTabs;
            

            HeightOfTabs = OpTab.Height - PageMon.Height;
            HeightOfTabs = LGAccessTab.Height - Guest.Height;
            LGAccessTab.Top -= HeightOfTabs;
            LGAccessTab.Height += HeightOfTabs;
            LGAccessTab.Region = new Region(new RectangleF(Guest.Left, Guest.Top, Guest.Width, Guest.Height));
        }
        private bool Check_ExeOpen()
        {
            Process aProcess = Process.GetCurrentProcess();
            string aProcName = aProcess.ProcessName;
            if (Process.GetProcessesByName(aProcName).Length > 1)
                return true;
            else
                return false;
        }
        private void Initial_config()
        {
            string dbHost = XML.Read("Setting/Form1/DB_IP","127.0.0.1");
            string dbUser = XML.Read("Setting/Form1/DB_User","root");
            string dbPass = XML.Read("Setting/Form1/DB_Password","admin");
            string dbName = XML.Read("Setting/Form1/DB_Name","amldb");
            MySQL.Initial(dbHost, dbUser, dbPass, dbName, Log.SystemPage);

            string AMLSoftRev = VersionLabel.Text;
            string AMLMdln = "AML_Auto";
            MySQL.SetSV("8000001", "SealingCartStation");
            MySQL.SetSV("8000002", AMLMdln);

            Idle_time = Convert.ToInt32(XML.Read("Setting/Form1/LogOutIdleLimit","900"));

            HistorylogEnd.Value = DateTime.Now;
            HistorylogStart.Value = DateTime.Now.AddDays(-7);
        }
        private void Initial_Monitor_UI()
        {

            for (int i = 1; i <= foupCartStation.LPs.Length; i++)
                RLSelectPort.Items.Add(i.ToString());

            //zipStoker
            zipStoker.Location = new System.Drawing.Point(221, 6);
            zipStoker.Size = new System.Drawing.Size(1067, 236);

            //foupCartStation
            foupCartStation.Location = new System.Drawing.Point(221, 232);
            foupCartStation.Size = new System.Drawing.Size(1067, 622);

            // CartStation TsCartBtn
            this.MonitorSplit1.Panel1.Controls.Add(foupCartStation.TsCartBtn);
            foupCartStation.TsCartBtn.Location = new System.Drawing.Point(602, 740);
            foupCartStation.TsCartBtn.BringToFront();

            //FoupCart Station Monitor DGV
            this.PageMon.Controls.Add(this.foupCartStation.CartMonitors[0]);
            foupCartStation.CartMonitors[0].Location = new System.Drawing.Point(20, 330);
            foupCartStation.CartMonitors[0].BringToFront();

            this.PageMon.Controls.Add(this.foupCartStation.CartMonitors[1]);
            foupCartStation.CartMonitors[1].Location = new System.Drawing.Point(218, 330);//23, 410
            foupCartStation.CartMonitors[1].BringToFront();

            // Robot TsRobotBtn
            robotControl1.Location = new System.Drawing.Point(619, 480);
            robotControl1.Size = new System.Drawing.Size(267, 247);

            this.MonitorSplit1.Panel1.Controls.Add(robotControl1.TsRobotBtn);
            robotControl1.TsRobotBtn.Location = new System.Drawing.Point(752, 740);
            robotControl1.TsRobotBtn.BringToFront();

            //DepthCamera
            aoiDepthCamera1.Location = new System.Drawing.Point(15, 845);
            aoiDepthCamera1.Size = new System.Drawing.Size(190, 50);

            CameraCalibPage_UI();
            RobotTeachPage_UI();
        }
        private void Initial_Monitor_Panel() 
        {
            BtMonitor.Height = LOGOSplit.Panel2.Height / 8;
            BtOperation.Height = LOGOSplit.Panel2.Height / 8;
            BtLog.Height = LOGOSplit.Panel2.Height / 8;
            BtHistory.Height = LOGOSplit.Panel2.Height / 8;
            BtSetting.Height = LOGOSplit.Panel2.Height / 8;
            BtLogin.Height = LOGOSplit.Panel2.Height / 8;
            BtAbout.Height = LOGOSplit.Panel2.Height / 8;
            BtExit.Height = LOGOSplit.Panel2.Height / 8;
            
            TimeSplit.Panel2.Controls.Add(SA.ConnectLabel);
            SA.ConnectLabel.Width = TimeSplit.Panel2.Width / 4;
            TimeSplit.Panel2.Controls.Add(foupCartStation.ConnectLabel);
            foupCartStation.ConnectLabel.Width = TimeSplit.Panel2.Width / 4;
            TimeSplit.Panel2.Controls.Add(robotControl1.ConnectLabel);
            robotControl1.ConnectLabel.Width = TimeSplit.Panel2.Width / 4;
            TimeSplit.Panel2.Controls.Add(zipStoker.ConnectLabel);
            zipStoker.ConnectLabel.Width = TimeSplit.Panel2.Width / 4;
            
            StatusSplit.Panel1.Controls.Add(Core.SystemCondition);
            Core.SystemCondition.Dock = System.Windows.Forms.DockStyle.Fill;
        }
        private void Initial_Setting_Panel()
        {
            LGAddAuthority.Items.Add("Administrator");
            LGAddAuthority.Items.Add("Engineer");
            LGAddAuthority.Items.Add("Operator");

            ConnectSelect.DataSource = ModuleList;         
            LGLoginMessage.Text = "";
        }

        //=====時間相關=====
        private void Timer1_Tick(object sender, EventArgs e)
        {
            ShowTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if ((GetIdleTick() >= Idle_time) && (UserLevel > 0)) //閒置??秒，登出
                LGLogOutBtn_Click(sender, e);

            for(int i=0; i < zipStoker.LPs.Length; i++)
            {
                if (zipStoker.LPs[i].Busy)
                    zipStoker.LPs[i].BusyFlash(FlashType);
            }
            for (int j = 0; j < foupCartStation.LPs.Length; j++)
            {
                if (foupCartStation.LPs[j].Busy)
                    foupCartStation.LPs[j].BusyFlash(FlashType);
            }
            if (robotControl1.Busy)
                robotControl1.BusyFlash(FlashType);
            FlashType = !FlashType;
        }        
        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        public static int GetIdleTick()
        {
            LASTINPUTINFO lastInputInfo = new LASTINPUTINFO();
            lastInputInfo.cbSize = Marshal.SizeOf(lastInputInfo);
            if (!GetLastInputInfo(ref　lastInputInfo))
                return 0;
            return (Environment.TickCount - (int)lastInputInfo.dwTime) / 1000;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            [MarshalAs(UnmanagedType.U4)]
            public int cbSize;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwTime;
        }

        //=====發Alarm=====
        private void AlarmControl(string ALID, string Alarm_description)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { AlarmControl(ALID, Alarm_description); }));
                return;
            }
            try
            {
                DateTime Time = DateTime.Now;
                string ALTX = MySQL.Read_data("ALTX", "am", "alid = " + ALID);//SQL撈Alarm_description 撈不到重建 撈到就取代;
                if (ALTX == null)
                {
                    ALTX = Alarm_description;
                    MySQL.Insert_Alarm(ALID, ALTX);
                }
                if (!ALM_Page.Visible)
                {
                    //MLPa.SetBuzzer(true);
                    //MLPa.SetRed(true);
                    //MLPa.SetGreen(false);         
                }
                this.Invoke(new MethodInvoker(delegate() { ALM_Page.CallAlarm(Time, ALID, ALTX); }));
                SA.SendSecsAlarm(ALID);
                MySQL.Insert_Alarm_history(ALID, ALTX);
            }
            catch { };
        }

        //=====Main btn=====
        private void BtMonitor_Click(object sender, EventArgs e)
        {
            BtChange("Monitor");
            SystemPanel.SelectTab("tabMain");
            OpTab.SelectTab("PageMon");
            OpGroupButtonVisable(false);
            TroubleShootingButtonHide();
        }
        private void BtOperation_Click(object sender, EventArgs e)
        {
            BtChange("Operation");
            picCameraView.Image = null;
            SystemPanel.SelectTab("tabMain");
            OpTab.SelectTab("PageMon"); // JAY need flash error
            if (SA.State == SECSAgent.SECSState.OnlineRemote)
            {
                Log.WriteSystemLog("System", "目前操作模式為Remote mode");
                return;
            }           
            if (Core.Busy)
            {
                MsgBox.ShowMsg("目前排程運行中，請先中斷排程運作");
                BtMonitor.PerformClick();
                BtInterrupt.Visible = true;
                GBOperation.Visible = true;
                return;
            }
            if (UserLevel >= 2)
            {
                OpGroupButtonVisable(true);
                OpGroupButtonEnable(true);
                TroubleShootingButtonShow();
            }                
        }
        private void BtLog_Click(object sender, EventArgs e)
        {
            BtChange("Log");
            SystemPanel.SelectTab("tabLog");
            LogRefreshBtn_Click(sender, e);
        }
        private void BtHistory_Click(object sender, EventArgs e)
        {
            BtChange("History");
            SystemPanel.SelectTab("tabHistory");
        }
        private void BtSetting_Click(object sender, EventArgs e)
        {
            BtChange("Setting");
            SystemPanel.SelectTab("tabSetting");
        }
        private void BtLogin_Click(object sender, EventArgs e)
        {
            BtChange("Login");
            SystemPanel.SelectTab("tabLogin");
        }
        private void BtAbout_Click(object sender, EventArgs e)
        {
            BtChange("About");
            SystemPanel.SelectTab("tabAbout");
        }
        private void BtExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MsgBox.ShowYesNo("是否確定關閉主程式");
            if (result == DialogResult.Yes)
            {
                robotControl1.SocketDisconnect();
                zipStoker.SocketDisconnect();

                Log.WriteOperationLog("Close program");
                LGLogOutBtn_Click(sender, e);
                Log.WriteSystemLog("System", "AML UI Program Close!");
                Timer1.Stop();
                Core.CloseSeq();
                Application.Exit();
            }
        }
        private void BtChange(string Bt)
        {
            BtMonitor.BackColor = SystemColors.Control;
            BtMonitor.Enabled = true;
            if (SA.State == SECSAgent.SECSState.OnlineRemote)
            {
                BtOperation.BackColor = SystemColors.Control;
                BtOperation.Enabled = false;
            }
            else
            {
                BtOperation.BackColor = SystemColors.Control;
                BtOperation.Enabled = true;
            }
            BtLog.BackColor = SystemColors.Control;
            BtLog.Enabled = true;
            BtHistory.BackColor = SystemColors.Control;
            BtHistory.Enabled = true;
            BtSetting.BackColor = SystemColors.Control;
            BtSetting.Enabled = true;
            BtLogin.BackColor = SystemColors.Control;
            BtLogin.Enabled = true;
            BtAbout.BackColor = SystemColors.Control;
            BtAbout.Enabled = true;
            BtExit.BackColor = SystemColors.Control;
            BtExit.Enabled = true;

            if (UserLevel == 0)
            {
                BtOperation.Enabled = false;
                BtExit.Enabled = false;
                BtSetting.Enabled = false;
            }

            switch (Bt)
            {
                case "Monitor":
                    BtMonitor.BackColor = SystemColors.ButtonShadow;
                    BtMonitor.Enabled = false;
                    break;
                case "Operation":
                    BtOperation.BackColor = SystemColors.ButtonShadow;
                    BtOperation.Enabled = false;
                    break;
                case "Log":
                    BtLog.BackColor = SystemColors.ButtonShadow;
                    BtLog.Enabled = false;
                    break;
                case "History":
                    BtHistory.BackColor = SystemColors.ButtonShadow;
                    BtHistory.Enabled = false;
                    break;
                case "Setting":
                    BtSetting.BackColor = SystemColors.ButtonShadow;
                    BtSetting.Enabled = false;
                    break;
                case "Login":
                    BtLogin.BackColor = SystemColors.ButtonShadow;
                    BtLogin.Enabled = false;
                    break;
                case "About":
                    BtAbout.BackColor = SystemColors.ButtonShadow;
                    BtAbout.Enabled = false;
                    break;
                case "Exit":
                    BtExit.BackColor = SystemColors.ButtonShadow;
                    BtExit.Enabled = false;
                    break;

            }
        }

        //=====Maintain=====
        private void BtTeachMode_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("Press Cam/Robot Teach Button");
            OpTab.SelectTab("PageTeach");
        }
        private void BtCameraCalib_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("Press Camera Calibration Button");
            OpTab.SelectTab("PageCalib");
        }
        private void BtRobotTeach_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("Press Robot Teach Button");
            OpTab.SelectTab("PageRobot");
        }
        private void BtRunLotPage_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("Press RunLot Button");
            OpTab.SelectTab("PageRL");
        }
        private async void BtContinueRun_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("Press ContinueRun Button");

            if (Core.Busy)
            {
                MsgBox.ShowMsg("目前自動排程已是運轉狀態!");
                return;
            }
            if (Core.BoatListLabel.Visible || Core.BoatRefeshRequest)
            {
                MsgBox.ShowMsg("請在Setting頁面做BoatList Refresh帳料確認才能 ContinueRun");
                return;
            }

            DialogResult ContinueRunResult = MsgBox.ShowYesNo("確定續Run?");
            if (ContinueRunResult == DialogResult.No)
                return;

            MsgBox.ShowMsg("開始確認機台Sensor是否與帳籍一致");
            Log.WriteSystemLog("AutoRun", "確認中..確認機台Sensor是否與帳籍一致");

            bool CheckSensorResult = false;
            await Task.Run(delegate()
            {
                bool Reply = false;
                while (!Reply)
                {
                    CheckSensorResult = Core.CheckSensorPresentSequence();
                    Reply = true;
                    Thread.Sleep(10);
                }
            });

            if (!CheckSensorResult)
            {
                MsgBox.ShowMsg("比對帳籍與實際狀態有出入，請現場人員確認");
                return;
            }
            DialogResult RemoteResult = MsgBox.ShowYesNo("是否要自動切為OnlineRemote?");
            if (RemoteResult == DialogResult.Yes)
            {
                SA.StateChangeToRemote();
                await Task.Run(delegate()
                {
                    int wait = 0;
                    bool timeoutFlag = false;
                    while (SA.State != SECSAgent.SECSState.OnlineRemote || !timeoutFlag)
                    {
                        wait++;
                        Thread.Sleep(100);
                        if (wait > 30)
                            timeoutFlag = true;
                    }

                    Log.WriteSystemLog("System", "SECS State : " + SA.State);
                });
            }
            Log.WriteOperationLog("執行Continue Run");

            if (!Core.BG_AutoRun.IsBusy)
                Core.BG_AutoRun.RunWorkerAsync("ContinueRun");

            BtMonitor.PerformClick();
        }
        private void BtInterrupt_Click(object sender, EventArgs e)
        {
            if (!Core.Busy)
            {
                MsgBox.ShowMsg("目前並非忙碌狀態");
                return;
            }
            DialogResult myResult = MsgBox.ShowYesNo("警告：是否中斷所有流程?");
            if (myResult == DialogResult.No)
                return;

            Log.WriteOperationLog("Press interrupt button");
            Core.Interrupt();
            BtMonitor.PerformClick();
        }
        private void BtClearSQL_Click(object sender, EventArgs e)
        {
            DialogResult myResult = MsgBox.ShowYesNo("警告：是否進行本地端清帳?");
            if (myResult == DialogResult.Yes)
            {
                Log.WriteOperationLog("Press ClearSQL Button");
                ClearSQL();
                Log.WriteOperationLog("進行本地端清帳");
            }
        }
        private void ClearSQL()
        {
            MySQL.Delete("pool_cj", "1");
            MySQL.Delete("pool_foupinfo", "1");          
            Core.RefreshData();
            Core.BreakFlag = false;
        } 

        //=====Trouble shooting=====
        private void TroubleShootingButtonShow()
        {
            zipStoker.TroubleShootingBtn(true);
            foupCartStation.TroubleShootingBtn(true);
            robotControl1.TroubleShootingBtn(true);
            aoiControl1.TroubleShootingBtn(true);
            aoiDepthCamera1.TroubleShootingBtn(true);
        }
        private void TroubleShootingButtonHide()
        {
            zipStoker.TroubleShootingBtn(false);
            foupCartStation.TroubleShootingBtn(false);
            robotControl1.TroubleShootingBtn(false);
            aoiControl1.TroubleShootingBtn(false);
            aoiDepthCamera1.TroubleShootingBtn(false);
        }
        private void TroubleShootingPannelHide()
        {
            zipStoker.TroubleShootingPannel();
            foupCartStation.TroubleShootingPannel();
            robotControl1.TroubleShootingPannel();
            aoiControl1.TroubleShootingPannel();
        }
        private void OpGroupButtonVisable(bool isVisable)
        {
            GBOperation.Visible = isVisable;
            BtInterrupt.Visible = isVisable;
            BtClearSQL.Visible = isVisable;
            BtManualRun.Visible = isVisable;
            BtContinueRun.Visible = isVisable;
            BtCycleRun.Visible = isVisable;
            BtRunLot.Visible = isVisable;
            BtTeachMode.Visible = isVisable;
        }
        private void OpGroupButtonEnable(bool isEnable)
        {
            //BtInterrupt.Enabled = isEnable;
            BtClearSQL.Enabled = isEnable;
            BtManualRun.Enabled = isEnable;
            BtContinueRun.Enabled = isEnable;
            BtCycleRun.Enabled = isEnable;
            BtRunLot.Enabled = isEnable;
            BtTeachMode.Enabled = isEnable;
            grpLoaderCmd.Enabled = isEnable;
        }

        //=====RunLot Page=====
        private void RLReadIDBtn_Click(object sender, EventArgs e)
        {
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                MsgBox.ShowMsg("請選擇欲動作的 Port");
                return;
            }
            Log.WriteOperationLog("Press ReadRFID Button");
            foupCartStation.ReadRFID(Convert.ToInt16(RLSelectPort.Text));
        }
        private void RLWriteIDBtn_Click(object sender, EventArgs e)
        {
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                MsgBox.ShowMsg("請選擇欲動作的 Port");
                return;
            }
            if (txtWriteRFID.Text == string.Empty || txtWriteRFID.Text == null)
            {
                txtWriteRFID.Text = "Write ID Here";
                MsgBox.ShowMsg("請輸入欲寫入的CartID");
                return;
            }
            Log.WriteOperationLog("Press WriteRFID Button");
            foupCartStation.WriteRFID(Convert.ToInt16(RLSelectPort.Text), txtWriteRFID.Text);
        }
        private void RLLoadBtn_Click(object sender, EventArgs e)
        {
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                MsgBox.ShowMsg("請選擇欲動作的 Port");
                return;
            }
            Log.WriteOperationLog("Press CmdLoad Button");
            foupCartStation.CmdLoad(Convert.ToInt16(RLSelectPort.Text));
        }
        private void RLUnloadBtn_Click(object sender, EventArgs e)
        {
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                MsgBox.ShowMsg("請選擇欲動作的 Port");
                return;
            }
            Log.WriteOperationLog("Press CmdUnload Button");
            foupCartStation.CmdUnload(Convert.ToInt16(RLSelectPort.Text));
        }
        private void RLOpenLidBtn_Click(object sender, EventArgs e)
        {
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                MsgBox.ShowMsg("請選擇欲動作的 Port");
                return;
            }
            Log.WriteOperationLog("Press OpenLid Button");
            foupCartStation.CmdCartOpen(Convert.ToInt16(RLSelectPort.Text));
        }
        private void RLCloseLidBtn_Click(object sender, EventArgs e)
        {
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                MsgBox.ShowMsg("請選擇欲動作的 Port");
                return;
            }
            Log.WriteOperationLog("Press CloseLid Button");
            foupCartStation.CmdCartClose(Convert.ToInt16(RLSelectPort.Text));
        }
        private void btnGetInitMarkImage_Click(object sender, EventArgs e)
        {
            try
            {
                int port = Convert.ToInt16(RLSelectPort.Text);
                if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
                {
                    MsgBox.ShowMsg("請選擇欲動作的 Port");
                    return;
                }
                if (!foupCartStation.LPs[port - 1].CartPresent || !foupCartStation.LPs[port - 1].CartStageUp || !foupCartStation.LPs[port - 1].CartOpen)
                {
                    MsgBox.ShowMsg("請確認子車已經頂升開蓋，以便擷取Mark影像");
                    return;
                }
                Log.WriteOperationLog("Press GetInitMarkImage Button");
                Thread Test = new Thread(() =>
                {
                    if (!aoiControl1.GetInitPoseFromCartMarkImage(port))
                    {
                        Log.WriteSystemLog(aoiControl1.ModuleName, "GetCartMarkImageAndInitPose Fail");
                        return;
                    }
                });
                Test.Start();
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot Init Cart Pose error: " + ex.Message);
            }
        }
        private void RLGetCartMarkOffset_Click(object sender, EventArgs e)
        {
            int port = Convert.ToInt16(RLSelectPort.Text);
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                MsgBox.ShowMsg("請選擇欲動作的 Port");
                return;
            }
            if (!foupCartStation.LPs[port - 1].CartPresent || !foupCartStation.LPs[port - 1].CartStageUp || !foupCartStation.LPs[port - 1].CartOpen)
            {
                MsgBox.ShowMsg("請確認子車已經頂升開蓋，以便擷取Mark影像");
                return;
            }
            Log.WriteOperationLog("Press GetCarkMarkOffset Button");
            Thread Test = new Thread(() =>
            {
                double[] NewPose = new double[6];
                string RobotPose = robotControl1.GetSqlRobotPoseSV(AML.RobotControl.RobotStageType.Port2, 2);
                double[] Pose = RobotPose.Split(',').Select(Double.Parse).ToArray();
                aoiControl1.GetNewGraspPoseFromCartImage(port, Pose, out NewPose);
            });
            Test.Start();
        }
        private async void RLManualRun_Click(object sender, EventArgs e)
        {
            if (!Core.Busy)
            {
                Log.WriteSystemLog("System", "自動排程運轉中，不允許手動下貨");
                MsgBox.ShowMsg("自動排程運轉中，不允許手動下貨");
                return;
            }
            if (RLSelectPort.Text == string.Empty || RLSelectPort.Text == null)
            {
                Log.WriteSystemLog("System", "請選擇欲手動下貨的Port");
                MsgBox.ShowMsg("尚未選定下貨的Port，無法執行手動下貨");
                return;
            }

            MsgBox.ShowMsg("開始確認機台狀態Sensor是否正常可啟動自動排程");
            Log.WriteSystemLog("AutoRun", "確認中..確認機台狀態Sensor是否正常");
            bool CheckSensorResult = false;
            await Task.Run(delegate()
            {
                bool Reply = false;
                while (!Reply)
                {
                    CheckSensorResult = Core.CheckSensorPresentSequence();
                    Reply = true;
                    Thread.Sleep(100);
                }
            });
            if (!CheckSensorResult)
            {
                Log.WriteSystemLog("AutoRun", "機台/元件狀態異常 or 比對帳籍與實際狀態有出入，請現場人員確認");
                return;
            }
            
            DialogResult result = MsgBox.ShowYesNo("確定進行Manual Run?");
            if (result == DialogResult.No)
                return;

            Log.WriteOperationLog("執行Manual Run");

            //建立CJ及WaferInfo
            int Port = Convert.ToInt16(RLSelectPort.Text);
            string CartID = foupCartStation.LPs[Port - 1].CartId;
            string ManualCJID = "ManualRun_P" + Port.ToString() + "_" + CartID;
            ManualRunInfo(ManualCJID, Port, CartID);

            if (!Core.BG_AutoRun.IsBusy)
                Core.BG_AutoRun.RunWorkerAsync("ManualRun");      // 跟一般 Auto 下貨一樣
        }
        private async void RLCycleRun_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("Press CycleRun Button");

            if (Core.Busy)
            {
                MsgBox.ShowMsg("目前自動排程已是運轉狀態!");
                return;
            }

            DialogResult ReadyResult = MsgBox.ShowYesNo("請確認已將Cycle FOUP放置完成?");
            if (ReadyResult == DialogResult.No)
                return;
            MsgBox.ShowMsg("開始確認機台狀態Sensor是否正常可啟動Cycle排程");
            Log.WriteSystemLog("AutoRun", "確認中..確認機台狀態Sensor是否正常");
            bool CheckSensorResult = false;
            await Task.Run(delegate()
            {
                bool Reply = false;
                while (!Reply)
                {
                    CheckSensorResult = Core.CheckSensorPresentSequence();
                    Reply = true;
                    Thread.Sleep(100);
                }
            });
            if (!CheckSensorResult)
            {
                Log.WriteSystemLog("AutoRun", "機台/元件狀態異常 or 比對帳籍與實際狀態有出入，請現場人員確認");
                return;
            }
            DialogResult ContinueRunResult = MsgBox.ShowYesNo("確定執行CycleRun?");
            if (ContinueRunResult == DialogResult.No)
                return;

            Log.WriteOperationLog("執行Cycle Run");

            if (!Core.BG_CycleRun.IsBusy)
                Core.BG_CycleRun.RunWorkerAsync("CycleRun");

            BtMonitor.PerformClick();
        }
        private void BtBack_Click(object sender, EventArgs e)
        {
            BtMonitor_Click(sender, e);
            if (UserLevel >= 2)
            {
                OpGroupButtonVisable(true);
                OpGroupButtonEnable(true);
                //GBOperation.Visible = true;
                TroubleShootingButtonShow();
            }
        }
        private void RefreshLotInfo()
        {
            DGV_LotInformation.DataSource = MySQL.Read2DArray_Data("cjid,storage,foupid,state", "pool_foupinfo", "1");
            if (DGV_LotInformation.DataSource != null)
            {
                DGV_LotInformation.RowHeadersWidth = 13;
                for (int i = 0; i < DGV_LotInformation.Columns.Count; i++)
                    DGV_LotInformation.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
        private bool ManualRunInfo(string CJID, int Port, string CartId)
        {

            ManualRunForm.ShowMsg(Port, CartId);
            if (ManualRunForm.Result == DialogResult.OK)
            {
                string CJID_STK = CJID + "_STK";
                string CJID_Cart = CJID + "_Cart";

                string CJ_STK_FoupList = string.Empty;
                string CJ_Cart_FoupList = string.Empty;

                int ToSTK = ManualRunForm.InQty;
                int ToCart = ManualRunForm.OutQty;
                Log.WriteOperationLog("User ManualRun Port" + Port + "(CartID: " + CartId + "), Transfer Foup ToSTK:" + ToSTK + "ToCart:" + ToCart);
                
                
                for (int i = 1; i <= 6; i++)
                {
                    if (i <= ToSTK)
                        CJ_STK_FoupList = CJ_STK_FoupList + "," + "foup" + i.ToString();
                    if (i <= ToCart)
                        CJ_Cart_FoupList = CJ_Cart_FoupList + "," + "foup" + i.ToString();
                }
                MySQL.Insert_CJ(CJID_STK, CoreCJFromTo.Cart_STK.ToString(), CJ_STK_FoupList.Substring(1));
                MySQL.Insert_CJ(CJID_Cart, CoreCJFromTo.STK_Cart.ToString(), CJ_Cart_FoupList.Substring(1));
                for (int j = 0; j < 6; j++)
                {
                    if (j < ToSTK)
                        MySQL.Insert_FoupInfo(Port.ToString(), CJID_STK, CartId, CJ_STK_FoupList.Substring(1).Split(',')[j], CoreFoupState.Wait.ToString());
                    if (j < ToCart)
                        MySQL.Insert_FoupInfo(Port.ToString(), CJID_Cart, CartId, CJ_Cart_FoupList.Substring(1).Split(',')[j], CoreFoupState.Wait.ToString());
                }
                
                Core.RefreshData();
                return true;
            }
            else
            {
                Log.WriteOperationLog("ManualRun Foup Fail. User Cancel Cart (" + Port + "," + CartId + ")");
                return false;
            }
        }
        private void OpTab_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                aoiControl1.CamStopAllCamera();
                UpdateCameraButton(true, true, false);

                picCameraView.Image.Dispose();
                picCameraView.Image = null;
                picCameraView.Refresh();

                if (OpTab.SelectedIndex == 1)
                    TeachingTab.SelectedIndex = 1;
            }
            catch (Exception ex)
            { }
        }

        //=====CameraCalib Page=====
        private void CameraCalibPage_UI()
        {
            // CameraCalib
            List<string> CameraList = new List<string>(Enum.GetNames(typeof(AoiUnitLocate)));
            CameraList.Remove("Unknown");
            comCameraList.DataSource = CameraList;

            DGV_RobotPoses.Enabled = false;
            DGV_RobotPoses.ColumnHeadersVisible = false;
            DGV_RobotPoses.RowHeadersVisible = false;
            DGV_RobotPoses.ReadOnly = true;
            DGV_RobotPoses.ScrollBars = ScrollBars.None;
        }
        private void comCameraList_EnabledChanged(object sender, EventArgs e)
        {
            if (comCameraList.Enabled)
            {
                BtnSetCamera.Text = "Set";
                comCameraList.SelectedIndex = -1;
                panCamManual.Enabled = false;
                DGV_RobotPoses.Enabled = false;
                DGV_RobotPoses.DataSource = null;
            }
            else
            {
                BtnSetCamera.Text = "Reset";
                panCamManual.Enabled = true;
                DGV_RobotPoses.Enabled = true;
                DGV_RobotPoses.DataSource = aoiControl1.CalibPoseTable;
                DGV_RobotPoses.Columns[0].Width = 50;
                DGV_RobotPoses.Columns[1].Width = DGV_RobotPoses.Width - 50;
            }
            panCamManual.Enabled = !comCameraList.Enabled;
            BtMovCalibPose.Enabled = !comCameraList.Enabled;
            btnStartGrabCalibImages.Enabled = !comCameraList.Enabled;
        }
        private void BtnSetCamera_Click(object sender, EventArgs e)
        {
            if (comCameraList.Enabled)
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                {
                    MsgBox.ShowMsg("請選擇欲使用的Camera");
                    return;
                }
            comCameraList.Enabled = !comCameraList.Enabled;
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);

                aoiControl1.CamStart(Locate);
                UpdateCameraButton(false, false, true);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Error: " + ex.Message);
            }
        }
        private void btnGrab_Click(object sender, EventArgs e)
        {
            try
            {
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);

                aoiControl1.CamGrab(Locate);
                UpdateCameraButton(false, false, true);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Error: " + ex.Message);
            }
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);

                aoiControl1.CamStop(Locate);
                UpdateCameraButton(true, true, false);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Error: " + ex.Message);
            }
        }
        private void btnInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);

                string[] CamInfo;
                aoiControl1.CamInfo(Locate, out CamInfo);
                string CamInfoMsg = "CCD Locate:\t" + comCameraList.Text + "\n" +
                                    "CCD Model:\t" + CamInfo[0] + "\n" +
                                    "Image Size:\t" + CamInfo[1] + "\n" +
                                    "Camera IP: \t" + CamInfo[2] + "\n" +
                                    "Camera Mode: \t" + CamInfo[3];
                MsgBox.ShowMsg(CamInfoMsg);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Error: " + ex.Message);
            }
        }
        private void btnLightOn_Click(object sender, EventArgs e)
        {
            try
            {
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);

                aoiControl1.LightOn(Locate);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Error: " + ex.Message);
            }            
        }
        private void btnLightOff_Click(object sender, EventArgs e)
        {
            try
            {
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);

                aoiControl1.LightOff(Locate);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Light Error: " + ex.Message);
            }            
        }
        private void btnOpenImageFolder_Click(object sender, EventArgs e)
        {
            string LogFolder = XML.Read("Setting/Form1/Logfolder", "D:\\AML");

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.InitialDirectory = @"OcrSetting\";
            dialog.RestoreDirectory = true;
            dialog.Multiselect = false;
            dialog.Filter = " 影像檔案(*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string ImagePath = dialog.FileName;
                    picCameraView.Image = new Bitmap(ImagePath);
                    Log.WriteSystemLog("System", "讀取影像檔案: " + Path.GetFileName(ImagePath));
                }
                catch (Exception ex)
                {
                    MsgBox.ShowMsg("Open Image Error: " + ex.Message);
                }
            }
        }
        private void btnDetectMark_Click(object sender, EventArgs e)
        {
            try
            {
                aoiControl1.CamStopAllCamera();
                Bitmap bmp = (Bitmap)picCameraView.Image.Clone();
                //Bitmap bmp = new Bitmap(picCameraView.Image);
                Thread DetectAM = new Thread(() =>
                {
                    string[] Result = new string[2];
                    double matchScore = 0.5;
                    double matchLevel = 1;
                    if (!aoiControl1.GetMarkImageMatchingResult(bmp, matchScore, matchLevel, out Result))
                    {
                        Log.WriteSystemLog(aoiControl1.ModuleName, "Alignment Mark Error!");
                        return;
                    }
                    Log.WriteSystemLog(aoiControl1.ModuleName, Result[0] + ", Score:" + Result[1]);
                });
                DetectAM.Start();
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Mark Image Process Error: " + ex.Message);
            }
        }
        private void btnDetectCalibPlate_Click(object sender, EventArgs e)
        {
            try
            {
                aoiControl1.CamStopAllCamera();
                Bitmap bmp = (Bitmap)picCameraView.Image.Clone();
                //Bitmap bmp = new Bitmap(picCameraView.Image);
                Thread Test = new Thread(() =>
                {
                    string[] Result = new string[2];
                    if (!aoiControl1.GetCalibPlateObjDetectResult(bmp))
                    {
                        Log.WriteSystemLog(aoiControl1.ModuleName, "Detect CalibPlate Error!");
                        return;
                    }
                    Log.WriteSystemLog(aoiControl1.ModuleName, "Detect CalibPlate Success!");
                });
                Test.Start();
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Detect CalibPlate Error: " + ex.Message);
            }
        }
        private void btnMovCalibPose_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGV_RobotPoses.CurrentRow == null)
                {
                    MsgBox.ShowMsg("請點選欲動作的相機校正位置");
                    return;
                }
                int rowindex = DGV_RobotPoses.CurrentRow.Index;

                DialogResult Result = MsgBox.ShowYesNo("是否要單動Robot到 CameraCalib Pose" + (rowindex + 1).ToString() + "的動作位置?");
                if (Result == System.Windows.Forms.DialogResult.No)
                    return;
                AoiUnitLocate SelectedCam;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out SelectedCam))
                    throw new Exception("欲處理的相機校正位置未被定義: " + comCameraList.Text);
                Log.WriteOperationLog("單動Robot CameraCalib Pose" + (rowindex + 1).ToString() + "的動作位置");
                robotControl1.CmdCalibCamera(SelectedCam, rowindex + 1);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Calib-Robot Pose: " + ex.Message);
            }
        }
        private void btnMovCalibPoseEnd_Click(object sender, EventArgs e)
        {
            try
            {

                DialogResult Result = MsgBox.ShowYesNo("是否要單動Robot到 CameraCalib Pose End 的動作位置?");
                if (Result == System.Windows.Forms.DialogResult.No)
                    return;
                AoiUnitLocate SelectedCam;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out SelectedCam))
                    throw new Exception("欲處理的相機校正位置未被定義: " + comCameraList.Text);
                Log.WriteOperationLog("單動Robot CameraCalib Pose End 的動作位置");
                robotControl1.CmdCalibCameraEnd(SelectedCam);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Calib-Robot Pose: " + ex.Message);
            }
        }
        private void btnStartGrabCalibImages_Click(object sender, EventArgs e)
        {
            try
            {
                Log.WriteOperationLog("Press Start Auto Grab Calib Images Button");

                if (Core.Busy)
                {
                    MsgBox.ShowMsg("目前自動排程已是運轉狀態!");
                    return;
                }
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);

                DialogResult Result;
                Result = MsgBox.ShowYesNo("是否已淨空子車，並且安裝校正版於手臂夾爪上?");
                if (Result == System.Windows.Forms.DialogResult.No)
                    return;
                Result = MsgBox.ShowYesNo("確定開始啟動AutoCameraCalib移動手臂位置並拍攝校正版?");
                if (Result == System.Windows.Forms.DialogResult.No)
                    return;

                if (!Core.BG_HandEyeCalibration.IsBusy)
                    Core.BG_HandEyeCalibration.RunWorkerAsync(Locate.ToString());
                DGV_RobotPoses.ClearSelection();
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Calib-Robot Pose: " + ex.Message);
            }
        }
        private void btnStartHandEyeCalib_Click(object sender, EventArgs e)
        {
            try
            {
                Log.WriteOperationLog("Press Start Hand-Eye Calib Button");
                if (comCameraList.Text == string.Empty || comCameraList.Text == null)
                    throw new Exception("未選擇欲處理的光源/相機位置");
                AoiUnitLocate Locate;
                if (!Enum.TryParse<AoiUnitLocate>(comCameraList.Text, out Locate))
                    throw new Exception("欲處理的光源/相機位置未被定義: " + comCameraList.Text);
                aoiControl1.GetHandEyeCalibrationResultAndSetXML(Locate);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Camera Calib-Robot Pose: " + ex.Message);
            }
        }
        private void UpdateCameraButton(bool startEnable, bool grabEnable, bool stopEnable)
        {
            btnStart.Enabled = startEnable;
            btnGrab.Enabled = grabEnable;
            btnStop.Enabled = stopEnable;
        }

        //=====RobotTeach Page=====
        private void RobotTeachPage_UI()
        {
            List<string> CmdStage = new List<string>(Enum.GetNames(typeof(RobotControl.RobotStageType)));
            CmdStage.Remove(RobotControl.RobotStageType.Robot.ToString());
            CB_SourceModule.DataSource = CmdStage;
            CB_SourceModule.SelectedIndex = -1;
            CB_SourceIndex.SelectedIndex = -1;

            listJogMotion.Items.Add("1mm/0.1°");
            listJogMotion.Items.Add("5mm/0.5°");
            listJogMotion.Items.Add("10mm/1°");
            listJogMotion.Items.Add("30mm/3°");

            CB_MoveType.Items.Add(RobotControl.RobotJogType.Robot.ToString());
            CB_MoveType.Items.Add(RobotControl.RobotJogType.Tool.ToString());
            CB_MoveType.SelectedIndex = -1;
            CB_PointLineType.DataSource = Enum.GetNames(typeof(RobotControl.RobotMotionType));
            CB_PointLineType.SelectedIndex = -1;

        }
        private void TeachingTab_SelectedIndexChanged(object sender, EventArgs e)
        {
            robotControl1.ShowHeartBeat = (OpTab.SelectedIndex == 1 && TeachingTab.SelectedIndex == 1);
            if (OpTab.SelectedIndex == 1)
            {
                if (TeachingTab.SelectedIndex == 1)
                {
                    listJogMotion.SelectedIndex = 0;
                    CB_MoveType.Text = RobotControl.RobotJogType.Robot.ToString();
                    CB_PointLineType.Text = RobotControl.RobotMotionType.Line.ToString();
                    btnRunMotion.Text = (robotControl1.RunMotionFlag) ? "RunMotion" : "StopMotion";
                }
            }
        }
        private void CB_SourceModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            CB_SourceIndex.Items.Clear();
            if (CB_SourceModule.SelectedIndex != -1)
            {
                int indexNum = 0;
                RobotControl.RobotStageType Module;
                if (!Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Module))
                {
                    Log.WriteSystemLog("System", "Unknwon Robot SourceModule");
                    return;
                }
                switch (Module)
                {
                    case RobotControl.RobotStageType.Port1:
                    case RobotControl.RobotStageType.Port2:
                        indexNum = 9;
                        break;
                    case RobotControl.RobotStageType.Shelf:
                        indexNum = 3;
                        break;
                    case RobotControl.RobotStageType.Stocker:
                        indexNum = 2;
                        break;
                }
                for (int i = 1; i <= indexNum; i++)
                    CB_SourceIndex.Items.Add(i.ToString());
                if (Module.ToString().Contains("Port"))
                {
                    CB_SourceIndex.Items.Add("Camera 1 (STK)");
                    CB_SourceIndex.Items.Add("Camera 2 (Door)");
                }
                CB_SourceIndex.SelectedIndex = -1;
            }
        }
        private void CB_SourceModule_EnabledChanged(object sender, EventArgs e)
        {
            panRobotTeachBtns.Enabled = !CB_SourceModule.Enabled;
            btnReadRecordPose.Enabled = !CB_SourceModule.Enabled;
            btnSaveCurrentPose.Enabled = !CB_SourceModule.Enabled;
        }
        private void btnTeachStart_Click(object sender, EventArgs e)
        {
            try
            {
                CB_SourceModule.Enabled = !CB_SourceModule.Enabled;
                CB_SourceIndex.Enabled = !CB_SourceIndex.Enabled;

                if (CB_SourceModule.Enabled && CB_SourceIndex.Enabled)
                    btnTeachStart.Text = "Set TeachPose";
                else
                    btnTeachStart.Text = "Reset";
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot SetTeachPose error: " + ex.Message);
            }
        }
        private void btnTeachGet_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_SourceModule.Text == string.Empty || CB_SourceIndex.Text == string.Empty)
                    throw new Exception("請選擇儲存手臂姿態的'Module Stage'和'Position Index'位置");

                RobotControl.RobotStageType Stage;
                Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                int PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);                
                robotControl1.CmdTeachGet(Stage, PositionIndex);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot TeachGet error: " + ex.Message);
            }
        }
        private void btnTeachTrigger_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_SourceModule.Text == string.Empty || CB_SourceIndex.Text == string.Empty)
                    throw new Exception("請選擇儲存手臂姿態的'Module Stage'和'Position Index'位置");

                RobotControl.RobotStageType Stage;
                Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                int PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                robotControl1.CmdDeveloper(RobotControl.RobotDevelopType.h_trigger, string.Empty);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void btnTeachClamp_Click(object sender, EventArgs e)
        {
            try
            {
                    robotControl1.CmdClamp(true);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void btnRunMotion_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnRunMotion.Text.Contains("Run"))
                    robotControl1.CmdRunMotion();
                else
                    robotControl1.CmdStopMotion();
            }
            catch (Exception ex)
            { MsgBox.ShowMsg("Robot command error: " + ex.Message); }
        }
        private void btnResetError_Click(object sender, EventArgs e)
        {
            try
            { robotControl1.CmdResetError(); }
            catch (Exception ex)
            { MsgBox.ShowMsg("Robot command error: " + ex.Message); }
        }
        private void btnTeachUnclamp_Click(object sender, EventArgs e)
        {
            try
            {
                robotControl1.CmdClamp(false);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        
        private void btnReadRecordPose_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_SourceModule.Text == string.Empty || CB_SourceIndex.Text == string.Empty)
                    throw new Exception("請選擇儲存手臂姿態的'Module Stage'和'Position Index'位置");

                RobotControl.RobotStageType Stage;
                Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                int PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                string RecordPose = robotControl1.GetSqlRobotPoseSV(Stage, PositionIndex);
                if(RecordPose == string.Empty || RecordPose == null)
                    throw new Exception("查無機械手臂紀錄位置");
                string[] Pose = RecordPose.Split('(', ',', ')');
                TB_PoseX.Text = Pose[0];
                TB_PoseY.Text = Pose[1];
                TB_PoseZ.Text = Pose[2];
                TB_PoseRx.Text = Pose[3];
                TB_PoseRy.Text = Pose[4];
                TB_PoseRz.Text = Pose[5];
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnCCW_Click(object sender, EventArgs e)
        {
            try
            {
                if (listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion尚未設定");
                string JogStr = listJogMotion.Text.Split('/')[1];
                double JogValue = 0 - Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 1));
                robotControl1.CmdJointJog(RobotControl.RobotJogType.Joint_6, JogValue);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnCW_Click(object sender, EventArgs e)
        {
            try
            {
                if (listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion尚未設定");
                string JogStr = listJogMotion.Text.Split('/')[1];
                double JogValue = Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 1));
                robotControl1.CmdJointJog(RobotControl.RobotJogType.Joint_6, JogValue);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnXplus_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_MoveType.SelectedIndex == -1 || CB_PointLineType.SelectedIndex == -1 || listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion/MoveType尚未設定");
                RobotControl.RobotJogType JogType;
                if (!Enum.TryParse<RobotControl.RobotJogType>(CB_MoveType.Text, out JogType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_MoveType.Text);
                RobotControl.RobotMotionType MovType;
                if (!Enum.TryParse<RobotControl.RobotMotionType>(CB_PointLineType.Text, out MovType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_PointLineType.Text);

                string JogStr = listJogMotion.Text.Split('/')[0];
                double JogValue = Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 2));
                string[] Pose = new string[] { "0", "0", "0", "0", "0", "0" };
                Pose[0] = JogValue.ToString();
                robotControl1.CmdCartesianJog(JogType, MovType, String.Join(",", Pose));
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnXminus_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_MoveType.SelectedIndex == -1 || CB_PointLineType.SelectedIndex == -1 || listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion/MoveType尚未設定");
                RobotControl.RobotJogType JogType;
                if (!Enum.TryParse<RobotControl.RobotJogType>(CB_MoveType.Text, out JogType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_MoveType.Text);
                RobotControl.RobotMotionType MovType;
                if (!Enum.TryParse<RobotControl.RobotMotionType>(CB_PointLineType.Text, out MovType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_PointLineType.Text);
                
                string JogStr = listJogMotion.Text.Split('/')[0];
                double JogValue = 0 - Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 2));
                string[] Pose = new string[] { "0", "0", "0", "0", "0", "0" };
                Pose[0] = JogValue.ToString();
                robotControl1.CmdCartesianJog(JogType, MovType, String.Join(",", Pose));
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnYplus_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_MoveType.SelectedIndex == -1 || CB_PointLineType.SelectedIndex == -1 || listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion/MoveType尚未設定");
                RobotControl.RobotJogType JogType;
                if (!Enum.TryParse<RobotControl.RobotJogType>(CB_MoveType.Text, out JogType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_MoveType.Text);
                RobotControl.RobotMotionType MovType;
                if (!Enum.TryParse<RobotControl.RobotMotionType>(CB_PointLineType.Text, out MovType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_PointLineType.Text);
                string JogStr = listJogMotion.Text.Split('/')[0];
                double JogValue = Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 2));
                string[] Pose = new string[] { "0", "0", "0", "0", "0", "0" };
                Pose[1] = JogValue.ToString();
                robotControl1.CmdCartesianJog(JogType, MovType, String.Join(",", Pose));
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnYminus_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_MoveType.SelectedIndex == -1 || CB_PointLineType.SelectedIndex == -1 || listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion/MoveType尚未設定");
                RobotControl.RobotJogType JogType;
                if (!Enum.TryParse<RobotControl.RobotJogType>(CB_MoveType.Text, out JogType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_MoveType.Text);
                RobotControl.RobotMotionType MovType;
                if (!Enum.TryParse<RobotControl.RobotMotionType>(CB_PointLineType.Text, out MovType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_PointLineType.Text);
                string JogStr = listJogMotion.Text.Split('/')[0];
                double JogValue = 0 - Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 2));
                string[] Pose = new string[] { "0", "0", "0", "0", "0", "0" };
                Pose[1] = JogValue.ToString();
                robotControl1.CmdCartesianJog(JogType, MovType, String.Join(",", Pose));
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnZplus_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_MoveType.SelectedIndex == -1 || CB_PointLineType.SelectedIndex == -1 || listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion/MoveType尚未設定");
                RobotControl.RobotJogType JogType;
                if (!Enum.TryParse<RobotControl.RobotJogType>(CB_MoveType.Text, out JogType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_MoveType.Text);
                RobotControl.RobotMotionType MovType;
                if (!Enum.TryParse<RobotControl.RobotMotionType>(CB_PointLineType.Text, out MovType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_PointLineType.Text);
                string JogStr = listJogMotion.Text.Split('/')[0];
                double JogValue = Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 2));
                string[] Pose = new string[] { "0", "0", "0", "0", "0", "0" };
                Pose[2] = JogValue.ToString();
                robotControl1.CmdCartesianJog(JogType, MovType, String.Join(",", Pose));
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void BtnZminus_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_MoveType.SelectedIndex == -1 || CB_PointLineType.SelectedIndex == -1 || listJogMotion.SelectedIndex == -1)
                    throw new Exception("欲動作的JogMotion/MoveType尚未設定");
                RobotControl.RobotJogType JogType;
                if (!Enum.TryParse<RobotControl.RobotJogType>(CB_MoveType.Text, out JogType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_MoveType.Text);
                RobotControl.RobotMotionType MovType;
                if (!Enum.TryParse<RobotControl.RobotMotionType>(CB_PointLineType.Text, out MovType))
                    throw new Exception("欲動作的MoveType尚未設定未被定義: " + CB_PointLineType.Text);
                string JogStr = listJogMotion.Text.Split('/')[0];
                double JogValue = 0 - Convert.ToDouble(JogStr.Substring(0, JogStr.Length - 2));
                string[] Pose = new string[] { "0", "0", "0", "0", "0", "0" };
                Pose[2] = JogValue.ToString();
                robotControl1.CmdCartesianJog(JogType, MovType, String.Join(",", Pose));
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void btnSaveCurrentPose_Click(object sender, EventArgs e)
        {
            try
            {
                if (CB_SourceModule.Text == string.Empty || CB_SourceIndex.Text == string.Empty)
                    throw new Exception("請選擇儲存手臂姿態的'Module Stage'和'Position Index'位置");
                
                if(CB_SourceModule.Enabled == true || CB_SourceIndex.Enabled == true)
                    throw new Exception("請點擊SetTeachPose，確認欲儲存的手臂姿態的'Module Stage'和'Position Index'位置");

                RobotControl.RobotStageType Stage;
                Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                string Position = CB_SourceIndex.Text;


                Thread WaitRobot = new Thread(() =>
                {
                    robotControl1.QryRobotCurrentPose(true);
                    string[] Pose = new string[] { TB_PoseX.Text, TB_PoseY.Text, TB_PoseZ.Text, TB_PoseRx.Text, TB_PoseRy.Text, TB_PoseRz.Text };
                    string CurrentPose = String.Join(",", Pose);
                    this.Invoke(new MethodInvoker(delegate()
                    {
                        DialogResult result = MsgBox.ShowYesNo("是否儲存現在手臂姿態位置:\r\n" + CurrentPose + " ?");
                        if (result == System.Windows.Forms.DialogResult.Yes)
                        {
                            if (Position.Contains("Camera"))
                                robotControl1.SetSqlRobotPoseSV(Stage, Position.Contains("STK") ? 100: 200, CurrentPose);
                            else
                                robotControl1.SetSqlRobotPoseSV(Stage, Convert.ToInt16(Position), CurrentPose);
                        }
                    }));
                });
                WaitRobot.Start();
                
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void btnHome_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Result = MsgBox.ShowYesNo("請問是否要手動回Home?");
                if (Result == System.Windows.Forms.DialogResult.No)
                    return;
                robotControl1.CmdHome(false);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }
        private void btnSendRobotCmd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCmdRobotStr.Text == string.Empty || txtCmdRobotStr.Text == null)
                    throw new Exception("請輸入Robot指令文字");
                robotControl1.CmdUserDefined(txtCmdRobotStr.Text);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot command error: " + ex.Message);
            }
        }

        //=====Login Page=====
        private void LGLoginBtn_Click(object sender, EventArgs e)
        {
            DataTable account_info;
            if ((LGAccount.Text == "") || (LGPassword.Text == ""))
            {
                LGLoginMessage.Text = "請輸入正確的帳號密碼";
                return;
            }
            account_info = MySQL.Read2DArray_Data("*", "account", "name = '" + LGAccount.Text + "'");
            if (account_info.Rows.Count == 0)
            {
                LGLoginMessage.Text = "帳號或密碼錯誤";
                return;
            }
            if (LGPassword.Text != account_info.Rows[0][1].ToString())
            {
                LGLoginMessage.Text = "帳號或密碼錯誤";
                return;
            }
            MySQL.Set_data("lastlogin", "account", "name = '" + LGAccount.Text + "'", "NOW()");
            LGAccessTab.SelectedIndex = 1;
            LGUserAccount.Text = LGAccount.Text;
            Log.UserName = LGAccount.Text;
            LGAccount.Text = "";
            LGPassword.Text = "";
            LGLoginMessage.Text = "";

            LGUserLastLogin.Text = DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToLongTimeString();
            UserLevel = Convert.ToInt32(account_info.Rows[0][2]);
            UserLevelManage();
        }
        private void LGLogOutBtn_Click(object sender, EventArgs e)
        {
            if (UserLevel != 0)
            {
                UserLevel = 0;
                MySQL.Set_data("lastlogout", "account", "name = '" + LGUserAccount.Text + "'", "NOW()");
                LGUserAccount.Text = "Guest";
                SystemPanel.SelectTab("tabMain");
                Log.UserName = "guest";
                UserLevelManage();
                TroubleShootingButtonHide();
            }
        }       
        private void LGAddNewAccountBtn_Click(object sender, EventArgs e)
        {
            DataTable account_info;

            if (LGAddAccount.Text == "")
            {
                LGAddMessage.Text = "請輸入帳號";
                return;
            }
            account_info = MySQL.Read2DArray_Data("*", "account", "name = '" + LGAddAccount.Text + "'");
            if (account_info.Rows.Count > 0)
            {
                LGAddMessage.Text = "帳號已存在";
                return;
            }
            if (LGAddPassword.Text == "" || LGAddPassword2.Text == "")
            {
                LGAddMessage.Text = "請輸入密碼";
                return;
            }
            if (LGAddPassword.Text != LGAddPassword2.Text)
            {
                LGAddMessage.Text = "確認密碼不正確";
                return;
            }
            if (LGAddAuthority.SelectedIndex == -1)
            {
                LGAddMessage.Text = "請選擇權限";
                return;
            }
            switch (LGAddAuthority.Text)
            {
                case "Administrator":
                    MySQL.Insert_Access(LGAddAccount.Text, LGAddPassword.Text, "3");
                    MsgBox.ShowMsg("新增系統管理者成功");
                    break;
                case "Engineer":
                    MySQL.Insert_Access(LGAddAccount.Text, LGAddPassword.Text, "2");
                    MsgBox.ShowMsg("新增工程師成功");
                    break;
                case "Operator":
                    MySQL.Insert_Access(LGAddAccount.Text, LGAddPassword.Text, "1");
                    MsgBox.ShowMsg("新增操作人員成功");
                    break;
                default:
                    break;
            }
            LGAddAccount.Text = "";
            LGAddPassword.Text = "";
            LGAddPassword2.Text = "";
            LGAddMessage.Text = "";
        }
        private void LGRefresh_Click(object sender, EventArgs e)
        {
            LGAccountTable.DataSource = MySQL.Read2DArray_Data("name,access", "account", "1");
        }
        private void LGDeleteBtn_Click(object sender, EventArgs e)
        {
            string account = LGAccountTable.SelectedCells[0].Value.ToString();
            DialogResult result = MsgBox.ShowYesNo("警告：確定刪除此帳號:" + account + " ?");
            if (result == DialogResult.Yes)
            {
                MySQL.Delete_Acount(account);
                LGRefresh_Click(sender,e);
            }
        }
        private void LGChangePasswordBtn_Click(object sender, EventArgs e)
        {
            if (LGChangeOld.Text == "")
            {
                MsgBox.ShowMsg("請輸入密碼");
                return;
            }

            DataTable account_info = MySQL.Read2DArray_Data("*", "account", "name = '" + LGUserAccount.Text + "'");
            if (LGChangeOld.Text != account_info.Rows[0][1].ToString())
            {
                MsgBox.ShowMsg("舊密碼錯誤");
                return;
            }

            if (LGChangeNew.Text == "" || LGChangeNew2.Text == "")
            {
                MsgBox.ShowMsg("請輸入新密碼");
                return;
            }

            if (LGChangeNew.Text != LGChangeNew2.Text)
            {
                MsgBox.ShowMsg("確認新密碼錯誤");
                return;
            }

            MySQL.Set_data("password", "account", "name = '" + LGUserAccount.Text + "'", "'" + LGChangeNew.Text + "'");
            MsgBox.ShowMsg("密碼更改成功");

            LGChangeOld.Text = "";
            LGChangeNew.Text = "";
            LGChangeNew2.Text = "";
        }
        private void LGPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.ToString() == "Return")
            {
                LGLoginBtn.Focus();
                LGLoginBtn_Click(sender, e);
            }
        }

        private void UserLevelManage()
        {
            if (UserLevel == 0)
            {
                ALM_Page.ClearAlarmEnable(false);

                BtOperation.Enabled = false;
                BtExit.Enabled = true;
                BtSetting.Enabled = false;

                AboutMessage.Enabled = false;
                BG_ConnectionSetting.Visible = false;

                LGAccessTab.SelectedIndex = 0;
                AddAccountGB.Visible = false;
                LGDeleteGB.Visible = false;

                OpTab.SelectedIndex = 0;
                OpGroupButtonVisable(false);
                OpGroupButtonEnable(false);
                TroubleShootingButtonHide();
                TroubleShootingPannelHide();
            }
            if (UserLevel >= 1)
            {
                OpGroupButtonVisable(false);
                OpGroupButtonEnable(true);
                AboutMessage.Enabled = true;
                BtOperation.Enabled = true;
            }
            if (UserLevel >= 2)
            {
                ALM_Page.ClearAlarmEnable(true);

                BtExit.Enabled = true;
                BtSetting.Enabled = true;

                BG_ConnectionSetting.Visible = true;
            }
            if (UserLevel >= 3)
            {
                AddAccountGB.Visible = true;
                LGDeleteGB.Visible = true;
            }

            switch (UserLevel)
            {
                case 3:
                    LGUserAccess.Text = "3-Administrator";
                    Log.WriteSystemLog("System", "系統管理員登入<" + LGUserAccount.Text + ">");
                    break;
                case 2:
                    LGUserAccess.Text = "2-Engineer";
                    Log.WriteSystemLog("System", "工程師登入<" + LGUserAccount.Text + ">");
                    break;
                case 1:
                    LGUserAccess.Text = "1-Operator";
                    Log.WriteSystemLog("System", "操作人員登入<" + LGUserAccount.Text + ">");
                    break;
                default:
                    Log.WriteSystemLog("System", "切換為來賓模式");
                    break;
            }
            MySQL.Set_data("sv_value", "sv", "sv_id = 8000101", "'" + LGUserAccount.Text + "'");       // User Account
            MySQL.Set_data("sv_value", "sv", "sv_id = 8000102", "'" + UserLevel.ToString() + "'");       // User level
            SA.SendEvent((9100190 + UserLevel).ToString());
        }
        private void AutoLogIn(object sender, EventArgs e)
        {
            string Administor = "aml";
            string[] AccountList = MySQL.Read1DArray_Data("name", "account", "1");
            if (Array.Exists(AccountList, Element => Element == Administor))
            {
                LGAccount.Text = Administor;
                LGPassword.Text = MySQL.Read_data("password", "account", "name ='" + Administor + "'");
                LGLoginBtn_Click(sender, e);
            }
        }

        //=====Log Page=====
        private void LogOpenFolderBtn_Click(object sender, EventArgs e)
        {
            Process.Start(Log.FolderPath);
        }
        private void LogRefreshBtn_Click(object sender, EventArgs e)
        {
            LogTree.Nodes.Clear();
            if (HistorylogStart.Value.Date > HistorylogEnd.Value.Date)
            {
                MsgBox.ShowMsg("時間範圍選取錯誤");
                return;
            }
            double datecount = HistorylogEnd.Value.AddDays(1).Date.Subtract(HistorylogStart.Value.Date).TotalDays;
            if (datecount > 60)
            {
                MsgBox.ShowMsg("為避免資料量過大，選取時間範圍請在兩個月以內");
                return;
            }
            if (!Directory.Exists(Log.FolderPath))
            {
                MsgBox.ShowMsg("請確認設定路徑，設定不存在: " + Log.FolderPath);
                return;
            }
            for (int i = 0; i < datecount + 1; i++)
            {
                List<string> dirs = new List<string>(Directory.EnumerateDirectories(Log.FolderPath, HistorylogStart.Value.Date.AddDays(i).ToString("yyyyMMdd")));
                foreach (var dir in dirs)
                {
                    TreeNode TestNode = new TreeNode();
                    TestNode.Nodes.Add("");
                    TestNode.Text = dir.Substring(dir.LastIndexOf("\\") + 1);
                    LogTree.Nodes.Add(TestNode);
                }
            }
        }
        private void LogTree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            e.Node.Nodes.Clear();
            string file_path = Log.FolderPath + "\\" + e.Node.Text;
            List<string> dirs1 = new List<string>(Directory.EnumerateFiles(file_path));
            foreach (var dir1 in dirs1)
                e.Node.Nodes.Add(dir1.Substring(dir1.LastIndexOf("\\") + 1));
        }
        private void LogTree_AfterCollapse(object sender, TreeViewEventArgs e)
        {
            e.Node.Nodes.Clear();
            e.Node.Nodes.Add("");
        }
        private void LogTree_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (LogTree.SelectedNode.Level == 1)
                {
                    string file = LogTree.SelectedNode.Text;
                    string folder = LogTree.SelectedNode.Parent.Text;
                    Process.Start(Log.FolderPath + "\\" + folder + "\\" + file);
                }
            }
            catch
            {
            }
        }
        private void WriteTopLog(DateTime Time,string SubTitle,string Description)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { WriteTopLog(Time, SubTitle, Description); }));
                return;
            }
            SystemLogOnTop.Write(Time, SubTitle, Description);
        }

        //=====History Page=====
        private void HistoryQueryBtn_Click(object sender, EventArgs e)
        {
            List<string> conditionList = new List<string>();
            if (HistoryQryStart.Value.Date > HistoryQryEnd.Value.Date)
            {
                MsgBox.ShowMsg("時間範圍選取錯誤");
                return;
            }
            if (HistoryQryEnd.Value.AddDays(1).Date.Subtract(HistoryQryStart.Value.Date).TotalDays > 60)
            {
                MsgBox.ShowMsg("為避免資料量過大，選取時間範圍請在兩個月以內");
                return;
            }

            if (HistoryQryCID.Text != "")
                conditionList.Add("carrierid = '" + HistoryQryCID.Text + "'");
            if (HistoryQryLotID.Text != "")
                conditionList.Add("lotid = '" + HistoryQryLotID.Text + "'");
            if (HistoryQryCJID.Text != "")
                conditionList.Add("cjid = '" + HistoryQryCJID.Text + "'");
            conditionList.Add("((createtime BETWEEN '" + HistoryQryStart.Value.ToShortDateString() + "' AND '" + HistoryQryEnd.Value.AddDays(1).ToShortDateString() + "') OR (endtime BETWEEN '" + HistoryQryStart.Value.ToShortDateString() + "' AND '" + HistoryQryEnd.Value.AddDays(1).ToShortDateString() + "')) ");

            string condition = WT_Library.StringArrayCombine(conditionList.ToArray(), " and ");

            condition += " order by createtime desc";
            DataTable historydata = MySQL.Read2DArray_Data("*", "pool_foupinfo_history", condition);
            if (historydata == null || historydata.Rows.Count == 0)
            {
                MsgBox.ShowMsg("查無資料");
                HistoryBoatInfo.DataSource = null;
                return;
            }
            HistoryBoatInfo.DataSource = historydata;

            for (int i = 0; i < HistoryBoatInfo.Columns.Count; i++)
                HistoryBoatInfo.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }
        private void HistoryBoatInfo_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            e.CellStyle.Font = new Font("微軟正黑體", 12);
        }

        //=====Setting Page=====
        private void BtRemote_Click(object sender, EventArgs e)
        {                  
            DialogResult result = MsgBox.ShowYesNo("警告：請確認是否切換Remote Mode?");
            if (result == DialogResult.No)
                return;   
            SA.StateChangeToRemote();
            Log.WriteOperationLog("Press SECS remote button");
        }
        private void BtLocal_Click(object sender, EventArgs e)
        {
            DialogResult result = MsgBox.ShowYesNo("警告：請確認是否切換Local Mode?");
            if (result == DialogResult.No)
                return;            
            SA.StateChangeToLocal();
            Log.WriteOperationLog("Press SECS Local button");
        }
        private void BtReconnect_Click(object sender, EventArgs e)
        {
            switch (ConnectSelect.SelectedIndex)
            {
                case 0:
                    SA.Socket_Connect();
                    break;
                case 1:
                    foupCartStation.SocketConnect();
                    break;
                case 2:
                    zipStoker.SocketConnect();
                    break;
                case 3:
                    robotControl1.SocketConnect();
                    break;
                case 4:
                    for (int i = 0; i < Enum.GetNames(typeof(AoiUnitLocate)).Count() - 1; i++)
                        aoiControl1.CamConnect((AoiUnitLocate)i);
                    aoiControl1.RefreshCameraListTable();
                    break;
                case 5:
                    aoiDepthCamera1.SocketConnect();
                    break;
            }
            Log.WriteOperationLog("Press Connect:" + ConnectSelect.Text);
        }
        private void BtDisconnect_Click(object sender, EventArgs e)
        {
            switch (ConnectSelect.SelectedIndex)
            {
                case 0:
                    SA.Socket_DisConnect();
                    break;
                case 1:
                    foupCartStation.SocketDisconnect();
                    break;
                case 2:
                    zipStoker.SocketDisconnect();
                    break;
                case 3:
                    robotControl1.SocketDisconnect();
                    break;
                case 4:
                    for (int i = 0; i < Enum.GetNames(typeof(AoiUnitLocate)).Count() - 1; i++)
                        aoiControl1.CamDisconnect((AoiUnitLocate)i);
                    break;
                case 5:
                    aoiDepthCamera1.SocketDisconnect();
                    break;
            }
            Log.WriteOperationLog("Press Disconnect:" + ConnectSelect.Text);
        }

        //=====About Page=====
        private void AboutUIManual_Click(object sender, EventArgs e)
        {
            try
            {
                string UIManual = XML.Read("Setting/Form1/EFEM_UI_Manual","D:\\");
                Process.Start(UIManual);
            }
            catch
            {
                MsgBox.ShowMsg("找不到說明檔案");
            }
        }
        private void AboutToolManual_Click(object sender, EventArgs e)
        {
            try
            {
                string ToolManual = XML.Read("Setting/Form1/OVEN_Manual","D:\\");
                Process.Start(ToolManual);
            }
            catch
            {
                MsgBox.ShowMsg("找不到說明檔案");
            }
        }
        private void AboutEFEMManual_Click(object sender, EventArgs e)
        {
            try
            {
                string EFEMManual = XML.Read("Setting/Form1/EFEM_Manual","D:\\");
                Process.Start(EFEMManual);
            }
            catch
            {
                MsgBox.ShowMsg("找不到說明檔案");
            }
        }

        //=====Other panel event=====
        private void ALM_Page_VisibleChanged(object sender, EventArgs e)
        {
            if (!ALM_Page.Visible)
            {
                //MLPa.SetBuzzer(false);
                //MLPa.SetRed(false);
                //MLPa.SetGreen(true);              
            }
        }
        private void ALM_Page_Clear_Click(object sender, EventArgs e)
        {
            string[] ALID_List = ALM_Page.ClearAlarmClick();
            for (int i = 0; i < ALID_List.Length; i++)
            {
                try
                {
                    MySQL.Set_data("Acknowledged", "Alarm_history", "ALID = '" + ALID_List[i] + "'", "1");
                }
                catch
                {
                }
            }
            Log.WriteOperationLog("press clear alarm");
        }
        private void ALM_Page_BuzzerOFF_Click(object sender, EventArgs e)
        {
            //MLPa.SetBuzzer(false);
        }

        private void CoreActionControl(CoreActionItem Item)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { CoreActionControl(Item); }));
                return;
            }

            switch (Item)
            {
                case CoreActionItem.LotInfoChange:
                    RefreshLotInfo();
                    break;
            }
        }
        private void RobotActionControl(RobotControl.RobotActionItem Action, string Info)
        { 
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { RobotActionControl(Action, Info); }));
                return;
            }
            switch (Action)
            {
                case RobotControl.RobotActionItem.HeartBeat:
                    string[] CurrentPose = Info.Split('(', '_', ')');
                    CurrentPose = CurrentPose.Where(a => !string.IsNullOrEmpty(a)).ToArray();
                    TB_CurrentX.Text = Math.Round(Convert.ToDouble(CurrentPose[0]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_CurrentY.Text = Math.Round(Convert.ToDouble(CurrentPose[1]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_CurrentZ.Text = Math.Round(Convert.ToDouble(CurrentPose[2]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_CurrentRx.Text = Math.Round(Convert.ToDouble(CurrentPose[3]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_CurrentRy.Text = Math.Round(Convert.ToDouble(CurrentPose[4]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_CurrentRz.Text = Math.Round(Convert.ToDouble(CurrentPose[5]), 3, MidpointRounding.AwayFromZero).ToString();
                    char[] Status = robotControl1.UpdateRobotSensorStatus();
                    for (int i = 0; i < RobotSensorStatus.Length; i++)
                    {
                        if (Status[i] == '0' || Status[i] == '1')
                            RobotSensorStatus[i].Image = (Status[i] == '1') ? AML.Properties.Resources.Green_On : AML.Properties.Resources.Green_Off;
                        else
                            RobotSensorStatus[i].Image = AML.Properties.Resources.Yellow_On;
                    }
                    btnRunMotion.Text = (robotControl1.RunMotionFlag) ? "StopMotion" : "RunMotion";
                    break;
                case RobotControl.RobotActionItem.PoseData:
                    string[] PoseData = Info.Split('(', '_', ')');
                    PoseData = PoseData.Where(a => !string.IsNullOrEmpty(a)).ToArray();
                    TB_PoseX.Text = Math.Round(Convert.ToDouble(PoseData[0]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_PoseY.Text = Math.Round(Convert.ToDouble(PoseData[1]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_PoseZ.Text = Math.Round(Convert.ToDouble(PoseData[2]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_PoseRx.Text = Math.Round(Convert.ToDouble(PoseData[3]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_PoseRy.Text = Math.Round(Convert.ToDouble(PoseData[4]), 3, MidpointRounding.AwayFromZero).ToString();
                    TB_PoseRz.Text = Math.Round(Convert.ToDouble(PoseData[5]), 3, MidpointRounding.AwayFromZero).ToString();
                    break;
            }
        }
        private void ZipSTKActionControl(ZipStoker.ToolActionItem Action, string Info)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { ZipSTKActionControl(Action, Info ); }));
                return;
            }
            switch (Action)
            {
                //case ZipStoker.ToolActionItem.EmergncyStop:
                //    //RL_RecipeList.Items.Clear();
                //    //for (int i = 0; i < Tool.RecipeList.Count; i++)
                //    //{
                //    //    RL_RecipeList.Items.Add(Tool.RecipeList[i]);
                //    //}
                //    break;
            }
        }
        private void SECSStateControl(SECSAgent.SECSState State)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { SECSStateControl(State); }));
                return;
            }
            if (State == SECSAgent.SECSState.OnlineRemote)
            {
                BtMonitor_Click(new object(), new EventArgs());
                //OpGroupButtonHide(false);
                OpGroupButtonEnable(false);
                TroubleShootingButtonHide();
                TroubleShootingPannelHide();
            }
            else
                BtOperation.Enabled = true;
        }
        private void AoiActionControl(AoiControl.CameraActionItem Action, Bitmap Image)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate() { AoiActionControl(Action, Image); }));
                return;
            }
            switch (Action)
            {
                case AoiControl.CameraActionItem.Continuous:
                case AoiControl.CameraActionItem.ImageGrabbed:
                    if (OpTab.SelectedIndex == 1)
                        picCameraView.Image = Image;
                    if (Action == AoiControl.CameraActionItem.ImageGrabbed)
                        UpdateCameraButton(true, true, false);
                    break;
            }
        }
        private void UI_FormClosed(object sender, FormClosedEventArgs e)
        {
            Timer1.Stop();
            Core.CloseSeq();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //DialogResult ContinueRunResult = MsgBox.ShowYesNo("確定執行CameraTest?");
            //if (ContinueRunResult == DialogResult.No)
            //    return;

            //Log.WriteOperationLog("執行CameraTest");

            //if (!Core.BG_CameraTest.IsBusy)
            //    Core.BG_CameraTest.RunWorkerAsync("CameraTest");

            //BtMonitor.PerformClick();

            int port = 2;
            Thread Test = new Thread(() =>
            {
                double[] CartOffset;
                double[] NewGraspPose;
                if (!aoiControl1.GetCartOffsetFromCartImage(port, out CartOffset))
                {
                    Log.WriteSystemLog("Test", "GetCartOffsetFromCartImage Fail ~~~");
                    return;
                
                }
                //string PutPose = GetSqlRobotPoseSV(PutStage, PutIndex);
                string PutPose = Core.Robot.GetSqlRobotPoseSV(RobotControl.RobotStageType.Port2,2);
                double[] BaseGetPose = PutPose.Split(',').Select(Double.Parse).ToArray();
                if (!Core.AOI.GetNewGraspPoseFromCartImage(2, BaseGetPose, out BaseGetPose))
                {
                    Log.WriteSystemLog("Test", "GetNewGraspPoseFromCartImage Fail ~~~");
                    return;
                
                }
                //Teach BasePose: [11.10,774.43,85.42,-179.5,0,90.53]
                //Halcon NewPose: [-3.55703, 2554.32, 85.42, -179.5, 0, 89.183]

                //string[] RobotPose = "522.38,775.32,85.52,-179.5,0,90.53".Split('(', ',', ')');
                //RobotPose = RobotPose.Where(a => !string.IsNullOrEmpty(a)).ToArray();
                //double[] BaseRobotPose = RobotPose.Select(Double.Parse).ToArray();
                //if (!aoiControl1.GetNewGraspPoseFromCartOffset(port, BaseRobotPose, CartOffset, out NewGraspPose))
                //{
                //    Log.WriteSystemLog("Test", "GetNewGraspPoseFromCartImage Fail ~~~");
                //    return;
                //}
                //Log.WriteSystemLog("Test", "BaseGraspPose:\t" + string.Join(",", RobotPose));
                //Log.WriteSystemLog("Test", "NewGraspPose:\t" + string.Join(",", NewGraspPose));
            });
            Test.Start();
        }

        



    }
}