using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace AGVMap
{
    public class MapRenderer : IDisposable
    {
        private readonly MapDataManager _mapData;

        // 座標轉換
        private float _scale, _offsetX, _offsetY;
        private bool _transformDirty = true;

        // 繪圖資源
        private Pen _pathPen = new Pen(Color.FromArgb(100, 150, 150, 150), 1.5f);
        private Pen _routePen = new Pen(Color.FromArgb(200, 0, 120, 255), 3f);
        private Pen _routeWaypointPen = new Pen(Color.FromArgb(200, 255, 165, 0), 3f);
        private Pen _polygonPen = new Pen(Color.FromArgb(60, 100, 100, 255), 1f);
        private Brush _polygonBrush = new SolidBrush(Color.FromArgb(20, 100, 100, 255));
        private Font _labelFont = new Font("Microsoft JhengHei", 7f);
        private Font _legendFont = new Font("Microsoft JhengHei", 8f);

        // 高亮
        public int HighlightStart { get; set; } = -1;
        public int HighlightEnd { get; set; } = -1;
        public int HighlightWaypoint { get; set; } = -1;
        public int CurrentAGVPosition { get; set; } = -1;
        public RouteResult CurrentRoute { get; set; }

        // 顯示選項
        public DisplayOptions Options { get; } = new DisplayOptions();

        public MapRenderer(MapDataManager mapData)
        {
            _mapData = mapData;
            _routePen.DashStyle = DashStyle.Dash;
            _routeWaypointPen.DashStyle = DashStyle.Dash;
        }

        #region 座標轉換

        public void InvalidateTransform() => _transformDirty = true;

        private void CalculateTransform(int width, int height)
        {
            if (!_transformDirty || _mapData.Points.Count == 0) return;

            var points = Options.ShowVirtualPoints
                ? _mapData.Points
                : _mapData.Points.Where(p => !p.IsVirtualPoint).ToList();

            if (points.Count == 0) points = _mapData.Points;

            double minX = points.Min(p => p.X);
            double maxX = points.Max(p => p.X);
            double minY = points.Min(p => p.Y);
            double maxY = points.Max(p => p.Y);

            double dataW = maxX - minX;
            double dataH = maxY - minY;
            if (dataW < 0.001) dataW = 1;
            if (dataH < 0.001) dataH = 1;

            int margin = 40;
            float scaleX = (width - margin * 2) / (float)dataW;
            float scaleY = (height - margin * 2) / (float)dataH;
            _scale = Math.Min(scaleX, scaleY);

            _offsetX = margin + ((width - margin * 2) - (float)dataW * _scale) / 2 - (float)minX * _scale;
            _offsetY = margin + ((height - margin * 2) - (float)dataH * _scale) / 2 - (float)minY * _scale;

            _transformDirty = false;
        }

        private PointF Transform(double x, double y)
        {
            return new PointF(
                (float)x * _scale + _offsetX,
                (float)y * _scale + _offsetY);
        }

        #endregion

        #region 主繪圖

        public void Render(Graphics g, Control panel)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(30, 30, 30));

            if (_mapData == null || _mapData.Points.Count == 0) return;

            CalculateTransform(panel.Width, panel.Height);

            if (Options.ShowPolygons) DrawPolygons(g);
            if (Options.ShowPaths) DrawPaths(g);
            if (CurrentRoute?.Success == true) DrawRoute(g);
            DrawPoints(g);
            if (Options.ShowLabels) DrawLabels(g);
            DrawAGVMarker(g);
            if (Options.ShowLegend) DrawLegend(g, panel);
        }

        #endregion

        #region 繪圖細節

        private void DrawPolygons(Graphics g)
        {
            foreach (var polygon in _mapData.Polygons)
            {
                if (polygon.Points.Count < 3) continue;

                var pts = polygon.Points
                    .Select(p => Transform(p.X, p.Y))
                    .ToArray();

                g.FillPolygon(_polygonBrush, pts);
                g.DrawPolygon(_polygonPen, pts);
            }
        }

        private void DrawPaths(Graphics g)
        {
            foreach (var path in _mapData.Paths)
            {
                var from = _mapData.Points.FirstOrDefault(p => p.ID == path.FromID);
                var to = _mapData.Points.FirstOrDefault(p => p.ID == path.ToID);
                if (from == null || to == null) continue;

                if (!Options.ShowVirtualPoints && (from.IsVirtualPoint || to.IsVirtualPoint))
                    continue;

                var p1 = Transform(from.X, from.Y);
                var p2 = Transform(to.X, to.Y);
                g.DrawLine(_pathPen, p1, p2);
            }
        }

        private void DrawRoute(Graphics g)
        {
            if (CurrentRoute == null) return;

            var pathPoints = CurrentRoute.FullPathPoints;

            if (CurrentRoute.PathToWaypoint != null)
            {
                DrawRouteSegment(g, _routeWaypointPen, CurrentRoute.PathToWaypoint);
                DrawRouteSegment(g, _routePen, CurrentRoute.PathFromWaypoint);
            }
            else
            {
                for (int i = 0; i < pathPoints.Count - 1; i++)
                {
                    var p1 = Transform(pathPoints[i].X, pathPoints[i].Y);
                    var p2 = Transform(pathPoints[i + 1].X, pathPoints[i + 1].Y);
                    g.DrawLine(_routePen, p1, p2);
                }
            }
        }

        private void DrawRouteSegment(Graphics g, Pen pen, List<int> pathIds)
        {
            for (int i = 0; i < pathIds.Count - 1; i++)
            {
                var from = _mapData.Points.FirstOrDefault(p => p.ID == pathIds[i]);
                var to = _mapData.Points.FirstOrDefault(p => p.ID == pathIds[i + 1]);
                if (from == null || to == null) continue;

                var p1 = Transform(from.X, from.Y);
                var p2 = Transform(to.X, to.Y);
                g.DrawLine(pen, p1, p2);
            }
        }

        private void DrawPoints(Graphics g)
        {
            foreach (var point in _mapData.Points)
            {
                if (!Options.ShowVirtualPoints && point.IsVirtualPoint) continue;

                var pos = Transform(point.X, point.Y);
                float r = GetPointRadius(point);
                Brush brush = GetPointBrush(point);

                g.FillEllipse(brush, pos.X - r, pos.Y - r, r * 2, r * 2);

                if (point.ID == HighlightStart || point.ID == HighlightEnd ||
                    point.ID == HighlightWaypoint)
                {
                    using (var pen = new Pen(Color.White, 2f))
                        g.DrawEllipse(pen, pos.X - r - 1, pos.Y - r - 1, (r + 1) * 2, (r + 1) * 2);
                }
            }
        }

        private float GetPointRadius(MapPoint point)
        {
            if (point.ID == HighlightStart || point.ID == HighlightEnd ||
                point.ID == HighlightWaypoint)
                return 7f;

            if (point.IsVirtualPoint) return 3f;

            return 5f;
        }

        private Brush GetPointBrush(MapPoint point)
        {
            // 高亮優先
            if (point.ID == HighlightStart) return Brushes.LimeGreen;
            if (point.ID == HighlightWaypoint) return Brushes.Gold;
            if (point.ID == HighlightEnd) return Brushes.Red;

            // 停用
            if (!point.Enable) return Brushes.Gray;

            // 虛擬點
            if (point.IsVirtualPoint) return Brushes.DimGray;

            // 依站點類型
            switch (point.StationType)
            {
                case StationTypes.Rack: return Brushes.Orange;
                case StationTypes.Charging: return Brushes.LimeGreen;
                case StationTypes.Changing: return Brushes.DeepPink;
                case StationTypes.Standby: return Brushes.SteelBlue;
                case StationTypes.Parking: return Brushes.SlateGray;
                case StationTypes.Elevator: return Brushes.MediumPurple;
                default: return Brushes.DodgerBlue;   // Normal
            }
        }

        private void DrawAGVMarker(Graphics g)
        {
            if (CurrentAGVPosition < 0) return;

            var point = _mapData.Points.FirstOrDefault(p => p.ID == CurrentAGVPosition);
            if (point == null) return;

            var pos = Transform(point.X, point.Y);

            // 外圈（半透明大圓）
            using (var brush = new SolidBrush(Color.FromArgb(60, 0, 255, 255)))
                g.FillEllipse(brush, pos.X - 16, pos.Y - 16, 32, 32);

            // 中圈
            using (var brush = new SolidBrush(Color.FromArgb(150, 0, 255, 255)))
                g.FillEllipse(brush, pos.X - 10, pos.Y - 10, 20, 20);

            // 內圈
            g.FillEllipse(Brushes.Cyan, pos.X - 6, pos.Y - 6, 12, 12);

            // 外框
            using (var pen = new Pen(Color.White, 2f))
                g.DrawEllipse(pen, pos.X - 10, pos.Y - 10, 20, 20);

            // 標籤
            string label = "AGV";
            var labelSize = g.MeasureString(label, _legendFont);
            g.DrawString(label, _legendFont, Brushes.Cyan,
                pos.X - labelSize.Width / 2, pos.Y - 26);
        }

        private void DrawLabels(Graphics g)
        {
            foreach (var point in _mapData.Points)
            {
                if (!Options.ShowVirtualPoints && point.IsVirtualPoint) continue;

                var pos = Transform(point.X, point.Y);
                string label = $"{point.TagNumber}";
                var size = g.MeasureString(label, _labelFont);

                g.DrawString(label, _labelFont, Brushes.White,
                    pos.X - size.Width / 2, pos.Y + 8);
            }
        }

        private void DrawLegend(Graphics g, Control panel)
        {
            int x = 10, y = 10, spacing = 20, boxSize = 12;

            var items = new List<(string text, Brush brush)>
            {
                ("一般站點", Brushes.DodgerBlue),
                ("貨架", Brushes.Orange),
                ("充電站", Brushes.LimeGreen),
                ("更換站", Brushes.DeepPink),
                ("待機區", Brushes.SteelBlue),
                ("停車區", Brushes.SlateGray),
                ("電梯", Brushes.MediumPurple),
            };

            if (HighlightStart >= 0) items.Add(("起點", Brushes.LimeGreen));
            if (HighlightWaypoint >= 0) items.Add(("中繼點", Brushes.Gold));
            if (HighlightEnd >= 0) items.Add(("終點", Brushes.Red));
            if (CurrentAGVPosition >= 0) items.Add(("AGV 位置", Brushes.Cyan));

            // 背景
            int bgHeight = items.Count * spacing + 10;
            using (var bgBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                g.FillRectangle(bgBrush, x - 5, y - 5, 120, bgHeight);

            foreach (var (text, brush) in items)
            {
                g.FillRectangle(brush, x, y, boxSize, boxSize);
                g.DrawString(text, _legendFont, Brushes.White, x + boxSize + 5, y - 2);
                y += spacing;
            }
        }

        #endregion

        #region Dispose

        private bool _disposed;

        public void Dispose()
        {
            if (!_disposed)
            {
                _pathPen?.Dispose();
                _routePen?.Dispose();
                _routeWaypointPen?.Dispose();
                _polygonPen?.Dispose();
                _polygonBrush?.Dispose();
                _labelFont?.Dispose();
                _legendFont?.Dispose();
                _disposed = true;
            }
        }

        #endregion
    }
}