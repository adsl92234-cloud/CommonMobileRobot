using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace MRSimulator
{
    /// <summary>
    /// 本機 MR 模擬器 (虛擬全向輪 MR + VDA 5050 車端)。手動開啟，連本機 Mosquitto。
    /// </summary>
    public class SimulatorForm : Form
    {
        private readonly TextBox txtMap = new TextBox { Width = 380 };
        private readonly TextBox txtBroker = new TextBox { Width = 100, Text = "127.0.0.1" };
        private readonly NumericUpDown numPort = new NumericUpDown { Width = 70, Minimum = 1, Maximum = 65535, Value = 1883 };
        private readonly NumericUpDown numMmPerPixel = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 1000, DecimalPlaces = 1, Value = 30 };
        private readonly TextBox txtManufacturer = new TextBox { Width = 90, Text = "GreenTrans" };
        private readonly TextBox txtSerial = new TextBox { Width = 80, Text = "carter01" };
        private readonly Button btnLoad = new Button { Text = "載入地圖", AutoSize = true };
        private readonly Button btnConnect = new Button { Text = "連線 / 啟動", AutoSize = true, Enabled = false };
        private readonly Button btnRandomPose = new Button { Text = "隨機位置", AutoSize = true, Enabled = false };
        private readonly CheckBox chkLidar = new CheckBox { Text = "顯示 Lidar", Checked = true, AutoSize = true };
        private readonly Label lblStatus = new Label { AutoSize = true, Text = "未載入地圖" };
        private readonly MapPanel panel = new MapPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(40, 40, 40) };
        private readonly ListBox lstLog = new ListBox { Dock = DockStyle.Bottom, Height = 130, HorizontalScrollbar = true };
        private readonly System.Windows.Forms.Timer uiTimer = new System.Windows.Forms.Timer { Interval = 100 };

        private readonly Random _rnd = new Random();
        private readonly OccupancyMap _map = new OccupancyMap();
        private VdaVehicleClient _sim;
        private readonly UrSimulator _ur = new UrSimulator();
        private readonly TextBox txtUrIp = new TextBox { Width = 90, Text = "127.0.0.1" };
        private readonly NumericUpDown numUrPort = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 65535, Value = 5000 };
        private readonly NumericUpDown numUrDelay = new NumericUpDown { Width = 60, Minimum = 0, Maximum = 600000, Increment = 500, Value = 3000 };
        private readonly NumericUpDown numUrFail = new NumericUpDown { Width = 50, Minimum = 0, Maximum = 100, Value = 0 };
        private readonly Button btnUr = new Button { Text = "UR 連線", AutoSize = true };
        private readonly Label lblUrState = new Label { AutoSize = true, Text = "UR: Offline", Padding = new Padding(4, 3, 4, 3), BackColor = Color.LightPink };
        private readonly NumericUpDown numDockDelay = new NumericUpDown { Width = 60, Minimum = 0, Maximum = 600000, Increment = 500, Value = 2000 };
        private readonly NumericUpDown numDockFail = new NumericUpDown { Width = 50, Minimum = 0, Maximum = 100, Value = 0 };
        private readonly NumericUpDown numBattery = new NumericUpDown { Width = 60, Minimum = 0, Maximum = 100, DecimalPlaces = 1, Value = 100 };
        private double _mrLength = 0.94;
        private double _mrWidth = 0.605;
        private double _mrRadius = 0.55;
        private string _cursorInfo;

        public SimulatorForm()
        {
            Text = "MR Simulator (VDA 5050 / Omni)";
            Width = 1100; Height = 900;

            var bar1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false, AutoScroll = true };
            bar1.Controls.AddRange(new Control[] { new Label { Text = "地圖", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, txtMap, new Label { Text = "mm/px", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, numMmPerPixel, btnLoad, btnRandomPose });
            var bar2 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false, AutoScroll = true };
            bar2.Controls.AddRange(new Control[] { new Label { Text = "Broker", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, txtBroker, numPort, new Label { Text = "Manufacturer", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, txtManufacturer, new Label { Text = "Serial", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, txtSerial, btnConnect, chkLidar });
            var barUr = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false, AutoScroll = true };
            barUr.Controls.Add(NewLabel("UR"));
            barUr.Controls.Add(txtUrIp);
            barUr.Controls.Add(numUrPort);
            barUr.Controls.Add(NewLabel("動作 ms"));
            barUr.Controls.Add(numUrDelay);
            barUr.Controls.Add(NewLabel("失敗 %"));
            barUr.Controls.Add(numUrFail);
            barUr.Controls.Add(btnUr);
            barUr.Controls.Add(NewLabel("Dock ms"));
            barUr.Controls.Add(numDockDelay);
            barUr.Controls.Add(NewLabel("Dock 失敗 %"));
            barUr.Controls.Add(numDockFail);
            barUr.Controls.Add(NewLabel("電量 %"));
            barUr.Controls.Add(numBattery);
            barUr.Controls.Add(lblUrState);
            var bar3 = new Panel { Dock = DockStyle.Top, Height = 22 };
            bar3.Controls.Add(lblStatus);

            Controls.Add(panel);
            Controls.Add(lstLog);
            Controls.Add(bar3);
            Controls.Add(barUr);
            Controls.Add(bar2);
            Controls.Add(bar1);

            LoadDefaults();

            btnLoad.Click += (s, e) => LoadMap();
            btnConnect.Click += async (s, e) =>
            {
                if (_sim == null) return;
                btnConnect.Enabled = false;
                _sim.Manufacturer = txtManufacturer.Text.Trim();
                _sim.SerialNumber = txtSerial.Text.Trim();
                _sim.DockDelayMs = (int)numDockDelay.Value;
                _sim.DockFailRate = (double)numDockFail.Value / 100.0;
                bool ok = await _sim.ConnectAsync(txtBroker.Text.Trim(), (int)numPort.Value);
                if (ok) _sim.Start();
                btnConnect.Enabled = !ok;
                txtManufacturer.Enabled = txtSerial.Enabled = !ok;
            };
            btnRandomPose.Click += (s, e) => RandomPose();
            panel.Paint += Panel_Paint;
            panel.MouseMove += (s, e) => UpdateCursorInfo(e.Location);
            panel.MouseWheel += (s, e) => UpdateCursorInfo(e.Location);
            panel.MouseLeave += (s, e) => { _cursorInfo = null; panel.Invalidate(); };
            uiTimer.Tick += (s, e) => { UpdateStatus(); panel.Invalidate(); };
            uiTimer.Start();
            numDockDelay.ValueChanged += (s, e) => { if (_sim != null) _sim.DockDelayMs = (int)numDockDelay.Value; };
            numDockFail.ValueChanged += (s, e) => { if (_sim != null) _sim.DockFailRate = (double)numDockFail.Value / 100.0; };
            numBattery.ValueChanged += (s, e) => { if (_sim != null) _sim.BatteryPercent = (double)numBattery.Value; };
            _ur.Log += AddLog;
            _ur.StateChanged += st =>
            {
                if (IsDisposed) return;
                BeginInvoke(new Action(() =>
                {
                    lblUrState.Text = "UR: " + st;
                    lblUrState.BackColor = st == "Offline" ? Color.LightPink
                        : st.StartsWith("Ready") ? Color.LightGreen
                        : st.StartsWith("Busy") ? Color.Khaki : Color.LightYellow;
                    btnUr.Text = st == "Offline" ? "UR 連線" : "UR 斷線";
                }));
            };
            numUrDelay.ValueChanged += (s, e) => _ur.MotionDelayMs = (int)numUrDelay.Value;
            numUrFail.ValueChanged += (s, e) => _ur.FailRate = (double)numUrFail.Value / 100.0;
            btnUr.Click += (s, e) =>
            {
                if (_ur.Connected) { _ur.Disconnect(); btnUr.Text = "UR 連線"; return; }
                _ur.MotionDelayMs = (int)numUrDelay.Value;
                _ur.FailRate = (double)numUrFail.Value / 100.0;
                if (_ur.Connect(txtUrIp.Text.Trim(), (int)numUrPort.Value)) btnUr.Text = "UR 斷線";
            };
            FormClosing += (s, e) => { _sim?.Dispose(); _ur.Dispose(); };
        }

        /// <summary>預設讀取主程式 bin\Debug 的 Setting.xml (MapPath / MmPerPixel / MrLength / MrWidth / Broker)</summary>
        private void LoadDefaults()
        {
            var dirs = new[]
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CommonMobileRobot\bin\Debug"))
            };
            foreach (var d in dirs)
            {
                string setting = Path.Combine(d, "Setting.xml");
                if (!File.Exists(setting)) continue;
                try
                {
                    var doc = new XmlDocument();
                    doc.Load(setting);
                    string Read(string xpath) => (doc.SelectSingleNode(xpath) as XmlElement)?.GetAttribute("value");
                    string mapPath = Read("Setting/AGVMap/MapPath");
                    if (!string.IsNullOrEmpty(mapPath)) txtMap.Text = Path.IsPathRooted(mapPath) ? mapPath : Path.Combine(d, mapPath);
                    if (decimal.TryParse(Read("Setting/AGVMap/MmPerPixel"), out decimal mpp)) numMmPerPixel.Value = mpp;
                    if (double.TryParse(Read("Setting/AGVMap/MrLength"), out double len) && double.TryParse(Read("Setting/AGVMap/MrWidth"), out double wid))
                    {
                        _mrLength = len / 1000.0;
                        _mrWidth = wid / 1000.0;
                        _mrRadius = Math.Sqrt(len * len + wid * wid) / 2000.0 + 0.02;
                    }
                    string broker = Read("Setting/MQTT/Broker");
                    if (!string.IsNullOrEmpty(broker)) txtBroker.Text = broker;
                    if (int.TryParse(Read("Setting/MQTT/Port"), out int port)) numPort.Value = port;
                    if (int.TryParse(Read("Setting/UR_Robot/Port"), out int urPort)) numUrPort.Value = urPort;
                    AddLog($"讀取設定 {setting}");
                    return;
                }
                catch (Exception ex) { AddLog("讀取 Setting.xml 失敗: " + ex.Message); }
            }
        }

        private void LoadMap()
        {
            try
            {
                if (!File.Exists(txtMap.Text))
                {
                    using (var dlg = new OpenFileDialog { Filter = "Map (*.txt;*.json)|*.txt;*.json|All|*.*" })
                    {
                        if (dlg.ShowDialog(this) != DialogResult.OK) return;
                        txtMap.Text = dlg.FileName;
                    }
                }
                _map.Load(txtMap.Text, (double)numMmPerPixel.Value);
                if (_sim == null)
                {
                    _sim = new VdaVehicleClient(_map, _rnd);
                    _sim.OnLog += AddLog;
                    _sim.OnConnectionChanged += c => AddLog(c ? "MQTT Connected" : "MQTT Disconnected");
                }
                _sim.RobotLength = _mrLength;
                _sim.RobotWidth = _mrWidth;
                _sim.BatteryPercent = (double)numBattery.Value;
                if (!string.IsNullOrWhiteSpace(_map.MapId)) _sim.MapId = _map.MapId;
                panel.MapImage = _map.Image;
                AddLog($"地圖載入 {Path.GetFileName(txtMap.Text)} {_map.Width}x{_map.Height}, {_map.MetersPerPixel * 1000:F1} mm/px");
                RandomPose();
                btnConnect.Enabled = !_sim.IsConnected;
                btnRandomPose.Enabled = true;
            }
            catch (Exception ex)
            {
                AddLog("載入地圖失敗: " + ex.Message);
            }
        }

        private void RandomPose()
        {
            if (_sim == null) return;
            if (!_map.TryRandomFreePose(_rnd, _mrRadius, out double x, out double y))
            {
                AddLog("找不到可放置 MR 的空曠位置");
                return;
            }
            double th = (_rnd.NextDouble() * 2 - 1) * Math.PI;
            _sim.ResetPose(new Pose2D(x, y, th));
            AddLog($"MR 起始位置 ({x:F3}, {y:F3}, {th:F3} rad)");
        }

        private void UpdateStatus()
        {
            if (_sim == null) return;
            var t = _sim.Robot.TruePose;
            var o = _sim.Robot.OdomPose;
            lblStatus.Text = $"True ({t.X:F3}, {t.Y:F3}, {t.Theta:F3})  Odom ({o.X:F3}, {o.Y:F3}, {o.Theta:F3})  " +
                             $"V ({_sim.Robot.Vx:F2}, {_sim.Robot.Vy:F2}, {_sim.Robot.Omega:F2})  " +
                             $"Order={_sim.OrderId} LastNode={_sim.LastNodeId} Driving={_sim.Driving} Paused={_sim.Paused} MQTT={(_sim.IsConnected ? "ON" : "OFF")}";
        }

        private static Label NewLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
        }

        private void AddLog(string msg)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(new Action<string>(AddLog), msg); return; }
            lstLog.Items.Add($"{DateTime.Now:HH:mm:ss.fff} {msg}");
            if (lstLog.Items.Count > 500) lstLog.Items.RemoveAt(0);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        // ==========================================
        // 繪圖
        // ==========================================
        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            if (_sim == null || !_map.IsLoaded) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            panel.ApplyTransform(g);

            // 路徑
            var nodes = _sim.SnapshotNodes();
            var pts = new List<PointF>();
            var t = _sim.Robot.TruePose;
            pts.Add(ToPx(t.X, t.Y));
            foreach (var n in nodes) pts.Add(ToPx(n.nodePosition.x, n.nodePosition.y));
            if (pts.Count > 1)
            {
                using (var pen = new Pen(Color.DeepSkyBlue, 1.5f / panel.Zoom)) g.DrawLines(pen, pts.ToArray());
                foreach (var p in pts) g.FillEllipse(Brushes.DeepSkyBlue, p.X - 2, p.Y - 2, 4, 4);
            }

            // Lidar
            var scan = _sim.LastScan;
            if (chkLidar.Checked && scan != null)
            {
                double a0 = _sim.Lidar.AngleMin, inc = _sim.Lidar.AngleIncrement;
                for (int i = 0; i < scan.Count; i++)
                {
                    if (scan[i] >= _sim.Lidar.RangeMax) continue;
                    double a = t.Theta + a0 + i * inc;
                    var p = ToPx(t.X + Math.Cos(a) * scan[i], t.Y + Math.Sin(a) * scan[i]);
                    g.FillRectangle(Brushes.Red, p.X - 0.75f, p.Y - 0.75f, 1.5f, 1.5f);
                }
            }

            DrawRobot(g, _sim.Robot.OdomPose, Color.Orange);
            DrawRobot(g, t, Color.Lime);
            DrawCursorInfo(g);
        }

        private void UpdateCursorInfo(Point screen)
        {
            if (!_map.IsLoaded) return;
            var imagePoint = panel.ScreenToImage(screen);
            _map.PixelToWorld(imagePoint.X, imagePoint.Y, out double wx, out double wy);
            _cursorInfo = $"X={wx:F2} m, Y={wy:F2} m";
            panel.Invalidate();
        }

        private void DrawCursorInfo(Graphics g)
        {
            if (string.IsNullOrEmpty(_cursorInfo)) return;
            var state = g.Save();
            g.ResetTransform();
            var size = g.MeasureString(_cursorInfo, SystemFonts.DefaultFont);
            float x = 8, y = panel.Height - size.Height - 8;
            using (var bgBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                g.FillRectangle(bgBrush, x - 4, y - 2, size.Width + 8, size.Height + 4);
            g.DrawString(_cursorInfo, SystemFonts.DefaultFont, Brushes.White, x, y);
            g.Restore(state);
        }

        private void DrawRobot(Graphics g, Pose2D pose, Color color)
        {
            var c = ToPx(pose.X, pose.Y);
            float r = (float)(_mrRadius / _map.MetersPerPixel);
            using (var pen = new Pen(color, 2f / panel.Zoom))
            {
                g.DrawEllipse(pen, c.X - r, c.Y - r, 2 * r, 2 * r);
                // 影像 Y 向下：世界 theta → 影像角度取負
                g.DrawLine(pen, c.X, c.Y, c.X + (float)Math.Cos(-pose.Theta) * r * 1.4f, c.Y + (float)Math.Sin(-pose.Theta) * r * 1.4f);
            }
        }

        private PointF ToPx(double wx, double wy)
        {
            _map.WorldToPixel(wx, wy, out double px, out double py);
            return new PointF((float)px, (float)py);
        }

        /// <summary>可縮放 / 拖曳的地圖面板</summary>
        private class MapPanel : Panel
        {
            public Image MapImage { get; set; }
            public float Zoom { get; private set; } = 1f;
            private PointF _offset = PointF.Empty;
            private Point _drag;
            private bool _dragging, _fitted;

            public PointF ScreenToImage(Point screen)
            {
                return new PointF((screen.X - _offset.X) / Zoom, (screen.Y - _offset.Y) / Zoom);
            }

            public MapPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                MouseWheel += (s, e) =>
                {
                    float old = Zoom;
                    Zoom = Math.Max(0.1f, Math.Min(20f, Zoom * (e.Delta > 0 ? 1.2f : 1 / 1.2f)));
                    _offset = new PointF(e.X - (e.X - _offset.X) * Zoom / old, e.Y - (e.Y - _offset.Y) * Zoom / old);
                    Invalidate();
                };
                MouseDown += (s, e) => { _dragging = true; _drag = e.Location; };
                MouseUp += (s, e) => _dragging = false;
                MouseMove += (s, e) =>
                {
                    if (!_dragging) return;
                    _offset = new PointF(_offset.X + e.X - _drag.X, _offset.Y + e.Y - _drag.Y);
                    _drag = e.Location;
                    Invalidate();
                };
            }

            public void ApplyTransform(Graphics g)
            {
                if (MapImage == null) return;
                if (!_fitted && Width > 0 && Height > 0)
                {
                    Zoom = Math.Min((float)Width / MapImage.Width, (float)Height / MapImage.Height);
                    _offset = new PointF((Width - MapImage.Width * Zoom) / 2, (Height - MapImage.Height * Zoom) / 2);
                    _fitted = true;
                }
                g.TranslateTransform(_offset.X, _offset.Y);
                g.ScaleTransform(Zoom, Zoom);
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(MapImage, 0, 0, MapImage.Width, MapImage.Height);
            }
        }
    }
}
