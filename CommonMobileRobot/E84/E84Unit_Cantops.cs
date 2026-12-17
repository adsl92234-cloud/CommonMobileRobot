using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO.Ports;

namespace AML.E84
{
    public partial class E84Unit_Cantops : UserControl
    {
        public E84Unit_Cantops()
        {
            InitializeComponent();
            this.Disposed += (s, e) => Shutdown();
        }

        private volatile bool _shutdown;
        public void Shutdown()
        {
            _shutdown = true;
        }

        public class E84StateRecord
        {
            public E84State state;
            public DateTime state_start_time;
        }

        //===== Variable Setting 基本變數宣告 ===== 2026 0223 修改交握 Porbecard MR 多了開關門 ㄚㄚㄚ
        private string _unitname;
        private int e84index;
        //===== Note: The DIO Sensor is designed using DIO ADAM5055s =====
        //===== Pin Assignment: 8N+1~8=DO  8N+7~16=DI =====
        public enum e84output { Valid = 0, Cs0, Cs1, Tr_req, Busy, Compt,  Cont, Select }
        private enum e84input { L_req = 0, U_req, Ready, Ho_Av, ES, Go }
        public enum E84State { Idle, Initiate, Cs0_On, L_ReqOn, U_reqOn, Tr_req, ReadyOn, Tr_Start, Carrier_Done, Tr_Finish, Wait_Complete, Wait_SwapLoad, Error, Cs1_On, Door_Moving, Door_Done }
        public enum E84ActiveEvt { LoadStart, UnloadStart, E84Ready, TransferStart, CarrierDetect, TransferFinish, SwapStart, HandoverFInish, DoorMovingStart_Load, DoorMovingStart_Unload }
        private int[] DI_E84in_index = new int[6] { 0, 1, 2, 3, 4, 5 };
        private int[] DO_E84out_index = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };
        private bool valid, cs0, trreq, busy, compt, select, lreq, ureq, ready, ho_av, es, go, cont, cs1; //e84 signal
        private bool Status_Check_OK;

        //===== E84 #2 儲位資訊 (STN_1~7 + VALID2 + GO2) =====
        private int[] StationDO = null;
        private int Valid2DO = -1;
        private int Go2DI = -1;
        private bool go2 = false;
        private bool stationOutputOn = false;
        private bool valid2On = false;
        private volatile bool outputClearInterrupted;
        public bool HasStation { get { return StationDO != null && Valid2DO >= 0 && Go2DI >= 0; } }
        /// <summary>取料(Unload)輪的儲位 (以 STN_1~7 二進位輸出，1~127)</summary>
        public int UnloadStationNo = 0;
        /// <summary>放料(Load)輪的儲位 (以 STN_1~7 二進位輸出，1~127)</summary>
        public int LoadStationNo = 0;
        public bool Go2 { get { return go2; } }
        public enum E84HandoffType { Load, Unload }
        public E84StateRecord CurrentState = new E84StateRecord();
        public E84StateRecord NextState = new E84StateRecord();
        public E84HandoffType E84Handoff;
        private e84input Changed_DI;
        private e84output Changed_DO;
        private static object stateLock = new object();
        private bool SwapFlag = false;
        private bool StateChanging = false;
        private bool initiateRequestLogged;
        /// <summary>本輪交握後還有下一輪連續取放：CONT 由本輪 BUSY 前 ON 起保持，直到最後一輪 BUSY 前才 OFF</summary>
        private volatile bool ContinueNext = false;
        private bool ExpectCont { get { return SwapFlag || ContinueNext; } }

        //開關門交握
        public bool DoorMovingFlag = false;

        //=====Timeout 時間=====
        private int _TD0 = 1000;
        private int _TA1 = 2000;
        private int _TA2 = 2000;
        private int _TA3 = 2000;
        private int _TA6 = 60000;
        public int WaitHOon = 3000;

        public int TD0
        {
            set
            {
                _TD0 = value;
            }
            get
            {
                return _TD0;
            }
        }
        public int TA1
        {
            set
            {
                _TA1 = value;
            }
            get
            {
                return _TA1;
            }
        }
        public int TA2
        {
            set
            {
                _TA2 = value;
            }
            get
            {
                return _TA2;
            }
        }
        public int TA3
        {
            set
            {
                _TA3 = value;
            }
            get
            {
                return _TA3;
            }
        }
        public int TA6
        {
            set
            {
                _TA6 = value;
            }
            get
            {
                return _TA6;
            }
        }

