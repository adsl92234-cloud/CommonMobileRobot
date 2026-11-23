using AML;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AML
{
    public partial class UI : Form
    {
        private string currentUser = "Guest";
        private string currentAccess = "Guest";
        //=====Other Form=====
        private AlarmPage ALM_Page = new AlarmPage();       

        private WT_MsgBox MsgBox = new WT_MsgBox();
        private AML_LogPage OperationLog = new AML_LogPage();
        //=====Setting=====
        private int Idle_time = 900;
        private int UserLevel = 0;


        //===== 變數 =====
        private string AML_Version = "V1.0.20261120.22"; // 版本號

        public UI()
        {
            InitializeComponent();
        }

        // ============================
        // Form Load — 啟用初始化 + MQTT 連線
        // ============================
        private void MobileRobotUI_Load(object sender, EventArgs e)
        {
            //MsgBox.Owner = this; 
            //if (Check_ExeOpen())
            //{
            //    MessageBox.Show("AML UI已開啟，請確認右下角Icon");
            //    Application.Exit();
            //    return;
            //}
            Initial_config();

            HidePanelTab();
            SystemPanel.SelectTab("tabMain");
            Optab.SelectTab("PageMon");
            BtChange("Monitor");
            LoadDemoData();

            Core.Alarm += AlarmControl;
            mrControl1.Alarm += AlarmControl;
            

            string LogFolder = XML.Read("Setting/Form1/Logfolder", "C:\\AML");
            int LogCountLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogFolderLimit", "30"));
            Log.Initial(false, true, LogFolder, LogCountLimit, LogFolderLimit);
            Log.OutputSystemLog += new AML_LogTab.SystemLogEvent(WriteTopLog);
            OperationLog.Initial("Operation", false, true, LogFolder, LogCountLimit, LogFolderLimit);
            //mrControl1.Log.Initial("MRControl", false, true, LogFolder, LogCountLimit, LogFolderLimit);
            //agvMapControl1.Log.Initial("AVGMap", false, true, LogFolder, LogCountLimit, LogFolderLimit);
            Log.Add(OperationLog);
            Log.Add(mrControl1.Log);
            Log.Add(agvMapControl1.Log);
            Log.Add(mrControl1.urRobot1.Log);
            // ✅ 啟用 Core 初始化（加上保護）
            try
            {
                Core.Initial(Log, agvMapControl1, mrControl1);
                Log.WriteSystemLog("System", "CoreControl initialized.");
            }
            catch (Exception ex)
            {
                WriteLog("ERROR", $"CoreControl init failed (non-fatal): {ex.Message}");
            }
            ALM_Page.VisibleChanged += new EventHandler(ALM_Page_VisibleChanged);
            ALM_Page.ClearAlarmBtn.Click += new EventHandler(ALM_Page_Clear_Click);

            Timer1.Interval = 1000;
            Timer1.Start();
            VersionLabel.Text = AML_Version;

            Log.WriteSystemLog("System", "=================================================");
            Log.WriteSystemLog("System", "Mobile Robot UI Loaded.(" + VersionLabel.Text + ")");
            AutoLogIn(sender, e);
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
        private void InitMrmpSimMenu()
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("模擬 ACQUIRE_DEPOSIT (A取→B放)", null, (s, e) => MessageBox.Show(Core.SimulateMission(1)));
            menu.Items.Add("模擬 TRANSFER_SWAP (A→B, B→C)", null, (s, e) => MessageBox.Show(Core.SimulateMission(2)));
            lblControlMode.ContextMenuStrip = menu;
        }

        private void Initial_config()
        {
            InitMrmpSimMenu();
            string dbHost = XML.Read("Setting/Form1/DB_IP", "127.0.0.1");
            string dbUser = XML.Read("Setting/Form1/DB_User", "root");
            string dbPass = XML.Read("Setting/Form1/DB_Password", "admin");
            string dbName = XML.Read("Setting/Form1/DB_Name", "amldb");
            MySQL.Initial(dbHost, dbUser, dbPass, dbName, Log.SystemPage);
            SyncAlarmTable();
            try { MrmpDb.EnsureTables(); }
            catch (Exception ex) { WriteLog("ERROR", "MrmpDb.EnsureTables fail: " + ex.Message); }

            string AMLSoftRev = VersionLabel.Text;
            string AMLMdln = "AML_Auto";
            MySQL.SetSV("8000001", "SealingCartStation");
            MySQL.SetSV("8000002", AMLMdln);

            Idle_time = Convert.ToInt32(XML.Read("Setting/Form1/LogOutIdleLimit", "900"));

            HistorylogEnd.Value = DateTime.Now;
            HistorylogStart.Value = DateTime.Now.AddDays(-7);
        }

        //=====同步 AlarmTable 至 SQL (僅補不存在的 ALID，不覆蓋)=====
        private void SyncAlarmTable()
        {
            try
            {
                foreach (var kv in AlarmTable.All)
                {
                    string id = kv.Key.ToString();
                    if (MySQL.Read_data("ALTX", "am", "alid = " + id) == null)
                        MySQL.Insert_Alarm(id, kv.Value);
                }
            }
            catch (Exception ex)
            {
                WriteLog("ERROR", "SyncAlarmTable fail: " + ex.Message);
            }
        }

        //=====發Alarm=====
        private void AlarmControl(string ALID, string Alarm_description)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate () { AlarmControl(ALID, Alarm_description); }));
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
                this.Invoke(new MethodInvoker(delegate () { ALM_Page.CallAlarm(Time, ALID, ALTX); }));
                //SA.SendSecsAlarm(ALID);
                MySQL.Insert_Alarm_history(ALID, ALTX);
            }
            catch { }
            ;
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
            catch (Exception ex)
            {
                WriteLog("ERROR", $"Open log file failed: {ex.Message}");
            }
        }
        private void WriteTopLog(DateTime Time, string SubTitle, string Description)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate () { WriteTopLog(Time, SubTitle, Description); }));
                return;
            }
            SystemLogOnTop.Write(Time, SubTitle, Description);
        }
        // ============================
        // 隱藏 TabControl 頁籤
        // ============================
        private void HidePanelTab()
        {
            SystemPanel.Appearance = TabAppearance.FlatButtons;
            SystemPanel.ItemSize = new Size(0, 1);
            SystemPanel.SizeMode = TabSizeMode.Fixed;

            Optab.Appearance = TabAppearance.FlatButtons;
            Optab.ItemSize = new Size(0, 1);
            Optab.SizeMode = TabSizeMode.Fixed;

            LGAccessTab.Appearance = TabAppearance.FlatButtons;
            LGAccessTab.ItemSize = new Size(0, 1);
            LGAccessTab.SizeMode = TabSizeMode.Fixed;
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

        // ============================
        // 時鐘 Timer
        // ============================
        private void Timer1_Tick(object sender, EventArgs e)
        {
            ShowTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            UpdateMrmpStatus();
        }

        // ============================
        // MRMP 狀態顯示
        // ============================
        private void UpdateMrmpStatus()
        {
            try
            {
                var mrmp = Core.Mrmp;
                if (mrmp == null || !mrmp.Enabled)
                {
                    lblConnectionStatus.Text = "MRMP: 未啟用";
                    lblConnectionStatus.ForeColor = Color.Gray;
                }
                else if (mrmp.IsConnected)
                {
                    lblConnectionStatus.Text = "● MRMP Connected";
                    lblConnectionStatus.ForeColor = Color.ForestGreen;
                }
                else
                {
                    lblConnectionStatus.Text = "● MRMP Disconnected";
                    lblConnectionStatus.ForeColor = Color.Red;
                }

                string mid = Core.CurrentMissionId;
                lblControlMode.Text = string.IsNullOrEmpty(mid)
                    ? "Mission: 閒置"
                    : "Mission: " + mid + "\r\n" + Core.CurrentStepText;
            }
            catch { }
        }

        // ============================
        // 右側導航按鈕 - 顏色切換
        // ============================
        private void BtChange(string selected)
        {
            Color defaultColor = SystemColors.Control;
            Color activeColor = Color.FromArgb(192, 255, 255);

            BtMonitor.BackColor = defaultColor;
            BtOperation.BackColor = defaultColor;
            BtRefreshSEQ.BackColor = defaultColor;
            BtHistory.BackColor = defaultColor;
            BtSetting.BackColor = defaultColor;
            BtLogin.BackColor = defaultColor;
            BtAbout.BackColor = defaultColor;

            switch (selected)
            {
                case "Monitor": BtMonitor.BackColor = activeColor; break;
                case "Operation": BtOperation.BackColor = activeColor; break;
                case "Log": BtRefreshSEQ.BackColor = activeColor; break;
                case "History": BtHistory.BackColor = activeColor; break;
                case "Setting": BtSetting.BackColor = activeColor; break;
                case "Login": BtLogin.BackColor = activeColor; break;
                case "About": BtAbout.BackColor = activeColor; break;
            }
        }

        // ============================
        // 右側導航按鈕 - 事件
        // ============================
        private void BtMonitor_Click(object sender, EventArgs e)
        {
            BtChange("Monitor");
            SystemPanel.SelectTab("tabMain");
            Optab.SelectTab("PageMon");
            WriteLog("UI", "Switched to Monitor page.");
        }

        private void BtOperation_Click(object sender, EventArgs e)
        {
            BtChange("Operation");
            SystemPanel.SelectTab("tabMain");
            Optab.SelectTab("PageOp");
            WriteLog("UI", "Switched to Operation page.");
        }

        private void BtLog_Click(object sender, EventArgs e)
        {
            BtChange("Log");
            SystemPanel.SelectTab("tabLog");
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
                Log.WriteOperationLog("Close program");
                //LGLogOutBtn_Click(sender, e);
                Log.WriteSystemLog("System", "AML UI Program Close!");
                Timer1.Stop();

                // 1. 先斷線：此時表單仍存活
                mrControl1.urRobot1.Shutdown();
                Core.CloseSeq();

                // 2. 切斷背景執行緒回呼 UI 的路徑，遲到的事件只寫檔、不進 UI
                Log.OutputSystemLog -= WriteTopLog;
                Core.Alarm -= AlarmControl;
                mrControl1.Alarm -= AlarmControl;

                Application.Exit();
            }
        }

        // ============================
        // Login
        // ============================
        private void AutoLogIn(object sender, EventArgs e)
        {
            LGAccount.Text = "aml";
            LGPassword.Text = "00000000";
            LGLoginBtn_Click(sender, e);
        }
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
            //LGUserAccount.Text = LGAccount.Text;
            Log.UserName = LGAccount.Text;
            LGAccount.Text = "";
            LGPassword.Text = "";
            LGLoginMessage.Text = "";

            //LGUserLastLogin.Text = DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToLongTimeString();
            UserLevel = Convert.ToInt32(account_info.Rows[0][2]);
            UserLevelManage();
        }
        private void UserLevelManage()
        {
            if (UserLevel == 0)
            {
                ALM_Page.ClearAlarmEnable(false);

                BtOperation.Enabled = false;
                BtExit.Enabled = true;
                BtSetting.Enabled = false;



                LGAccessTab.SelectedIndex = 0;
            }
            if (UserLevel >= 1)
            {
                BtOperation.Enabled = true;
            }
            if (UserLevel >= 2)
            {
                ALM_Page.ClearAlarmEnable(true);

                BtExit.Enabled = true;
                BtSetting.Enabled = true;
            }
            if (UserLevel >= 3)
            {

            }
            //switch (UserLevel)
            //{
            //    case 3:
            //        LGUserAccess.Text = "3-Administrator";
            //        Log.WriteSystemLog("System", "系統管理員登入<" + LGUserAccount.Text + ">");
            //        break;
            //    case 2:
            //        LGUserAccess.Text = "2-Engineer";
            //        Log.WriteSystemLog("System", "工程師登入<" + LGUserAccount.Text + ">");
            //        break;
            //    case 1:
            //        LGUserAccess.Text = "1-Operator";
            //        Log.WriteSystemLog("System", "操作人員登入<" + LGUserAccount.Text + ">");
            //        break;
            //    default:
            //        Log.WriteSystemLog("System", "切換為來賓模式");
            //        break;
            //}
            //MySQL.Set_data("sv_value", "sv", "sv_id = 8000101", "'" + LGUserAccount.Text + "'");       // User Account
            MySQL.Set_data("sv_value", "sv", "sv_id = 8000102", "'" + UserLevel.ToString() + "'");       // User level
        }
        private void LGPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LGLoginBtn_Click(null, null);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // ============================
        // Operation 頁面 - 周圍按鈕
        // ============================
        private void btnMRDetail_Click(object sender, EventArgs e)
        {
            Optab.SelectTab("PageRobotDetail");
            WriteLog("UI", "Navigated to Robot Detail page.");
        }

        private void btnRBBackToOp_Click(object sender, EventArgs e)
        {
            Optab.SelectTab("PageOp");
        }

        private void btnNavigation_Click(object sender, EventArgs e)
        {
            if (Core.BG_AutoRun.IsBusy)
            {
                Log.WriteSystemLog("Operation", "AutoRun stop requested.");
                Core.Interrupt();
                return;
            }
            Log.WriteSystemLog("Operation", "AutoRun (random route) started.");
            //Core.BG_AutoRun.RunWorkerAsync("test");
            Core.BG_CycleRun.RunWorkerAsync("test");
            Optab.SelectTab("PageDispatchDetail");
        }

        private void btnStep1EnterAisle_Click(object sender, EventArgs e) { RunCycleStep(1, "原點→WP_6 進窄巷"); }
        private void btnStep2UrGet_Click(object sender, EventArgs e) { RunCycleStep(2, "Robot Get"); }
        private void btnStep3UrPut_Click(object sender, EventArgs e) { RunCycleStep(3, "Robot Put"); }
        private void btnStep4ExitAisle_Click(object sender, EventArgs e) { RunCycleStep(4, "窄巷退回 WP_6"); }
        private void btnStep5Random_Click(object sender, EventArgs e) { RunCycleStep(5, "WP_6→隨機站點"); }

        private void RunCycleStep(int step, string name)
        {
            Log.WriteSystemLog("Operation", $"CycleRun Step {step} ({name}) requested.");
            if (!Core.RunCycleStep(step))
            {
                MessageBox.Show("流程執行中，請待完成或先 Interrupt。", "CycleRun", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Optab.SelectTab("PageDispatchDetail");
        }

        private void btnInterrupt_Click(object sender, EventArgs e)
        {
            Log.WriteSystemLog("Operation", "Interrupt requested (BreakFlag = true).");
            Core.Interrupt();
        }

        private void btnCharging_Click(object sender, EventArgs e)
        {
            Log.WriteSystemLog("Operation", "Charging command sent - Go to charging station.");
            MessageBox.Show("Robot is heading to charging station.", "Charging",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDispatch_Click(object sender, EventArgs e)
        {
            Optab.SelectTab("PageDispatchDetail");
            Log.WriteSystemLog("Operation", "Dispatch management opened.");
        }

        // ============================
        // Cycle Run 按鈕 — 注入 Core
        // ============================
        private void btnCycle_Click(object sender, EventArgs e)
        {
            // ✅ 前置檢查
            if (Core == null)
            {
                MessageBox.Show("CoreControl 尚未初始化！", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ✅ 檢查 MQTT 連線狀態（警告但不阻擋）
            if (!mrControl1.IsConnected)
            {
                var result = MessageBox.Show(
                    "MQTT 尚未連線到 Broker！\n\n" +
                    "路線規劃(Plan)仍可使用，但執行(Start)會無法發送指令。\n\n" +
                    "是否仍要開啟？",
                    "MQTT 未連線",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;
            }
            WriteLog("Operation", "Cycle management opened.");
        }

        private void btnEmergencyStop_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("⚠ Are you sure to EMERGENCY STOP the robot?",
                "E-STOP", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                lblStatusValue.Text = "E-STOP";
                lblStatusValue.ForeColor = Color.Red;
                lblSpeedValue.Text = "0.0 m/s";
                WriteLog("ALARM", "🛑 Emergency Stop activated!");
            }
        }

        private void btnManualMove_Click(object sender, EventArgs e)
        {
            WriteLog("Operation", "Manual Move mode entered.");
            MessageBox.Show("Manual Move - 可在此用方向鍵控制 Robot 移動", "Manual Move",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPayloadControl_Click(object sender, EventArgs e)
        {
            WriteLog("Operation", "Payload control opened.");
            MessageBox.Show("Payload Control - 載具升降/夾取控制", "Payload",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDiagnostics_Click(object sender, EventArgs e)
        {
            WriteLog("Operation", "Diagnostics opened.");
            MessageBox.Show("Diagnostics - 機器人自我診斷", "Diagnostics",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        // ============================
        // Setting 頁面 - 連線
        // ============================


        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            lblConnectionStatus.Text = "● Disconnected";
            lblConnectionStatus.ForeColor = Color.Red;
            WriteLog("Connection", "Disconnected from Robot.");
        }

        // ============================
        // 通用 Log 寫入
        // ============================
        private void WriteLog(string source, string message)
        {
            if (SystemLogOnTop.InvokeRequired)
            {
                SystemLogOnTop.Invoke(new Action(() => WriteLog(source, message)));
                return;
            }

            string logLine = $"[{DateTime.Now:HH:mm:ss}] [{source}] {message}\n";
            if (source == "Operation")
                OperationLog.Write("Operation", message);
            SystemLogOnTop.AppendText(logLine);
            SystemLogOnTop.ScrollToCaret();

            // 限制行數
            if (SystemLogOnTop.Lines.Length > 200)
            {
                SystemLogOnTop.Clear();
            }
        }

        // ============================
        // 載入示範資料
        // ============================
        private void LoadDemoData()
        {
            // Dispatch List 示範
            dgvDispatchList.Rows.Add("TASK-001", "Station A", "Station B", "High", "In Progress");
            dgvDispatchList.Rows.Add("TASK-002", "Station B", "Station C", "Medium", "Pending");
            dgvDispatchList.Rows.Add("TASK-003", "Station C", "Charging", "Low", "Queued");

            // Planned Route 示範
            lstPlannedRoute.Items.Add("1. Current Position → Corridor A");
            lstPlannedRoute.Items.Add("2. Corridor A → Intersection 3");
            lstPlannedRoute.Items.Add("3. Intersection 3 → Corridor B");
            lstPlannedRoute.Items.Add("4. Corridor B → Station B (Destination)");
            lstPlannedRoute.Items.Add("───────────────────────────");
            lstPlannedRoute.Items.Add($"Estimated Distance: 45.2 m");
            lstPlannedRoute.Items.Add($"Estimated Time: 2 min 15 sec");
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
