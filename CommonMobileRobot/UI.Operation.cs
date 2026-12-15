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
            pnlOpMap = operationPage1.pnlOpMap;
            lblOpMrLink = operationPage1.lblOpMrLink;
            lblOpMrMode = operationPage1.lblOpMrMode;
            lblOpMrBattery = operationPage1.lblOpMrBattery;
            lblOpMrPoint = operationPage1.lblOpMrPoint;
            lblOpMrPose = operationPage1.lblOpMrPose;
            lblOpMrError = operationPage1.lblOpMrError;
            lblOpUrLink = operationPage1.lblOpUrLink;
            lblOpUrControl = operationPage1.lblOpUrControl;
            lblOpUrState = operationPage1.lblOpUrState;
            lblOpUrGripper = operationPage1.lblOpUrGripper;
            lblOpBuffer = new[] { operationPage1.lblBuffer1, operationPage1.lblBuffer2, operationPage1.lblBuffer3, operationPage1.lblBuffer4 };
            gbOpStep = operationPage1.gbOpStep;
            dgvOpStep = operationPage1.dgvOpStep;
            operationPage1.btnNavigation.Click += btnNavigation_Click;
            operationPage1.btnInterrupt.Click += btnInterrupt_Click;
            operationPage1.btnDispatch.Click += btnDispatch_Click;
            operationPage1.btnCycle.Click += btnCycle_Click;
            operationPage1.btnMRDetail.Click += btnMRDetail_Click;
            operationPage1.btnCharging.Click += btnCharging_Click;
            operationPage1.btnManualMove.Click += btnManualMove_Click;
            operationPage1.btnCamera.Click += btnCamera_Click;
            operationPage1.btnDiagnostics.Click += btnDiagnostics_Click;
            operationPage1.btnEmergencyStop.Click += btnEmergencyStop_Click;
            InitialLaneTestPanel(operationPage1.pageLane);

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
