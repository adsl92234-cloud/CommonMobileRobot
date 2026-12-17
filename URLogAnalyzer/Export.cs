using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace URLogAnalyzer
{
    internal static class Exporter
    {
        public static readonly string[] Axes = { "X", "Y", "Z", "Rx", "Ry", "Rz" };
        public static readonly string[] Units = { "mm", "mm", "mm", "rad", "rad", "rad" };

        private static string Number(double value) { return value.ToString("R", CultureInfo.InvariantCulture); }
        private static string Cell(string value) { return "\"" + (value ?? "").Replace("\"", "\"\"") + "\""; }

        public static void WriteDetails(string path, IEnumerable<Measurement> measurements)
        {
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("日期,事件,X (mm),Y (mm),Z (mm),Rx (rad),Ry (rad),Rz (rad),來源檔案,行號");
                foreach (Measurement m in measurements.OrderBy(x => x.Date).ThenBy(x => x.Name).ThenBy(x => x.Source).ThenBy(x => x.Line))
                    writer.WriteLine(string.Join(",", new[] { m.Date.ToString("yyyy-MM-dd"), Cell(m.Name) }
                        .Concat(m.Values.Select(Number)).Concat(new[] { Cell(m.Source), m.Line.ToString(CultureInfo.InvariantCulture) })));
            }
        }

        public static void WriteStatistics(string path, IEnumerable<Measurement> measurements)
        {
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("日期,事件,軸,單位,筆數,平均,最小,最大,母體標準差,樣本標準差");
                foreach (var group in measurements.GroupBy(m => new { m.Date, m.Name }).OrderBy(g => g.Key.Date).ThenBy(g => g.Key.Name))
                {
                    for (int i = 0; i < Axes.Length; i++)
                    {
                        int axis = i;
                        AxisStatistics s = AxisStatistics.Calculate(group.Select(m => m.Values[axis]));
                        writer.WriteLine(string.Join(",", new[] { group.Key.Date.ToString("yyyy-MM-dd"), Cell(group.Key.Name),
                            Axes[i], Units[i], s.Count.ToString(CultureInfo.InvariantCulture), Number(s.Mean), Number(s.Min),
                            Number(s.Max), Number(s.PopulationStdDev), s.SampleStdDev.HasValue ? Number(s.SampleStdDev.Value) : "" }));
                    }
                }
            }
        }

        public static void WriteVehicleSummary(string path, IEnumerable<Measurement> measurements, DirectionSettings settings)
        {
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("範圍,日期,事件,筆數,平均前後(mm),前後描述,平均左右(mm),左右描述,平均上下(mm),上下描述");
                foreach (var group in measurements.GroupBy(m => new { m.Date, m.Name }).OrderBy(g => g.Key.Date).ThenBy(g => g.Key.Name))
                    WriteVehicleSummaryRow(writer, "每日", group.Key.Date.ToString("yyyy-MM-dd"), group.Key.Name, group, settings);
                foreach (var group in measurements.GroupBy(m => m.Name).OrderBy(g => g.Key))
                    WriteVehicleSummaryRow(writer, "全部日期", "", group.Key, group, settings);
            }
        }

        private static void WriteVehicleSummaryRow(StreamWriter writer, string scope, string date, string name, IEnumerable<Measurement> measurements, DirectionSettings settings)
        {
            VehicleOffset[] offsets = measurements.Select(settings.Convert).ToArray();
            double forward = offsets.Average(x => x.Forward);
            double right = offsets.Average(x => x.Right);
            double up = offsets.Average(x => x.Up);
            writer.WriteLine(string.Join(",", new[] { scope, date, Cell(name), offsets.Length.ToString(CultureInfo.InvariantCulture),
                Number(forward), ForwardText(forward), Number(right), RightText(right), Number(up), UpText(up) }));
        }

        public static string ForwardText(double value) { return value >= 0 ? "偏前 " + Math.Abs(value).ToString("0.###") + " mm" : "偏後 " + Math.Abs(value).ToString("0.###") + " mm"; }
        public static string RightText(double value) { return value >= 0 ? "偏右 " + Math.Abs(value).ToString("0.###") + " mm" : "偏左 " + Math.Abs(value).ToString("0.###") + " mm"; }
        public static string UpText(double value) { return value >= 0 ? "偏上 " + Math.Abs(value).ToString("0.###") + " mm" : "偏下 " + Math.Abs(value).ToString("0.###") + " mm"; }
    }
}
