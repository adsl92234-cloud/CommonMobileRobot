using System;
using System.Collections.Generic;

namespace MobileRobot
{
    // VDA 5050 狀態回報結構
    public class VdaStateMessage
    {
        public int headerId { get; set; }
        public string timestamp { get; set; }
        public string version { get; set; } = "2.0.0";
        public string manufacturer { get; set; }
        public string serialNumber { get; set; }
        public string orderId { get; set; } = "";
        public int orderUpdateId { get; set; }
        public string zoneSetId { get; set; } = "";
        public bool newBaseRequest { get; set; }
        public string lastNodeId { get; set; } = "";
        public int lastNodeSequenceId { get; set; }
        public bool driving { get; set; }
        public bool paused { get; set; }
        public string operatingMode { get; set; } = "AUTOMATIC";
        public double distanceSinceLastNode { get; set; }
        public List<VdaNodeState> nodeStates { get; set; } = new List<VdaNodeState>();
        public List<VdaEdgeState> edgeStates { get; set; } = new List<VdaEdgeState>();
        public List<VdaActionState> actionStates { get; set; } = new List<VdaActionState>();
        public List<VdaError> errors { get; set; } = new List<VdaError>();
        public SafetyState safetyState { get; set; }
        public AgvPosition agvPosition { get; set; }
        public VdaVelocity velocity { get; set; }
        public BatteryState batteryState { get; set; }
    }

    public class VdaNodeState
    {
        public string nodeId { get; set; }
        public int sequenceId { get; set; }
        public bool released { get; set; }
        public VdaNodePosition nodePosition { get; set; }
    }

    public class VdaEdgeState
    {
        public string edgeId { get; set; }
        public int sequenceId { get; set; }
        public bool released { get; set; }
    }

    public class VdaActionState
    {
        public string actionId { get; set; }
        public string actionType { get; set; }
        /// <summary>WAITING / INITIALIZING / RUNNING / PAUSED / FINISHED / FAILED</summary>
        public string actionStatus { get; set; }
        public string resultDescription { get; set; }
    }

    public class VdaError
    {
        public string errorType { get; set; }
        /// <summary>WARNING / FATAL</summary>
        public string errorLevel { get; set; }
        public string errorDescription { get; set; }
    }

    public class VdaVelocity
    {
        public double vx { get; set; }
        public double vy { get; set; }
        public double omega { get; set; }
    }

    // 模擬用 Lidar 回報 (自訂 topic: uagv/v2/{manufacturer}/{serialNumber}/lidar，欄位沿用 VDA header 風格)
    public class VdaLidarMessage
    {
        public int headerId { get; set; }
        public string timestamp { get; set; }
        public string version { get; set; } = "2.0.0";
        public string manufacturer { get; set; }
        public string serialNumber { get; set; }
        public string mapId { get; set; }
        /// <summary>量測當下 MR 估測位姿 (m, m, rad)</summary>
        public AgvPosition sensorPose { get; set; }
        public double angleMin { get; set; }
        public double angleMax { get; set; }
        public double angleIncrement { get; set; }
        public double rangeMin { get; set; }
        public double rangeMax { get; set; }
        /// <summary>單位 m，解析度 0.1 mm；超出量測距離為 rangeMax</summary>
        public List<double> ranges { get; set; } = new List<double>();
    }

    public class SafetyState
    {
        public string eStop { get; set; }
        public bool fieldViolation { get; set; }
    }

    public class AgvPosition
    {
        public double x { get; set; }
        public double y { get; set; }
        public double theta { get; set; }
        public string mapId { get; set; }
        public bool positionInitialized { get; set; } = true;
        public double localizationScore { get; set; } = 1.0;
        public double deviationRange { get; set; }
        public string mapDescription { get; set; }
    }

    public class BatteryState
    {
        public double batteryCharge { get; set; }
        public double batteryVoltage { get; set; }
        public int batteryHealth { get; set; }
        public bool charging { get; set; }
        public double reach { get; set; }
        public double current { get; set; }
    }

