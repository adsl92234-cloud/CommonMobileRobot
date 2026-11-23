namespace AML
{
    partial class TS_UR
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
            this.URGroup = new System.Windows.Forms.GroupBox();
            this.panGeneral = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.CB_Slot = new System.Windows.Forms.ComboBox();
            this.CB_Target = new System.Windows.Forms.ComboBox();
            this.label40 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.SendURCommand = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.URCommand = new System.Windows.Forms.ComboBox();
            this.URGroup.SuspendLayout();
            this.panGeneral.SuspendLayout();
            this.SuspendLayout();
            // 
            // URGroup
            // 
            this.URGroup.Controls.Add(this.panGeneral);
            this.URGroup.Controls.Add(this.label5);
            this.URGroup.Controls.Add(this.label14);
            this.URGroup.Controls.Add(this.SendURCommand);
            this.URGroup.Controls.Add(this.label4);
            this.URGroup.Controls.Add(this.URCommand);
            this.URGroup.Location = new System.Drawing.Point(10, 4);
            this.URGroup.Name = "URGroup";
            this.URGroup.Size = new System.Drawing.Size(330, 250);
            this.URGroup.TabIndex = 29;
            this.URGroup.TabStop = false;
            // 
            // panGeneral
            // 
            this.panGeneral.Controls.Add(this.label10);
            this.panGeneral.Controls.Add(this.CB_Slot);
            this.panGeneral.Controls.Add(this.CB_Target);
            this.panGeneral.Controls.Add(this.label40);
            this.panGeneral.Location = new System.Drawing.Point(3, 109);
            this.panGeneral.Margin = new System.Windows.Forms.Padding(1);
            this.panGeneral.Name = "panGeneral";
            this.panGeneral.Size = new System.Drawing.Size(327, 63);
            this.panGeneral.TabIndex = 105;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("新細明體", 12F);
            this.label10.Location = new System.Drawing.Point(7, 7);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 16);
            this.label10.TabIndex = 100;
            this.label10.Text = "Target";
            // 
            // CB_Slot
            // 
            this.CB_Slot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Slot.Font = new System.Drawing.Font("新細明體", 12F);
            this.CB_Slot.FormattingEnabled = true;
            this.CB_Slot.Location = new System.Drawing.Point(167, 27);
            this.CB_Slot.Name = "CB_Slot";
            this.CB_Slot.Size = new System.Drawing.Size(140, 24);
            this.CB_Slot.TabIndex = 101;
            // 
            // CB_Target
            // 
            this.CB_Target.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Target.Font = new System.Drawing.Font("新細明體", 12F);
            this.CB_Target.FormattingEnabled = true;
            this.CB_Target.Location = new System.Drawing.Point(7, 27);
            this.CB_Target.Name = "CB_Target";
            this.CB_Target.Size = new System.Drawing.Size(140, 24);
            this.CB_Target.TabIndex = 102;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Font = new System.Drawing.Font("新細明體", 12F);
            this.label40.Location = new System.Drawing.Point(167, 7);
            this.label40.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(34, 16);
            this.label40.TabIndex = 99;
            this.label40.Text = "Slot";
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
            this.label14.Text = "UR Command";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SendURCommand
            // 
            this.SendURCommand.Enabled = false;
            this.SendURCommand.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.SendURCommand.Location = new System.Drawing.Point(10, 200);
            this.SendURCommand.Margin = new System.Windows.Forms.Padding(4);
            this.SendURCommand.Name = "SendURCommand";
            this.SendURCommand.Size = new System.Drawing.Size(300, 39);
            this.SendURCommand.TabIndex = 19;
            this.SendURCommand.Text = "Send Command";
            this.SendURCommand.UseVisualStyleBackColor = true;
            this.SendURCommand.Click += new System.EventHandler(this.SendURCommand_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F);
            this.label4.Location = new System.Drawing.Point(10, 60);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 16);
            this.label4.TabIndex = 23;
            this.label4.Text = "Command Function";
            // 
            // URCommand
            // 
            this.URCommand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.URCommand.Font = new System.Drawing.Font("新細明體", 12F);
            this.URCommand.FormattingEnabled = true;
            this.URCommand.Location = new System.Drawing.Point(10, 81);
            this.URCommand.Name = "URCommand";
            this.URCommand.Size = new System.Drawing.Size(300, 24);
            this.URCommand.TabIndex = 27;
            this.URCommand.SelectedIndexChanged += new System.EventHandler(this.URCommand_SelectedIndexChanged);
            // 
            // TS_UR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(351, 260);
            this.Controls.Add(this.URGroup);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Location = new System.Drawing.Point(800, 300);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TS_UR";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "UR trouble shooting";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TS_UR_FormClosing);
            this.URGroup.ResumeLayout(false);
            this.URGroup.PerformLayout();
            this.panGeneral.ResumeLayout(false);
            this.panGeneral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox URGroup;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button SendURCommand;
        private System.Windows.Forms.ComboBox URCommand;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panGeneral;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox CB_Slot;
        private System.Windows.Forms.ComboBox CB_Target;
        private System.Windows.Forms.Label label40;
    }
}
