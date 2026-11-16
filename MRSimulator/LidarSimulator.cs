using System;
using System.Collections.Generic;

namespace MRSimulator
{
    /// <summary>
    /// 2D Lidar 模擬：270° 視野、0.5° 解析度、最大 10 m、距離解析度 0.1 mm，對地圖障礙做 ray casting。
    /// </summary>
    public class LidarSimulator
    {
        public double FovDeg = 270.0;
        public double ResolutionDeg = 0.5;
        public double RangeMin = 0.05;
        public double RangeMax = 10.0;
        public double RangeNoise = 0.01;

        private readonly OccupancyMap _map;
        private readonly Random _rnd;

        public LidarSimulator(OccupancyMap map, Random rnd) { _map = map; _rnd = rnd; }

        public double AngleMin => -FovDeg / 2.0 * Math.PI / 180.0;
        public double AngleMax => FovDeg / 2.0 * Math.PI / 180.0;
        public double AngleIncrement => ResolutionDeg * Math.PI / 180.0;

        public List<double> Scan(Pose2D pose)
        {
            int n = (int)Math.Round(FovDeg / ResolutionDeg) + 1;
            var ranges = new List<double>(n);
            double step = _map.MetersPerPixel / 2.0;
            for (int i = 0; i < n; i++)
            {
                double a = pose.Theta + AngleMin + i * AngleIncrement;
                double c = Math.Cos(a), s = Math.Sin(a);
                double r = RangeMax;
                for (double d = RangeMin; d <= RangeMax; d += step)
                {
                    if (_map.IsObstacleWorld(pose.X + c * d, pose.Y + s * d)) { r = d; break; }
                }
                if (r < RangeMax)
                {
                    r += Gauss(RangeNoise);
                    r = Math.Max(RangeMin, Math.Min(RangeMax, r));
                }
                ranges.Add(Math.Round(r, 4));
            }
            return ranges;
        }

        private double Gauss(double sigma)
        {
            double u1 = 1.0 - _rnd.NextDouble(), u2 = _rnd.NextDouble();
            return sigma * Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
        }
    }
}
