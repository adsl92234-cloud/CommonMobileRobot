using System;
using System.Windows.Forms;

namespace AML
{
    public partial class StationEditDialog : Form
    {
        public StationEditDialog(StationEditControl stationEdit)
        {
            InitializeComponent();
            stationEdit.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(stationEdit);
            CancelButton = btnClose;
            btnClose.Click += (s, e) => Close();
        }
    }
}
