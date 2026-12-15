using System;
using System.Drawing;
using System.Windows.Forms;
using AML;

namespace MobileRobot
{
    /// <summary>MR 車上 Feeder Buffer 儲位帳籍 (MR,1 ~ MR,4)</summary>
    public partial class MR_Buffer : UserControl
    {
        public enum BufferState { Unknown, Empty, Loaded };

        public delegate void BufferStateChangedEvent(int Slot, BufferState State);
        /// <summary>儲位帳籍變更 (Slot, State)</summary>
        public event BufferStateChangedEvent BufferStateChanged;

        public AML_LogPage Log = new AML_LogPage();
        public string ModuleName = "MR_Buffer";

        /// <summary>MR 車上實體 Buffer 儲位數</summary>
        public const int SlotCount = 4;
        /// <summary>Buffer 對應的 UR 站位</summary>
        public const UR_Robot.RobotStageType StageType = UR_Robot.RobotStageType.MR;

        //========狀態========
        private readonly object StateLock = new object();
        private readonly BufferState[] _states = new BufferState[SlotCount];
        private readonly bool[] _transferring = new bool[SlotCount];
        private readonly string[] _carrierIds = new string[SlotCount];
        private readonly string[] _feederIds = new string[SlotCount];

        public MR_Buffer()
        {
            InitializeComponent();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateBufferDisplay();
        }

