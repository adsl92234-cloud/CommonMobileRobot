using System;
using System.Windows.Forms;
using AML;
using AML.E84;

namespace MobileRobot
{
    /// <summary>
    /// E84 整合顯示/操作面板：所有 E84 相關操作 (交握/RS232/人工復歸) 皆透過本控制項的方法進入，
    /// 內部持有唯一一個 E84_Cantops 實例，底層 E84 資料夾內的程式碼 (E84_Cantops/E84Control_Cantops/E84Unit_Cantops)
    /// 不需另行更動。未來新增 E84 功能，建議優先在這裡擴充公開方法，而不是直接回頭呼叫 E84 資料夾內的類別。
    /// </summary>
    public partial class E84Panel : UserControl
    {
        private const int E84Index = 0;

        private E84_Cantops e84;
        private TS_E84 commandForm;
        /// <summary>唯一一個 E84_Cantops 實例 (供 MRControl 轉傳給既有呼叫端，例如 WriteFlowLog)</summary>
        public E84_Cantops E84Cantops { get { return e84; } }

        /// <summary>E84 Alarm 轉發 (由 MRControl 接續轉發到上層)</summary>
        public event AlarmEvent Alarm;

        public E84Panel()
        {
            InitializeComponent();
        }

        /// <summary>建立並初始化底層唯一的 E84_Cantops 實例，須在 UI 執行緒呼叫一次</summary>
        public void Init()
        {
            e84 = new E84_Cantops();
            // E84 未加入可視控制樹；啟動背景 I/O 前先於 UI 執行緒建立 Handle。
            e84.CreateControl();
            e84.Handle.ToInt64();
            e84.Log.Handle.ToInt64();
            e84.Alarm += (code, desc) => Alarm?.Invoke(code, desc);
            e84.Init(Convert.ToInt32(XML.Read("Setting/E84/Count", "2")), XML.Read("Setting/E84/Simulation", "0") == "1");

            tmrMonitor.Enabled = true;
        }

