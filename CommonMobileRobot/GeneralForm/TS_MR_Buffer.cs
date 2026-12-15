using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    public partial class TS_MR_Buffer : Form
    {
        private readonly MR_Buffer Buffer;
        private readonly WT_MsgBox MsgBox = new WT_MsgBox();

        public TS_MR_Buffer(MR_Buffer buffer)
        {
            InitializeComponent();
            Buffer = buffer;

            var slots = new List<int>();
            for (int i = 1; i <= MR_Buffer.SlotCount; i++)
                slots.Add(i);
            CB_Slot.DataSource = slots;
            CB_Slot.SelectedIndex = -1;
            CB_State.SelectedIndex = -1;
            SendCommand.Enabled = false;
            VisibleChanged += (sender, args) => { if (Visible) SlotChanged(sender, args); };
        }

        private void SelectionChanged(object sender, EventArgs e)
        {
            SendCommand.Enabled = CB_Slot.SelectedIndex >= 0 && CB_State.SelectedIndex >= 0;
            txtCarrierId.Enabled = txtFeederId.Enabled = CB_State.SelectedIndex == 0;
        }

        private void SlotChanged(object sender, EventArgs e)
        {
            string carrier = null, feeder = null;
            if (CB_Slot.SelectedItem is int slot && MR_Buffer.IsValidSlot(slot))
                Buffer.GetIdentity(slot, out carrier, out feeder);
            txtCarrierId.Text = carrier ?? "";
            txtFeederId.Text = feeder ?? "";
        }

        private void SendCommand_Click(object sender, EventArgs e)
        {
            if (!(CB_Slot.SelectedItem is int slot) || !MR_Buffer.IsValidSlot(slot))
            {
                MsgBox.ShowMsg("請選擇 Buffer 儲位");
                return;
            }

            MR_Buffer.BufferState state;
            switch (CB_State.SelectedIndex)
            {
                case 0: state = MR_Buffer.BufferState.Loaded; break;
                case 1: state = MR_Buffer.BufferState.Empty; break;
                case 2: state = MR_Buffer.BufferState.Unknown; break;
                default:
                    MsgBox.ShowMsg("請選擇 Buffer 狀態");
                    return;
            }
            Buffer.ManualSetState(slot, state, txtCarrierId.Text, txtFeederId.Text);
        }

        private void TS_MR_Buffer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }
    }
}
