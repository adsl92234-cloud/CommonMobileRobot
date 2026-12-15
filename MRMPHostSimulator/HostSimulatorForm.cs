using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace MRMPHostSimulator
{
    /// <summary>
    /// MRMP Host 模擬器視窗：設定連線、編輯並派送 MissionByPlan (派送時機由使用者決定)，
    /// 將 Robot 的回應與 Report 依 TRANSFER_SWAP_example.md 第 3 / 4 節的格式顯示。
    /// </summary>
    public partial class HostSimulatorForm : Form
    {
        private static readonly Font MonoFont = new Font("Consolas", 9f);

        // 連線
        private readonly TextBox txtBroker = new TextBox { Width = 100, Text = "127.0.0.1" };
        private readonly NumericUpDown numPort = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 65535, Value = 1883 };
        private readonly TextBox txtRoot = new TextBox { Width = 60, Text = "mrmp" };
        private readonly TextBox txtRobotId = new TextBox { Width = 270, Text = "06bd4748-c983-11ef-80f9-43210b617fb8" };
        private readonly Button btnConnect = new Button { Text = "連線", AutoSize = true };
        private readonly Label lblConn = new Label { AutoSize = true, Text = "未連線", Padding = new Padding(6, 4, 6, 4), Margin = new Padding(6, 4, 3, 0), BackColor = Color.LightPink };

        // 任務
        private readonly TextBox txtMissionId = new TextBox { Dock = DockStyle.Fill, Text = "m-{ts}" };
        private readonly TextBox txtJobId = new TextBox { Dock = DockStyle.Fill, Text = "JOB-{ts}" };

        // TRANSFER_SWAP 表單：六筆可表達三進三出的交換。
        private const int TransferRows = 6;
        private readonly TextBox[] txtMaterial = new TextBox[TransferRows];
        private readonly TextBox[] txtFeeder = new TextBox[TransferRows];
        private readonly TextBox[] txtMaterialType = new TextBox[TransferRows];
        private readonly ComboBox[] cboSource = new ComboBox[TransferRows];
        private readonly ComboBox[] cboDest = new ComboBox[TransferRows];
        private readonly TextBox[] txtSourcePort = new TextBox[TransferRows];
        private readonly TextBox[] txtTargetPort = new TextBox[TransferRows];
        private readonly CheckBox[] chkRow = new CheckBox[TransferRows];
        private readonly Button btnApplyForm = new Button { Text = "產生下發 JSON ↓", AutoSize = true };

        // 腳本
        private readonly ComboBox cboScenario = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cboMission = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button btnLoadMission = new Button { Text = "載入到下發 JSON ↓", AutoSize = true };
        private readonly Button btnBatch = new Button { Text = "批次執行整份腳本", AutoSize = true, Enabled = false };

        // 下發
        private readonly TextBox txtBody = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false, AcceptsTab = true, AcceptsReturn = true, Font = MonoFont };
        private readonly Button btnDispatch = new Button { Text = "派送 Mission", Width = 170, Height = 36, Enabled = false, Font = new Font(SystemFonts.DefaultFont.FontFamily, 11f, FontStyle.Bold) };

        // 紀錄
        private readonly ComboBox cboFilter = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox chkPeriodic = new CheckBox { Text = "顯示 Location / Battery", Checked = true, AutoSize = true, Margin = new Padding(8, 6, 3, 0) };
        private readonly CheckBox chkSpec = new CheckBox { Text = "規格檢查 (以 md 為準)", Checked = true, AutoSize = true, Margin = new Padding(8, 6, 3, 0) };
        private readonly CheckBox chkAutoScroll = new CheckBox { Text = "自動捲動", Checked = true, AutoSize = true, Margin = new Padding(8, 6, 3, 0) };
        private readonly Button btnClear = new Button { Text = "清除", AutoSize = true };
        private readonly Button btnCopyMd = new Button { Text = "複製 md", AutoSize = true };
        private readonly Button btnSaveMd = new Button { Text = "另存 md...", AutoSize = true };
        private readonly ListView lvTimeline = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true, HideSelection = false, MultiSelect = false };
        private readonly TabControl tabs = new TabControl { Dock = DockStyle.Fill };
        private readonly TabPage tabDetail = new TabPage("訊息內容");
        private readonly TabPage tabMd = new TabPage("md 紀錄 (第 3 / 4 節格式)");
        private readonly TabPage tabLog = new TabPage("系統 Log");
        private readonly TextBox txtDetail = NewViewer();
        private readonly TextBox txtMd = NewViewer();
        private readonly ListBox lstLog = new ListBox { Dock = DockStyle.Fill, HorizontalScrollbar = true, IntegralHeight = false };
        private readonly ToolStripStatusLabel lblStatus = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        private readonly System.Windows.Forms.Timer uiTimer = new System.Windows.Forms.Timer { Interval = 500 };

        private readonly SplitContainer splitMain = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
        private readonly SplitContainer splitRight = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };

        private readonly HostSession _session = new HostSession();
        private readonly List<TraceEntry> _entries = new List<TraceEntry>();
        private readonly List<MissionTrace> _traces = new List<MissionTrace>();
        private CancellationTokenSource _batchCancel;
        private bool _mdDirty;

        public HostSimulatorForm()
        {
            Text = "MRMP Host Simulator";
            Width = 1500; Height = 900;
            StartPosition = FormStartPosition.CenterScreen;

            var barConn = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false };
            barConn.Controls.AddRange(new Control[] { NewLabel("Broker"), txtBroker, numPort, NewLabel("Topic Root"), txtRoot, NewLabel("Robot ID"), txtRobotId, btnConnect, lblConn });

            var status = new StatusStrip();
            status.Items.Add(lblStatus);

            splitMain.Panel1.Padding = new Padding(4);
            splitMain.Panel1.Controls.Add(txtBody);
            splitMain.Panel1.Controls.Add(new Label { Text = "下發內容 (mqttSpec 4.2.2 MissionByPlan，可直接編輯)", Dock = DockStyle.Top, Height = 20, TextAlign = ContentAlignment.BottomLeft });
            splitMain.Panel1.Controls.Add(BuildScenarioGroup());
            splitMain.Panel1.Controls.Add(BuildSwapGroup());
            splitMain.Panel1.Controls.Add(BuildMissionGroup());
            var barDispatch = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            barDispatch.Controls.Add(btnDispatch);
            barDispatch.Controls.Add(new Label { Text = "連線後可隨時派送；Robot 執行中再派送會排入佇列", AutoSize = true, Margin = new Padding(8, 12, 0, 0), ForeColor = SystemColors.GrayText });
            splitMain.Panel1.Controls.Add(barDispatch);

            var barView = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false };
            barView.Controls.AddRange(new Control[] { NewLabel("Mission"), cboFilter, chkPeriodic, chkSpec, chkAutoScroll, btnClear, btnCopyMd, btnSaveMd });

            lvTimeline.Columns.Add("時間", 90);
            lvTimeline.Columns.Add("#", 36, HorizontalAlignment.Right);
            lvTimeline.Columns.Add("T(s)", 56, HorizontalAlignment.Right);
            lvTimeline.Columns.Add("類型", 100);
            lvTimeline.Columns.Add("內容", 330);
            lvTimeline.Columns.Add("檢查", 100);
            lvTimeline.Columns.Add("Topic", 170);
            lvTimeline.Columns.Add("JSON", 900);
            lvTimeline.Columns.Add("mission_id", 200);

            tabDetail.Controls.Add(txtDetail);
            tabMd.Controls.Add(txtMd);
            tabLog.Controls.Add(lstLog);
            tabs.TabPages.AddRange(new[] { tabDetail, tabMd, tabLog });
            splitRight.Panel1.Controls.Add(lvTimeline);
            splitRight.Panel2.Controls.Add(tabs);
            splitMain.Panel2.Controls.Add(splitRight);
            splitMain.Panel2.Controls.Add(barView);

            Controls.Add(splitMain);
            Controls.Add(barConn);
            Controls.Add(status);

            Load += (s, e) =>
            {
                splitMain.SplitterDistance = 500;
                splitRight.SplitterDistance = Math.Max(100, splitRight.Height * 45 / 100);
            };
            InitLogic();
        }

        private Control BuildMissionGroup()
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.Controls.Add(NewLabel("mission_id"), 0, 0);
            table.Controls.Add(txtMissionId, 1, 0);
            table.Controls.Add(NewLabel("job_id"), 0, 1);
            table.Controls.Add(txtJobId, 1, 1);
            var hint = new Label { Text = "{ts} 派送時換成時間戳 (避免重複被回 409)；留空則用下發 JSON 內的 mission_id", Dock = DockStyle.Fill, ForeColor = SystemColors.GrayText };
            table.Controls.Add(hint, 0, 2);
            table.SetColumnSpan(hint, 2);
            return NewGroup("任務", 100, table);
        }

        private Control BuildSwapGroup()
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 8, RowCount = TransferRows + 2 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
            for (int r = 0; r < TransferRows; r++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            string[] headers = { "", "carrier_id", "feeder_id", "source", "dest", "source port", "dest port", "material_type" };
            for (int c = 0; c < headers.Length; c++) table.Controls.Add(new Label { Text = headers[c], AutoSize = true, Margin = new Padding(3, 3, 0, 0) }, c, 0);
            for (int i = 0; i < TransferRows; i++)
            {
                txtMaterial[i] = new TextBox { Dock = DockStyle.Fill };
                txtFeeder[i] = new TextBox { Dock = DockStyle.Fill };
                txtMaterialType[i] = new TextBox { Dock = DockStyle.Fill, Text = "glue" };
                cboSource[i] = NewStationCombo();
                cboDest[i] = NewStationCombo();
                txtSourcePort[i] = new TextBox { Dock = DockStyle.Fill };
                txtTargetPort[i] = new TextBox { Dock = DockStyle.Fill };
                chkRow[i] = new CheckBox { Text = "第 " + (i + 1) + " 筆", Checked = i < 4, AutoSize = true, Margin = new Padding(0, 5, 0, 0), Enabled = i > 0 };
                table.Controls.Add(chkRow[i], 0, i + 1);
                table.Controls.Add(txtMaterial[i], 1, i + 1);
                table.Controls.Add(txtFeeder[i], 2, i + 1);
                table.Controls.Add(cboSource[i], 3, i + 1);
                table.Controls.Add(cboDest[i], 4, i + 1);
                table.Controls.Add(txtSourcePort[i], 5, i + 1);
                table.Controls.Add(txtTargetPort[i], 6, i + 1);
                table.Controls.Add(txtMaterialType[i], 7, i + 1);
            }
            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(0) };
            bar.Controls.Add(btnApplyForm);
            bar.Controls.Add(new Label { Text = "source / dest 必須包含 port，例如 LOHBM1_2", AutoSize = true, Margin = new Padding(6, 8, 0, 0), ForeColor = SystemColors.GrayText });
            table.Controls.Add(bar, 0, TransferRows + 1);
            table.SetColumnSpan(bar, 8);
            return NewGroup("TRANSFER_SWAP 表單 (transfer_info)", 270, table);
        }

        private Control BuildScenarioGroup()
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.Controls.Add(cboScenario, 0, 0);
            table.Controls.Add(cboMission, 1, 0);
            var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(0) };
            bar.Controls.Add(btnLoadMission);
            bar.Controls.Add(btnBatch);
            table.Controls.Add(bar, 0, 1);
            table.SetColumnSpan(bar, 2);
            return NewGroup("腳本 (Scenarios\\*.json)", 84, table);
        }

        private static GroupBox NewGroup(string text, int height, Control content)
        {
            var group = new GroupBox { Text = text, Dock = DockStyle.Top, Height = height };
            group.Controls.Add(content);
            return group;
        }

        private static ComboBox NewStationCombo()
        {
            var combo = new ComboBox { Dock = DockStyle.Fill };
            combo.Items.AddRange(new object[] { "LOHBM1", "LWDA77", "UUIDA", "UUIDB", "UUIDC" });
            return combo;
        }

        private static Label NewLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(3, 6, 0, 0) };
        }

        private static TextBox NewViewer()
        {
            return new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Font = MonoFont, BackColor = SystemColors.Window };
        }
    }
}