    // VDA 5050 connection topic
    public class VdaConnectionMessage
    {
        public int headerId { get; set; }
        public string timestamp { get; set; }
        public string version { get; set; }
        public string manufacturer { get; set; }
        public string serialNumber { get; set; }
        /// <summary>ONLINE / OFFLINE / CONNECTIONBROKEN</summary>
        public string connectionState { get; set; }
    }

    // VDA 5050 visualization topic
    public class VdaVisualizationMessage
    {
        public int headerId { get; set; }
        public string timestamp { get; set; }
        public string version { get; set; }
        public string manufacturer { get; set; }
        public string serialNumber { get; set; }
        public AgvPosition agvPosition { get; set; }
        public VdaVelocity velocity { get; set; }
    }

    // VDA 5050 派車指令結構
    public class VdaOrderMessage
    {
        public int headerId { get; set; }
        public string timestamp { get; set; }
        public string version { get; set; } = "2.0.0";
        public string manufacturer { get; set; }
        public string serialNumber { get; set; }
        public string orderId { get; set; }
        public int orderUpdateId { get; set; }
        public List<VdaNode> nodes { get; set; } = new List<VdaNode>();
        public List<VdaEdge> edges { get; set; } = new List<VdaEdge>();
    }

    public class VdaNode
    {
        public string nodeId { get; set; }
        public int sequenceId { get; set; }
        public bool released { get; set; }
        public List<VdaAction> actions { get; set; } = new List<VdaAction>();
        public VdaNodePosition nodePosition { get; set; }
    }

    public class VdaEdge
    {
        public string edgeId { get; set; }
        public int sequenceId { get; set; }
        public bool released { get; set; }
        public string startNodeId { get; set; }
        public string endNodeId { get; set; }

