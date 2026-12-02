using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace AGVMap
{
    public class MapDataManager
    {
        // 地圖基本資訊與底圖
        public string MapName { get; set; } = "";
        public string MapNote { get; set; } = "";
        public string Format { get; set; } = "";
        public Image BackgroundImage { get; set; } = null;
        public MapBoundary Boundary { get; set; } = null;

        // 核心資料結構
        public List<MapPoint> Points { get; private set; } = new List<MapPoint>();
        public List<MapPath> Paths { get; private set; } = new List<MapPath>();
        public List<MapPolygon> Polygons { get; private set; } = new List<MapPolygon>();
        public List<KeepOutZone> KeepOutZones { get; private set; } = new List<KeepOutZone>();
        public Dictionary<string, List<Edge>> AdjacencyList { get; private set; } = new Dictionary<string, List<Edge>>();
        public Dictionary<string, MapPoint> PointDict { get; private set; } = new Dictionary<string, MapPoint>();

        // 支援的解析器列表
        private readonly List<IMapParser> _parsers = new List<IMapParser>();

        public MapDataManager()
        {
            // 註冊新舊格式的 Parser
            _parsers.Add(new GpmMapParser());
            _parsers.Add(new GtMapParser());
        }

        public void LoadFromJson(string json)
        {
            ClearData();

            IMapParser selectedParser = _parsers.FirstOrDefault(p => p.CanParse(json));
            if (selectedParser == null)
            {
                throw new Exception("無法辨識的地圖格式，找不到對應的 Parser");
            }

            bool success = selectedParser.Parse(json, this);
            if (!success)
            {
                throw new Exception($"地圖解析失敗 ({selectedParser.GetType().Name})");
            }
        }

        public void ClearData()
        {
            MapName = "";
            MapNote = "";
            Format = "";
            Boundary = null;
            if (BackgroundImage != null)
            {
                BackgroundImage.Dispose();
                BackgroundImage = null;
            }
            Points.Clear();
            Paths.Clear();
            Polygons.Clear();
            KeepOutZones.Clear();
            AdjacencyList.Clear();
            PointDict.Clear();
        }

        public void BuildPointDict()
        {
            PointDict.Clear();
            foreach (var point in Points)
            {
                PointDict[point.ID] = point;
            }
        }

        /// <summary>
        /// 窄巷 (lane) 圖：以 interaction_point_peers 建立無向鄰接 (只填單邊也會補成雙向)，
        /// station 與其 interaction_point 互為鄰居 (站點為葉節點)。
        /// </summary>
        private Dictionary<string, HashSet<string>> BuildLaneGraph()
        {
            var graph = new Dictionary<string, HashSet<string>>();
            void Link(string a, string b)
            {
                if (a == b || !PointDict.ContainsKey(a) || !PointDict.ContainsKey(b)) return;
                if (!graph.TryGetValue(a, out var sa)) graph[a] = sa = new HashSet<string>();
                if (!graph.TryGetValue(b, out var sb)) graph[b] = sb = new HashSet<string>();
                sa.Add(b);
                sb.Add(a);
            }
            foreach (var p in Points)
            {
                foreach (var peer in p.InteractionPeers) Link(p.ID, peer);
                if (!string.IsNullOrEmpty(p.InteractionPoint)) Link(p.ID, p.InteractionPoint);
            }
            return graph;
        }

        /// <summary>點位是否屬於窄巷圖 (有 peers 或有 interaction_point，或被他人引用)</summary>
        public HashSet<string> GetLaneNodeIds()
        {
            return new HashSet<string>(BuildLaneGraph().Keys);
        }

        /// <summary>點位是否屬於窄巷圖 (有 peers 或有 interaction_point，或被他人引用)</summary>
        public bool IsLaneNode(string id)
        {
            return !string.IsNullOrEmpty(id) && BuildLaneGraph().ContainsKey(id);
        }

        /// <summary>
        /// 自由導航 (A*) 可直接抵達的窄巷節點：優先取 gateway=true 的點位；
        /// 若 Map 未標示，退而取「自身無 interaction_point 且鄰居 >= 2」的節點。
        /// </summary>
        public List<MapPoint> GetLaneGateways()
        {
            var graph = BuildLaneGraph();
            var flagged = graph.Keys.Select(id => PointDict[id]).Where(p => p.Gateway == true).ToList();
            if (flagged.Count > 0) return flagged;
            return graph.Where(kv => kv.Value.Count >= 2 && string.IsNullOrEmpty(PointDict[kv.Key].InteractionPoint))
                        .Select(kv => PointDict[kv.Key]).ToList();
        }

        /// <summary>
        /// 窄巷圖最短路徑 (Dijkstra，邊長為座標距離，單位同地圖座標)。回傳含起點與終點的點位清單；
        /// 起終點相同回傳單點清單；不連通或點位不存在回傳 null。
        /// </summary>
        public List<MapPoint> FindLanePath(string fromId, string toId, out double length)
        {
            length = 0;
            var graph = BuildLaneGraph();
            if (string.IsNullOrEmpty(fromId) || string.IsNullOrEmpty(toId) || !graph.ContainsKey(fromId) || !graph.ContainsKey(toId)) return null;
            var dist = graph.Keys.ToDictionary(k => k, k => double.PositiveInfinity);
            var prev = new Dictionary<string, string>();
            var open = new HashSet<string>(graph.Keys);
            dist[fromId] = 0;
            while (open.Count > 0)
            {
                string u = null;
                foreach (var id in open)
                    if (u == null || dist[id] < dist[u]) u = id;
                if (double.IsPositiveInfinity(dist[u])) break;
                open.Remove(u);
                if (u == toId) break;
                foreach (var v in graph[u])
                {
                    if (!open.Contains(v)) continue;
                    double dx = PointDict[u].X - PointDict[v].X, dy = PointDict[u].Y - PointDict[v].Y;
                    double nd = dist[u] + Math.Sqrt(dx * dx + dy * dy);
                    if (nd < dist[v]) { dist[v] = nd; prev[v] = u; }
                }
            }
            if (double.IsPositiveInfinity(dist[toId])) return null;
            var path = new List<MapPoint>();
            for (string cur = toId; cur != null; prev.TryGetValue(cur, out cur)) path.Add(PointDict[cur]);
            path.Reverse();
            length = dist[toId];
            return path;
        }

        /// <summary>
        /// 檢查窄巷圖：引用不存在的點位、peers 單邊宣告、無 gateway 可用。回傳警告訊息清單。
        /// </summary>
        public List<string> ValidateLaneGraph()
        {
            var warnings = new List<string>();
            foreach (var p in Points)
            {
                if (!string.IsNullOrEmpty(p.InteractionPoint) && !PointDict.ContainsKey(p.InteractionPoint))
                    warnings.Add($"{p.ID}: interaction_point '{p.InteractionPoint}' 不存在");
                foreach (var peer in p.InteractionPeers)
                {
                    if (!PointDict.TryGetValue(peer, out var other)) warnings.Add($"{p.ID}: peer '{peer}' 不存在");
                    else if (!other.InteractionPeers.Contains(p.ID)) warnings.Add($"{p.ID}: peer '{peer}' 未回指 (已自動補成雙向)");
                }
            }
            if (BuildLaneGraph().Count > 0 && GetLaneGateways().Count == 0) warnings.Add("窄巷圖沒有可用的 gateway");
            return warnings;
        }

        public List<MapPoint> GetStationPoints()
        {
            return Points.Where(p => !p.IsVirtualPoint && p.Enable).OrderBy(p => p.TagNumber).ToList();
        }

        public string GetMapInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"地圖名稱: {MapName}");
            sb.AppendLine($"格式: {Format}");
            sb.AppendLine($"總點位: {Points.Count}");
            sb.AppendLine($"路徑段數: {Paths.Count}");
            sb.AppendLine($"禁制區數: {KeepOutZones.Count}");
            return sb.ToString();
        }
    }
}
