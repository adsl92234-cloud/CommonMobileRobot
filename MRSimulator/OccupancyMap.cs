using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using AGVMap;

namespace MRSimulator
{
    /// <summary>
    /// 由 AGVMap 地圖檔建立模擬用佔據格 (障礙 = 黑色像素, 已知空曠 = 白色像素)。
    /// 世界座標：原點左下, 單位 m；地圖座標：影像左上, Y 向下。
    /// </summary>
    public class OccupancyMap
    {
        public MapDataManager Data { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public double MetersPerPixel { get; private set; }
        public Bitmap Image => Data?.BackgroundImage as Bitmap;

        private bool[,] _obstacle;
        private bool[,] _free;
        private double _minX, _minY, _maxX, _maxY;
        private double _sx = 1, _sy = 1;

        public bool IsLoaded => _obstacle != null;

        public void Load(string path, double mmPerPixel)
        {
            var data = new MapDataManager();
            data.LoadFromJson(File.ReadAllText(path));
            if (data.BackgroundImage == null) throw new Exception("地圖檔沒有底圖影像，無法模擬 Lidar");

            Data = data;
            MetersPerPixel = mmPerPixel / 1000.0;
            var bmp = new Bitmap(data.BackgroundImage);
            Width = bmp.Width;
            Height = bmp.Height;

            var b = data.Boundary;
            _minX = b?.MinX ?? 0; _minY = b?.MinY ?? 0;
            _maxX = b?.MaxX ?? Width; _maxY = b?.MaxY ?? Height;
            _sx = (_maxX - _minX) > 0 ? Width / (_maxX - _minX) : 1;
            _sy = (_maxY - _minY) > 0 ? Height / (_maxY - _minY) : 1;

            _obstacle = new bool[Width, Height];
            _free = new bool[Width, Height];
            var rect = new Rectangle(0, 0, Width, Height);
            var bd = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = bd.Stride;
                var buf = new byte[stride * Height];
                Marshal.Copy(bd.Scan0, buf, 0, buf.Length);
                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        int i = y * stride + x * 4;
                        double lum = 0.114 * buf[i] + 0.587 * buf[i + 1] + 0.299 * buf[i + 2];
                        _obstacle[x, y] = lum < 100;
                        _free[x, y] = lum > 200;
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(bd);
                bmp.Dispose();
            }
        }

        // 地圖座標 ↔ 世界座標
        public void MapToWorld(double mx, double my, out double wx, out double wy)
        {
            wx = (mx - _minX) * MetersPerPixel;
            wy = (_maxY - my) * MetersPerPixel;
        }

        public void WorldToMap(double wx, double wy, out double mx, out double my)
        {
            mx = wx / MetersPerPixel + _minX;
            my = _maxY - wy / MetersPerPixel;
        }

        public void WorldToPixel(double wx, double wy, out double px, out double py)
        {
            WorldToMap(wx, wy, out double mx, out double my);
            px = (mx - _minX) * _sx;
            py = (my - _minY) * _sy;
        }

        /// <summary>世界座標 (m) 是否為障礙；超出地圖視為障礙</summary>
        public bool IsObstacleWorld(double wx, double wy)
        {
            WorldToPixel(wx, wy, out double px, out double py);
            int ix = (int)Math.Floor(px), iy = (int)Math.Floor(py);
            if (ix < 0 || iy < 0 || ix >= Width || iy >= Height) return true;
            return _obstacle[ix, iy];
        }

        /// <summary>隨機取得半徑 radiusM 內皆為已知空曠的世界座標</summary>
        public bool TryRandomFreePose(Random rnd, double radiusM, out double wx, out double wy)
        {
            wx = wy = 0;
            if (!IsLoaded) return false;
            int r = (int)Math.Ceiling(radiusM / MetersPerPixel * Math.Max(_sx, _sy));
            for (int t = 0; t < 20000; t++)
            {
                int cx = rnd.Next(r, Math.Max(r + 1, Width - r));
                int cy = rnd.Next(r, Math.Max(r + 1, Height - r));
                if (!AreaFree(cx, cy, r)) continue;
                double mx = cx / _sx + _minX, my = cy / _sy + _minY;
                MapToWorld(mx, my, out wx, out wy);
                return true;
            }
            return false;
        }

        private bool AreaFree(int cx, int cy, int r)
        {
            int r2 = r * r;
            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    if (dx * dx + dy * dy > r2) continue;
                    int x = cx + dx, y = cy + dy;
                    if (x < 0 || y < 0 || x >= Width || y >= Height) return false;
                    if (!_free[x, y] || _obstacle[x, y]) return false;
                }
            }
            return true;
        }
    }
}
