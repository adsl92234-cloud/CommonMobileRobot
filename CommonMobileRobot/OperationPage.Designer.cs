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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.pnlOpMap = new System.Windows.Forms.Panel();
            this.right = new System.Windows.Forms.TableLayoutPanel();
            this.gbMr = new System.Windows.Forms.GroupBox();
            this.mrTable = new System.Windows.Forms.TableLayoutPanel();
            this.titleMrLink = new System.Windows.Forms.Label();
            this.lblOpMrLink = new System.Windows.Forms.Label();
            this.titleMrMode = new System.Windows.Forms.Label();
            this.lblOpMrMode = new System.Windows.Forms.Label();
            this.titleMrBattery = new System.Windows.Forms.Label();
            this.lblOpMrBattery = new System.Windows.Forms.Label();
            this.titleMrPoint = new System.Windows.Forms.Label();
            this.lblOpMrPoint = new System.Windows.Forms.Label();
            this.titleMrPose = new System.Windows.Forms.Label();
            this.lblOpMrPose = new System.Windows.Forms.Label();
            this.titleMrError = new System.Windows.Forms.Label();
            this.lblOpMrError = new System.Windows.Forms.Label();
            this.gbRobot = new System.Windows.Forms.GroupBox();
            this.robotTable = new System.Windows.Forms.TableLayoutPanel();
            this.titleUrLink = new System.Windows.Forms.Label();
            this.lblOpUrLink = new System.Windows.Forms.Label();
            this.titleUrControl = new System.Windows.Forms.Label();
            this.lblOpUrControl = new System.Windows.Forms.Label();
            this.titleUrState = new System.Windows.Forms.Label();
            this.lblOpUrState = new System.Windows.Forms.Label();
            this.titleUrGripper = new System.Windows.Forms.Label();
            this.lblOpUrGripper = new System.Windows.Forms.Label();
            this.titleBuffer = new System.Windows.Forms.Label();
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
            // 
            // root
            // 
            this.root.ColumnCount = 2;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.root.Controls.Add(this.pnlOpMap, 0, 0);
            this.root.Controls.Add(this.right, 1, 0);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(4);
            this.root.RowCount = 1;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Size = new System.Drawing.Size(1730, 848);
            this.root.TabIndex = 0;
            // 
            // pnlOpMap
            // 
            this.pnlOpMap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.pnlOpMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOpMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOpMap.Location = new System.Drawing.Point(8, 8);
            this.pnlOpMap.Margin = new System.Windows.Forms.Padding(4);
            this.pnlOpMap.Name = "pnlOpMap";
            this.pnlOpMap.Size = new System.Drawing.Size(853, 832);
            this.pnlOpMap.TabIndex = 0;
            // 
            // right
            // 
            this.right.ColumnCount = 1;
            this.right.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.right.Controls.Add(this.gbMr, 0, 0);
            this.right.Controls.Add(this.gbRobot, 0, 1);
            this.right.Controls.Add(this.gbOpStep, 0, 2);
            this.right.Controls.Add(this.tabs, 0, 3);
            this.right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.right.Location = new System.Drawing.Point(865, 4);
            this.right.Margin = new System.Windows.Forms.Padding(0);
            this.right.Name = "right";
            this.right.RowCount = 4;
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 21F));
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.right.Size = new System.Drawing.Size(861, 840);
            this.right.TabIndex = 1;
            // 
            // gbMr
            // 
            this.gbMr.Controls.Add(this.mrTable);
            this.gbMr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbMr.Location = new System.Drawing.Point(4, 4);
            this.gbMr.Margin = new System.Windows.Forms.Padding(4);
            this.gbMr.Name = "gbMr";
            this.gbMr.Size = new System.Drawing.Size(853, 168);
            this.gbMr.TabIndex = 0;
            this.gbMr.TabStop = false;
            this.gbMr.Text = "MR Status";
            // 
            // mrTable
            // 
            this.mrTable.ColumnCount = 4;
            this.mrTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.mrTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mrTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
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
            this.mrTable.Controls.Add(this.titleMrError, 0, 3);
            this.mrTable.Controls.Add(this.lblOpMrError, 1, 3);
            this.mrTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mrTable.Location = new System.Drawing.Point(3, 23);
            this.mrTable.Name = "mrTable";
            this.mrTable.RowCount = 4;
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mrTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mrTable.Size = new System.Drawing.Size(847, 142);
            this.mrTable.TabIndex = 0;
            // 
            // titleMrLink
            // 
            this.titleMrLink.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleMrLink.AutoSize = true;
            this.titleMrLink.ForeColor = System.Drawing.Color.DimGray;
            this.titleMrLink.Location = new System.Drawing.Point(6, 8);
            this.titleMrLink.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrLink.Name = "titleMrLink";
            this.titleMrLink.Size = new System.Drawing.Size(39, 19);
            this.titleMrLink.TabIndex = 0;
            this.titleMrLink.Text = "連線";
            // 
            // lblOpMrLink
            // 
            this.lblOpMrLink.AutoEllipsis = true;
            this.lblOpMrLink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpMrLink.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrLink.Location = new System.Drawing.Point(49, 0);
            this.lblOpMrLink.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpMrLink.Name = "lblOpMrLink";
            this.lblOpMrLink.Size = new System.Drawing.Size(359, 35);
            this.lblOpMrLink.TabIndex = 1;
            this.lblOpMrLink.Text = "-";
            this.lblOpMrLink.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleMrMode
            // 
            this.titleMrMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleMrMode.AutoSize = true;
            this.titleMrMode.ForeColor = System.Drawing.Color.DimGray;
            this.titleMrMode.Location = new System.Drawing.Point(414, 8);
            this.titleMrMode.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrMode.Name = "titleMrMode";
            this.titleMrMode.Size = new System.Drawing.Size(39, 19);
            this.titleMrMode.TabIndex = 2;
            this.titleMrMode.Text = "狀態";
            // 
            // lblOpMrMode
            // 
            this.lblOpMrMode.AutoEllipsis = true;
            this.lblOpMrMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpMrMode.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrMode.Location = new System.Drawing.Point(487, 0);
            this.lblOpMrMode.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpMrMode.Name = "lblOpMrMode";
            this.lblOpMrMode.Size = new System.Drawing.Size(360, 35);
            this.lblOpMrMode.TabIndex = 3;
            this.lblOpMrMode.Text = "-";
            this.lblOpMrMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleMrBattery
            // 
            this.titleMrBattery.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleMrBattery.AutoSize = true;
            this.titleMrBattery.ForeColor = System.Drawing.Color.DimGray;
            this.titleMrBattery.Location = new System.Drawing.Point(6, 43);
            this.titleMrBattery.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrBattery.Name = "titleMrBattery";
            this.titleMrBattery.Size = new System.Drawing.Size(39, 19);
            this.titleMrBattery.TabIndex = 4;
            this.titleMrBattery.Text = "電量";
            // 
            // lblOpMrBattery
            // 
            this.lblOpMrBattery.AutoEllipsis = true;
            this.lblOpMrBattery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpMrBattery.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrBattery.Location = new System.Drawing.Point(49, 35);
            this.lblOpMrBattery.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpMrBattery.Name = "lblOpMrBattery";
            this.lblOpMrBattery.Size = new System.Drawing.Size(359, 35);
            this.lblOpMrBattery.TabIndex = 5;
            this.lblOpMrBattery.Text = "-";
            this.lblOpMrBattery.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleMrPoint
            // 
            this.titleMrPoint.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleMrPoint.AutoSize = true;
            this.titleMrPoint.ForeColor = System.Drawing.Color.DimGray;
            this.titleMrPoint.Location = new System.Drawing.Point(414, 43);
            this.titleMrPoint.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrPoint.Name = "titleMrPoint";
            this.titleMrPoint.Size = new System.Drawing.Size(69, 19);
            this.titleMrPoint.TabIndex = 6;
            this.titleMrPoint.Text = "目前點位";
            // 
            // lblOpMrPoint
            // 
            this.lblOpMrPoint.AutoEllipsis = true;
            this.lblOpMrPoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpMrPoint.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrPoint.Location = new System.Drawing.Point(487, 35);
            this.lblOpMrPoint.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpMrPoint.Name = "lblOpMrPoint";
            this.lblOpMrPoint.Size = new System.Drawing.Size(360, 35);
            this.lblOpMrPoint.TabIndex = 7;
            this.lblOpMrPoint.Text = "-";
            this.lblOpMrPoint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleMrPose
            // 
            this.titleMrPose.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleMrPose.AutoSize = true;
            this.titleMrPose.ForeColor = System.Drawing.Color.DimGray;
            this.titleMrPose.Location = new System.Drawing.Point(6, 78);
            this.titleMrPose.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrPose.Name = "titleMrPose";
            this.titleMrPose.Size = new System.Drawing.Size(39, 19);
            this.titleMrPose.TabIndex = 8;
            this.titleMrPose.Text = "位置";
            // 
            // lblOpMrPose
            // 
            this.lblOpMrPose.AutoEllipsis = true;
            this.mrTable.SetColumnSpan(this.lblOpMrPose, 3);
            this.lblOpMrPose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpMrPose.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrPose.Location = new System.Drawing.Point(49, 70);
            this.lblOpMrPose.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpMrPose.Name = "lblOpMrPose";
            this.lblOpMrPose.Size = new System.Drawing.Size(798, 35);
            this.lblOpMrPose.TabIndex = 9;
            this.lblOpMrPose.Text = "-";
            this.lblOpMrPose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleMrError
            // 
            this.titleMrError.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleMrError.AutoSize = true;
            this.titleMrError.ForeColor = System.Drawing.Color.DimGray;
            this.titleMrError.Location = new System.Drawing.Point(6, 114);
            this.titleMrError.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleMrError.Name = "titleMrError";
            this.titleMrError.Size = new System.Drawing.Size(39, 19);
            this.titleMrError.TabIndex = 10;
            this.titleMrError.Text = "異常";
            // 
            // lblOpMrError
            // 
            this.lblOpMrError.AutoEllipsis = true;
            this.mrTable.SetColumnSpan(this.lblOpMrError, 3);
            this.lblOpMrError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpMrError.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpMrError.Location = new System.Drawing.Point(49, 105);
            this.lblOpMrError.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpMrError.Name = "lblOpMrError";
            this.lblOpMrError.Size = new System.Drawing.Size(798, 37);
            this.lblOpMrError.TabIndex = 11;
            this.lblOpMrError.Text = "-";
            this.lblOpMrError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbRobot
            // 
            this.gbRobot.Controls.Add(this.robotTable);
            this.gbRobot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbRobot.Location = new System.Drawing.Point(4, 180);
            this.gbRobot.Margin = new System.Windows.Forms.Padding(4);
            this.gbRobot.Name = "gbRobot";
            this.gbRobot.Size = new System.Drawing.Size(853, 134);
            this.gbRobot.TabIndex = 1;
            this.gbRobot.TabStop = false;
            this.gbRobot.Text = "MR Robot (UR 手臂)";
            // 
            // robotTable
            // 
            this.robotTable.ColumnCount = 4;
            this.robotTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.robotTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.robotTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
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
            this.robotTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.robotTable.Location = new System.Drawing.Point(3, 23);
            this.robotTable.Name = "robotTable";
            this.robotTable.RowCount = 3;
            this.robotTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.robotTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.robotTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.robotTable.Size = new System.Drawing.Size(847, 108);
            this.robotTable.TabIndex = 0;
            // 
            // titleUrLink
            // 
            this.titleUrLink.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleUrLink.AutoSize = true;
            this.titleUrLink.ForeColor = System.Drawing.Color.DimGray;
            this.titleUrLink.Location = new System.Drawing.Point(6, 8);
            this.titleUrLink.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleUrLink.Name = "titleUrLink";
            this.titleUrLink.Size = new System.Drawing.Size(39, 19);
            this.titleUrLink.TabIndex = 0;
            this.titleUrLink.Text = "連線";
            // 
            // lblOpUrLink
            // 
            this.lblOpUrLink.AutoEllipsis = true;
            this.lblOpUrLink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpUrLink.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpUrLink.Location = new System.Drawing.Point(61, 0);
            this.lblOpUrLink.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpUrLink.Name = "lblOpUrLink";
            this.lblOpUrLink.Size = new System.Drawing.Size(353, 36);
            this.lblOpUrLink.TabIndex = 1;
            this.lblOpUrLink.Text = "-";
            this.lblOpUrLink.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleUrControl
            // 
            this.titleUrControl.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleUrControl.AutoSize = true;
            this.titleUrControl.ForeColor = System.Drawing.Color.DimGray;
            this.titleUrControl.Location = new System.Drawing.Point(420, 8);
            this.titleUrControl.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleUrControl.Name = "titleUrControl";
            this.titleUrControl.Size = new System.Drawing.Size(69, 19);
            this.titleUrControl.TabIndex = 2;
            this.titleUrControl.Text = "控制模式";
            // 
            // lblOpUrControl
            // 
            this.lblOpUrControl.AutoEllipsis = true;
            this.lblOpUrControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpUrControl.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpUrControl.Location = new System.Drawing.Point(493, 0);
            this.lblOpUrControl.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpUrControl.Name = "lblOpUrControl";
            this.lblOpUrControl.Size = new System.Drawing.Size(354, 36);
            this.lblOpUrControl.TabIndex = 3;
            this.lblOpUrControl.Text = "-";
            this.lblOpUrControl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleUrState
            // 
            this.titleUrState.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleUrState.AutoSize = true;
            this.titleUrState.ForeColor = System.Drawing.Color.DimGray;
            this.titleUrState.Location = new System.Drawing.Point(6, 44);
            this.titleUrState.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleUrState.Name = "titleUrState";
            this.titleUrState.Size = new System.Drawing.Size(39, 19);
            this.titleUrState.TabIndex = 4;
            this.titleUrState.Text = "狀態";
            // 
            // lblOpUrState
            // 
            this.lblOpUrState.AutoEllipsis = true;
            this.lblOpUrState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpUrState.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpUrState.Location = new System.Drawing.Point(61, 36);
            this.lblOpUrState.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpUrState.Name = "lblOpUrState";
            this.lblOpUrState.Size = new System.Drawing.Size(353, 36);
            this.lblOpUrState.TabIndex = 5;
            this.lblOpUrState.Text = "-";
            this.lblOpUrState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleUrGripper
            // 
            this.titleUrGripper.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleUrGripper.AutoSize = true;
            this.titleUrGripper.ForeColor = System.Drawing.Color.DimGray;
            this.titleUrGripper.Location = new System.Drawing.Point(420, 44);
            this.titleUrGripper.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleUrGripper.Name = "titleUrGripper";
            this.titleUrGripper.Size = new System.Drawing.Size(39, 19);
            this.titleUrGripper.TabIndex = 6;
            this.titleUrGripper.Text = "夾爪";
            // 
            // lblOpUrGripper
            // 
            this.lblOpUrGripper.AutoEllipsis = true;
            this.lblOpUrGripper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpUrGripper.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpUrGripper.Location = new System.Drawing.Point(493, 36);
            this.lblOpUrGripper.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpUrGripper.Name = "lblOpUrGripper";
            this.lblOpUrGripper.Size = new System.Drawing.Size(354, 36);
            this.lblOpUrGripper.TabIndex = 7;
            this.lblOpUrGripper.Text = "-";
            this.lblOpUrGripper.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleBuffer
            // 
            this.titleBuffer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.titleBuffer.AutoSize = true;
            this.titleBuffer.ForeColor = System.Drawing.Color.DimGray;
            this.titleBuffer.Location = new System.Drawing.Point(6, 80);
            this.titleBuffer.Margin = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.titleBuffer.Name = "titleBuffer";
            this.titleBuffer.Size = new System.Drawing.Size(51, 19);
            this.titleBuffer.TabIndex = 8;
            this.titleBuffer.Text = "Buffer";
            // 
            // bufferSlots
            // 
            this.robotTable.SetColumnSpan(this.bufferSlots, 3);
            this.bufferSlots.Controls.Add(this.lblBuffer1);
            this.bufferSlots.Controls.Add(this.lblBuffer2);
            this.bufferSlots.Controls.Add(this.lblBuffer3);
            this.bufferSlots.Controls.Add(this.lblBuffer4);
            this.bufferSlots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bufferSlots.Location = new System.Drawing.Point(61, 72);
            this.bufferSlots.Margin = new System.Windows.Forms.Padding(0);
            this.bufferSlots.Name = "bufferSlots";
            this.bufferSlots.Size = new System.Drawing.Size(786, 36);
            this.bufferSlots.TabIndex = 9;
            this.bufferSlots.WrapContents = false;
            // 
            // lblBuffer1
            // 
            this.lblBuffer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBuffer1.Location = new System.Drawing.Point(0, 3);
            this.lblBuffer1.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.lblBuffer1.Name = "lblBuffer1";
            this.lblBuffer1.Size = new System.Drawing.Size(120, 26);
            this.lblBuffer1.TabIndex = 0;
            this.lblBuffer1.Text = "1: -";
            this.lblBuffer1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuffer2
            // 
            this.lblBuffer2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBuffer2.Location = new System.Drawing.Point(126, 3);
            this.lblBuffer2.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.lblBuffer2.Name = "lblBuffer2";
            this.lblBuffer2.Size = new System.Drawing.Size(120, 26);
            this.lblBuffer2.TabIndex = 1;
            this.lblBuffer2.Text = "2: -";
            this.lblBuffer2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuffer3
            // 
            this.lblBuffer3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBuffer3.Location = new System.Drawing.Point(252, 3);
            this.lblBuffer3.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.lblBuffer3.Name = "lblBuffer3";
            this.lblBuffer3.Size = new System.Drawing.Size(120, 26);
            this.lblBuffer3.TabIndex = 2;
            this.lblBuffer3.Text = "3: -";
            this.lblBuffer3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuffer4
            // 
            this.lblBuffer4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBuffer4.Location = new System.Drawing.Point(378, 3);
            this.lblBuffer4.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.lblBuffer4.Name = "lblBuffer4";
            this.lblBuffer4.Size = new System.Drawing.Size(120, 26);
            this.lblBuffer4.TabIndex = 3;
            this.lblBuffer4.Text = "4: -";
            this.lblBuffer4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbOpStep
            // 
            this.gbOpStep.Controls.Add(this.dgvOpStep);
            this.gbOpStep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbOpStep.Location = new System.Drawing.Point(4, 322);
            this.gbOpStep.Margin = new System.Windows.Forms.Padding(4);
            this.gbOpStep.Name = "gbOpStep";
            this.gbOpStep.Size = new System.Drawing.Size(853, 277);
            this.gbOpStep.TabIndex = 2;
            this.gbOpStep.TabStop = false;
            this.gbOpStep.Text = "mr_step";
            // 
            // dgvOpStep
            // 
            this.dgvOpStep.AllowUserToAddRows = false;
            this.dgvOpStep.AllowUserToDeleteRows = false;
            this.dgvOpStep.AllowUserToResizeRows = false;
            this.dgvOpStep.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOpStep.BackgroundColor = System.Drawing.Color.White;
            this.dgvOpStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOpStep.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpStep.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSeq,
            this.colStation,
            this.colAction,
            this.colCarrier,
            this.colBuffer,
            this.colState,
            this.colError});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微軟正黑體", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOpStep.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOpStep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpStep.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.dgvOpStep.Location = new System.Drawing.Point(3, 23);
            this.dgvOpStep.MultiSelect = false;
            this.dgvOpStep.Name = "dgvOpStep";
            this.dgvOpStep.ReadOnly = true;
            this.dgvOpStep.RowHeadersVisible = false;
            this.dgvOpStep.RowTemplate.Height = 26;
            this.dgvOpStep.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOpStep.Size = new System.Drawing.Size(847, 251);
            this.dgvOpStep.TabIndex = 0;
            // 
            // colSeq
            // 
            this.colSeq.FillWeight = 30F;
            this.colSeq.HeaderText = "Seq";
            this.colSeq.Name = "colSeq";
            this.colSeq.ReadOnly = true;
            this.colSeq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStation
            // 
            this.colStation.FillWeight = 90F;
            this.colStation.HeaderText = "Station";
            this.colStation.Name = "colStation";
            this.colStation.ReadOnly = true;
            this.colStation.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAction
            // 
            this.colAction.FillWeight = 65F;
            this.colAction.HeaderText = "Action";
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            this.colAction.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCarrier
            // 
            this.colCarrier.HeaderText = "Carrier";
            this.colCarrier.Name = "colCarrier";
            this.colCarrier.ReadOnly = true;
            this.colCarrier.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBuffer
            // 
            this.colBuffer.FillWeight = 45F;
            this.colBuffer.HeaderText = "Buffer";
            this.colBuffer.Name = "colBuffer";
            this.colBuffer.ReadOnly = true;
            this.colBuffer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colState
            // 
            this.colState.FillWeight = 65F;
            this.colState.HeaderText = "State";
            this.colState.Name = "colState";
            this.colState.ReadOnly = true;
            this.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colError
            // 
            this.colError.FillWeight = 120F;
            this.colError.HeaderText = "Error";
            this.colError.Name = "colError";
            this.colError.ReadOnly = true;
            this.colError.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.pageButtons);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(4, 607);
            this.tabs.Margin = new System.Windows.Forms.Padding(4);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(853, 229);
            this.tabs.TabIndex = 3;
            // 
            // pageButtons
            // 
            this.pageButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.pageButtons.Controls.Add(this.buttonGrid);
            this.pageButtons.Location = new System.Drawing.Point(4, 28);
            this.pageButtons.Name = "pageButtons";
            this.pageButtons.Size = new System.Drawing.Size(845, 197);
            this.pageButtons.TabIndex = 0;
            this.pageButtons.Text = "Operation";
            // 
            // buttonGrid
            // 
            this.buttonGrid.ColumnCount = 5;
            this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonGrid.Controls.Add(this.btnNavigation, 0, 0);
            this.buttonGrid.Controls.Add(this.btnInterrupt, 1, 0);
            this.buttonGrid.Controls.Add(this.btnDispatch, 2, 0);
            this.buttonGrid.Controls.Add(this.btnCycle, 3, 0);
            this.buttonGrid.Controls.Add(this.btnMRDetail, 4, 0);
            this.buttonGrid.Controls.Add(this.btnCharging, 0, 1);
            this.buttonGrid.Controls.Add(this.btnManualMove, 1, 1);
            this.buttonGrid.Controls.Add(this.btnCamera, 2, 1);
            this.buttonGrid.Controls.Add(this.btnDiagnostics, 3, 1);
            this.buttonGrid.Controls.Add(this.btnEmergencyStop, 4, 1);
            this.buttonGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonGrid.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.buttonGrid.Location = new System.Drawing.Point(0, 0);
            this.buttonGrid.Name = "buttonGrid";
            this.buttonGrid.Padding = new System.Windows.Forms.Padding(2);
            this.buttonGrid.RowCount = 2;
            this.buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonGrid.Size = new System.Drawing.Size(845, 197);
            this.buttonGrid.TabIndex = 0;
            // 
            // btnNavigation
            // 
            this.btnNavigation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNavigation.Enabled = false;
            this.btnNavigation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavigation.ForeColor = System.Drawing.Color.White;
            this.btnNavigation.Location = new System.Drawing.Point(6, 6);
            this.btnNavigation.Margin = new System.Windows.Forms.Padding(4);
            this.btnNavigation.Name = "btnNavigation";
            this.btnNavigation.Size = new System.Drawing.Size(160, 88);
            this.btnNavigation.TabIndex = 0;
            this.btnNavigation.Text = "🧭 Navigation";
            this.btnNavigation.UseVisualStyleBackColor = false;
            // 
            // btnInterrupt
            // 
            this.btnInterrupt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnInterrupt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnInterrupt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInterrupt.ForeColor = System.Drawing.Color.White;
            this.btnInterrupt.Location = new System.Drawing.Point(174, 6);
            this.btnInterrupt.Margin = new System.Windows.Forms.Padding(4);
            this.btnInterrupt.Name = "btnInterrupt";
            this.btnInterrupt.Size = new System.Drawing.Size(160, 88);
            this.btnInterrupt.TabIndex = 1;
            this.btnInterrupt.Text = "⏹ Interrupt";
            this.btnInterrupt.UseVisualStyleBackColor = false;
            // 
            // btnDispatch
            // 
            this.btnDispatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            this.btnDispatch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDispatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDispatch.ForeColor = System.Drawing.Color.White;
            this.btnDispatch.Location = new System.Drawing.Point(342, 6);
            this.btnDispatch.Margin = new System.Windows.Forms.Padding(4);
            this.btnDispatch.Name = "btnDispatch";
            this.btnDispatch.Size = new System.Drawing.Size(160, 88);
            this.btnDispatch.TabIndex = 2;
            this.btnDispatch.Text = "📦 Dispatch";
            this.btnDispatch.UseVisualStyleBackColor = false;
            // 
            // btnCycle
            // 
            this.btnCycle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnCycle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCycle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCycle.ForeColor = System.Drawing.Color.White;
            this.btnCycle.Location = new System.Drawing.Point(510, 6);
            this.btnCycle.Margin = new System.Windows.Forms.Padding(4);
            this.btnCycle.Name = "btnCycle";
            this.btnCycle.Size = new System.Drawing.Size(160, 88);
            this.btnCycle.TabIndex = 3;
            this.btnCycle.Text = "∞ Cycle";
            this.btnCycle.UseVisualStyleBackColor = false;
            // 
            // btnMRDetail
            // 
            this.btnMRDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnMRDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMRDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMRDetail.ForeColor = System.Drawing.Color.White;
            this.btnMRDetail.Location = new System.Drawing.Point(678, 6);
            this.btnMRDetail.Margin = new System.Windows.Forms.Padding(4);
            this.btnMRDetail.Name = "btnMRDetail";
            this.btnMRDetail.Size = new System.Drawing.Size(161, 88);
            this.btnMRDetail.TabIndex = 4;
            this.btnMRDetail.Text = "MR Detail";
            this.btnMRDetail.UseVisualStyleBackColor = false;
            // 
            // btnCharging
            // 
            this.btnCharging.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnCharging.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCharging.Enabled = false;
            this.btnCharging.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCharging.ForeColor = System.Drawing.Color.White;
            this.btnCharging.Location = new System.Drawing.Point(6, 102);
            this.btnCharging.Margin = new System.Windows.Forms.Padding(4);
            this.btnCharging.Name = "btnCharging";
            this.btnCharging.Size = new System.Drawing.Size(160, 89);
            this.btnCharging.TabIndex = 5;
            this.btnCharging.Text = "🔌 Charging";
            this.btnCharging.UseVisualStyleBackColor = false;
            // 
            // btnManualMove
            // 
            this.btnManualMove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnManualMove.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnManualMove.Enabled = false;
            this.btnManualMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManualMove.ForeColor = System.Drawing.Color.White;
            this.btnManualMove.Location = new System.Drawing.Point(174, 102);
            this.btnManualMove.Margin = new System.Windows.Forms.Padding(4);
            this.btnManualMove.Name = "btnManualMove";
            this.btnManualMove.Size = new System.Drawing.Size(160, 89);
            this.btnManualMove.TabIndex = 6;
            this.btnManualMove.Text = "🕹️ Manual Move";
            this.btnManualMove.UseVisualStyleBackColor = false;
            // 
            // btnCamera
            // 
            this.btnCamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCamera.ForeColor = System.Drawing.Color.White;
            this.btnCamera.Location = new System.Drawing.Point(342, 102);
            this.btnCamera.Margin = new System.Windows.Forms.Padding(4);
            this.btnCamera.Name = "btnCamera";
            this.btnCamera.Size = new System.Drawing.Size(160, 89);
            this.btnCamera.TabIndex = 7;
            this.btnCamera.Text = "Camera";
            this.btnCamera.UseVisualStyleBackColor = false;
            // 
            // btnDiagnostics
            // 
            this.btnDiagnostics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDiagnostics.Enabled = false;
            this.btnDiagnostics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiagnostics.ForeColor = System.Drawing.Color.White;
            this.btnDiagnostics.Location = new System.Drawing.Point(510, 102);
            this.btnDiagnostics.Margin = new System.Windows.Forms.Padding(4);
            this.btnDiagnostics.Name = "btnDiagnostics";
            this.btnDiagnostics.Size = new System.Drawing.Size(160, 89);
            this.btnDiagnostics.TabIndex = 8;
            this.btnDiagnostics.Text = "🔧 Diagnostics";
            this.btnDiagnostics.UseVisualStyleBackColor = false;
            // 
            // btnEmergencyStop
            // 
            this.btnEmergencyStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnEmergencyStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmergencyStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmergencyStop.ForeColor = System.Drawing.Color.White;
            this.btnEmergencyStop.Location = new System.Drawing.Point(678, 102);
            this.btnEmergencyStop.Margin = new System.Windows.Forms.Padding(4);
            this.btnEmergencyStop.Name = "btnEmergencyStop";
            this.btnEmergencyStop.Size = new System.Drawing.Size(161, 89);
            this.btnEmergencyStop.TabIndex = 9;
            this.btnEmergencyStop.Text = "🛑 E-STOP";
            this.btnEmergencyStop.UseVisualStyleBackColor = false;
            // 
            // OperationPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.Controls.Add(this.root);
            this.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.Name = "OperationPage";
            this.Size = new System.Drawing.Size(1730, 848);
            this.root.ResumeLayout(false);
            this.right.ResumeLayout(false);
            this.gbMr.ResumeLayout(false);
            this.mrTable.ResumeLayout(false);
            this.mrTable.PerformLayout();
            this.gbRobot.ResumeLayout(false);
            this.robotTable.ResumeLayout(false);
            this.robotTable.PerformLayout();
            this.bufferSlots.ResumeLayout(false);
            this.gbOpStep.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpStep)).EndInit();
            this.tabs.ResumeLayout(false);
            this.pageButtons.ResumeLayout(false);
            this.buttonGrid.ResumeLayout(false);
            this.ResumeLayout(false);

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
        internal System.Windows.Forms.Button btnNavigation, btnInterrupt, btnDispatch, btnCycle, btnMRDetail, btnCharging, btnManualMove, btnCamera, btnDiagnostics, btnEmergencyStop;
    }
}
