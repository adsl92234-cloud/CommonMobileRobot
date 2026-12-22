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
        private bool mrStationTableReady;
        private bool stationPromptPending;
        private bool stationPromptScheduled;
        private bool connectionActionRunning;

        private enum ConnectionTarget
        {
            MrVda,
            UrTool,
            UrDashboard,
            Mrmp
        }

        private sealed class ConnectionChoice
        {
            public ConnectionTarget Target { get; private set; }
            public string Name { get; private set; }

            public ConnectionChoice(ConnectionTarget target, string name)
            {
                Target = target;
                Name = name;
            }

            public override string ToString()
            {
                return Name;
            }
        }
        //=====Setting=====
        private int Idle_time = 900;
        private int UserLevel = 0;


        //===== 變數 =====
        private string AML_Version = "V1.0.20261221.23"; // 版本號

        public UI()
        {
            InitializeComponent();
        }

        // ============================
        // Form Load — 啟用初始化 + MQTT 連線
        // ============================
        private void MobileRobotUI_Load(object sender, EventArgs e)
        {
            MsgBox.Owner = this;
            ALM_Page.Owner = this;
            if (Check_ExeOpen())
            {
                MessageBox.Show("AML UI已開啟，請確認右下角Icon");
                Application.Exit();
                return;
            }
            Initial_config();

            HidePanelTab();
            SystemPanel.SelectTab("tabMain");
            Optab.SelectTab("PageMon");
            BtChange("Monitor");

            Core.Alarm += AlarmControl;
            mrControl1.Alarm += AlarmControl;

            TimeSplit.Panel2.Resize += (s, ev) => ResizeConnectionIndicators();
            ResizeConnectionIndicators();


            string LogFolder = XML.Read("Setting/Form1/Logfolder", "C:\\AML");
            int LogCountLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogFolderLimit", "30"));
            Log.Initial(false, true, LogFolder, LogCountLimit, LogFolderLimit);
            Log.OutputSystemLog += new AML_LogTab.SystemLogEvent(WriteTopLog);
            //OperationLog.Initial("Operation", false, true, LogFolder, LogCountLimit, LogFolderLimit);
            InitialMonitorPage();
            Core.Initial(Log, agvMapControl1, mrControl1);
            InitializeConnectionManagement();
            Log.Add(mrControl1.Log);
            Log.Add(agvMapControl1.Log);
            Log.Add(mrControl1.urRobot1.Log);
            Log.Add(mrControl1.E84Cantops.Log);
            Log.Add(mrControl1.E84Cantops.AdamLog);
            Log.Add(ALM_Page.Log);
            InitialOperationPage();
            InitializeCyclePage();

            ALM_Page.VisibleChanged += new EventHandler(ALM_Page_VisibleChanged);
            ALM_Page.ClearAlarmBtn.Click += new EventHandler(ALM_Page_Clear_Click);

            Timer1.Interval = 1000;
            Timer1.Start();
            VersionLabel.Text = AML_Version;

            Log.WriteSystemLog("System", "=================================================");
            Log.WriteSystemLog("System", "操作介面已啟動（" + VersionLabel.Text + "）");
            AutoLogIn(sender, e);
            stationPromptPending = true;
            ScheduleStationPrompt();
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
        private void InitializeCyclePage()
        {
            btnCycleStart.Click += (s, e) =>
            {
                if (!Core.TriggerCycleRun()) MessageBox.Show("其他流程正在執行，無法啟動 Cycle。", "Cycle", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            btnCycleStop.Click += (s, e) =>
            {
                if (Core.BG_CycleRun.IsBusy) Core.Interrupt();
            };
            btnCycleBack.Click += (s, e) => Optab.SelectTab("PageOp");
            btnCycleUp.Click += (s, e) => MoveCheckedListItem(clbCycleStations, -1);
            btnCycleDown.Click += (s, e) => MoveCheckedListItem(clbCycleStations, 1);
            btnCycleApply.Click += (s, e) =>
            {
                var ids = GetCheckedCycleStationIds();
                if (ids.Count == 0) { MessageBox.Show("請至少勾選一個站點。", "Cycle", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                try
                {
                    Core.SetCycleStationIds(ids);
                    WriteLog("Operation", "Cycle 站點已套用（本次）：" + string.Join(" → ", ids));
                    MessageBox.Show("已套用本次執行，重新開始 Cycle 後生效。", "Cycle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Cycle", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            btnCycleSave.Click += (s, e) =>
            {
                var ids = GetCheckedCycleStationIds();
                if (ids.Count == 0) { MessageBox.Show("請至少勾選一個站點。", "Cycle", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                try
                {
                    Core.SaveCycleStationIdsAsDefault(ids);
                    WriteLog("Operation", "Cycle 站點已存為預設：" + string.Join(" → ", ids));
                    MessageBox.Show("已寫入 Setting.xml，下次啟動沿用此設定。", "Cycle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Cycle", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
        }

            /// <summary>依目前 Core.GetAvailableStations() + Core.CycleStationIds 重新整理勾選清單，供開啟 Cycle 頁面時呼叫</summary>
        private void RefreshCycleStationList()
        {
            if (clbCycleStations == null || Core == null) return;
            var stations = Core.GetAvailableStations() ?? new List<MrStation>();
            var selected = Core.CycleStationIds ?? new List<string>();
            clbCycleStations.Items.Clear();
            // 已選取站點依目前執行順序排前面，其餘站點照 station_id 排序接在後面
            var ordered = selected
                .Select(id => stations.FirstOrDefault(st => string.Equals(st.StationId, id, StringComparison.OrdinalIgnoreCase)))
                .Where(st => st != null)
                .Concat(stations.Where(st => !selected.Any(id => string.Equals(id, st.StationId, StringComparison.OrdinalIgnoreCase))));
            foreach (var st in ordered)
            {
                string label = st.StationId + (string.IsNullOrEmpty(st.Name) ? "" : $"（{st.Name}）") + (st.Enable ? "" : "［停用］");
                bool isSelected = selected.Any(id => string.Equals(id, st.StationId, StringComparison.OrdinalIgnoreCase));
                clbCycleStations.Items.Add(new CycleStationItem(st.StationId, label), isSelected);
            }
        }

        private List<string> GetCheckedCycleStationIds()
        {
            var result = new List<string>();
            foreach (var item in clbCycleStations.CheckedItems)
                if (item is CycleStationItem cs) result.Add(cs.StationId);
            return result;
        }

        private sealed class CycleStationItem
        {
            public string StationId;
            private readonly string _label;
            public CycleStationItem(string stationId, string label) { StationId = stationId; _label = label; }
            public override string ToString() { return _label; }
        }

        /// <summary>將 CheckedListBox 中被選取 (SelectedIndex) 的項目往上/下移動一格，並保留勾選狀態</summary>
        private static void MoveCheckedListItem(CheckedListBox list, int direction)
        {
            int index = list.SelectedIndex;
            int newIndex = index + direction;
            if (index < 0 || newIndex < 0 || newIndex >= list.Items.Count) return;
            object item = list.Items[index];
            bool wasChecked = list.GetItemChecked(index);
            list.Items.RemoveAt(index);
            list.Items.Insert(newIndex, item);
            list.SetItemChecked(newIndex, wasChecked);
            list.SelectedIndex = newIndex;
        }

        private void cmbConnection_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshConnectionManagement();
        }

        private void InitializeConnectionManagement()
        {
            cmbConnection.Items.Clear();
            cmbConnection.Items.Add(new ConnectionChoice(ConnectionTarget.MrVda, "MR / VDA5050 MQTT"));
            cmbConnection.Items.Add(new ConnectionChoice(ConnectionTarget.UrTool, "UR Motion (3001)"));
            if (mrControl1.UR.DashboardConfigured)
                cmbConnection.Items.Add(new ConnectionChoice(ConnectionTarget.UrDashboard, "UR System (29999)"));
            if (Core.Mrmp != null && Core.Mrmp.Enabled)
                cmbConnection.Items.Add(new ConnectionChoice(ConnectionTarget.Mrmp, "MRMP MQTT"));
            if (cmbConnection.Items.Count > 0)
                cmbConnection.SelectedIndex = 0;
            RefreshConnectionManagement();
        }

        private bool IsConnectionConnected(ConnectionTarget target)
        {
            switch (target)
            {
                case ConnectionTarget.MrVda:
                    return mrControl1.IsConnected;
                case ConnectionTarget.UrTool:
                    return mrControl1.UR.MotionConnect;
                case ConnectionTarget.UrDashboard:
                    return mrControl1.UR.SystemConnect;
                case ConnectionTarget.Mrmp:
                    return Core.Mrmp != null && Core.Mrmp.IsConnected;
                default:
                    return false;
            }
        }

        private bool IsConnectionChangeBlocked()
        {
            return Core.Busy || mrControl1.UR.Busy || mrControl1.IsMoving;
        }

        private void RefreshConnectionManagement()
        {
            ConnectionChoice choice = cmbConnection == null ? null : cmbConnection.SelectedItem as ConnectionChoice;
            bool connected = choice != null && IsConnectionConnected(choice.Target);
            bool blocked = Core == null || IsConnectionChangeBlocked() || connectionActionRunning;
            if (connectionGroup != null)
                connectionGroup.Text = choice == null ? "Connection" : "Connection - " + (connected ? "Connected" : "Disconnected");
            if (btnConnectionDisconnect != null)
                btnConnectionDisconnect.Enabled = choice != null && connected && !blocked;
            if (btnConnectionReconnect != null)
                btnConnectionReconnect.Enabled = choice != null && !blocked;
        }

        private bool TryGetConnectionChoice(out ConnectionChoice choice)
        {
            choice = cmbConnection.SelectedItem as ConnectionChoice;
            if (choice == null)
                return false;
            if (IsConnectionChangeBlocked())
            {
                MessageBox.Show(this, "流程執行中或機器人移動中，暫時無法變更連線。", "Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnConnectionDisconnect_Click(object sender, EventArgs e)
        {
            if (connectionActionRunning || !TryGetConnectionChoice(out ConnectionChoice choice))
                return;

            connectionActionRunning = true;
            RefreshConnectionManagement();
            try
            {
                switch (choice.Target)
                {
                    case ConnectionTarget.MrVda:
                        await mrControl1.DisconnectMqttAsync();
                        break;
                    case ConnectionTarget.UrTool:
                        mrControl1.UR.MotionSocketDisconnect();
                        break;
                    case ConnectionTarget.UrDashboard:
                        mrControl1.UR.SystemSocketDisconnect();
                        break;
                    case ConnectionTarget.Mrmp:
                        await Core.Mrmp.StopAsync();
                        break;
                }
                WriteLog("Connection", choice.Name + " disconnected.");
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Connection", choice.Name + " disconnect failed: " + ex.Message);
                MessageBox.Show(this, choice.Name + " 斷線失敗：" + ex.Message, "Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connectionActionRunning = false;
                RefreshConnectionManagement();
            }
        }

        private async void btnConnectionReconnect_Click(object sender, EventArgs e)
        {
            if (connectionActionRunning || !TryGetConnectionChoice(out ConnectionChoice choice))
                return;

            connectionActionRunning = true;
            RefreshConnectionManagement();
            try
            {
                bool connected;
                switch (choice.Target)
                {
                    case ConnectionTarget.MrVda:
                        connected = await mrControl1.ReconnectMqttAsync();
                        break;
                    case ConnectionTarget.UrTool:
                        connected = await mrControl1.UR.MotionSocketReconnectAsync();
                        break;
                    case ConnectionTarget.UrDashboard:
                        connected = await mrControl1.UR.SystemSocketReconnectAsync();
                        break;
                    case ConnectionTarget.Mrmp:
                        await Core.Mrmp.StopAsync();
                        await Task.Delay(500);
                        connected = await Core.Mrmp.StartAsync();
                        break;
                    default:
                        connected = false;
                        break;
                }
                if (!connected)
                    MessageBox.Show(this, choice.Name + " 重新連線失敗，請查看系統記錄與連線設定。", "Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    WriteLog("Connection", choice.Name + " reconnected.");
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Connection", choice.Name + " reconnect failed: " + ex.Message);
                MessageBox.Show(this, choice.Name + " 重新連線失敗：" + ex.Message, "Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connectionActionRunning = false;
                RefreshConnectionManagement();
            }
        }

        private void ScheduleStationPrompt()
        {
            if (!stationPromptPending || stationPromptScheduled || ALM_Page.Visible || IsDisposed || Disposing) return;

            stationPromptScheduled = true;
            BeginInvoke(new MethodInvoker(() =>
            {
                stationPromptScheduled = false;
                if (!stationPromptPending || ALM_Page.Visible || IsDisposed || Disposing) return;
                stationPromptPending = false;
                PromptForMissingStations();
            }));
        }

        private void PromptForMissingStations()
        {
            StationEditControl stationEdit = Core == null ? null : Core.StationEdit;
            if (!mrStationTableReady || !agvMapControl1.IsMapLoaded || stationEdit == null) return;

            IWin32Window messageOwner = this;
            int missing = stationEdit.PrepareMissingStations();
            if (missing < 0)
            {
                Log.WriteSystemLog("MRMP", "地圖站點比對失敗：" + stationEdit.LastError);
                MessageBox.Show(messageOwner, "無法比對地圖站點與 mr_station：" + stationEdit.LastError, "站點設定", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (missing == 0) return;

            Log.WriteSystemLog("MRMP", "地圖有 " + missing + " 個站點尚未建立於 mr_station");
            MessageBox.Show(messageOwner, "地圖中有 " + missing + " 個站點尚未建立於 mr_station。請補齊 E84 / UR 等資料並按「儲存」。", "缺少站點設定", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Control originalParent = stationEdit.Parent;
            if (originalParent != null) originalParent.Controls.Remove(stationEdit);
            try
            {
                using (var dialog = new StationEditDialog(stationEdit))
                {
                    dialog.FormClosing += (sender, e) =>
                    {
                        if (stationEdit.HasUnsavedChanges && MessageBox.Show(dialog, "尚有未儲存的站點設定，確定放棄？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                            e.Cancel = true;
                    };
                    dialog.ShowDialog(this);
                    dialog.Controls.Remove(stationEdit);
                }
            }
            finally
            {
                if (originalParent != null) originalParent.Controls.Add(stationEdit);
            }
        }

        private void Initial_config()
        {
            string dbHost = XML.Read("Setting/Form1/DB_IP", "127.0.0.1");
            string dbUser = XML.Read("Setting/Form1/DB_User", "root");
            string dbPass = XML.Read("Setting/Form1/DB_Password", "admin");
            string dbName = XML.Read("Setting/Form1/DB_Name", "amldb");
            MySQL.Initial(dbHost, dbUser, dbPass, dbName, Log.SystemPage);
            SyncAlarmTable();
            try
            {
                MrmpDb.EnsureTables();
                mrStationTableReady = true;
            }
            catch (Exception ex)
            {
                mrStationTableReady = false;
                WriteLog("ERROR", "MrmpDb.EnsureTables fail: " + ex.Message);
            }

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
                ScheduleStationPrompt();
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
            UpdateConnectionLabels();
            UpdateMrmpStatus();
            UpdateControlModeStatusImage();
            RefreshConnectionManagement();
            RefreshDispatchList();
            RefreshMonitorPage();
            RefreshOperationPage();
        }

        // ============================
        // Dispatch List (mr_mission) 顯示
        // ============================
        private volatile bool _dispatchRefreshing;

        private void RefreshDispatchList()
        {
            if (_dispatchRefreshing) return;
            _dispatchRefreshing = true;
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    var dt = MrmpDb.GetDispatchList();
                    if (dt == null || IsDisposed) return;
                    BeginInvoke(new MethodInvoker(() => FillDispatchList(dt)));
                }
                catch { }
                finally { _dispatchRefreshing = false; }
            });
        }

        private void FillDispatchList(DataTable dt)
        {
            while (dgvDispatchList.Rows.Count > dt.Rows.Count)
                dgvDispatchList.Rows.RemoveAt(dgvDispatchList.Rows.Count - 1);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var row = dt.Rows[i];
                string state = row["state"].ToString();
                string target = row["current_target"].ToString();
                string status = state == "Executing" && target.Length > 0 ? state + " → " + target : state;
                var cells = new object[]
                {
                    row["mission_id"].ToString(), row["from_station"].ToString(), row["to_station"].ToString(),
                    "Normal", status
                };
                if (i >= dgvDispatchList.Rows.Count) dgvDispatchList.Rows.Add(cells);
                else for (int c = 0; c < cells.Length; c++) dgvDispatchList.Rows[i].Cells[c].Value = cells[c];
            }
        }

        // ============================
        // 連線狀態顯示
        // ============================
        private void ResizeConnectionIndicators()
        {
            int panelWidth = TimeSplit.Panel2.Width;
            if (panelWidth <= 0) return;
            int w = panelWidth / 3;
            lblMrmpConnect.Width = w;
            lblMobileRobotConnect.Width = w;
            // 最後一個補足剩餘寬度，確保三個區塊完全填滿 Panel2
            lblRobotConnect.Width = panelWidth - (w * 2);
        }

        private void UpdateConnectionLabels()
        {
            bool mrmpConnected = Core.Mrmp != null && Core.Mrmp.Enabled && Core.Mrmp.IsConnected;
            bool mobileRobotConnected = mrControl1 != null && mrControl1.IsConnected && mrControl1.LastState != null;
            bool robotConnected = mrControl1 != null && mrControl1.UR != null && mrControl1.UR.Connect;

            UpdateConnectionLabel(lblMrmpConnect, "MRMP", mrmpConnected);
            UpdateConnectionLabel(lblMobileRobotConnect, "MobileRobot", mobileRobotConnected);
            UpdateConnectionLabel(lblRobotConnect, "Robot", robotConnected);
        }

        private static void UpdateConnectionLabel(Label label, string name, bool connected)
        {
            label.Text = name;
            label.BackColor = connected ? Color.LightGreen : Color.Red;
            label.ForeColor = connected ? Color.DarkGreen : Color.White;
        }

        private void UpdateControlModeStatusImage()
        {
            var mrmp = Core == null ? null : Core.Mrmp;
            bool mrmpConnected = mrmp != null && mrmp.Enabled && mrmp.IsConnected;

            string resourceName = !mrmpConnected
                ? "StatusStop"
                : (Core != null && Core.Busy ? "StatusRun" : "StatusIdle");

            if (string.Equals(lblControlModeStatus.Tag as string, resourceName, StringComparison.Ordinal))
                return;

            try
            {
                Image source = resourceName == "StatusStop"
                    ? CommonMobileRobot.Properties.Resources.StatusStop
                    : (resourceName == "StatusRun"
                        ? CommonMobileRobot.Properties.Resources.StatusRun
                        : CommonMobileRobot.Properties.Resources.StatusIdle);
                if (source == null)
                    throw new InvalidOperationException("找不到執行狀態圖片資源：" + resourceName);

                Image newImage = new Bitmap(source);
                Image previousImage = lblControlModeStatus.Image;
                lblControlModeStatus.Image = newImage;
                lblControlModeStatus.Tag = resourceName;
                if (previousImage != null) previousImage.Dispose();
            }
            catch (Exception ex)
            {
                lblControlModeStatus.Tag = resourceName;
                WriteLog("UI", "載入執行狀態圖片失敗：" + ex.Message);
            }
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
                Log.WriteSystemLog("System", "=================================================");
                Log.WriteSystemLog("System", "操作介面正在關閉（" + VersionLabel.Text + "）");
                Log.WriteOperationLog("Close program");
                //LGLogOutBtn_Click(sender, e);
                Timer1.Stop();

                // 1. 先斷線：此時表單仍存活
                mrControl1.urRobot1.Shutdown();
                Core.CloseSeq();

                // 2. 切斷背景執行緒回呼 UI 的路徑，遲到的事件只寫檔、不進 UI
                Log.OutputSystemLog -= WriteTopLog;
                mrControl1.Alarm -= AlarmControl;
                Core.Alarm -= AlarmControl;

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
                Log.WriteSystemLog("Operation", "已要求停止自動運轉");
                Core.Interrupt();
                return;
            }
            Log.WriteSystemLog("Operation", "已要求啟動自動運轉");
            Core.TriggerAutoRun();
        }

        private void btnInterrupt_Click(object sender, EventArgs e)
        {
            Log.WriteSystemLog("Operation", "使用者要求中斷流程");
            Core.Interrupt();
        }

        private void btnCharging_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("點選充電按鈕（尚未發送充電指令）");
            MessageBox.Show("Robot is heading to charging station.", "Charging",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDispatch_Click(object sender, EventArgs e)
        {
            Optab.SelectTab("PageDispatchDetail");
            Log.WriteOperationLog("開啟派車管理畫面");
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
            Optab.SelectTab("PageCycle");
            RefreshCycleStationList();
            WriteLog("Operation", "Cycle management opened.");
        }

        private async void btnEmergencyStop_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "將中斷目前自動流程，並透過 MQTT 送出 VDA 5050 cancelOrder。\n這不是硬體急停；若有立即危險，請使用設備上的實體急停。\n\n確定送出？",
                "E-STOP", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            operationPage1.btnEmergencyStop.Enabled = false;
            Core?.Interrupt();
            WriteLog("ALARM", "E-STOP：已要求中斷自動流程，正在送出 VDA 5050 cancelOrder。");
            try
            {
                bool sent = await mrControl1.SendVdaCancelOrderAsync();
                if (!sent)
                {
                    WriteLog("ALARM", "E-STOP：VDA 5050 cancelOrder 發送失敗。");
                    MessageBox.Show(
                        "自動流程已要求中斷，但 cancelOrder 未能送出。請立即使用設備上的實體急停，並確認車輛狀態。",
                        "E-STOP 指令失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                WriteLog("ALARM", "E-STOP：VDA 5050 cancelOrder 已送出；請確認車輛回報已停止。");
                MessageBox.Show(
                    "VDA 5050 cancelOrder 已送出。請確認車輛回報已停止；此軟體指令不是硬體急停。",
                    "E-STOP 指令已送出", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                WriteLog("ALARM", "E-STOP：cancelOrder 發送例外：" + ex.Message);
                MessageBox.Show(
                    "cancelOrder 發送失敗：" + ex.Message + "\n請立即使用設備上的實體急停，並確認車輛狀態。",
                    "E-STOP 指令失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) operationPage1.btnEmergencyStop.Enabled = true;
            }
        }

        private void btnManualMove_Click(object sender, EventArgs e)
        {
            WriteLog("Operation", "Manual Move mode entered.");
            MessageBox.Show("Manual Move - 可在此用方向鍵控制 Robot 移動", "Manual Move",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCamera_Click(object sender, EventArgs e)
        {
            WriteLog("Operation", "相機測試畫面已開啟。");
            using (var dialog = new CameraDialog(new MobileRobot.Camera(message => WriteLog("Camera", message))))
            {
                dialog.ShowDialog(this);
            }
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

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
