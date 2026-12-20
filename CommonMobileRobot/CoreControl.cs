using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.IO.Ports;
using MySql.Data.MySqlClient;
using AGVMap;
using MobileRobot;


namespace AML
{
    public enum CoreCJState { Wait, Run, LoadComplete, FirstHandle, End, Prussuring } //AbnormalEnd
    public enum AutoRunType { AutoRun, Monitor_Particle, Specified_MacroRun }
    public enum CoreFoupState
    {
        //Cart to Stocker
        Wait_Selected,
        WaitRobot_GetCartFOUP,
        RobotGet_CartFOUP,
        RobotPut_StockerInPort,
        FOUP_RFID_Dismatch,
        Complete_FOUPToStocker,

        //Stocker to Cart
        Wait_FOUPArrival,
        WaitRobot_GetOutPortFOUP,
        RobotGet_StockerOutPort,
        RobotPut_CartFOUP,
        Complete_FOUPInCart,

        Unknown
    }
    public enum CoreCJFromTo { Unknown, Cart_STK, STK_Cart, Take_Back_Board, Monitor_Cart, Monitor_STK, Take_Board_Shelf }
    public enum CoreMemberList { SECSAgent, Tool }
    public enum CoreActionItem { LotInfoChange }
    public enum CoreCartState
    {
        CartLoad, CartOpen, CloseExecuteLid, CloseNoUnload, CloseNoPower, OpenWithAllinNoClose, OpenWithAllOut, CloseWithPressure, OpenWithFdcUploadNoClose,
        ManualStkToCart_NoSpecified, ManualStkToCart_Specified, OpenWithAllinAndClose, CartMacro_OpenAndClose, OpenWithFdcUploadAndClose
    }
    /// <summary>
    ///  CartLoad : first proceed s3f17 Load - only cart up and lid close
    ///  CartOpen : CartLoad and open Cart , also using second proceed
    ///  CloseExecuteLid : Cancel Carrier also Unload Macro
    ///  CloseNoUnload : close until pressure OK no cart down
    ///  CloseNoPower : like CloseExecuteLid but no charge
    ///  OpenWithAllin : open and Cart to STK 
    ///  OpenWithAllOut : open and STK to Cart
    ///  CloseWithPressure : like Unload but pressure use Manual pressure
    ///  OpenWithFdcUpload : open and upload fdc
    /// </summary>

    public partial class CoreControl : UserControl
    {
        public delegate void CoreActionEvent(CoreActionItem Item);
        public event CoreActionEvent CoreAction;
        public event AlarmEvent Alarm;

        public struct ProcessFoup
        {
            public double[] CartOffset;
            public string CJID;
            public int Port;
            public int Position;
            public string CartID;
            public string FoupID;
            public CoreFoupState State;
            public string SourceInfo;
            public string TargetInfo;

            public void Set(string _CJID, string _FoupID)
            {
                try
                {
                    CJID = _CJID;
                    FoupID = _FoupID;

                    string condiction = "cjid ='" + CJID + "' and foupid ='" + FoupID + "'";
                    DataTable FoupInfoTable = MySQL.Read2DArray_Data("port,storage,cartid,sourceinfo,targetinfo,cart_offset,state", "pool_foupinfo", condiction);
                    if (FoupInfoTable == null || FoupInfoTable.Rows.Count == 0)
                        throw new Exception("FoupID: " + FoupID + " is NOT exist in Data Record, please check the foup list in setting page");
                    Port = int.Parse(FoupInfoTable.Rows[0]["port"].ToString());
                    Position = int.Parse(FoupInfoTable.Rows[0]["storage"].ToString());
                    CartID = FoupInfoTable.Rows[0]["cartid"].ToString();
                    if (!Enum.TryParse<CoreFoupState>(FoupInfoTable.Rows[0]["state"].ToString(), out State))
                        State = CoreFoupState.Unknown;
                    SourceInfo = FoupInfoTable.Rows[0]["sourceinfo"].ToString();
                    TargetInfo = FoupInfoTable.Rows[0]["targetinfo"].ToString();
                    string strCartOffset = FoupInfoTable.Rows[0]["cart_offset"].ToString();
                    CartOffset = (strCartOffset == string.Empty) ? null : strCartOffset.Split(',').Select(item => Convert.ToDouble(double.Parse(item))).ToArray();
                }
                catch
                {
                    //須補啥?

                }
            }
        }
        public AML_LogTab Log;
        public AML_LogPage MrmpLog = new AML_LogPage();
        private AML_LogPage _mrmpLocationLog;
        private AML_LogPage _mrmpBatteryLog;
        private AGVMapControl MR_PathFinder;
        private MRControl Mobile_Robot;
        private WT_MsgBox MsgBox = new WT_MsgBox();
        public BackgroundWorker BG_AutoRun = new BackgroundWorker();
        public BackgroundWorker BG_CycleRun = new BackgroundWorker();
        public BackgroundWorker BG_CycleRun_STK = new BackgroundWorker();
        public BackgroundWorker BG_HandEyeCalibration = new BackgroundWorker();
        public BackgroundWorker BG_ManualMonitor = new BackgroundWorker();
        public BackgroundWorker BG_LP1CartAutoRun = new BackgroundWorker();
        public BackgroundWorker BG_LP2CartAutoRun = new BackgroundWorker();

        //=====變數=====
        public volatile bool BreakFlag = false;
        public string ModuleName = "Core";
        public string LabelSourcePath;
        public string LabelTargetPath;
        public int CycleTime = 0;
        public int CycleLimit = 0;
        private string LogPath = string.Empty;

        public bool Busy
        { get { return (BG_AutoRun.IsBusy || BG_CycleRun.IsBusy || BG_CycleRun_STK.IsBusy || BG_ManualMonitor.IsBusy || BG_HandEyeCalibration.IsBusy || BG_LP1CartAutoRun.IsBusy || BG_LP2CartAutoRun.IsBusy); } }
        public Button TsMacroBtn = new Button();
        //=====初始化=====
        public CoreControl()
        {
            InitializeComponent();
        }

        public StationEditControl StationEdit
        { get { return stationEdit; } }

        public void Initial(AML_LogTab Ref_Log, AGVMapControl Ref_MR_PathFinder, MRControl Ref_Mobile_Robot)
        {
            Log = Ref_Log;
            MR_PathFinder = Ref_MR_PathFinder;
            Mobile_Robot = Ref_Mobile_Robot;
            stationEdit.OperationLogger = msg => Log.WriteOperationLog(msg);
            stationEdit.MapPointProvider = () => MR_PathFinder.IsMapLoaded ? MR_PathFinder.GetNamedPoints() : null;

            if (MrmpLog != null)
                MrmpLog.Dispose();
            MrmpLog = new AML_LogPage();
            _ = MrmpLog.Handle;

            MR_PathFinder.Initial();
            Mobile_Robot.Initial();

            LogPath = XML.Read("Setting/Form1/Logfolder", "C:\\AML");
            int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting/Form1/LogFolderLimit", "30"));
            MrmpLog.Initial("MRMP", false, true, LogPath, LogCounterLimit, LogFolderLimit);
            Log.Add(MrmpLog);
            _mrmpLocationLog?.Dispose();
            _mrmpBatteryLog?.Dispose();
            _mrmpLocationLog = new AML_LogPage();
            _mrmpBatteryLog = new AML_LogPage();
            _mrmpLocationLog.Initial("MRMP_RobotLoc", false, true, LogPath, LogCounterLimit, LogFolderLimit);
            _mrmpBatteryLog.Initial("MRMP_RobotBattery", false, true, LogPath, LogCounterLimit, LogFolderLimit);

            //===== 事件註冊 =====

            Mobile_Robot.OnMissionStatusUpdated += HandleMissionStatusUpdated;
            Mobile_Robot.OnRobotLocationUpdated += HandleRobotLocationUpdated;
            MR_PathFinder.OnNavigationStarted += HandleRoutePlaned;
            OnRouteDispatch += Mobile_Robot.DispatchRoute;
            OnRouteDispatch += MR_PathFinder.ShowDispatchedRoute;
            Mobile_Robot.SetMapFrame(MR_PathFinder.MetersPerPixel, MR_PathFinder.MapMinX, MR_PathFinder.MapMaxY);
            Mobile_Robot.OnPoseUpdated += (x, y, theta) =>
            {
                MR_PathFinder.WorldToMap(x, y, out double mx, out double my);
                MR_PathFinder.UpdateMRPose(mx, my, -theta * 180.0 / Math.PI);
            };
            Mobile_Robot.OnOrderCompleted += HandleOrderCompleted;
            Mobile_Robot.E84SelectFollowMove = MrmpInt("E84Enable", 1) == 1;


            BG_AutoRun.DoWork += new DoWorkEventHandler(BG_AutoRun_DoWork);
            BG_AutoRun.RunWorkerCompleted += new RunWorkerCompletedEventHandler(BG_AutoRun_Completed);

            BG_CycleRun.DoWork += new DoWorkEventHandler(BG_CycleRun_DoWork);
            BG_CycleRun.RunWorkerCompleted += new RunWorkerCompletedEventHandler(BG_CycleRun_Completed);

            BG_CycleRun_STK.DoWork += new DoWorkEventHandler(BG_CycleRun_STK_DoWork);
            BG_CycleRun_STK.RunWorkerCompleted += new RunWorkerCompletedEventHandler(BG_CycleRun_STK_Completed);

            BG_ManualMonitor.DoWork += new DoWorkEventHandler(BG_ManualMonitor_DoWork);
            BG_ManualMonitor.RunWorkerCompleted += new RunWorkerCompletedEventHandler(BG_ManualMonitor_Completed);

            BG_LP1CartAutoRun.DoWork += new DoWorkEventHandler(BG_LP1AutoRun_DoWork);
            BG_LP1CartAutoRun.RunWorkerCompleted += new RunWorkerCompletedEventHandler(BG_LP1AutoRun_Completed);

            BG_LP2CartAutoRun.DoWork += new DoWorkEventHandler(BG_LP2AutoRun_DoWork);
            BG_LP2CartAutoRun.RunWorkerCompleted += new RunWorkerCompletedEventHandler(BG_LP2AutoRun_Completed);

            Initial_UI();
            RefreshSystem();
            RefreshCameraList();
            InitialMrmp();

            //BG_AutoRun.RunWorkerAsync();
        }
        private void TsRobotBtn_Click(object sender, EventArgs e)
        {
        }
        private void TsAdvanceBtn_Click(object sender, EventArgs e)
        {
        }
        private void TsMacroBtn_Click(object sender, EventArgs e)
        {
        }
        private void Initial_UI()
        {
            RefreshData();
        }
        public void CloseSeq()
        {
            Interrupt();
            _mrmpTimer?.Dispose();
            try { Mrmp?.StopAsync().Wait(2000); } catch { }
            try { Mrmp?.Dispose(); } catch { }
            _mrmpLocationLog?.Dispose();
            _mrmpBatteryLog?.Dispose();
            try { Mobile_Robot?.Shutdown(); } catch { }
        }

        // ====== MRMP 本機模擬 (不經 Broker) ======
        private int _simSeq;

        /// <summary>mode: 1=ACQUIRE_DEPOSIT (A取→B放)，2=同站 swap (A取0001 → B取0002放0001 → A放0002)</summary>
        public string SimulateMission(int mode)
        {
            if (MrmpService == null) return "MrmpService 尚未初始化";
            string mid = "m-sim-" + DateTime.Now.ToString("HHmmss") + "-" + (++_simSeq);
            string json;
            if (mode == 1)
                json = "{\"command_type\":\"MissionByPlan\",\"mission_id\":\"" + mid + "\",\"mission_plan\":["
                    + "{\"type\":\"station\",\"station_id\":\"UUIDA\",\"action_list\":[{\"action_id\":\"STATION_ACQUIRE\",\"parameters\":{\"carrier_id\":\"CARRIER-0001\"}}]},"
                    + "{\"type\":\"station\",\"station_id\":\"UUIDB\",\"action_list\":[{\"action_id\":\"STATION_DEPOSIT\",\"parameters\":{\"carrier_id\":\"CARRIER-0001\"}}]}]}";
            else
                json = "{\"command_type\":\"MissionByPlan\",\"mission_id\":\"" + mid + "\",\"mission_plan\":["
                    + "{\"type\":\"station\",\"station_id\":\"UUIDA\",\"action_list\":[{\"action_id\":\"STATION_ACQUIRE\",\"parameters\":{\"carrier_id\":\"CARRIER-0001\"}}]},"
                    + "{\"type\":\"station\",\"station_id\":\"UUIDB\",\"action_list\":[{\"action_id\":\"STATION_ACQUIRE\",\"parameters\":{\"carrier_id\":\"CARRIER-0002\"}},{\"action_id\":\"STATION_DEPOSIT\",\"parameters\":{\"carrier_id\":\"CARRIER-0001\"}}]},"
                    + "{\"type\":\"station\",\"station_id\":\"UUIDA\",\"action_list\":[{\"action_id\":\"STATION_DEPOSIT\",\"parameters\":{\"carrier_id\":\"CARRIER-0002\"}}]}]}";

            var msg = new MqttMessageInfo { Topic = "sim", Payload = json };
            msg.UserProperties["job_id"] = "JOB-SIM";
            var reply = MrmpService.Handle(msg, JObject.Parse(json));
            if (reply.AfterSent != null) Task.Run(reply.AfterSent);
            string result = $"[模擬 {mid}] code={reply.ReturnCode} {reply.Description}";
            Log.WriteSystemLog("MRMP", result);
            return result;
        }

