namespace AML
{
    partial class AlarmPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlarmPage));
            this.ClearAlarmBtn = new System.Windows.Forms.Button();
            this.SelectAll = new System.Windows.Forms.CheckBox();
            this.BuzzerOffBtn = new System.Windows.Forms.Button();
            this.AlarmSplit = new System.Windows.Forms.SplitContainer();
            this.label1 = new System.Windows.Forms.Label();
            this.ClearSplit = new System.Windows.Forms.SplitContainer();
            this.AlarmList = new System.Windows.Forms.ListView();
            this.ColumnTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnMessage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.AlarmSplit)).BeginInit();
            this.AlarmSplit.Panel1.SuspendLayout();
            this.AlarmSplit.Panel2.SuspendLayout();
            this.AlarmSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ClearSplit)).BeginInit();
            this.ClearSplit.Panel1.SuspendLayout();
            this.ClearSplit.Panel2.SuspendLayout();
            this.ClearSplit.SuspendLayout();
            this.SuspendLayout();
            // 
            // ClearAlarmBtn
            // 
            this.ClearAlarmBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.ClearAlarmBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClearAlarmBtn.Enabled = false;
            this.ClearAlarmBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ClearAlarmBtn.Location = new System.Drawing.Point(0, 0);
            this.ClearAlarmBtn.Name = "ClearAlarmBtn";
            this.ClearAlarmBtn.Size = new System.Drawing.Size(541, 25);
            this.ClearAlarmBtn.TabIndex = 1;
            this.ClearAlarmBtn.Text = "Clear Alarm";
            this.ClearAlarmBtn.UseVisualStyleBackColor = false;
            // 
            // SelectAll
            // 
            this.SelectAll.AutoSize = true;
            this.SelectAll.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.SelectAll.Location = new System.Drawing.Point(3, 10);
            this.SelectAll.Name = "SelectAll";
            this.SelectAll.Size = new System.Drawing.Size(96, 24);
            this.SelectAll.TabIndex = 2;
            this.SelectAll.Text = "Select All";
            this.SelectAll.UseVisualStyleBackColor = true;
            this.SelectAll.CheckedChanged += new System.EventHandler(this.SelectAll_CheckedChanged);
            // 
            // BuzzerOffBtn
            // 
            this.BuzzerOffBtn.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.BuzzerOffBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BuzzerOffBtn.BackgroundImage")));
            this.BuzzerOffBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.BuzzerOffBtn.Enabled = false;
            this.BuzzerOffBtn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.BuzzerOffBtn.Location = new System.Drawing.Point(416, 1);
            this.BuzzerOffBtn.Name = "BuzzerOffBtn";
            this.BuzzerOffBtn.Size = new System.Drawing.Size(124, 43);
            this.BuzzerOffBtn.TabIndex = 3;
            this.BuzzerOffBtn.Text = "     Buzzer Off";
            this.BuzzerOffBtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BuzzerOffBtn.UseVisualStyleBackColor = true;
            this.BuzzerOffBtn.Visible = false;
            // 
            // AlarmSplit
            // 
            this.AlarmSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AlarmSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.AlarmSplit.IsSplitterFixed = true;
            this.AlarmSplit.Location = new System.Drawing.Point(0, 0);
            this.AlarmSplit.Name = "AlarmSplit";
            this.AlarmSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // AlarmSplit.Panel1
            // 
            this.AlarmSplit.Panel1.Controls.Add(this.label1);
            this.AlarmSplit.Panel1.Controls.Add(this.SelectAll);
            this.AlarmSplit.Panel1.Controls.Add(this.BuzzerOffBtn);
            // 
            // AlarmSplit.Panel2
            // 
            this.AlarmSplit.Panel2.Controls.Add(this.ClearSplit);
            this.AlarmSplit.Size = new System.Drawing.Size(541, 330);
            this.AlarmSplit.SplitterDistance = 44;
            this.AlarmSplit.SplitterWidth = 2;
            this.AlarmSplit.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(187, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "請工程師登入";
            // 
            // ClearSplit
            // 
            this.ClearSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClearSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.ClearSplit.IsSplitterFixed = true;
            this.ClearSplit.Location = new System.Drawing.Point(0, 0);
            this.ClearSplit.Name = "ClearSplit";
            this.ClearSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // ClearSplit.Panel1
            // 
            this.ClearSplit.Panel1.Controls.Add(this.AlarmList);
            // 
            // ClearSplit.Panel2
            // 
            this.ClearSplit.Panel2.Controls.Add(this.ClearAlarmBtn);
            this.ClearSplit.Size = new System.Drawing.Size(541, 284);
            this.ClearSplit.SplitterDistance = 257;
            this.ClearSplit.SplitterWidth = 2;
            this.ClearSplit.TabIndex = 0;
            // 
            // AlarmList
            // 
            this.AlarmList.AutoArrange = false;
            this.AlarmList.CheckBoxes = true;
            this.AlarmList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColumnTime,
            this.ColumnCode,
            this.ColumnMessage});
            this.AlarmList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AlarmList.ForeColor = System.Drawing.Color.Red;
            this.AlarmList.FullRowSelect = true;
            this.AlarmList.GridLines = true;
            this.AlarmList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.AlarmList.Location = new System.Drawing.Point(0, 0);
            this.AlarmList.Name = "AlarmList";
            this.AlarmList.Size = new System.Drawing.Size(541, 257);
            this.AlarmList.TabIndex = 1;
            this.AlarmList.UseCompatibleStateImageBehavior = false;
            this.AlarmList.View = System.Windows.Forms.View.Details;
            // 
            // ColumnTime
            // 
            this.ColumnTime.Text = "Time";
            this.ColumnTime.Width = 119;
            // 
            // ColumnCode
            // 
            this.ColumnCode.Text = "Code";
            this.ColumnCode.Width = 70;
            // 
            // ColumnMessage
            // 
            this.ColumnMessage.Text = "Alarm Text";
            this.ColumnMessage.Width = 351;
            // 
            // AlarmPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(541, 330);
            this.ControlBox = false;
            this.Controls.Add(this.AlarmSplit);
            this.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AlarmPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alarm List";
            this.TopMost = true;
            this.AlarmSplit.Panel1.ResumeLayout(false);
            this.AlarmSplit.Panel1.PerformLayout();
            this.AlarmSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AlarmSplit)).EndInit();
            this.AlarmSplit.ResumeLayout(false);
            this.ClearSplit.Panel1.ResumeLayout(false);
            this.ClearSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ClearSplit)).EndInit();
            this.ClearSplit.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CheckBox SelectAll;
        public System.Windows.Forms.Button ClearAlarmBtn;
        public System.Windows.Forms.Button BuzzerOffBtn;
        private System.Windows.Forms.SplitContainer AlarmSplit;
        private System.Windows.Forms.SplitContainer ClearSplit;
        private System.Windows.Forms.ListView AlarmList;
        private System.Windows.Forms.ColumnHeader ColumnTime;
        private System.Windows.Forms.ColumnHeader ColumnCode;
        private System.Windows.Forms.ColumnHeader ColumnMessage;
        private System.Windows.Forms.Label label1;
    }
}