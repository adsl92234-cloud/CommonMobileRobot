using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    public partial class OperationPage : UserControl
    {
        private static readonly Color ColorOk = Color.ForestGreen;
        private static readonly Color ColorWarn = Color.DarkOrange;
        private static readonly Color ColorNg = Color.Red;
        private static readonly Color ColorText = SystemColors.ControlText;

        // 只在執行中的 Step 換列時捲動，其餘時間保留使用者自己捲動的位置
        private string _stepShownKey;

        public OperationPage()
        {
            InitializeComponent();
        }

        private static void SetLabel(Label label, string text, Color color)
        {
            if (label.Text != text) label.Text = text;
            if (label.ForeColor != color) label.ForeColor = color;
        }

        // ============================
        // MR 狀態：link / mode / battery / point / pose / error
        // ============================
        public void UpdateMrStatus(string link, bool isConnected, VdaStateMessage state, double poseX, double poseY, double poseTheta)
        {
            if (!isConnected) SetLabel(lblOpMrLink, "MQTT 未連線", ColorNg);
            else if (link == null) SetLabel(lblOpMrLink, "MQTT 已連線", ColorOk);
            else SetLabel(lblOpMrLink, "MR " + link, link == "ONLINE" ? ColorOk : ColorNg);

            if (state == null)
            {
                SetLabel(lblOpMrMode, "-", ColorText);
                SetLabel(lblOpMrBattery, "-", ColorText);
                SetLabel(lblOpMrPoint, "-", ColorText);
                SetLabel(lblOpMrPose, "-", ColorText);
                SetLabel(lblOpMrError, "尚未收到 MR State", Color.Gray);
                return;
            }

            SetLabel(lblOpMrMode, state.operatingMode + " / " + (state.paused ? "Paused" : state.driving ? "Driving" : "Idle"),
                state.paused ? ColorWarn : state.driving ? Color.DodgerBlue : ColorText);

            var battery = state.batteryState;
            if (battery == null) SetLabel(lblOpMrBattery, "-", ColorText);
            else SetLabel(lblOpMrBattery, $"{battery.batteryCharge:F1} %" + (battery.charging ? "  ● Charging" : ""),
                battery.batteryCharge < 20 ? Color.OrangeRed : battery.batteryCharge < 50 ? ColorWarn : ColorOk);

            SetLabel(lblOpMrPoint, string.IsNullOrEmpty(state.lastNodeId) ? "-" : state.lastNodeId, ColorText);
            SetLabel(lblOpMrPose, $"X {poseX:F2} m,  Y {poseY:F2} m,  θ {poseTheta * 180.0 / Math.PI:F1}°", ColorText);

            string eStop = state.safetyState?.eStop;
            bool stopped = !string.IsNullOrEmpty(eStop) && !string.Equals(eStop, "NONE", StringComparison.OrdinalIgnoreCase);
            if (state.errors != null && state.errors.Count > 0)
            {
                var error = state.errors[0];
                string text = $"[{error.errorLevel}] {error.errorType}" + (state.errors.Count > 1 ? $" (+{state.errors.Count - 1})" : "");
                SetLabel(lblOpMrError, stopped ? "eStop=" + eStop + "  " + text : text, stopped || error.errorLevel == "FATAL" ? ColorNg : ColorWarn);
            }
            else if (stopped) SetLabel(lblOpMrError, "eStop=" + eStop, ColorNg);
            else SetLabel(lblOpMrError, "None", ColorOk);
        }

        // ============================
        // UR 手臂 / Buffer 狀態
        // ============================
        public void UpdateUrStatus(UR_Robot ur, MR_Buffer buffer)
        {
            SetLabel(lblOpUrLink, ur.Connect ? "Connected" : "Offline", ur.Connect ? ColorOk : ColorNg);
            SetLabel(lblOpUrControl, ur.ControlState.ToString(),
                ur.ControlState == UR_Robot.ToolControlState.Remote ? ColorOk : ur.ControlState == UR_Robot.ToolControlState.Local ? ColorWarn : ColorNg);
            string urState = !ur.Connect ? "Offline"
                : !ur.Busy ? "Ready"
                : string.IsNullOrWhiteSpace(ur.CurrentAction) || ur.CurrentAction == "Idle" ? "Busy"
                : ur.CurrentAction;
            SetLabel(lblOpUrState, urState,
                !ur.Connect ? ColorNg : ur.Busy ? Color.DodgerBlue : ColorOk);
            SetLabel(lblOpUrGripper, ur.GripperClosed == null ? "Unknown" : ur.GripperClosed == true ? "Clamp" : "Unclamp", ColorText);

            var buffers = new[] { lblBuffer1, lblBuffer2, lblBuffer3, lblBuffer4 };
            for (int i = 0; i < buffers.Length; i++)
            {
                int slot = i + 1;
                var slotState = buffer.GetState(slot);
                bool moving = buffer.IsTransferring(slot);
                SetLabel(buffers[i], slot + ": " + slotState + (moving ? " ⇄" : ""), ColorText);
                Color back = moving ? Color.LightSkyBlue
                    : slotState == MR_Buffer.BufferState.Loaded ? Color.LightGreen
                    : slotState == MR_Buffer.BufferState.Empty ? Color.White
                    : Color.LightYellow;
                if (buffers[i].BackColor != back) buffers[i].BackColor = back;
            }
        }

        // ============================
        // mr_step：執行中 Mission 的所有 Step；閒置時顯示最近一筆 Mission
        // ============================
        public void SetStepList(string title, string missionId, bool live, DataTable steps)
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
            if (current >= 0 && key != _stepShownKey)
            {
                try { dgvOpStep.FirstDisplayedScrollingRowIndex = Math.Max(0, current - 1); }
                catch (InvalidOperationException) { }
            }
            _stepShownKey = key;
        }
    }
}
