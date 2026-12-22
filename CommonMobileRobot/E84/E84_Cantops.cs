using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AML.E84;
using System.Threading;

namespace AML.E84
{
	public partial class E84_Cantops : UserControl
	{
		public E84_Cantops()
		{
			InitializeComponent();
		}

		public delegate void ClearAlarmEvent(string Code);
        public bool SimulationMode = false;

        public event AlarmEvent Alarm;
        public event ClearAlarmEvent ClearAlarm;

        public AML_LogPage Log { get { return e84Control_Cantops1.Log; } }
        public AML_LogPage AdamLog { get { return e84Control_Cantops1.AdamLog; } }

        public List<bool> HandoverFInish
        {
            get
            {
                return _HandoverFInish;
            }
        }

        List<bool> _HandoverFInish = new List<bool>();

        int _E84Count = 0;
        private readonly object standaloneHandshakeLogLock = new object();
        private readonly object completedEventLogLock = new object();
        private readonly HashSet<int> completedEventLogged = new HashSet<int>();
        private int? standaloneHandshakeIndex;
        private int simulatedTransfersRemaining;

        public bool BeginStandaloneHandshakeLog(int index, string source, bool swap = false)
        {
            lock (standaloneHandshakeLogLock)
            {
                if (standaloneHandshakeIndex.HasValue)
                    return false;
                standaloneHandshakeIndex = index;
                simulatedTransfersRemaining = swap ? 2 : 1;
                lock (completedEventLogLock)
                    completedEventLogged.Remove(index);
                e84Control_Cantops1.WriteSystemSummary("E84#" + (index + 1) + " 開始交握 / Handshake started (" + source + ")");
                Logger("Flow", "==================== E84 Handshake START (" + source + ") E84#" + (index + 1) + " ====================");
                return true;
            }
        }

        public void EndStandaloneHandshakeLog(int index, string result)
        {
            lock (standaloneHandshakeLogLock)
            {
                if (standaloneHandshakeIndex != index)
                    return;
                standaloneHandshakeIndex = null;
                Logger("Flow", "==================== E84 Handshake END (" + result + ") E84#" + (index + 1) + " ====================");
            }
        }

        private void FinishSimulatedStandaloneTransfer(int index)
        {
            lock (standaloneHandshakeLogLock)
            {
                if (standaloneHandshakeIndex == index && --simulatedTransfersRemaining == 0)
                    EndStandaloneHandshakeLog(index, "SIMULATED");
            }
        }

        public int E84Count
        {
            get
            {
                return _E84Count;
            }
        }

        public void Init(int E84_count = 1, bool simulation = false)
        {
            SimulationMode = simulation;
            _E84Count = E84_count;

            e84Control_Cantops1.WriteLogEvt += E84ActiveControl1_WriteLogEvt;
            e84Control_Cantops1.E84ActiveEvent += E84ActiveControl1_E84ActiveEvent;
            e84Control_Cantops1.E84ActiveErrorTrigger += E84ActiveControl1_E84ActiveErrorTrigger;

            for (int i = 0; i < E84_count; i++)
            {
                _HandoverFInish.Add(false);
            }
            e84Control_Cantops1.Initial(E84_count, simulation);
        }

        public int TA1
        {
            set
            {
                for (int i = 0; i < e84Control_Cantops1.E84_Unit.Length; i++)
                    e84Control_Cantops1.E84_Unit[i].TA1 = value;
            }
        }


        public int TA2
        {
            set
            {
                for (int i = 0; i < e84Control_Cantops1.E84_Unit.Length; i++)
                    e84Control_Cantops1.E84_Unit[i].TA2 = value;
            }
        }

        public int TA3
        {
            set
            {
                for (int i = 0; i < e84Control_Cantops1.E84_Unit.Length; i++)
                    e84Control_Cantops1.E84_Unit[i].TA3 = value;
            }
        }

        /*
        public int TA6
        {
            set
            {
                for (int i = 0; i < e84ActiveControl1.E84_Unit.Length; i++)
                    e84ActiveControl1.E84_Unit[i].TA6 = value;
            }
        }
        */



