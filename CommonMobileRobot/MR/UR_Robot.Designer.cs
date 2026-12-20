namespace MobileRobot
{
    partial class UR_Robot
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblConnect = new System.Windows.Forms.Label();
            this.lblControlState = new System.Windows.Forms.Label();
            this.lblAction = new System.Windows.Forms.Label();
            this.btnSend = new System.Windows.Forms.Button();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.picRobot = new System.Windows.Forms.PictureBox();
            this.picLight = new System.Windows.Forms.PictureBox();
            this.picMotionConnect = new System.Windows.Forms.PictureBox();
            this.lblMotionConnect = new System.Windows.Forms.Label();
            this.picSystemConnect = new System.Windows.Forms.PictureBox();
            this.lblSystemConnect = new System.Windows.Forms.Label();
            this.lblRobotTitle = new System.Windows.Forms.Label();
            this.lblRobotState = new System.Windows.Forms.Label();
            this.lblRobotGripper = new System.Windows.Forms.Label();
            this.picRobotHome = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picRobot)).BeginInit();
            this.picRobot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMotionConnect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSystemConnect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRobotHome)).BeginInit();
            this.SuspendLayout();
            // 
            // lblConnect
            // 
            this.lblConnect.BackColor = System.Drawing.Color.Red;
            this.lblConnect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblConnect.Location = new System.Drawing.Point(5, 5);
            this.lblConnect.Name = "lblConnect";
            this.lblConnect.Size = new System.Drawing.Size(95, 28);
            this.lblConnect.TabIndex = 0;
            this.lblConnect.Text = "UR_Robot";
            this.lblConnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblControlState
            // 
            this.lblControlState.BackColor = System.Drawing.Color.LightPink;
            this.lblControlState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblControlState.Location = new System.Drawing.Point(105, 5);
            this.lblControlState.Name = "lblControlState";
            this.lblControlState.Size = new System.Drawing.Size(95, 28);
            this.lblControlState.TabIndex = 1;
            this.lblControlState.Text = "Offline";
            this.lblControlState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAction
            // 
            this.lblAction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAction.Location = new System.Drawing.Point(206, 5);
            this.lblAction.Name = "lblAction";
            this.lblAction.Size = new System.Drawing.Size(299, 28);
            this.lblAction.TabIndex = 2;
            this.lblAction.Text = "Idle";
            this.lblAction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(5, 42);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(136, 56);
            this.btnSend.TabIndex = 6;
            this.btnSend.Text = "Robot\r\nCommand";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // lblBarcode
            // 
            this.lblBarcode.Location = new System.Drawing.Point(3, 119);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(500, 24);
            this.lblBarcode.TabIndex = 7;
            this.lblBarcode.Text = "Barcode : -";
            this.lblBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picRobot
            // 
            this.picRobot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.picRobot.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picRobot.Controls.Add(this.picLight);
            this.picRobot.Controls.Add(this.picMotionConnect);
            this.picRobot.Controls.Add(this.lblMotionConnect);
            this.picRobot.Controls.Add(this.picSystemConnect);
            this.picRobot.Controls.Add(this.lblSystemConnect);
            this.picRobot.InitialImage = global::CommonMobileRobot.Properties.Resources.UR_Robot;
            this.picRobot.Location = new System.Drawing.Point(18, 159);
            this.picRobot.Name = "picRobot";
            this.picRobot.Size = new System.Drawing.Size(290, 185);
            this.picRobot.TabIndex = 8;
            this.picRobot.TabStop = false;
            // 
            // picLight
            // 
            this.picLight.BackColor = System.Drawing.Color.Transparent;
            this.picLight.InitialImage = global::CommonMobileRobot.Properties.Resources.UR_Red_Light;
            this.picLight.Location = new System.Drawing.Point(23, 130);
            this.picLight.Name = "picLight";
            this.picLight.Size = new System.Drawing.Size(100, 43);
            this.picLight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLight.TabIndex = 0;
            this.picLight.TabStop = false;
            // 
            // picMotionConnect
            // 
            this.picMotionConnect.BackColor = System.Drawing.Color.Transparent;
            this.picMotionConnect.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picMotionConnect.Location = new System.Drawing.Point(8, 8);
            this.picMotionConnect.Name = "picMotionConnect";
            this.picMotionConnect.Size = new System.Drawing.Size(12, 12);
            this.picMotionConnect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMotionConnect.TabIndex = 15;
            this.picMotionConnect.TabStop = false;
            // 
            // lblMotionConnect
            // 
            this.lblMotionConnect.AutoSize = true;
            this.lblMotionConnect.BackColor = System.Drawing.Color.Transparent;
            this.lblMotionConnect.Font = new System.Drawing.Font("微軟正黑體", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotionConnect.ForeColor = System.Drawing.Color.Black;
            this.lblMotionConnect.Location = new System.Drawing.Point(22, 6);
            this.lblMotionConnect.Name = "lblMotionConnect";
            this.lblMotionConnect.Size = new System.Drawing.Size(38, 14);
            this.lblMotionConnect.TabIndex = 16;
            this.lblMotionConnect.Text = "Motion";
            // 
            // picSystemConnect
            // 
            this.picSystemConnect.BackColor = System.Drawing.Color.Transparent;
            this.picSystemConnect.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picSystemConnect.Location = new System.Drawing.Point(8, 24);
            this.picSystemConnect.Name = "picSystemConnect";
            this.picSystemConnect.Size = new System.Drawing.Size(12, 12);
            this.picSystemConnect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSystemConnect.TabIndex = 17;
            this.picSystemConnect.TabStop = false;
            // 
            // lblSystemConnect
            // 
            this.lblSystemConnect.AutoSize = true;
            this.lblSystemConnect.BackColor = System.Drawing.Color.Transparent;
            this.lblSystemConnect.Font = new System.Drawing.Font("微軟正黑體", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSystemConnect.ForeColor = System.Drawing.Color.Black;
            this.lblSystemConnect.Location = new System.Drawing.Point(22, 22);
            this.lblSystemConnect.Name = "lblSystemConnect";
            this.lblSystemConnect.Size = new System.Drawing.Size(37, 14);
            this.lblSystemConnect.TabIndex = 18;
            this.lblSystemConnect.Text = "System";
            // 
            // lblRobotTitle
            // 
            this.lblRobotTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRobotTitle.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblRobotTitle.Location = new System.Drawing.Point(340, 272);
            this.lblRobotTitle.Name = "lblRobotTitle";
            this.lblRobotTitle.Size = new System.Drawing.Size(150, 25);
            this.lblRobotTitle.TabIndex = 11;
            this.lblRobotTitle.Text = "UR Robot";
            this.lblRobotTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRobotState
            // 
            this.lblRobotState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRobotState.Location = new System.Drawing.Point(340, 297);
            this.lblRobotState.Name = "lblRobotState";
            this.lblRobotState.Size = new System.Drawing.Size(165, 22);
            this.lblRobotState.TabIndex = 12;
            this.lblRobotState.Text = "State : Offline";
            this.lblRobotState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRobotGripper
            // 
            this.lblRobotGripper.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRobotGripper.Location = new System.Drawing.Point(340, 319);
            this.lblRobotGripper.Name = "lblRobotGripper";
            this.lblRobotGripper.Size = new System.Drawing.Size(165, 22);
            this.lblRobotGripper.TabIndex = 13;
            this.lblRobotGripper.Text = "Gripper : Unknown";
            this.lblRobotGripper.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picRobotHome
            // 
            this.picRobotHome.Location = new System.Drawing.Point(354, 159);
            this.picRobotHome.Name = "picRobotHome";
            this.picRobotHome.Size = new System.Drawing.Size(120, 104);
            this.picRobotHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRobotHome.TabIndex = 14;
            this.picRobotHome.TabStop = false;
            // 
            // UR_Robot
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblConnect);
            this.Controls.Add(this.lblControlState);
            this.Controls.Add(this.lblAction);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.lblBarcode);
            this.Controls.Add(this.lblRobotTitle);
            this.Controls.Add(this.lblRobotState);
            this.Controls.Add(this.lblRobotGripper);
            this.Controls.Add(this.picRobotHome);
            this.Controls.Add(this.picRobot);
            this.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "UR_Robot";
            this.Size = new System.Drawing.Size(510, 360);
            ((System.ComponentModel.ISupportInitialize)(this.picRobot)).EndInit();
            this.picRobot.ResumeLayout(false);
            this.picRobot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMotionConnect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSystemConnect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRobotHome)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblConnect;
        private System.Windows.Forms.Label lblControlState;
        private System.Windows.Forms.Label lblAction;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.PictureBox picRobot;
        private System.Windows.Forms.PictureBox picLight;
        private System.Windows.Forms.PictureBox picMotionConnect;
        private System.Windows.Forms.Label lblMotionConnect;
        private System.Windows.Forms.PictureBox picSystemConnect;
        private System.Windows.Forms.Label lblSystemConnect;
        private System.Windows.Forms.Label lblRobotTitle;
        private System.Windows.Forms.Label lblRobotState;
        private System.Windows.Forms.Label lblRobotGripper;
        private System.Windows.Forms.PictureBox picRobotHome;
    }
}
