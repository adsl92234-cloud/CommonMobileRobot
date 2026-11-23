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
    }

    /// <summary>mr_station：站點對應表 (MRMP station_id → AGVMap / E84 / UR)</summary>
    public class MrStation
    {
        public string StationId;
        public string Name;
        public string Type = "Station";     // Station / Tool
        public string MapName;              // AGVMap 站點名稱
        public int E84Index = -1;           // E84_Cantops index (-1 = 不使用 E84)
        public int E84StationNo = 1;        // E84 SetStation 使用的站號
        public string UrTarget = "Tool";    // UrRunAndWait target (Tool / MR)
        public int UrSlot = 1;              // UR 站內 slot / 點位編號
    }

    public class MrStep
    {
        public long Id;
        public string MissionId;
        public int Seq;
        public string StationId;
        public StepAction Action;
        public string CarrierId;
        public string MrmpActionId;         // 事件 details.action_id (STATION_ACQUIRE / STATION_DEPOSIT / TRANSFER_SWAP)
        public string ActionParamJson;      // 事件 details.action_param (原始 parameters JSON)
        public StepState State = StepState.Wait;
        public string Error;
    }

    public class MrMission
    {
        public string MissionId;
        public string JobId;
        public string CommandType;
        public MissionState State = MissionState.Pending;
        public string CurrentTarget = string.Empty;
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
