namespace AML
{
    partial class TS_E84
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.E84Group = new System.Windows.Forms.GroupBox();
            this.lblHoAvbl = new System.Windows.Forms.Label();
            this.panGeneral = new System.Windows.Forms.Panel();
            this.labelUnload = new System.Windows.Forms.Label();
            this.CB_Station = new System.Windows.Forms.ComboBox();
            this.CB_LoadStation = new System.Windows.Forms.ComboBox();
            this.labelLoad = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.SendE84Command = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.E84Command = new System.Windows.Forms.ComboBox();
            this.tmrStatus = new System.Windows.Forms.Timer(this.components);
            this.E84Group.SuspendLayout();
            this.panGeneral.SuspendLayout();
            this.SuspendLayout();
            // 
            // E84Group
            // 
            this.E84Group.Controls.Add(this.lblHoAvbl);
            this.E84Group.Controls.Add(this.panGeneral);
            this.E84Group.Controls.Add(this.label5);
            this.E84Group.Controls.Add(this.label14);
            this.E84Group.Controls.Add(this.SendE84Command);
            this.E84Group.Controls.Add(this.label4);
            this.E84Group.Controls.Add(this.E84Command);
            this.E84Group.Location = new System.Drawing.Point(10, 4);
            this.E84Group.Name = "E84Group";
            this.E84Group.Size = new System.Drawing.Size(330, 290);
            this.E84Group.TabIndex = 29;
            this.E84Group.TabStop = false;
            // 
            // lblHoAvbl
            // 
            this.lblHoAvbl.BackColor = System.Drawing.Color.Gray;
            this.lblHoAvbl.Font = new System.Drawing.Font("新細明體", 12F);
            this.lblHoAvbl.ForeColor = System.Drawing.Color.White;
            this.lblHoAvbl.Location = new System.Drawing.Point(10, 245);
            this.lblHoAvbl.Name = "lblHoAvbl";
            this.lblHoAvbl.Size = new System.Drawing.Size(300, 28);
            this.lblHoAvbl.TabIndex = 106;
            this.lblHoAvbl.Text = "HO_AVBL";
            this.lblHoAvbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panGeneral
            // 
            this.panGeneral.Controls.Add(this.labelUnload);
            this.panGeneral.Controls.Add(this.CB_Station);
            this.panGeneral.Controls.Add(this.CB_LoadStation);
            this.panGeneral.Controls.Add(this.labelLoad);
            this.panGeneral.Location = new System.Drawing.Point(3, 109);
            this.panGeneral.Margin = new System.Windows.Forms.Padding(1);
            this.panGeneral.Name = "panGeneral";
            this.panGeneral.Size = new System.Drawing.Size(327, 63);
            this.panGeneral.TabIndex = 105;
            // 
            // labelUnload
            // 
            this.labelUnload.AutoSize = true;
            this.labelUnload.Font = new System.Drawing.Font("新細明體", 12F);
            this.labelUnload.Location = new System.Drawing.Point(7, 7);
            this.labelUnload.Name = "labelUnload";
            this.labelUnload.Size = new System.Drawing.Size(58, 16);
            this.labelUnload.TabIndex = 100;
            this.labelUnload.Text = "Station";
            // 
            // CB_Station
            // 
            this.CB_Station.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Station.Font = new System.Drawing.Font("新細明體", 12F);
            this.CB_Station.FormattingEnabled = true;
            this.CB_Station.Location = new System.Drawing.Point(7, 27);
            this.CB_Station.Name = "CB_Station";
            this.CB_Station.Size = new System.Drawing.Size(140, 24);
            this.CB_Station.TabIndex = 102;
            // 
            // CB_LoadStation
            // 
            this.CB_LoadStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_LoadStation.Font = new System.Drawing.Font("新細明體", 12F);
            this.CB_LoadStation.FormattingEnabled = true;
            this.CB_LoadStation.Location = new System.Drawing.Point(167, 27);
            this.CB_LoadStation.Name = "CB_LoadStation";
            this.CB_LoadStation.Size = new System.Drawing.Size(140, 24);
            this.CB_LoadStation.TabIndex = 101;
            // 
            // labelLoad
            // 
            this.labelLoad.AutoSize = true;
            this.labelLoad.Font = new System.Drawing.Font("新細明體", 12F);
            this.labelLoad.Location = new System.Drawing.Point(167, 7);
            this.labelLoad.Name = "labelLoad";
            this.labelLoad.Size = new System.Drawing.Size(90, 16);
            this.labelLoad.TabIndex = 99;
            this.labelLoad.Text = "Load Stn";
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(8, 187);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(305, 3);
            this.label5.TabIndex = 36;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.Black;
            this.label14.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label14.ForeColor = System.Drawing.Color.Yellow;
            this.label14.Location = new System.Drawing.Point(10, 19);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(300, 34);
            this.label14.TabIndex = 29;
            this.label14.Text = "E84 Command";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SendE84Command
            // 
            this.SendE84Command.Enabled = false;
            this.SendE84Command.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.SendE84Command.Location = new System.Drawing.Point(10, 200);
            this.SendE84Command.Margin = new System.Windows.Forms.Padding(4);
            this.SendE84Command.Name = "SendE84Command";
            this.SendE84Command.Size = new System.Drawing.Size(300, 39);
            this.SendE84Command.TabIndex = 19;
            this.SendE84Command.Text = "Send Command";
            this.SendE84Command.UseVisualStyleBackColor = true;
            this.SendE84Command.Click += new System.EventHandler(this.SendE84Command_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F);
            this.label4.Location = new System.Drawing.Point(10, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 16);
            this.label4.TabIndex = 23;
            this.label4.Text = "Command Function";
            // 
            // E84Command
            // 
            this.E84Command.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.E84Command.Font = new System.Drawing.Font("新細明體", 12F);
            this.E84Command.FormattingEnabled = true;
            this.E84Command.Location = new System.Drawing.Point(10, 81);
            this.E84Command.Name = "E84Command";
            this.E84Command.Size = new System.Drawing.Size(300, 24);
            this.E84Command.TabIndex = 27;
            this.E84Command.SelectedIndexChanged += new System.EventHandler(this.E84Command_SelectedIndexChanged);
            // 
            // tmrStatus
            // 
            this.tmrStatus.Interval = 500;
            this.tmrStatus.Tick += new System.EventHandler(this.tmrStatus_Tick);
            // 
            // TS_E84
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(351, 300);
            this.Controls.Add(this.E84Group);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Location = new System.Drawing.Point(800, 300);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TS_E84";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "E84 trouble shooting";
            this.TopMost = true;
            this.VisibleChanged += new System.EventHandler(this.TS_E84_VisibleChanged);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TS_E84_FormClosing);
            this.E84Group.ResumeLayout(false);
            this.E84Group.PerformLayout();
            this.panGeneral.ResumeLayout(false);
            this.panGeneral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox E84Group;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button SendE84Command;
        private System.Windows.Forms.ComboBox E84Command;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panGeneral;
        private System.Windows.Forms.Label labelUnload;
        private System.Windows.Forms.ComboBox CB_Station;
        private System.Windows.Forms.ComboBox CB_LoadStation;
        private System.Windows.Forms.Label labelLoad;
        private System.Windows.Forms.Label lblHoAvbl;
        private System.Windows.Forms.Timer tmrStatus;
    }
}
