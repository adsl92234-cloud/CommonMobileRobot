using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    public partial class TS_E84 : Form
    {
        #region CommandList
        public enum E84CommandList
        {
            ______________Handshake_Action___________,
            Cmd_Unload,
            Cmd_Load,
            Cmd_Swap,
            ______________Transfer_Action___________,
            Cmd_TransferStart,
            Cmd_TransferFinish,
            Cmd_CarrierDone,
            ______________System_Action___________,
            Cmd_Reset,
            ______________RS232_Action___________,
            Cmd_SetChannel,
            Cmd_SetChannelAll,
        }
        #endregion

        private const int StationMin = 1;
        private const int StationMax = 8;

        private readonly MRControl MR;
        private WT_MsgBox MsgBox = new WT_MsgBox();

        //=====Initial=====
        public TS_E84(MRControl Ref_MR)
        {
            InitializeComponent();
            MR = Ref_MR;
            Initial();
        }
        public void Initial()
        {
            List<string> stations = new List<string>();
            for (int i = StationMin; i <= StationMax; i++)
                stations.Add(i.ToString());
            CB_Station.DataSource = stations;
            CB_Station.SelectedIndex = -1;
            CB_LoadStation.DataSource = new List<string>(stations);
            CB_LoadStation.SelectedIndex = -1;

            E84Command.DataSource = Enum.GetNames(typeof(E84CommandList));
            E84Command.SelectedIndex = -1;
            SendE84Command.Enabled = false;
            panGeneral.Enabled = false;
            labelLoad.Visible = false;
            CB_LoadStation.Visible = false;
        }

        //=====Event=====
        private void E84Command_SelectedIndexChanged(object sender, EventArgs e)
        {
            panGeneral.Enabled = false;
            List<string> items = new List<string>();
            int max = E84Command.Text == E84CommandList.Cmd_SetChannel.ToString()
                ? (MR.E84Cantops != null ? MR.E84Cantops.E84Count : 1) : StationMax;
            for (int i = StationMin; i <= max; i++)
                items.Add(i.ToString());
            CB_Station.DataSource = items;
            CB_Station.SelectedIndex = -1;
            CB_LoadStation.SelectedIndex = -1;
            labelLoad.Visible = false;
            CB_LoadStation.Visible = false;
            labelUnload.Text = "Station";

            E84CommandList Cmd;
            Enum.TryParse<E84CommandList>(E84Command.Text, out Cmd);
            switch (Cmd)
            {
                case E84CommandList.Cmd_TransferStart:
                case E84CommandList.Cmd_TransferFinish:
                case E84CommandList.Cmd_CarrierDone:
                case E84CommandList.Cmd_Reset:
                case E84CommandList.Cmd_SetChannelAll:
                    SendE84Command.Enabled = true;
                    break;
                case E84CommandList.Cmd_SetChannel:
                    panGeneral.Enabled = true;
                    labelUnload.Text = "E84 No";
                    SendE84Command.Enabled = true;
                    break;
                case E84CommandList.Cmd_Unload:
                case E84CommandList.Cmd_Load:
                    panGeneral.Enabled = true;
                    SendE84Command.Enabled = true;
                    break;
                case E84CommandList.Cmd_Swap:
                    panGeneral.Enabled = true;
                    labelUnload.Text = "Unload Stn";
                    labelLoad.Visible = true;
                    CB_LoadStation.Visible = true;
                    SendE84Command.Enabled = true;
                    break;
                default:
                    SendE84Command.Enabled = false;
                    break;
            }
        }
        private void TS_E84_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }
        private void TS_E84_VisibleChanged(object sender, EventArgs e)
        {
            tmrStatus.Enabled = Visible;
        }
        private void tmrStatus_Tick(object sender, EventArgs e)
        {
            bool ho = false;
            try
            {
                ho = MR.E84Cantops != null && MR.E84Cantops.HO_AVBL(0);
            }
            catch { }
            lblHoAvbl.BackColor = ho ? Color.Lime : Color.Gray;
            lblHoAvbl.ForeColor = ho ? Color.Black : Color.White;
        }
        private async void SendE84Command_Click(object sender, EventArgs e)
        {
            try
            {
                E84CommandList Cmd;
                if (!Enum.TryParse<E84CommandList>(E84Command.Text, out Cmd))
                    return;
                int station = 0, loadStation = 0;
                if (panGeneral.Enabled)
                {
                    if (!int.TryParse(CB_Station.Text, out station))
                    {
                        MsgBox.ShowMsg("請選擇 Station");
                        return;
                    }
                    if (Cmd == E84CommandList.Cmd_Swap && !int.TryParse(CB_LoadStation.Text, out loadStation))
                    {
                        MsgBox.ShowMsg("請選擇 Load Station");
                        return;
                    }
                }

                SendE84Command.Enabled = false;
                bool ok;
                try
                {
                    switch (Cmd)
                    {
                        case E84CommandList.Cmd_Unload:
                            ok = await MR.E84UnloadStartAsync(station);
                            break;
                        case E84CommandList.Cmd_Load:
                            ok = await MR.E84LoadStartAsync(station);
                            break;
                        case E84CommandList.Cmd_Swap:
                            ok = await MR.E84SwapStartAsync(station, loadStation);
                            break;
                        case E84CommandList.Cmd_TransferStart:
                            ok = await MR.E84TransferStartAsync();
                            break;
                        case E84CommandList.Cmd_TransferFinish:
                            ok = await MR.E84TransferFinishAsync();
                            break;
                        case E84CommandList.Cmd_CarrierDone:
                            ok = MR.E84CarrierDone();
                            break;
                        case E84CommandList.Cmd_SetChannel:
                            ok = await MR.E84SetChannelAsync(station - 1);
                            break;
                        case E84CommandList.Cmd_SetChannelAll:
                            ok = await MR.E84SetChannelAllAsync();
                            break;
                        case E84CommandList.Cmd_Reset:
                            MR.E84Reset();
                            ok = true;
                            break;
                        default:
                            return;
                    }
                }
                finally
                {
                    SendE84Command.Enabled = true;
                }
                if (!ok)
                    MsgBox.ShowMsg(Cmd + " 執行失敗 (E84 未 Ready 或逾時)");
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("指令執行錯誤: " + ex.Message);
            }
        }
    }
}
