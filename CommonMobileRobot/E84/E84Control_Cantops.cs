using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AML.E84
{
    public partial class E84Control_Cantops : UserControl
    {
        public AML_LogPage Log = new AML_LogPage();
        public string ModuleName = "E84";
        public E84Control_Cantops()
        {
            InitializeComponent();
        }

        public E84Unit_Cantops[] E84_Unit;
        private int E84Count;

        //一台 Adam6350 (16DI/16DO) 同時控制兩個 RF E84
        public Adam6000s Adam6350;
        public delegate void DOEventHandler(string moduleName, int index, bool result);

        public delegate void E84HandoffEvent(int index, E84Unit_Cantops.E84ActiveEvt EventType, bool Result);
        public event E84HandoffEvent E84ActiveEvent;
        public delegate void ErrorEvent(int index, int errcode, string Description);
        public event ErrorEvent E84ActiveErrorTrigger;
        public delegate void LogEvent(int level, string ErrDescription);
        public event LogEvent WriteLogEvt;
        public enum E84ActiveCtrl { StartLoad, StartUnLoad, StartSwap, TransferStart, TransferFinish, Reset };

        //Setting.xml 節點: Setting/E84/AdamIP, AdamPort, Count, TD0, TA1, TA2, TA3, TA6, WaitHOon
        //每個 E84: Setting/E84/E84_N/DIStart、DOStart (DI 取 6 點、DO 取 8 點，預設 #1=0/0)
        //E84 #2 (儲位資訊): Setting/E84/Station/Enable、StnDOStart(預設8，STN_1~7)、Valid2DO(預設15)、Go2DI(預設6)
        public void Initial(int e84Count = -1)
        {
            try
            {
                string LogPath = XML.Read("Setting", "Setting/Form1/Logfolder", "C:\\AML");
                int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
                int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));
                Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);

                string node = "Setting/E84/";
                string adamIP = XML.Read("Setting", node + "AdamIP", "192.168.8.40");
                int adamPort = Convert.ToInt32(XML.Read("Setting", node + "AdamPort", "502"));
                int count = e84Count >= 0 ? e84Count : Convert.ToInt32(XML.Read("Setting", node + "Count", "1"));

                E84_Unit = new E84Unit_Cantops[] { e84Unit_Cantops1, e84Unit_Cantops2 };
                E84Count = Math.Min(count, E84_Unit.Length);
                foreach (E84Unit_Cantops e84 in E84_Unit)
                    e84.Visible = false;
                e84Unit_Cantops3.Visible = false;
                e84Unit_Cantops4.Visible = false;

                Adam6350 = new Adam6000s(Adam6000s.AdammSeries.Adam6350, Log, "ADAM6350", adamIP, adamPort, 200);

                for (int i = 0; i < E84Count; i++)
                {
                    string unitNode = node + "E84_" + (i + 1) + "/";
                    int diStart = Convert.ToInt32(XML.Read("Setting", unitNode + "DIStart", (i * 8).ToString()));
                    int doStart = Convert.ToInt32(XML.Read("Setting", unitNode + "DOStart", (i * 8).ToString()));
                    int[] di_index = Enumerable.Range(diStart, 6).ToArray();
                    int[] do_index = Enumerable.Range(doStart, 8).ToArray();

                    E84Unit_Cantops unit = E84_Unit[i];
                    unit.Initialize(i, di_index, do_index);
                    unit.TD0 = Convert.ToInt32(XML.Read("Setting", node + "TD0", unit.TD0.ToString()));
                    unit.TA1 = Convert.ToInt32(XML.Read("Setting", node + "TA1", unit.TA1.ToString()));
                    unit.TA2 = Convert.ToInt32(XML.Read("Setting", node + "TA2", unit.TA2.ToString()));
                    unit.TA3 = Convert.ToInt32(XML.Read("Setting", node + "TA3", unit.TA3.ToString()));
                    unit.TA6 = Convert.ToInt32(XML.Read("Setting", node + "TA6", unit.TA6.ToString()));
                    unit.WaitHOon = Convert.ToInt32(XML.Read("Setting", node + "WaitHOon", unit.WaitHOon.ToString()));
                    if (i == 0 && XML.Read("Setting", node + "Station/Enable", "1") == "1")
                    {
                        int stnDOStart = Convert.ToInt32(XML.Read("Setting", node + "Station/StnDOStart", "8"));
                        int valid2DO = Convert.ToInt32(XML.Read("Setting", node + "Station/Valid2DO", "15"));
                        int go2DI = Convert.ToInt32(XML.Read("Setting", node + "Station/Go2DI", "6"));
                        unit.InitStation(Enumerable.Range(stnDOStart, 7).ToArray(), valid2DO, go2DI);
                        Log.WriteSystemLog(unit.Unitname + " Station STN DO:" + stnDOStart + "~" + (stnDOStart + 6) + " VALID2 DO:" + valid2DO + " GO2 DI:" + go2DI);
                    }
                    unit.E84DOCtrl += E84ActiveUnit1_E84DOCtrl;
                    unit.WriteLog += E84ActiveUnit1_WriteLog;
                    unit.ErrorTrigger += E84ActiveControl_ErrorTrigger;
                    unit.E84Event += E84ActiveControl_E84Event;
                    Adam6350.DI_Change += unit.DAQ_DI_Change;
                    Adam6350.DO_Change += unit.DAQ_DO_Change;
                    unit.Visible = true;
                    Log.WriteSystemLog(unit.Unitname + " DI:" + diStart + "~" + (diStart + 5) + " DO:" + doStart + "~" + (doStart + 7));
                }

                Adam6350.StartAdam();
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("E84 Initial Fail: " + ex.Message);
            }
        }

        //Event 行為
        void E84ActiveControl_E84Event(int index, E84Unit_Cantops.E84ActiveEvt EventType, bool Result)
        {
            if (E84ActiveEvent != null)
                E84ActiveEvent(index, EventType, Result);

            //DEMO
            if (EventType == E84Unit_Cantops.E84ActiveEvt.E84Ready)
            {
                /*
                 * 這邊做些事情叫ROBOT開始動，OK的往下做
                 * */
                //E84StartControl(index, E84ActiveCtrl.TransferStart);
                E84ActiveUnit1_WriteLog(1, "[快訊] E84 通知手臂可以開始動了!!!");
            }
            if (EventType == E84Unit_Cantops.E84ActiveEvt.CarrierDetect)
            {
                E84ActiveUnit1_WriteLog(1, "[快訊] E84 通知POD處理完成!!!!!");
            }

        }
        private void E84ActiveControl_ErrorTrigger(int index, int errcode, string Description)
        {
            if (E84ActiveErrorTrigger != null)
                E84ActiveErrorTrigger(index, errcode, Description);
        }

        //DO Control
        void E84ActiveUnit1_E84DOCtrl(int index, bool OnOff)
        {
            if (Adam6350 != null && Adam6350.IsConnect)
                Adam6350.SetDO(index, OnOff);
        }

        //User Control
        public bool E84StartControl(int index, E84ActiveCtrl Actiontype)
        {
            switch (Actiontype)
            {
                case E84ActiveCtrl.StartLoad:
                    return E84_Unit[index].HandShakeStart(E84Unit_Cantops.E84ActiveEvt.LoadStart);
                    break;
                case E84ActiveCtrl.StartUnLoad:
                    return E84_Unit[index].HandShakeStart(E84Unit_Cantops.E84ActiveEvt.UnloadStart);
                    break;
                case E84ActiveCtrl.StartSwap:
                    return E84_Unit[index].SwapStart();
                    break;
                case E84ActiveCtrl.TransferStart:
                    return E84_Unit[index].TransferStart();
                    break;
                case E84ActiveCtrl.TransferFinish:
                    return E84_Unit[index].TransferFinsih();
                    break;
                case E84ActiveCtrl.Reset:
                    E84_Unit[index].ResetE84ActiveUnit();
                    return true;
                    break;
                default:
                    return false;
            }
        }

        //Log Event
        private void E84ActiveUnit1_WriteLog(int LogLevel, string Description)
        {
            Log.WriteSystemLog(Description);
            if (WriteLogEvt != null)
                WriteLogEvt(LogLevel, Description);
        }
    }
}
