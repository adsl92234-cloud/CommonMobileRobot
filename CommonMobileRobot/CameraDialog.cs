using System;
using System.Windows.Forms;

namespace AML
{
    public partial class CameraDialog : Form
    {
        public CameraDialog(Control camera)
        {
            InitializeComponent();
            camera.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(camera);
        }
    }
}
