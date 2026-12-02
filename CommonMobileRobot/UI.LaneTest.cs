using System;
using System.Drawing;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    /// <summary>主畫面 (PageOp) 窄巷進出實機測試面板</summary>
    public partial class UI
    {
        private FlowLayoutPanel pnlLaneTest;
        private ComboBox cbLaneTool, cbLaneStation;
        private NumericUpDown numLaneMrSlot, numLaneStationSlot;
        private CheckBox chkLaneTransfer;
        private RadioButton rbLanePick, rbLanePlace;

        private void InitialLaneTestPanel(Control host)
        {
            pnlLaneTest = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Font = new Font("微軟正黑體", 10F), ForeColor = Color.Black, Padding = new Padding(4) };

            Label L(string text) { var l = new Label { Text = text, AutoSize = true, Margin = new Padding(6, 9, 0, 0) }; pnlLaneTest.Controls.Add(l); return l; }
            T Add<T>(T c, int w) where T : Control { c.Width = w; c.Margin = new Padding(3, 5, 8, 3); pnlLaneTest.Controls.Add(c); return c; }

            L("Tool");
            cbLaneTool = Add(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 100);
            cbLaneTool.Items.AddRange(Array.ConvertAll(Enum.GetNames(typeof(UR_Robot.RobotStageType)), s => (object)s));
            cbLaneTool.SelectedItem = UR_Robot.RobotStageType.TOOL.ToString();
            L("Station");
            cbLaneStation = Add(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 140);
            cbLaneStation.DropDown += (s, e) => RefreshLaneStations();
            L("Station Slot");
            numLaneStationSlot = Add(new NumericUpDown { Minimum = 0, Maximum = 99, Value = 1 }, 55);
            L("MR Slot");
            numLaneMrSlot = Add(new NumericUpDown { Minimum = 0, Maximum = 99, Value = 1 }, 55);
            pnlLaneTest.SetFlowBreak(numLaneMrSlot, true);
            chkLaneTransfer = Add(new CheckBox { Text = "執行取放" }, 90);
            rbLanePick = Add(new RadioButton { Text = "Pick", Checked = true }, 60);
            rbLanePlace = Add(new RadioButton { Text = "Place" }, 70);
            pnlLaneTest.SetFlowBreak(rbLanePlace, true);

            Button B(string text, EventHandler h)
            {
                var b = new Button { Text = text, Size = new Size(150, 34), Margin = new Padding(3), BackColor = Color.FromArgb(0, 150, 136), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                b.Click += h; pnlLaneTest.Controls.Add(b); return b;
            }
            B("進 LWDA77", (s, e) => RunLaneTest("進 LWDA77", "LWDA77"));
            B("進 LOHBM1", (s, e) => RunLaneTest("進 LOHBM1", "LOHBM1"));
            B("LOHBM1 → LWDA77", (s, e) => RunLaneTest("LOHBM1 → LWDA77", "LOHBM1", "LWDA77"));
            B("前往 dock_3", (s, e) => RunLaneTest("前往 dock_3", "dock_3"));
            B("前往指定站", (s, e) =>
            {
                if (cbLaneStation.SelectedItem == null) { MessageBox.Show("請先選擇 Station。", "窄巷測試"); return; }
                string st = cbLaneStation.SelectedItem.ToString();
                RunLaneTest("前往 " + st, st);
            });
            var xfer = B("僅取放", (s, e) =>
            {
                string mode = rbLanePick.Checked ? "Pick" : "Place";
                if (MessageBox.Show($"不移動，直接於目前位置執行 UR {mode}？", "窄巷測試", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                RunLaneTest("僅取放 " + mode, true);
            });
            xfer.BackColor = Color.FromArgb(0, 120, 215);
            var clr = B("清除窄巷記錄", (s, e) =>
            {
                if (MessageBox.Show("確定 MR 已不在窄巷內並清除窄巷記錄？", "窄巷測試", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                Core.ClearLaneMemory();
            });
            clr.BackColor = Color.FromArgb(230, 126, 34);

            host.Controls.Add(pnlLaneTest);
            numLaneMrSlot.Value = Math.Max(numLaneMrSlot.Minimum, Math.Min(numLaneMrSlot.Maximum, Core.DefaultMrSlot));
            RefreshLaneStations();
        }

        private void RefreshLaneStations()
        {
            object sel = cbLaneStation.SelectedItem;
            cbLaneStation.Items.Clear();
            cbLaneStation.Items.AddRange(Core.GetMapStationNames());
            if (sel != null && cbLaneStation.Items.Contains(sel)) cbLaneStation.SelectedItem = sel;
        }

        private void RunLaneTest(string title, params string[] stations) => RunLaneTest(title, false, stations);

        private async void RunLaneTest(string title, bool transferOnly, params string[] stations)
        {
            var prm = new CoreControl.LaneTestParam
            {
                Station = cbLaneStation.SelectedItem?.ToString(),
                StationSlot = (int)numLaneStationSlot.Value,
                MrSlot = (int)numLaneMrSlot.Value,
                DoTransfer = transferOnly || chkLaneTransfer.Checked,
                Pick = rbLanePick.Checked
            };
            if (Enum.TryParse(cbLaneTool.SelectedItem?.ToString(), out UR_Robot.RobotStageType tool)) prm.Tool = tool;
            Log.WriteOperationLog($"窄巷測試 {title}：Tool={prm.Tool} StSlot={prm.StationSlot} MrSlot={prm.MrSlot} Transfer={prm.DoTransfer}/{(prm.Pick ? "Pick" : "Place")}");

            pnlLaneTest.Enabled = false;
            try
            {
                string err = await Core.RunLaneTestAsync(title, stations, prm);
                if (err == null) MessageBox.Show($"{title} 完成。", "窄巷測試", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else MessageBox.Show($"{title} 失敗：{err}", "窄巷測試", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                pnlLaneTest.Enabled = true;
            }
        }
    }
}
