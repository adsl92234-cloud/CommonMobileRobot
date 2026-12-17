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
            Cmd_ClearDOExceptSelect,
            ______________RS232_Action___________,
            Cmd_SetChannel,
            Cmd_SetChannelAll,
        }
        #endregion

        private const int StationMin = 1;
        private const int StationMax = 8;

        private const int E84Index = 0;
        private readonly E84Panel panel;
        private WT_MsgBox MsgBox = new WT_MsgBox();
        private bool commandInProgress;

        //=====Initial=====
        public TS_E84(MRControl Ref_MR) : this(Ref_MR.e84Panel1)
        {
        }

        public TS_E84(E84Panel panel)
        {
            if (panel == null)
                throw new ArgumentNullException(nameof(panel));
            InitializeComponent();
            this.panel = panel;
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
                ? panel.E84Count : StationMax;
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
                case E84CommandList.Cmd_ClearDOExceptSelect:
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
                ho = panel.HO_AVBL(E84Index);
            }
            catch { }
            lblHoAvbl.BackColor = ho ? Color.Lime : Color.Gray;
            lblHoAvbl.ForeColor = ho ? Color.Black : Color.White;
        }
        private async void SendE84Command_Click(object sender, EventArgs e)
        {
            if (commandInProgress)
                return;

            commandInProgress = true;
            bool sendEnabled = SendE84Command.Enabled;
            bool manualHandshakeStarted = false;
            bool manualTransferCommand = false;
            SendE84Command.Enabled = false;
            E84Command.Enabled = false;
            try
            {
                E84CommandList Cmd;
                if (!Enum.TryParse<E84CommandList>(E84Command.Text, out Cmd))
                    return;
                manualTransferCommand = Cmd == E84CommandList.Cmd_TransferStart ||
                    Cmd == E84CommandList.Cmd_TransferFinish || Cmd == E84CommandList.Cmd_CarrierDone;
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

                if (Cmd == E84CommandList.Cmd_ClearDOExceptSelect &&
                    MessageBox.Show("將關閉所有非 SELECT 的 ADAM DO，並中斷目前 E84 交握。確定要執行嗎？", "E84 清除 DO", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                if (Cmd == E84CommandList.Cmd_Unload || Cmd == E84CommandList.Cmd_Load || Cmd == E84CommandList.Cmd_Swap)
                    manualHandshakeStarted = panel.E84Cantops != null &&
                        panel.E84Cantops.BeginStandaloneHandshakeLog(E84Index, "MANUAL", Cmd == E84CommandList.Cmd_Swap);

                bool ok;
                switch (Cmd)
                {
                    case E84CommandList.Cmd_Unload:
                        ok = await panel.UnloadStartAsync(E84Index, station);
                        break;
                    case E84CommandList.Cmd_Load:
                        ok = await panel.LoadStartAsync(E84Index, station);
                        break;
                    case E84CommandList.Cmd_Swap:
                        ok = await panel.SwapStartAsync(E84Index, station, loadStation);
                        break;
                    case E84CommandList.Cmd_TransferStart:
                        ok = await panel.TransferStartAsync(E84Index);
                        break;
                    case E84CommandList.Cmd_TransferFinish:
                        ok = await panel.TransferFinishAsync(E84Index);
                        break;
                    case E84CommandList.Cmd_CarrierDone:
                        ok = panel.TransferCarrierCheck(E84Index);
                        break;
                    case E84CommandList.Cmd_SetChannel:
                        ok = await panel.SetChannelAsync(station - 1);
                        break;
                    case E84CommandList.Cmd_SetChannelAll:
                        ok = await panel.SetChannelAllAsync();
                        break;
                    case E84CommandList.Cmd_ClearDOExceptSelect:
                        ok = await panel.ClearOutputsExceptSelectAsync();
                        break;
                    case E84CommandList.Cmd_Reset:
                        for (int i = 0; i < panel.E84Count; i++)
                            panel.Reset(i);
                        ok = true;
                        break;
                    default:
                        return;
                }
                if (manualHandshakeStarted && !ok)
                    panel.E84Cantops.EndStandaloneHandshakeLog(E84Index, "FAILED");
                if (!ok && manualTransferCommand && panel.E84Cantops != null)
                    panel.E84Cantops.EndStandaloneHandshakeLog(E84Index, "FAILED");
                if (!ok)
                    MsgBox.ShowMsg(Cmd == E84CommandList.Cmd_ClearDOExceptSelect
                        ? "清除 DO 失敗，請檢查 ADAM 連線及 E84 日誌"
                        : Cmd == E84CommandList.Cmd_SetChannel || Cmd == E84CommandList.Cmd_SetChannelAll
                            ? "E84 設定失敗，請檢查 SELECT、RS232、ID／CH 及 DI5／DI6，詳見 E84 日誌"
                            : Cmd + " 執行失敗 (E84 未 Ready 或逾時)");
                else if (Cmd == E84CommandList.Cmd_ClearDOExceptSelect)
                    MsgBox.ShowMsg("非 SELECT DO 的 OFF 指令已全部寫入；請以 DO 回讀確認實際狀態。");
            }
            catch (Exception ex)
            {
                if ((manualHandshakeStarted || manualTransferCommand) && panel.E84Cantops != null)
                    panel.E84Cantops.EndStandaloneHandshakeLog(E84Index, "FAILED");
                MsgBox.ShowMsg("指令執行錯誤: " + ex.Message);
            }
            finally
            {
                E84Command.Enabled = true;
                SendE84Command.Enabled = sendEnabled;
                commandInProgress = false;
            }
        }
    }
}
