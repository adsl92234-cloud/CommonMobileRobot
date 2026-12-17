namespace AML
{
    partial class OperationPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.pnlOpMap = new System.Windows.Forms.Panel();
            this.right = new System.Windows.Forms.TableLayoutPanel();
            this.gbMr = new System.Windows.Forms.GroupBox();
            this.mrTable = new System.Windows.Forms.TableLayoutPanel();
            this.titleMrLink = new System.Windows.Forms.Label();
            this.titleMrMode = new System.Windows.Forms.Label();
            this.titleMrBattery = new System.Windows.Forms.Label();
            this.titleMrPoint = new System.Windows.Forms.Label();
            this.titleMrPose = new System.Windows.Forms.Label();
            this.titleMrError = new System.Windows.Forms.Label();
            this.lblOpMrLink = new System.Windows.Forms.Label();
            this.lblOpMrMode = new System.Windows.Forms.Label();
            this.lblOpMrBattery = new System.Windows.Forms.Label();
            this.lblOpMrPoint = new System.Windows.Forms.Label();
            this.lblOpMrPose = new System.Windows.Forms.Label();
            this.lblOpMrError = new System.Windows.Forms.Label();
            this.gbRobot = new System.Windows.Forms.GroupBox();
            this.robotTable = new System.Windows.Forms.TableLayoutPanel();
            this.titleUrLink = new System.Windows.Forms.Label();
            this.titleUrControl = new System.Windows.Forms.Label();
            this.titleUrState = new System.Windows.Forms.Label();
            this.titleUrGripper = new System.Windows.Forms.Label();
            this.titleBuffer = new System.Windows.Forms.Label();
            this.lblOpUrLink = new System.Windows.Forms.Label();
            this.lblOpUrControl = new System.Windows.Forms.Label();
            this.lblOpUrState = new System.Windows.Forms.Label();
            this.lblOpUrGripper = new System.Windows.Forms.Label();
            this.bufferSlots = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBuffer1 = new System.Windows.Forms.Label();
            this.lblBuffer2 = new System.Windows.Forms.Label();
            this.lblBuffer3 = new System.Windows.Forms.Label();
            this.lblBuffer4 = new System.Windows.Forms.Label();
            this.gbOpStep = new System.Windows.Forms.GroupBox();
            this.dgvOpStep = new System.Windows.Forms.DataGridView();
            this.colSeq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCarrier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuffer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colError = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabs = new System.Windows.Forms.TabControl();
            this.pageButtons = new System.Windows.Forms.TabPage();
            this.pageLane = new System.Windows.Forms.TabPage();
            this.buttonGrid = new System.Windows.Forms.TableLayoutPanel();
            this.btnNavigation = new System.Windows.Forms.Button();
            this.btnInterrupt = new System.Windows.Forms.Button();
            this.btnDispatch = new System.Windows.Forms.Button();
            this.btnCycle = new System.Windows.Forms.Button();
            this.btnMRDetail = new System.Windows.Forms.Button();
            this.btnCharging = new System.Windows.Forms.Button();
            this.btnManualMove = new System.Windows.Forms.Button();
            this.btnCamera = new System.Windows.Forms.Button();
            this.btnDiagnostics = new System.Windows.Forms.Button();
            this.btnEmergencyStop = new System.Windows.Forms.Button();
            this.root.SuspendLayout();
            this.right.SuspendLayout();
            this.gbMr.SuspendLayout();
            this.mrTable.SuspendLayout();
            this.gbRobot.SuspendLayout();
            this.robotTable.SuspendLayout();
            this.bufferSlots.SuspendLayout();
            this.gbOpStep.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpStep)).BeginInit();
            this.tabs.SuspendLayout();
            this.pageButtons.SuspendLayout();
            this.buttonGrid.SuspendLayout();
            this.SuspendLayout();
            // root
            this.root.ColumnCount = 2;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.root.Controls.Add(this.pnlOpMap, 0, 0);
            this.root.Controls.Add(this.right, 1, 0);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(4);
            this.root.RowCount = 1;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Size = new System.Drawing.Size(1730, 848);
            // pnlOpMap
            this.pnlOpMap.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.pnlOpMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOpMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOpMap.Margin = new System.Windows.Forms.Padding(4);
            this.pnlOpMap.Name = "pnlOpMap";
            // right
            this.right.ColumnCount = 1;
            this.right.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.right.Controls.Add(this.gbMr, 0, 0);
            this.right.Controls.Add(this.gbRobot, 0, 1);
            this.right.Controls.Add(this.gbOpStep, 0, 2);
            this.right.Controls.Add(this.tabs, 0, 3);
            this.right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.right.Margin = new System.Windows.Forms.Padding(0);
            this.right.Name = "right";
            this.right.RowCount = 4;
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 21F));
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            // gbMr
            this.gbMr.Controls.Add(this.mrTable);
            this.gbMr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbMr.Margin = new System.Windows.Forms.Padding(4);
            this.gbMr.Name = "gbMr";
            this.gbMr.Text = "MR Status";
            // mrTable
            this.mrTable.ColumnCount = 4;
            this.mrTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.mrTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mrTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.mrTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mrTable.Controls.Add(this.titleMrLink, 0, 0);
            this.mrTable.Controls.Add(this.lblOpMrLink, 1, 0);
            this.mrTable.Controls.Add(this.titleMrMode, 2, 0);
            this.mrTable.Controls.Add(this.lblOpMrMode, 3, 0);
            this.mrTable.Controls.Add(this.titleMrBattery, 0, 1);
            this.mrTable.Controls.Add(this.lblOpMrBattery, 1, 1);
            this.mrTable.Controls.Add(this.titleMrPoint, 2, 1);
            this.mrTable.Controls.Add(this.lblOpMrPoint, 3, 1);
            this.mrTable.Controls.Add(this.titleMrPose, 0, 2);
            this.mrTable.Controls.Add(this.lblOpMrPose, 1, 2);
            this.mrTable.SetColumnSpan(this.lblOpMrPose, 3);
            this.mrTable.Controls.Add(this.titleMrError, 0, 3);
            this.mrTable.Controls.Add(this.lblOpMrError, 1, 3);
            this.mrTable.SetColumnSpan(this.lblOpMrError, 3);
            this.mrTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mrTable.Name = "mrTable";
            this.mrTable.RowCount = 4;
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            // MR titles
            this.titleMrLink.Name = "titleMrLink"; this.titleMrLink.Text = "連線";
            this.titleMrMode.Name = "titleMrMode"; this.titleMrMode.Text = "狀態";
            this.titleMrBattery.Name = "titleMrBattery"; this.titleMrBattery.Text = "電量";
            this.titleMrPoint.Name = "titleMrPoint"; this.titleMrPoint.Text = "目前點位";
            this.titleMrPose.Name = "titleMrPose"; this.titleMrPose.Text = "位置";
            this.titleMrError.Name = "titleMrError"; this.titleMrError.Text = "異常";
            this.titleMrLink.AutoSize = true; this.titleMrLink.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleMrLink.ForeColor = System.Drawing.Color.DimGray; this.titleMrLink.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrMode.AutoSize = true; this.titleMrMode.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleMrMode.ForeColor = System.Drawing.Color.DimGray; this.titleMrMode.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrBattery.AutoSize = true; this.titleMrBattery.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleMrBattery.ForeColor = System.Drawing.Color.DimGray; this.titleMrBattery.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrPoint.AutoSize = true; this.titleMrPoint.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleMrPoint.ForeColor = System.Drawing.Color.DimGray; this.titleMrPoint.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrPose.AutoSize = true; this.titleMrPose.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleMrPose.ForeColor = System.Drawing.Color.DimGray; this.titleMrPose.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrError.AutoSize = true; this.titleMrError.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleMrError.ForeColor = System.Drawing.Color.DimGray; this.titleMrError.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            // MR values
            this.lblOpMrLink.Name = "lblOpMrLink"; this.lblOpMrLink.Text = "-"; this.lblOpMrLink.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpMrLink.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpMrLink.AutoEllipsis = true; this.lblOpMrLink.Margin = new System.Windows.Forms.Padding(0); this.lblOpMrLink.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrMode.Name = "lblOpMrMode"; this.lblOpMrMode.Text = "-"; this.lblOpMrMode.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpMrMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpMrMode.AutoEllipsis = true; this.lblOpMrMode.Margin = new System.Windows.Forms.Padding(0); this.lblOpMrMode.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrBattery.Name = "lblOpMrBattery"; this.lblOpMrBattery.Text = "-"; this.lblOpMrBattery.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpMrBattery.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpMrBattery.AutoEllipsis = true; this.lblOpMrBattery.Margin = new System.Windows.Forms.Padding(0); this.lblOpMrBattery.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrPoint.Name = "lblOpMrPoint"; this.lblOpMrPoint.Text = "-"; this.lblOpMrPoint.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpMrPoint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpMrPoint.AutoEllipsis = true; this.lblOpMrPoint.Margin = new System.Windows.Forms.Padding(0); this.lblOpMrPoint.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrPose.Name = "lblOpMrPose"; this.lblOpMrPose.Text = "-"; this.lblOpMrPose.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpMrPose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpMrPose.AutoEllipsis = true; this.lblOpMrPose.Margin = new System.Windows.Forms.Padding(0); this.lblOpMrPose.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrError.Name = "lblOpMrError"; this.lblOpMrError.Text = "-"; this.lblOpMrError.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpMrError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpMrError.AutoEllipsis = true; this.lblOpMrError.Margin = new System.Windows.Forms.Padding(0); this.lblOpMrError.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            // gbRobot
            this.gbRobot.Controls.Add(this.robotTable);
            this.gbRobot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbRobot.Margin = new System.Windows.Forms.Padding(4);
            this.gbRobot.Name = "gbRobot";
            this.gbRobot.Text = "MR Robot (UR 手臂)";
            // robotTable
            this.robotTable.ColumnCount = 4;
            this.robotTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.robotTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.robotTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.robotTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.robotTable.Controls.Add(this.titleUrLink, 0, 0);
            this.robotTable.Controls.Add(this.lblOpUrLink, 1, 0);
            this.robotTable.Controls.Add(this.titleUrControl, 2, 0);
            this.robotTable.Controls.Add(this.lblOpUrControl, 3, 0);
            this.robotTable.Controls.Add(this.titleUrState, 0, 1);
            this.robotTable.Controls.Add(this.lblOpUrState, 1, 1);
            this.robotTable.Controls.Add(this.titleUrGripper, 2, 1);
            this.robotTable.Controls.Add(this.lblOpUrGripper, 3, 1);
            this.robotTable.Controls.Add(this.titleBuffer, 0, 2);
            this.robotTable.Controls.Add(this.bufferSlots, 1, 2);
            this.robotTable.SetColumnSpan(this.bufferSlots, 3);
            this.robotTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.robotTable.Name = "robotTable";
            this.robotTable.RowCount = 3;
            this.robotTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.robotTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.robotTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.titleUrLink.Name = "titleUrLink"; this.titleUrLink.Text = "連線"; this.titleUrLink.AutoSize = true; this.titleUrLink.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleUrLink.ForeColor = System.Drawing.Color.DimGray; this.titleUrLink.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleUrControl.Name = "titleUrControl"; this.titleUrControl.Text = "控制模式"; this.titleUrControl.AutoSize = true; this.titleUrControl.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleUrControl.ForeColor = System.Drawing.Color.DimGray; this.titleUrControl.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleUrState.Name = "titleUrState"; this.titleUrState.Text = "狀態"; this.titleUrState.AutoSize = true; this.titleUrState.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleUrState.ForeColor = System.Drawing.Color.DimGray; this.titleUrState.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleUrGripper.Name = "titleUrGripper"; this.titleUrGripper.Text = "夾爪"; this.titleUrGripper.AutoSize = true; this.titleUrGripper.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleUrGripper.ForeColor = System.Drawing.Color.DimGray; this.titleUrGripper.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleBuffer.Name = "titleBuffer"; this.titleBuffer.Text = "Buffer"; this.titleBuffer.AutoSize = true; this.titleBuffer.Anchor = System.Windows.Forms.AnchorStyles.Left; this.titleBuffer.ForeColor = System.Drawing.Color.DimGray; this.titleBuffer.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.lblOpUrLink.Name = "lblOpUrLink"; this.lblOpUrLink.Text = "-"; this.lblOpUrLink.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpUrLink.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpUrLink.AutoEllipsis = true; this.lblOpUrLink.Margin = new System.Windows.Forms.Padding(0); this.lblOpUrLink.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpUrControl.Name = "lblOpUrControl"; this.lblOpUrControl.Text = "-"; this.lblOpUrControl.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpUrControl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpUrControl.AutoEllipsis = true; this.lblOpUrControl.Margin = new System.Windows.Forms.Padding(0); this.lblOpUrControl.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpUrState.Name = "lblOpUrState"; this.lblOpUrState.Text = "-"; this.lblOpUrState.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpUrState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpUrState.AutoEllipsis = true; this.lblOpUrState.Margin = new System.Windows.Forms.Padding(0); this.lblOpUrState.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpUrGripper.Name = "lblOpUrGripper"; this.lblOpUrGripper.Text = "-"; this.lblOpUrGripper.Dock = System.Windows.Forms.DockStyle.Fill; this.lblOpUrGripper.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblOpUrGripper.AutoEllipsis = true; this.lblOpUrGripper.Margin = new System.Windows.Forms.Padding(0); this.lblOpUrGripper.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            // bufferSlots
            this.bufferSlots.Controls.Add(this.lblBuffer1); this.bufferSlots.Controls.Add(this.lblBuffer2); this.bufferSlots.Controls.Add(this.lblBuffer3); this.bufferSlots.Controls.Add(this.lblBuffer4);
            this.bufferSlots.Dock = System.Windows.Forms.DockStyle.Fill; this.bufferSlots.Margin = new System.Windows.Forms.Padding(0); this.bufferSlots.Name = "bufferSlots"; this.bufferSlots.WrapContents = false;
            this.lblBuffer1.Name = "lblBuffer1"; this.lblBuffer1.Text = "1: -"; this.lblBuffer1.Size = new System.Drawing.Size(120, 26); this.lblBuffer1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; this.lblBuffer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lblBuffer1.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.lblBuffer2.Name = "lblBuffer2"; this.lblBuffer2.Text = "2: -"; this.lblBuffer2.Size = new System.Drawing.Size(120, 26); this.lblBuffer2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; this.lblBuffer2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lblBuffer2.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.lblBuffer3.Name = "lblBuffer3"; this.lblBuffer3.Text = "3: -"; this.lblBuffer3.Size = new System.Drawing.Size(120, 26); this.lblBuffer3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; this.lblBuffer3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lblBuffer3.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.lblBuffer4.Name = "lblBuffer4"; this.lblBuffer4.Text = "4: -"; this.lblBuffer4.Size = new System.Drawing.Size(120, 26); this.lblBuffer4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; this.lblBuffer4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lblBuffer4.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            // gbOpStep
            this.gbOpStep.Controls.Add(this.dgvOpStep); this.gbOpStep.Dock = System.Windows.Forms.DockStyle.Fill; this.gbOpStep.Margin = new System.Windows.Forms.Padding(4); this.gbOpStep.Name = "gbOpStep"; this.gbOpStep.Text = "mr_step";
            // dgvOpStep
            this.dgvOpStep.AllowUserToAddRows = false; this.dgvOpStep.AllowUserToDeleteRows = false; this.dgvOpStep.AllowUserToResizeRows = false;
            this.dgvOpStep.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvOpStep.BackgroundColor = System.Drawing.Color.White; this.dgvOpStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOpStep.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpStep.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colSeq, this.colStation, this.colAction, this.colCarrier, this.colBuffer, this.colState, this.colError });
            this.dgvOpStep.Dock = System.Windows.Forms.DockStyle.Fill; this.dgvOpStep.Font = new System.Drawing.Font("微軟正黑體", 10F); this.dgvOpStep.MultiSelect = false; this.dgvOpStep.Name = "dgvOpStep"; this.dgvOpStep.ReadOnly = true; this.dgvOpStep.RowHeadersVisible = false; this.dgvOpStep.RowTemplate.Height = 26; this.dgvOpStep.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvOpStep.DefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            this.colSeq.Name = "colSeq"; this.colSeq.HeaderText = "Seq"; this.colSeq.FillWeight = 30F; this.colSeq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStation.Name = "colStation"; this.colStation.HeaderText = "Station"; this.colStation.FillWeight = 90F; this.colStation.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAction.Name = "colAction"; this.colAction.HeaderText = "Action"; this.colAction.FillWeight = 65F; this.colAction.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCarrier.Name = "colCarrier"; this.colCarrier.HeaderText = "Carrier"; this.colCarrier.FillWeight = 100F; this.colCarrier.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBuffer.Name = "colBuffer"; this.colBuffer.HeaderText = "Buffer"; this.colBuffer.FillWeight = 45F; this.colBuffer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colState.Name = "colState"; this.colState.HeaderText = "State"; this.colState.FillWeight = 65F; this.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colError.Name = "colError"; this.colError.HeaderText = "Error"; this.colError.FillWeight = 120F; this.colError.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // tabs
            this.tabs.Controls.Add(this.pageButtons); this.tabs.Controls.Add(this.pageLane); this.tabs.Dock = System.Windows.Forms.DockStyle.Fill; this.tabs.Margin = new System.Windows.Forms.Padding(4); this.tabs.Name = "tabs";
            this.pageButtons.BackColor = System.Drawing.Color.FromArgb(231, 231, 231); this.pageButtons.Controls.Add(this.buttonGrid); this.pageButtons.Name = "pageButtons"; this.pageButtons.Text = "Operation";
            this.pageLane.BackColor = System.Drawing.Color.FromArgb(231, 231, 231); this.pageLane.Name = "pageLane"; this.pageLane.Text = "窄巷測試";
            // buttonGrid
            this.buttonGrid.ColumnCount = 5;
            this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F)); this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F)); this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F)); this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F)); this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonGrid.RowCount = 2; this.buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F)); this.buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonGrid.Controls.Add(this.btnNavigation, 0, 0); this.buttonGrid.Controls.Add(this.btnInterrupt, 1, 0); this.buttonGrid.Controls.Add(this.btnDispatch, 2, 0); this.buttonGrid.Controls.Add(this.btnCycle, 3, 0); this.buttonGrid.Controls.Add(this.btnMRDetail, 4, 0);
            this.buttonGrid.Controls.Add(this.btnCharging, 0, 1); this.buttonGrid.Controls.Add(this.btnManualMove, 1, 1); this.buttonGrid.Controls.Add(this.btnCamera, 2, 1); this.buttonGrid.Controls.Add(this.btnDiagnostics, 3, 1); this.buttonGrid.Controls.Add(this.btnEmergencyStop, 4, 1);
            this.buttonGrid.Dock = System.Windows.Forms.DockStyle.Fill; this.buttonGrid.Name = "buttonGrid"; this.buttonGrid.Padding = new System.Windows.Forms.Padding(2);
            this.btnNavigation.Name = "btnNavigation"; this.btnNavigation.Text = "🧭 Navigation"; this.btnNavigation.BackColor = System.Drawing.Color.FromArgb(0, 150, 136); this.btnNavigation.Dock = System.Windows.Forms.DockStyle.Fill; this.btnNavigation.Margin = new System.Windows.Forms.Padding(4); this.btnNavigation.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnNavigation.ForeColor = System.Drawing.Color.White; this.btnNavigation.UseVisualStyleBackColor = false;
            this.btnInterrupt.Name = "btnInterrupt"; this.btnInterrupt.Text = "⏹ Interrupt"; this.btnInterrupt.BackColor = System.Drawing.Color.FromArgb(230, 126, 34); this.btnInterrupt.Dock = System.Windows.Forms.DockStyle.Fill; this.btnInterrupt.Margin = new System.Windows.Forms.Padding(4); this.btnInterrupt.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnInterrupt.ForeColor = System.Drawing.Color.White; this.btnInterrupt.UseVisualStyleBackColor = false;
            this.btnDispatch.Name = "btnDispatch"; this.btnDispatch.Text = "📦 Dispatch"; this.btnDispatch.BackColor = System.Drawing.Color.FromArgb(103, 58, 183); this.btnDispatch.Dock = System.Windows.Forms.DockStyle.Fill; this.btnDispatch.Margin = new System.Windows.Forms.Padding(4); this.btnDispatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnDispatch.ForeColor = System.Drawing.Color.White; this.btnDispatch.UseVisualStyleBackColor = false;
            this.btnCycle.Name = "btnCycle"; this.btnCycle.Text = "∞ Cycle"; this.btnCycle.BackColor = System.Drawing.Color.FromArgb(255, 128, 255); this.btnCycle.Dock = System.Windows.Forms.DockStyle.Fill; this.btnCycle.Margin = new System.Windows.Forms.Padding(4); this.btnCycle.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnCycle.ForeColor = System.Drawing.Color.White; this.btnCycle.UseVisualStyleBackColor = false;
            this.btnMRDetail.Name = "btnMRDetail"; this.btnMRDetail.Text = "MR Detail"; this.btnMRDetail.BackColor = System.Drawing.Color.FromArgb(0, 122, 204); this.btnMRDetail.Dock = System.Windows.Forms.DockStyle.Fill; this.btnMRDetail.Margin = new System.Windows.Forms.Padding(4); this.btnMRDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnMRDetail.ForeColor = System.Drawing.Color.White; this.btnMRDetail.UseVisualStyleBackColor = false;
            this.btnCharging.Name = "btnCharging"; this.btnCharging.Text = "🔌 Charging"; this.btnCharging.BackColor = System.Drawing.Color.FromArgb(255, 152, 0); this.btnCharging.Dock = System.Windows.Forms.DockStyle.Fill; this.btnCharging.Margin = new System.Windows.Forms.Padding(4); this.btnCharging.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnCharging.ForeColor = System.Drawing.Color.White; this.btnCharging.UseVisualStyleBackColor = false;
            this.btnManualMove.Name = "btnManualMove"; this.btnManualMove.Text = "🕹️ Manual Move"; this.btnManualMove.BackColor = System.Drawing.Color.FromArgb(33, 150, 243); this.btnManualMove.Dock = System.Windows.Forms.DockStyle.Fill; this.btnManualMove.Margin = new System.Windows.Forms.Padding(4); this.btnManualMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnManualMove.ForeColor = System.Drawing.Color.White; this.btnManualMove.UseVisualStyleBackColor = false;
            this.btnCamera.Name = "btnCamera"; this.btnCamera.Text = "Camera"; this.btnCamera.BackColor = System.Drawing.Color.FromArgb(76, 175, 80); this.btnCamera.Dock = System.Windows.Forms.DockStyle.Fill; this.btnCamera.Margin = new System.Windows.Forms.Padding(4); this.btnCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnCamera.ForeColor = System.Drawing.Color.White; this.btnCamera.UseVisualStyleBackColor = false;
            this.btnDiagnostics.Name = "btnDiagnostics"; this.btnDiagnostics.Text = "🔧 Diagnostics"; this.btnDiagnostics.BackColor = System.Drawing.Color.FromArgb(96, 125, 139); this.btnDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill; this.btnDiagnostics.Margin = new System.Windows.Forms.Padding(4); this.btnDiagnostics.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnDiagnostics.ForeColor = System.Drawing.Color.White; this.btnDiagnostics.UseVisualStyleBackColor = false;
            this.btnEmergencyStop.Name = "btnEmergencyStop"; this.btnEmergencyStop.Text = "🛑 E-STOP"; this.btnEmergencyStop.BackColor = System.Drawing.Color.FromArgb(244, 67, 54); this.btnEmergencyStop.Dock = System.Windows.Forms.DockStyle.Fill; this.btnEmergencyStop.Margin = new System.Windows.Forms.Padding(4); this.btnEmergencyStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnEmergencyStop.ForeColor = System.Drawing.Color.White; this.btnEmergencyStop.UseVisualStyleBackColor = false;
            this.buttonGrid.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            // OperationPage
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(231, 231, 231);
            this.Controls.Add(this.root);
            this.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.Name = "OperationPage";
            this.Size = new System.Drawing.Size(1730, 848);
            this.root.ResumeLayout(false); this.right.ResumeLayout(false); this.gbMr.ResumeLayout(false); this.mrTable.ResumeLayout(false); this.mrTable.PerformLayout(); this.gbRobot.ResumeLayout(false); this.robotTable.ResumeLayout(false); this.robotTable.PerformLayout(); this.bufferSlots.ResumeLayout(false); this.gbOpStep.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvOpStep)).EndInit(); this.tabs.ResumeLayout(false); this.pageButtons.ResumeLayout(false); this.buttonGrid.ResumeLayout(false); this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel root, right, mrTable, robotTable, buttonGrid;
        internal System.Windows.Forms.Panel pnlOpMap;
        private System.Windows.Forms.GroupBox gbMr, gbRobot;
        internal System.Windows.Forms.GroupBox gbOpStep;
        private System.Windows.Forms.Label titleMrLink, titleMrMode, titleMrBattery, titleMrPoint, titleMrPose, titleMrError, titleUrLink, titleUrControl, titleUrState, titleUrGripper, titleBuffer;
        internal System.Windows.Forms.Label lblOpMrLink, lblOpMrMode, lblOpMrBattery, lblOpMrPoint, lblOpMrPose, lblOpMrError, lblOpUrLink, lblOpUrControl, lblOpUrState, lblOpUrGripper;
        internal System.Windows.Forms.Label lblBuffer1, lblBuffer2, lblBuffer3, lblBuffer4;
        private System.Windows.Forms.FlowLayoutPanel bufferSlots;
        internal System.Windows.Forms.DataGridView dgvOpStep;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeq, colStation, colAction, colCarrier, colBuffer, colState, colError;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage pageButtons;
        internal System.Windows.Forms.TabPage pageLane;
        internal System.Windows.Forms.Button btnNavigation, btnInterrupt, btnDispatch, btnCycle, btnMRDetail, btnCharging, btnManualMove, btnCamera, btnDiagnostics, btnEmergencyStop;
    }
}
