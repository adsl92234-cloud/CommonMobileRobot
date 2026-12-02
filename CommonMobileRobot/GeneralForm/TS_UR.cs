using System;
using System.Collections.Generic;
using System.Linq;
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
            ______________Motion_Action___________,
            Cmd_Home,
            Cmd_MovePose,
            Cmd_GoBarcode,
            Cmd_Get,
            Cmd_Put,
            Cmd_Clamp,
            Cmd_Unclamp,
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
                case URCommandList.Cmd_Home:
                case URCommandList.Cmd_MovePose:
                case URCommandList.Cmd_Clamp:
                case URCommandList.Cmd_Unclamp:
                    panGeneral.Enabled = false;
                    SendURCommand.Enabled = true;
                    break;
                case URCommandList.Cmd_GoBarcode:
                case URCommandList.Cmd_Get:
                case URCommandList.Cmd_Put:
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
        private void SendURCommand_Click(object sender, EventArgs e)
        {
            try
            {
                URCommandList Cmd;
                if (!Enum.TryParse<URCommandList>(URCommand.Text, out Cmd))
                    return;
                string target = CB_Target.Text;
                int slot = 0;
                if (panGeneral.Enabled)
                {
                    if (target == string.Empty || !int.TryParse(CB_Slot.Text, out slot))
                    {
                        MsgBox.ShowMsg("請選擇 Target 與 Slot");
                        return;
                    }
                }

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
                        case URCommandList.Cmd_MovePose:
                        ok = UR.SendCommand(UR_Robot.URCommand.MovePose);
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
                    MsgBox.ShowMsg(Cmd + " 指令送出失敗 (未連線或忙碌中)");
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("指令執行錯誤: " + ex.Message);
            }
        }
    }
}

