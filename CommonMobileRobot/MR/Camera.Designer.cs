namespace MobileRobot
{
    partial class Camera
    {
        private System.Windows.Forms.TableLayoutPanel cameraLayout;
        private System.Windows.Forms.FlowLayoutPanel frontHeader;
        private System.Windows.Forms.FlowLayoutPanel rearHeader;
        private System.Windows.Forms.FlowLayoutPanel frontPasswordRow;
        private System.Windows.Forms.FlowLayoutPanel rearPasswordRow;
        private System.Windows.Forms.FlowLayoutPanel bottomPanel;
        private System.Windows.Forms.Label frontTitle;
        private System.Windows.Forms.Label rearTitle;
        private System.Windows.Forms.Label frontPasswordLabel;
        private System.Windows.Forms.Label rearPasswordLabel;
        private System.Windows.Forms.Label instructionLabel;
        private System.Windows.Forms.TextBox frontPassword;
        private System.Windows.Forms.TextBox rearPassword;
        private System.Windows.Forms.PictureBox frontImage;
        private System.Windows.Forms.PictureBox rearImage;
        private System.Windows.Forms.Label frontStatus;
        private System.Windows.Forms.Label rearStatus;
        private System.Windows.Forms.Button captureButton;

        private void InitializeComponent()
        {
            this.cameraLayout = new System.Windows.Forms.TableLayoutPanel();
            this.frontHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.rearHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.frontPasswordRow = new System.Windows.Forms.FlowLayoutPanel();
            this.rearPasswordRow = new System.Windows.Forms.FlowLayoutPanel();
            this.bottomPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.frontTitle = new System.Windows.Forms.Label();
            this.rearTitle = new System.Windows.Forms.Label();
            this.frontPasswordLabel = new System.Windows.Forms.Label();
            this.rearPasswordLabel = new System.Windows.Forms.Label();
            this.instructionLabel = new System.Windows.Forms.Label();
            this.frontPassword = new System.Windows.Forms.TextBox();
            this.rearPassword = new System.Windows.Forms.TextBox();
            this.frontImage = new System.Windows.Forms.PictureBox();
            this.rearImage = new System.Windows.Forms.PictureBox();
            this.frontStatus = new System.Windows.Forms.Label();
            this.rearStatus = new System.Windows.Forms.Label();
            this.captureButton = new System.Windows.Forms.Button();
            this.cameraLayout.SuspendLayout();
            this.frontHeader.SuspendLayout();
            this.rearHeader.SuspendLayout();
            this.frontPasswordRow.SuspendLayout();
            this.rearPasswordRow.SuspendLayout();
            this.bottomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.frontImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rearImage)).BeginInit();
            this.SuspendLayout();
            // cameraLayout
            this.cameraLayout.ColumnCount = 2;
            this.cameraLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.cameraLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.cameraLayout.Controls.Add(this.frontHeader, 0, 0);
            this.cameraLayout.Controls.Add(this.rearHeader, 1, 0);
            this.cameraLayout.Controls.Add(this.frontImage, 0, 1);
            this.cameraLayout.Controls.Add(this.rearImage, 1, 1);
            this.cameraLayout.Controls.Add(this.frontStatus, 0, 2);
            this.cameraLayout.Controls.Add(this.rearStatus, 1, 2);
            this.cameraLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cameraLayout.Location = new System.Drawing.Point(0, 0);
            this.cameraLayout.Name = "cameraLayout";
            this.cameraLayout.Padding = new System.Windows.Forms.Padding(8);
            this.cameraLayout.RowCount = 3;
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.cameraLayout.Size = new System.Drawing.Size(1100, 552);
            this.cameraLayout.TabIndex = 0;
            // frontHeader
            this.frontHeader.Controls.Add(this.frontTitle);
            this.frontHeader.Controls.Add(this.frontPasswordRow);
            this.frontHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.frontHeader.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.frontHeader.Name = "frontHeader";
            this.frontHeader.WrapContents = false;
            // rearHeader
            this.rearHeader.Controls.Add(this.rearTitle);
            this.rearHeader.Controls.Add(this.rearPasswordRow);
            this.rearHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rearHeader.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.rearHeader.Name = "rearHeader";
            this.rearHeader.WrapContents = false;
            // frontTitle
            this.frontTitle.AutoSize = true;
            this.frontTitle.Name = "frontTitle";
            this.frontTitle.Text = "前鏡頭  192.168.8.61";
            // rearTitle
            this.rearTitle.AutoSize = true;
            this.rearTitle.Name = "rearTitle";
            this.rearTitle.Text = "後鏡頭  192.168.8.62";
            // frontPasswordRow
            this.frontPasswordRow.AutoSize = true;
            this.frontPasswordRow.Controls.Add(this.frontPasswordLabel);
            this.frontPasswordRow.Controls.Add(this.frontPassword);
            this.frontPasswordRow.Name = "frontPasswordRow";
            this.frontPasswordRow.WrapContents = false;
            // rearPasswordRow
            this.rearPasswordRow.AutoSize = true;
            this.rearPasswordRow.Controls.Add(this.rearPasswordLabel);
            this.rearPasswordRow.Controls.Add(this.rearPassword);
            this.rearPasswordRow.Name = "rearPasswordRow";
            this.rearPasswordRow.WrapContents = false;
            // frontPasswordLabel
            this.frontPasswordLabel.AutoSize = true;
            this.frontPasswordLabel.Name = "frontPasswordLabel";
            this.frontPasswordLabel.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.frontPasswordLabel.Text = "Maintenance 密碼：";
            // rearPasswordLabel
            this.rearPasswordLabel.AutoSize = true;
            this.rearPasswordLabel.Name = "rearPasswordLabel";
            this.rearPasswordLabel.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.rearPasswordLabel.Text = "Maintenance 密碼：";
            // frontPassword
            this.frontPassword.Name = "frontPassword";
            this.frontPassword.Size = new System.Drawing.Size(140, 22);
            this.frontPassword.UseSystemPasswordChar = true;
            // rearPassword
            this.rearPassword.Name = "rearPassword";
            this.rearPassword.Size = new System.Drawing.Size(140, 22);
            this.rearPassword.UseSystemPasswordChar = true;
            // frontImage
            this.frontImage.BackColor = System.Drawing.Color.Black;
            this.frontImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.frontImage.Name = "frontImage";
            this.frontImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.frontImage.TabStop = false;
            // rearImage
            this.rearImage.BackColor = System.Drawing.Color.Black;
            this.rearImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rearImage.Name = "rearImage";
            this.rearImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.rearImage.TabStop = false;
            // frontStatus
            this.frontStatus.AutoEllipsis = true;
            this.frontStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.frontStatus.Name = "frontStatus";
            this.frontStatus.Padding = new System.Windows.Forms.Padding(4);
            this.frontStatus.Text = "尚未拍照";
            // rearStatus
            this.rearStatus.AutoEllipsis = true;
            this.rearStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rearStatus.Name = "rearStatus";
            this.rearStatus.Padding = new System.Windows.Forms.Padding(4);
            this.rearStatus.Text = "尚未拍照";
            // bottomPanel
            this.bottomPanel.Controls.Add(this.captureButton);
            this.bottomPanel.Controls.Add(this.instructionLabel);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Location = new System.Drawing.Point(0, 552);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Padding = new System.Windows.Forms.Padding(8, 3, 0, 0);
            this.bottomPanel.Size = new System.Drawing.Size(1100, 48);
            this.bottomPanel.TabIndex = 1;
            // captureButton
            this.captureButton.AutoSize = true;
            this.captureButton.Enabled = false;
            this.captureButton.Name = "captureButton";
            this.captureButton.Size = new System.Drawing.Size(120, 36);
            this.captureButton.Text = "拍攝前後鏡頭";
            this.captureButton.UseVisualStyleBackColor = true;
            this.captureButton.Click += new System.EventHandler(this.CaptureButton_Click);
            // instructionLabel
            this.instructionLabel.AutoSize = true;
            this.instructionLabel.Name = "instructionLabel";
            this.instructionLabel.Padding = new System.Windows.Forms.Padding(10, 8, 0, 0);
            this.instructionLabel.Text = "輸入各相機 Maintenance 密碼；拍攝後自動儲存";
            // Camera
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cameraLayout);
            this.Controls.Add(this.bottomPanel);
            this.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "Camera";
            this.Size = new System.Drawing.Size(1100, 600);
            this.cameraLayout.ResumeLayout(false);
            this.frontHeader.ResumeLayout(false);
            this.frontHeader.PerformLayout();
            this.rearHeader.ResumeLayout(false);
            this.rearHeader.PerformLayout();
            this.frontPasswordRow.ResumeLayout(false);
            this.frontPasswordRow.PerformLayout();
            this.rearPasswordRow.ResumeLayout(false);
            this.rearPasswordRow.PerformLayout();
            this.bottomPanel.ResumeLayout(false);
            this.bottomPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.frontImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rearImage)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
