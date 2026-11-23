using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace AML
{
    public partial class AlarmPage : Form
    {
        public AML_LogPage Log = new AML_LogPage();

        public AlarmPage()
        {
            InitializeComponent();
            AlarmList.Items.Clear();
            string LogName = XML.Read("Setting/AlarmPage/AlarmPage_Name", "Alarm");
            string LogPath = XML.Read("Setting/AlarmPage/Logfolder", "C:\\AML");
            int LogCounterLimit = Convert.ToInt32(XML.Read("Setting/AlarmPage/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToInt32(XML.Read("Setting/AlarmPage/LogFolderLimit", "30"));
            Log.Initial(LogName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
        }
        public void CallAlarm(DateTime Time, string Code, string description)
        {
            AlarmList.Items.Add(new ListViewItem(new[] { Time.ToString("yyyy-MM-dd HH:mm:ss"), Code, description }));
            AlarmList.EnsureVisible(AlarmList.Items.Count - 1);
            AlarmList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent - 1);
            if (AlarmList.Items.Count > 0)
                this.Show();
            Log.Write(Time, Code, description);
        }
        public string[] ClearAlarmClick()
        {
            List<string> ALID=new List<string>();
            ALID.Clear();
            while (AlarmList.CheckedItems.Count > 0)
            {
                ALID.Add(AlarmList.CheckedItems[0].SubItems[1].Text);
                AlarmList.CheckedItems[0].Remove();
            }
            if (AlarmList.Items.Count == 0)
            {
                SelectAll.Checked = false;
                this.Hide();
            }
            return ALID.ToArray();
        }
        private void SelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (SelectAll.Checked)
                for (int i = 0; i < AlarmList.Items.Count; i++)
                    AlarmList.Items[i].Checked = true;
            else
                for (int i = 0; i < AlarmList.Items.Count; i++)
                    AlarmList.Items[i].Checked = false;
        }
        public void ClearAlarmEnable(bool Enable)
        {
            ClearAlarmBtn.Enabled = Enable;
            BuzzerOffBtn.Enabled = Enable;
        }
        public bool CheckAlarmExist(string code)
        {
            ListViewItem item = AlarmList.FindItemWithText(code);
            return (item != null);
        }

    }
}
