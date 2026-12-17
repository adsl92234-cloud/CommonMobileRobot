using System;
using System.Configuration;
using System.Windows.Forms;

namespace URLogAnalyzer
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new MainForm());
            }
            catch (ConfigurationErrorsException ex)
            {
                MessageBox.Show("方向設定檔錯誤：" + ex.Message, "設定錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