        public void Initial()
        {
            #region Setting
            string LogPath = XML.Read("Setting", "Setting/Form1/Logfolder", "C:\\AML");
            int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));
            Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
            Log.Write("SlotCount: " + SlotCount + "，啟動時帳籍皆為未知");
            #endregion
        }

        //=====帳籍=====
        /// <summary>取得儲位帳籍 (Slot 1~SlotCount，可於背景執行緒呼叫)</summary>
        public BufferState GetState(int Slot)
        {
            if (!IsValidSlot(Slot)) return BufferState.Unknown;
            lock (StateLock)
                return _states[Slot - 1];
        }

        /// <summary>儲位是否搬運中</summary>
        public bool IsTransferring(int Slot)
        {
            if (!IsValidSlot(Slot)) return false;
            lock (StateLock)
                return _transferring[Slot - 1];
        }

        /// <summary>設定儲位帳籍</summary>
        public void SetState(int Slot, BufferState State, string Reason)
        {
            if (!IsValidSlot(Slot)) return;
            BufferState old;
            lock (StateLock)
            {
                old = _states[Slot - 1];
                _states[Slot - 1] = State;
                if (State != BufferState.Loaded || old != BufferState.Loaded)
                {
                    _carrierIds[Slot - 1] = null;
                    _feederIds[Slot - 1] = null;
                }
            }
            UpdateBufferDisplay();
            if (old == State) return;
            Log.Write("MR" + Slot + ": " + old + " -> " + State + " (" + Reason + ")");
            BufferStateChanged?.Invoke(Slot, State);
        }

        public void GetIdentity(int slot, out string carrierId, out string feederId)
        {
            if (!IsValidSlot(slot)) throw new ArgumentOutOfRangeException(nameof(slot));
            lock (StateLock)
            {
                carrierId = _carrierIds[slot - 1];
                feederId = _feederIds[slot - 1];
            }
        }

        public void SetIdentity(int slot, string carrierId, string feederId, string reason)
        {
            if (!IsValidSlot(slot)) throw new ArgumentOutOfRangeException(nameof(slot));
            lock (StateLock)
            {
                if (_states[slot - 1] != BufferState.Loaded)
                    throw new InvalidOperationException("MR" + slot + " is not loaded.");
                _carrierIds[slot - 1] = carrierId;
                _feederIds[slot - 1] = feederId;
            }
            UpdateBufferDisplay();
            Log.Write("MR" + slot + " carrier=" + carrierId + " feeder=" + feederId + " (" + reason + ")");
        }

        public static bool IsValidSlot(int Slot)
        {
            return Slot >= 1 && Slot <= SlotCount;
        }

        private void SetTransferring(int Slot, bool Transferring)
        {
            lock (StateLock)
                _transferring[Slot - 1] = Transferring;
            UpdateBufferDisplay();
        }

        //=====Before / After Transfer (由 UR_Robot RobotBeforeAction / RobotAfterAction 呼叫)=====
        /// <summary>UR 動作前檢查：Get 來源不可為空，Put 目的地不可有料；未知視為可動作</summary>
        public bool CheckBeforeTransfer(UR_Robot.URCommand Action, UR_Robot.RobotStageType Stage, int PositionNumber, string Info = "")
        {
            if (Stage != StageType) return true;
            if (!IsValidSlot(PositionNumber))
            {
                Log.WriteSystemLog(ModuleName, "MR Buffer 儲位 " + PositionNumber + " 超出範圍 (1~" + SlotCount + ")，無法執行 " + Action);
                return false;
            }

            BufferState state;
            string error = null;
            lock (StateLock)
            {
                state = _states[PositionNumber - 1];
                if (_transferring[PositionNumber - 1]) error = "搬運中";
                else if (Action == UR_Robot.URCommand.Get && state == BufferState.Empty) error = "帳籍為空，無法取料";
                else if (Action == UR_Robot.URCommand.Put && state == BufferState.Loaded) error = "帳籍有料，無法放料";
                else _transferring[PositionNumber - 1] = true;
            }
            if (error != null)
            {
                Log.WriteSystemLog(ModuleName, "MR" + PositionNumber + " " + error);
                return false;
            }
            if (state == BufferState.Unknown)
                Log.Write("MR" + PositionNumber + " 帳籍未知，允許 " + Action);
            UpdateBufferDisplay();
            return true;
        }

        /// <summary>UR 動作結束：Info 為空代表成功，Get 後為空、Put 後為有料；UrAckFail / Cancel 代表未動作，維持原帳籍；其餘失敗設為未知</summary>
        public bool UpdateAfterTransfer(UR_Robot.URCommand Action, UR_Robot.RobotStageType Stage, int PositionNumber, string Info = "")
        {
            if (Stage != StageType || !IsValidSlot(PositionNumber)) return true;
            try
            {
                if (string.IsNullOrEmpty(Info))
                {
                    if (Action == UR_Robot.URCommand.Get)
                        SetState(PositionNumber, BufferState.Empty, "UR Get 完成");
                    else if (Action == UR_Robot.URCommand.Put)
                        SetState(PositionNumber, BufferState.Loaded, "UR Put 完成");
                    return true;
                }
                if (Info == "UrAckFail" || Info == UR_Robot.ActionCancel)
                {
                    Log.Write("MR" + PositionNumber + " " + Action + " 未動作 (" + Info + ")，維持原帳籍");
                    return true;
                }
                SetState(PositionNumber, BufferState.Unknown, "UR " + Action + " 未正常結束 " + Info);
                Log.WriteSystemLog(ModuleName, "MR" + PositionNumber + " " + Action + " 未正常結束 (" + Info + ")，帳籍設為未知，請確認後手動設定");
                return true;
            }
            finally { SetTransferring(PositionNumber, false); }
        }

        //=====UI=====
        private static string StateText(BufferState State)
        {
            switch (State)
            {
                case BufferState.Loaded: return "有料";
                case BufferState.Empty: return "空";
                default: return "未知";
            }
        }

        //=====Buffer 示意圖=====
        private void UpdateBufferDisplay()
        {
            if (!IsHandleCreated || IsDisposed) return;
            if (InvokeRequired)
            {
                this.BeginInvoke(new MethodInvoker(UpdateBufferDisplay));
                return;
            }

            picBuffer1.Image = BufferImage(1);
            picBuffer2.Image = BufferImage(2);
            picBuffer3.Image = BufferImage(3);
            picBuffer4.Image = BufferImage(4);

            SetBufferLabel(lblBuffer1, 1);
            SetBufferLabel(lblBuffer2, 2);
            SetBufferLabel(lblBuffer3, 3);
            SetBufferLabel(lblBuffer4, 4);
            SetIdentityDisplay(txtCarrier1, txtFeeder1, 1);
            SetIdentityDisplay(txtCarrier2, txtFeeder2, 2);
            SetIdentityDisplay(txtCarrier3, txtFeeder3, 3);
            SetIdentityDisplay(txtCarrier4, txtFeeder4, 4);
        }

        private void SetIdentityDisplay(TextBox carrierBox, TextBox feederBox, int slot)
        {
            string carrierId, feederId;
            GetIdentity(slot, out carrierId, out feederId);
            carrierBox.Text = carrierId ?? string.Empty;
            feederBox.Text = feederId ?? string.Empty;
            identityToolTip.SetToolTip(carrierBox, carrierBox.Text);
            identityToolTip.SetToolTip(feederBox, feederBox.Text);
        }

        private Image BufferImage(int Slot)
        {
            switch (GetState(Slot))
            {
                case BufferState.Loaded: return CommonMobileRobot.Properties.Resources.MR_BufferWithFeeder;
                case BufferState.Empty: return CommonMobileRobot.Properties.Resources.MR_Buffer;
                default: return CommonMobileRobot.Properties.Resources.MR_BufferUnknown;
            }
        }

        private void SetBufferLabel(Label lbl, int Slot)
        {
            BufferState state = GetState(Slot);
            bool transferring = IsTransferring(Slot);
            lbl.Text = "Buffer" + Slot + " " + (transferring ? "搬運中" : StateText(state));
            lbl.ForeColor = transferring ? Color.DarkOrange
                : state == BufferState.Loaded ? Color.ForestGreen
                : state == BufferState.Empty ? Color.DimGray
                : Color.OrangeRed;
        }

        private TS_MR_Buffer CommandForm;

        private void btnCommand_Click(object sender, EventArgs e)
        {
            if (CommandForm == null || CommandForm.IsDisposed)
                CommandForm = new TS_MR_Buffer(this);
            CommandForm.Show();
            CommandForm.BringToFront();
        }

        public void ManualSetState(int slot, BufferState State, string carrierId, string feederId)
        {
            if (!IsValidSlot(slot))
                throw new ArgumentOutOfRangeException(nameof(slot));
            carrierId = (carrierId ?? "").Trim();
            feederId = (feederId ?? "").Trim();
            if (State == BufferState.Loaded && (carrierId.Length == 0 || feederId.Length == 0))
            {
                MessageBox.Show("設為有料時請輸入 carrier_id 及 feeder_id。", ModuleName);
                return;
            }
            if (IsTransferring(slot))
            {
                MessageBox.Show("儲位搬運中，無法手動修改。", ModuleName);
                return;
            }
            string identity = State == BufferState.Loaded ? "\ncarrier_id: " + carrierId + "\nfeeder_id: " + feederId : "";
            if (MessageBox.Show("確定將 MR" + slot + " 設為「" + StateText(State) + "」？" + identity, ModuleName,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            BufferState old;
            bool transferring;
            lock (StateLock)
            {
                transferring = _transferring[slot - 1];
                old = _states[slot - 1];
                if (!transferring)
                {
                    _states[slot - 1] = State;
                    _carrierIds[slot - 1] = State == BufferState.Loaded ? carrierId : null;
                    _feederIds[slot - 1] = State == BufferState.Loaded ? feederId : null;
                }
            }
            if (transferring)
            {
                MessageBox.Show("儲位已開始搬運，未修改帳籍。", ModuleName);
                return;
            }
            Log.WriteOperationLog("手動設定 MR" + slot + " 為「" + StateText(State) + "」" + identity);
            UpdateBufferDisplay();
            if (old != State) BufferStateChanged?.Invoke(slot, State);
        }
    }
}