        //===== Get & Set 變數存取子宣告 =====
        public string Unitname
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke((MethodInvoker)delegate() { Unitname = value; });
                    return;
                }
                _unitname = value;
                groupBox_E84.Text = value;
            }
            get
            {
                return _unitname;
            }
        }
        //===== DO Signal (Set From Active Side: valid, cs0, trreq, busy,compt,select) =====
        private bool Valid
        {
            set
            {
                if (!value)
                {
                    if (CurrentState.state == E84State.Wait_Complete)
                    {
                        if ((!Cs0 && !DoorMovingFlag) & (!Cs1 && DoorMovingFlag) & (!Compt))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                if (SwapFlag)
                                {
                                    NextState.state = E84State.Wait_SwapLoad;
                                    NextState.state_start_time = DateTime.Now;
                                    E84Handoff = E84HandoffType.Load;
                                }
                                else
                                {
                                    NextState.state = E84State.Idle;
                                    NextState.state_start_time = DateTime.Now;
                                    SenE84Event(E84ActiveEvt.HandoverFInish, true);
                                    //SetE84DO(e84output.Select, true);  
                                }
                            }
                        }
                    }
                }
                valid = value;

                if (valid)
                    btn_Valid.BackColor = Color.LightGreen;
                else
                    btn_Valid.BackColor = Color.Red;
            }
            get
            {
                return valid;
            }
        }
        private bool Cs0
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke((MethodInvoker)delegate() { Cs0 = value; });
                    return;
                }
                if (value)
                {
                    if ((CurrentState.state == E84State.Initiate) || (CurrentState.state == E84State.Wait_SwapLoad))
                    {
                        if (NextState.state != E84State.Error)
                        {
                            NextState.state = E84State.Cs0_On;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                    if (InvokeRequired)
                    {
                        this.Invoke((MethodInvoker)delegate() { label_E84Status.Text = "Busy"; label_E84Status.BackColor = Color.LightPink; });
                    }
                    //label_E84Status.Text = "Busy";
                    //label_E84Status.BackColor = Color.LightPink;
                }
                else
                {
                    if (CurrentState.state == E84State.Wait_Complete)
                    {
                        if ((!Valid) & (!Compt))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                if (SwapFlag)
                                {
                                    NextState.state = E84State.Wait_SwapLoad;
                                    NextState.state_start_time = DateTime.Now;
                                }
                                else
                                {
                                    NextState.state = E84State.Idle;
                                    NextState.state_start_time = DateTime.Now;
                                    SenE84Event(E84ActiveEvt.HandoverFInish, true);
                                    //SetE84DO(e84output.Select, true);
                                }
                            }
                        }
                    } if (InvokeRequired)
                    {
                        this.Invoke((MethodInvoker)delegate() { label_E84Status.Text = "Idle"; label_E84Status.BackColor = Color.LightGreen; });
                    }
                    //label_E84Status.Text = "Idle";
                    //label_E84Status.BackColor = Color.LightGreen;
                }
                cs0 = value;
                if (cs0)
                    btn_CS0.BackColor = Color.LightGreen;
                else
                    btn_CS0.BackColor = Color.Red;
            }
            get
            {
                return cs0;
            }
        }
        private bool Cs1
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke((MethodInvoker)delegate() { Cs1 = value; });
                    return;
                }
                if (value)
                {
                    if ((CurrentState.state == E84State.Initiate) || (CurrentState.state == E84State.Wait_SwapLoad))
                    {
                        if (NextState.state != E84State.Error)
                        {
                            NextState.state = E84State.Cs1_On;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                    if (InvokeRequired)
                    {
                        this.Invoke((MethodInvoker)delegate() { label_E84Status.Text = "Busy"; label_E84Status.BackColor = Color.LightPink; });
                    }
                    //label_E84Status.Text = "Busy";
                    //label_E84Status.BackColor = Color.LightPink;
                }
                else
                {
                    DoorMovingFlag = false;
                    if (CurrentState.state == E84State.Wait_Complete)
                    {
                        if ((!Valid) & (!Compt))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                if (SwapFlag)
                                {
                                    NextState.state = E84State.Wait_SwapLoad;
                                    NextState.state_start_time = DateTime.Now;
                                }
                                else
                                {
                                    NextState.state = E84State.Idle;
                                    NextState.state_start_time = DateTime.Now;
                                    SenE84Event(E84ActiveEvt.HandoverFInish, true);
                                    //SetE84DO(e84output.Select, true);
                                }
                            }
                        }
                    }
                    if (InvokeRequired)
                    {
                        this.Invoke((MethodInvoker)delegate() { label_E84Status.Text = "Idle"; label_E84Status.BackColor = Color.LightGreen; });
                    }
                    //label_E84Status.Text = "Idle";
                    //label_E84Status.BackColor = Color.LightGreen;
                }
                cs1 = value;

                if (cs1)
                    btn_CS1.BackColor = Color.LightGreen;
                else
                    btn_CS1.BackColor = Color.Red;
            }
            get
            {
                return cs1;
            }
        }
        private bool Compt
        {
            set
            {
                if (value)  //Compt signal On,State Change to Tr_Start
                {
                    if (CurrentState.state == E84State.Carrier_Done)
                    {
                        if ((!Tr_req) & (!Busy))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                NextState.state = E84State.Tr_Finish;
                                NextState.state_start_time = DateTime.Now;
                            }
                        }
                    }
                }
                else    //Busy signal Off, E84 State Change to Tr_Finish
                {
                    if (CurrentState.state == E84State.Wait_Complete)
                    {
                        if ((!Cs0) & (!Valid))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                if (SwapFlag)
                                {
                                    NextState.state = E84State.Wait_SwapLoad;
                                    NextState.state_start_time = DateTime.Now;
                                }
                                else
                                {
                                    NextState.state = E84State.Idle;
                                    NextState.state_start_time = DateTime.Now;
                                    SenE84Event(E84ActiveEvt.HandoverFInish, true);
                                    //SetE84DO(e84output.Select, true);
                                }
                            }
                        }
                    }
                }
                compt = value;

                if (compt)
                    btn_Compt.BackColor = Color.LightGreen;
                else
                    btn_Compt.BackColor = Color.Red;
            }
            get
            {
                return compt;
            }
        }
        private bool Tr_req
        {
            set
            {
                if (value)  //Tr_req signal On, E84 State Change to Tr_req
                {
                    if ((CurrentState.state == E84State.L_ReqOn) || (CurrentState.state == E84State.U_reqOn))
                    {
                        if (NextState.state != E84State.Error)
                        {
                            NextState.state = E84State.Tr_req;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                }
                else    //Tr_req signal Off, E84 State Change to Tr_Finish
                {
                    if (CurrentState.state == E84State.Carrier_Done)
                    {
                        if ((!Busy) & (Compt))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                NextState.state = E84State.Tr_Finish;
                                NextState.state_start_time = DateTime.Now;
                            }
                        }
                    }
                }
                trreq = value;

                if (trreq)
                    btn_TRREQ.BackColor = Color.LightGreen;
                else
                    btn_TRREQ.BackColor = Color.Red;
            }
            get
            {
                return trreq;
            }
        }
        private bool Busy
        {
            set
            {
                if (value)  //Busy signal On,State Change to Tr_Start
                {
                    if (CurrentState.state == E84State.ReadyOn)
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.Tr_Start;
                            NextState.state_start_time = DateTime.Now;
                            busy = value;
                            if (InvokeRequired)
                            {
                                this.Invoke((MethodInvoker)delegate() { label_E84Status.Text = "Busy"; label_E84Status.BackColor = Color.Pink; });
                            }
                            //label_E84Status.Text = "Busy";
                        }
                    }
                }
                else    //Busy signal Off, E84 State Change to Tr_Finish
                {
                    if (CurrentState.state == E84State.Carrier_Done)
                    {
                        if ((!Tr_req) & (Compt))
                        {
                            if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                            {
                                NextState.state = E84State.Tr_Finish;
                                NextState.state_start_time = DateTime.Now;
                            }
                        }
                    }
                }
                busy = value;

                if (busy)
                    btn_Busy.BackColor = Color.LightGreen;
                else
                    btn_Busy.BackColor = Color.Red;
            }
            get
            {
                return busy;
            }
        }
        private bool Sel_Enable
        {

            set
            {
                if (InvokeRequired)
                {
                    this.Invoke((MethodInvoker)delegate() { Sel_Enable = value; });
                    return;
                }
                if (value)
                {
                    //label_Enable.Text = "Disabled";
                    //label_Enable.BackColor = Color.LightPink;
                }
                else
                {
                    //label_Enable.Text = "Enabled";
                    //label_Enable.BackColor = Color.LightGreen;
                }
                select = value;

                if (select)
                    btn_Select.BackColor = Color.LightGreen;
                else
                    btn_Select.BackColor = Color.Red;
            }
            get
            {
                return select;
            }
        }
        private bool Cont
        {
            set
            {
                if (value)
                {
                }
                else
                {
                }
                cont = value;

                if (cont)
                    btn_Cont.BackColor = Color.LightGreen;
                else
                    btn_Cont.BackColor = Color.Red;
            }
            get
            {
                return cont;
            }
        }

        //===== DI Signal (Send From Passive Side: lreq, ureq, ready, ho_av, es, go) =====
        public bool L_req
        {
            set
            {
                if (value)  //L_Req On,State Change to L_reqOn
                {
                    //區分是要開關門(CS1) 還是要 取放卡(CS0)
                    if ((CurrentState.state == E84State.Cs0_On) & (E84Handoff == E84HandoffType.Load))
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.L_ReqOn;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                    else if ((CurrentState.state == E84State.Cs1_On) & (E84Handoff == E84HandoffType.Load))
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.L_ReqOn;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                    if ((E84Handoff == E84HandoffType.Unload))
                    {
                        NextState.state = E84State.Error;
                        NextState.state_start_time = DateTime.Now;
                        SenE84Error(4318407, "Load Job but passive request Unload");
                    }
                }
                else   //L_Req Off means Carrier On,State Change to CarrierDone
                {
                    if ((CurrentState.state == E84State.Tr_Start) & (E84Handoff == E84HandoffType.Load))
                    {
                        if (NextState.state != E84State.Error)
                        {
                            NextState.state = E84State.Carrier_Done;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                }
                lreq = value;

                if (lreq)
                    btn_L_Req.BackColor = Color.LightGreen;
                else
                    btn_L_Req.BackColor = Color.Red;
            }
            get
            {
                return lreq;
            }
        }
        public bool U_req
        {
            set
            {
                if (value)  //U_Req On,State Change to U_reqOn
                {
                    if ((CurrentState.state == E84State.Cs0_On) & (E84Handoff == E84HandoffType.Unload))
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.U_reqOn;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                    else if ((CurrentState.state == E84State.Cs1_On) & (E84Handoff == E84HandoffType.Unload))
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.U_reqOn;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                    if ((E84Handoff == E84HandoffType.Load))
                    {
                        NextState.state = E84State.Error;
                        NextState.state_start_time = DateTime.Now;
                        SenE84Error(4318408, "Unload Job but passive request Load");
                    }
                }
                else    //U_Req Off means CarrierOff,State Change to CarrierDone
                {
                    if ((CurrentState.state == E84State.Tr_Start) & (E84Handoff == E84HandoffType.Unload))
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.Carrier_Done;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                }
                ureq = value;

                if (ureq)
                    btn_U_Req.BackColor = Color.LightGreen;
                else
                    btn_U_Req.BackColor = Color.Red;
            }
            get
            {
                return ureq;
            }
        }
        public bool Ready
        {
            set
            {
                if (value)  //Ready signal On, E84 State Change to Ready
                {
                    if (CurrentState.state == E84State.Tr_req)
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.ReadyOn;
                            NextState.state_start_time = DateTime.Now;

                            if (InvokeRequired)
                            {
                                this.Invoke((MethodInvoker)delegate() { label_E84Status.Text = "Wait_Trreq"; label_E84Status.BackColor = Color.Red; });
                            }
                            //label_E84Status.Text = "Wait_Trreq";

                        }
                    }
                }
                else    //Ready signal Off means CarrierOff, E84 State Change to Wait_Complete
                {
                    if (CurrentState.state == E84State.Tr_Finish)
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.Wait_Complete;
                            NextState.state_start_time = DateTime.Now;
                        }
                    }
                }
                ready = value;

                if (ready)
                    btn_Ready.BackColor = Color.LightGreen;
                else
                    btn_Ready.BackColor = Color.Red;
            }
            get
            {
                return ready;
            }
        }
        public bool Ho_Av
        {
            set
            {
                ho_av = value;

                if (ho_av)
                    btn_HOAV.BackColor = Color.LightGreen;
                else
                    btn_HOAV.BackColor = Color.Red;
            }
            get
            {
                return ho_av;
            }
        }
        public bool ES
        {
            set
            {
                es = value;

                if (es)
                    btn_ES.BackColor = Color.LightGreen;
                else
                    btn_ES.BackColor = Color.Red;
            }
            get
            {
                return es;
            }
        }
        public bool Go
        {
            set
            {
                go = value;

                if (go)
                    btn_Go.BackColor = Color.LightGreen;
                else
                    btn_Go.BackColor = Color.Red;
            }
            get
            {
                return go && (!HasStation || go2);
            }
        }

        //===== Event =====
        public delegate void E84HandoffEvent(int index, E84ActiveEvt EventType, bool Result);
        public event E84HandoffEvent E84Event;
        public delegate void ErrorEvent(int index, int errcode, string Description);
        public event ErrorEvent ErrorTrigger;
        public delegate bool E84_DO_Ctrl_Event(int index, bool OnOff);
        public event E84_DO_Ctrl_Event E84DOCtrl;
        //Level0:Trace   Level1:Debug    Level2:Info 
        public delegate void LogEvent(int LogLevel, string Description);
        public event LogEvent WriteLog;
        public event Action<int, bool, int, string> WriteSignalLog;

        private void LogSignal(int index, bool output, int level, string description)
        {
            WriteSignalLog?.Invoke(index, output, level, description);
        }

        //===== Initialize =====
        public void InitStation(int[] stationDO, int valid2DO, int go2DI)
        {
            StationDO = stationDO;
            Valid2DO = valid2DO;
            Go2DI = go2DI;
        }

        private void SetRawDO(int doIndex, bool onOff)
        {
            if (onOff && outputClearInterrupted)
                return;
            try
            {
                if (E84DOCtrl != null)
                    E84DOCtrl(doIndex, onOff);
            }
            catch
            {
            }
        }

        private void SetStationOutputs(bool on)
        {
            if (!HasStation)
                return;
            if (on)
            {
                if (stationOutputOn)
                    return;
                int stn = (E84Handoff == E84HandoffType.Load) ? LoadStationNo : UnloadStationNo;
                int stnMax = (1 << StationDO.Length) - 1;
                if (stn < 1 || stn > stnMax)
                {
                    SenE84Error(4318414, "Station number invalid: " + stn + " (1~" + stnMax + ")");
                    NextState.state = E84State.Error;
                    return;
                }
                stationOutputOn = true;
                // STN_1~STN_n 為 slot 的二進位表示 (STN_1 = bit0)，例如 slot 3 = STN_1 + STN_2
                var onList = new List<string>();
                for (int i = 0; i < StationDO.Length; i++)
                {
                    bool bit = ((stn >> i) & 1) == 1;
                    SetRawDO(StationDO[i], bit);
                    if (bit) onList.Add("STN_" + (i + 1));
                }
                LogSignal(1, true, 2, "Command station output slot " + stn + " (" + string.Join("+", onList) + ") ON");
            }
            else
            {
                if (!stationOutputOn)
                    return;
                stationOutputOn = false;
                for (int i = 0; i < StationDO.Length; i++)
                    SetRawDO(StationDO[i], false);
                LogSignal(1, true, 2, "Command station output STN OFF");
            }
        }

        private void SetValid2(bool on)
        {
            if (!HasStation || valid2On == on)
                return;
            valid2On = on;
            SetRawDO(Valid2DO, on);
            LogSignal(1, true, 2, "Command station output VALID2 " + (on ? "ON" : "OFF"));
        }

        public void Initialize(int index, int[] DI_Index, int[] DO_Index)
        {
            Unitname = "E84#" + (index + 1).ToString();
            e84index = index;

            DI_E84in_index = DI_Index;
            DO_E84out_index = DO_Index;

            CurrentState.state = E84State.Idle;
            CurrentState.state_start_time = DateTime.Now;
            NextState.state = E84State.Idle;
            NextState.state_start_time = DateTime.Now;
            Thread Mainloop = new Thread(StateMachineLoop);
            Mainloop.IsBackground = true;
            Mainloop.Start();
        }

        //===== MainLoop =====
        public void StateMachineLoop()
        {
            while (!_shutdown)
            {
                //確認是否轉到新的State
                if (CurrentState.state != NextState.state)
                {
                    CurrentState.state = NextState.state;
                    CurrentState.state_start_time = NextState.state_start_time;
                    StateChanging = false;
                    if (CurrentState.state == E84State.Initiate)
                        initiateRequestLogged = false;
                    switch (CurrentState.state)
                    {
                        //case E84State.Cs_On:
                        //    break;
                        case E84State.Cs0_On:
                            break;
                        case E84State.Cs1_On:
                            break;
                        case E84State.ReadyOn:
                            SenE84Event(E84ActiveEvt.E84Ready, true);
                            break;
                        case E84State.Tr_Start:
                            SenE84Event(E84ActiveEvt.TransferStart, true);
                            break;
                        case E84State.Carrier_Done:
                            SenE84Event(E84ActiveEvt.CarrierDetect, true);
                            break;
                        case E84State.Tr_Finish:
                            SenE84Event(E84ActiveEvt.TransferFinish, true);
                            break;
                        default:
                            break;
                    }
                    WriteLog(2, "===> State Change to: " + CurrentState.state.ToString());
                }

                //Check Current State 
                Status_Check_OK = CheckAllSignalAndTimeout();
                if (!Status_Check_OK)
                    NextState.state = E84State.Error;

                Thread.Sleep(50);
                SetE84SignalinNewState();
                Thread.Sleep(50);
            }
        }

        //===== Event Control =====
        private void SenE84Event(E84ActiveEvt evt, bool onoff)
        {
            if (E84Event != null)
                E84Event(e84index, evt, onoff);
        }
        private void SenE84Error(int errcode, string description)
        {
            if (ErrorTrigger != null)
                ErrorTrigger(e84index, errcode, description);
        }

        private void groupBox_E84_Enter(object sender, EventArgs e)
        {

        }

        //===== Internal Function =====
        private bool CheckAllSignalAndTimeout()
        {
            switch (CurrentState.state)
            {
                case E84State.Cs0_On:
                case E84State.Cs1_On:
                case E84State.L_ReqOn:
                case E84State.U_reqOn:
                case E84State.Tr_req:
                case E84State.ReadyOn:
                case E84State.Tr_Start:
                case E84State.Carrier_Done:
                case E84State.Tr_Finish:
                case E84State.Wait_SwapLoad:
                    if (!Go)
                    {
                        SenE84Error(4318413, "GO1/GO2 Off during E84 handshake duration");
                        return false;
                    }
                    break;
            }
            switch (CurrentState.state)
            {
                case E84State.Initiate:
                    if ((DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > WaitHOon)
                    {
                        SenE84Error(4318401, "Go on and wait HO_AV On fail");
                        return false;
                    }
                    if (Go && Ho_Av)
                    {
                        if (!initiateRequestLogged)
                        {
                            WriteLog(1, "Initiate: GO and HO_AV ON; requesting " + (DoorMovingFlag ? "CS_1" : "CS_0") + " ON");
                            initiateRequestLogged = true;
                        }
                        if (DoorMovingFlag)
                            SetE84DO(e84output.Cs1, true);  //開關門交握
                        else
                            SetE84DO(e84output.Cs0, true);  //取放卡交握

                        // 有 E84 #2 儲位輸出時，VALID 與 VALID2 於 STN 輸出後才 ON (CS_ON 狀態處理)
                        if (!HasStation)
                            SetE84DO(e84output.Valid, true);
                    }
                    return true;
                case E84State.Cs0_On:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if ((!Valid) & (DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > TD0)
                    {
                        SenE84Error(4318404, "TD0 Timeout: Valid signal not set ON in time");
                        return false;
                    }
                    else if ((DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > TA1)
                    {
                        SenE84Error(4318405, "TA1 Timeout: LREQ/UREQ signal not set ON in time");
                        return false;
                    }
                    else if (!Cs0)   //Signal Should be Off
                    {
                        SenE84Error(4318406, "CS Off during E84 handshake duration");
                        return false;
                    }
                    else if (Ready || Tr_req || Busy || Compt)   //Signal Should be Off
                    {
                        SenE84Error(4318406, "Signal Error after Cs On");
                        return false;
                    }
                    //20191106 Modify
                    else if (L_req)   //Signal Should be Off
                    {
                        if ((E84Handoff == E84HandoffType.Load))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                NextState.state = E84State.L_ReqOn;
                                NextState.state_start_time = DateTime.Now;
                            }
                            return true;
                        }
                        else
                        {
                            SenE84Error(4318407, "Load Job but passive request Unload");
                            return false;
                        }

                    }
                    else if (U_req)
                    {
                        if ((E84Handoff == E84HandoffType.Unload))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                NextState.state = E84State.U_reqOn;
                                NextState.state_start_time = DateTime.Now;
                            }
                            return true;
                        }
                        else
                        {
                            SenE84Error(4318408, "Unload Job but passive request Load");
                            return false;
                        }
                    }
                    else
                        return true;
                case E84State.Cs1_On:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if ((!Valid) & (DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > TD0)
                    {
                        SenE84Error(4318404, "TD0 Timeout: Valid signal not set ON in time");
                        return false;
                    }
                    else if ((DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > TA1)
                    {
                        SenE84Error(4318405, "TA1 Timeout: LREQ/UREQ signal not set ON in time");
                        return false;
                    }
                    else if (!Cs1)   //Signal Should be Off
                    {
                        SenE84Error(4318406, "CS Off during E84 handshake duration");
                        return false;
                    }
                    else if (Ready || Tr_req || Busy || Compt)   //Signal Should be Off
                    {
                        SenE84Error(4318406, "Signal Error after Cs On");
                        return false;
                    }
                    //20191106 Modify
                    else if (L_req)   //Signal Should be Off
                    {
                        if ((E84Handoff == E84HandoffType.Load))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                NextState.state = E84State.L_ReqOn;
                                NextState.state_start_time = DateTime.Now;
                            }
                            return true;
                        }
                        else
                        {
                            SenE84Error(4318407, "Load Job but passive request Unload");
                            return false;
                        }

                    }
                    else if (U_req)
                    {
                        if ((E84Handoff == E84HandoffType.Unload))
                        {
                            if (NextState.state != E84State.Error)
                            {
                                NextState.state = E84State.U_reqOn;
                                NextState.state_start_time = DateTime.Now;
                            }
                            return true;
                        }
                        else
                        {
                            SenE84Error(4318408, "Unload Job but passive request Load");
                            return false;
                        }
                    }
                    else
                        return true;
                case E84State.L_ReqOn:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid) || (!L_req)) //Signal Should be On 需區分 是開關門 還是 取放卡
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, CS0,Valid or L_req abnormal off.");
                        return false;
                    }
                    else if (Ready || U_req)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error, Ready or U_req signal abnormal ON.");
                        return false;
                    }
                    else if (Busy || Compt)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error, BUSY or COMPT abnormal ON");
                        return false;
                    }
                    else
                        return true;
                case E84State.U_reqOn:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid) || (!U_req)) //Signal Should be On  需區分 是開關門 還是 取放卡
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, CS0,Valid or U_req abnormal off.");
                        return false;
                    }
                    else if (Ready || L_req)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error, Ready or L_req signal abnormal ON.");
                        return false;
                    }
                    else if (Busy || Compt)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error, BUSY or COMPT abnormal ON");
                        return false;
                    }
                    else
                        return true;
                case E84State.Tr_req:

                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if (E84Handoff == E84HandoffType.Load)
                    {
                        if ((!L_req) || (U_req))
                        {
                            SenE84Error(4318409, "Sequence error during E84 Handshake,LREQ or Ureq abnormal.");
                            return false;
                        }
                    }
                    else //Unload
                    {
                        if ((!U_req) || (L_req))
                        {
                            SenE84Error(4318409, "Sequence error during E84 Handshake,LREQ or Ureq abnormal.");
                            return false;
                        }
                    }
                    if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid) || (!Tr_req)) //Signal Should be On 需區分 是開關門 還是 取放卡
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, CS0,Valid or Tr-Req abnormal off.");
                        return false;
                    }
                    else if (Busy || Compt)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, BUSY or COMPT abnormal Off.");
                        return false;
                    }
                    else if ((DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > TA2)
                    {
                        SenE84Error(4318410, "TA2 Timeout: Ready signal not set ON in time.");
                        return false;
                    }
                    else if (Ready)
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.ReadyOn;
                            NextState.state_start_time = DateTime.Now;
                        }
                        return true;
                    }
                    else
                        return true;

                case E84State.ReadyOn:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if (E84Handoff == E84HandoffType.Load)
                    {
                        if ((!L_req) || (U_req))
                        {
                            SenE84Error(4318409, "Sequence error during E84 Handshake,LREQ or Ureq abnormal");
                            return false;
                        }
                    }
                    else //Unload
                    {
                        if ((!U_req) || (L_req))
                        {
                            SenE84Error(4318409, "Sequence error during E84 Handshake,LREQ or Ureq abnormal");
                            return false;
                        }
                    }

                    if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid)) //Signal Should be On  需區分 是開關門 還是 取放卡
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, CS or Valid abnormal OFF");
                        return false;
                    }
                    if ((!Tr_req) || (!Ready)) //Signal Should be On
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, Ready or Tr_req abnormal OFF");
                        return false;
                    }
                    if (Compt)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake,Compt signal abnormal On");
                        return false;
                    }
                    else
                        return true;
                case E84State.Tr_Start:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if (E84Handoff == E84HandoffType.Load)
                    {
                        if ((!L_req) || (U_req))
                        {
                            SenE84Error(4318409, "Sequence error ,L_req or U_req sig error.");
                            return false;
                        }
                    }
                    else //Unload
                    {
                        if ((!U_req) || (L_req))
                        {
                            SenE84Error(4318409, "Sequence error ,L_req or U_req sig error.");
                            return false;
                        }
                    }
                    // SWAP 或連續取放時 CONT 要 ON；CONT 與 BUSY 同時寫出，DO 回讀可能分批更新，保留緩衝時間
                    if ((ExpectCont ^ Cont) && (DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > 500)
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake,Cont should On in swap squence.");
                        return false;
                    }
                    if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid) || (!Tr_req) || (!Ready) || (!Busy)) //Signal Should be On  需區分 是開關門 還是 取放卡
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake");
                        return false;
                    }
                    else if (Compt)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake");
                        return false;
                    }
                    else
                        return true;
                case E84State.Carrier_Done:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    //20191126 modified
                    if (!StateChanging)
                    {
                        if ((!Tr_req) || (!Ready) || (!Busy)) //Signal Should be On
                        {
                            if (!Ready)
                                SenE84Error(4318409, "Sequence error during E84 Handshake,Ready abnormal OFF.");
                            else if (!Busy)
                                SenE84Error(4318409, "Sequence error during E84 Handshake,Busy abnormalOFF.");
                            else
                                SenE84Error(4318409, "Sequence error during E84 Handshake,Tr_req abnormal OFF.");
                            return false;
                        }
                    }
                    if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid)) //Signal Should be On 需區分 是開關門 還是 取放卡
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, CS or Valid abnormal OFF");
                        return false;
                    }
                    else if (U_req || L_req)//Signal Should be Off
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake,U_req or L_req abnormal ON.");
                        return false;
                    }
                    else if (Compt)
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, Compt abnormal ON");
                        return false;
                    }
                    else if (ExpectCont ^ Cont) // 如果為SWAP cont要On
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake,Cont should On in swap squence.");
                        return false;
                    }
                    else
                        return true;
                case E84State.Tr_Finish:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid)) //Signal Should be On 需區分 是開關門 還是 取放卡
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, CS or Valid abnormal OFF");
                        return false;
                    }
                    if (!Compt)
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, Compt abnormal OFF");
                        return false;
                    }

                    else if (U_req || L_req || Tr_req || Busy)//Signal Should be Off
                    {
                        if (Tr_req)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Tr_req abnormal ON.");
                        else if (L_req || U_req)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,U_req or L_req abnormal ON.");
                        else
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Busy abnormal ON.");
                        return false;
                    }
                    else if (ExpectCont ^ Cont) // 如果為SWAP cont要On
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake,Cont should On in swap squence.");
                        return false;
                    }
                    else if ((DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > TA3)
                    {
                        SenE84Error(4318411, "TA3 Timeout: Ready signal not set OFF in time");
                        return false;
                    }
                    else if ((!Ready))
                    {
                        if ((NextState.state != E84State.Error) || (NextState.state != E84State.Idle))
                        {
                            NextState.state = E84State.Wait_Complete;
                            NextState.state_start_time = DateTime.Now;
                        }
                        return true;
                    }
                    else
                        return true;
                case E84State.Wait_Complete:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if (!StateChanging)
                    {
                        if ((!Cs0 && !DoorMovingFlag) || (!Cs1 && DoorMovingFlag) || (!Valid)) //Signal Should be On 需區分 是開關門 還是 取放卡
                        {
                            SenE84Error(4318409, "Sequence error during E84 Handshake, CS or Valid abnormal OFF");
                            return false;
                        }
                        if (!Compt)
                        {
                            SenE84Error(4318409, "Sequence error during E84 Handshake, Compt abnormal OFF");
                            return false;
                        }
                    }
                    if (U_req || L_req || Tr_req || Busy || Ready)//Signal Should be Off
                    {
                        if (Ready)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Ready abnormal ON.");
                        else if (L_req || U_req)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,U_req or L_req abnormal ON.");
                        else if (Busy)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Busy abnormal ON.");
                        else
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Tr_req abnormal ON.");
                        return false;
                    }
                    else if (ExpectCont ^ Cont) // 如果為SWAP cont要On
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake,Cont should On in swap squence.");
                        return false;
                    }
                    else
                        return true;
                case E84State.Wait_SwapLoad:
                    if ((!Ho_Av))    //ES & HO_AV Always On
                    {
                        SenE84Error(4318402, "HO_AV Off during E84 handshake duration");
                        return false;
                    }
                    else if (!ES)
                    {
                        SenE84Error(4318403, "ES Off during E84 handshake duration");
                        return false;
                    }
                    if ((!Cont))
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake, Cont abnormal On");
                        return false;
                    }
                    else if (Ready || L_req || U_req || Tr_req || Busy || Compt)   //Signal Should be Off
                    {
                        if (Ready)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Ready abnormal ON.");
                        else if (L_req || U_req)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,U_req or L_req abnormal ON.");
                        else if (Busy)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Busy abnormal ON.");
                        else if (Tr_req)
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Tr_req abnormal ON.");
                        else
                            SenE84Error(4318409, "Sequence error during E84 Handshake,Compt abnormal ON.");
                        return false;
                    }
                    else if (ExpectCont ^ Cont) // 如果為SWAP cont要On
                    {
                        SenE84Error(4318409, "Sequence error during E84 Handshake,Cont should On in swap squence.");
                        return false;
                    }
                    else if ((DateTime.Now - CurrentState.state_start_time).TotalMilliseconds > TA6)
                    {
                        SenE84Error(4318412, "TA6 Timeout: Swap-Load not activated in time");
                        return false;
                    }
                    else
                        return true;
                case E84State.Error:
                case E84State.Idle:
                default:
                    break;
            }
            return true;
        }
        private void SetE84SignalinNewState()
        {
            switch (CurrentState.state)
            {
                //case E84State.Cs_On:
                //    break;
                case E84State.Cs0_On:
                case E84State.Cs1_On:
                    // E84 #2 儲位輸出時序：CS_0/CS_1 ON → STN ON → 下一週期 VALID + VALID2 ON
                    if (HasStation)
                    {
                        if (!stationOutputOn)
                            SetStationOutputs(true);
                        else if (!valid2On)
                        {
                            SetValid2(true);
                            SetE84DO(e84output.Valid, true);
                        }
                    }
                    break;
                case E84State.L_ReqOn:
                case E84State.U_reqOn:
                    SetE84DO(e84output.Tr_req, true);
                    break;
                case E84State.Tr_req:
                    break;
                case E84State.ReadyOn:
                    //TEST
                    //SetE84DO(e84output.Busy, true);
                    break;
                case E84State.Tr_Start:
                    SetE84DO(e84output.Cont, ExpectCont);
                    break;
                case E84State.Carrier_Done:
                    //TEST
                    if (Cs1)
                    {
                        SetE84DO(e84output.Busy, false);
                        SetE84DO(e84output.Tr_req, false);
                        SetE84DO(e84output.Compt, true);
                    }
                    break;
                case E84State.Tr_Finish:
                    break;
                case E84State.Wait_Complete:
                    // 時序：COMPT OFF → VALID + VALID2 OFF → CS + STN OFF (CONT 由下一輪/最後一輪決定)
                    StateChanging = true;
                    SetE84DO(e84output.Compt, false);
                    SetE84DO(e84output.Valid, false);
                    SetValid2(false);

                    if (Cs1)
                        SetE84DO(e84output.Cs1, false);
                    else if (Cs0)
                        SetE84DO(e84output.Cs0, false);
                    SetStationOutputs(false);
                    break;
                case E84State.Error:
                case E84State.Wait_SwapLoad:
                case E84State.Idle:
                    SetValid2(false);
                    SetStationOutputs(false);
                    break;
            }
        }

        //===== DIO Event =====
        private readonly Dictionary<int, bool> lastDIState = new Dictionary<int, bool>();
        private readonly Dictionary<int, bool> lastDOState = new Dictionary<int, bool>();
        private readonly Dictionary<e84output, bool> lastDOCmd = new Dictionary<e84output, bool>();
        private readonly Dictionary<e84output, bool> lastDOLoggedCmd = new Dictionary<e84output, bool>();
        private readonly object doCommandLock = new object();

        private static bool UpdateSignalState(Dictionary<int, bool> states, int index, bool value)
        {
            lock (states)
            {
                bool previous;
                bool changed = !states.TryGetValue(index, out previous) || previous != value;
                states[index] = value;
                return changed;
            }
        }

        public void DAQ_DO_Change(string ModuleName, int Index, bool Result)
        {
            if (!DO_E84out_index.Contains(Index))
                return;

            Changed_DO = (e84output)Array.IndexOf(DO_E84out_index, Index);
            bool changed = UpdateSignalState(lastDOState, Index, Result);
            switch (Changed_DO)
            {
                case e84output.Busy:
                    Busy = Result;
                    break;
                case e84output.Compt:
                    Compt = Result;
                    break;
                case e84output.Cs0:
                    Cs0 = Result;
                    break;
                case e84output.Select:
                    Sel_Enable = Result;
                    break;
                case e84output.Tr_req:
                    Tr_req = Result;
                    break;
                case e84output.Valid:
                    Valid = Result;
                    break;
                case e84output.Cont:
                    Cont = Result;
                    break;
                case e84output.Cs1:
                    Cs1 = Result;
                    break;
            }
            if (changed)
                LogSignal(e84index, true, 1, "Output signal " + Changed_DO.ToString() + (Result ? " ON" : " OFF"));
        }

        public void DAQ_DI_Change(string ModuleName, int Index, bool Result)
        {
            if (HasStation && Index == Go2DI)
            {
                go2 = Result;
                if (UpdateSignalState(lastDIState, Index, Result))
                    LogSignal(1, false, 1, "Input signal GO2" + (Result ? " ON" : " OFF"));
            }
            if (!DI_E84in_index.Contains(Index))
                return;

            Changed_DI = (e84input)Array.IndexOf(DI_E84in_index, Index);
            bool changed = UpdateSignalState(lastDIState, Index, Result);
            switch (Changed_DI)
            {
                case e84input.ES:
                    ES = Result;
                    break;
                case e84input.Go:
                    Go = Result;
                    break;
                case e84input.Ho_Av:
                    Ho_Av = Result;
                    break;
                case e84input.L_req:
                    L_req = Result;
                    break;
                case e84input.Ready:
                    Ready = Result;
                    break;
                case e84input.U_req:
                    U_req = Result;
                    break;
            }
            if (changed)
                LogSignal(e84index, false, 1, "Input signal " + Changed_DI.ToString() + (Result ? " ON" : " OFF"));
        }

        public bool SetE84DO(e84output target, bool OnOff)
        {
            if (OnOff && target != e84output.Select && outputClearInterrupted)
                return false;
            try
            {
                lock (doCommandLock)
                {
                    bool last;
                    if (lastDOCmd.TryGetValue(target, out last) && last == OnOff)
                        return true;

                    bool lastLogged;
                    if (!lastDOLoggedCmd.TryGetValue(target, out lastLogged) || lastLogged != OnOff)
                    {
                        LogSignal(e84index, true, 1, "Command output " + target.ToString() + " -> " + (OnOff ? "ON" : "OFF"));
                        lastDOLoggedCmd[target] = OnOff;
                    }

                    if (E84DOCtrl == null)
                        throw new InvalidOperationException("E84 DO control handler is not initialized");
                    if (!E84DOCtrl(DO_E84out_index[(int)target], OnOff))
                        return false;
                    lastDOCmd[target] = OnOff;
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogSignal(e84index, true, 2, "Command output " + target + " -> " + (OnOff ? "ON" : "OFF") + " failed: " + ex.Message);
                return false;
            }
        }

        //===== User Control Function=====
        public void SetE84Enable(bool OnOff)
        {
            SetE84DO(e84output.Select, !OnOff);
        }
        public void SetE84Select(bool OnOff)
        {
            SetE84DO(e84output.Select, OnOff);
        }
        public bool HandShakeStart(E84ActiveEvt Cmd)
        {
            switch (Cmd)
            {
                case E84ActiveEvt.LoadStart:
                    if (!((CurrentState.state == E84State.Idle) || (CurrentState.state == E84State.Wait_SwapLoad)))
                        return false;
                    E84Handoff = E84HandoffType.Load;
                    break;
                case E84ActiveEvt.UnloadStart:
                    if (CurrentState.state != E84State.Idle)
                        return false;
                    E84Handoff = E84HandoffType.Unload;
                    break;
                case E84ActiveEvt.DoorMovingStart_Load:  //區分是要 CS0 or CS1
                    if (CurrentState.state != E84State.Idle)
                        return false;

                    E84Handoff = E84HandoffType.Load;
                    DoorMovingFlag = true;
                    break;
                case E84ActiveEvt.DoorMovingStart_Unload:  //區分是要 CS0 or CS1
                    if (CurrentState.state != E84State.Idle)
                        return false;

                    E84Handoff = E84HandoffType.Unload;
                    DoorMovingFlag = true;
                    break;
                default:
                    return false;
            }
            //SetE84DO(e84output.Select, false);
            ContinueNext = false;
            NextState.state = E84State.Initiate;
            NextState.state_start_time = DateTime.Now;
            return true;
        }
        public bool SwapStart()
        {
            if (CurrentState.state != E84State.Idle)
                return false;
            E84Handoff = E84HandoffType.Unload;
            //SetE84DO(e84output.Select, false);
            SwapFlag = true;
            ContinueNext = false;
            NextState.state = E84State.Initiate;
            NextState.state_start_time = DateTime.Now;
            return true;
        }
        public bool TransferStart()
        {
            Thread.Sleep(500);
            if (CurrentState.state != E84State.ReadyOn)
            {
                WriteLog(2, "TransferStart rejected, state=" + CurrentState.state);
                SenE84Error(4318421, "MR request TransferStart Fail");
                return false;
            }

            else
            {
                if (E84Handoff == E84HandoffType.Load)
                    SwapFlag = false;
                // CONT 先於 BUSY：SWAP 或後面還有連續取放時 ON，最後一輪於 BUSY 前 OFF
                WriteLog(2, "TransferStart: " + E84Handoff + ", CONT " + (ExpectCont ? "ON (continuous)" : "OFF (last round)") + " before BUSY ON");
                SetE84DO(e84output.Cont, ExpectCont);
                SetE84DO(e84output.Busy, true);
                return true;
            }
        }
        public bool TransferFinsih()
        {
            for (int j = 0; j < 300; j++)
            {
                if (CurrentState.state == E84State.Carrier_Done)
                {
                    WriteLog(2, "TransferFinish: BUSY OFF, TR_REQ OFF, COMPT ON");
                    StateChanging = true;
                    SetE84DO(e84output.Busy, false);
                    SetE84DO(e84output.Tr_req, false);
                    SetE84DO(e84output.Compt, true);
                    return true;
                }
                else
                {
                    if (j % 10 == 0)
                    {
                        SetE84Enable(true);
                        WriteLog(2, "Try to wake up DAQ, set E84 enable.");
                    }
                    Thread.Sleep(10);
                }

            }
            SenE84Error(4318422, "MR request TransferFinsih Fail");
            WriteLog(2, "TransferFinish fail, state=" + CurrentState.state);
            return false;
            ////if (CurrentState.state != E84State.Carrier_Done)
            ////    return false;
            ////else
            ////{
            ////    StateChanging = true;
            ////    SetE84DO(e84output.Busy, false);
            ////    SetE84DO(e84output.Tr_req, false);
            ////    SetE84DO(e84output.Compt, true);
            ////    return true;
            ////}
        }

        public bool TransferCarrierCheck()
        {
            if (CurrentState.state == E84State.Carrier_Done)
                return true;
            else
            {
                SetE84Enable(true);
                WriteLog(2, "Carrier check fail, try to wake up DAQ and set E84 enable.");
                return false;
            }
        }

        /// <summary>交握已完整結束並回到 Idle (可開始下一輪)</summary>
        public bool IsHandoverIdle
        {
            get { return CurrentState.state == E84State.Idle && NextState.state == E84State.Idle; }
        }
        public bool IsError
        {
            get { return CurrentState.state == E84State.Error || NextState.state == E84State.Error; }
        }

        public int SelectOutputIndex { get { return DO_E84out_index[(int)e84output.Select]; } }

        //===== 以下為供顯示面板(E84Panel)唯讀使用的訊號/儲位讀取，不影響既有交握邏輯 =====
        /// <summary>讀取指定 Active/DO 訊號目前狀態 (僅供顯示使用)</summary>
        public bool GetOutputState(e84output output)
        {
            switch (output)
            {
                case e84output.Valid: return valid;
                case e84output.Cs0: return cs0;
                case e84output.Cs1: return cs1;
                case e84output.Tr_req: return trreq;
                case e84output.Busy: return busy;
                case e84output.Compt: return compt;
                case e84output.Cont: return cont;
                case e84output.Select: return select;
                default: return false;
            }
        }
        /// <summary>E84 #2 儲位 (STN1~7) 輸出目前是否為 ON</summary>
        public bool StationOutputOn { get { return stationOutputOn; } }
        /// <summary>E84 #2 儲位 VALID2 目前是否為 ON</summary>
        public bool Valid2On { get { return valid2On; } }
        /// <summary>E84 #2 儲位 STN 輸出點數 (通常為 7)</summary>
        public int StationBitCount { get { return StationDO == null ? 0 : StationDO.Length; } }
        /// <summary>E84 #2 儲位目前輸出的十進位值 (STN 未 ON 時為 0)</summary>
        public int StationValue
        {
            get
            {
                if (!HasStation || !stationOutputOn) return 0;
                return (E84Handoff == E84HandoffType.Load) ? LoadStationNo : UnloadStationNo;
            }
        }

        public void InterruptForOutputClear()
        {
            if (!IsHandoverIdle)
            {
                outputClearInterrupted = true;
                NextState.state = E84State.Error;
                WriteLog(2, "E84 DO 清除，中斷目前交握，state=" + CurrentState.state);
            }
        }

        public void StationOutputsCleared()
        {
            stationOutputOn = false;
            valid2On = false;
        }

        /// <summary>確認連續取放已結束；交握中或尚有 CONT 時保持訊號，須由人工確認後復歸</summary>
        public bool ReleaseCont()
        {
            if (!IsHandoverIdle || ExpectCont || Cont)
            {
                WriteLog(2, "Release CONT skipped; handshake or continuation pending, state=" + CurrentState.state + ", CONT=" + Cont + ". Operator recovery required.");
                return false;
            }
            WriteLog(2, "Continuous transfer end, CONT OFF");
            return true;
        }
        public void ResetE84ActiveUnit()
        {
            NextState.state = E84State.Error;
            DoorMovingFlag = false;
            ContinueNext = false;
            SetValid2(false);
            SetStationOutputs(false);
            for (int j = 0; j < 200; j++)
            {
                if ((CurrentState.state == E84State.Error) || (CurrentState.state == E84State.Idle))
                {
                    SetE84DO(e84output.Valid, false);
                    SetE84DO(e84output.Compt, false);
                    SetE84DO(e84output.Cs0, false);
                    SetE84DO(e84output.Tr_req, false);
                    SetE84DO(e84output.Busy, false);
                    SetE84DO(e84output.Select, false);
                    SetE84DO(e84output.Cont, false);
                    NextState.state = E84State.Idle;
                    outputClearInterrupted = false;
                    WriteLog(2, "Host RESET E84, disable E84 and reset all signal !!!");
                    return;
                }
                else
                    Thread.Sleep(10);
            }
            SetE84DO(e84output.Valid, false);
            SetE84DO(e84output.Compt, false);
            SetE84DO(e84output.Cs0, false);
            SetE84DO(e84output.Tr_req, false);
            SetE84DO(e84output.Busy, false);
            SetE84DO(e84output.Select, false);
            SetE84DO(e84output.Cont, false);
            NextState.state = E84State.Idle;
            outputClearInterrupted = false;
            WriteLog(2, "Host RESET E84, wait Error state force disable E84 and reset all signal !!!");
            return;
        }
        /// <param name="continueNext">本輪後還有連續取放 (CONT 保持 ON)</param>
        public bool E84TheadRun(E84ActiveEvt Cmd, bool continueNext = false)
        {
            switch (Cmd)
            {
                case E84ActiveEvt.LoadStart:
                    if (!((CurrentState.state == E84State.Idle) || (CurrentState.state == E84State.Wait_SwapLoad)))
                        return false;
                    E84Handoff = E84HandoffType.Load;
                    break;
                case E84ActiveEvt.UnloadStart:
                    if (CurrentState.state != E84State.Idle)
                        return false;
                    E84Handoff = E84HandoffType.Unload;
                    break;
                case E84ActiveEvt.SwapStart:
                    if (CurrentState.state != E84State.Idle)
                        return false;
                    E84Handoff = E84HandoffType.Unload;
                    SwapFlag = true;
                    break;
                case E84ActiveEvt.DoorMovingStart_Load:  //區分是要 CS0 or CS1
                    if (CurrentState.state != E84State.Idle)
                        return false;

                    E84Handoff = E84HandoffType.Load;
                    DoorMovingFlag = true;
                    break;
                case E84ActiveEvt.DoorMovingStart_Unload:  //區分是要 CS0 or CS1
                    if (CurrentState.state != E84State.Idle)
                        return false;

                    E84Handoff = E84HandoffType.Unload;
                    DoorMovingFlag = true;
                    break;
                default:
                    return false;
            }
            SetE84DO(e84output.Select, false);
            ContinueNext = continueNext;
            WriteLog(2, "Handshake start: " + Cmd + ", " + E84Handoff + ", station " + (E84Handoff == E84HandoffType.Load ? LoadStationNo : UnloadStationNo) + ", continue=" + continueNext);
            NextState.state = E84State.Initiate;  //這狀態會觸發 CS0 or CS1 ON 跟Valid On
            NextState.state_start_time = DateTime.Now;
            while (!_shutdown)
            {
                if (CurrentState.state == E84State.Error)
                    return false;
                else if ((CurrentState.state == E84State.Idle) && (NextState.state != E84State.Initiate))
                    return true;
                else if ((CurrentState.state == E84State.Wait_Complete) && (!SwapFlag))
                    return true;
                else if ((CurrentState.state == E84State.ReadyOn))
                    return true;
                else if ((CurrentState.state == E84State.Wait_SwapLoad))
                {
                    E84Handoff = E84HandoffType.Load;
                    NextState.state = E84State.Initiate;
                    NextState.state_start_time = DateTime.Now;
                }
				Thread.Sleep(100);
			}
			return false;
		}


		private void Btn_Reset_Click(object sender, EventArgs e)
		{
            ResetE84ActiveUnit();
        }


        //---------Test Function-------------
        private void Btn_Load_Click(object sender, EventArgs e)
        {
            if (!HandShakeStart(E84ActiveEvt.LoadStart))
                WriteLog(2, "Test -- Load Start Fail");
        }

        private void btn_Unload_Click(object sender, EventArgs e)
        {
            if (!HandShakeStart(E84ActiveEvt.UnloadStart))
                WriteLog(2, "Test -- Unload Start Fail");
        }

        private void btn_DoorMove_Click(object sender, EventArgs e)
        {
            if (!HandShakeStart(E84ActiveEvt.DoorMovingStart_Unload))
                WriteLog(2, "Test -- Door Move Unload Start Fail");
        }

        private void btn_DoorMove_L_Click(object sender, EventArgs e)
        {
            if (!HandShakeStart(E84ActiveEvt.DoorMovingStart_Load))
                WriteLog(2, "Test -- Door Move Load Start Fail");
        }

        private void btn_Valid_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Valid, !Valid);
        }

        private void btn_CS0_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Cs0, !cs0);
        }

        private void btn_TRREQ_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Tr_req, !trreq);
        }

        private void btn_Busy_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Busy, !busy);
        }

        private void btn_Compt_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Compt, !compt);
        }

        private void btn_Select_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Select, !select);
        }

        private void btn_Cont_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Cont, !cont);
        }

        private void btn_CS1_Click(object sender, EventArgs e)
        {
            SetE84DO(e84output.Cs1, !cs1);
        }
        //---------Test Function-------------
    }
}
