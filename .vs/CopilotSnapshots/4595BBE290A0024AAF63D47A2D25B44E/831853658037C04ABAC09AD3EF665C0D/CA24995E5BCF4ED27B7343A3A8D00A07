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
                    CartOffset = (strCartOffset == string.Empty) ? null : strCartOffset.Split(',').Select(c => Convert.ToDouble(double.Parse(c))).ToArray();
                }
                catch
                {
                    //須補啥?

                }
            }
        }
        public AML_LogTab Log;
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
        public void Initial(AML_LogTab Ref_Log, AGVMapControl Ref_MR_PathFinder, MRControl Ref_Mobile_Robot)
        {
            Log = Ref_Log;
            MR_PathFinder = Ref_MR_PathFinder;
            Mobile_Robot = Ref_Mobile_Robot;

            MR_PathFinder.Initial();
            Mobile_Robot.Initial();

            LogPath = XML.Read("Setting/Form1/Logfolder", "C:\\AML");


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
            try { Mobile_Robot?.Shutdown(); } catch { }
        }

        // ====== MRMP 本機模擬 (不經 Broker) ======
        private int _simSeq;

        /// <summary>mode: 1=ACQUIRE_DEPOSIT (A取→B放)，2=TRANSFER_SWAP (A→B、B→C)</summary>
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
                    + "{\"type\":\"action\",\"value\":\"TRANSFER_SWAP\",\"parameters\":{\"transfer_info\":["
                    + "{\"carrier_id\":\"CARRIER-0001\",\"source\":\"UUIDA\",\"dest\":\"UUIDB\"},"
                    + "{\"carrier_id\":\"CARRIER-0002\",\"source\":\"UUIDB\",\"dest\":\"UUIDC\"}]}}]}";

            var msg = new MqttMessageInfo { Topic = "sim", Payload = json };
            msg.UserProperties["job_id"] = "JOB-SIM";
            var reply = MrmpService.Handle(msg, JObject.Parse(json));
            if (!BG_AutoRun.IsBusy) BG_AutoRun.RunWorkerAsync();
            string result = $"[模擬 {mid}] code={reply.ReturnCode} {reply.Description}";
            Log.WriteSystemLog("MRMP", result);
            return result;
        }

        // ====== MRMP 初始化 ======
        private System.Threading.Timer _mrmpTimer;
        private int _locTick, _batTick;

        private void InitialMrmp()
        {
            try
            {
                Mrmp = new MrmpClient();
                Mrmp.Initial();
                Mrmp.Log += msg => Log.WriteSystemLog("MRMP", msg);
                Mrmp.PoseProvider = () =>
                {
                    var p = Mobile_Robot.LastState?.agvPosition;
                    return p == null ? new MrmpPose() : new MrmpPose { X = p.x, Y = p.y, Theta = p.theta, MapId = p.mapId };
                };
                MrmpService = new MrmpMissionService(Mrmp);
                MrmpService.Log += msg => Log.WriteSystemLog("MRMP", msg);
                MrmpService.Register();

                int n = MrmpDb.AbortUnfinishedMissions("Aborted by restart");
                if (n > 0) Log.WriteSystemLog("MRMP", $"啟動時中止 {n} 筆未完成 Mission");

                try
                {
                    string stPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MrmpStations.json");
                    int sc = MrmpDb.ImportStations(stPath);
                    Log.WriteSystemLog("MRMP", sc < 0 ? "找不到 MrmpStations.json，略過站點匯入" : $"匯入站點 {sc} 筆");
                }
                catch (Exception ex) { Log.WriteSystemLog("MRMP", "站點匯入失敗：" + ex.Message); }

                if (!Mrmp.Enabled) return;
                Task.Run(async () =>
                {
                    try { await Mrmp.StartAsync(); }
                    catch (Exception ex) { Log.WriteSystemLog("MRMP", "連線失敗：" + ex.Message); }
                });

                int locSec = Math.Max(1, MrmpInt("LocReportSec", 10));
                int batSec = Math.Max(1, MrmpInt("BatteryReportSec", 60));
                _mrmpTimer = new System.Threading.Timer(_ =>
                {
                    try
                    {
                        if (!Mrmp.IsConnected) return;
                        string mid = CurrentMissionId;
                        if (++_locTick >= locSec) { _locTick = 0; Mrmp.ReportLocationAsync(mid); }
                        if (++_batTick >= batSec)
                        {
                            _batTick = 0;
                            var b = Mobile_Robot.LastState?.batteryState;
                            if (b != null) Mrmp.ReportBatteryAsync(mid, (int)Math.Round(b.batteryCharge), b.charging ? "CHARGING" : "NOT_CHARGING");
                        }
                    }
                    catch { }
                }, null, 1000, 1000);

                if (!BG_AutoRun.IsBusy) BG_AutoRun.RunWorkerAsync();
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

        private static int MrmpInt(string key, int def)
        {
            int v;
            return int.TryParse(XML.Read("Setting/MRMP/" + key, def.ToString()), out v) ? v : def;
        }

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
                    MrMission m = null;
                    try { m = MrmpDb.GetNextMission(MissionState.Pending); }
                    catch (Exception ex) { LogOnce("讀取 Mission 失敗：" + ex.Message); Thread.Sleep(3000); continue; }

                    if (m == null) { Thread.Sleep(pollMs); continue; }
                    if (!MR_PathFinder.IsMapLoaded) { LogOnce("地圖尚未載入，Mission 等待中"); Thread.Sleep(1000); continue; }
                    if (Mobile_Robot.LastState?.agvPosition == null) { LogOnce("尚未收到 MR state，Mission 等待中"); Thread.Sleep(1000); continue; }
                    _lastWaitMsg = null;

                    RunMission(m);
                }
                e.Result = true;
            }
            catch (Exception ex)
            {
                SendAlarm(AlarmTable.CoreMissionFail);
                Log.WriteSystemLog("Mission", "Mission 迴圈例外：" + ex);
            }
            finally
            {
                CurrentMissionId = string.Empty;
                CurrentStepText = string.Empty;
                Log.WriteSystemLog("Mission", "Mission 執行迴圈結束");
            }
        }

        private void RunMission(MrMission m)
        {
            CurrentMissionId = m.MissionId;
            Log.WriteSystemLog("Mission", $"開始 Mission {m.MissionId}，共 {m.Steps.Count} 步");
            var onboard = new Dictionary<string, int>();   // carrier_id -> robot buffer slot
            string lastStation = null;
            MrStep lastStep = null;
            string failReason = null;

            MissionStatus(m.MissionId, MissionState.Started, m.CurrentTarget);
            MissionStatus(m.MissionId, MissionState.Executing, m.CurrentTarget);

            foreach (var s in m.Steps)
            {
                if (BreakFlag) { failReason = "Break"; break; }
                CurrentStepText = $"#{s.Seq} {s.Action} {s.CarrierId} @ {s.StationId}";
                if (s.State == StepState.Done || s.State == StepState.Skipped) { lastStation = s.StationId; lastStep = s; continue; }

                var st = MrmpDb.GetStation(s.StationId);
                if (st == null) { failReason = "StationNotFound:" + s.StationId; MrmpDb.SetStepState(s.Id, StepState.Failed, failReason); break; }

                JToken prm = null;
                try { prm = string.IsNullOrEmpty(s.ActionParamJson) ? null : JToken.Parse(s.ActionParamJson); } catch { }

                // 1. 移動
                if (s.StationId != lastStation)
                {
                    if (lastStation != null && lastStep != null)
                        MissionEvent(m, MrmpEvent.RobotDeparted, lastStation, null, "Robot departed", lastStep, null);

                    MrmpDb.SetStepState(s.Id, StepState.Moving);
                    MissionStatus(m.MissionId, MissionState.Executing, s.StationId);
                    MrmpDb.SetMissionState(m.MissionId, MissionState.Executing, s.StationId);
                    if (!MoveToStation(st, out failReason)) { MrmpDb.SetStepState(s.Id, StepState.Failed, failReason); break; }
                    lastStation = s.StationId;
                    MissionEvent(m, MrmpEvent.RobotArrived, s.StationId, null, "Robot arrived", s, prm);
                }
                MrmpDb.SetStepState(s.Id, StepState.Arrived);

                // 2. E84 + UR 取放
                bool acquire = s.Action == StepAction.Acquire;
                int slot;
                if (acquire)
                {
                    slot = FreeBufferSlot(onboard);
                    if (slot <= 0) { failReason = "BufferFull"; MrmpDb.SetStepState(s.Id, StepState.Failed, failReason); break; }
                }
                else
                {
                    if (!onboard.TryGetValue(s.CarrierId, out slot)) { failReason = "CarrierNotOnboard:" + s.CarrierId; MrmpDb.SetStepState(s.Id, StepState.Failed, failReason); break; }
                    MissionEvent(m, MrmpEvent.CarrierUninstalled, MrmpEvent.RobotBuffer, s.CarrierId, "Carrier uninstalled from robot buffer", s, prm);
                }

                if (!HandleTransfer(s, st, slot, acquire, out failReason)) { MrmpDb.SetStepState(s.Id, StepState.Failed, failReason); break; }

                if (acquire)
                {
                    onboard[s.CarrierId] = slot;
                    MissionEvent(m, MrmpEvent.CarrierAcquired, s.StationId, s.CarrierId, "Carrier acquired", s, prm);
                    MissionEvent(m, MrmpEvent.CarrierInstalled, MrmpEvent.RobotBuffer, s.CarrierId, "Carrier installed to robot buffer", s, prm);
                }
                else
                {
                    onboard.Remove(s.CarrierId);
                    MissionEvent(m, MrmpEvent.CarrierDeposited, s.StationId, s.CarrierId, "Carrier deposited", s, prm);
                }
                MrmpDb.SetStepState(s.Id, StepState.Done);
                lastStep = s;
            }

            if (failReason == null)
            {
                if (lastStation != null && lastStep != null)
                    MissionEvent(m, MrmpEvent.RobotDeparted, lastStation, null, "Robot departed", lastStep, null);
                MrmpDb.SetMissionState(m.MissionId, MissionState.Completed);
                MissionStatus(m.MissionId, MissionState.Completed, lastStation);
                Log.WriteSystemLog("Mission", $"Mission {m.MissionId} 完成");
            }
            else if (failReason == "Break")
            {
                MrmpDb.SetMissionState(m.MissionId, MissionState.Aborted, null, failReason);
                MissionStatus(m.MissionId, MissionState.Aborted, lastStation);
                Log.WriteSystemLog("Mission", $"Mission {m.MissionId} 中止");
            }
            else
            {
                MrmpDb.SetMissionState(m.MissionId, MissionState.Failed, null, failReason);
                MissionStatus(m.MissionId, MissionState.Failed, lastStation);
                SendAlarm(AlarmTable.CoreMissionFail);
                Log.WriteSystemLog("Mission", $"Mission {m.MissionId} 失敗：{failReason}");
            }
            CurrentMissionId = string.Empty;
            CurrentStepText = string.Empty;
        }

        private int FreeBufferSlot(Dictionary<string, int> onboard)
        {
            int max = MrmpMissionService.DefaultMaxCarrier();
            for (int i = 1; i <= max; i++)
                if (!onboard.ContainsValue(i)) return i;
            return 0;
        }

        private void MissionStatus(string missionId, MissionState state, string target)
        {
            try { MrmpDb.SetMissionState(missionId, state, target); } catch { }
            if (Mrmp == null) return;
            RunWithTimeout(() => Mrmp.ReportMissionStatusAsync(missionId, state, target), SendTimeoutMs, "MRMP 狀態回報");
        }

        private void MissionEvent(MrMission m, string eventType, string locationId, string carrierId, string message, MrStep step, JToken prm)
        {
            if (Mrmp == null) return;
            string actionId = step != null ? step.MrmpActionId : null;
            RunWithTimeout(() => Mrmp.ReportEventAsync(m.MissionId, eventType, locationId, carrierId, message, actionId, prm, locationId), SendTimeoutMs, "MRMP 事件回報");
        }

        /// <summary>以 AGVMap A* 規劃並派送至站點，等待到站</summary>
        private bool MoveToStation(MrStation st, out string reason)
        {
            reason = null;
            var pt = MR_PathFinder.FindStationByName(string.IsNullOrEmpty(st.MapName) ? st.StationId : st.MapName);
            if (pt == null) { reason = "MapStationNotFound:" + st.StationId; return false; }

            if (Mobile_Robot.IsDocked && !RunWithTimeout(() => Mobile_Robot.UndockAsync(), UndockWaitMs, "Undock")) { reason = "UndockFail"; return false; }

            var pose = Mobile_Robot.LastState?.agvPosition;
            if (pose == null) { reason = "NoMrState"; return false; }
            MR_PathFinder.WorldToMap(pose.x, pose.y, out double sx, out double sy);
            var start = new RoutePoint { X = sx, Y = sy, IsCurrentPosition = true };
            var target = new RoutePoint { X = pt.X, Y = pt.Y, StationId = pt.ID.ToString() };
            var route = MR_PathFinder.PlanFreeRoute(new List<RoutePoint> { start, target }, diagnoseOnFail: false);
            if (route == null || !route.Success) { reason = "PlanFail:" + st.StationId; return false; }
            route.FinalMove = VdaFinalMoveType.TranslateKeepingYaw;
            route.EndName = pt.Name ?? pt.ID.ToString();
            route.StartName = route.StartName ?? "MR";

            _arrived.Reset();
            MR_PathFinder.ShowDispatchedRoute(route);
            if (!RunWithTimeout(() => Mobile_Robot.DispatchRouteAsync(route), SendTimeoutMs, "送出 Order")) { reason = "MqttSendFail"; return false; }
            if (!WaitArrival(TimeSpan.FromSeconds(MrmpInt("ArriveTimeoutSec", 600))))
            {
                reason = BreakFlag ? "Break"
                       : Mobile_Robot.DockState == VdaDockState.Failed ? "DockFail:" + Mobile_Robot.DockFailReason
                       : Mobile_Robot.TranslateFailed ? "TranslateFail:" + Mobile_Robot.TranslateFailReason
                       : "ArriveTimeout";
                return false;
            }
            return true;
        }

        /// <summary>E84 交握 → UR 取放 → E84 完成</summary>
        private bool HandleTransfer(MrStep s, MrStation st, int bufferSlot, bool acquire, out string reason)
        {
            reason = null;
            bool e84 = MrmpInt("E84Enable", 1) == 1 && st.E84Index >= 0;
            bool ur = MrmpInt("UrEnable", 1) == 1;

            if (e84)
            {
                MrmpDb.SetStepState(s.Id, StepState.E84);
                bool ready = RunWithTimeout(() => acquire ? Mobile_Robot.E84UnloadStartAsync(st.E84StationNo) : Mobile_Robot.E84LoadStartAsync(st.E84StationNo),
                    MrmpInt("E84TimeoutSec", 120) * 1000, "E84 交握");
                if (!ready) { reason = "E84Fail"; return false; }
                if (!RunWithTimeout(() => Mobile_Robot.E84TransferStartAsync(), SendTimeoutMs, "E84 TransferStart")) { reason = "E84TransferStartFail"; return false; }
            }

            MrmpDb.SetStepState(s.Id, StepState.Handling);
            if (ur)
            {
                if (!(Mobile_Robot.UR?.IsReady ?? false)) { reason = "UrNotReady"; return false; }
                string urReason;
                // Transfer: target "Tool" = Tool→MR buffer (取), "MR" = MR buffer→Tool (放)
                bool ok = UrRunAndWait(UR_Robot.URCommand.Transfer, acquire ? "Tool" : "MR", bufferSlot, MrmpInt("UrTimeoutSec", 120) * 1000, out urReason);
                if (!ok) { reason = urReason ?? "UrFail"; return false; }
            }

            if (e84)
            {
                if (!RunWithTimeout(() => Mobile_Robot.E84TransferFinishAsync(), SendTimeoutMs, "E84 TransferFinish")) { reason = "E84TransferFinishFail"; return false; }
            }
            return true;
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
            var p = Mobile_Robot.LastState?.agvPosition;
            if (p == null || route.PathCoordinates.Count == 0) return double.NaN;
            MR_PathFinder.WorldToMap(p.x, p.y, out double mx, out double my);
            var end = route.PathCoordinates[route.PathCoordinates.Count - 1];
            double dx = mx - end.X, dy = my - end.Y;
            return Math.Sqrt(dx * dx + dy * dy) * MR_PathFinder.MetersPerPixel;
        }

        /// <summary>到站後 MR 朝向與終點指定朝向的差 (deg)；未指定終點朝向回傳 NaN</summary>
        private double CalcYawError(MapRouteData route)
        {
            var p = Mobile_Robot.LastState?.agvPosition;
            if (p == null || !route.EndTheta.HasValue) return double.NaN;
            double target = -route.EndTheta.Value;
            double d = p.theta - target;
            while (d > Math.PI) d -= 2 * Math.PI;
            while (d < -Math.PI) d += 2 * Math.PI;
            return Math.Abs(d) * 180.0 / Math.PI;
        }
        private void BG_AutoRun_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            Log.WriteSystemLog("System", "AutoRun Control close");
            RefreshSystem();
        }

        private void BG_CycleRun_DoWork(object sender, DoWorkEventArgs e)
        {
            BreakFlag = false;
            e.Result = false;
            var cfg = LoadCycleConfig();
            var arriveTimeout = TimeSpan.FromSeconds(cfg.ArriveTimeoutSec);
            int urTimeoutMs = cfg.UrTimeoutSec * 1000;
            int stepNo = e.Argument is int n && n >= 1 && n <= 5 ? n : 0;
            string step = "Init";
            Log.WriteSystemLog("CycleTest", stepNo == 0
                ? "CycleRun 測試開始：WP_6 → 窄巷 Get/Put → 退回 WP_6 → 隨機站點"
                : $"CycleRun 單步測試開始：Step {stepNo}");

            try
            {
                // 0. 前置檢查
                if (!MR_PathFinder.IsMapLoaded) throw new Exception("地圖尚未載入");
                //if (Mobile_Robot.LastState?.agvPosition == null) throw new Exception("尚未收到 MR state");
                //if (cfg.UrEnable && !(Mobile_Robot.UR?.IsReady ?? false)) throw new Exception("UR 未就緒 (未連線 / 非 Remote / Busy)");
                if ((stepNo == 0 || stepNo == 1 || stepNo == 5) && Mobile_Robot.IsDocked)
                {
                    step = "Undock";
                    if (!RunWithTimeout(() => Mobile_Robot.UndockAsync(), UndockWaitMs, "Undock")) throw new Exception("Undock 失敗");
                }

                if (stepNo == 0 || stepNo == 1) { step = "EnterAisle"; CycleStep_EnterAisle(arriveTimeout); }
                if (stepNo == 0 || stepNo == 2) { step = "UrGet"; CycleStep_UrRun(UR_Robot.URCommand.Get, true, cfg, urTimeoutMs, stepNo == 2); }
                if (stepNo == 0 || stepNo == 3) { step = "UrPut"; CycleStep_UrRun(UR_Robot.URCommand.Put, false, cfg, urTimeoutMs, stepNo == 3); }
                if (stepNo == 0 || stepNo == 4) { step = "ExitAisle"; CycleStep_ExitAisle(arriveTimeout); }
                if (stepNo == 0 || stepNo == 5) { step = "RandomStation"; CycleStep_RandomStation(cfg, arriveTimeout); }

                Log.WriteSystemLog("CycleTest", stepNo == 0 ? "CycleRun 測試完成" : $"CycleRun 單步 Step {stepNo} 完成");
                e.Result = true;
            }
            catch (Exception ex)
            {
                string msg = BreakFlag ? "使用者中斷" : ex.Message;
                Log.WriteSystemLog("CycleTest", $"CycleRun 測試失敗 ({step})：{msg}");
                if (!BreakFlag) SendAlarm(AlarmTable.CoreCycleRunFail);
            }
        }

        // 1. 原點 → WP_6，translateKeepingYaw 進窄巷
        private void CycleStep_EnterAisle(TimeSpan arriveTimeout)
        {
            Log.WriteSystemLog("CycleTest", "1. 前往 WP_6 並進入窄巷");
            _arrived.Reset();
            if (!RunWithTimeout(() => Mobile_Robot.SendEnterAisleOrderAsync(), SendTimeoutMs, "送出進巷 Order")) throw new Exception("Order 送出失敗");
            if (!WaitArrival(arriveTimeout)) throw new Exception(CycleMoveFailReason());
        }

        // 2. Robot Get / 3. Robot Put (force = true 時忽略 UrEnable)
        private void CycleStep_UrRun(UR_Robot.URCommand cmd, bool toMr, CycleConfig cfg, int urTimeoutMs, bool force)
        {
            if (!force && !cfg.UrEnable) return;
            Log.WriteSystemLog("CycleTest", cmd == UR_Robot.URCommand.Get ? "2. Robot Get (Tool->MR)" : "3. Robot Put (MR->Tool)");
            if (!UrRunAndWait(UR_Robot.URCommand.Transfer, toMr ? "Tool" : "MR", cfg.UrSlot, urTimeoutMs, out string r)) throw new Exception(r ?? "UrFail");
        }

        // 4. 窄巷退回 WP_6
        private void CycleStep_ExitAisle(TimeSpan arriveTimeout)
        {
            Log.WriteSystemLog("CycleTest", "4. 退出窄巷回 WP_6");
            _arrived.Reset();
            if (!RunWithTimeout(() => Mobile_Robot.SendExitAisleOrderAsync(), SendTimeoutMs, "送出出巷 Order")) throw new Exception("Order 送出失敗");
            if (!WaitArrival(arriveTimeout)) throw new Exception(CycleMoveFailReason());
        }

        // 5. WP_6 → 隨機站點
        private void CycleStep_RandomStation(CycleConfig cfg, TimeSpan arriveTimeout)
        {
            int rackIndex = 0;
            var route = PlanCycleRoute(false, ref rackIndex, cfg.MinDistanceM, null, out MapPoint _, out double dist, out string planReason);
            if (route == null) throw new Exception("路徑規劃失敗：" + planReason);
            Log.WriteSystemLog("CycleTest", $"5. 前往隨機站點 {route.EndName}，距離 {dist:F2} m");
            _arrived.Reset();
            MR_PathFinder.ShowDispatchedRoute(route);
            if (!RunWithTimeout(() => Mobile_Robot.DispatchRouteAsync(route), SendTimeoutMs, "送出 Order")) throw new Exception("Order 送出失敗");
            if (!WaitArrival(arriveTimeout)) throw new Exception(CycleMoveFailReason());
        }

        public bool RunCycleStep(int step)
        {
            if (step < 1 || step > 5) return false;
            if (Busy)
            {
                Log.WriteSystemLog("CycleTest", $"Step {step} 觸發失敗：流程執行中");
                return false;
            }
            BG_CycleRun.RunWorkerAsync(step);
            return true;
        }

        private string CycleMoveFailReason()
        {
            if (BreakFlag) return "Break";
            if (Mobile_Robot.TranslateFailed) return "TranslateFail:" + Mobile_Robot.TranslateFailReason;
            if (Mobile_Robot.DockState == VdaDockState.Failed) return "DockFail:" + Mobile_Robot.DockFailReason;
            return "ArriveTimeout";
        }
        private void BG_CycleRun_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!(e.Result is bool ok && ok))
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
            try
            {
                DGV_FoupList.DataSource = MySQL.Read2DArray_Data("*", "pool_foupinfo", "1");
                DGV_FoupList.ReadOnly = true;
                DGV_FoupList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("Core", $"RefreshFoupList failed: {ex.Message}");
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
        private void BT_RefreshFoupList_Click(object sender, EventArgs e)
        {
            RefreshFoupList();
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
            bool ok = false;
            string failReason = null;
            UR_Robot ur = Mobile_Robot.UR;
            using (var done = new ManualResetEvent(false))
            {
                Action<UR_Robot.URCommand, bool, string> handler = (c, s, r) =>
                {
                    if (c != cmd) return;
                    ok = s;
                    failReason = r;
                    try { done.Set(); } catch (ObjectDisposedException) { }
                };
                ur.CommandCompleted += handler;
                try
                {
                    bool sent = false;
                    if (ur.InvokeRequired)
                        ur.Invoke(new MethodInvoker(delegate () { sent = ur.SendCommand(cmd, target, slot); }));
                    else
                        sent = ur.SendCommand(cmd, target, slot);
                    if (!sent) { reason = "UrSendFail"; return false; }
                    var sw = Stopwatch.StartNew();
                    while (!done.WaitOne(100))
                    {
                        if (BreakFlag) { reason = "Break"; return false; }
                        if (sw.ElapsedMilliseconds > timeoutMs) { reason = "UrEndTimeout"; return false; }
                    }
                    reason = failReason;
                    return ok;
                }
                finally
                {
                    ur.CommandCompleted -= handler;
                }
            }
        }

        private const int SendTimeoutMs = 10000;

        /// <summary>以有限時間同步等待非同步作業；在 ThreadPool 執行避免同步內容死鎖，逾時視為失敗</summary>
        private bool RunWithTimeout(Func<Task<bool>> func, int timeoutMs, string what)
        {
            var task = Task.Run(func);
            try
            {
                if (task.Wait(timeoutMs)) return task.Result;
                Log.WriteSystemLog(ModuleName, $"{what} 逾時 ({timeoutMs} ms)");
            }
            catch (AggregateException ex)
            {
                Log.WriteSystemLog(ModuleName, $"{what} 例外: {ex.InnerException?.Message ?? ex.Message}");
            }
            return false;
        }

        private int UndockWaitMs => Mobile_Robot.UndockTimeoutMs + SendTimeoutMs;

        private bool WaitArrival(TimeSpan timeout)
        {
            var sw = Stopwatch.StartNew();
            while (!BreakFlag && sw.Elapsed < timeout)
            {
                if (_arrived.WaitOne(50)) return !BreakFlag;
                if (Mobile_Robot.DockState == VdaDockState.Failed || Mobile_Robot.TranslateFailed) return false;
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
            public void Add(CycleRecord r)
            {
                Total++;
                if (r.Result != "OK") return;
                Ok++;
                MoveSum += r.MoveSec; MoveMax = Math.Max(MoveMax, r.MoveSec);
                if (r.TargetType == "Rack") Rack++;
                if (r.UrAction != null) { Ur++; UrSum += r.UrSec; UrMax = Math.Max(UrMax, r.UrSec); }
            }
            public string Summary()
            {
                return $"總數 {Total}，成功 {Ok}，Rack {Rack}，UR 取放 {Ur}，" +
                       $"移動平均 {(Ok > 0 ? MoveSum / Ok : 0):F1} s / 最大 {MoveMax:F1} s，" +
                       $"UR 平均 {(Ur > 0 ? UrSum / Ur : 0):F1} s / 最大 {UrMax:F1} s";
            }
        }

        private readonly object _csvLock = new object();
        private void WriteCycleCsv(CycleRecord r)
        {
            try
            {
                string dir = string.IsNullOrEmpty(LogPath) ? "C:\\AML" : LogPath;
                System.IO.Directory.CreateDirectory(dir);
                string file = System.IO.Path.Combine(dir, $"Cycle_{DateTime.Now:yyyyMMdd}.csv");
                string Esc(string s) => s == null ? "" : "\"" + s.Replace("\"", "\"\"") + "\"";
                lock (_csvLock)
                {
                    bool header = !System.IO.File.Exists(file);
                    using (var w = new System.IO.StreamWriter(file, true, Encoding.UTF8))
                    {
                        if (header)
                            w.WriteLine("Time,Cycle,TargetType,Target,DistanceM,PlanSec,MoveSec,UndockSec,UrAction,UrSec,Result,Reason,PosErrM,FinalMove,YawErrDeg");
                        w.WriteLine(string.Join(",",
                            r.Time.ToString("yyyy-MM-dd HH:mm:ss"), r.Cycle, r.TargetType, Esc(r.Target),
                            r.DistanceM.ToString("F2"), r.PlanSec.ToString("F2"), r.MoveSec.ToString("F1"), r.UndockSec.ToString("F1"),
                            r.UrAction ?? "", r.UrSec.ToString("F1"), r.Result, Esc(r.Reason),
                            double.IsNaN(r.PosErrM) ? "" : r.PosErrM.ToString("F3"),
                            r.FinalMove ?? "",
                            double.IsNaN(r.YawErrDeg) ? "" : r.YawErrDeg.ToString("F2")));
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
            const string n = "Setting/Cycle/";
            var c = new CycleConfig();
            if (int.TryParse(XML.Read("Setting", n + "Count", "-1"), out int i)) c.Count = i;
            if (double.TryParse(XML.Read("Setting", n + "MinDistanceM", "5"), out double d)) c.MinDistanceM = d;
            if (int.TryParse(XML.Read("Setting", n + "ArriveTimeoutSec", "600"), out i)) c.ArriveTimeoutSec = i;
            if (bool.TryParse(XML.Read("Setting", n + "UrEnable", "true"), out bool b)) c.UrEnable = b;
            if (int.TryParse(XML.Read("Setting", n + "UrSlot", "1"), out i)) c.UrSlot = i;
            if (int.TryParse(XML.Read("Setting", n + "UrTimeoutSec", "120"), out i)) c.UrTimeoutSec = i;
            if (int.TryParse(XML.Read("Setting", n + "RetryCount", "1"), out i)) c.RetryCount = Math.Max(0, i);
            return c;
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
            if (toRack && fixedRack == null && racks.All(r => _unreachableRacks.Contains(r.ID.ToString())))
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
                    if (!MR_PathFinder.TryGetRandomFreePoint(_rnd, out PointF p)) continue;
                    target = new RoutePoint { X = p.X, Y = p.Y };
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
            Log.WriteSystemLog($"[Core] 收到任務進度: ID={report.MissionId}, Code={report.MissionStatusCode}, Target={report.CurrentTarget}");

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
}