using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    /// <summary>Operation 頁 (PageOp)：左側地圖，右側 MR 狀態 / UR 手臂 / mr_step / 操作按鈕</summary>
    public partial class UI
    {
        private static readonly Color OpColorOk = Color.ForestGreen;
        private static readonly Color OpColorWarn = Color.DarkOrange;
        private static readonly Color OpColorNg = Color.Red;
        private static readonly Color OpColorText = SystemColors.ControlText;

        private Panel pnlOpMap;
        private Rectangle _mapDetailBounds;
        private Label lblOpMrLink, lblOpMrMode, lblOpMrBattery, lblOpMrPoint, lblOpMrPose, lblOpMrError;
        private Label lblOpUrLink, lblOpUrControl, lblOpUrState, lblOpUrGripper;
        private Label[] lblOpBuffer;
        private GroupBox gbOpStep;
        private DataGridView dgvOpStep;
        private volatile bool _opStepRefreshing;
        private string _opStepShownKey;

        private void InitialOperationPage()
        {
            var font = new Font("微軟正黑體", 11F);
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(4) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlOpMap = new Panel { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(4), BackColor = Color.FromArgb(20, 20, 20) };
            root.Controls.Add(pnlOpMap, 0, 0);

            var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = new Padding(0) };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            foreach (float percent in new[] { 21F, 17F, 34F, 28F })
                right.RowStyles.Add(new RowStyle(SizeType.Percent, percent));
            right.Controls.Add(BuildOpMrStatus(font), 0, 0);
            right.Controls.Add(BuildOpRobotStatus(font), 0, 1);
            right.Controls.Add(BuildOpStepList(font), 0, 2);
            right.Controls.Add(BuildOpButtons(font), 0, 3);
            root.Controls.Add(right, 1, 0);
            PageOp.Controls.Add(root);

            _mapDetailBounds = agvMapControl1.Bounds;
            Optab.SelectedIndexChanged += (s, e) => PlaceMap();
            PlaceMap();
        }

        // ============================
        // 地圖：agvMapControl1 只有一個實例，Operation 頁顯示精簡版，Dispatch 頁顯示完整版
        // ============================
        private void PlaceMap()
        {
            if (Optab.SelectedTab == PageOp) MoveMap(pnlOpMap, true);
            else if (Optab.SelectedTab == PageDispatchDetail) MoveMap(PageDispatchDetail, false);
        }

        private void MoveMap(Control host, bool compact)
        {
            if (agvMapControl1.Parent == host) return;
            agvMapControl1.Parent = host;
            agvMapControl1.Dock = compact ? DockStyle.Fill : DockStyle.None;
            if (!compact) agvMapControl1.Bounds = _mapDetailBounds;
            agvMapControl1.CompactView = compact;
        }

        // ============================
        // 版面
        // ============================
        private static TableLayoutPanel NewOpFieldTable(int rows)
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = rows };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < rows; i++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
            return table;
        }

        private static void AddOpTitle(TableLayoutPanel table, string title, int col, int row)
        {
            table.Controls.Add(new Label { Text = title, AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = Color.DimGray, Margin = new Padding(6, 0, 4, 0) }, col, row);
        }

        private static Label AddOpField(TableLayoutPanel table, string title, int col, int row, int span = 1)
        {
            AddOpTitle(table, title, col, row);
            var value = new Label { Text = "-", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, Font = new Font(table.Font, FontStyle.Bold), Margin = new Padding(0) };
            table.Controls.Add(value, col + 1, row);
            if (span > 1) table.SetColumnSpan(value, span);
            return value;
        }

        private Control BuildOpMrStatus(Font font)
        {
            var group = new GroupBox { Text = "MR Status", Dock = DockStyle.Fill, Font = font, Margin = new Padding(4) };
            var table = NewOpFieldTable(4);
            table.Font = font;
            lblOpMrLink = AddOpField(table, "連線", 0, 0);
            lblOpMrMode = AddOpField(table, "狀態", 2, 0);
            lblOpMrBattery = AddOpField(table, "電量", 0, 1);
            lblOpMrPoint = AddOpField(table, "目前點位", 2, 1);
            lblOpMrPose = AddOpField(table, "位置", 0, 2, 3);
            lblOpMrError = AddOpField(table, "異常", 0, 3, 3);
            group.Controls.Add(table);
            return group;
        }

        private Control BuildOpRobotStatus(Font font)
        {
            var group = new GroupBox { Text = "MR Robot (UR 手臂)", Dock = DockStyle.Fill, Font = font, Margin = new Padding(4) };
            var table = NewOpFieldTable(3);
            table.Font = font;
            lblOpUrLink = AddOpField(table, "連線", 0, 0);
            lblOpUrControl = AddOpField(table, "控制模式", 2, 0);
            lblOpUrState = AddOpField(table, "狀態", 0, 1);
            lblOpUrGripper = AddOpField(table, "夾爪", 2, 1);

            AddOpTitle(table, "Buffer", 0, 2);
            var slots = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(0) };
            lblOpBuffer = new Label[MR_Buffer.SlotCount];
            for (int i = 0; i < lblOpBuffer.Length; i++)
            {
                lblOpBuffer[i] = new Label { Text = (i + 1) + ": -", Size = new Size(120, 26), TextAlign = ContentAlignment.MiddleCenter, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 3, 6, 0) };
                slots.Controls.Add(lblOpBuffer[i]);
            }
            table.Controls.Add(slots, 1, 2);
            table.SetColumnSpan(slots, 3);
            group.Controls.Add(table);
            return group;
        }

        private Control BuildOpStepList(Font font)
        {
            gbOpStep = new GroupBox { Text = "mr_step", Dock = DockStyle.Fill, Font = font, Margin = new Padding(4) };
            dgvOpStep = new DataGridView
            {
                Dock = DockStyle.Fill,
                Font = new Font("微軟正黑體", 10F),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            dgvOpStep.RowTemplate.Height = 26;
            dgvOpStep.DefaultCellStyle.SelectionForeColor = OpColorText;
            void Col(string header, float weight) => dgvOpStep.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = header, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable });
            Col("Seq", 30);
            Col("Station", 90);
            Col("Action", 65);
            Col("Carrier", 100);
            Col("Buffer", 45);
            Col("State", 65);
            Col("Error", 120);
            gbOpStep.Controls.Add(dgvOpStep);
            return gbOpStep;
        }

        private Control BuildOpButtons(Font font)
        {
            var tabs = new TabControl { Dock = DockStyle.Fill, Font = font, Margin = new Padding(4) };
            var pageButtons = new TabPage("Operation") { BackColor = PageOp.BackColor };
            var pageLane = new TabPage("窄巷測試") { BackColor = PageOp.BackColor };

            const int columns = 5;
            var buttons = new[]
            {
                btnNavigation, btnInterrupt, btnDispatch, btnCycle, btnMRDetail,
                btnCharging, btnManualMove, btnPayloadControl, btnDiagnostics, btnEmergencyStop
            };
            int rows = (buttons.Length + columns - 1) / columns;
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = columns, RowCount = rows, Padding = new Padding(2) };
            for (int i = 0; i < columns; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));
            for (int i = 0; i < rows; i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
            var buttonFont = new Font("微軟正黑體", 11F, FontStyle.Bold);
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Dock = DockStyle.Fill;
                buttons[i].Margin = new Padding(4);
                buttons[i].Font = buttonFont;
                grid.Controls.Add(buttons[i], i % columns, i / columns);
            }
            pageButtons.Controls.Add(grid);
            InitialLaneTestPanel(pageLane);

            tabs.TabPages.Add(pageButtons);
            tabs.TabPages.Add(pageLane);
            return tabs;
        }

        // ============================
        // 更新 (Timer1，每秒)
        // ============================
        private void RefreshOperationPage()
        {
            if (pnlOpMap == null || SystemPanel.SelectedTab != tabMain || Optab.SelectedTab != PageOp) return;
            UpdateOpMrStatus();
            UpdateOpRobotStatus();
            RefreshOpStepList();
        }

        private static void SetOp(Label label, string text, Color color)
        {
            if (label.Text != text) label.Text = text;
            if (label.ForeColor != color) label.ForeColor = color;
        }

        private void UpdateOpMrStatus()
        {
            string link = mrControl1.MrConnectionState;
            if (!mrControl1.IsConnected) SetOp(lblOpMrLink, "MQTT 未連線", OpColorNg);
            else if (link == null) SetOp(lblOpMrLink, "MQTT 已連線", OpColorOk);
            else SetOp(lblOpMrLink, "MR " + link, link == "ONLINE" ? OpColorOk : OpColorNg);

            var state = mrControl1.LastState;
            if (state == null)
            {
                SetOp(lblOpMrMode, "-", OpColorText);
                SetOp(lblOpMrBattery, "-", OpColorText);
                SetOp(lblOpMrPoint, "-", OpColorText);
                SetOp(lblOpMrPose, "-", OpColorText);
                SetOp(lblOpMrError, "尚未收到 MR State", Color.Gray);
                return;
            }

            SetOp(lblOpMrMode, state.operatingMode + " / " + (state.paused ? "Paused" : state.driving ? "Driving" : "Idle"),
                state.paused ? OpColorWarn : state.driving ? Color.DodgerBlue : OpColorText);

            var battery = state.batteryState;
            if (battery == null) SetOp(lblOpMrBattery, "-", OpColorText);
            else SetOp(lblOpMrBattery, $"{battery.batteryCharge:F1} %" + (battery.charging ? "  ● Charging" : ""),
                battery.batteryCharge < 20 ? Color.OrangeRed : battery.batteryCharge < 50 ? OpColorWarn : OpColorOk);

            SetOp(lblOpMrPoint, string.IsNullOrEmpty(state.lastNodeId) ? "-" : state.lastNodeId, OpColorText);
            SetOp(lblOpMrPose, $"X {mrControl1.PoseX:F2} m,  Y {mrControl1.PoseY:F2} m,  θ {mrControl1.PoseTheta * 180.0 / Math.PI:F1}°", OpColorText);

            string eStop = state.safetyState?.eStop;
            bool stopped = !string.IsNullOrEmpty(eStop) && !string.Equals(eStop, "NONE", StringComparison.OrdinalIgnoreCase);
            if (state.errors != null && state.errors.Count > 0)
            {
                var error = state.errors[0];
                string text = $"[{error.errorLevel}] {error.errorType}" + (state.errors.Count > 1 ? $" (+{state.errors.Count - 1})" : "");
                SetOp(lblOpMrError, stopped ? "eStop=" + eStop + "  " + text : text, stopped || error.errorLevel == "FATAL" ? OpColorNg : OpColorWarn);
            }
            else if (stopped) SetOp(lblOpMrError, "eStop=" + eStop, OpColorNg);
            else SetOp(lblOpMrError, "None", OpColorOk);
        }

        private void UpdateOpRobotStatus()
        {
            var ur = mrControl1.UR;
            SetOp(lblOpUrLink, ur.Connect ? "Connected" : "Offline", ur.Connect ? OpColorOk : OpColorNg);
            SetOp(lblOpUrControl, ur.ControlState.ToString(),
                ur.ControlState == UR_Robot.ToolControlState.Remote ? OpColorOk : ur.ControlState == UR_Robot.ToolControlState.Local ? OpColorWarn : OpColorNg);
            string urState = !ur.Connect ? "Offline"
                : !ur.Busy ? "Ready"
                : string.IsNullOrWhiteSpace(ur.CurrentAction) || ur.CurrentAction == "Idle" ? "Busy"
                : ur.CurrentAction;
            SetOp(lblOpUrState, urState,
                !ur.Connect ? OpColorNg : ur.Busy ? Color.DodgerBlue : OpColorOk);
            SetOp(lblOpUrGripper, ur.GripperClosed == null ? "Unknown" : ur.GripperClosed == true ? "Clamp" : "Unclamp", OpColorText);

            var buffer = mrControl1.Buffer;
            for (int i = 0; i < lblOpBuffer.Length; i++)
            {
                int slot = i + 1;
                var slotState = buffer.GetState(slot);
                bool moving = buffer.IsTransferring(slot);
                SetOp(lblOpBuffer[i], slot + ": " + slotState + (moving ? " ⇄" : ""), OpColorText);
                Color back = moving ? Color.LightSkyBlue
                    : slotState == MR_Buffer.BufferState.Loaded ? Color.LightGreen
                    : slotState == MR_Buffer.BufferState.Empty ? Color.White
                    : Color.LightYellow;
                if (lblOpBuffer[i].BackColor != back) lblOpBuffer[i].BackColor = back;
            }
        }

        // ============================
        // mr_step：執行中 Mission 的所有 Step；閒置時顯示最近一筆 Mission
        // ============================
        private void RefreshOpStepList()
        {
            if (_opStepRefreshing) return;
            _opStepRefreshing = true;
            string liveId = Core.CurrentMissionId;
            Task.Run(() =>
            {
                try
                {
                    bool live = !string.IsNullOrEmpty(liveId);
                    var header = MrmpDb.GetMissionHeader(liveId);
                    if (header == null) return;     // DB 讀取失敗，保留目前畫面
                    DataRow mission = header.Rows.Count > 0 ? header.Rows[0] : null;
                    string missionId = mission != null ? mission["mission_id"].ToString() : liveId;
                    DataTable steps = null;
                    if (!string.IsNullOrEmpty(missionId))
                    {
                        steps = MrmpDb.GetStepList(missionId);
                        if (steps == null) return;
                    }
                    string title = string.IsNullOrEmpty(missionId)
                        ? "mr_step：無 Mission"
                        : (live ? "mr_step：Mission " : "mr_step：閒置，上一筆 Mission ") + missionId + (mission != null ? " (" + mission["state"] + ")" : "");
                    if (IsDisposed) return;
                    BeginInvoke(new MethodInvoker(() => FillOpStepList(title, missionId, live, steps)));
                }
                catch { }
                finally { _opStepRefreshing = false; }
            });
        }

        private void FillOpStepList(string title, string missionId, bool live, DataTable steps)
        {
            if (gbOpStep.Text != title) gbOpStep.Text = title;
            int count = steps == null ? 0 : steps.Rows.Count;
            while (dgvOpStep.Rows.Count > count)
                dgvOpStep.Rows.RemoveAt(dgvOpStep.Rows.Count - 1);

            int current = -1;
            for (int i = 0; i < count; i++)
            {
                var row = steps.Rows[i];
                string state = row["state"].ToString();
                var cells = new object[]
                {
                    row["seq"].ToString(), row["station_id"].ToString(), MrmpDb.IdToAction(row["action_id"].ToString()).ToString(),
                    row["carrier_id"].ToString(), row["buffer_slot"].ToString(), state, row["error"].ToString()
                };
                if (i >= dgvOpStep.Rows.Count) dgvOpStep.Rows.Add(cells);
                else for (int c = 0; c < cells.Length; c++)
                    if (!Equals(dgvOpStep.Rows[i].Cells[c].Value, cells[c])) dgvOpStep.Rows[i].Cells[c].Value = cells[c];

                bool finished = state == nameof(StepState.Done) || state == nameof(StepState.Skipped);
                if (live && current < 0 && !finished) current = i;
                Color back = state == nameof(StepState.Failed) ? Color.FromArgb(255, 205, 210)
                    : i == current ? Color.FromArgb(255, 241, 150)
                    : state == nameof(StepState.Done) ? Color.FromArgb(220, 245, 220)
                    : state == nameof(StepState.Skipped) ? Color.Gainsboro
                    : Color.White;
                var style = dgvOpStep.Rows[i].DefaultCellStyle;
                if (style.BackColor != back)
                {
                    style.BackColor = back;
                    style.SelectionBackColor = back;
                }
            }

            // 只在執行中的 Step 換列時捲動，其餘時間保留使用者自己捲動的位置
            string key = missionId + ":" + current;
            if (current >= 0 && key != _opStepShownKey)
            {
                try { dgvOpStep.FirstDisplayedScrollingRowIndex = Math.Max(0, current - 1); }
                catch (InvalidOperationException) { }
            }
            _opStepShownKey = key;
        }
    }
}
