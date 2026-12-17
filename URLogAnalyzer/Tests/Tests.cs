using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace URLogAnalyzer
{
    internal static class Tests
    {
        private static int assertions;
        private static readonly DateTime Day1 = new DateTime(2026, 12, 16);
        private static readonly DateTime Day2 = new DateTime(2026, 12, 17);
        private const string St = "Evt,23001,StDoor1,p[-0.010917, -0.005185, 0.000228, -0.000732, 0.000161, -0.010664]@";
        private const string Tool = "Evt,22001,ToolDoor1,p[-0.011637, 0.000414, 0.001183, 0.003909, -0.000701, -0.001587]@";

        [STAThread]
        private static int Main()
        {
            string temp = Path.Combine(Path.GetTempPath(), "URLogAnalyzer-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            var createdFiles = new List<string>();
            var createdDirectories = new List<string>();
            try
            {
                string dateDir = Path.Combine(temp, "20261216");
                Directory.CreateDirectory(dateDir);
                createdDirectories.Add(dateDir);
                string first = Path.Combine(dateDir, "UR_Robot Log.txt");
                Write(first, string.Join(Environment.NewLine, new[] {
                    "2026/12/16 12:00:00:123 [UR -> AML]:~" + St,
                    "2026/12/16 12:00:01:123 [UR -> AML]:~" + Tool,
                    "2026/12/16 12:00:01:124 [UR_Robot]:回報 Unknown Event: " + Tool,
                    "2026/12/16 12:00:02:000 [UR -> AML]:~Evt,99999,StDoor1,p[1,2,3,4,5,6]@",
                    "2026/12/16 12:00:03:000 [UR -> AML]:~Evt,23001,StDoor2,p[0.001,0.002,0.003,0.1,0.2,0.3]@"
                }), createdFiles);
                string second = Path.Combine(temp, "UR_Robot-extra.txt");
                Write(second, string.Join(Environment.NewLine, new[] {
                    "2026/12/17 12:00:00:001 [UR -> AML]:~" + St,
                    "2026/12/17 12:00:01:001 [UR -> AML]:~" + St,
                    "2026/12/18 00:00:00:000 [UR -> AML]:~" + Tool,
                    St,
                    "2026/12/17 12:01:00:000 [UR -> AML]:~Evt,23001,StDoor1,p[1,2,3,4,5]@",
                    "2026/12/17 12:01:01:000 [UR -> AML]:~Evt,22001,ToolDoor1,p[1,2,3,4,5,6,7]@",
                    "2026/12/17 12:01:02:000 [UR -> AML]:~Evt,23001,StDoor1,p[1,2,bad,4,5,6]@",
                    "2026/12/17 12:01:03:000 [UR -> AML]:~Evt,23001,StDoor1,p[1,2,NaN,4,5,6]@",
                    "2026/12/17 12:01:04:000 [UR -> AML]:~Evt,22001,StDoor1,p[1,2,3,4,5,6]@",
                    "2026/12/17 12:01:05:000 [UR -> AML]:~Evt,23001@"
                }), createdFiles);
                string empty = Path.Combine(temp, "UR_Robot-empty.txt");
                Write(empty, "", createdFiles);
                string named = Path.Combine(temp, "UR_Robot_20261217.txt");
                Write(named, Tool, createdFiles);
                string conflict = Path.Combine(dateDir, "UR_Robot_20261217.txt");
                Write(conflict, St, createdFiles);

                AnalysisResult result = Analyzer.Analyze(new[] { first, first, second, empty, named, conflict, Path.Combine(temp, "missing.txt") }, Day1, Day2);
                Check(result.FileCount == 4, "去除重複檔案、拒絕衝突且處理不存在的檔案");
                Check(result.Measurements.Count == 6, "區間邊界、重複事件、分組與排除衍生訊息");
                Check(result.InvalidCount == 6 && result.UnknownDateCount == 1, "無效格式及無日期計數");
                Check(result.Warnings.Any(x => x.Contains("衝突")) && result.Warnings.Any(x => x.Contains("讀取失敗")), "路徑衝突及讀取失敗警告");
                Check(result.Measurements.Count(m => m.Date == Day1) == 3 && result.Measurements.Count(m => m.Date == Day2) == 3, "資料夾、檔名及 Log 日期");
                Measurement parsed = result.Measurements.First(m => m.Name == "StDoor1");
                Near(parsed.Values[0], -10.917, "X 換算 mm");
                Near(parsed.Values[1], -5.185, "Y 換算 mm");
                Near(parsed.Values[2], 0.228, "Z 換算 mm");
                Near(parsed.Values[3], -0.000732, "旋轉維持 rad");
                Check(parsed.Timestamp.HasValue && parsed.Timestamp.Value == new DateTime(2026, 12, 16, 12, 0, 0, 123), "保留 Log 毫秒時間");
                Check(result.Measurements.Any(m => m.Name == "StDoor2"), "其他 Door 編號");
                Check(Analyzer.Analyze(new[] { first, second, named }, Day2, Day2).Measurements.Count == 3, "單日區間篩選");
                List<string> scanWarnings = new List<string>();
                Check(Analyzer.FindFiles(temp, scanWarnings).Count == 5 && scanWarnings.Count == 0, "遞迴目錄搜尋與空檔");

                var stats = AxisStatistics.Calculate(new[] { -2.0, 0.0, 2.0 });
                Near(stats.Mean, 0, "平均值");
                Near(stats.Min, -2, "最小值");
                Near(stats.Max, 2, "最大值");
                Near(stats.PopulationStdDev, Math.Sqrt(8.0 / 3), "母體標準差");
                Near(stats.SampleStdDev.Value, 2, "樣本標準差");
                var single = AxisStatistics.Calculate(new[] { 4.0 });
                Check(!single.SampleStdDev.HasValue && single.PopulationStdDev == 0, "單筆標準差");

                DirectionSettings directionSettings = DirectionSettings.Load();
                VehicleOffset stOffset = directionSettings.Convert(parsed);
                Near(stOffset.Forward, -10.917, "St X 設為車頭方向");
                Near(stOffset.Right, -0.228, "St Z 設為左方，換算右方符號");
                Measurement toolMeasurement = result.Measurements.First(m => m.Name == "ToolDoor1");
                VehicleOffset toolOffset = directionSettings.Convert(toolMeasurement);
                Near(toolOffset.Forward, 11.637, "Tool X 設為車尾方向，換算車頭符號");
                Near(toolOffset.Right, -1.183, "Tool Z 設為左方，換算右方符號");

                string details = Path.Combine(temp, "details.csv");
                string statistics = Path.Combine(temp, "statistics.csv");
                string vehicle = Path.Combine(temp, "vehicle.csv");
                createdFiles.Add(details);
                createdFiles.Add(statistics);
                createdFiles.Add(vehicle);
                Exporter.WriteDetails(details, result.Measurements);
                Exporter.WriteStatistics(statistics, result.Measurements);
                Exporter.WriteVehicleSummary(vehicle, result.Measurements, directionSettings);
                string[] detailLines = File.ReadAllLines(details, Encoding.UTF8);
                string[] statLines = File.ReadAllLines(statistics, Encoding.UTF8);
                string[] vehicleLines = File.ReadAllLines(vehicle, Encoding.UTF8);
                Check(detailLines.Length == 7 && detailLines[0].Contains("Rx (rad)") && detailLines.Any(x => x.Contains("-10.917")), "明細 CSV 行數、單位與數值");
                Check(statLines.Length == 31 && statLines[0].Contains("樣本標準差"), "每日六軸統計 CSV");
                Check(statLines.Any(x => x.Contains("\"StDoor2\",X,mm,1,1,1,1,0,")), "單筆 CSV 樣本標準差留空");
                Check(vehicleLines[0].Contains("平均前後") && vehicleLines.Any(x => x.Contains("偏前")) && vehicleLines.Any(x => x.Contains("偏左")), "車體方向摘要 CSV");
                bool outputFailed = false;
                try { Exporter.WriteDetails(Path.Combine(temp, "missing", "out.csv"), result.Measurements); }
                catch (DirectoryNotFoundException) { outputFailed = true; }
                Check(outputFailed, "匯出錯誤明確傳出");

                Console.WriteLine("資料處理與 CSV 測試完成，開始桌面測試。");
                TestForm(first, second, temp, createdFiles);
                Console.WriteLine("PASS: " + assertions + " 項情境斷言");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("FAIL: " + ex);
                return 1;
            }
            finally
            {
                foreach (string file in createdFiles) if (File.Exists(file)) File.Delete(file);
                foreach (string directory in createdDirectories) if (Directory.Exists(directory)) Directory.Delete(directory);
                if (Directory.Exists(temp)) Directory.Delete(temp);
            }
        }

        private static void TestForm(string first, string second, string temp, List<string> createdFiles)
        {
            Application.EnableVisualStyles();
            using (var form = new MainForm())
            {
                Console.WriteLine("顯示測試視窗。");
                form.Show();
                Application.DoEvents();
                Field<DateTimePicker>(form, "start").Value = Day1;
                Field<DateTimePicker>(form, "end").Value = Day2;
                var files = Field<ListBox>(form, "files");
                files.Items.Add(first);
                files.Items.Add(second);
                Console.WriteLine("執行桌面分析。");
                typeof(MainForm).GetMethod("Analyze", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { null, EventArgs.Empty });
                Application.DoEvents();
                var result = Field<AnalysisResult>(form, "result");
                Check(result.Measurements.Count == 5, "桌面分析操作");
                var door = Field<ComboBox>(form, "door");
                Check(door.Items.Count == 2, "桌面 Door 選擇");
                var charts = Field<List<Chart>>(form, "charts");
                Check(charts.Count == 6 && charts[0].Series.Sum(s => s.Points.Count) == 5, "六圖及每日平均標記");
                Check(charts[0].Series.SelectMany(s => s.Points).Any(p => p.Tag is Measurement), "圖表點保留原始 Log 資料");
                Check(charts[3].Series.Sum(s => s.Points.Count) == 2, "Tool 點與每日平均");
                Check(NearValue(charts[0].ChartAreas[0].AxisX.Minimum, charts[1].ChartAreas[0].AxisX.Minimum) &&
                    NearValue(charts[0].ChartAreas[0].AxisX.Minimum, charts[3].ChartAreas[0].AxisX.Minimum) &&
                    NearValue(charts[0].ChartAreas[0].AxisX.Maximum, charts[1].ChartAreas[0].AxisX.Maximum) &&
                    NearValue(charts[0].ChartAreas[0].AxisY.Minimum, charts[2].ChartAreas[0].AxisX.Minimum) &&
                    NearValue(charts[0].ChartAreas[0].AxisY.Minimum, charts[3].ChartAreas[0].AxisY.Minimum) &&
                    NearValue(charts[1].ChartAreas[0].AxisY.Minimum, charts[2].ChartAreas[0].AxisY.Minimum) &&
                    NearValue(charts[1].ChartAreas[0].AxisY.Minimum, charts[4].ChartAreas[0].AxisY.Minimum), "同一 Door 的 X/Y/Z 座標一致");
                Check(charts.All(c => c.ChartAreas[0].AxisX.Minimum == Math.Floor(c.ChartAreas[0].AxisX.Minimum) &&
                    c.ChartAreas[0].AxisX.Maximum == Math.Ceiling(c.ChartAreas[0].AxisX.Maximum) &&
                    c.ChartAreas[0].AxisX.Interval >= 1 && c.ChartAreas[0].AxisX.Interval == Math.Floor(c.ChartAreas[0].AxisX.Interval)), "座標範圍與刻度均為整數");
                Check(!string.IsNullOrWhiteSpace(Field<Label>(form, "vehicleSummary").Text) && Field<Label>(form, "vehicleSummary").Text.Contains("偏"), "畫面顯示車體平均偏移");
                Check(Field<DataGridView>(form, "grid").Rows.Count == 24, "統計表六軸");
                string png = Path.Combine(temp, "chart.png");
                createdFiles.Add(png);
                Console.WriteLine("驗證 PNG 匯出。");
                form.SaveChartImage(png);
                using (var image = Image.FromFile(png)) Check(image.Width == 1500 && image.Height == 960, "圖表 PNG 可開啟且尺寸正確");
                door.SelectedItem = "2";
                Check(charts[0].Series.Sum(s => s.Points.Count) == 2 && charts[3].Series.Count == 0, "切換 Door 與空 Tool 圖");
                Field<DateTimePicker>(form, "start").Value = Day2;
                Check(Field<AnalysisResult>(form, "result") == null, "修改條件後清除舊結果");
                files.Items.Clear();
                Field<TextBox>(form, "root").Text = temp;
                typeof(MainForm).GetMethod("Analyze", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { null, EventArgs.Empty });
                Check(Field<AnalysisResult>(form, "result").Measurements.Count == 3, "桌面目錄搜尋與單日篩選");
                Check(Field<TextBox>(form, "warnings").Text.Contains("衝突"), "桌面顯示日期衝突警告");
                form.Close();
            }
        }

        private static T Field<T>(object instance, string name)
        {
            return (T)instance.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(instance);
        }

        private static void Write(string path, string content, List<string> files)
        {
            File.WriteAllText(path, content, Encoding.UTF8);
            files.Add(path);
        }

        private static void Check(bool condition, string message)
        {
            assertions++;
            if (!condition) throw new InvalidOperationException(message);
        }

        private static void Near(double actual, double expected, string message)
        {
            Check(Math.Abs(actual - expected) < 1e-10, message + "：" + actual + " != " + expected);
        }

        private static bool NearValue(double actual, double expected)
        {
            return Math.Abs(actual - expected) < 1e-9;
        }
    }
}
