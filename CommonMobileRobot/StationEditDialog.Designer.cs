using System.Drawing;
using System.Windows.Forms;

namespace AML
{
    partial class StationEditDialog
    {
        private Panel contentPanel;
        private Panel buttonPanel;
        private Button btnClose;

        private void InitializeComponent()
        {
            contentPanel = new Panel();
            buttonPanel = new Panel();
            btnClose = new Button();
            SuspendLayout();

            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Name = "contentPanel";

            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 42;

            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnClose.Location = new Point(1165, 6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 30);
            btnClose.Text = "關閉";
            buttonPanel.Controls.Add(btnClose);

            Controls.Add(contentPanel);
            Controls.Add(buttonPanel);
            Text = "新增地圖站點設定";
            StartPosition = FormStartPosition.CenterParent;
            Width = 1280;
            Height = 520;
            MinimumSize = new Size(900, 400);
            MaximizeBox = true;
            MinimizeBox = false;
            Name = "StationEditDialog";
            ResumeLayout(false);
        }
    }
}
