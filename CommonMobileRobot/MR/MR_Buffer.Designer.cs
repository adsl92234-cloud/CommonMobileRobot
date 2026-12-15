namespace MobileRobot
{
    partial class MR_Buffer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (CommandForm != null)
                    CommandForm.Dispose();
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnCommand = new System.Windows.Forms.Button();
            this.picBuffer1 = new System.Windows.Forms.PictureBox();
            this.picBuffer2 = new System.Windows.Forms.PictureBox();
            this.picBuffer3 = new System.Windows.Forms.PictureBox();
            this.picBuffer4 = new System.Windows.Forms.PictureBox();
            this.lblBuffer1 = new System.Windows.Forms.Label();
            this.lblBuffer2 = new System.Windows.Forms.Label();
            this.lblBuffer3 = new System.Windows.Forms.Label();
            this.lblBuffer4 = new System.Windows.Forms.Label();
            this.lblCarrierId = new System.Windows.Forms.Label();
            this.lblFeederId = new System.Windows.Forms.Label();
            this.txtCarrier1 = new System.Windows.Forms.TextBox();
            this.txtCarrier2 = new System.Windows.Forms.TextBox();
            this.txtCarrier3 = new System.Windows.Forms.TextBox();
            this.txtCarrier4 = new System.Windows.Forms.TextBox();
            this.txtFeeder1 = new System.Windows.Forms.TextBox();
            this.txtFeeder2 = new System.Windows.Forms.TextBox();
            this.txtFeeder3 = new System.Windows.Forms.TextBox();
            this.txtFeeder4 = new System.Windows.Forms.TextBox();
            this.identityToolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer4)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCommand
            // 
            this.btnCommand.Location = new System.Drawing.Point(5, 3);
            this.btnCommand.Name = "btnCommand";
            this.btnCommand.Size = new System.Drawing.Size(130, 32);
            this.btnCommand.TabIndex = 8;
            this.btnCommand.Text = "Command";
            this.btnCommand.UseVisualStyleBackColor = true;
            this.btnCommand.Click += new System.EventHandler(this.btnCommand_Click);
            // 
            // picBuffer1
            // 
            this.picBuffer1.Image = global::CommonMobileRobot.Properties.Resources.MR_BufferUnknown;
            this.picBuffer1.Location = new System.Drawing.Point(5, 40);
            this.picBuffer1.Name = "picBuffer1";
            this.picBuffer1.Size = new System.Drawing.Size(115, 195);
            this.picBuffer1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuffer1.TabIndex = 0;
            this.picBuffer1.TabStop = false;
            this.picBuffer1.Tag = "1";
            // 
            // picBuffer2
            // 
            this.picBuffer2.Image = global::CommonMobileRobot.Properties.Resources.MR_BufferUnknown;
            this.picBuffer2.Location = new System.Drawing.Point(127, 40);
            this.picBuffer2.Name = "picBuffer2";
            this.picBuffer2.Size = new System.Drawing.Size(115, 195);
            this.picBuffer2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuffer2.TabIndex = 1;
            this.picBuffer2.TabStop = false;
            this.picBuffer2.Tag = "2";
            // 
            // picBuffer3
            // 
            this.picBuffer3.Image = global::CommonMobileRobot.Properties.Resources.MR_BufferUnknown;
            this.picBuffer3.Location = new System.Drawing.Point(249, 40);
            this.picBuffer3.Name = "picBuffer3";
            this.picBuffer3.Size = new System.Drawing.Size(115, 195);
            this.picBuffer3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuffer3.TabIndex = 2;
            this.picBuffer3.TabStop = false;
            this.picBuffer3.Tag = "3";
            // 
            // picBuffer4
            // 
            this.picBuffer4.Image = global::CommonMobileRobot.Properties.Resources.MR_BufferUnknown;
            this.picBuffer4.Location = new System.Drawing.Point(371, 40);
            this.picBuffer4.Name = "picBuffer4";
            this.picBuffer4.Size = new System.Drawing.Size(115, 195);
            this.picBuffer4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuffer4.TabIndex = 3;
            this.picBuffer4.TabStop = false;
            this.picBuffer4.Tag = "4";
            // 
            // lblBuffer1
            // 
            this.lblBuffer1.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblBuffer1.Location = new System.Drawing.Point(5, 235);
            this.lblBuffer1.Name = "lblBuffer1";
            this.lblBuffer1.Size = new System.Drawing.Size(115, 30);
            this.lblBuffer1.TabIndex = 4;
            this.lblBuffer1.Tag = "1";
            this.lblBuffer1.Text = "Buffer1 未知";
            this.lblBuffer1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuffer2
            // 
            this.lblBuffer2.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblBuffer2.Location = new System.Drawing.Point(127, 235);
            this.lblBuffer2.Name = "lblBuffer2";
            this.lblBuffer2.Size = new System.Drawing.Size(115, 30);
            this.lblBuffer2.TabIndex = 5;
            this.lblBuffer2.Tag = "2";
            this.lblBuffer2.Text = "Buffer2 未知";
            this.lblBuffer2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuffer3
            // 
            this.lblBuffer3.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblBuffer3.Location = new System.Drawing.Point(249, 235);
            this.lblBuffer3.Name = "lblBuffer3";
            this.lblBuffer3.Size = new System.Drawing.Size(115, 30);
            this.lblBuffer3.TabIndex = 6;
            this.lblBuffer3.Tag = "3";
            this.lblBuffer3.Text = "Buffer3 未知";
            this.lblBuffer3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuffer4
            // 
            this.lblBuffer4.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblBuffer4.Location = new System.Drawing.Point(371, 235);
            this.lblBuffer4.Name = "lblBuffer4";
            this.lblBuffer4.Size = new System.Drawing.Size(115, 30);
            this.lblBuffer4.TabIndex = 7;
            this.lblBuffer4.Tag = "4";
            this.lblBuffer4.Text = "Buffer4 未知";
            this.lblBuffer4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCarrierId
            // 
            this.lblCarrierId.AutoSize = true;
            this.lblCarrierId.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblCarrierId.Location = new System.Drawing.Point(5, 265);
            this.lblCarrierId.Name = "lblCarrierId";
            this.lblCarrierId.Size = new System.Drawing.Size(58, 16);
            this.lblCarrierId.TabIndex = 0;
            this.lblCarrierId.Text = "carrier_id";
            // 
            // lblFeederId
            // 
            this.lblFeederId.AutoSize = true;
            this.lblFeederId.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblFeederId.Location = new System.Drawing.Point(5, 305);
            this.lblFeederId.Name = "lblFeederId";
            this.lblFeederId.Size = new System.Drawing.Size(60, 16);
            this.lblFeederId.TabIndex = 1;
            this.lblFeederId.Text = "feeder_id";
            // 
            // txtCarrier1
            // 
            this.txtCarrier1.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtCarrier1.Location = new System.Drawing.Point(5, 282);
            this.txtCarrier1.Name = "txtCarrier1";
            this.txtCarrier1.ReadOnly = true;
            this.txtCarrier1.Size = new System.Drawing.Size(115, 22);
            this.txtCarrier1.TabIndex = 2;
            this.txtCarrier1.TabStop = false;
            // 
            // txtCarrier2
            // 
            this.txtCarrier2.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtCarrier2.Location = new System.Drawing.Point(127, 282);
            this.txtCarrier2.Name = "txtCarrier2";
            this.txtCarrier2.ReadOnly = true;
            this.txtCarrier2.Size = new System.Drawing.Size(115, 22);
            this.txtCarrier2.TabIndex = 3;
            this.txtCarrier2.TabStop = false;
            // 
            // txtCarrier3
            // 
            this.txtCarrier3.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtCarrier3.Location = new System.Drawing.Point(249, 282);
            this.txtCarrier3.Name = "txtCarrier3";
            this.txtCarrier3.ReadOnly = true;
            this.txtCarrier3.Size = new System.Drawing.Size(115, 22);
            this.txtCarrier3.TabIndex = 4;
            this.txtCarrier3.TabStop = false;
            // 
            // txtCarrier4
            // 
            this.txtCarrier4.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtCarrier4.Location = new System.Drawing.Point(371, 282);
            this.txtCarrier4.Name = "txtCarrier4";
            this.txtCarrier4.ReadOnly = true;
            this.txtCarrier4.Size = new System.Drawing.Size(115, 22);
            this.txtCarrier4.TabIndex = 5;
            this.txtCarrier4.TabStop = false;
            // 
            // txtFeeder1
            // 
            this.txtFeeder1.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtFeeder1.Location = new System.Drawing.Point(5, 322);
            this.txtFeeder1.Name = "txtFeeder1";
            this.txtFeeder1.ReadOnly = true;
            this.txtFeeder1.Size = new System.Drawing.Size(115, 22);
            this.txtFeeder1.TabIndex = 6;
            this.txtFeeder1.TabStop = false;
            // 
            // txtFeeder2
            // 
            this.txtFeeder2.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtFeeder2.Location = new System.Drawing.Point(127, 322);
            this.txtFeeder2.Name = "txtFeeder2";
            this.txtFeeder2.ReadOnly = true;
            this.txtFeeder2.Size = new System.Drawing.Size(115, 22);
            this.txtFeeder2.TabIndex = 7;
            this.txtFeeder2.TabStop = false;
            // 
            // txtFeeder3
            // 
            this.txtFeeder3.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtFeeder3.Location = new System.Drawing.Point(249, 322);
            this.txtFeeder3.Name = "txtFeeder3";
            this.txtFeeder3.ReadOnly = true;
            this.txtFeeder3.Size = new System.Drawing.Size(115, 22);
            this.txtFeeder3.TabIndex = 8;
            this.txtFeeder3.TabStop = false;
            // 
            // txtFeeder4
            // 
            this.txtFeeder4.Font = new System.Drawing.Font("新細明體", 9F);
            this.txtFeeder4.Location = new System.Drawing.Point(371, 322);
            this.txtFeeder4.Name = "txtFeeder4";
            this.txtFeeder4.ReadOnly = true;
            this.txtFeeder4.Size = new System.Drawing.Size(115, 22);
            this.txtFeeder4.TabIndex = 9;
            this.txtFeeder4.TabStop = false;
            // 
            // MR_Buffer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblCarrierId);
            this.Controls.Add(this.lblFeederId);
            this.Controls.Add(this.txtCarrier1);
            this.Controls.Add(this.txtCarrier2);
            this.Controls.Add(this.txtCarrier3);
            this.Controls.Add(this.txtCarrier4);
            this.Controls.Add(this.txtFeeder1);
            this.Controls.Add(this.txtFeeder2);
            this.Controls.Add(this.txtFeeder3);
            this.Controls.Add(this.txtFeeder4);
            this.Controls.Add(this.btnCommand);
            this.Controls.Add(this.picBuffer1);
            this.Controls.Add(this.picBuffer2);
            this.Controls.Add(this.picBuffer3);
            this.Controls.Add(this.picBuffer4);
            this.Controls.Add(this.lblBuffer1);
            this.Controls.Add(this.lblBuffer2);
            this.Controls.Add(this.lblBuffer3);
            this.Controls.Add(this.lblBuffer4);
            this.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "MR_Buffer";
            this.Size = new System.Drawing.Size(492, 347);
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuffer4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picBuffer1;
        private System.Windows.Forms.PictureBox picBuffer2;
        private System.Windows.Forms.PictureBox picBuffer3;
        private System.Windows.Forms.PictureBox picBuffer4;
        private System.Windows.Forms.Label lblBuffer1;
        private System.Windows.Forms.Label lblBuffer2;
        private System.Windows.Forms.Label lblBuffer3;
        private System.Windows.Forms.Label lblBuffer4;
        private System.Windows.Forms.Label lblCarrierId;
        private System.Windows.Forms.Label lblFeederId;
        private System.Windows.Forms.TextBox txtCarrier1;
        private System.Windows.Forms.TextBox txtCarrier2;
        private System.Windows.Forms.TextBox txtCarrier3;
        private System.Windows.Forms.TextBox txtCarrier4;
        private System.Windows.Forms.TextBox txtFeeder1;
        private System.Windows.Forms.TextBox txtFeeder2;
        private System.Windows.Forms.TextBox txtFeeder3;
        private System.Windows.Forms.TextBox txtFeeder4;
        private System.Windows.Forms.ToolTip identityToolTip;
        private System.Windows.Forms.Button btnCommand;
    }
}
