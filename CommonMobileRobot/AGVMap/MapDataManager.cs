using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;

namespace AGVMap
{
    public class MapDataManager
    {
        // 基本資訊
        private string _mapName = "";
        private string _mapNote = "";
        private string _format = "";

        // 資料
        public List<MapPoint> Points { get; private set; } = new List<MapPoint>();
        public List<MapPath> Paths { get; private set; } = new List<MapPath>();
        public List<MapPolygon> Polygons { get; private set; } = new List<MapPolygon>();
        public Dictionary<int, List<Edge>> AdjacencyList { get; private set; } = new Dictionary<int, List<Edge>>();
        public Dictionary<int, MapPoint> PointDict { get; private set; } = new Dictionary<int, MapPoint>();

        #region 載入

        public void LoadFromJson(string json)
        {
            Points.Clear();
            Paths.Clear();
            Polygons.Clear();
            AdjacencyList.Clear();
            PointDict.Clear();

            var root = JObject.Parse(json);

            // 判斷格式：root 直接就是 Map，或者包在 "Map" 底下
            JObject mapNode;
            if (root["Map"] != null)
            {
                mapNode = root["Map"] as JObject;
                _format = "GPM Map Format";
            }
            else
            {
                mapNode = root;
                _format = "Simple Format";
            }

            if (mapNode == null)
                throw new Exception("無法解析地圖 JSON");

            // 基本資訊
            _mapName = mapNode["Name"]?.ToString() ?? "";
            _mapNote = mapNode["Note"]?.ToString() ?? "";

            // 解析
            ParsePoints(mapNode);
            ParseSegments(mapNode);
            ParseRegions(mapNode);

            // 建立索引
            BuildAdjacencyList();
            BuildPointDict();
        }

        #endregion

        #region 解析點位

        private void ParsePoints(JObject mapNode)
        {
            // GPM 格式：Points 是 JObject（字典），key = 點位索引
            var pointsObj = mapNode["Points"] as JObject;
            if (pointsObj != null)
            {
                foreach (var prop in pointsObj.Properties())
                {
                    int pointId;
                    if (!int.TryParse(prop.Name, out pointId)) continue;

                    var item = prop.Value as JObject;
                    if (item == null) continue;

                    var point = new MapPoint
                    {
                        ID = pointId,
                        TagNumber = item["TagNumber"]?.Value<int>() ?? 0,
                        Name = item["Name"]?.ToString() ?? "",
                        X = item["X"]?.Value<double>() ?? 0,
                        Y = item["Y"]?.Value<double>() ?? 0,
                        StationType = item["StationType"]?.Value<int>() ?? 0,
                        Enable = item["Enable"]?.Value<bool>() ?? true,
                        IsVirtualPoint = item["IsVirtualPoint"]?.Value<bool>() ?? false,
                        IsAutoDoor = item["IsAutoDoor"]?.Value<bool>() ?? false,
                    };

                    // 解析 Target（鄰接點及權重）
                    var targets = item["Target"] as JObject;
                    if (targets != null)
                    {
                        foreach (var tp in targets.Properties())
                        {
                            int targetId;
                            if (int.TryParse(tp.Name, out targetId))
                            {
                                double weight = tp.Value?.Value<double>() ?? 1.0;
                                point.Targets[targetId] = weight;
                            }
                        }
                    }

                    Points.Add(point);
                }
                return;
            }

            // Simple 格式：Points 是 JArray
            var pointsArray = mapNode["points"] as JArray;
            if (pointsArray != null)
            {
                foreach (var item in pointsArray)
                {
                    var point = new MapPoint
                    {
                        ID = item["id"]?.Value<int>() ?? 0,
                        TagNumber = item["tagNumber"]?.Value<int>() ?? 0,
                        Name = item["name"]?.ToString() ?? "",
                        X = item["x"]?.Value<double>() ?? 0,
                        Y = item["y"]?.Value<double>() ?? 0,
                        StationType = item["stationType"]?.Value<int>() ?? 0,
                        Enable = item["enable"]?.Value<bool>() ?? true,
                        IsVirtualPoint = item["isVirtualPoint"]?.Value<bool>() ?? false,
                        IsAutoDoor = item["isAutoDoor"]?.Value<bool>() ?? false,
                    };

                    var targets = item["targets"] as JObject;
                    if (targets != null)
                    {
                        foreach (var tp in targets.Properties())
                        {
                            int targetId;
                            if (int.TryParse(tp.Name, out targetId))
                            {
                                double weight = tp.Value?.Value<double>() ?? 1.0;
                                point.Targets[targetId] = weight;
                            }
                        }
                    }

                    Points.Add(point);
                }
            }
        }