        private void E84ActiveControl1_E84ActiveErrorTrigger(int index, int errcode, string Description)
        {
            errcode = AlarmTable.E84Base + errcode;
            Description = "E84#" + (index + 1) + ", Description-" + Description;
            Logger("Alarm", Description, "E84");
            EndStandaloneHandshakeLog(index, "FAILED");

            if (Alarm != null)
                Alarm(errcode.ToString(), AlarmTable.GetDescription(errcode));

            int check_error = errcode % 1000;
            /*
            401 HO
            407 Load Job but passive Unload
            408 Unload Job but passive Load
            410 TA2 
            421 TransferStart Fail       
            */
            if (check_error == 401 | check_error == 407 | check_error == 408 | check_error == 410 | check_error == 421)
            {
                Logger("Alarm", Description + " Auto Clear", "E84");
                E84ClearAlarm(errcode.ToString());
            }

        }

        private void E84ClearAlarm(string ALID)
        {
            if (ClearAlarm != null)
                ClearAlarm(ALID);
        }

        private void E84ActiveControl1_E84ActiveEvent(int index, E84Unit_Cantops.E84ActiveEvt EventType, bool Result)
        {
            string Description = "E84#" + (index + 1) + ", Event-" + EventType.ToString() + ", Result-";
            bool writeEvent = true;

            lock (completedEventLogLock)
            {
                if (Result && (EventType == E84Unit_Cantops.E84ActiveEvt.E84Ready || EventType == E84Unit_Cantops.E84ActiveEvt.TransferStart))
                    completedEventLogged.Remove(index);
                else if (Result && EventType == E84Unit_Cantops.E84ActiveEvt.HandoverFInish)
                    writeEvent = completedEventLogged.Add(index);
            }

            if (Result)
                Description += "True";
            else
                Description += "False";

            if (Result)
            {
                if (EventType == E84Unit_Cantops.E84ActiveEvt.HandoverFInish)
                {
                    _HandoverFInish[index] = true;
                }
            }

            if (writeEvent)
                Logger("E84", Description, "E84");
            if (Result && EventType == E84Unit_Cantops.E84ActiveEvt.HandoverFInish)
                EndStandaloneHandshakeLog(index, "COMPLETED");
        }