        // 車頭朝向 (弧度)；GLOBAL 時為地圖座標，倒車時與行進方向相反。未指定時不輸出。
        [Newtonsoft.Json.JsonProperty(NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        //public double? orientation { get; set; }
        //[Newtonsoft.Json.JsonProperty(NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        //public string orientationType { get; set; }
        public List<VdaAction> actions { get; set; } = new List<VdaAction>();
    }
    // ==========================================
    // VDA 5050 即時動作指令 (InstantActions)
    // ==========================================
    public class VdaInstantActionsMessage
    {
        public int headerId { get; set; }
        public string timestamp { get; set; }
        public string version { get; set; } = "2.0.0";
        public string manufacturer { get; set; }
        public string serialNumber { get; set; }
        public List<VdaAction> actions { get; set; } = new List<VdaAction>();
    }

    // VDA 5050 標準動作結構 (Node 抵達動作與 InstantAction 共用)
    public class VdaAction
    {
        public string actionId { get; set; }
        public string actionType { get; set; }
        public string actionDescription { get; set; } = "";

        // VDA 5050 阻擋類型：NONE (不阻擋), SOFT (軟阻擋), HARD (硬阻擋)
        public string blockingType { get; set; } = "HARD";

        public List<VdaActionParameter> actionParameters { get; set; } = new List<VdaActionParameter>();
    }

    // 動作夾帶的參數 (CMC: key / value 皆為字串，例如 "true")
    public class VdaActionParameter
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    // Dock 狀態ㄈ
    public enum VdaDockState { None, Running, Docked, Failed }

    // Order 終點最後一動
    public enum VdaFinalMoveType { None, Dock, TranslateKeepingYaw }

    // VDA 5050 / CMC 支援的 actionType (區分大小寫)
    public static class VdaActionTypes
    {
        public const string DockRobot = "dock_robot";
        public const string UndockRobot = "undock_robot";
        public static string TranslateKeepingYaw = "translateKeepingYaw";
        public const string CancelOrder = "cancelOrder";
        public const string StartPause = "startPause";
        public const string StopPause = "stopPause";
        public const string FactsheetRequest = "factsheetRequest";
    }

    // 建立常用 VdaAction，actionId 保證唯一
    public static class VdaActionFactory
    {
        private static int _seq;

        public static string NewActionId(string prefix)
        {
            return $"{prefix}-{DateTime.Now:yyyyMMddHHmmssfff}-{System.Threading.Interlocked.Increment(ref _seq)}";
        }

        /// <summary>節點對接 (order node action, HARD)，dockId 為地圖 station_info.id</summary>
        public static VdaAction DockById(string dockId)
        {
            return new VdaAction
            {
                actionId = NewActionId("nd-dock"),
                actionType = VdaActionTypes.DockRobot,
                blockingType = "HARD",
                actionParameters = new List<VdaActionParameter>
                {
                    new VdaActionParameter { key = "use_dock_id", value = "true" },
                    new VdaActionParameter { key = "dock_id", value = dockId }
                }
            };
        }

        /// <summary>離站 (instantAction, NONE)，dockType 為地圖 station_info.type</summary>
        public static VdaAction Undock(string dockType)
        {
            var action = new VdaAction
            {
                actionId = NewActionId("ia-undock"),
                actionType = VdaActionTypes.UndockRobot,
                blockingType = "NONE"
            };
            if (!string.IsNullOrEmpty(dockType))
                action.actionParameters.Add(new VdaActionParameter { key = "dock_type", value = dockType });
            return action;
        }

        /// <summary>終點保持朝向平移 (order node action, HARD)，theta 為 VDA 世界座標弧度</summary>
        public static VdaAction TranslateKeepingYaw(double? theta)
        {
            var action = new VdaAction
            {
                actionId = NewActionId("nd-tky"),
                actionType = VdaActionTypes.TranslateKeepingYaw,
                blockingType = "HARD"
            };
            if (theta.HasValue)
                action.actionParameters.Add(new VdaActionParameter { key = "theta", value = Math.Round(theta.Value, 3).ToString(System.Globalization.CultureInfo.InvariantCulture) });
            return action;
        }

        /// <summary>保持朝向平移至指定世界座標 (order node action, HARD)，參數格式同 Reference payload</summary>
        public static VdaAction TranslateKeepingYaw(double targetX, double targetY, string headYawMode, double headYawDeg, string mapId, bool ignoreCollision = true)
        {
            var ic = System.Globalization.CultureInfo.InvariantCulture;
            return new VdaAction
            {
                actionId = NewActionId("nd-tky"),
                actionType = VdaActionTypes.TranslateKeepingYaw,
                blockingType = "HARD",
                actionParameters = new List<VdaActionParameter>
                {
                    new VdaActionParameter { key = "target_x", value = Math.Round(targetX, 3).ToString(ic) },
                    new VdaActionParameter { key = "target_y", value = Math.Round(targetY, 3).ToString(ic) },
                    new VdaActionParameter { key = "position_frame", value = "global" },
                    new VdaActionParameter { key = "head_yaw_mode", value = headYawMode },
                    new VdaActionParameter { key = "head_yaw_deg", value = headYawDeg.ToString(ic) },
                    new VdaActionParameter { key = "map_id", value = mapId },
                    new VdaActionParameter { key = "ignore_collision_detection", value = ignoreCollision ? "true" : "false" }
                }
            };
        }

        public static VdaAction CancelOrder()
        {
            return new VdaAction
            {
                actionId = NewActionId("ia-cancel"),
                actionType = VdaActionTypes.CancelOrder,
                blockingType = "NONE"
            };
        }
    }
    public class VdaNodePosition
    {
        private double _x, _y, _theta;

        public double x { get { return _x; } set { _x = Round3(value); } }
        public double y { get { return _y; } set { _y = Round3(value); } }
        public double theta { get { return _theta; } set { _theta = Round3(value); } }
        public string mapId { get; set; }

        private static double Round3(double value)
        {
            return Math.Round(value, 3, MidpointRounding.AwayFromZero);
        }

        // CMC: 只區分 0 / 非 0；非 0 且無動作的中間點併入同一導航段。null 時不輸出
        [Newtonsoft.Json.JsonProperty(NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        public double? allowedDeviationXY { get; set; }

        // CMC: 0 表示必須在此節點對準指定 theta，可用於單一節點原地旋轉。
        [Newtonsoft.Json.JsonProperty(NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        public double? allowedDeviationTheta { get; set; }
    }
}