        // ====== MRMP 初始化 ======
        private System.Threading.Timer _mrmpTimer;
        private readonly object _mrmpTimerLock = new object();

        private void WriteMrmpLog(string message, bool system = false)
        {
            string json = new JObject { ["message"] = message }.ToString(Newtonsoft.Json.Formatting.None);
            if (system) MrmpLog.WriteSystemLog("MRMP", json);
            else MrmpLog.Write("MRMP", json);
        }

        private void WriteMrmpMessageLog(string reportPath, JObject entry)
        {
            string json = entry.ToString(Newtonsoft.Json.Formatting.None);
            if (reportPath == "robot/loc") _mrmpLocationLog.WriteFile("MRMP", json);
            else if (reportPath == "robot/battery") _mrmpBatteryLog.WriteFile("MRMP", json);
            else MrmpLog.Write("MRMP", json);
        }

        private void InitialMrmp()
        {
            try
            {
                Mrmp = new MrmpClient();
                Mrmp.Initial();
                Mrmp.Log += msg => WriteMrmpLog(msg);
                Mrmp.MessageLog += WriteMrmpMessageLog;
                Mrmp.Error += msg => Log.WriteSystemLog("MRMP", msg);
                Mrmp.ConnectionChanged += connected => Log.WriteSystemLog("MRMP", connected ? "MRMP 已連線" : "MRMP 已斷線");
                Mrmp.PoseProvider = () =>
                {
                    var position = Mobile_Robot.LastState?.agvPosition;
                    return position == null ? new MrmpPose() : new MrmpPose { X = position.x, Y = position.y, Theta = position.theta, MapId = position.mapId };
                };
                MrmpService = new MrmpMissionService(Mrmp);
                MrmpService.Log += msg => WriteMrmpLog(msg, true);
                MrmpService.Register();
                MrmpService.MissionAccepted += mission => TriggerAutoRun();

                int abortedCount = MrmpDb.AbortUnfinishedMissions("Aborted by restart");
                if (abortedCount > 0) Log.WriteSystemLog("MRMP", $"啟動時中止 {abortedCount} 筆未完成 Mission");

                try
                {
                    // 站點只來自 mr_station (Reference\mr_station.sql 或站點編輯畫面)，不自動匯入，避免帶入錯誤資訊
                    if (MrmpDb.CountStations() == 0)
                    {
                        Log.WriteSystemLog("MRMP", "mr_station 站點表為空，請匯入 Reference\\mr_station.sql 或於站點編輯畫面建立站點");
                        SendAlarm(AlarmTable.CoreStationTableEmpty);
                    }
                }
                catch (Exception ex) { Log.WriteSystemLog("MRMP", "檢查站點表失敗：" + ex.Message); }

                if (!Mrmp.Enabled) return;
                Task.Run(async () =>
                {
                    try
                    {
                        if (!await Mrmp.StartAsync()) Log.WriteSystemLog("MRMP", "MRMP 啟動或連線失敗，請查看 MRMP 記錄");
                    }
                    catch (Exception ex) { Log.WriteSystemLog("MRMP", "連線失敗：" + ex.Message); }
                });

                int locSec = MrmpReportInterval("LocReportSec", 10);
                int stoppedLocSec = MrmpReportInterval("LocStoppedReportSec", locSec);
                int batSec = MrmpReportInterval("BatteryReportSec", 60);
                var schedule = new MrmpReportSchedule(locSec, stoppedLocSec, batSec);
                _mrmpTimer = new System.Threading.Timer(async _ =>
                {
                    try
                    {
                        bool locationDue, batteryDue;
                        lock (_mrmpTimerLock)
                        {
                            bool connected = Mrmp.IsConnected;
                            bool movingOrUnknown = !Mobile_Robot.IsConnected || Mobile_Robot.LastState == null || Mobile_Robot.IsMoving;
                            schedule.Advance(connected, movingOrUnknown, out locationDue, out batteryDue);
                            if (!connected) return;
                        }

                        string mid = CurrentMissionId;
                        var reports = new List<Task>();
                        if (locationDue) reports.Add(Mrmp.ReportLocationAsync(mid));
                        if (batteryDue)
                        {
                            var batteryState = Mobile_Robot.LastState?.batteryState;
                            if (batteryState != null) reports.Add(Mrmp.ReportBatteryAsync(mid, (int)Math.Round(batteryState.batteryCharge), batteryState.charging ? "CHARGING" : "DISCHARGING"));
                        }
                        await Task.WhenAll(reports);
                    }
                    catch (Exception ex) { Log.WriteSystemLog("MRMP", "週期上報失敗：" + ex.Message); }
                }, null, 1000, 1000);

                //TriggerAutoRun();
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("MRMP", "MRMP 初始化失敗：" + ex.Message);
            }
        }

        //=====流程處理=====
        // ====== MRMP Mission 狀態機 ======
        public MrmpClient Mrmp;
        public MrmpMissionService MrmpService;
        public volatile string CurrentMissionId = string.Empty;
        public volatile string CurrentStepText = string.Empty;

        private static int MrmpInt(string key, int defaultValue)
        {
            int parsedValue;
            return int.TryParse(XML.Read("Setting/MRMP/" + key, defaultValue.ToString()), out parsedValue) ? parsedValue : defaultValue;
        }

        private int MrmpReportInterval(string key, int defaultValue)
        {
            string value = XML.Read("Setting/MRMP/" + key, defaultValue.ToString());
            int seconds;
            if (int.TryParse(value, out seconds) && seconds >= 1) return seconds;
            Log.WriteSystemLog("MRMP", $"{key} 設定值 '{value}' 無效，使用 {defaultValue} 秒");
            return defaultValue;
        }

        /// <summary>本地模擬模式 (Setting/MRMP/Simulate=1)：略過地圖、MR 狀態、移動、E84、UR</summary>
        private static bool Simulate { get { return MrmpInt("Simulate", 0) == 1; } }

        private readonly object _autoRunLock = new object();

        /// <summary>Event Trigger：BG_AutoRun 忙碌中則不觸發 (迴圈會自行依優先度抓取 SQL mr_mission 待執行任務)</summary>
        public void TriggerAutoRun()
        {
            lock (_autoRunLock)
            {
                if (BG_AutoRun.IsBusy) return;
                if (BG_CycleRun.IsBusy)
                {
                    Log.WriteSystemLog("Mission", "流程執行中，Mission 暫不啟動");
                    return;
                }
                try { BG_AutoRun.RunWorkerAsync(); }
                catch (InvalidOperationException) { }
            }
        }

        public bool TriggerCycleRun()
        {
            lock (_autoRunLock)
            {
                if (Busy) return false;
                BreakFlag = false;
                BG_CycleRun.RunWorkerAsync();
                return true;
            }
        }



        /// <summary>前往充電站並等待充電到恢復門檻</summary>
        private void GoChargeAndWait()
        {
            Log.WriteSystemLog("Charge", $"電量 {Mobile_Robot.BatteryPercent:F1}% 低於 {Mobile_Robot.LowBatteryPercent}%，前往 {Mobile_Robot.ChargeStation}");
            var ms = MrmpDb.GetStation(Mobile_Robot.ChargeStation);
            if (ms == null || !ms.IsChargeStation || !ms.Enable) ms = MrmpDb.GetFirstStationByType(MrStationType.ChargeStation);
            if (ms == null)
            {
                LogOnce("找不到充電站 " + Mobile_Robot.ChargeStation);
                SendAlarm(AlarmTable.MRChargeBeforeFail);
                SleepBreakable(10000);
                return;
            }
            if (!MoveToStation(ms, out string reason))
            {
                Mobile_Robot.Log.Write("Charge", "前往充電站失敗：" + reason);
                Log.WriteSystemLog("Charge", "前往充電站失敗：" + DescribeFailure(reason));
                SendAlarm(AlarmTable.MRChargeBeforeFail);
                SleepBreakable(10000);
                return;
            }
            int waitSec = MrmpInt("ChargeTimeoutSec", 7200);
            var start = DateTime.Now;
            while (!BreakFlag && !Mobile_Robot.IsChargedEnough)
            {
                if ((DateTime.Now - start).TotalSeconds > waitSec)
                {
                    Log.WriteSystemLog("Charge", "充電逾時");
                    SendAlarm(AlarmTable.MRChargingFail);
                    return;
                }
                SleepBreakable(2000);
            }
            Log.WriteSystemLog("Charge", $"充電完成 {Mobile_Robot.BatteryPercent:F1}%");
        }

        private void RunMission(MrMission mission)
        {
            try { RunMissionCore(mission); }
            finally
            {
                // 任務中斷時不強制改變交握訊號
                if (_e84ContPending)
                {
                    _e84ContPending = false;
                    E84Log("任務結束，確認 CONT 狀態");
                    try
                    {
                        if (Mobile_Robot == null || !Mobile_Robot.E84ReleaseCont())
                            E84Log("CONT 未解除，請確認設備與機器人安全後復歸 E84", true);
                    }
                    catch (Exception ex) { E84Log("確認 CONT 狀態失敗：" + ex.Message, true); }
                }
            }
        }

        private static JToken ParseStepParam(MrStep step)
        {
            try { return step == null || string.IsNullOrEmpty(step.ActionParamJson) ? null : JToken.Parse(step.ActionParamJson); }
            catch { return null; }
        }

        private static string StepCarrierText(MrStep step)
        {
            return string.IsNullOrEmpty(step.FeederId) ? step.CarrierId : $"{step.CarrierId} ({step.FeederId})";
        }

        private static string StepPortText(MrStep step)
        {
            return step.StationPort.HasValue ? $" port {step.StationPort.Value}" : string.Empty;
        }

        private static string DepartMessage(string fromStation, string toStation, Dictionary<string, int> onboard)
        {
            string target = string.IsNullOrEmpty(toStation) ? string.Empty : " toward " + toStation;
            string held = onboard.Count == 0 ? "robot buffer empty" : string.Join(", ", onboard.OrderBy(pair => pair.Value).Select(pair => MrmpEvent.RobotBufferSlot(pair.Value) + "=" + pair.Key));
            return $"Departed {fromStation}{target} ({held}).";
        }

