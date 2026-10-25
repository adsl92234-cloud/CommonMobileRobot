using System;
using System.Collections.Generic;
using System.Linq;

namespace AGVMap
{
    public class PathFinder
    {
        private readonly MapDataManager _mapData;

        public PathFinder(MapDataManager mapData)
        {
            _mapData = mapData ?? throw new ArgumentNullException(nameof(mapData));
        }

        // ================================================================
        // 主要對外方法
        // ================================================================

        /// <summary>
        /// 規劃路徑（支援必經點）。
        /// waypointId 傳 -1 或負數表示無必經點。
        /// </summary>
        public RouteResult FindRoute(int startId, int waypointId, int endId)
        {
            var result = new RouteResult();

            // 驗證點位存在
            if (!_mapData.PointDict.ContainsKey(startId))
                return Fail(result, $"起始點 {startId} 不存在於地圖中");
            if (!_mapData.PointDict.ContainsKey(endId))
                return Fail(result, $"終點 {endId} 不存在於地圖中");

            if (waypointId >= 0)
            {
                if (!_mapData.PointDict.ContainsKey(waypointId))
                    return Fail(result, $"必經點 {waypointId} 不存在於地圖中");
                if (!_mapData.PointDict[waypointId].Enable)
                    return Fail(result, $"必經點 {waypointId} 已停用");

                // 起點 → 必經點
                var seg1 = Dijkstra(startId, waypointId);
                if (seg1 == null)
                    return Fail(result, $"無法從 {startId} 到達必經點 {waypointId}");

                // 必經點 → 終點
                var seg2 = Dijkstra(waypointId, endId);
                if (seg2 == null)
                    return Fail(result, $"無法從必經點 {waypointId} 到達終點 {endId}");

                result.PathToWaypoint = seg1.Path;
                result.DistanceToWaypoint = seg1.Distance;
                result.PathFromWaypoint = seg2.Path;
                result.DistanceFromWaypoint = seg2.Distance;

                // 合併完整路徑（去除重複的 waypoint）
                result.FullPath = new List<int>(seg1.Path);
                result.FullPath.AddRange(seg2.Path.Skip(1));
                result.TotalDistance = seg1.Distance + seg2.Distance;
            }
            else
            {
                // 無必經點：直接 起點 → 終點
                var seg = Dijkstra(startId, endId);
                if (seg == null)
                    return Fail(result, $"無法從 {startId} 到達終點 {endId}");

                result.FullPath = seg.Path;
                result.TotalDistance = seg.Distance;
            }

            // 填入完整路徑的 MapPoint 清單
            result.FullPathPoints = result.FullPath
                .Where(id => _mapData.PointDict.ContainsKey(id))
                .Select(id => _mapData.PointDict[id])
                .ToList();

            result.Success = true;
            return result;
        }

        /// <summary>
        /// 簡易版：只找兩點之間最短路徑。
        /// </summary>
        public RouteResult FindRoute(int startId, int endId)
        {
            return FindRoute(startId, -1, endId);
        }

        // ================================================================
        // Dijkstra 核心演算法
        // ================================================================

        /// <summary>
        /// Dijkstra 內部結果
        /// </summary>
        private class DijkstraResult
        {
            public List<int> Path { get; set; }
            public double Distance { get; set; }
        }

        /// <summary>
        /// 標準 Dijkstra 最短路徑。找不到回傳 null。
        /// </summary>
        private DijkstraResult Dijkstra(int startId, int endId)
        {
            if (!_mapData.AdjacencyList.ContainsKey(startId))
                return null;
            if (!_mapData.AdjacencyList.ContainsKey(endId))
                return null;

            var dist = new Dictionary<int, double>();
            var prev = new Dictionary<int, int>();
            var pq = new SortedSet<(double Distance, int PointID)>();

            foreach (var kvp in _mapData.AdjacencyList)
            {
                dist[kvp.Key] = double.MaxValue;
                prev[kvp.Key] = -1;
            }

            dist[startId] = 0;
            pq.Add((0, startId));

            while (pq.Count > 0)
            {
                var current = pq.Min;
                pq.Remove(current);

                if (current.PointID == endId)
                    break;

                if (current.Distance > dist[current.PointID])
                    continue;

                if (!_mapData.AdjacencyList.ContainsKey(current.PointID))
                    continue;

                foreach (var edge in _mapData.AdjacencyList[current.PointID])
                {
                    double newDist = current.Distance + edge.Weight;

                    if (newDist < dist[edge.TargetPointID])
                    {
                        pq.Remove((dist[edge.TargetPointID], edge.TargetPointID));
                        dist[edge.TargetPointID] = newDist;
                        prev[edge.TargetPointID] = current.PointID;
                        pq.Add((newDist, edge.TargetPointID));
                    }
                }
            }

            // 到不了終點
            if (dist[endId] == double.MaxValue)
                return null;

            // 回溯路徑
            var path = new List<int>();
            for (int at = endId; at != -1; at = prev[at])
            {
                path.Add(at);
            }
            path.Reverse();

            return new DijkstraResult
            {
                Path = path,
                Distance = dist[endId]
            };
        }

        // ================================================================
        // 輔助方法
        // ================================================================

        private RouteResult Fail(RouteResult result, string message)
        {
            result.Success = false;
            result.ErrorMessage = message;
            return result;
        }
    }
}