        //==================================================
        // 高階操作入口 (等同過去直接呼叫 E84_Cantops 的方法)
        //==================================================
        public System.Threading.Tasks.Task<bool> UnloadStartAsync(int index, int station, bool cont = false)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.UnloadStart(index, station, cont));
        }
        public System.Threading.Tasks.Task<bool> LoadStartAsync(int index, int station, bool cont = false)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.LoadStart(index, station, cont));
        }
        public System.Threading.Tasks.Task<bool> UnloadStartAsync(int index)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.UnloadStart(index));
        }
        public System.Threading.Tasks.Task<bool> LoadStartAsync(int index)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.LoadStart(index));
        }
        public System.Threading.Tasks.Task<bool> SwapStartAsync(int index, int unloadStation, int loadStation)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.SwapStart(index, unloadStation, loadStation));
        }
        public System.Threading.Tasks.Task<bool> TransferStartAsync(int index)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.TransferStart(index));
        }
        public System.Threading.Tasks.Task<bool> TransferFinishAsync(int index)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.TransferFinsih(index));
        }
        public bool TransferCarrierCheck(int index)
        {
            return e84 != null && e84.TransferCarrierCheck(index);
        }
        public System.Threading.Tasks.Task<bool> SetChannelAsync(int index)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.SetChannel(index));
        }
        public System.Threading.Tasks.Task<bool> SetChannelAllAsync()
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.SetChannelAll());
        }
        public System.Threading.Tasks.Task<bool> ClearOutputsExceptSelectAsync()
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.ClearOutputsExceptSelect());
        }
        public System.Threading.Tasks.Task<bool> SetStationChannelsAsync(string[] ids, int?[] chs)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.SetStationChannels(ids, chs));
        }
        public System.Threading.Tasks.Task<bool> SetSelectAllAsync(bool on)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.SetSelectAll(on));
        }
        public bool SetSelectAll(bool on)
        {
            return e84 != null && e84.SetSelectAll(on);
        }
        public bool HO_AVBL(int index)
        {
            return e84 != null && e84.HO_AVBL(index);
        }
        public System.Threading.Tasks.Task<bool> WaitHandoverFinishAsync(int index, int timeoutMs)
        {
            return System.Threading.Tasks.Task.Run(() => e84 != null && e84.WaitHandoverFinish(index, timeoutMs));
        }
        public bool ReleaseCont(int index)
        {
            return e84 != null && e84.ReleaseCont(index);
        }
        public void Reset(int index)
        {
            e84?.Reset(index);
        }
        public int E84Count { get { return e84 == null ? 0 : e84.E84Count; } }
        public int HandshakeCount { get { return e84 == null ? 0 : e84.HandshakeCount; } }

        //==================================================
        // CS_1 (開關門動作) - 須先輸入敘述才能啟動
        //==================================================
        private void btnCs1Start_Click(object sender, EventArgs e)
        {
            string desc = txtDoorDesc.Text.Trim();
            if (string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("請先輸入 CS_1 開門動作敘述，才能啟動。", "E84 Monitor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (e84 == null || e84.E84_Unit == null || e84.E84_Unit.Length <= E84Index)
                return;

            var unit = e84.E84_Unit[E84Index];
            e84.Log?.Write("E84Panel", "CS_1 開門動作啟動：" + desc);
            bool manualHandshakeStarted = e84.BeginStandaloneHandshakeLog(E84Index, "MANUAL");
            bool ok = false;
            try
            {
                ok = unit.HandShakeStart(E84Unit_Cantops.E84ActiveEvt.DoorMovingStart_Unload);
            }
            finally
            {
                if (!ok && manualHandshakeStarted)
                    e84.EndStandaloneHandshakeLog(E84Index, "FAILED");
            }
            lblResult.Text = "CS_1 (" + desc + ") " + (ok ? "完成" : "失敗");
        }

        private void btnCommand_Click(object sender, EventArgs e)
        {
            if (e84 == null)
            {
                MessageBox.Show("E84 尚未初始化。", "E84", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (commandForm == null || commandForm.IsDisposed)
                commandForm = new TS_E84(this);
            commandForm.Show();
            commandForm.BringToFront();
        }

        //==================================================
        // 訊號輪詢顯示 (僅讀取，不影響既有交握邏輯)
        //==================================================
        private void tmrMonitor_Tick(object sender, EventArgs e)
        {
            if (e84 == null || e84.E84_Unit == null || e84.E84_Unit.Length <= E84Index)
                return;
            txtChannel1.Text = e84.GetChannelDisplay(0);
            txtChannel2.Text = e84.GetChannelDisplay(1);
            var unit = e84.E84_Unit[E84Index];
            if (e84.HandshakeCount > E84Index && unit != null && unit.CurrentState != null)
            {
                var state = unit.CurrentState.state;
                lblCurrentState.Text = "E84 #1 CurrentState: " + state;
                lblCurrentState.BackColor = state == E84Unit_Cantops.E84State.Error ? System.Drawing.Color.Red
                    : state == E84Unit_Cantops.E84State.Idle ? System.Drawing.Color.Lime : System.Drawing.Color.Gray;
                lblCurrentState.ForeColor = state == E84Unit_Cantops.E84State.Idle ? System.Drawing.Color.Black : System.Drawing.Color.White;
            }
            else
            {
                lblCurrentState.Text = "E84 #1 CurrentState: -";
                lblCurrentState.BackColor = System.Drawing.Color.Gray;
                lblCurrentState.ForeColor = System.Drawing.Color.White;
            }

            SetLamp(picValid, unit.GetOutputState(E84Unit_Cantops.e84output.Valid));
            SetLamp(picCs0, unit.GetOutputState(E84Unit_Cantops.e84output.Cs0));
            SetLamp(picCs1, unit.GetOutputState(E84Unit_Cantops.e84output.Cs1));
            SetLamp(picTrReq, unit.GetOutputState(E84Unit_Cantops.e84output.Tr_req));
            SetLamp(picBusy, unit.GetOutputState(E84Unit_Cantops.e84output.Busy));
            SetLamp(picCompt, unit.GetOutputState(E84Unit_Cantops.e84output.Compt));
            SetLamp(picSelect, unit.GetOutputState(E84Unit_Cantops.e84output.Select));
            SetLamp(picCont, unit.GetOutputState(E84Unit_Cantops.e84output.Cont));

            SetLamp(picLReq, unit.L_req);
            SetLamp(picUReq, unit.U_req);
            SetLamp(picReady, unit.Ready);
            SetLamp(picHoAv, unit.Ho_Av);
            SetLamp(picEs, unit.ES);
            SetLamp(picGo, unit.Go);

            SetLamp(picValid2, unit.Valid2On);
            int stn = unit.StationValue;
            SetLamp(picStn1, (stn & 0x01) != 0);
            SetLamp(picStn2, (stn & 0x02) != 0);
            SetLamp(picStn3, (stn & 0x04) != 0);
            SetLamp(picStn4, (stn & 0x08) != 0);
            SetLamp(picStn5, (stn & 0x10) != 0);
            SetLamp(picStn6, (stn & 0x20) != 0);
            SetLamp(picStn7, (stn & 0x40) != 0);
            txtStnValue.Text = unit.StationOutputOn ? stn.ToString() : "-";
        }

        private void SetLamp(PictureBox pic, bool on)
        {
            var target = on ? CommonMobileRobot.Properties.Resources.E84_Green_On : CommonMobileRobot.Properties.Resources.E84_Green_Off;
            if (pic.Image != target)
                pic.Image = target;
        }
    }
}