        #endregion

        #region 解析路徑（Segments）

        private void ParseSegments(JObject mapNode)
        {
            // GPM 格式：Segments
            var segmentsArray = mapNode["Segments"] as JArray;
            if (segmentsArray != null)
            {
                var addedPaths = new HashSet<string>();

                foreach (var item in segmentsArray)
                {
                    int fromId = item["StartPtIndex"]?.Value<int>() ?? 0;
                    int toId = item["EndPtIndex"]?.Value<int>() ?? 0;

                    // 去重（同方向只加一次）
                    string key = $"{fromId}_{toId}";
                    if (addedPaths.Contains(key)) continue;
                    addedPaths.Add(key);

                    Paths.Add(new MapPath
                    {
                        FromID = fromId,
                        ToID = toId,
                    });
                }
                return;
            }

            // Simple 格式：paths
            var pathsArray = mapNode["paths"] as JArray;
            if (pathsArray != null)
            {
                foreach (var item in pathsArray)
                {
                    Paths.Add(new MapPath
                    {
                        FromID = item["fromID"]?.Value<int>() ?? 0,
                        ToID = item["toID"]?.Value<int>() ?? 0,
                    });
                }
            }
        }

        #endregion

        #region 解析區域（Regions）

        private void ParseRegions(JObject mapNode)
        {
            // GPM 格式：Regions
            var regionsArray = mapNode["Regions"] as JArray;
            if (regionsArray != null)
            {
                foreach (var item in regionsArray)
                {
                    var polygon = new MapPolygon
                    {
                        Name = item["Name"]?.ToString() ?? "",
                    };

                    var coords = item["PolygonCoordinations"] as JArray;
                    if (coords != null)
                    {
                        foreach (var coord in coords)
                        {
                            var arr = coord as JArray;
                            if (arr != null && arr.Count >= 2)
                            {
                                float px = arr[0].Value<float>();
                                float py = arr[1].Value<float>();
                                polygon.Points.Add(new PointF(px, py));
                            }
                        }
                    }

                    Polygons.Add(polygon);
                }
                return;
            }

            // Simple 格式：polygons
            var polygonsArray = mapNode["polygons"] as JArray;
            if (polygonsArray != null)
            {
                foreach (var item in polygonsArray)
                {
                    var polygon = new MapPolygon
                    {
                        Name = item["name"]?.ToString() ?? "",
                    };

                    var pointsArray = item["points"] as JArray;
                    if (pointsArray != null)
                    {
                        foreach (var pt in pointsArray)
                        {
                            float px = pt["x"]?.Value<float>() ?? 0;
                            float py = pt["y"]?.Value<float>() ?? 0;
                            polygon.Points.Add(new PointF(px, py));
                        }
                    }

                    Polygons.Add(polygon);
                }
            }
        }

        #endregion

        #region 鄰接表 & 字典

        private void BuildAdjacencyList()
        {
            AdjacencyList.Clear();

            // 為所有點建立空鄰接列表
            foreach (var point in Points)
            {
                AdjacencyList[point.ID] = new List<Edge>();
            }

            // 從 Targets 建立（有權重）
            foreach (var point in Points)
            {
                if (!point.Enable) continue;

                foreach (var target in point.Targets)
                {
                    int targetId = target.Key;
                    double weight = target.Value;

                    var targetPoint = Points.FirstOrDefault(p => p.ID == targetId);
                    if (targetPoint == null || !targetPoint.Enable) continue;

                    // 如果權重 <= 0 或 == 1（GPM 預設），改用歐式距離
                    if (weight <= 0 || Math.Abs(weight - 1.0) < 0.001)
                    {
                        weight = CalcDistance(point, targetPoint);
                    }

                    if (!AdjacencyList[point.ID].Any(e => e.TargetPointID == targetId))
                    {
                        AdjacencyList[point.ID].Add(new Edge
                        {
                            TargetPointID = targetId,
                            Weight = weight
                        });
                    }
                }
            }

            // 從 Paths/Segments 補充
            foreach (var path in Paths)
            {
                var from = Points.FirstOrDefault(p => p.ID == path.FromID);
                var to = Points.FirstOrDefault(p => p.ID == path.ToID);
                if (from == null || to == null) continue;
                if (!from.Enable || !to.Enable) continue;

                double dist = CalcDistance(from, to);

                if (!AdjacencyList.ContainsKey(from.ID))
                    AdjacencyList[from.ID] = new List<Edge>();
                if (!AdjacencyList.ContainsKey(to.ID))
                    AdjacencyList[to.ID] = new List<Edge>();

                if (!AdjacencyList[from.ID].Any(e => e.TargetPointID == to.ID))
                {
                    AdjacencyList[from.ID].Add(new Edge
                    {
                        TargetPointID = to.ID,
                        Weight = dist
                    });
                }

                // 反向也補
                if (!AdjacencyList[to.ID].Any(e => e.TargetPointID == from.ID))
                {
                    AdjacencyList[to.ID].Add(new Edge
                    {
                        TargetPointID = from.ID,
                        Weight = dist
                    });
                }
            }
        }

