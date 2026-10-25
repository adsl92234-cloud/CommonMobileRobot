using System;
using System.Collections.Generic;
using System.Drawing;

namespace AGVMap
{
    // ==========================================
    //  站點類型常數
    // ==========================================

    public static class StationTypes
    {
        public const int Normal = 0;
        public const int Rack = 1;
        public const int Charging = 3;
        public const int Changing = 4;
        public const int Standby = 5;
        public const int Parking = 6;
        public const int Elevator = 100;

        /// <summary>
        /// 站點類型轉文字
        /// </summary>
        public static string GetName(int type)
        {
            switch (type)
            {
                case Normal: return "一般站點";
                case Rack: return "貨架";
                case Charging: return "充電站";
                case Changing: return "更換站";
                case Standby: return "待機區";
                case Parking: return "停車區";
                case Elevator: return "電梯";
                default: return $"未知({type})";
            }
        }
    }

    // ==========================================
    //  顯示選項
    // ==========================================

    public class DisplayOptions
    {
        public bool ShowLabels { get; set; } = true;
        public bool ShowPaths { get; set; } = true;
        public bool ShowPolygons { get; set; } = true;
        public bool ShowLegend { get; set; } = true;
        public bool ShowVirtualPoints { get; set; } = false;
    }

    // ==========================================
    //  地圖資料模型
    // ==========================================

    public class MapPoint
    {
        public int ID { get; set; }
        public int TagNumber { get; set; }
        public string Name { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public int StationType { get; set; }
        public bool Enable { get; set; } = true;
        public bool IsVirtualPoint { get; set; }
        public bool IsAutoDoor { get; set; }
        public Dictionary<int, double> Targets { get; set; } = new Dictionary<int, double>();

        public override string ToString()
        {
            return $"Tag:{TagNumber} ({Name})";
        }
    }

    public class MapPath
    {
        public int FromID { get; set; }
        public int ToID { get; set; }
    }

    public class Edge
    {
        public int TargetPointID { get; set; }
        public double Weight { get; set; }
    }

    public class MapPolygon
    {
        public string Name { get; set; }
        public List<PointF> Points { get; set; } = new List<PointF>();
    }

    // ==========================================
    //  地圖資訊（統計用）
    // ==========================================

    public class MapInfo
    {
        // 基本資訊
        public string MapName { get; set; }
        public string MapNote { get; set; }
        public string Format { get; set; }

        // 點位統計
        public int TotalPoints { get; set; }
        public int StationPoints { get; set; }
        public int VirtualPoints { get; set; }
        public int DisabledPoints { get; set; }

        // 路徑 & 區域
        public int PathCount { get; set; }
        public int PolygonCount { get; set; }

        // 各類站點數量
        public int NormalCount { get; set; }
        public int RackCount { get; set; }
        public int ChargingCount { get; set; }
        public int ChangingCount { get; set; }
        public int StandbyCount { get; set; }
        public int ParkingCount { get; set; }
        public int ElevatorCount { get; set; }
        public int AutoDoorCount { get; set; }
    }

    // ==========================================
    //  路徑規劃結果 - 內部用（PathFinder）
    // ==========================================

    public class RouteResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
        public List<int> FullPath { get; set; } = new List<int>();
        public List<MapPoint> FullPathPoints { get; set; } = new List<MapPoint>();
        public double TotalDistance { get; set; }
        public List<int> PathToWaypoint { get; set; }
        public double DistanceToWaypoint { get; set; }
        public List<int> PathFromWaypoint { get; set; }
        public double DistanceFromWaypoint { get; set; }
    }

    // ==========================================
    //  Core ↔ AGVMap 通訊模型
    // ==========================================

    /// <summary>
    /// Core → AGVMap：路徑規劃請求
    /// </summary>
    public class RouteRequest
    {
        public int StartTag { get; set; }
        public int EndTag { get; set; }
        public int WaypointTag { get; set; } = -1;

        public override string ToString()
        {
            if (WaypointTag > 0)
                return $"Route: Tag:{StartTag} → Tag:{WaypointTag} → Tag:{EndTag}";
            return $"Route: Tag:{StartTag} → Tag:{EndTag}";
        }
    }

    /// <summary>
    /// AGVMap → Core：路徑規劃結果（用 TagNumber）
    /// </summary>
    public class RouteResponse
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
        public List<int> RouteTagNumbers { get; set; } = new List<int>();
        public double TotalDistance { get; set; }
    }
}