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

        public List<bool> HandoverFInish
        {
            get
            {
                return _HandoverFInish;
            }
        }

        List<bool> _HandoverFInish = new List<bool>();

        int _E84Count = 0;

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

            e84Control_Cantops1.Initial(E84_count);
            e84Control_Cantops1.WriteLogEvt += E84ActiveControl1_WriteLogEvt;
            e84Control_Cantops1.E84ActiveEvent += E84ActiveControl1_E84ActiveEvent;
            e84Control_Cantops1.E84ActiveErrorTrigger += E84ActiveControl1_E84ActiveErrorTrigger;

            for (int i = 0; i < E84_count; i++)
            {
                _HandoverFInish.Add(false);
            }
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
            Description = "E84-" + index + ",Description-" + Description;
            Logger("Alarm", Description, "E84");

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
            //  throw new NotImplementedException();
            string Description = "E84-" + index + ",Event-" + EventType.ToString() + ",Result-";

            if (Result)
                Description += "True";
            else
                Description += "False";

            if (Result)
            {
                if (EventType == E84Unit_Cantops.E84ActiveEvt.HandoverFInish)
                {
                    Logger("E84", "HandoverFInish index:" + index, "System");

                    _HandoverFInish[index] = true;
                }
            }

            Logger("E84", Description, "E84");
        }



        private void E84ActiveControl1_WriteLogEvt(int level, string Description)
        {
            Logger("E84", Description);
            //  throw new NotImplementedException();
        }

        public void Logger(string SubTitle, string Description, string Key = "E84")
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate () { Logger(SubTitle, Description, Key); }));
                return;
            }

            e84Control_Cantops1.Log.WriteSystemLog("[" + SubTitle + "]:" + Description);
        }


        public void Reset(int index)
        {
            e84Control_Cantops1.E84_Unit[index].ResetE84ActiveUnit();
            _HandoverFInish[index] = false;
            // Thread.Sleep(1000);
        }

        public bool UnloadStart(int index, int station)
        {
            SetStation(index, station, 0);
            return UnloadStart(index);
        }

        public bool LoadStart(int index, int station)
        {
            SetStation(index, 0, station);
            return LoadStart(index);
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

        public bool UnloadStart(int index)
        {
            if (SimulationMode)
                return true;

            bool _result = false;
            _result = e84Control_Cantops1.E84_Unit[index].E84TheadRun(E84Unit_Cantops.E84ActiveEvt.UnloadStart);

            if (_result)
                Logger("E84", "UnloadStart Done", "System");
            else
                Logger("E84", "UnloadStart Fail", "System");

            return _result;
        }

        public bool LoadStart(int index)
        {
            if (SimulationMode)
                return true;

            bool _result = false;
            _result = e84Control_Cantops1.E84_Unit[index].E84TheadRun(E84Unit_Cantops.E84ActiveEvt.LoadStart);

            if (_result)
                Logger("E84", "LoadStart Done", "System");
            else
                Logger("E84", "LoadStart Fail", "System");

            return _result;
        }

        public bool SwapStart(int index)
        {
            if (SimulationMode)
                return true;

            bool _result = false;
            _result = e84Control_Cantops1.E84_Unit[index].E84TheadRun(E84Unit_Cantops.E84ActiveEvt.SwapStart);

            if (_result)
                Logger("E84", "SwapStart Done", "System");
            else
                Logger("E84", "SwapStart Fail", "System");

            return _result;
        }

        public bool TransferStart(int index)
        {
            if (SimulationMode)
                return true;

            bool _result = false;

            _result = e84Control_Cantops1.E84_Unit[index].TransferStart();

            if (_result)
                Logger("E84", "TransferStart Done", "System");
            else
                Logger("E84", "TransferStart Fail", "System");

            return _result;
        }

        public bool TransferCarrierCheck(int index)
        {
            if (SimulationMode)
                return true;

            bool _result = false;

            _result = e84Control_Cantops1.E84_Unit[index].TransferCarrierCheck();

            if (_result)
                Logger("E84", "TransferCarrierCheck Done", "System");
            else
                Logger("E84", "TransferCarrierCheck Fail", "System");



            return _result;
        }

        public bool TransferFinsih(int index)
        {
            if (SimulationMode)
                return true;

            bool _result = false;
            _HandoverFInish[index] = false;
            _result = e84Control_Cantops1.E84_Unit[index].TransferFinsih();

            if (_result)
                Logger("E84", "TransferFinsih Done", "System");
            else
                Logger("E84", "TransferFinsih Fail", "System");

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
    }
}
