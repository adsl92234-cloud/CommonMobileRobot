using System.Drawing;
using System.Windows.Forms;

namespace AML
{
    partial class CameraDialog
    {
        private Panel contentPanel;

        private void InitializeComponent()
        {
            contentPanel = new Panel();
            SuspendLayout();

            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Name = "contentPanel";
            Controls.Add(contentPanel);

            Text = "前後鏡頭拍照測試";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1200, 700);
            MinimumSize = new Size(800, 500);
            Name = "CameraDialog";
            ResumeLayout(false);
        }
    }
}
