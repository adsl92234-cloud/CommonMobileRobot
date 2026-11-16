using System;

namespace MRSimulator
{
    public struct Pose2D
    {
        public double X, Y, Theta;
        public Pose2D(double x, double y, double theta) { X = x; Y = y; Theta = theta; }
    }

    /// <summary>
    /// 全向輪 MR 運動模型 (世界座標, 左下原點, m / rad)。
    /// 真值 (TruePose) 含執行雜訊；里程計 (OdomPose) 依增量累積 1% 距離誤差、1% 角度誤差。
    /// </summary>
    public class OmniRobotModel
    {
        public double MaxVx = 0.8, MaxVy = 0.8, MaxOmega = 1.0;
        public double MaxAccel = 0.5;
        public double MaxAlpha = 1.0;
        public double OdomDistErr = 0.01;
        public double OdomAngleErr = 0.01;
        public double ExecNoise = 0.005;

        public Pose2D TruePose;
        public Pose2D OdomPose;
        /// <summary>目前車體座標速度 (vx, vy, omega)</summary>
        public double Vx, Vy, Omega;

        private readonly Random _rnd;

        public OmniRobotModel(Random rnd) { _rnd = rnd; }

        public void Reset(Pose2D pose)
        {
            TruePose = pose;
            OdomPose = pose;
            Vx = Vy = Omega = 0;
        }

        /// <summary>里程計校正回真值 (簡化：到達節點時使用)</summary>
        public void CorrectOdometry() { OdomPose = TruePose; }

        /// <summary>依車體座標速度命令推進 dt 秒</summary>
        public void Step(double dt, double cmdVx, double cmdVy, double cmdOmega)
        {
            cmdVx = Clamp(cmdVx, -MaxVx, MaxVx);
            cmdVy = Clamp(cmdVy, -MaxVy, MaxVy);
            cmdOmega = Clamp(cmdOmega, -MaxOmega, MaxOmega);

            double dv = MaxAccel * dt;
            Vx = Approach(Vx, cmdVx, dv);
            Vy = Approach(Vy, cmdVy, dv);
            Omega = Approach(Omega, cmdOmega, MaxAlpha * dt);

            // 真值：執行雜訊 (輪子打滑等)
            double moving = Math.Abs(Vx) + Math.Abs(Vy) + Math.Abs(Omega) > 1e-6 ? 1 : 0;
            double tvx = Vx * (1 + Gauss(ExecNoise)) * moving;
            double tvy = Vy * (1 + Gauss(ExecNoise)) * moving;
            double tw = Omega * (1 + Gauss(ExecNoise)) * moving;
            Integrate(ref TruePose, tvx * dt, tvy * dt, tw * dt);

            // 里程計：量測到的是命令後速度，帶 1% 誤差
            double ox = Vx * dt * (1 + Gauss(OdomDistErr));
            double oy = Vy * dt * (1 + Gauss(OdomDistErr));
            double ow = Omega * dt * (1 + Gauss(OdomAngleErr));
            Integrate(ref OdomPose, ox, oy, ow);
        }

        private static void Integrate(ref Pose2D p, double dxBody, double dyBody, double dth)
        {
            double mid = p.Theta + dth / 2.0;
            double c = Math.Cos(mid), s = Math.Sin(mid);
            p.X += c * dxBody - s * dyBody;
            p.Y += s * dxBody + c * dyBody;
            p.Theta = NormalizeAngle(p.Theta + dth);
        }

        private double Gauss(double sigma)
        {
            double u1 = 1.0 - _rnd.NextDouble(), u2 = _rnd.NextDouble();
            return sigma * Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
        }

        private static double Approach(double cur, double target, double step)
        {
            if (cur < target) return Math.Min(cur + step, target);
            return Math.Max(cur - step, target);
        }

        public static double Clamp(double v, double lo, double hi) => v < lo ? lo : (v > hi ? hi : v);

        public static double NormalizeAngle(double a)
        {
            while (a > Math.PI) a -= 2 * Math.PI;
            while (a < -Math.PI) a += 2 * Math.PI;
            return a;
        }
    }
}