        private void RunMissionCore(MrMission mission)
        {
            CurrentMissionId = mission.MissionId;
            Log.WriteSystemLog("Mission", $"開始任務 {mission.MissionId}，共 {mission.Steps.Count} 個步驟");
            var onboard = new Dictionary<string, int>();   // carrier_id -> robot buffer slot
            string lastStation = null;
            MrStep lastStep = null;
            bool urContinuePending = false;
            string urContinueStation = null;
            string failReason = null;
            // TRANSFER_SWAP：INSTALLED/UNINSTALLED 的 current_target = 目前所在站；station plan：INSTALLED = 載具的下一個目的站
            bool swapPlan = mission.Steps.Any(s => s.MrmpActionId == MrmpAction.TransferSwap);

            MissionStatus(mission.MissionId, MissionState.Started, mission.Steps.Count > 0 ? mission.Steps[0].StationId : null);
            MissionStatus(mission.MissionId, MissionState.Executing, mission.Steps.Count > 0 ? mission.Steps[0].StationId : null);

            string orderError;
            if (!MrmpMissionService.ValidateAcquireOrder(mission.Steps, out orderError))
                failReason = "InvalidAcquireOrder:" + orderError;

            for (int index = 0; failReason == null && index < mission.Steps.Count; index++)
            {
                var step = mission.Steps[index];
                // 同站連續的下一步驟沿用 E84 CONT (不重新交握)
                var nextStep = index + 1 < mission.Steps.Count ? mission.Steps[index + 1] : null;
                bool cont = nextStep != null && nextStep.StationId == step.StationId && nextStep.State != StepState.Done && nextStep.State != StepState.Skipped;
                if (BreakFlag) { failReason = "Break"; break; }
                CurrentStepText = $"#{step.Seq} {step.Action} {step.CarrierId} @ {step.StationId}";
                if (step.State == StepState.Done || step.State == StepState.Skipped) { lastStation = step.StationId; lastStep = step; continue; }

                var st = MrmpDb.GetStation(step.StationId);
                if (st == null) { failReason = "StationNotFound:" + step.StationId; MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Failed, failReason); break; }

                JToken prm = ParseStepParam(step);

                // 1. 移動
                // 本步驟與上一步驟同站且未重新 MoveToStation，車子位置沿用上次定位，UR 取放可略過補償
                bool skipCompensation = step.StationId == lastStation;
                if (step.StationId != lastStation)
                {
                    if (lastStation != null && lastStep != null)
                        MissionEvent(mission, MrmpEvent.RobotDeparted, lastStation, null, DepartMessage(lastStation, step.StationId, onboard), lastStep, ParseStepParam(lastStep), step.StationId);

                    MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Moving);
                    MrmpDb.SetMissionState(mission.MissionId, MissionState.Executing);
                    if (!MoveToStation(st, out failReason)) { MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Failed, failReason); break; }
                    lastStation = step.StationId;
                    MissionEvent(mission, MrmpEvent.RobotArrived, step.StationId, null, $"Arrived at {step.StationId}.", step, prm);
                }
                MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Arrived);

                // 2. E84 + UR 取放
                bool acquire = step.Action == StepAction.Acquire;
                int slot;
                int stationSlot = step.StationPort ?? ParamInt(prm, "port", ParamInt(prm, "station_slot", 1));
                bool continuePick = urContinuePending && acquire
                    && string.Equals(urContinueStation, step.StationId, StringComparison.Ordinal);
                if (urContinuePending)
                {
                    urContinuePending = false;
                    urContinueStation = null;
                }
                bool waitForNextPick = !acquire && nextStep != null
                    && nextStep.Action == StepAction.Acquire
                    && nextStep.StationId == step.StationId
                    && nextStep.State != StepState.Done && nextStep.State != StepState.Skipped;
                string continueAction = continuePick ? "CONTINUE" : waitForNextPick ? "WAIT" : string.Empty;
                if (acquire)
                {
                    int wantSlot = ParamInt(prm, "buffer_slot", 0);
                    bool requireKnownEmpty = step.MrmpActionId == MrmpAction.TransferSwap && !Simulate;
                    if (wantSlot > 0 && (onboard.ContainsValue(wantSlot) || IsBufferLoaded(wantSlot)
                        || (requireKnownEmpty && (Mobile_Robot?.Buffer == null || Mobile_Robot.Buffer.GetState(wantSlot) != MR_Buffer.BufferState.Empty || Mobile_Robot.Buffer.IsTransferring(wantSlot)))))
                    { failReason = "BufferSlotOccupied:" + wantSlot; MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Failed, failReason); break; }
                    slot = wantSlot > 0 ? wantSlot : FreeBufferSlot(onboard, requireKnownEmpty);
                    if (slot <= 0) { failReason = "BufferFull"; MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Failed, failReason); break; }
                }
                else
                {
                    if (!onboard.TryGetValue(step.CarrierId, out slot)) { failReason = "CarrierNotOnboard:" + step.CarrierId; MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Failed, failReason); break; }
                    step.BufferSlot = slot;
                    MissionEvent(mission, MrmpEvent.CarrierUninstalled, MrmpEvent.RobotBufferSlot(slot), step.CarrierId, $"Released {StepCarrierText(step)} from {MrmpEvent.RobotBufferSlot(slot)}.", step, prm, step.StationId);
                }

                if (!HandleTransfer(step, st, slot, stationSlot, prm, acquire, cont, skipCompensation, continueAction, out failReason)) { MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Failed, failReason); break; }
                if (waitForNextPick)
                {
                    urContinuePending = true;
                    urContinueStation = step.StationId;
                }

                if (acquire)
                {
                    onboard[step.CarrierId] = slot;
                    step.BufferSlot = slot;
                    try { MrmpDb.SetStepBufferSlot(step.MissionId, step.Seq, slot); } catch (Exception ex) { WriteMrmpLog($"Step {step.MissionId}#{step.Seq} 寫入 buffer_slot 失敗：{ex.Message}", true); }
                    MissionEvent(mission, MrmpEvent.CarrierAcquired, step.StationId, step.CarrierId, $"Acquired {StepCarrierText(step)} at {step.StationId}{StepPortText(step)} for {MrmpEvent.RobotBufferSlot(slot)}.", step, prm, step.StationId);
                    string installedTarget = swapPlan ? step.StationId : NextDepositStation(mission, step) ?? step.StationId;
                    MissionEvent(mission, MrmpEvent.CarrierInstalled, MrmpEvent.RobotBufferSlot(slot), step.CarrierId, $"Installed {StepCarrierText(step)} into {MrmpEvent.RobotBufferSlot(slot)}.", step, prm, installedTarget);
                }
                else
                {
                    onboard.Remove(step.CarrierId);
                    MissionEvent(mission, MrmpEvent.CarrierDeposited, step.StationId, step.CarrierId, $"Deposited {StepCarrierText(step)} to {step.StationId}{StepPortText(step)}.", step, prm, step.StationId);
                }
                MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Done);
                lastStep = step;
            }

            if (failReason == null)
            {
                // 結尾 ROBOT_DEPARTED：沒有下一個目標，current_target 為空
                if (lastStation != null && lastStep != null)
                    MissionEvent(mission, MrmpEvent.RobotDeparted, lastStation, null, DepartMessage(lastStation, null, onboard), lastStep, ParseStepParam(lastStep), string.Empty);
                MrmpDb.SetMissionState(mission.MissionId, MissionState.Completed);
                MissionStatus(mission.MissionId, MissionState.Completed, lastStation, 0);
                Log.WriteSystemLog("Mission", $"任務 {mission.MissionId} 完成");
            }
            else if (failReason == "Break")
            {
                MrmpDb.SetMissionState(mission.MissionId, MissionState.Aborted, failReason);
                MissionStatus(mission.MissionId, MissionState.Aborted, lastStation);
                Log.WriteSystemLog("Mission", $"任務 {mission.MissionId} 中止");
            }
            else
            {
                MrmpDb.SetMissionState(mission.MissionId, MissionState.Failed, failReason);
                MissionStatus(mission.MissionId, MissionState.Failed, lastStation);
                SendAlarm(AlarmTable.CoreMissionFail);
                WriteMrmpLog($"Mission {mission.MissionId} 失敗原因：{failReason}");
                Log.WriteSystemLog("Mission", $"任務 {mission.MissionId} 失敗：{DescribeFailure(failReason)}");
            }
            CurrentMissionId = string.Empty;
            CurrentStepText = string.Empty;
        }

        private static string DescribeFailure(string reason)
        {
            if (string.IsNullOrEmpty(reason)) return "原因未提供，請查看詳細記錄";
            int separator = reason.IndexOf(':');
            string code = separator < 0 ? reason : reason.Substring(0, separator);
            string detail = separator < 0 ? "" : reason.Substring(separator + 1);
            string description;
            switch (code)
            {
                case "Break": description = "使用者中斷"; break;
                case "StationNotFound": description = "找不到任務站點"; break;
                case "MapStationNotFound": description = "地圖找不到站點"; break;
                case "MapNotLoaded": description = "地圖尚未載入"; break;
                case "NoMrState": description = "尚未收到 MR 位置"; break;
                case "BufferSlotOccupied": description = "車上儲位已被占用"; break;
                case "BufferFull": description = "車上儲位已滿"; break;
                case "CarrierNotOnboard": description = "車上找不到指定載具"; break;
                case "InvalidAcquireOrder": description = "任務取放順序違反不同站取料限制"; break;
                case "PlanFail": description = "路徑規劃失敗"; break;
                case "LanePathFail": description = "窄巷路徑規劃失敗"; break;
                case "LaneNoGateway": description = "找不到窄巷出入口"; break;
                case "DockTargetInLane": description = "充電站位於窄巷內，無法對接"; break;
                case "MqttSendFail": description = "移動指令發送失敗"; break;
                case "ArriveTimeout": description = "等待到站逾時"; break;
                case "DockFail": description = "對接失敗"; break;
                case "UndockFail": description = "離開對接站失敗"; break;
                case "TranslateFail": description = "平移失敗"; break;
                case "E84Fail": description = "E84 交握失敗"; break;
                case "E84SetChannelFail": description = "E84 頻道設定失敗"; break;
                case "E84TransferStartFail": description = "E84 開始取放失敗"; break;
                case "E84TransferFinishFail": description = "E84 完成取放失敗"; break;
                case "E84HandoverFail": description = "E84 交握結束失敗"; break;
                case "UrNotReady": description = "UR 手臂尚未就緒"; break;
                case "UrStageInvalid": description = "UR 手臂站位設定無效"; break;
                case "UrSendFail": description = "UR 手臂指令發送失敗"; break;
                case "UrEndTimeout": description = "等待 UR 手臂動作完成逾時"; break;
                case "UrNoResult": description = "未收到 UR 手臂動作結果"; break;
                default: return reason;
            }
            return string.IsNullOrEmpty(detail) ? description : description + "：" + detail;
        }

        private static int ParamInt(JToken prm, string name, int defaultValue)
        {
            int value;
            JToken token = prm?[name];
            return token != null && int.TryParse(token.ToString(), out value) ? value : defaultValue;
        }

        /// <summary>挑選 MR Buffer 空儲位：略過本任務已佔用及有料者，優先空儲位，其次未知</summary>
        private int FreeBufferSlot(Dictionary<string, int> onboard, bool requireKnownEmpty = false)
        {
            int unknownSlot = 0;
            for (int i = 1; i <= MR_Buffer.SlotCount; i++)
            {
                if (onboard.ContainsValue(i)) continue;
                if (Mobile_Robot?.Buffer != null && Mobile_Robot.Buffer.IsTransferring(i)) continue;
                MR_Buffer.BufferState state = Mobile_Robot?.Buffer != null ? Mobile_Robot.Buffer.GetState(i) : MR_Buffer.BufferState.Unknown;
                if (state == MR_Buffer.BufferState.Empty) return i;
                if (!requireKnownEmpty && state == MR_Buffer.BufferState.Unknown && unknownSlot == 0) unknownSlot = i;
            }
            if (unknownSlot > 0)
                WriteMrmpLog($"MR Buffer 無確認為空的儲位，使用狀態未知的 MR{unknownSlot}");
            return unknownSlot;
        }

        private bool IsBufferLoaded(int slot)
        {
            return Mobile_Robot != null && Mobile_Robot.Buffer.GetState(slot) == MR_Buffer.BufferState.Loaded;
        }

        private void MissionStatus(string missionId, MissionState state, string target, int? remainingTime = null)
        {
            try { MrmpDb.SetMissionState(missionId, state); }
            catch (Exception ex) { WriteMrmpLog($"Mission {missionId} 寫入 DB 狀態失敗：{ex.Message}", true); }
            if (Mrmp == null) return;
            bool ok = RunWithTimeout(() => Mrmp.ReportMissionStatusAsync(missionId, state, target, remainingTime), SendTimeoutMs, "MRMP 狀態回報");
            WriteMrmpLog($"狀態回報 mission={missionId} state={state} target={target}{(ok ? "" : " (送出失敗)")}");
            if (!ok) Log.WriteSystemLog("MRMP", $"任務 {missionId} 狀態回報失敗");
        }

        /// <summary>下一個此載具的 Deposit 站 (station plan 的 INSTALLED current_target)；找不到回傳 null</summary>
        private static string NextDepositStation(MrMission mission, MrStep acquireStep)
        {
            var deposit = mission.Steps.FirstOrDefault(s => s.Seq > acquireStep.Seq && s.Action == StepAction.Deposit && s.CarrierId == acquireStep.CarrierId);
            return deposit?.StationId;
        }

        /// <summary>currentTarget：null = 目前所在站 (step.StationId)，空字串 = 空字串 (結尾 DEPARTED)</summary>
        private void MissionEvent(MrMission mission, string eventType, string locationId, string carrierId, string message, MrStep step, JToken prm, string currentTarget = null)
        {
            if (Mrmp == null) return;
            string actionId = step != null ? step.MrmpActionId : null;
            string target = currentTarget ?? (step != null ? step.StationId : locationId);
            string carrierKey = step != null && !string.IsNullOrEmpty(carrierId) ? MrmpMissionService.CarrierKeyOf(step) : null;
            bool ok = RunWithTimeout(() => Mrmp.ReportEventAsync(mission.MissionId, eventType, locationId, carrierId, message, actionId, prm, target, null, carrierKey), SendTimeoutMs, "MRMP 事件回報");
            WriteMrmpLog($"事件回報 mission={mission.MissionId} event={eventType} loc={locationId} carrier={carrierId}{(ok ? "" : " (送出失敗)")}");
            if (!ok) Log.WriteSystemLog("MRMP", $"任務 {mission.MissionId} 事件回報失敗：{eventType}");
        }

		/// <summary>單一 Order 依序以多個 translateKeepingYaw Action 經過 points，每個終點帶自己的 yaw (無則用 fallbackYaw)，等待完成</summary>
		private bool TranslateAlongLane(IList<MapPoint> points, double? fallbackYaw, out string reason)
		{
			reason = null;
			if (points == null || points.Count == 0) return true;
			var targets = new List<MRControl.TranslateTarget>();
			foreach (var p in points)
			{
				MR_PathFinder.MapToWorld(p.X, p.Y, out double wx, out double wy);
				double? mapYaw = p.Yaw ?? fallbackYaw;
				targets.Add(new MRControl.TranslateTarget { X = wx, Y = wy, HeadingDeg = mapYaw.HasValue ? mapYaw.Value * 180.0 / Math.PI : (double?)null });
			}
			var pose = Mobile_Robot.LastState?.agvPosition;
			var shown = new List<AGVMapControl.WorldPointInfo>();
			if (pose != null) shown.Add(new AGVMapControl.WorldPointInfo { Name = "MR", X = pose.x, Y = pose.y, HeadingDeg = pose.theta * 180.0 / Math.PI });
			for (int i = 0; i < points.Count; i++)
				shown.Add(new AGVMapControl.WorldPointInfo { Name = points[i].Name ?? points[i].ID, X = targets[i].X, Y = targets[i].Y, HeadingDeg = targets[i].HeadingDeg ?? (pose != null ? pose.theta * 180.0 / Math.PI : (double?)null) });
			Mobile_Robot.Log.Write("Interaction", "translateKeepingYaw → " + string.Join(" → ", shown.Skip(pose != null ? 1 : 0).Select(FormatWorldPoint)) + (pose != null ? " (MR 起點 " + FormatWorldPoint(shown[0]) + ")" : ""));
			MR_PathFinder.ShowTranslatePoints(shown);
			_arrived.Reset();
			if (!RunWithTimeout(() => Mobile_Robot.SendTranslatePathAsync(targets), SendTimeoutMs, "送出 Translate Order")) { reason = "MqttSendFail"; return false; }
			if (!WaitArrival(TimeSpan.FromSeconds(MrmpInt("ArriveTimeoutSec", 600)))) { reason = CycleMoveFailReason(); return false; }
			Mobile_Robot.CurrentInteractionStation = points[points.Count - 1].ID;
			return true;
		}

		private static string FormatWorldPoint(AGVMapControl.WorldPointInfo p)
		{
			return $"{p.Name}(x={p.X:F2}, y={p.Y:F2}{(p.HeadingDeg.HasValue ? $", yaw={p.HeadingDeg.Value:F1}°" : "")})";
		}

		private string FormatMapPoint(MapPoint p)
		{
			MR_PathFinder.MapToWorld(p.X, p.Y, out double wx, out double wy);
			return $"{p.Name ?? p.ID}(x={wx:F2}, y={wy:F2})";
		}

		/// <summary>判斷目前所在的窄巷節點 (含站點本身)：位置推定為準，狀態欄位與之不一致時記 log</summary>
		private MapPoint ResolveCurrentLaneNode()
		{
			MapPoint byState = string.IsNullOrEmpty(Mobile_Robot.CurrentInteractionStation) ? null : MR_PathFinder.FindStationByName(Mobile_Robot.CurrentInteractionStation);
			var pose = Mobile_Robot.LastState?.agvPosition;
			if (pose == null) return byState;
			double laneTolerance = Math.Max(0, MrmpInt("InteractionToleranceMm", 500)) / 1000.0;
			double gatewayTolerance = Math.Max(0, MrmpInt("InteractionGatewayToleranceMm", 100)) / 1000.0;
			MapPoint byPos = MR_PathFinder.FindLaneNodeByPosition(pose.x, pose.y, laneTolerance, gatewayTolerance);
			if (byState != null && (byPos == null || byPos.ID != byState.ID))
				Log.WriteSystemLog("Interaction", $"記錄節點 {byState.Name ?? byState.ID} 與位置推定 {(byPos == null ? "無" : (byPos.Name ?? byPos.ID))} 不一致，以位置推定為準");
			return byPos;
		}

		private double MapDistM(MapPoint a, double bx, double by)
		{
			double dx = a.X - bx, dy = a.Y - by;
			return Math.Sqrt(dx * dx + dy * dy) * MR_PathFinder.MetersPerPixel;
		}

		/// <summary>在 fromLane 所在窄巷內，找出離開到最接近 (targetX, targetY) 地圖座標的最佳 gateway 與其路徑</summary>
		private bool TryFindExitGate(MapPoint fromLane, double targetX, double targetY, out MapPoint exitGate, out List<MapPoint> exitPath)
		{
			exitGate = null; exitPath = null; double best = double.MaxValue;
			foreach (var g in MR_PathFinder.GetLaneGateways())
			{
				var lp = MR_PathFinder.FindLanePath(fromLane.ID, g.ID, out double len);
				if (lp == null) continue;
				double cost = len + MapDistM(g, targetX, targetY);
				if (cost < best) { best = cost; exitGate = g; exitPath = lp; }
			}
			return exitGate != null;
		}

		/// <summary>從地圖座標 (fromX, fromY) 找出進入 targetId 所在窄巷的最佳 gateway 與其路徑</summary>
		private bool TryFindEntryGate(double fromX, double fromY, string targetId, out MapPoint entryGate, out List<MapPoint> entryPath)
		{
			entryGate = null; entryPath = null; double best = double.MaxValue;
			foreach (var g in MR_PathFinder.GetLaneGateways())
			{
				var lp = MR_PathFinder.FindLanePath(g.ID, targetId, out double len);
				if (lp == null) continue;
				double cost = MapDistM(g, fromX, fromY) + len;
				if (cost < best) { best = cost; entryGate = g; entryPath = lp; }
			}
			return entryGate != null;
		}

		/// <summary>以 AGVMap A* 規劃並派送至站點，等待到站；目標或起點在窄巷圖內時改以 translate 路徑通過窄巷</summary>
		private bool MoveToStation(MrStation st, out string reason)
		{
			reason = null;
			string prefix = Simulate ? "模擬：" : "";
			Log.WriteSystemLog("Mobile_Robot", $"{prefix}MR 前往站點 {st.StationId}");
			if (Simulate)
			{
				SleepBreakable(1000);
				if (BreakFlag) { reason = "Break"; return false; }
			}
			else
			{
				var pt = FindMapPoint(st);
				if (pt == null) { reason = "MapStationNotFound:" + st.StationId; return false; }
				if (!MoveToMapPoint(pt, out reason, st.IsChargeStation)) return false;
			}
			Log.WriteSystemLog("Mobile_Robot", $"{prefix}MR 已到達站點 {st.StationId}");
			return true;
		}

		/// <summary>mr_station 對應的地圖點位 (map_name 未設定時用 station_id)</summary>
		private MapPoint FindMapPoint(MrStation st)
		{
			return MR_PathFinder.FindStationByName(string.IsNullOrEmpty(st.MapName) ? st.StationId : st.MapName);
		}

		/// <summary>移動到地圖點位；目標或起點在窄巷圖內時改以 translate 路徑通過窄巷</summary>
		private bool MoveToMapPoint(MapPoint pt, out string reason, bool dock = false)
		{
			reason = null;
			_e84ChannelStation = null;
			if (BreakFlag) { reason = "Break"; return false; }
			if (Mobile_Robot.IsDocked && !RunWithTimeout(() => Mobile_Robot.UndockAsync(), UndockWaitMs, "Undock")) { reason = "UndockFail"; return false; }

			var pose = Mobile_Robot.LastState?.agvPosition;
			if (pose == null) { reason = "NoMrState"; return false; }
			MR_PathFinder.WorldToMap(pose.x, pose.y, out double sx, out double sy);

			bool targetInLane = MR_PathFinder.IsLaneNode(pt.ID);
			if (dock && targetInLane) { reason = "DockTargetInLane:" + pt.ID; return false; }
			var cur = ResolveCurrentLaneNode();
			Mobile_Robot.CurrentInteractionStation = cur?.ID;

			var navTarget = pt;
			List<MapPoint> afterLane = null;
			if (cur != null && targetInLane)
			{
				var lane = MR_PathFinder.FindLanePath(cur.ID, pt.ID, out double _);
				if (lane != null)
					return TranslateAlongLane(lane.Skip(1).ToList(), null, out reason);

				// 起終點分屬不同窄巷連通區 (不連通)：先退出目前巷道，再視同「起點在自由導航區」繼續處理，
				// 後面會自動尋找目標巷道的最佳入口 gateway 並自由導航過去。
				if (!TryFindExitGate(cur, pt.X, pt.Y, out var crossExitGate, out var crossExitPath))
				{ reason = "LaneNoGateway:" + cur.ID; return false; }
				Mobile_Robot.Log.Write("Interaction", $"跨巷：離開窄巷 {FormatMapPoint(cur)} → gateway {FormatMapPoint(crossExitGate)}");
				if (crossExitPath.Count > 1 && !TranslateAlongLane(crossExitPath.Skip(1).ToList(), null, out reason)) return false;
				MR_PathFinder.WorldToMap(Mobile_Robot.LastState?.agvPosition?.x ?? pose.x, Mobile_Robot.LastState?.agvPosition?.y ?? pose.y, out sx, out sy);
				cur = null;
			}
			if (cur != null)
			{
				if (!TryFindExitGate(cur, pt.X, pt.Y, out var exitGate, out var exitPath))
				{ reason = "LaneNoGateway:" + cur.ID; return false; }
				Mobile_Robot.Log.Write("Interaction", $"離開窄巷：{FormatMapPoint(cur)} → gateway {FormatMapPoint(exitGate)}");
				if (exitPath.Count > 1 && !TranslateAlongLane(exitPath.Skip(1).ToList(), null, out reason)) return false;
				if (exitGate.ID == pt.ID) return true;
				MR_PathFinder.WorldToMap(Mobile_Robot.LastState?.agvPosition?.x ?? pose.x, Mobile_Robot.LastState?.agvPosition?.y ?? pose.y, out sx, out sy);
			}
			else if (targetInLane)
			{
				if (!TryFindEntryGate(sx, sy, pt.ID, out var entryGate, out var entryPath))
				{ reason = "LaneNoGateway:" + pt.ID; return false; }
				Mobile_Robot.Log.Write("Interaction", $"進入窄巷：先導航到 gateway {FormatMapPoint(entryGate)}，再 translate 到 {FormatMapPoint(pt)}");
				navTarget = entryGate;
				afterLane = entryPath.Skip(1).ToList();
			}

			var start = new RoutePoint { X = sx, Y = sy, IsCurrentPosition = true };
			var target = new RoutePoint { X = navTarget.X, Y = navTarget.Y, StationId = navTarget.ID.ToString(), Theta = navTarget.Yaw };
			var route = MR_PathFinder.PlanFreeRoute(new List<RoutePoint> { start, target }, diagnoseOnFail: false);
			if (route == null || !route.Success) { reason = "PlanFail:" + (pt.Name ?? pt.ID); return false; }
			route.EndThetaIsVda = navTarget.Yaw.HasValue;
			route.FinalMove = dock || afterLane != null
				? VdaFinalMoveType.None
				: VdaFinalMoveType.TranslateKeepingYaw;
			route.EndName = navTarget.Name ?? navTarget.ID.ToString();
			route.StartName = route.StartName ?? "MR";

			_arrived.Reset();
			MR_PathFinder.ShowDispatchedRoute(route);
			if (!RunWithTimeout(() => Mobile_Robot.DispatchRouteAsync(route), SendTimeoutMs, "送出 Order")) { reason = "MqttSendFail"; return false; }
			if (!WaitArrival(TimeSpan.FromSeconds(MrmpInt("ArriveTimeoutSec", 600))))
			{
				reason = CycleMoveFailReason();
				return false;
			}
			Mobile_Robot.CurrentInteractionStation = null;
			if (afterLane != null && afterLane.Count > 0 && !TranslateAlongLane(afterLane, null, out reason)) return false;
			return true;
		}


        /// <summary>E84 交握。cont=true 表示同站還有後續步驟，本輪以 CONT 保持交握，最後一筆才全部結束。
        /// skipCompensation=true 表示車子沿用上一步驟的到站定位 (同站未重新移動)，UR 取放可略過重複補償</summary>
        private bool HandleTransfer(MrStep step, MrStation st, int bufferSlot, int stationSlot, JToken prm, bool acquire, bool cont, bool skipCompensation, string continueAction, out string reason)
        {
            reason = null;
            string recipe = (string)prm?["recipe"], jobInfo = (string)prm?["job_info"];
            if (recipe != null || jobInfo != null)
                WriteMrmpLog($"Step {step.Seq} recipe={recipe} job_info={jobInfo}");
            if (Simulate)
            {
                MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.E84);
                SleepBreakable(500);
                MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Handling);
                Log.WriteSystemLog("Simulate", $"Simulate {(acquire ? "pick" : "place")} {step.CarrierId} @ {st.StationId} slot {stationSlot} MR slot {bufferSlot}");
                SleepBreakable(500);
                return !BreakFlag;
            }
            bool e84 = MrmpInt("E84Enable", 1) == 1 && st.UseE84;
            bool ur = MrmpInt("UrEnable", 1) == 1;

            int e84Units = e84 ? Mobile_Robot.E84StationUnitCount : 0;
            if (e84)
            {
                MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.E84);
                if (e84Units == 0) { reason = "E84Fail"; return false; }
                if (!E84PrepareStation(st, out reason)) return false;
            }

            string handshakeResult = "FAILED";
            if (e84) WriteE84HandshakeSeparator("START", st.StationId, stationSlot);
            try
            {
                if (e84)
                {
                    // 同站連續步驟用 CONT；STN 依 station_slot 以二進位輸出 (slot 3 = STN_1 + STN_2)
                    if (cont) _e84ContPending = true;
                    if (!E84Begin(e84Units, acquire, stationSlot, cont, out reason)) return false;
                }

                MrmpDb.SetStepState(step.MissionId, step.Seq, StepState.Handling);
                if (ur)
                {
                    if (!(Mobile_Robot.UR?.IsReady ?? false)) { reason = "UrNotReady"; return false; }
                    string urReason;
                    if (!UrTransferAndWait(st, stationSlot, bufferSlot, acquire, out urReason, skipCompensation, step, continueAction)) { reason = urReason ?? "UrFail"; return false; }
                }

                if (e84 && !E84End(e84Units, out reason)) return false;
                if (e84) _e84ContPending = cont;
                handshakeResult = e84 && Mobile_Robot.E84Cantops.SimulationMode ? "SIMULATED" : "COMPLETED";
                return true;
            }
            finally
            {
                if (e84) WriteE84HandshakeSeparator("END (" + (BreakFlag && handshakeResult == "FAILED" ? "INTERRUPTED" : handshakeResult) + ")", st.StationId, stationSlot);
            }
        }

        /// <summary>任務中 E84 CONT 尚未解除 (同站連續取放中或途中失敗)</summary>
        private bool _e84ContPending;
        /// <summary>已完成 E84 RS232 ID/CH 設定的站點；移動時清除，到站後第一次取放重設</summary>
        private string _e84ChannelStation;
        /// <summary>SELECT ON 一次設定兩顆 E84 (含 BC 重試與整組重設) 的等待上限</summary>
        private const int E84ChannelTimeoutMs = 30000;

        /// <summary>依 mr_station 的 e84_N_id / e84_N_ch 切換兩顆 E84 (未設定則沿用 Setting)；共用 SELECT，故同一次 SELECT ON 內整組設定</summary>
        private bool E84PrepareStation(MrStation st, out string reason)
        {
            reason = null;
            if (_e84ChannelStation == st.StationId) return true;
            var ids = new string[2];
            var chs = new int?[2];
            for (int u = 0; u < 2; u++)
            {
                string id = st.GetE84Id(u);
                int? ch = st.GetE84Ch(u);
                if (string.IsNullOrWhiteSpace(id) && !ch.HasValue) continue;
                if (!string.IsNullOrWhiteSpace(id)) ids[u] = id.Trim();
                if (ch.HasValue) chs[u] = ch;
            }
            E84Log($"站點 {st.StationId} 切換 ID/CH：E84#1={ids[0]}/{chs[0]}，E84#2={ids[1]}/{chs[1]}");
            if (!RunWithTimeout(() => Mobile_Robot.E84SetStationChannelsAsync(ids, chs), E84ChannelTimeoutMs, "E84 切換 ID/CH"))
            { reason = "E84SetChannelFail"; E84Log($"站點 {st.StationId} 切換 ID/CH 失敗", true); return false; }
            _e84ChannelStation = st.StationId;
            return true;
        }

        /// <summary>流程細節寫入 E84 log，異常另行通知操作人員。</summary>
        private void E84Log(string message, bool isError = false)
        {
            string logMessage = isError ? "ERROR: " + message : message;
            Mobile_Robot.E84Cantops?.WriteFlowLog(logMessage);
            if (isError)
                Mobile_Robot.E84Cantops?.WriteSystemSummary("E84 交握異常 / Handshake error: " + message);
        }

        private void E84Summary(string message, string englishMessage)
        {
            Mobile_Robot.E84Cantops?.WriteSystemSummary("E84 " + message + " / " + englishMessage);
        }

        private void WriteE84HandshakeSeparator(string status, string station, int slot)
        {
            Mobile_Robot.E84Cantops?.WriteFlowLog("==================== E84 Handshake " + status +
                " station=" + station + " slot=" + slot + " ====================");
        }
        private bool EnableE84SimulationFallback(string reason)
        {
            if (BreakFlag) return false;
            var e84 = Mobile_Robot?.E84Cantops;
            if (e84 == null)
            {
                E84Log($"E84 失敗後無法切換模擬模式，E84 未初始化：{reason}", true);
                return false;
            }

            e84.SimulationMode = true;
            _e84ChannelStation = null;
            E84Log($"E84 失敗：{reason}；已切換 SimulationMode，排程繼續", true);
            return true;
        }
        /// <summary>E84 交握到 READY 後 TransferStart (CONT → BUSY)。cont=true 表示本輪後還有連續取放</summary>
        private bool E84Begin(int units, bool acquire, int stationSlot, bool cont, out string reason)
        {
            reason = null;
            string action = acquire ? "取料" : "放料";
            E84Log($"交握開始：{(acquire ? "Unload(取)" : "Load(放)")} slot {stationSlot}，CONT={(cont ? "ON" : "OFF")}, 等待 E84 GO/HO_AV 後輸出 CS_0");
            E84Summary($"開始交握：{action}，儲位 {stationSlot}", $"Handshake started: {(acquire ? "pick" : "place")}, slot {stationSlot}");
            bool cycle_acquire = true;  // 交握流程中，預設 E84 request 均為 uload
            bool ready = RunWithTimeout(() => RunAllE84(units, u => Mobile_Robot.E84StationStartAsync(u, cycle_acquire, stationSlot, cont)),
                MrmpInt("E84TimeoutSec", 120) * 1000, "E84 交握", out string readyFailReason);
            if (!ready) { reason = "E84Fail"; E84Log($"交握失敗 ({readyFailReason})", true); return false; }
            if (!RunWithTimeout(() => RunAllE84(units, u => Mobile_Robot.E84TransferStartAsync(u)), SendTimeoutMs, "E84 TransferStart")) { reason = "E84TransferStartFail"; E84Log("交握開始取放失敗", true); return false; }
            E84Log("READY 完成，已 BUSY ON，可開始 UR 動作");
            if (Mobile_Robot.E84Cantops.SimulationMode)
                E84Summary("交握就緒，開始取放", "Handshake ready; transfer started");
            return true;
        }

        /// <summary>E84 TransferFinish (BUSY OFF → COMPT ON) 後等待交握結束回到 Idle，下一輪才能開始</summary>
        private bool E84End(int units, out string reason)
        {
            reason = null;
            E84Log("UR 動作完成，送出 TransferFinish");
            if (!RunWithTimeout(() => RunAllE84(units, u => Mobile_Robot.E84TransferFinishAsync(u)), SendTimeoutMs, "E84 TransferFinish")) { reason = "E84TransferFinishFail"; E84Log("交握完成取放失敗", true); return false; }
            if (!RunWithTimeout(() => RunAllE84(units, u => Mobile_Robot.E84WaitHandoverAsync(u, SendTimeoutMs)), SendTimeoutMs + 2000, "E84 交握結束")) { reason = "E84HandoverFail"; E84Log("等待交握結束失敗", true); return false; }
            E84Log("交握結束 (COMPT/VALID/CS OFF，回到 Idle)");
            if (Mobile_Robot.E84Cantops.SimulationMode)
                E84Summary("交握完成", "Handshake completed");
            return true;
        }

        /// <summary>同時對前 count 顆 E84 執行同一動作，全部成功才回傳 true</summary>
        private static async Task<bool> RunAllE84(int count, Func<int, Task<bool>> action)
        {
            var tasks = new List<Task<bool>>();
            for (int unit = 0; unit < count; unit++) tasks.Add(action(unit));
            bool[] results = await Task.WhenAll(tasks);
            return results.All(ok => ok);
        }

        /// <summary>寫入失敗紀錄、發 Alarm，回傳停止原因</summary>
        private string WriteAndStop(CycleRecord rec, CycleStat stat)
        {
            rec.Result = "NG";
            WriteCycleCsv(rec);
            stat.Add(rec);
            Log.WriteSystemLog("Cycle", $"第 {rec.Cycle} 次 Cycle 失敗：{rec.Reason}，停止 Cycle");
            SendAlarm(AlarmTable.CoreCycleRunFail);
            return rec.Reason;
        }

        /// <summary>到站後 MR 實際位置與終點的距離 (m)</summary>
        private double CalcPosError(MapRouteData route)
        {
            var position = Mobile_Robot.LastState?.agvPosition;
            if (position == null || route.PathCoordinates.Count == 0) return double.NaN;
            MR_PathFinder.WorldToMap(position.x, position.y, out double mx, out double my);
            var end = route.PathCoordinates[route.PathCoordinates.Count - 1];
            double dx = mx - end.X, dy = my - end.Y;
            return Math.Sqrt(dx * dx + dy * dy) * MR_PathFinder.MetersPerPixel;
        }

        /// <summary>到站後 MR 朝向與終點指定朝向的差 (deg)；未指定終點朝向回傳 NaN</summary>
        private double CalcYawError(MapRouteData route)
        {
            var position = Mobile_Robot.LastState?.agvPosition;
            if (position == null || !route.EndTheta.HasValue) return double.NaN;
            double target = route.EndThetaIsVda ? route.EndTheta.Value : -route.EndTheta.Value;
            double yawDiff = position.theta - target;
            while (yawDiff > Math.PI) yawDiff -= 2 * Math.PI;
            while (yawDiff < -Math.PI) yawDiff += 2 * Math.PI;
            return Math.Abs(yawDiff) * 180.0 / Math.PI;
        }
        //=====Cycle Background=====
        private void BG_AutoRun_DoWork(object sender, DoWorkEventArgs e)
        {
            RefreshSystem();
            RefreshData();
            BreakFlag = false;
            e.Result = false;
            int pollMs = Math.Max(200, MrmpInt("MissionPollMs", 1000));
            Log.WriteSystemLog("Mission", "Mission 執行迴圈啟動");

            try
            {
                while (!BreakFlag)
                {
                    MrMission mission = null;
                    try { mission = MrmpDb.GetNextMission(MissionState.Pending); }
                    catch (Exception ex) { LogOnce("讀取 Mission 失敗：" + ex.Message); return; }

                    if (mission == null) { Log.WriteSystemLog("完成派貨任務"); e.Result = true; return; }
                    if (!Simulate)
                    {
                        if (!MR_PathFinder.IsMapLoaded) { LogOnce("地圖尚未載入，Mission 等待中"); Thread.Sleep(1000); continue; }
                        if (Mobile_Robot.LastState?.agvPosition == null) { LogOnce("尚未收到 MR state，Mission 等待中"); Thread.Sleep(1000); continue; }
                        if (Mobile_Robot.IsLowBattery) { GoChargeAndWait(); continue; }
                        string notReady = Mobile_Robot.CheckReadyForDispatch();
                        if (notReady != null) { LogOnce("MR 未就緒：" + notReady); SleepBreakable(pollMs); continue; }
                    }
                    _lastWaitMsg = null;

                    RunMission(mission);
                }
                e.Result = true;
            }
            catch (Exception ex)
            {
                SendAlarm(AlarmTable.CoreMissionLoopException);
                Log.WriteSystemLog("Mission", "Mission 迴圈例外：" + ex);
            }
            finally
            {
                CurrentMissionId = string.Empty;
                CurrentStepText = string.Empty;
                Log.WriteSystemLog("Mission", "Mission 執行迴圈結束");
            }
        }
        private void BG_AutoRun_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            Log.WriteSystemLog("System", "AutoRun Control close");
            RefreshSystem();
            if (e.Error != null)
            {
                Log.WriteSystemLog("Mission", "AutoRun 背景工作例外：" + e.Error);
                return;
            }
            if (BreakFlag || !(e.Result is bool completed && completed)) return;
            try
            {
                if (MrmpDb.GetNextMission(MissionState.Pending) != null)
                    TriggerAutoRun();
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Mission", "AutoRun 完成後檢查待執行任務失敗：" + ex.Message);
            }
        }

        /// <summary>
        /// Cycle 依序經過的站點 (mr_station.station_id)，依資料表 type 決定動作：
        /// TOOL 以 TOOL 槽 1~3 與 MR Buffer 交換 Feeder；STATION 先放後取，維持站內全空；CHARGE_STATION = Dock 充電。
        /// 可自由增減，允許沒有充電站或多個充電站。
        /// </summary>
        //private static readonly string[] CycleStationIds = { "LWDA77", "LOHBM1", "dock_3" };
        private static readonly string[] CycleStationIds = { "LWDA77", "DEMO002" };
        private const int CycleSlotCount = 3;

        private sealed class CycleStation
        {
            public MrStation Station;
            public MapPoint Point;
        }

        /// <summary>Cycle 開始前先驗證所有站點，避免跑到一半才發現設定錯誤</summary>
        private List<CycleStation> LoadCycleStations(bool e84Enable)
        {
            if (CycleStationIds.Length == 0) throw new Exception("Cycle 未設定站點");
            var list = new List<CycleStation>();
            foreach (string id in CycleStationIds)
            {
                var st = MrmpDb.GetStation(id);
                if (st == null) throw new Exception("mr_station 找不到站點 " + id);
                if (!st.Enable) throw new Exception("站點已停用：" + id);
                if (!st.IsWorkStation && !st.IsChargeStation) throw new Exception($"站點 {id} type 無效：{st.Type}");
                var pt = FindMapPoint(st);
                if (pt == null) throw new Exception($"地圖缺少站點 {id} (map_name={st.MapName})");
                if (st.IsChargeStation)
                {
                    if (!string.Equals(MrStationType.FromMapType(pt.StationTypeName), MrStationType.ChargeStation))
                        throw new Exception($"站點 {id} 為充電站，但地圖點位不是充電站");
                }
                else
                {
                    if (!TryGetUrStage(st, out UR_Robot.RobotStageType stage)
                        || (stage != UR_Robot.RobotStageType.TOOL && stage != UR_Robot.RobotStageType.STATION))
                        throw new Exception($"站點 {id} Cycle ur_stage 僅支援 TOOL 或 STATION：{st.UrStage}");
                    if (Mobile_Robot.UR == null) throw new Exception("UR 未初始化");
                    if (e84Enable && st.UseE84 && Mobile_Robot.E84StationUnitCount == 0) throw new Exception($"站點 {id} 需要 E84，但 E84 未初始化");
                }
                list.Add(new CycleStation { Station = st, Point = pt });
            }
            Log.WriteSystemLog("Cycle", "Cycle 站點：" + string.Join(" → ", list.Select(c => $"{c.Station.StationId}({(c.Station.IsChargeStation ? "充電" : c.Station.UrStage + (e84Enable && c.Station.UseE84 ? "+E84" : ""))})")));
            foreach (var cycleStation in list.Where(c => c.Station.IsWorkStation))
            {
                bool stationE84 = cycleStation.Station.UseE84;
                string e84Status = !e84Enable ? "略過：Setting/MRMP/E84Enable=0"
                    : !stationE84 ? "略過：mr_station.e84_enable=0"
                    : "啟用，將執行 E84 交握";
                Log.WriteSystemLog("Cycle", $"站點 {cycleStation.Station.StationId} E84 設定：全域={(e84Enable ? "ON" : "OFF")}, 站點={(cycleStation.Station.E84Enable ? "ON" : "OFF")}；{e84Status}");
                E84Log($"Cycle 站點 {cycleStation.Station.StationId} E84 設定：全域={(e84Enable ? "ON" : "OFF")}, 站點={(cycleStation.Station.E84Enable ? "ON" : "OFF")}；{e84Status}");
            }
            return list;
        }

        private void ValidateCycleBuffer()
        {
            if (Mobile_Robot?.Buffer == null) throw new Exception("MR Buffer 未初始化");
            int loaded = 0, empty = 0;
            for (int slot = 1; slot <= MR_Buffer.SlotCount; slot++)
            {
                if (Mobile_Robot.Buffer.IsTransferring(slot)) throw new Exception($"MR Buffer {slot} 正在搬運中，無法開始 Cycle");
                MR_Buffer.BufferState state = Mobile_Robot.Buffer.GetState(slot);
                if (state == MR_Buffer.BufferState.Loaded) loaded++;
                else if (state == MR_Buffer.BufferState.Empty) empty++;
                else throw new Exception($"MR Buffer {slot} 帳籍未知，請確認後再執行 Cycle");
            }
            if (loaded != CycleSlotCount || empty != MR_Buffer.SlotCount - CycleSlotCount)
                throw new Exception($"Cycle 要求 MR Buffer 為 {CycleSlotCount} 格有料、{MR_Buffer.SlotCount - CycleSlotCount} 格空；目前有料 {loaded} 格、空 {empty} 格");
        }

        private List<int> GetCycleBufferSlots(MR_Buffer.BufferState requiredState)
        {
            var slots = new List<int>();
            for (int slot = 1; slot <= MR_Buffer.SlotCount; slot++)
                if (Mobile_Robot.Buffer.GetState(slot) == requiredState)
                    slots.Add(slot);
            return slots;
        }

        private int FindCycleBufferSlot(MR_Buffer.BufferState requiredState)
        {
            var slots = GetCycleBufferSlots(requiredState);
            if (slots.Count > 0) return slots[0];
            throw new Exception($"MR Buffer 找不到狀態為 {requiredState} 的可用儲位");
        }

        private void CycleTransferOne(MrStation st, int stationSlot, int mrSlot, bool pick, bool e84, int units, bool cont, bool skipCompensation, string continueAction)
        {
            if (BreakFlag) throw new OperationCanceledException();
            string reason;
            Log.WriteSystemLog("Cycle", $"站點 {st.StationId} {(pick ? "取料" : "放料")}，站點槽 {stationSlot}，MR 槽 {mrSlot}，E84={(e84 ? "ON" : "OFF")}，略過補償={(skipCompensation ? "YES" : "NO")}，ContinueAction={continueAction}");
            Mobile_Robot.Log.Write("Cycle", $"{st.StationId} {(pick ? "Pick" : "Place")} station {stationSlot} ↔ MR {mrSlot}" + (e84 ? (cont ? " (E84 CONT)" : " (E84 最後一輪)") : " (E84 略過)") + (skipCompensation ? " (同站略過補償)" : ""));
            E84Log($"Cycle TransferOne {st.StationId} {(pick ? "取料" : "放料")} station slot {stationSlot}, MR slot {mrSlot}, E84={(e84 ? "ON" : "OFF")}");
            string handshakeResult = "FAILED";
            bool simulationFallback = false;
            if (e84) WriteE84HandshakeSeparator("START", st.StationId, stationSlot);
            try
            {
                if (e84 && !E84Begin(units, pick, stationSlot, cont, out reason))
                {
                    if (!EnableE84SimulationFallback(reason))
                        throw new Exception("E84 交握失敗：" + (BreakFlag ? "Break" : reason));
                    simulationFallback = true;
                }
                if (!UrTransferAndWait(st, stationSlot, mrSlot, pick, out reason, skipCompensation, null, continueAction)) throw new Exception("Transfer 失敗：" + reason);
                if (e84 && !E84End(units, out reason))
                {
                    if (!EnableE84SimulationFallback(reason))
                        throw new Exception("E84 交握結束失敗：" + (BreakFlag ? "Break" : reason));
                    simulationFallback = true;
                }
                handshakeResult = simulationFallback ? "SIMULATION FALLBACK" :
                    (e84 && Mobile_Robot.E84Cantops.SimulationMode ? "SIMULATED" : "COMPLETED");
            }
            finally
            {
                if (e84) WriteE84HandshakeSeparator("END (" + (BreakFlag && handshakeResult == "FAILED" ? "INTERRUPTED" : handshakeResult) + ")", st.StationId, stationSlot);
            }
            MR_Buffer.BufferState expected = pick ? MR_Buffer.BufferState.Loaded : MR_Buffer.BufferState.Empty;
            if (Mobile_Robot.Buffer.GetState(mrSlot) != expected)
                throw new Exception($"Transfer 完成後 MR{mrSlot} 帳籍不符，預期 {expected}，目前 {Mobile_Robot.Buffer.GetState(mrSlot)}");
        }

        /// <summary>TOOL 與 MR 交換三把 Feeder；STATION 先放後取並保持站內全空，MR 槽依帳籍動態選取。</summary>
        private void CycleTransferStation(MrStation st, bool e84Enable)
        {
            bool e84 = e84Enable && st.UseE84;
            int units = e84 ? Mobile_Robot.E84StationUnitCount : 0;
            string reason;
            if (!e84)
            {
                string skipReason = !e84Enable ? "Setting/MRMP/E84Enable=0" : "mr_station.e84_enable=0";
                E84Log($"站點 {st.StationId} Cycle 取放不執行 E84：{skipReason}");
            }
            if (e84 && !E84PrepareStation(st, out reason)
                && !EnableE84SimulationFallback(reason))
                throw new Exception("E84 切換 ID/CH 失敗：" + (BreakFlag ? "Break" : reason));
            ValidateCycleBuffer();
            int total = CycleSlotCount * 2, round = 0;
            try
            {
                if (string.Equals(st.UrStage, UR_Robot.RobotStageType.TOOL.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    // 固定本輪原有的三個有料槽作為放料來源；四格 Buffer 僅有一個空槽，取料時需每輪重找。
                    var originalLoadedSlots = GetCycleBufferSlots(MR_Buffer.BufferState.Loaded);
                    var originalEmptySlots = GetCycleBufferSlots(MR_Buffer.BufferState.Empty);
                    if (originalLoadedSlots.Count != CycleSlotCount || originalEmptySlots.Count != MR_Buffer.SlotCount - CycleSlotCount)
                        throw new Exception($"TOOL 3 換 3 前 MR Buffer 槽位數不符：有料 {originalLoadedSlots.Count}、空 {originalEmptySlots.Count}");

                    for (int index = 0; index < CycleSlotCount; index++)
                    {
                        int stationSlot = index + 1;
                        int emptyMrSlot = FindCycleBufferSlot(MR_Buffer.BufferState.Empty);
                        round++;
                        CycleTransferOne(st, stationSlot, emptyMrSlot, true, e84, units, round < total, round > 1,
                            index > 0 ? "CONTINUE" : string.Empty);

                        round++;
                        CycleTransferOne(st, stationSlot, originalLoadedSlots[index], false, e84, units, round < total, round > 1,
                            index < CycleSlotCount - 1 ? "WAIT" : string.Empty);
                    }
                }
                else
                {
                    for (int slot = 1; slot <= CycleSlotCount; slot++)
                    {
                        int loadedMrSlot = FindCycleBufferSlot(MR_Buffer.BufferState.Loaded);
                        round++;
                        CycleTransferOne(st, slot, loadedMrSlot, false, e84, units, round < total, round > 1,
                            slot == CycleSlotCount ? "WAIT" : string.Empty);
                    }
                    for (int slot = 1; slot <= CycleSlotCount; slot++)
                    {
                        int emptyMrSlot = FindCycleBufferSlot(MR_Buffer.BufferState.Empty);
                        round++;
                        CycleTransferOne(st, slot, emptyMrSlot, true, e84, units, round < total, round > 1,
                            slot == 1 ? "CONTINUE" : string.Empty);
                    }
                }
                ValidateCycleBuffer();
                CycleHomeAndWait();
            }
            finally
            {
                if (e84)
                {
                    E84Log($"{st.StationId} 連續取放結束，確認 CONT 狀態");
                    if (!Mobile_Robot.E84ReleaseCont())
                        E84Log($"{st.StationId} CONT 未解除，請確認設備與機器人安全後復歸 E84", true);
                }
            }
        }

        private void BG_CycleRun_DoWork(object sender, DoWorkEventArgs e)
        {
            e.Result = false;
            string step = "Init";
            try
            {
                int normalChargeSec = ReadCycleChargeSeconds("NormalChargeSec", 10);
                int lowChargeSec = ReadCycleChargeSeconds("LowChargeSec", 300);
                double lowChargeThresholdPercent = ReadCycleChargeThresholdPercent();
                if (!MR_PathFinder.IsMapLoaded) throw new Exception("地圖尚未載入");
                bool e84Enable = MrmpInt("E84Enable", 1) == 1;
                var stations = LoadCycleStations(e84Enable);
                CycleTime = 0;
                CheckCycleReady();
                CycleHomeAndWait();
                while (!BreakFlag)
                {
                    Log.WriteSystemLog("Cycle", $"開始 Cycle {CycleTime + 1}");
                    foreach (var c in stations)
                    {
                        step = c.Station.StationId;
                        CheckCycleReady();
                        Log.WriteSystemLog("Mobile_Robot", $"MR 前往站點 {step}");
                        if (!MoveToMapPoint(c.Point, out string moveReason, c.Station.IsChargeStation))
                        {
                            Mobile_Robot.Log.Write("Cycle", $"前往 {step} 失敗：{moveReason}");
                            throw new Exception($"前往 {step} 失敗：" + DescribeFailure(moveReason));
                        }
                        Log.WriteSystemLog("Mobile_Robot", $"MR 已到達站點 {step}");
                        // 以所在站點的 e84_enable 決定離站時 SELECT 是否要 ON (充電站為 0)
                        Mobile_Robot.E84SelectStationEnabled = e84Enable && c.Station.UseE84;
                        if (c.Station.IsChargeStation)
                        {
                            WaitCycleCharge(normalChargeSec, lowChargeSec, lowChargeThresholdPercent);
                            CycleHomeAndWait();
                        }
                        else
                            CycleTransferStation(c.Station, e84Enable);
                    }
                    CycleTime++;
                    Log.WriteSystemLog("Cycle", $"Cycle {CycleTime} 完成");
                }
                e.Result = true;
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Cycle", $"CycleRun 結束 ({step})：{(BreakFlag ? "使用者中斷" : ex.Message)}");
                if (!BreakFlag) SendAlarm(AlarmTable.CoreCycleRunFail);
            }
        }
        private void BG_CycleRun_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                BreakFlag = true;
                Log.WriteSystemLog("Cycle", "CycleRun 背景工作例外：" + e.Error);
                SendAlarm(AlarmTable.CoreCycleRunFail);
            }
            else if (!(e.Result is bool ok && ok))
                BreakFlag = true;
            Log.WriteSystemLog("System", "CycleRun Control close");
            RefreshSystem();
        }

        private void BG_CycleRun_STK_DoWork(object sender, DoWorkEventArgs e)
        { // need test 20230411 JAY
            CycleTime++;
        }
        private void BG_CycleRun_STK_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            Log.WriteSystemLog("System", "CycleRun Control close, Cycle 結束");
            RefreshSystem();
        }

        private void BG_ManualMonitor_DoWork(object sender, DoWorkEventArgs e)
        {
            RefreshSystem();
        }
        private void BG_ManualMonitor_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            Log.WriteSystemLog("System", "Particle (SPC) Monitor close, SPC 結束");
            RefreshSystem();
        }

        private void BG_LP1AutoRun_DoWork(object sender, DoWorkEventArgs e)
        {

        }
        private void BG_LP1AutoRun_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            Log.WriteSystemLog("System", "LoadPort 1 開始執行開關蓋完畢");
            RefreshSystem();
        }

        private void BG_LP2AutoRun_DoWork(object sender, DoWorkEventArgs e)
        {

        }
        private void BG_LP2AutoRun_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            Log.WriteSystemLog("System", "LoadPort 2 開始執行開關蓋完畢");
            RefreshSystem();
        }
        //=====Cycle Check=====
        private void CycleHomeAndWait()
        {
            if (BreakFlag) throw new OperationCanceledException();
            UR_Robot ur = Mobile_Robot.UR;
            if (ur == null) throw new Exception("UR 未初始化，禁止 MR 移動");
            Log.WriteSystemLog("Cycle", "MR 移動前執行 Home，等待安全點位完成");
            if (!UrRunAndWait(UR_Robot.URCommand.Home, null, 0, Math.Max(1, ur.TimeOut) * 1000, out string reason))
                throw new Exception("Home 失敗，禁止 MR 移動：" + reason);
            Log.WriteSystemLog("Cycle", "Home 安全點位完成，允許 MR 移動");
        }

        private static int ReadCycleChargeSeconds(string name, int defaultValue)
        {
            string value = XML.Read("Setting", "Setting/Cycle/" + name, defaultValue.ToString());
            if (!int.TryParse(value, out int seconds) || seconds <= 0 || seconds > int.MaxValue / 1000)
                throw new Exception("充電時間設定無效：" + name + "=" + value);
            return seconds;
        }

        private static double ReadCycleChargeThresholdPercent()
        {
            string value = XML.Read("Setting", "Setting/Cycle/LowChargeThresholdPercent", "50");
            if (!double.TryParse(value, out double threshold) || double.IsNaN(threshold) || double.IsInfinity(threshold) || threshold < 0 || threshold > 100)
                throw new Exception("充電電量門檻設定無效：LowChargeThresholdPercent=" + value);
            return threshold;
        }

        private void CheckCycleReady()
        {
            if (BreakFlag) throw new OperationCanceledException();
            string reason = Mobile_Robot.CheckReadyForDispatch();
            if (reason != null) throw new Exception("MR 未就緒：" + reason);
        }

        private void WaitCycleCharge(int normalSeconds, int lowSeconds, double lowChargeThresholdPercent)
        {
            var start = Stopwatch.StartNew();
            while (!Mobile_Robot.IsCharging)
            {
                if (BreakFlag) throw new OperationCanceledException();
                if (!Mobile_Robot.IsConnected) { SendAlarm(AlarmTable.MRChargeBeforeFail); break; } // 充電站未回
                if (start.Elapsed >= TimeSpan.FromSeconds(60)) { SendAlarm(AlarmTable.MRChargeBeforeFail); break; } //充電站未回報充電中
                SleepBreakable(100);
            }
            double battery = Mobile_Robot.BatteryPercent;
            if (double.IsNaN(battery) || double.IsInfinity(battery) || battery < 0 || battery > 100)
                throw new Exception("充電電量無效：" + battery);
            int seconds = CycleChargeSeconds(battery, normalSeconds, lowSeconds, lowChargeThresholdPercent);
            Log.WriteSystemLog("Cycle", $"電量 {battery:F1}%，門檻 {lowChargeThresholdPercent:F1}%，充電 {seconds} 秒");
            start.Restart();
            while (start.Elapsed < TimeSpan.FromSeconds(seconds))
            {
                if (BreakFlag) throw new OperationCanceledException();
                if (!Mobile_Robot.IsConnected || !Mobile_Robot.IsCharging) { SendAlarm(AlarmTable.MRChargingFail); break; } // 充電站未回
                SleepBreakable(100);
            }
            if (BreakFlag) throw new OperationCanceledException();
        }

        private static int CycleChargeSeconds(double battery, int normalSeconds, int lowSeconds, double lowChargeThresholdPercent)
        {
            return battery < lowChargeThresholdPercent ? lowSeconds : normalSeconds;
        }

        private string CycleMoveFailReason()
        {
            if (BreakFlag) return "Break";
            if (Mobile_Robot.OrderFailureReason != null) return "OrderFail:" + Mobile_Robot.OrderFailureReason;
            if (Mobile_Robot.TranslateFailed) return "TranslateFail:" + Mobile_Robot.TranslateFailReason;
            if (Mobile_Robot.DockState == VdaDockState.Failed) return "DockFail:" + Mobile_Robot.DockFailReason;
            return "ArriveTimeout";
        }
        //=====Foup Flow Event=====

        public void RefreshSystem()
        {
        }
        public void RefreshData()
        {
            RefreshCJList();
            RefreshFoupList();
        }
        public void RefreshCJList()
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate () { RefreshCJList(); }));
                return;
            }

            try
            {
                DGV_CJList.DataSource = MySQL.Read2DArray_Data(
                    "cjid,from_to,fouplist,state,createtime,starttime,endtime",
                    "pool_cj", "1");
                DGV_CJList.ReadOnly = true;
                for (int i = 0; i < DGV_CJList.Columns.Count; i++)
                    DGV_CJList.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Core", $"RefreshCJList failed: {ex.Message}");
            }
        }
        public void RefreshFoupList()
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate () { RefreshFoupList(); }));
                return;
            }
            CoreAction?.Invoke(CoreActionItem.LotInfoChange);
        }
        public void RefreshCameraList()
        {
        }

        //=====傳送套件=====

        //=====Wait專用/有Timeout功能=====
        public void Interrupt()
        {
            BreakFlag = true;
            _arrived.Set();
        }

        //=====Event=====


        //=====Check ContinueRun Sequence =====


        //=====Lot Manage=====
        private void DataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = 0; i < ((DataGridView)sender).Rows.Count; i++)
                ((DataGridView)sender).Rows[i].HeaderCell.Value = (i + 1).ToString();
        }
        private void BT_RefreshCJList_Click(object sender, EventArgs e)
        {
            RefreshCJList();
        }
        private void BT_RefreshCameraList_Click(object sender, EventArgs e)
        {
            Log.WriteOperationLog("Press Refresh CameraList Button");
            RefreshCameraList();
        }
        private void BT_DeleteCJList_Click(object sender, EventArgs e)
        {
            if (DGV_CJList.CurrentCell == null)
                return;
            int RowIndex = DGV_CJList.CurrentCell.RowIndex;
            DialogResult result = MsgBox.ShowYesNo("確定刪除第" + (RowIndex + 1).ToString() + "列之CJ 以及相關FOUP資料? (此動作無法復原)");
            if (result == DialogResult.Yes)
            {
                string DeleteCJ = DGV_CJList["cjid", RowIndex].Value.ToString();
                int PortNumber = Convert.ToInt16(DeleteCJ.Substring(1, 1));
                MySQL.Delete("pool_foupinfo", "cjid = '" + DeleteCJ + "'");
                MySQL.Delete("pool_cj", "cjid = '" + DeleteCJ + "'");
                Log.WriteOperationLog("Press delete control job:" + DeleteCJ);
                RefreshData();
            }
        }


        // ====== Function ======

        private List<MissionPlanItem> PathtoMQTTJson(List<int> PahtList)
        {
            // 透過 Select 帶索引 (nodeId, index) 轉換並直接塞入 Parameters
            List<MissionPlanItem> missionPlan = PahtList.Select((nodeId, index) =>
            {
                return new MissionPlanItem
                {
                    Type = "station",
                    Value = nodeId.ToString(),
                    Parameters = new Dictionary<string, object>
                    {
                        { "speed", 1.2 },                                    // 運行速度 (m/s)
                    }
                };
            }).ToList();
            return missionPlan;
        }

        private async void DispathToMR(List<int> PahtList)
        {
            var plan = PathtoMQTTJson(PahtList);
            await Mobile_Robot.SendMissionByPlanAsync($"MR_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"), plan);
        }

        //=====Alarm=====
        private void SendAlarm(int ALID)
        {
            if (Alarm != null)
                Alarm(ALID.ToString(), AlarmTable.GetDescription(ALID));
        }

        #region ECID
        //====ECID====
        public int ECID_LP1_Enable = 6870100;




        //public string ECID_HighDiffPressure = "6010001";
        //public string ECID_LowDiffPressure = "6010002";
        //public string ECID_HumidityThres = "6020001";
        #endregion
        #region SVID
        //====SVID====
        public int SVID_ProcessState = 8000006;
        #endregion

        //=====Botton Click=====
        private void BT_McuEC_Click(object sender, EventArgs e)
        {

        }
        private void BT_AdviseEC_Click(object sender, EventArgs e)
        {
            DialogResult result = MsgBox.ShowYesNo("確定要修改設定?");
            if (result == DialogResult.No)
            {
                L_DiffPressure_textBox.Enabled = false;
                H_DiffPressure_textBox.Enabled = false;
                Humidity_textBox.Enabled = false;
                return;
            }

            L_DiffPressure_textBox.Enabled = true;
            H_DiffPressure_textBox.Enabled = true;
            Humidity_textBox.Enabled = true;

            Log.WriteOperationLog("按下確認修改開蓋閥值");
        }

        private void BT_AdvisePressure_Click(object sender, EventArgs e)
        {
            DialogResult result = MsgBox.ShowYesNo("確定要修改壓差設定?");
            if (result == DialogResult.No)
            {
                AutoRun_DiffPressure.Enabled = false;
                Manual_DiffPressure.Enabled = false;
                return;
            }

            AutoRun_DiffPressure.Enabled = true;
            Manual_DiffPressure.Enabled = true;

            Log.WriteOperationLog("按下修改充氣閥值");
        }
        private void BT_SavePressure_Click(object sender, EventArgs e)
        {

        }

        //private async void button1_Click(object sender, EventArgs e)
        //{
        //    // 如果還沒連線，先連線
        //    await MQTT_test.ConnectAsync();
        //    Thread.Sleep(500);
        //    await MQTT_test.SubscribeAsync("sensor/temperature", 0);

        //    Thread.Sleep(500);
        //    // 發佈
        //    await MQTT_test.PublishMessageAsync("cmd/control", "{\"action\":\"start\"}");
        //}


        // ===== MR Bridge =====
        private RouteData _currentRoute;
        private readonly object _routeLock = new object();

        public RouteData CurrentRoute
        {
            get { lock (_routeLock) { return _currentRoute; } }
        }



        // 暫代上位 MCS：路徑規劃完成後由 Core 以 RouteDispatch 事件派給 MobileRobot
        public delegate void RouteDispatchEvent(MapRouteData route);
        public event RouteDispatchEvent OnRouteDispatch;

        public const double TurnThresholdDeg = 60.0;
        public const double TurnInsertDistanceM = 0.3;
        public const int RackEveryN = 5;

        private readonly ManualResetEvent _arrived = new ManualResetEvent(false);
        private readonly Random _rnd = new Random();
        /// <summary>本次 Cycle 判定不可達的 Rack ID (預檢不通或 A* 完整搜尋無路徑)，Cycle 開始時清空</summary>
        private readonly HashSet<string> _unreachableRacks = new HashSet<string>();

        private void HandleRoutePlaned(MapRouteData route)
        {
            if (route == null || !route.Success) return;
            OnRouteDispatch?.Invoke(route);
        }

        private string _lastWaitMsg;
        private void LogOnce(string msg)
        {
            if (_lastWaitMsg == msg) return;
            _lastWaitMsg = msg;
            Log.WriteSystemLog("Cycle", msg);
        }

        private void HandleOrderCompleted(string orderId)
        {
            if (orderId == Mobile_Robot.LastOrderId)
                _arrived.Set();
        }

        /// <summary>透過 UI 執行緒送出 UR 指令，並在 Core 背景執行緒等待結束</summary>
        private bool UrRunAndWait(UR_Robot.URCommand cmd, string target, int slot, int timeoutMs, out string reason)
        {
            reason = null;
            UR_Robot ur = Mobile_Robot.UR;
            bool sent = false;
            if (ur.InvokeRequired)
                ur.Invoke(new MethodInvoker(delegate () { sent = ur.SendCommand(cmd, target, slot); }));
            else
                sent = ur.SendCommand(cmd, target, slot);
            if (!sent) { reason = "UrSendFail"; return false; }
            return WaitUrCommand(cmd, timeoutMs, out reason);
        }

        /// <summary>mr_station.ur_stage 轉 UR 站點類型；無效或 MR (車上暫存不能當站點) 回傳 false</summary>
        private static bool TryGetUrStage(MrStation st, out UR_Robot.RobotStageType stage)
        {
            string text = st?.UrStage?.Trim();
            return Enum.TryParse(text, true, out stage)
                && !int.TryParse(text, out _)
                && Enum.IsDefined(typeof(UR_Robot.RobotStageType), stage)
                && stage != UR_Robot.RobotStageType.MR;
        }

        /// <summary>UR Transfer：Source/Target 分開指定 (站點 slot 與 MR slot)，站點端使用 mr_station.ur_stage，送出後等待結束。
        /// skipCompensation=true 表示車子已在本站定位過、未再移動，略過 UR 重複補償 (SkipDoorVisionFlag)</summary>
        private bool UrTransferAndWait(MrStation st, int stSlot, int mrSlot, bool pick, out string reason, bool skipCompensation = false, MrStep step = null, string continueAction = "")
        {
            reason = null;
            UR_Robot ur = Mobile_Robot.UR;
            if (ur == null) { reason = "UrNotReady"; return false; }
            UR_Robot.RobotStageType stage;
            if (!TryGetUrStage(st, out stage)) { reason = "UrStageInvalid:" + (st?.UrStage ?? ""); return false; }
            if (!skipCompensation && !string.Equals(continueAction, "CONTINUE", StringComparison.OrdinalIgnoreCase) && ur.IsStandby != true)
            {
                if (BreakFlag) { reason = "Break"; return false; }
                Log.WriteSystemLog(ModuleName, "UR 不在 Standby (" + (ur.IsStandby == null ? "Unknown" : "NoStandby") + ")，先執行 Standby");
                if (!UrRunAndWait(UR_Robot.URCommand.Standby, null, 0, Math.Max(1, ur.TimeOut) * 1000, out reason))
                {
                    reason = "UrStandbyFail:" + (reason ?? "");
                    return false;
                }
                if (ur.IsStandby != true) { reason = "UrNotStandby"; return false; }
                Log.WriteSystemLog(ModuleName, "UR Standby 完成，開始 Transfer");
            }
            bool sent = false;
            MethodInvoker send = delegate ()
            {
                if (BreakFlag) return;
                sent = pick
                    ? ur.CmdTransfer(stage, stSlot, UR_Robot.RobotStageType.MR, mrSlot, step?.CarrierId ?? string.Empty, skipCompensation, continueAction)
                    : ur.CmdTransfer(UR_Robot.RobotStageType.MR, mrSlot, stage, stSlot, step?.CarrierId ?? string.Empty, skipCompensation, continueAction);
            };
            if (ur.InvokeRequired) ur.Invoke(send); else send();
            if (!sent) { reason = "UrSendFail"; return false; }
            bool completed = WaitUrCommand(UR_Robot.URCommand.Transfer, Math.Max(1, ur.TimeOut) * 1000, out reason);
            if (completed && step != null)
            {
                int count = ur.GetTransferCode(out string feederId, out string carrierId);
                if (count != 1 || string.IsNullOrWhiteSpace(feederId) || string.IsNullOrWhiteSpace(carrierId)
                    || (!string.IsNullOrEmpty(step.FeederId) && !string.Equals(feederId, step.FeederId, StringComparison.Ordinal))
                    || !string.Equals(carrierId, step.CarrierId, StringComparison.Ordinal))
                {
                    Log.WriteSystemLog("Mission", $"警告：任務 {step.MissionId} 步驟 {step.Seq} 掃碼不符或不完整 (次數={count}, feeder={feederId}, carrier={carrierId}；預期 feeder={step.FeederId}, carrier={step.CarrierId})");
                }
                else if (pick && Mobile_Robot.Buffer.GetState(mrSlot) == MR_Buffer.BufferState.Loaded)
                {
                    Mobile_Robot.Buffer.SetIdentity(mrSlot, carrierId, feederId, "UR 2D Code");
                }
            }
            return completed;
        }

        /// <summary>輪詢等待 UR 指令結束 (統一在 Core 等待，避免跨執行緒問題)</summary>
        private bool WaitUrCommand(UR_Robot.URCommand cmd, int timeoutMs, out string reason)
        {
            reason = null;
            UR_Robot ur = Mobile_Robot.UR;
            var sw = Stopwatch.StartNew();
            while (ur.IsCommandPending(cmd))
            {
                if (BreakFlag) { reason = "Break"; return false; }
                if (sw.ElapsedMilliseconds > timeoutMs) { reason = "UrEndTimeout"; return false; }
                Thread.Sleep(50);
            }
            bool ok;
            if (!ur.TryGetCommandResult(cmd, out ok, out reason)) { reason = "UrNoResult"; return false; }
            return ok;
        }

        private const int SendTimeoutMs = 10000;

        /// <summary>以有限時間同步等待非同步作業；在 ThreadPool 執行避免同步內容死鎖，逾時視為失敗</summary>
        private bool RunWithTimeout(Func<Task<bool>> func, int timeoutMs, string what)
        {
            string ignored;
            return RunWithTimeout(func, timeoutMs, what, out ignored);
        }

        private bool RunWithTimeout(Func<Task<bool>> func, int timeoutMs, string what, out string failReason)
        {
            failReason = "未到 READY";
            var task = Task.Run(func);
            try
            {
                var sw = Stopwatch.StartNew();
                while (!task.Wait(50))
                {
                    if (BreakFlag) { failReason = "流程被中斷"; Log.WriteSystemLog(ModuleName, $"{what} 被中斷"); return false; }
                    if (sw.ElapsedMilliseconds > timeoutMs) { failReason = $"逾時 ({timeoutMs} ms)"; Log.WriteSystemLog(ModuleName, $"{what} 逾時 ({timeoutMs} ms)"); return false; }
                }
                bool result = task.Result;
                if (!result) failReason = "未到 READY";
                return result;
            }
            catch (AggregateException ex)
            {
                failReason = "例外";
                Log.WriteSystemLog(ModuleName, $"{what} 例外: {ex.InnerException?.Message ?? ex.Message}");
            }
            return false;
        }

        /// <summary>可被 BreakFlag 中斷的 Sleep，回傳 false 代表已中斷</summary>
        private bool SleepBreakable(int ms)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < ms)
            {
                if (BreakFlag) return false;
                Thread.Sleep(Math.Min(50, Math.Max(1, ms - (int)sw.ElapsedMilliseconds)));
            }
            return !BreakFlag;
        }

        private int UndockWaitMs => Mobile_Robot.UndockTimeoutMs + SendTimeoutMs;

        private bool WaitArrival(TimeSpan timeout)
        {
            var sw = Stopwatch.StartNew();
            while (!BreakFlag && sw.Elapsed < timeout)
            {
                bool arrived = _arrived.WaitOne(50);
                if (BreakFlag || Mobile_Robot.OrderFailureReason != null ||
                    Mobile_Robot.DockState == VdaDockState.Failed || Mobile_Robot.TranslateFailed) return false;
                if (arrived) return true;
            }
            return false;
        }

        // ====== Cycle 紀錄 ======
        private class CycleRecord
        {
            public DateTime Time = DateTime.Now;
            public int Cycle;
            public string TargetType;
            public string Target;
            public double DistanceM;
            public double PlanSec, MoveSec, UndockSec, UrSec;
            public string UrAction;
            public string Result;
            public string Reason;
            public double PosErrM = double.NaN;
            public double YawErrDeg = double.NaN;
            public string FinalMove;
            public void Fail(string reason) { Reason = reason; }
        }

        private class CycleStat
        {
            public int Total, Ok, Rack, Ur;
            public double MoveSum, MoveMax, UrSum, UrMax;
            public void Add(CycleRecord record)
            {
                Total++;
                if (record.Result != "OK") return;
                Ok++;
                MoveSum += record.MoveSec; MoveMax = Math.Max(MoveMax, record.MoveSec);
                if (record.TargetType == "Rack") Rack++;
                if (record.UrAction != null) { Ur++; UrSum += record.UrSec; UrMax = Math.Max(UrMax, record.UrSec); }
            }
            public string Summary()
            {
                return $"總數 {Total}，成功 {Ok}，Rack {Rack}，UR 取放 {Ur}，" +
                       $"移動平均 {(Ok > 0 ? MoveSum / Ok : 0):F1} s / 最大 {MoveMax:F1} s，" +
                       $"UR 平均 {(Ur > 0 ? UrSum / Ur : 0):F1} s / 最大 {UrMax:F1} s";
            }
        }

        private readonly object _csvLock = new object();
        private void WriteCycleCsv(CycleRecord record)
        {
            try
            {
                string dir = string.IsNullOrEmpty(LogPath) ? "C:\\AML" : LogPath;
                System.IO.Directory.CreateDirectory(dir);
                string file = System.IO.Path.Combine(dir, $"Cycle_{DateTime.Now:yyyyMMdd}.csv");
                string Esc(string text) => text == null ? "" : "\"" + text.Replace("\"", "\"\"") + "\"";
                lock (_csvLock)
                {
                    bool header = !System.IO.File.Exists(file);
                    using (var writer = new System.IO.StreamWriter(file, true, Encoding.UTF8))
                    {
                        if (header)
                            writer.WriteLine("Time,Cycle,TargetType,Target,DistanceM,PlanSec,MoveSec,UndockSec,UrAction,UrSec,Result,Reason,PosErrM,FinalMove,YawErrDeg");
                        writer.WriteLine(string.Join(",",
                            record.Time.ToString("yyyy-MM-dd HH:mm:ss"), record.Cycle, record.TargetType, Esc(record.Target),
                            record.DistanceM.ToString("F2"), record.PlanSec.ToString("F2"), record.MoveSec.ToString("F1"), record.UndockSec.ToString("F1"),
                            record.UrAction ?? "", record.UrSec.ToString("F1"), record.Result, Esc(record.Reason),
                            double.IsNaN(record.PosErrM) ? "" : record.PosErrM.ToString("F3"),
                            record.FinalMove ?? "",
                            double.IsNaN(record.YawErrDeg) ? "" : record.YawErrDeg.ToString("F2")));
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Cycle", "寫入 Cycle CSV 失敗：" + ex.Message);
            }
        }

        // ====== Cycle 設定 ======
        private class CycleConfig
        {
            public int Count = -1;
            public double MinDistanceM = 5;
            public int ArriveTimeoutSec = 600;
            public bool UrEnable = true;
            public int UrSlot = 1;
            public int UrTimeoutSec = 120;
            public int RetryCount = 1;
        }

        private CycleConfig LoadCycleConfig()
        {
            const string settingPath = "Setting/Cycle/";
            var config = new CycleConfig();
            if (int.TryParse(XML.Read("Setting", settingPath + "Count", "-1"), out int intValue)) config.Count = intValue;
            if (double.TryParse(XML.Read("Setting", settingPath + "MinDistanceM", "5"), out double doubleValue)) config.MinDistanceM = doubleValue;
            if (int.TryParse(XML.Read("Setting", settingPath + "ArriveTimeoutSec", "600"), out intValue)) config.ArriveTimeoutSec = intValue;
            if (bool.TryParse(XML.Read("Setting", settingPath + "UrEnable", "true"), out bool boolValue)) config.UrEnable = boolValue;
            if (int.TryParse(XML.Read("Setting", settingPath + "UrSlot", "1"), out intValue)) config.UrSlot = intValue;
            if (int.TryParse(XML.Read("Setting", settingPath + "UrTimeoutSec", "120"), out intValue)) config.UrTimeoutSec = intValue;
            if (int.TryParse(XML.Read("Setting", settingPath + "RetryCount", "1"), out intValue)) config.RetryCount = Math.Max(0, intValue);
            return config;
        }

        /// <summary>
        /// 規劃 Cycle 路徑：起點為 MR 目前位置；toRack=true 依序輪流 Rack (帶 Dock)，否則隨機空曠點。
        /// 終點直線距離需大於 minDistM。fixedRack 不為 null 時指定 Rack (重試用)。
        /// </summary>
        private MapRouteData PlanCycleRoute(bool toRack, ref int rackIndex, double minDistM, MapPoint fixedRack, out MapPoint rackUsed, out double distM, out string reason)
        {

            rackUsed = null;
            distM = 0;
            reason = null;
            if (!MR_PathFinder.IsMapLoaded) { reason = "MapNotLoaded"; return null; }
            var pose = Mobile_Robot.LastState?.agvPosition;
            if (pose == null) { reason = "NoMrState"; return null; }

            MR_PathFinder.WorldToMap(pose.x, pose.y, out double sx, out double sy);
            var start = new RoutePoint { X = sx, Y = sy, IsCurrentPosition = true };
            double mpp = MR_PathFinder.MetersPerPixel;

            var racks = toRack ? MR_PathFinder.GetStationsByType(StationTypes.Rack) : null;
            if (toRack && racks.Count == 0) { reason = "NoTarget"; return null; }
            if (toRack && fixedRack == null && racks.All(rackPoint => _unreachableRacks.Contains(rackPoint.ID.ToString())))
            {
                Log.WriteSystemLog("Cycle", "所有 Rack 皆已標記不可達，清除標記重新嘗試");
                _unreachableRacks.Clear();
            }

            bool anyFar = false;
            for (int attempt = 0; attempt < 20 && !BreakFlag; attempt++)
            {
                RoutePoint target;
                MapPoint rack = null;
                if (toRack)
                {
                    rack = fixedRack ?? racks[(rackIndex + attempt) % racks.Count];
                    if (fixedRack == null && _unreachableRacks.Contains(rack.ID.ToString())) continue;
                    target = new RoutePoint { X = rack.X, Y = rack.Y, StationId = rack.ID.ToString() };
                }
                else
                {
                    if (!MR_PathFinder.TryGetRandomFreePoint(_rnd, out PointF randomPoint)) continue;
                    target = new RoutePoint { X = randomPoint.X, Y = randomPoint.Y };
                }

                double dx = target.X - sx, dy = target.Y - sy;
                double dist = Math.Sqrt(dx * dx + dy * dy) * mpp;
                if (fixedRack == null && dist <= minDistM)
                {
                    if (toRack && attempt >= racks.Count - 1) break;
                    continue;
                }
                anyFar = true;

                var route = MR_PathFinder.PlanFreeRoute(new List<RoutePoint> { start, target }, diagnoseOnFail: false);
                if (route == null || !route.Success)
                {
                    var kind = MR_PathFinder.LastFailKind;
                    if (rack != null && (kind == PlanFailKind.Unreachable || kind == PlanFailKind.NoPath)
                        && _unreachableRacks.Add(rack.ID.ToString()))
                        Log.WriteSystemLog("Cycle", $"Rack {rack.Name ?? rack.ID.ToString()} 不可達 ({kind})，本次 Cycle 略過");
                    if (fixedRack != null) break;
                    continue;
                }

                if (rack != null)
                {
                    if (fixedRack == null) rackIndex = (rackIndex + attempt + 1) % racks.Count;
                    route.FinalMove = VdaFinalMoveType.TranslateKeepingYaw;
                    route.EndName = rack.Name ?? rack.ID.ToString();
                }
                route.StartName = route.StartName ?? "MR";
                route.EndName = route.EndName ?? $"Free({target.X:F0},{target.Y:F0})";
                rackUsed = rack;
                distM = dist;
                return route;
            }
            reason = anyFar ? "PlanFail" : "NoTarget";
            return null;
        }

        // ====== 事件註冊 ======
        private void HandleMissionStatusUpdated(MissionStatusReport report)
        {
            // 機器人回報狀態 (0: IDLE, 3: EXECUTING, 5: COMPLETED, 6: FAILED 等)
            Mobile_Robot.Log.Write("Core", $"收到任務進度: ID={report.MissionId}, Code={report.MissionStatusCode}, Target={report.CurrentTarget}");

            if (report.MissionStatusCode == 5) // COMPLETED
            {
                Log.WriteSystemLog($"[Core] 任務 {report.MissionId} 已完成！");
                // 觸發下一階段邏輯...
            }
        }

        // ==========================================
        // 接收機器人座標回調處理 (3.5.2)
        // ==========================================
        private void HandleRobotLocationUpdated(RobotLocationReport loc)
        {
            // 即時座標，可用於 UI 地圖繪製或避障運算
            // X: loc.RobotPosX, Y: loc.RobotPosY, Point: loc.CurrentPoint
        }
    }

    internal sealed class MrmpReportSchedule
    {
        private readonly int _movingLocationSec;
        private readonly int _stoppedLocationSec;
        private readonly int _batterySec;
        private int _locationTicks;
        private int _batteryTicks;

        public MrmpReportSchedule(int movingLocationSec, int stoppedLocationSec, int batterySec)
        {
            _movingLocationSec = movingLocationSec;
            _stoppedLocationSec = stoppedLocationSec;
            _batterySec = batterySec;
        }

        public void Advance(bool connected, bool movingOrUnknown, out bool locationDue, out bool batteryDue)
        {
            locationDue = false;
            batteryDue = false;
            if (!connected) return;

            if (++_locationTicks >= (movingOrUnknown ? _movingLocationSec : _stoppedLocationSec))
            {
                _locationTicks = 0;
                locationDue = true;
            }
            if (++_batteryTicks >= _batterySec)
            {
                _batteryTicks = 0;
                batteryDue = true;
            }
        }
    }
}
