using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    public partial class TS_UR : Form
    {
        #region CommandList
        public enum URCommandList
        {
            ______________System_Action___________,
            Cmd_Remote,
            Cmd_Local,
            Cmd_AlmClear,
            Cmd_ClearBusy,
            Cmd_StartMainProgram,
            Cmd_StopMainProgram,
            Qry_BufferStatus,
            ______________Motion_Action___________,
            Cmd_Home,
            Cmd_Standby,
            Cmd_GoBarcode,
            Cmd_Get,
            Cmd_Put,
            Cmd_Clamp,
            Cmd_Unclamp,
            Cmd_Transfer,
        }
        #endregion

        private readonly UR_Robot UR;
        private WT_MsgBox MsgBox = new WT_MsgBox();

        //=====Initial=====
        public TS_UR(UR_Robot Ref_UR)
        {
            InitializeComponent();
            UR = Ref_UR;
            Initial();
        }
        public void Initial()
        {
            CB_Target.DataSource = UR_Robot.Targets.ToList();
            CB_Target.SelectedIndex = -1;
            List<string> slots = new List<string>();
            for (int i = UR_Robot.SlotMin; i <= UR_Robot.SlotMax; i++)
                slots.Add(i.ToString());
            CB_Slot.DataSource = slots;
            CB_Slot.SelectedIndex = -1;

            URCommand.DataSource = Enum.GetNames(typeof(URCommandList));
            URCommand.SelectedIndex = -1;
            SendURCommand.Enabled = false;
            panGeneral.Enabled = false;
        }

        //=====Event=====
        private void URCommand_SelectedIndexChanged(object sender, EventArgs e)
        {
            panGeneral.Enabled = false;
            CB_Target.SelectedIndex = -1;
            CB_Slot.SelectedIndex = -1;

            URCommandList Cmd;
            Enum.TryParse<URCommandList>(URCommand.Text, out Cmd);
            switch (Cmd)
            {
                case URCommandList.Cmd_Remote:
                case URCommandList.Cmd_Local:
                case URCommandList.Cmd_AlmClear:
                case URCommandList.Cmd_ClearBusy:
                case URCommandList.Cmd_StartMainProgram:
                case URCommandList.Cmd_StopMainProgram:
                case URCommandList.Qry_BufferStatus:
                case URCommandList.Cmd_Home:
                case URCommandList.Cmd_Standby:
                case URCommandList.Cmd_Clamp:
                case URCommandList.Cmd_Unclamp:
                    panGeneral.Enabled = false;
                    SendURCommand.Enabled = true;
                    break;
                case URCommandList.Cmd_GoBarcode:
                case URCommandList.Cmd_Get:
                case URCommandList.Cmd_Put:
                case URCommandList.Cmd_Transfer:
                    panGeneral.Enabled = true;
                    SendURCommand.Enabled = true;
                    break;
                default:
                    SendURCommand.Enabled = false;
                    break;
            }
        }
        private void TS_UR_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }

        private void WriteOperationLog(string message)
        {
            UR.Log.WriteOperationLog("TS_UR: " + message);
        }

        private void RunDashboardCommand(string commandName, Func<bool> command)
        {
            WriteOperationLog(commandName + "：開始執行");
            URCommand.Enabled = false;
            SendURCommand.Enabled = false;
            Task.Run(() =>
            {
                bool success = false;
                Exception error = null;
                try
                {
                    success = command();
                }
                catch (Exception ex)
                {
                    error = ex;
                    UR.Log.WriteSystemLog(UR.ModuleName, "UR " + commandName + "失敗：" + ex.Message);
                }

                WriteOperationLog(commandName + (error != null ? "：例外 " + error.Message : success ? "：完成" : "：失敗"));
                if (IsDisposed || !IsHandleCreated)
                    return;
                BeginInvoke(new MethodInvoker(() =>
                {
                    URCommand.Enabled = true;
                    SendURCommand.Enabled = true;
                    if (error != null)
                        MsgBox.ShowMsg(commandName + "失敗: " + error.Message);
                    else if (!success)
                        MsgBox.ShowMsg(commandName + "失敗，請查看 UR Dashboard/System Log");
                    else
                        MsgBox.ShowMsg(commandName + "完成");
                }));
            });
        }

        private void SendURCommand_Click(object sender, EventArgs e)
        {
            try
            {
                URCommandList Cmd;
                if (!Enum.TryParse<URCommandList>(URCommand.Text, out Cmd))
                {
                    WriteOperationLog("送出指令失敗：未選擇有效指令");
                    return;
                }
                string target = CB_Target.Text;
                int slot = 0;
                if (panGeneral.Enabled)
                {
                    if (target == string.Empty || !int.TryParse(CB_Slot.Text, out slot))
                    {
                        WriteOperationLog(Cmd + " 送出失敗：未選擇有效 Target/Slot");
                        MsgBox.ShowMsg("請選擇 Target 與 Slot");
                        return;
                    }
                }

                if (Cmd == URCommandList.Cmd_ClearBusy)
                {
                    if (MessageBox.Show(this, "此操作只清除 AML 的 Busy 狀態，不會停止 UR 手臂實際動作。\r\n請先確認 UR 手臂已停止，再繼續。", "Clear Busy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        UR.ClearBusy();
                        WriteOperationLog("Clear Busy：已清除 AML Busy 狀態");
                    }
                    else
                        WriteOperationLog("Clear Busy：使用者取消");
                    return;
                }
                if (Cmd == URCommandList.Cmd_StartMainProgram)
                {
                    RunDashboardCommand("啟動主程式（一～三）", UR.DashboardStartProgram);
                    return;
                }
                if (Cmd == URCommandList.Cmd_StopMainProgram)
                {
                    RunDashboardCommand("停止主程式（四）", UR.DashboardStopProgram);
                    return;
                }
                if (Cmd == URCommandList.Qry_BufferStatus)
                {
                    WriteOperationLog("查詢 Buffer 狀態");
                    UR.QryBufferStatus();
                    return;
                }

                string operation = Cmd + (panGeneral.Enabled ? " Target=" + target + " Slot=" + slot : string.Empty);
                WriteOperationLog(operation + "：送出指令");
                bool ok;
                switch (Cmd)
                {
                    //=========== System Cmd=================
                    case URCommandList.Cmd_Remote:
                        ok = UR.SendCommand(UR_Robot.URCommand.Remote);
                        break;
                    case URCommandList.Cmd_Local:
                        ok = UR.SendCommand(UR_Robot.URCommand.Local);
                        break;
                    case URCommandList.Cmd_AlmClear:
                        ok = UR.SendCommand(UR_Robot.URCommand.AlmClear);
                        break;
                    //=========== Motion Cmd=================
                    case URCommandList.Cmd_Home:
                        ok = UR.SendCommand(UR_Robot.URCommand.Home);
                        break;
                    case URCommandList.Cmd_Standby:
                        ok = UR.SendCommand(UR_Robot.URCommand.Standby);
                        break;
                    case URCommandList.Cmd_GoBarcode:
                        ok = UR.SendCommand(UR_Robot.URCommand.GoBarcode, target, slot);
                        break;
                    case URCommandList.Cmd_Get:
                        ok = UR.SendCommand(UR_Robot.URCommand.Get, target, slot);
                        break;
                    case URCommandList.Cmd_Put:
                        ok = UR.SendCommand(UR_Robot.URCommand.Put, target, slot);
                        break;
                    case URCommandList.Cmd_Transfer:
                        ok = UR.SendCommand(UR_Robot.URCommand.Transfer, target, slot);
                        break;
                    case URCommandList.Cmd_Clamp:
                        ok = UR.SendCommand(UR_Robot.URCommand.Clamp);
                        break;
                    case URCommandList.Cmd_Unclamp:
                        ok = UR.SendCommand(UR_Robot.URCommand.Unclamp);
                        break;
                    default:
                        return;
                }
                if (!ok)
                {
                    WriteOperationLog(operation + "：送出失敗 (未連線或忙碌中)");
                    MsgBox.ShowMsg(Cmd + " 指令送出失敗 (未連線或忙碌中)");
                }
                else
                    WriteOperationLog(operation + "：指令已送出");
            }
            catch (Exception ex)
            {
                WriteOperationLog("指令執行例外：" + ex.Message);
                MsgBox.ShowMsg("指令執行錯誤: " + ex.Message);
            }
        }
    }
}

