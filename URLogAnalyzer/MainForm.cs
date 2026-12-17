using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace URLogAnalyzer
{
    internal sealed class MainForm : Form
    {
        private readonly ListBox files = new ListBox();
        private readonly TextBox root = new TextBox();
        private readonly DateTimePicker start = new DateTimePicker();
        private readonly DateTimePicker end = new DateTimePicker();
        private readonly ComboBox door = new ComboBox();
        private readonly Label summary = new Label();
        private readonly Label vehicleSummary = new Label();
        private readonly TextBox warnings = new TextBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly TableLayoutPanel plotPanel = new TableLayoutPanel();
        private readonly List<Chart> charts = new List<Chart>();
        private readonly ToolTip chartToolTip = new ToolTip();
        private readonly DirectionSettings directionSettings;
        private AnalysisResult result;
        private static readonly Color[] Colors = { Color.Teal, Color.Chocolate, Color.RoyalBlue, Color.MediumVioletRed, Color.DarkOliveGreen, Color.DarkViolet, Color.DarkGoldenrod, Color.DimGray };
        private static readonly MarkerStyle[] Markers = { MarkerStyle.Circle, MarkerStyle.Triangle, MarkerStyle.Square, MarkerStyle.Diamond, MarkerStyle.Star4, MarkerStyle.Cross };

        public MainForm()
        {
            directionSettings = DirectionSettings.Load();
            Text = "UR Robot 視覺補償分析";
            MinimumSize = new Size(1000, 700);
            Size = new Size(1450, 940);
            StartPosition = FormStartPosition.CenterScreen;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(8) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            Controls.Add(layout);

            var inputs = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            inputs.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            inputs.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.Controls.Add(inputs, 0, 0);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            buttons.Controls.Add(Button("加入檔案", AddFiles));
            buttons.Controls.Add(Button("清除檔案", (s, e) => { files.Items.Clear(); InvalidateResults(); }));
            inputs.Controls.Add(buttons, 0, 0);
            files.Dock = DockStyle.Fill;
            files.HorizontalScrollbar = true;
            inputs.Controls.Add(files, 1, 0);
            var rootButtons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            rootButtons.Controls.Add(Button("選擇搜尋目錄", ChooseRoot));
            rootButtons.Controls.Add(Button("清除目錄", (s, e) => root.Clear()));
            inputs.Controls.Add(rootButtons, 0, 1);
            root.Dock = DockStyle.Top;
            inputs.Controls.Add(root, 1, 1);

            var controls = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true };
            layout.Controls.Add(controls, 0, 1);
            start.Format = end.Format = DateTimePickerFormat.Short;
            start.Value = DateTime.Today.AddDays(-7);
            end.Value = DateTime.Today;
            controls.Controls.Add(new Label { Text = "起始日期", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            controls.Controls.Add(start);
            controls.Controls.Add(new Label { Text = "結束日期", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            controls.Controls.Add(end);
            controls.Controls.Add(Button("分析", Analyze));
            controls.Controls.Add(new Label { Text = "Door", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            door.DropDownStyle = ComboBoxStyle.DropDownList;
            door.Width = 80;
            door.SelectedIndexChanged += (s, e) => RefreshCharts();
            controls.Controls.Add(door);
            controls.Controls.Add(Button("匯出 CSV", ExportCsv));
            controls.Controls.Add(Button("匯出圖表 PNG", ExportPng));
            summary.AutoSize = true;
            summary.Padding = new Padding(4, 8, 0, 0);
            controls.Controls.Add(summary);
            vehicleSummary.AutoSize = true;
            vehicleSummary.Font = new Font("Microsoft JhengHei", 9, FontStyle.Bold);
            vehicleSummary.Padding = new Padding(4, 8, 0, 0);
            controls.Controls.Add(vehicleSummary);

            var tabs = new TabControl { Dock = DockStyle.Fill };
            layout.Controls.Add(tabs, 0, 2);
            var plotTab = new TabPage("散佈圖");
            var statsTab = new TabPage("每日統計");
            tabs.TabPages.Add(plotTab);
            tabs.TabPages.Add(statsTab);
            plotPanel.Dock = DockStyle.Fill;
            plotPanel.ColumnCount = 3;
            plotPanel.RowCount = 2;
            for (int i = 0; i < 3; i++) plotPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            for (int i = 0; i < 2; i++) plotPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            plotTab.Controls.Add(plotPanel);
            for (int i = 0; i < 6; i++)
            {
                var chart = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
                chart.ChartAreas.Add(new ChartArea("main"));
                chart.Legends.Add(new Legend("dates") { Docking = Docking.Bottom, Font = new Font("Microsoft JhengHei", 8) });
                chart.MouseMove += Chart_MouseMove;
                charts.Add(chart);
                plotPanel.Controls.Add(chart, i % 3, i / 3);
            }
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            foreach (string name in new[] { "日期", "事件", "軸", "單位", "筆數", "平均", "最小", "最大", "母體標準差", "樣本標準差" })
                grid.Columns.Add(name, name);
            statsTab.Controls.Add(grid);

            var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            footer.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "十字：每日平均。正 X：St 車頭方向／Tool 車子後退方向；正 Y：向上；正 Z：向左。數值為視覺補償，非直接量測的 MR 位置誤差。" }, 0, 0);
            warnings.Dock = DockStyle.Fill;
            warnings.Multiline = true;
            warnings.ReadOnly = true;
            warnings.ScrollBars = ScrollBars.Vertical;
            footer.Controls.Add(warnings, 0, 1);
            layout.Controls.Add(footer, 0, 3);
            root.TextChanged += (s, e) => InvalidateResults();
            start.ValueChanged += (s, e) => InvalidateResults();
            end.ValueChanged += (s, e) => InvalidateResults();
        }

        private static Button Button(string text, EventHandler click)
        {
            var button = new Button { Text = text, AutoSize = true };
            button.Click += click;
            return button;
        }

        private void AddFiles(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "文字檔 (*.txt)|*.txt|所有檔案 (*.*)|*.*", Multiselect = true })
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    foreach (string file in dialog.FileNames)
                        if (!files.Items.Cast<string>().Contains(file, StringComparer.OrdinalIgnoreCase)) files.Items.Add(file);
                    InvalidateResults();
                }
        }

        private void ChooseRoot(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
                if (dialog.ShowDialog(this) == DialogResult.OK) root.Text = dialog.SelectedPath;
        }

        private void Analyze(object sender, EventArgs e)
        {
            InvalidateResults();
            if (start.Value.Date > end.Value.Date) { MessageBox.Show(this, "起始日期不可晚於結束日期。"); return; }
            var paths = files.Items.Cast<string>().ToList();
            var scanWarnings = new List<string>();
            try
            {
                if (!string.IsNullOrWhiteSpace(root.Text))
                {
                    if (!Directory.Exists(root.Text)) { MessageBox.Show(this, "搜尋目錄不存在或無法存取。"); return; }
                    paths.AddRange(Analyzer.FindFiles(root.Text, scanWarnings));
                }
                if (paths.Count == 0)
                {
                    warnings.Text = scanWarnings.Count == 0 ? "未找到符合的檔案。" : string.Join(Environment.NewLine, scanWarnings);
                    MessageBox.Show(this, "請選擇檔案或包含 UR_Robot*.txt 的目錄；掃描警告請見下方。");
                    return;
                }
                Cursor = Cursors.WaitCursor;
                result = Analyzer.Analyze(paths, start.Value, end.Value);
                result.Warnings.InsertRange(0, scanWarnings);
                warnings.Text = result.Warnings.Count == 0 ? "無警告。" : string.Join(Environment.NewLine, result.Warnings);
                summary.Text = string.Format("讀取 {0} 檔；有效 {1} 筆；格式錯誤 {2}；無日期 {3}；警告 {4}",
                    result.FileCount, result.Measurements.Count, result.InvalidCount, result.UnknownDateCount, result.Warnings.Count);
                string selected = door.SelectedItem as string;
                door.Items.Clear();
                foreach (string value in result.Measurements.Select(m => m.Door).Distinct().OrderBy(x => x.Length).ThenBy(x => x)) door.Items.Add(value);
                if (door.Items.Count > 0) door.SelectedItem = selected != null && door.Items.Contains(selected) ? selected : door.Items[0];
                else RefreshCharts();
                RefreshStats();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
            {
                MessageBox.Show(this, "分析失敗：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void InvalidateResults()
        {
            result = null;
            door.Items.Clear();
            grid.Rows.Clear();
            RefreshCharts();
            summary.Text = "請重新分析。";
            vehicleSummary.Text = string.Empty;
            warnings.Clear();
        }

        private void RefreshStats()
        {
            grid.Rows.Clear();
            if (result == null) return;
            foreach (var group in result.Measurements.GroupBy(m => new { m.Date, m.Name }).OrderBy(g => g.Key.Date).ThenBy(g => g.Key.Name))
                for (int i = 0; i < 6; i++)
                {
                    int axis = i;
                    AxisStatistics s = AxisStatistics.Calculate(group.Select(m => m.Values[axis]));
                    grid.Rows.Add(group.Key.Date.ToString("yyyy-MM-dd"), group.Key.Name, Exporter.Axes[i], Exporter.Units[i],
                        s.Count, Format(s.Mean), Format(s.Min), Format(s.Max), Format(s.PopulationStdDev),
                        s.SampleStdDev.HasValue ? Format(s.SampleStdDev.Value) : "不適用");
                }
        }

        private static string Format(double value) { return value.ToString("0.######"); }

        private void RefreshCharts()
        {
            string selected = door.SelectedItem as string;
            var data = result == null || selected == null ? new List<Measurement>() : result.Measurements.Where(m => m.Door == selected).ToList();
            var dates = data.Select(m => m.Date).Distinct().OrderBy(d => d).ToList();
            RefreshVehicleSummary(data);
            double[] minimums = new double[3];
            double[] maximums = new double[3];
            for (int axis = 0; axis < 3; axis++) GetAxisRange(data, axis, out minimums[axis], out maximums[axis]);
            int[,] axes = { { 0, 1 }, { 0, 2 }, { 1, 2 } };
            for (int i = 0; i < charts.Count; i++)
            {
                Chart chart = charts[i];
                chart.Series.Clear();
                chart.Titles.Clear();
                string name = (i < 3 ? "StDoor" : "ToolDoor") + (selected ?? "");
                int x = axes[i % 3, 0], y = axes[i % 3, 1];
                chart.Titles.Add(name + " · " + Exporter.Axes[x] + Exporter.Axes[y]);
                ChartArea area = chart.ChartAreas[0];
                area.AxisX.Title = Exporter.Axes[x] + "（" + directionSettings.GetAxisDescription(name, x) + "，mm）";
                area.AxisY.Title = Exporter.Axes[y] + "（" + directionSettings.GetAxisDescription(name, y) + "，mm）";
                area.AxisX.MajorGrid.LineColor = area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
                area.AxisX.Minimum = minimums[x];
                area.AxisX.Maximum = maximums[x];
                area.AxisY.Minimum = minimums[y];
                area.AxisY.Maximum = maximums[y];
                area.AxisX.Interval = GetIntegerInterval(minimums[x], maximums[x]);
                area.AxisY.Interval = GetIntegerInterval(minimums[y], maximums[y]);
                area.AxisX.LabelStyle.Format = "0";
                area.AxisY.LabelStyle.Format = "0";
                area.AxisX.IsMarginVisible = false;
                area.AxisY.IsMarginVisible = false;
                for (int d = 0; d < dates.Count; d++)
                {
                    DateTime date = dates[d];
                    var points = data.Where(m => m.Name == name && m.Date == date).ToList();
                    if (points.Count == 0) continue;
                    var series = new Series(date.ToString("yyyy-MM-dd") + " (" + points.Count + ")")
                    {
                        ChartType = SeriesChartType.Point, Color = Colors[d % Colors.Length], MarkerStyle = Markers[d % Markers.Length],
                        MarkerSize = 7, IsVisibleInLegend = true
                    };
                    foreach (Measurement p in points)
                    {
                        DataPoint point = new DataPoint(p.Values[x], p.Values[y]) { Tag = p };
                        series.Points.Add(point);
                    }
                    chart.Series.Add(series);
                    var mean = new Series("mean" + d) { ChartType = SeriesChartType.Point, Color = Colors[d % Colors.Length],
                        MarkerStyle = MarkerStyle.Cross, MarkerSize = 13, MarkerBorderColor = Color.Black, MarkerBorderWidth = 2, IsVisibleInLegend = false };
                    mean.Points.AddXY(points.Average(p => p.Values[x]), points.Average(p => p.Values[y]));
                    chart.Series.Add(mean);
                }
            }
        }

        private void Chart_MouseMove(object sender, MouseEventArgs e)
        {
            Chart chart = sender as Chart;
            if (chart == null) return;
            Measurement measurement = FindNearestMeasurement(chart, e.Location, 18);
            if (measurement == null)
            {
                chartToolTip.SetToolTip(chart, string.Empty);
                return;
            }
            string time = measurement.Timestamp.HasValue
                ? measurement.Timestamp.Value.ToString("yyyy-MM-dd HH:mm:ss.fff")
                : measurement.Date.ToString("yyyy-MM-dd") + "（Log 無時間）";
            VehicleOffset offset = directionSettings.Convert(measurement);
            string text = "時間：" + time + Environment.NewLine
                + "事件：" + measurement.Name + Environment.NewLine
                + "X/Y/Z：" + Format(measurement.Values[0]) + " / " + Format(measurement.Values[1]) + " / " + Format(measurement.Values[2]) + " mm" + Environment.NewLine
                + "車體方向：" + Exporter.ForwardText(offset.Forward) + "，" + Exporter.RightText(offset.Right) + "，" + Exporter.UpText(offset.Up) + Environment.NewLine
                + "Rx/Ry/Rz：" + Format(measurement.Values[3]) + " / " + Format(measurement.Values[4]) + " / " + Format(measurement.Values[5]) + " rad" + Environment.NewLine
                + "來源：" + Path.GetFileName(measurement.Source) + " 第 " + measurement.Line + " 行";
            chartToolTip.SetToolTip(chart, text);
        }

        private static Measurement FindNearestMeasurement(Chart chart, Point location, int tolerance)
        {
            ChartArea area = chart.ChartAreas[0];
            Measurement nearest = null;
            double nearestDistance = tolerance + 1;
            foreach (Series series in chart.Series)
            {
                foreach (DataPoint point in series.Points)
                {
                    Measurement measurement = point.Tag as Measurement;
                    if (measurement == null) continue;
                    double x = area.AxisX.ValueToPixelPosition(point.XValue);
                    double y = area.AxisY.ValueToPixelPosition(point.YValues[0]);
                    double distance = Math.Sqrt((x - location.X) * (x - location.X) + (y - location.Y) * (y - location.Y));
                    if (distance <= tolerance && distance < nearestDistance)
                    {
                        nearest = measurement;
                        nearestDistance = distance;
                    }
                }
            }
            return nearest;
        }

        private static void GetAxisRange(IEnumerable<Measurement> measurements, int axis, out double minimum, out double maximum)
        {
            double[] values = measurements.Select(m => m.Values[axis]).ToArray();
            if (values.Length == 0)
            {
                minimum = -1;
                maximum = 1;
                return;
            }
            double min = values.Min();
            double max = values.Max();
            double padding = Math.Max((max - min) * 0.08, 1.0);
            minimum = Math.Floor(min - padding);
            maximum = Math.Ceiling(max + padding);
            if (maximum <= minimum) maximum = minimum + 2;
        }

        private static double GetIntegerInterval(double minimum, double maximum)
        {
            double raw = Math.Max(1, Math.Ceiling((maximum - minimum) / 8.0));
            if (raw <= 2) return raw;
            if (raw <= 5) return 5;
            return Math.Ceiling(raw / 10.0) * 10;
        }

        private void RefreshVehicleSummary(IEnumerable<Measurement> measurements)
        {
            var groups = measurements.GroupBy(m => m.Name).OrderBy(g => g.Key).ToList();
            if (groups.Count == 0)
            {
                vehicleSummary.Text = string.Empty;
                return;
            }
            vehicleSummary.Text = string.Join("　|　", groups.Select(group =>
            {
                VehicleOffset[] offsets = group.Select(directionSettings.Convert).ToArray();
                return group.Key + "：" + Exporter.ForwardText(offsets.Average(x => x.Forward)) + "，"
                    + Exporter.RightText(offsets.Average(x => x.Right)) + "，" + Exporter.UpText(offsets.Average(x => x.Up));
            }));
        }

        private bool HasResults()
        {
            if (result != null && result.Measurements.Count > 0) return true;
            MessageBox.Show(this, "沒有可匯出的分析資料。");
            return false;
        }

        private void ExportCsv(object sender, EventArgs e)
        {
            if (!HasResults()) return;
            using (var dialog = new FolderBrowserDialog { Description = "選擇 CSV 輸出目錄" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string details = Path.Combine(dialog.SelectedPath, "UR偏移明細.csv");
                string statistics = Path.Combine(dialog.SelectedPath, "UR偏移統計.csv");
                string vehicle = Path.Combine(dialog.SelectedPath, "UR車體方向摘要.csv");
                if ((File.Exists(details) || File.Exists(statistics) || File.Exists(vehicle)) &&
                    MessageBox.Show(this, "CSV 檔案已存在，是否覆寫？", "確認", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                try
                {
                    Exporter.WriteDetails(details, result.Measurements);
                    Exporter.WriteStatistics(statistics, result.Measurements);
                    Exporter.WriteVehicleSummary(vehicle, result.Measurements, directionSettings);
                    MessageBox.Show(this, "已匯出明細、統計與車體方向摘要 CSV。");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
                { MessageBox.Show(this, "CSV 匯出失敗（部分檔案可能已寫入）：" + ex.Message, "錯誤"); }
            }
        }

        private void ExportPng(object sender, EventArgs e)
        {
            if (!HasResults() || door.SelectedItem == null) return;
            using (var dialog = new SaveFileDialog { Filter = "PNG 圖片 (*.png)|*.png", FileName = "Door" + door.SelectedItem + "_偏移.png" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    SaveChartImage(dialog.FileName);
                    MessageBox.Show(this, "已匯出 PNG。");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException || ex is System.Runtime.InteropServices.ExternalException || ex is ArgumentException)
                { MessageBox.Show(this, "PNG 匯出失敗：" + ex.Message, "錯誤"); }
            }
        }

        internal void SaveChartImage(string path)
        {
            const int width = 1500, height = 960, header = 80, footer = 55;
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var titleFont = new Font("Microsoft JhengHei", 17, FontStyle.Bold))
            using (var noteFont = new Font("Microsoft JhengHei", 10))
            {
                graphics.Clear(Color.White);
                graphics.DrawString("Door" + door.SelectedItem + " 視覺補償分布（每日平均以十字標示）", titleFont, Brushes.Black, 20, 15);
                graphics.DrawString("日期依圖例；位置單位 mm。", noteFont, Brushes.Black, 20, 52);
                int chartHeight = (height - header - footer) / 2;
                for (int i = 0; i < charts.Count; i++)
                {
                    using (var stream = new MemoryStream())
                    {
                        charts[i].SaveImage(stream, ChartImageFormat.Png);
                        stream.Position = 0;
                        using (var image = Image.FromStream(stream))
                            graphics.DrawImage(image, (i % 3) * (width / 3), header + (i / 3) * chartHeight, width / 3, chartHeight);
                    }
                }
                graphics.DrawString("正 X：St 車頭／Tool 後退；正 Y：向上；正 Z：向左。數值為視覺補償，非直接量測 MR 位置誤差。", noteFont, Brushes.Black, 20, height - 35);
                bitmap.Save(path, ImageFormat.Png);
            }
        }
    }

}