        private void BuildPointDict()
        {
            PointDict.Clear();
            foreach (var point in Points)
            {
                PointDict[point.ID] = point;
            }
        }

        private double CalcDistance(MapPoint a, MapPoint b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        #endregion

        #region 查詢

        public List<MapPoint> GetStationPoints()
        {
            return Points
                .Where(p => !p.IsVirtualPoint && p.Enable)
                .OrderBy(p => p.TagNumber)
                .ToList();
        }

        public List<MapPoint> GetPointsByType(int stationType)
        {
            return Points
                .Where(p => p.StationType == stationType && !p.IsVirtualPoint && p.Enable)
                .OrderBy(p => p.TagNumber)
                .ToList();
        }

        public MapPoint FindByTag(int tagNumber)
        {
            return Points.FirstOrDefault(p => p.TagNumber == tagNumber);
        }

        public MapPoint FindById(int id)
        {
            MapPoint point;
            return PointDict.TryGetValue(id, out point) ? point : null;
        }

        #endregion

        #region 地圖資訊

        public MapInfo GetMapInfoObject()
        {
            return new MapInfo
            {
                MapName = _mapName,
                MapNote = _mapNote,
                Format = _format,

                TotalPoints = Points.Count,
                StationPoints = Points.Count(p => !p.IsVirtualPoint),
                VirtualPoints = Points.Count(p => p.IsVirtualPoint),
                DisabledPoints = Points.Count(p => !p.Enable),

                PathCount = Paths.Count,
                PolygonCount = Polygons.Count,

                NormalCount = Points.Count(p => p.StationType == StationTypes.Normal && !p.IsVirtualPoint),
                RackCount = Points.Count(p => p.StationType == StationTypes.Rack),
                ChargingCount = Points.Count(p => p.StationType == StationTypes.Charging),
                ChangingCount = Points.Count(p => p.StationType == StationTypes.Changing),
                StandbyCount = Points.Count(p => p.StationType == StationTypes.Standby),
                ParkingCount = Points.Count(p => p.StationType == StationTypes.Parking),
                ElevatorCount = Points.Count(p => p.StationType == StationTypes.Elevator),
                AutoDoorCount = Points.Count(p => p.IsAutoDoor),
            };
        }

        public string GetMapInfo()
        {
            var info = GetMapInfoObject();
            var sb = new StringBuilder();

            sb.AppendLine($"地圖名稱: {info.MapName}");
            if (!string.IsNullOrEmpty(info.MapNote))
                sb.AppendLine($"備註: {info.MapNote}");
            sb.AppendLine($"格式: {info.Format}");
            sb.AppendLine();

            sb.AppendLine($"總點位: {info.TotalPoints}");
            sb.AppendLine($"  站點: {info.StationPoints}");
            sb.AppendLine($"  虛擬點: {info.VirtualPoints}");
            if (info.DisabledPoints > 0)
                sb.AppendLine($"  停用: {info.DisabledPoints}");
            sb.AppendLine();

            sb.AppendLine($"路徑: {info.PathCount}");
            sb.AppendLine($"區域: {info.PolygonCount}");
            sb.AppendLine();

            sb.AppendLine("站點類型統計:");
            if (info.NormalCount > 0) sb.AppendLine($"  一般站點: {info.NormalCount}");
            if (info.RackCount > 0) sb.AppendLine($"  貨架: {info.RackCount}");
            if (info.ChargingCount > 0) sb.AppendLine($"  充電站: {info.ChargingCount}");
            if (info.ChangingCount > 0) sb.AppendLine($"  更換站: {info.ChangingCount}");
            if (info.StandbyCount > 0) sb.AppendLine($"  待機區: {info.StandbyCount}");
            if (info.ParkingCount > 0) sb.AppendLine($"  停車區: {info.ParkingCount}");
            if (info.ElevatorCount > 0) sb.AppendLine($"  電梯: {info.ElevatorCount}");
            if (info.AutoDoorCount > 0) sb.AppendLine($"  自動門: {info.AutoDoorCount}");

            return sb.ToString();
        }

        #endregion
    }
}