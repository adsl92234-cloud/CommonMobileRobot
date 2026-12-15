namespace AML
{
    partial class TS_MR_Buffer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.BufferGroup = new System.Windows.Forms.GroupBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.CB_State = new System.Windows.Forms.ComboBox();
            this.lblSlot = new System.Windows.Forms.Label();
            this.CB_Slot = new System.Windows.Forms.ComboBox();
            this.lblCarrierId = new System.Windows.Forms.Label();
            this.txtCarrierId = new System.Windows.Forms.TextBox();
            this.lblFeederId = new System.Windows.Forms.Label();
            this.txtFeederId = new System.Windows.Forms.TextBox();
            this.separator = new System.Windows.Forms.Label();
            this.SendCommand = new System.Windows.Forms.Button();
            this.BufferGroup.SuspendLayout();
            this.SuspendLayout();
            //
            // BufferGroup
            //
            this.BufferGroup.Controls.Add(this.lblTitle);
            this.BufferGroup.Controls.Add(this.lblState);
            this.BufferGroup.Controls.Add(this.CB_State);
            this.BufferGroup.Controls.Add(this.lblSlot);
            this.BufferGroup.Controls.Add(this.CB_Slot);
            this.BufferGroup.Controls.Add(this.lblCarrierId);
            this.BufferGroup.Controls.Add(this.txtCarrierId);
            this.BufferGroup.Controls.Add(this.lblFeederId);
            this.BufferGroup.Controls.Add(this.txtFeederId);
            this.BufferGroup.Controls.Add(this.separator);
            this.BufferGroup.Controls.Add(this.SendCommand);
            this.BufferGroup.Location = new System.Drawing.Point(10, 4);
            this.BufferGroup.Name = "BufferGroup";
            this.BufferGroup.Size = new System.Drawing.Size(330, 350);
            this.BufferGroup.TabIndex = 0;
            this.BufferGroup.TabStop = false;
            //
            // lblTitle
            //
            this.lblTitle.BackColor = System.Drawing.Color.Black;
            this.lblTitle.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTitle.ForeColor = System.Drawing.Color.Yellow;
            this.lblTitle.Location = new System.Drawing.Point(10, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 34);
            this.lblTitle.Text = "MR Buffer Command";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblState
            //
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("新細明體", 12F);
            this.lblState.Location = new System.Drawing.Point(10, 60);
            this.lblState.Name = "lblState";
            this.lblState.Text = "Command Function";
            //
            // CB_State
            //
            this.CB_State.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_State.Font = new System.Drawing.Font("新細明體", 12F);
            this.CB_State.FormattingEnabled = true;
            this.CB_State.Items.AddRange(new object[] { "設為有料", "設為空", "設為未知" });
            this.CB_State.Location = new System.Drawing.Point(10, 81);
            this.CB_State.Name = "CB_State";
            this.CB_State.Size = new System.Drawing.Size(300, 24);
            this.CB_State.TabIndex = 0;
            this.CB_State.SelectedIndexChanged += new System.EventHandler(this.SelectionChanged);
            //
            // lblSlot
            //
            this.lblSlot.AutoSize = true;
            this.lblSlot.Font = new System.Drawing.Font("新細明體", 12F);
            this.lblSlot.Location = new System.Drawing.Point(10, 116);
            this.lblSlot.Name = "lblSlot";
            this.lblSlot.Text = "Buffer Slot";
            //
            // CB_Slot
            //
            this.CB_Slot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Slot.Font = new System.Drawing.Font("新細明體", 12F);
            this.CB_Slot.FormattingEnabled = true;
            this.CB_Slot.Location = new System.Drawing.Point(10, 136);
            this.CB_Slot.Name = "CB_Slot";
            this.CB_Slot.Size = new System.Drawing.Size(140, 24);
            this.CB_Slot.TabIndex = 1;
            this.CB_Slot.SelectedIndexChanged += new System.EventHandler(this.SelectionChanged);
            this.CB_Slot.SelectedIndexChanged += new System.EventHandler(this.SlotChanged);
            //
            // carrier_id / feeder_id
            //
            this.lblCarrierId.AutoSize = true;
            this.lblCarrierId.Font = new System.Drawing.Font("新細明體", 12F);
            this.lblCarrierId.Location = new System.Drawing.Point(10, 172);
            this.lblCarrierId.Name = "lblCarrierId";
            this.lblCarrierId.Text = "carrier_id";
            this.txtCarrierId.Location = new System.Drawing.Point(10, 190);
            this.txtCarrierId.Name = "txtCarrierId";
            this.txtCarrierId.MaxLength = 64;
            this.txtCarrierId.Size = new System.Drawing.Size(300, 22);
            this.txtCarrierId.TabIndex = 2;
            this.lblFeederId.AutoSize = true;
            this.lblFeederId.Font = new System.Drawing.Font("新細明體", 12F);
            this.lblFeederId.Location = new System.Drawing.Point(10, 222);
            this.lblFeederId.Name = "lblFeederId";
            this.lblFeederId.Text = "feeder_id";
            this.txtFeederId.Location = new System.Drawing.Point(10, 240);
            this.txtFeederId.Name = "txtFeederId";
            this.txtFeederId.MaxLength = 64;
            this.txtFeederId.Size = new System.Drawing.Size(300, 22);
            this.txtFeederId.TabIndex = 3;
            //
            // separator
            //
            this.separator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.separator.Location = new System.Drawing.Point(8, 287);
            this.separator.Name = "separator";
            this.separator.Size = new System.Drawing.Size(305, 3);
            //
            // SendCommand
            //
            this.SendCommand.Enabled = false;
            this.SendCommand.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.SendCommand.Location = new System.Drawing.Point(10, 300);
            this.SendCommand.Name = "SendCommand";
            this.SendCommand.Size = new System.Drawing.Size(300, 39);
            this.SendCommand.TabIndex = 4;
            this.SendCommand.Text = "Send Command";
            this.SendCommand.UseVisualStyleBackColor = true;
            this.SendCommand.Click += new System.EventHandler(this.SendCommand_Click);
            //
            // TS_MR_Buffer
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(351, 360);
            this.Controls.Add(this.BufferGroup);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Location = new System.Drawing.Point(800, 300);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TS_MR_Buffer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "MR Buffer trouble shooting";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TS_MR_Buffer_FormClosing);
            this.BufferGroup.ResumeLayout(false);
            this.BufferGroup.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox BufferGroup;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.ComboBox CB_State;
        private System.Windows.Forms.Label lblSlot;
        private System.Windows.Forms.ComboBox CB_Slot;
        private System.Windows.Forms.Label lblCarrierId;
        private System.Windows.Forms.TextBox txtCarrierId;
        private System.Windows.Forms.Label lblFeederId;
        private System.Windows.Forms.TextBox txtFeederId;
        private System.Windows.Forms.Label separator;
        private System.Windows.Forms.Button SendCommand;
    }
}