        private void E84ActiveControl1_WriteLogEvt(int level, string Description)
        {
            if (Description != null &&
                (Description.IndexOf("[MR -> E84#", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 Description.IndexOf("[MR <- E84#", StringComparison.OrdinalIgnoreCase) >= 0))
                return;

            Logger("E84", Description);
        }

        public void Logger(string SubTitle, string Description, string Key = "E84")
        {
            AML_LogPage log = e84Control_Cantops1.Log;
            if (log.InvokeRequired)
            {
                log.BeginInvoke(new MethodInvoker(delegate () { Logger(SubTitle, Description, Key); }));
                return;
            }

            log.Write(SubTitle == "E84" ? Description : "[" + SubTitle + "] " + Description);
        }

        /// <summary>上層流程 (Mission/Cycle) 的 E84 動作也寫入 E84 log</summary>
        public void WriteFlowLog(string description)
        {
            Logger("Flow", description, "E84");
        }

        public void WriteSystemSummary(string message)
        {
            e84Control_Cantops1.WriteSystemSummary(message);
        }

        public void Reset(int index)
        {
            if (index < 0 || index >= _HandoverFInish.Count)
                return;
            EndStandaloneHandshakeLog(index, "RESET");
            _HandoverFInish[index] = false;
            // Station 模式的 E84 #2 沒有交握狀態機 (DO8~15 為 E84 #1 的 STN/VALID2)
            if (index >= HandshakeCount)
                return;
            e84Control_Cantops1.E84_Unit[index].ResetE84ActiveUnit();
            // Thread.Sleep(1000);
        }

        /// <summary>要跑標準交握的 E84 數量 (Station 模式只有 E84 #1，E84 #2 只做 RS232 設定)</summary>
        public int HandshakeCount
        {
            get { return e84Control_Cantops1.E84_Unit == null ? 0 : e84Control_Cantops1.HandshakeCount; }
        }

        public string GetChannelDisplay(int index)
        {
            return e84Control_Cantops1.GetChannelDisplay(index);
        }

        public bool SetChannel(int index)
        {
            if (SimulationMode)
                return SimOk("SetChannel", index);
            return e84Control_Cantops1.SetE84Channel(index);
        }

        public bool ClearOutputsExceptSelect()
        {
            try
            {
                if (SimulationMode)
                    return SimOk("ClearOutputsExceptSelect");
                return e84Control_Cantops1.ClearOutputsExceptSelect();
            }
            finally
            {
                for (int i = 0; i < _E84Count; i++)
                    EndStandaloneHandshakeLog(i, "OUTPUT CLEAR REQUESTED");
            }
        }

        /// <summary>依站點切換各 E84 的 ID/CH，共用 SELECT 所以一次 SELECT ON 內整組設定</summary>
        public bool SetStationChannels(string[] ids, int?[] chs)
        {
            return e84Control_Cantops1.SetStationChannels(ids, chs);
        }

        public bool SetSelectAll(bool on)
        {
            if (SimulationMode)
                return SimOk("SetSelectAll " + (on ? "ON" : "OFF"));
            return e84Control_Cantops1.SetE84SelectAll(on);
        }

        public bool SetChannelAll()
        {
            if (SimulationMode)
                return SimOk("SetChannelAll");
            return e84Control_Cantops1.SetAllE84Channels();
        }

        public bool UnloadStart(int index, int station, bool cont = false)
        {
            SetStation(index, station, 0);
            return Start(index, E84Unit_Cantops.E84ActiveEvt.UnloadStart, cont);
        }

        public bool LoadStart(int index, int station, bool cont = false)
        {
            SetStation(index, 0, station);
            return Start(index, E84Unit_Cantops.E84ActiveEvt.LoadStart, cont);
        }

        public bool SwapStart(int index, int unloadStation, int loadStation)
        {
            SetStation(index, unloadStation, loadStation);
            return SwapStart(index);
        }

        private void SetStation(int index, int unloadStation, int loadStation)
        {
            if (SimulationMode)
                return;
            E84Unit_Cantops unit = e84Control_Cantops1.E84_Unit[index];
            if (unloadStation > 0)
                unit.UnloadStationNo = unloadStation;
            if (loadStation > 0)
                unit.LoadStationNo = loadStation;
        }

        private bool SimOk(string action, int? index = null)
        {
            Logger("E84", "[SIM] " + action + " Active signal OK" +
                (index.HasValue ? ", E84#" + (index.Value + 1) : ""), "System");
            return true;
        }

        public bool UnloadStart(int index)
        {
            return Start(index, E84Unit_Cantops.E84ActiveEvt.UnloadStart, false);
        }

        public bool LoadStart(int index)
        {
            return Start(index, E84Unit_Cantops.E84ActiveEvt.LoadStart, false);
        }

        /// <param name="cont">本輪後還有連續取放 (CONT 保持 ON，最後一輪傳 false)</param>
        private bool Start(int index, E84Unit_Cantops.E84ActiveEvt cmd, bool cont)
        {
            string name = cmd == E84Unit_Cantops.E84ActiveEvt.LoadStart ? "LoadStart" : "UnloadStart";
            if (SimulationMode)
                return SimOk(name + (cont ? " (CONT)" : ""), index);

            bool _result = e84Control_Cantops1.E84_Unit[index].E84TheadRun(cmd, cont);

            if (_result)
                Logger("E84", "E84#" + (index + 1) + " " + name + (cont ? " (CONT)" : "") + " Done", "System");
            else
                Logger("E84", "E84#" + (index + 1) + " " + name + " Fail", "System");

            return _result;
        }

        /// <summary>等待交握完整結束 (COMPT/VALID/CS OFF 回到 Idle)，下一輪才能開始</summary>
        public bool WaitHandoverFinish(int index, int timeoutMs)
        {
            if (SimulationMode)
                return SimOk("WaitHandoverFinish", index);

            E84Unit_Cantops unit = e84Control_Cantops1.E84_Unit[index];
            DateTime end = DateTime.Now.AddMilliseconds(timeoutMs);
            while (DateTime.Now < end)
            {
                if (unit.IsError)
                {
                    Logger("E84", "E84#" + (index + 1) + " WaitHandoverFinish Fail (Error state)", "System");
                    return false;
                }
                // HandoverFInish 事件與 NextState 先變，需等狀態機實際回到 Idle 才能開始下一輪
                if (unit.IsHandoverIdle)
                {
                    Logger("E84", "E84#" + (index + 1) + " WaitHandoverFinish Done", "System");
                    return true;
                }
                Thread.Sleep(50);
            }
            Logger("E84", "E84#" + (index + 1) + " WaitHandoverFinish Timeout", "System");
            return false;
        }

        /// <summary>連續取放結束/中斷時解除 CONT</summary>
        public bool ReleaseCont(int index)
        {
            if (SimulationMode)
                return SimOk("ReleaseCont", index);
            if (index < 0 || index >= HandshakeCount)
                return false;
            return e84Control_Cantops1.E84_Unit[index].ReleaseCont();
        }

        public bool SwapStart(int index)
        {
            if (SimulationMode)
                return SimOk("SwapStart", index);

            bool _result = false;
            _result = e84Control_Cantops1.E84_Unit[index].E84TheadRun(E84Unit_Cantops.E84ActiveEvt.SwapStart);

            if (_result)
                Logger("E84", "E84#" + (index + 1) + " SwapStart Done", "System");
            else
                Logger("E84", "E84#" + (index + 1) + " SwapStart Fail", "System");

            return _result;
        }

        public bool TransferStart(int index)
        {
            if (SimulationMode)
                return SimOk("TransferStart", index);

            bool _result = false;

            _result = e84Control_Cantops1.E84_Unit[index].TransferStart();

            if (_result)
                Logger("E84", "E84#" + (index + 1) + " TransferStart Done", "System");
            else
                Logger("E84", "E84#" + (index + 1) + " TransferStart Fail", "System");

            return _result;
        }

        public bool TransferCarrierCheck(int index)
        {
            if (SimulationMode)
                return SimOk("TransferCarrierCheck", index);

            bool _result = false;

            _result = e84Control_Cantops1.E84_Unit[index].TransferCarrierCheck();

            if (_result)
                Logger("E84", "E84#" + (index + 1) + " TransferCarrierCheck Done", "System");
            else
                Logger("E84", "E84#" + (index + 1) + " TransferCarrierCheck Fail", "System");



            return _result;
        }

        public bool TransferFinsih(int index)
        {
            if (SimulationMode)
            {
                bool result = SimOk("TransferFinish", index);
                FinishSimulatedStandaloneTransfer(index);
                return result;
            }

            bool _result = false;
            _HandoverFInish[index] = false;
            _result = e84Control_Cantops1.E84_Unit[index].TransferFinsih();

            if (_result)
                Logger("E84", "E84#" + (index + 1) + " TransferFinsih Done", "System");
            else
                Logger("E84", "E84#" + (index + 1) + " TransferFinsih Fail", "System");

            return _result;
        }

        public bool HO_AVBL(int index)
        {
            if (SimulationMode)
                return true;

            //bool _result = false;
            //_result = e84ActiveControl1.E84_Unit[index].Ho_Av;
            return e84Control_Cantops1.E84_Unit[index].Ho_Av;
        }

        /// <summary>供 E84Panel 顯示用：底層各 E84 Unit (僅供讀取訊號狀態，不應由外部直接操作)</summary>
        public E84Unit_Cantops[] E84_Unit { get { return e84Control_Cantops1.E84_Unit; } }
    }
}
