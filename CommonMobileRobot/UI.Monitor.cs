using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    /// <summary>Monitor 頁 (PageMon)：左側 MR 圖片與狀態標籤，右側電量 / Status / AGVMap 路徑計算結果</summary>
    public partial class UI
    {
        private const string MonRouteSeparator = "────────────────────────────────────────────────";
        private static readonly Color MonBackOn = Color.LightGreen;
        private static readonly Color MonBackBusy = Color.LightSkyBlue;
        private static readonly Color MonBackWarn = Color.LightYellow;
        private static readonly Color MonBackNg = Color.FromArgb(255, 205, 210);
        private static readonly Color MonBackOff = Color.White;
        private static readonly Color MonBackNone = Color.Gainsboro;

        private sealed class MonRoute
        {
            public MapRouteData Route;
            public bool Dispatched;
        }

        // AGVMap 事件可能由背景執行緒觸發，這裡只記錄結果，畫面統一由 Timer1 更新
        private volatile MonRoute _monRoute;
        private volatile string _monRouteError;
        private string _monRouteShown;
        private string _monBatteryTitle;
        private Label _monChargingLabel;
        private Image _monImage, _monImageFeeder;

        private void InitialMonitorPage()
        {
            _monBatteryTitle = gbBattery.Text;
            _monChargingLabel = new Label
            {
                AutoSize = true,
                Font = gbBattery.Font,
                ForeColor = Color.ForestGreen,
                BackColor = panelMonitorStatus.BackColor,
                Text = "● Charging",
                Visible = false
            };
            panelMonitorStatus.Controls.Add(_monChargingLabel);
            _monChargingLabel.BringToFront();
            // 未設定路徑時沿用 Designer 指定的 Image
            _monImage = LoadMonitorImage("MonitorImage") ?? picMonitorRobot.Image;
            _monImageFeeder = LoadMonitorImage("MonitorImageFeeder");
            picMonitorRobot.Paint += PicMonitorRobot_Paint;
            agvMapControl1.OnRoutePlaned += route => SetMonitorRoute(route, false);
            agvMapControl1.OnRouteDispatched += route => SetMonitorRoute(route, true);
            agvMapControl1.OnMapError += message => _monRouteError = $"{DateTime.Now:HH:mm:ss}  {message}";
            RefreshMonitorPage();
        }

        // ============================
        // 左側 MR 圖片：Setting/Form1/MonitorImage (無 Feeder)、MonitorImageFeeder (有 Feeder)，相對路徑以執行檔目錄為準
        // ============================
        private Image LoadMonitorImage(string key)
        {
            string path = XML.Read("Setting/Form1/" + key, "");
            if (string.IsNullOrWhiteSpace(path)) return null;
            try
            {
                if (!Path.IsPathRooted(path)) path = Path.Combine(Application.StartupPath, path);
                // 複製成 Bitmap 後即釋放檔案，避免執行期間鎖住圖檔
                using (var source = Image.FromFile(path)) return new Bitmap(source);
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog("System", "Monitor 圖片載入失敗：" + path + " (" + ex.Message + ")");
                return null;
            }
        }

        private void PicMonitorRobot_Paint(object sender, PaintEventArgs e)
        {
            if (picMonitorRobot.Image != null) return;
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                e.Graphics.DrawString("尚未設定 MR 圖片\r\n請於 Setting.xml 的 Setting/Form1 指定圖檔路徑\r\nMonitorImage (無 Feeder) / MonitorImageFeeder (有 Feeder)",
                    picMonitorRobot.Font, Brushes.Gray, picMonitorRobot.ClientRectangle, format);
        }

        // ============================
        // 更新 (Timer1，每秒)
        // ============================
        private void RefreshMonitorPage()
        {
            var state = mrControl1.LastState;
            string link = mrControl1.MrConnectionState;
            bool online = mrControl1.IsConnected && (link == null || link == "ONLINE");
            UpdateMonitorMrState(state, online);
            UpdateMonitorBattery(state?.batteryState, online);
            UpdateMonitorStatus(state, online);
            UpdateMonitorRoute();
        }

        private static void SetMonState(Label label, string text, Color back)
        {
            if (label.Text != text) label.Text = text;
            if (label.BackColor != back) label.BackColor = back;
        }

        // ============================
        // 左側狀態：MR 上有無 Feeder / MR Robot 是否動作中 / MR 是否移動中
        // ============================
        private void UpdateMonitorMrState(VdaStateMessage state, bool online)
        {
            var buffer = mrControl1.Buffer;
            var loaded = new List<int>();
            var unknown = new List<int>();
            for (int slot = 1; slot <= MR_Buffer.SlotCount; slot++)
            {
                var slotState = buffer.GetState(slot);
                if (slotState == MR_Buffer.BufferState.Loaded) loaded.Add(slot);
                else if (slotState == MR_Buffer.BufferState.Unknown) unknown.Add(slot);
            }
            if (loaded.Count > 0) SetMonState(lblMonFeederValue, "有 (Slot " + string.Join(", ", loaded) + ")", MonBackOn);
            else if (unknown.Count > 0) SetMonState(lblMonFeederValue, "未知 (Slot " + string.Join(", ", unknown) + ")", MonBackWarn);
            else SetMonState(lblMonFeederValue, "無", MonBackOff);

            Image image = loaded.Count > 0 && _monImageFeeder != null ? _monImageFeeder : _monImage;
            if (picMonitorRobot.Image != image) picMonitorRobot.Image = image;

            var ur = mrControl1.UR;
            string action = ur.CurrentAction;
            if (!ur.Connect) SetMonState(lblMonArmValue, "未連線", MonBackNg);
            else if (ur.Busy) SetMonState(lblMonArmValue, string.IsNullOrEmpty(action) || action == "Idle" ? "動作中" : "動作中：" + action, MonBackBusy);
            else SetMonState(lblMonArmValue, "待命", MonBackOff);

            if (state == null) SetMonState(lblMonMoveValue, "-", MonBackNone);
            else if (!online) SetMonState(lblMonMoveValue, "離線", MonBackNone);
            else if (mrControl1.IsMoving) SetMonState(lblMonMoveValue, "移動中", MonBackBusy);
            else if (state.paused) SetMonState(lblMonMoveValue, "暫停", MonBackWarn);
            else SetMonState(lblMonMoveValue, "停止", MonBackOff);
        }

        private void UpdateMonitorBattery(BatteryState battery, bool online)
        {
            string title = _monBatteryTitle;
            int value = 0;
            if (battery == null) SetOp(lblBatteryPercent, "-", Color.Gray);
            else
            {
                double charge = battery.batteryCharge;
                value = (int)Math.Round(Math.Max(0, Math.Min(100, charge)));
                SetOp(lblBatteryPercent, $"{charge:F1} %",
                    !online ? Color.Gray : charge < 20 ? Color.OrangeRed : charge < 50 ? OpColorWarn : OpColorOk);
                if (battery.charging) title += "  ● Charging";
                if (!online) title += "  (MR 離線，最後回報值)";
            }
            if (progressBattery.Value != value) progressBattery.Value = value;
            if (gbBattery.Text != title) gbBattery.Text = title;
            if (_monChargingLabel != null)
            {
                int titleWidth = TextRenderer.MeasureText(_monBatteryTitle + "  ", gbBattery.Font,
                    Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                _monChargingLabel.Location = new Point(gbBattery.Left + 8 + titleWidth, gbBattery.Top);
                _monChargingLabel.Visible = battery != null && battery.charging;
            }
        }

        // ============================
        // Status：Robot State / Location / Speed (MR VDA State)
        // ============================
        private void UpdateMonitorStatus(VdaStateMessage state, bool online)
        {
            if (state == null)
            {
                bool mqtt = mrControl1.IsConnected;
                SetOp(lblStatusValue, mqtt ? "尚未收到 MR State" : "MQTT 未連線", mqtt ? Color.Gray : OpColorNg);
                SetOp(lblCurrentLocationValue, "-", OpColorText);
                SetOp(lblSpeedValue, "-", OpColorText);
                return;
            }

            string mode = state.operatingMode + " / " + (state.paused ? "Paused" : state.driving ? "Driving" : "Idle");
            string eStop = state.safetyState?.eStop;
            bool stopped = !string.IsNullOrEmpty(eStop) && !string.Equals(eStop, "NONE", StringComparison.OrdinalIgnoreCase);
            if (!online) SetOp(lblStatusValue, "MR 離線 (最後回報：" + mode + ")", Color.Gray);
            else if (stopped) SetOp(lblStatusValue, "E-STOP (" + eStop + ")", OpColorNg);
            else SetOp(lblStatusValue, mode, state.paused ? OpColorWarn : state.driving ? Color.DodgerBlue : OpColorOk);

            Color color = online ? OpColorText : Color.Gray;
            var pose = state.agvPosition;
            string location = string.IsNullOrEmpty(state.lastNodeId) ? "" : state.lastNodeId;
            if (pose != null)
                location += (location.Length > 0 ? "  " : "") + $"(X {pose.x:F2} m, Y {pose.y:F2} m, θ {pose.theta * 180.0 / Math.PI:F1}°)";
            SetOp(lblCurrentLocationValue, location.Length > 0 ? location : "-", color);

            var velocity = state.velocity;
            SetOp(lblSpeedValue, velocity == null ? "-" : $"{Math.Sqrt(velocity.vx * velocity.vx + velocity.vy * velocity.vy):F2} m/s", color);
        }

        // ============================
        // AGVMap 路徑計算結果
        // ============================
        private void SetMonitorRoute(MapRouteData route, bool dispatched)
        {
            if (route == null || !route.Success) return;
            _monRoute = new MonRoute { Route = route, Dispatched = dispatched };
            _monRouteError = null;
        }

        private void UpdateMonitorRoute()
        {
            var lines = BuildMonitorRouteLines();
            string text = string.Join("\n", lines);
            if (text == _monRouteShown) return;
            _monRouteShown = text;
            lstPlannedRoute.BeginUpdate();
            lstPlannedRoute.Items.Clear();
            lstPlannedRoute.Items.AddRange(lines.ToArray());
            lstPlannedRoute.EndUpdate();
        }

        private List<string> BuildMonitorRouteLines()
        {
            var lines = new List<string>();
            string error = _monRouteError;
            var shown = _monRoute;
            if (error != null) lines.Add("[AGVMap 錯誤] " + error);
            if (shown == null)
            {
                if (error == null) lines.Add("尚無路徑計算結果");
                return lines;
            }
            if (error != null)
            {
                lines.Add(MonRouteSeparator);
                lines.Add("上一筆成功路徑：");
            }

            var route = shown.Route;
            var coords = route.PathCoordinates;
            int count = coords == null ? 0 : coords.Count;
            double distance = 0;
            for (int i = 1; i < count; i++)
            {
                double dx = coords[i].X - coords[i - 1].X, dy = coords[i].Y - coords[i - 1].Y;
                distance += Math.Sqrt(dx * dx + dy * dy);
            }
            lines.Add($"狀態　　：{(shown.Dispatched ? "已派送給 MR" : "已規劃 (未派送)")}");
            lines.Add($"規劃時間：{route.PlanTime:HH:mm:ss}");
            lines.Add($"路徑　　：{route.StartName ?? "-"} → {route.EndName ?? "-"}");
            lines.Add($"總距離　：{distance * agvMapControl1.MetersPerPixel:F2} m");
            lines.Add($"節點數　：{count}");
            lines.Add($"終點動作：{route.FinalMove}");
            return lines;
        }
    }
}
