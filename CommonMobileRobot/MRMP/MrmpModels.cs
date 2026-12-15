using System;
using System.Collections.Generic;

namespace AML
{
    /// <summary>Mission 狀態 (對應 MRMP mission_status_code)</summary>
    public enum MissionState { Pending = 1, Started = 2, Executing = 3, Paused = 4, Completed = 5, Failed = 6, Aborted = 7 }

    /// <summary>Step 狀態</summary>
    public enum StepState { Wait, Moving, Arrived, E84, Handling, Done, Failed, Skipped }

    /// <summary>站點動作</summary>
    public enum StepAction { Acquire, Deposit }

    public static class MrmpAction
    {
        public const string StationAcquire = "STATION_ACQUIRE";
        public const string StationDeposit = "STATION_DEPOSIT";
        public const string TransferSwap = "TRANSFER_SWAP";
        public const string CommandMissionByPlan = "MissionByPlan";
    }

    /// <summary>MRMP 事件類型 (mission/event)</summary>
    public static class MrmpEvent
    {
        public const string RobotArrived = "ROBOT_ARRIVED";
        public const string RobotDeparted = "ROBOT_DEPARTED";
        public const string CarrierAcquired = "CARRIER_ACQUIRED";
        public const string CarrierInstalled = "CARRIER_INSTALLED";
        public const string CarrierUninstalled = "CARRIER_UNINSTALLED";
        public const string CarrierDeposited = "CARRIER_DEPOSITED";
        public const string RobotBuffer = "robot_buffer";

        /// <summary>車上 Buffer 槽位的 location_id，例如 robot_buffer_1</summary>
        public static string RobotBufferSlot(int slot) { return RobotBuffer + "_" + slot; }
    }

    /// <summary>mr_station.type：只收 WORK_STATION / CHARGE_STATION (INTERACTION_POINT、PASSNODE 由地圖提供)</summary>
    public static class MrStationType
    {
        public const string WorkStation = "WORK_STATION";
        public const string ChargeStation = "CHARGE_STATION";
        public static readonly string[] All = { WorkStation, ChargeStation };

        /// <summary>地圖 station_info.type → mr_station.type，非 WORK/CHARGE 類型回傳 null</summary>
        public static string FromMapType(string mapType)
        {
            string t = (mapType ?? "").Trim().ToUpperInvariant();
            if (t == WorkStation) return WorkStation;
            if (t == ChargeStation) return ChargeStation;
            return null;
        }

        /// <summary>舊值 (Station / Charger) 轉為標準值，無法辨識時回傳原值</summary>
        public static string Normalize(string type)
        {
            string t = (type ?? "").Trim();
            string fromMap = FromMapType(t);
            if (fromMap != null) return fromMap;
            if (t == "" || t.Equals("Station", StringComparison.OrdinalIgnoreCase) || t.Equals("Tool", StringComparison.OrdinalIgnoreCase)) return WorkStation;
            if (t.Equals("Charger", StringComparison.OrdinalIgnoreCase) || t.Equals("Charge", StringComparison.OrdinalIgnoreCase)) return ChargeStation;
            return t;
        }
    }

    /// <summary>mr_station：站點對應表 (MRMP station_id → AGVMap / E84 / UR)</summary>
    public class MrStation
    {
        public string StationId;                            // 地圖站點 ID (= MRMP station_id)
        public string Name;                                 // 自訂名稱
        public string Type = MrStationType.WorkStation;     // WORK_STATION / CHARGE_STATION
        public string MapName;                              // 地圖站點名稱 (AGVMap 尋點用)
        public string E84Id1;                               // E84 #1 的 E84RS232Config.ID (空白 = 沿用 Setting 目前值；CHARGE_STATION 不使用)
        public int? E84Ch1;                                 // E84 #1 的 E84RS232Config.CH (同上)
        public string E84Id2;                               // E84 #2 的 E84RS232Config.ID
        public int? E84Ch2;                                 // E84 #2 的 E84RS232Config.CH
        public bool E84Enable = true;                       // 站點是否需要 E84 交握 (兩顆同進同出)；CHARGE_STATION 固定 false
        public string UrStage;                              // UR_Robot.RobotStageType (WORK_STATION 必填；CHARGE_STATION 不使用)
        public bool Enable = true;                          // false = 停用，不接受任務 / 不作為充電站
        public DateTime? UpdateTime;                        // DB 自動維護，寫入時忽略

        /// <summary>WORK_STATION 且 e84_enable=1 才執行 E84 交握 (UR 取放不受影響)</summary>
        public bool UseE84 { get { return IsWorkStation && E84Enable; } }

        /// <summary>第 unit 顆 E84 (0 起算) 的 RS232 ID，空白代表沿用 Setting</summary>
        public string GetE84Id(int unit) { return unit == 0 ? E84Id1 : E84Id2; }
        public int? GetE84Ch(int unit) { return unit == 0 ? E84Ch1 : E84Ch2; }
        public bool IsWorkStation { get { return Type == MrStationType.WorkStation; } }
        public bool IsChargeStation { get { return Type == MrStationType.ChargeStation; } }
    }

    public class MrStep
    {
        public string MissionId;
        public int Seq;
        public string StationId;
        public string SourceStation;
        public string TargetStation;
        public DateTime? CreateTime;
        public DateTime? StartTime;
        public DateTime? EndTime;
        public StepAction Action;
        public string CarrierId;
        public string MrmpActionId;         // 事件 details.action_id (STATION_ACQUIRE / STATION_DEPOSIT)
        public string ActionParamJson;      // 事件 details.action_param (原始 parameters JSON)
        public int? SourceToolPort;         // Acquire 時站點端 port (TRANSFER_SWAP source_port / station plan port)
        public int? TargetToolPort;         // Deposit 時站點端 port (TRANSFER_SWAP dest_port / station plan port)
        public int? BufferSlot;             // MR 車上 Buffer/port (由 MR 決定並回寫)
        public string FeederId;             // TRANSFER_SWAP / station plan 的 feeder_id (沒有則為空)
        public StepState State = StepState.Wait;
        public string Error;

        /// <summary>本步驟實際使用的站點端 port；未指定為 null (執行時用 1)</summary>
        public int? StationPort { get { return Action == StepAction.Acquire ? SourceToolPort : TargetToolPort; } }
    }

    public class MrMission
    {
        public string MissionId;
        public string JobId;
        public string CommandType;
        public MissionState State = MissionState.Pending;
        public int Priority;
        public string PlanJson;
        public string Error;
        public DateTime CreateTime = DateTime.Now;
        public List<MrStep> Steps = new List<MrStep>();
    }

    /// <summary>待送出 / 已送出的 MRMP 事件</summary>
    public class MrEventRecord
    {
        public long Id;
        public string MissionId;
        public string EventType;
        public string LocationId;
        public string CarrierId;
        public string DetailsJson;
        public DateTime Time = DateTime.Now;
        public bool Sent;
    }
}
