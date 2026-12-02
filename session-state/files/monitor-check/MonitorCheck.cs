using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AGVMap;
using AML;
using MobileRobot;

internal static class MonitorCheck
{
    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static int _fail;

    private static T Field<T>(object target, string name)
    {
        var field = target.GetType().GetField(name, Any);
        if (field == null) throw new Exception("field not found: " + name);
        return (T)field.GetValue(target);
    }

    private static void SetField(object target, string name, object value)
    {
        target.GetType().GetField(name, Any).SetValue(target, value);
    }

    private static object Call(object target, string name, params object[] args)
    {
        var method = target.GetType().GetMethod(name, Any);
        if (method == null) throw new Exception("method not found: " + name);
        return method.Invoke(target, args);
    }

    private static void Check(string name, bool ok, string detail = null)
    {
        Console.WriteLine((ok ? "PASS  " : "FAIL  ") + name + (detail == null ? "" : "  => " + detail));
        if (!ok) _fail++;
    }

    private static void SetSetting(string key, string value)
    {
        var xml = new XmlDocument { PreserveWhitespace = true };
        xml.Load("Setting.xml");
        ((XmlElement)xml.SelectSingleNode("Setting/Form1/" + key)).SetAttribute("value", value);
        xml.Save("Setting.xml");
    }

    private static UI NewUi(out AML_LogTab log)
    {
        var ui = new UI();
        log = Field<AML_LogTab>(ui, "Log");
        log.Initial(false, true, Path.Combine(Environment.CurrentDirectory, "logs"), 300, 30);
        return ui;
    }

    [STAThread]
    private static int Main()
    {
        MQTTnet.Server.MqttServer server = null;
        AML.MqttClient client = null;
        try
        {
            Application.EnableVisualStyles();
            AML_LogTab log;

            // ---------- 圖片未設定 / 檔案不存在 ----------
            SetSetting("MonitorImage", "");
            SetSetting("MonitorImageFeeder", "NotExist.png");
            var empty = NewUi(out log);
            var emptyPic = Field<PictureBox>(empty, "picMonitorRobot");
            Call(empty, "InitialMonitorPage");
            Check("圖片：未設定 / 檔案不存在不丟例外，Image 為 null", emptyPic.Image == null);
            using (var bitmap = new Bitmap(emptyPic.Width, emptyPic.Height))
            {
                emptyPic.DrawToBitmap(bitmap, new Rectangle(Point.Empty, emptyPic.Size));
                int dark = 0;
                for (int y = 300; y < 400; y++)
                    for (int x = 100; x < 800; x++)
                    {
                        var c = bitmap.GetPixel(x, y);
                        if (c.R < 200 && c.G < 200 && c.B < 200) dark++;
                    }
                Check("圖片：未設定時畫出提示文字", dark > 200, "深色像素 " + dark);
            }
            empty.Dispose();

            // ---------- 正常設定：絕對路徑 + 相對路徑 ----------
            SetSetting("MonitorImage", Path.Combine(Environment.CurrentDirectory, "MR.png"));
            SetSetting("MonitorImageFeeder", "MR_Feeder.png");
            var ui = NewUi(out log);
            var map = Field<AGVMapControl>(ui, "agvMapControl1");
            var mr = Field<MRControl>(ui, "mrControl1");
            var list = Field<ListBox>(ui, "lstPlannedRoute");
            var bar = Field<ProgressBar>(ui, "progressBattery");
            var percent = Field<Label>(ui, "lblBatteryPercent");
            var group = Field<GroupBox>(ui, "gbBattery");
            var pic = Field<PictureBox>(ui, "picMonitorRobot");
            var feeder = Field<Label>(ui, "lblMonFeederValue");
            var arm = Field<Label>(ui, "lblMonArmValue");
            var move = Field<Label>(ui, "lblMonMoveValue");
            var status = Field<Label>(ui, "lblStatusValue");
            var location = Field<Label>(ui, "lblCurrentLocationValue");
            var speed = Field<Label>(ui, "lblSpeedValue");
            var statePanel = Field<Panel>(ui, "panelMonitorState");
            var pageMon = Field<TabPage>(ui, "PageMon");
            Func<string[]> lines = () => list.Items.Cast<object>().Select(o => o.ToString()).ToArray();
            Action refresh = () => Call(ui, "RefreshMonitorPage");
            Action<string> dump = title => { Console.WriteLine("---- " + title); foreach (var l in lines()) Console.WriteLine("   | " + l); };
            Func<Label, string> show = l => "'" + l.Text + "' " + (l.BackColor.IsNamedColor ? l.BackColor.Name : l.BackColor.ToString()) + "/" + l.ForeColor.Name;

            // ---------- Designer ----------
            Check("左側 PictureBox + 狀態列都在 PageMon 且不重疊、不超出", pic.Parent == pageMon && statePanel.Parent == pageMon
                && !pic.Bounds.IntersectsWith(statePanel.Bounds) && statePanel.Bottom <= pageMon.Height && pic.SizeMode == PictureBoxSizeMode.Zoom,
                pic.Bounds + " / " + statePanel.Bounds + " / page " + pageMon.Size);
            Check("狀態列與右側面板不重疊", !statePanel.Bounds.IntersectsWith(Field<Panel>(ui, "panelMonitorStatus").Bounds));
            bool inside = true;
            foreach (Control c in statePanel.Controls) inside &= statePanel.ClientRectangle.Contains(c.Bounds);
            Check("狀態標籤皆在狀態列範圍內且互不重疊", inside && statePanel.Controls.Count == 6
                && !statePanel.Controls.Cast<Control>().Any(a => statePanel.Controls.Cast<Control>().Any(b => a != b && a.Bounds.IntersectsWith(b.Bounds))));
            Check("Designer 預設無假資料", bar.Value == 0 && percent.Text == "-" && status.Text == "-" && location.Text == "-" && speed.Text == "-" && list.Items.Count == 0,
                $"{bar.Value}/{percent.Text}/{status.Text}/{location.Text}/{speed.Text}/{list.Items.Count}");
            foreach (var l in new[] { status, location, speed })
                Check("Status 欄位不超出 GroupBox：" + l.Name, l.Right <= l.Parent.ClientSize.Width, l.Bounds.ToString());
            string baseTitle = group.Text;

            // ---------- 初始狀態 ----------
            mr.Buffer.Initial();
            Call(ui, "InitialMonitorPage");
            var imageBase = Field<Image>(ui, "_monImage");
            var imageFeeder = Field<Image>(ui, "_monImageFeeder");
            Check("圖片：兩張都載入 (絕對 / 相對路徑)", imageBase != null && imageFeeder != null && imageBase != imageFeeder);
            using (var probe = File.Open("MR.png", FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
            using (var probe = File.Open("MR_Feeder.png", FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
            Check("圖片：載入後不鎖檔", true);
            Check("啟動：Feeder 帳籍未知 → 顯示未知，圖片為無 Feeder", feeder.Text == "未知 (Slot 1, 2, 3, 4)" && feeder.BackColor == Color.LightYellow && pic.Image == imageBase, show(feeder));
            Check("啟動：手臂未連線", arm.Text == "未連線", show(arm));
            Check("啟動：無 State → 移動顯示 -", move.Text == "-" && move.BackColor == Color.Gainsboro, show(move));
            Check("啟動：Status = MQTT 未連線 / - / -", status.Text == "MQTT 未連線" && status.ForeColor == Color.Red && location.Text == "-" && speed.Text == "-", show(status));
            Check("啟動：電量 -", percent.Text == "-" && bar.Value == 0 && group.Text == baseTitle);
            Check("啟動：無路徑提示", lines().SequenceEqual(new[] { "尚無路徑計算結果" }));

            // ---------- 1. MR 上有沒有 Feeder ----------
            for (int slot = 1; slot <= MR_Buffer.SlotCount; slot++) mr.Buffer.SetState(slot, MR_Buffer.BufferState.Empty, "test");
            refresh();
            Check("Feeder：全空 → 無，圖片為無 Feeder", feeder.Text == "無" && feeder.BackColor == Color.White && pic.Image == imageBase, show(feeder));
            mr.Buffer.SetState(3, MR_Buffer.BufferState.Loaded, "test");
            refresh();
            Check("Feeder：Slot 3 有 → 有 (Slot 3)，圖片切換為有 Feeder", feeder.Text == "有 (Slot 3)" && feeder.BackColor == Color.LightGreen && pic.Image == imageFeeder, show(feeder));
            mr.Buffer.SetState(1, MR_Buffer.BufferState.Loaded, "test");
            mr.Buffer.SetState(2, MR_Buffer.BufferState.Unknown, "test");
            refresh();
            Check("Feeder：Slot 1、3 有 (另有未知) → 有 (Slot 1, 3)", feeder.Text == "有 (Slot 1, 3)" && pic.Image == imageFeeder, show(feeder));
            mr.Buffer.SetState(1, MR_Buffer.BufferState.Empty, "test");
            mr.Buffer.SetState(3, MR_Buffer.BufferState.Empty, "test");
            refresh();
            Check("Feeder：無 Loaded 但 Slot 2 未知 → 未知 (Slot 2)，圖片切回", feeder.Text == "未知 (Slot 2)" && feeder.BackColor == Color.LightYellow && pic.Image == imageBase, show(feeder));
            mr.Buffer.SetState(2, MR_Buffer.BufferState.Empty, "test");
            refresh();
            Check("Feeder：取走後 → 無", feeder.Text == "無" && pic.Image == imageBase, show(feeder));

            // ---------- 2. MR Robot 有沒有在動作 ----------
            mr.UR.Connect = true;
            refresh();
            Check("手臂：已連線未動作 → 待命", arm.Text == "待命" && arm.BackColor == Color.White, show(arm));
            mr.UR.Busy = true;
            refresh();
            Check("手臂：Busy 但動作名稱仍為 Idle → 動作中", arm.Text == "動作中" && arm.BackColor == Color.LightSkyBlue, show(arm));
            mr.UR.CurrentAction = "Get Start";
            refresh();
            Check("手臂：Busy → 動作中：Get Start", arm.Text == "動作中：Get Start" && arm.BackColor == Color.LightSkyBlue, show(arm));
            mr.UR.Busy = false;
            mr.UR.CurrentAction = "Idle";
            refresh();
            Check("手臂：完成 → 待命", arm.Text == "待命", show(arm));
            mr.UR.Connect = false;
            refresh();
            Check("手臂：斷線 → 未連線", arm.Text == "未連線" && arm.BackColor != Color.White, show(arm));

            // ---------- 3. MR 有沒有在移動 + Status + 電量 ----------
            var stateProperty = typeof(MRControl).GetProperty("LastState", Any);
            Func<VdaStateMessage> idle = () => new VdaStateMessage
            {
                lastNodeId = "LWDA77",
                operatingMode = "AUTOMATIC",
                agvPosition = new AgvPosition { x = 9.504, y = 3.676, theta = -Math.PI / 2 },
                velocity = new VdaVelocity(),
                batteryState = new BatteryState { batteryCharge = 82.4, charging = true },
                safetyState = new SafetyState { eStop = "NONE" }
            };
            Action<VdaStateMessage> set = st => stateProperty.SetValue(mr, st, null);

            set(idle());
            refresh();
            Check("MQTT 未連線但有 State → 移動顯示離線、Status / 電量灰色標示離線", move.Text == "離線" && status.Text == "MR 離線 (最後回報：AUTOMATIC / Idle)" && status.ForeColor == Color.Gray
                && location.ForeColor == Color.Gray && percent.ForeColor == Color.Gray && group.Text.Contains("離線"), show(move) + " | " + show(status) + " | '" + group.Text + "'");

            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            var options = new MQTTnet.Server.MqttServerOptionsBuilder().WithDefaultEndpoint()
                .WithDefaultEndpointBoundIPAddress(IPAddress.Loopback).WithDefaultEndpointBoundIPV6Address(IPAddress.IPv6None).WithDefaultEndpointPort(port).Build();
            server = new MQTTnet.MqttFactory().CreateMqttServer(options);
            Task.Run(() => server.StartAsync()).GetAwaiter().GetResult();
            client = new AML.MqttClient { AutoReconnect = false };
            bool connected = Task.Run(() => client.ConnectAsync("127.0.0.1", port, "monitor-check")).GetAwaiter().GetResult();
            SetField(mr, "mqttClient", client);
            Check("MR MQTT 已連線 (loopback 測試 broker)", connected && mr.IsConnected);

            refresh();
            Check("靜止：移動=停止", move.Text == "停止" && move.BackColor == Color.White && !mr.IsMoving, show(move));
            Check("靜止：Robot State = AUTOMATIC / Idle (綠)", status.Text == "AUTOMATIC / Idle" && status.ForeColor == Color.ForestGreen, show(status));
            Check("Location = 節點 + 座標 + 角度", location.Text == "LWDA77  (X 9.50 m, Y 3.68 m, θ -90.0°)" && location.ForeColor == SystemColors.ControlText, show(location));
            Check("Speed = 0.00 m/s", speed.Text == "0.00 m/s", show(speed));
            Check("電量：82.4% 充電中 (綠)", percent.Text == "82.4 %" && percent.ForeColor == Color.ForestGreen && bar.Value == 82 && group.Text == baseTitle + "  ● Charging",
                show(percent) + " " + bar.Value + " '" + group.Text + "'");

            var st1 = idle(); st1.driving = true; st1.velocity = new VdaVelocity { vx = 0.3, vy = 0.4 }; st1.batteryState = new BatteryState { batteryCharge = 35.26 };
            set(st1);
            refresh();
            Check("行駛：移動=移動中", move.Text == "移動中" && move.BackColor == Color.LightSkyBlue && mr.IsMoving, show(move));
            Check("行駛：Robot State = AUTOMATIC / Driving (藍)，Speed = 0.50 m/s", status.Text == "AUTOMATIC / Driving" && status.ForeColor == Color.DodgerBlue && speed.Text == "0.50 m/s",
                show(status) + " | " + show(speed));
            Check("電量：35.3% (橘)，無 Charging", percent.Text == "35.3 %" && percent.ForeColor == Color.DarkOrange && bar.Value == 35 && group.Text == baseTitle, show(percent));

            var st2 = idle(); st2.driving = false; st2.velocity = new VdaVelocity { vx = 0, vy = 0.12 }; st2.batteryState = new BatteryState { batteryCharge = 12 };
            set(st2);
            refresh();
            Check("driving=false 但有速度 (橫移 / Dock) → 仍判定移動中", move.Text == "移動中" && speed.Text == "0.12 m/s", show(move) + " | " + show(speed));
            Check("電量：12.0% (紅橘)", percent.Text == "12.0 %" && percent.ForeColor == Color.OrangeRed && bar.Value == 12, show(percent));

            var st3 = idle(); st3.driving = true; st3.velocity = null; st3.lastNodeId = ""; st3.batteryState = new BatteryState { batteryCharge = 130 };
            set(st3);
            refresh();
            Check("無 velocity 欄位：依 driving 判定移動中，Speed 顯示 -，Location 只有座標", move.Text == "移動中" && speed.Text == "-" && location.Text == "(X 9.50 m, Y 3.68 m, θ -90.0°)",
                show(move) + " | " + show(speed) + " | " + show(location));
            Check("電量異常值 >100 不丟例外", bar.Value == 100, percent.Text + " " + bar.Value);

            var st4 = idle(); st4.paused = true; st4.batteryState = null; st4.agvPosition = null;
            set(st4);
            refresh();
            Check("暫停：移動=暫停，Robot State = AUTOMATIC / Paused (橘)", move.Text == "暫停" && move.BackColor == Color.LightYellow && status.Text == "AUTOMATIC / Paused" && status.ForeColor == Color.DarkOrange,
                show(move) + " | " + show(status));
            Check("無 batteryState → 電量 -；無 agvPosition → Location 只有節點", percent.Text == "-" && bar.Value == 0 && location.Text == "LWDA77", show(percent) + " | " + show(location));

            var st5 = idle(); st5.safetyState = new SafetyState { eStop = "MANUAL" };
            set(st5);
            refresh();
            Check("eStop → Robot State = E-STOP (MANUAL) (紅)", status.Text == "E-STOP (MANUAL)" && status.ForeColor == Color.Red, show(status));

            set(idle());
            SetField(mr, "_hasConnectionState", true);
            SetField(mr, "_lastConnectionState", "CONNECTIONBROKEN");
            refresh();
            Check("MR connection=CONNECTIONBROKEN → 離線標示", move.Text == "離線" && status.ForeColor == Color.Gray && percent.ForeColor == Color.Gray, show(move) + " | " + show(status));
            SetField(mr, "_lastConnectionState", "ONLINE");
            refresh();
            Check("MR connection=ONLINE → 恢復", move.Text == "停止" && status.Text == "AUTOMATIC / Idle" && percent.ForeColor == Color.ForestGreen, show(move) + " | " + show(status));

            set(null);
            refresh();
            Check("State 清空 (MQTT 仍連線) → 尚未收到 MR State / -", status.Text == "尚未收到 MR State" && status.ForeColor == Color.Gray && move.Text == "-" && percent.Text == "-" && location.Text == "-" && speed.Text == "-",
                show(status) + " | " + show(move));

            // ---------- AGVMap 路徑摘要 ----------
            map.Initial();
            Check("地圖載入", map.IsMapLoaded, "MetersPerPixel=" + map.MetersPerPixel);
            var named = map.GetNamedPoints();
            MapRouteData route = null;
            MapPoint from = null, to = null;
            foreach (var a in named)
            {
                foreach (var b in named)
                {
                    if (a == b) continue;
                    double d = Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y)) * map.MetersPerPixel;
                    if (d < 3) continue;
                    var r = map.PlanFreeRoute(new List<RoutePoint>
                    {
                        new RoutePoint { X = a.X, Y = a.Y, IsCurrentPosition = true },
                        new RoutePoint { X = b.X, Y = b.Y, StationId = b.ID, Theta = b.Yaw }
                    }, false);
                    if (r != null && r.Success && r.PathCoordinates.Count >= 3) { route = r; from = a; to = b; break; }
                }
                if (route != null) break;
            }
            if (route == null) throw new Exception("找不到可規劃的站點組合");

            // 與 MRControl 實際送出 VDA Order 的換算 (ToVdaPosition) 累計距離比對
            mr.SetMapFrame(map.MetersPerPixel, map.MapMinX, map.MapMaxY);
            double vdaDistance = 0, px = 0, py = 0;
            for (int i = 0; i < route.PathCoordinates.Count; i++)
            {
                var vda = (VdaNodePosition)Call(mr, "ToVdaPosition", route.PathCoordinates[i], 0.0, map.MetersPerPixel);
                if (i > 0) vdaDistance += Math.Sqrt((vda.x - px) * (vda.x - px) + (vda.y - py) * (vda.y - py));
                px = vda.x; py = vda.y;
            }

            refresh();
            dump("規劃後 (未派送)");
            var shown = lines();
            Check("摘要共 6 行，無節點明細", shown.Length == 6, shown.Length.ToString());
            Check("狀態：已規劃 (未派送)", shown[0] == "狀態　　：已規劃 (未派送)", shown[0]);
            Check("規劃時間", shown[1] == "規劃時間：" + route.PlanTime.ToString("HH:mm:ss"), shown[1]);
            Check("路徑起訖", shown[2] == "路徑　　：" + route.StartName + " → " + route.EndName, shown[2]);
            double shownDistance = double.Parse(shown[3].Substring(shown[3].IndexOf('：') + 1).Replace(" m", ""));
            Check("總距離 (m) 與 VDA Order 節點累計一致", Math.Abs(shownDistance - vdaDistance) <= 0.011, shown[3] + "  VDA 累計 " + vdaDistance.ToString("F3"));
            Check("節點數", shown[4] == "節點數　：" + route.PathCoordinates.Count, shown[4]);
            Check("終點動作", shown[5] == "終點動作：None", shown[5]);

            route.EndName = "TEST_END";
            route.FinalMove = VdaFinalMoveType.TranslateKeepingYaw;
            map.ShowDispatchedRoute(route);
            refresh();
            dump("派送後");
            shown = lines();
            Check("派送後：已派送給 MR + 補上的 EndName / FinalMove", shown[0] == "狀態　　：已派送給 MR" && shown[2].EndsWith("→ TEST_END") && shown[5] == "終點動作：TranslateKeepingYaw",
                shown[0] + " | " + shown[2] + " | " + shown[5]);

            var bad = map.PlanFreeRoute(new List<RoutePoint>
            {
                new RoutePoint { X = from.X, Y = from.Y, IsCurrentPosition = true },
                new RoutePoint { X = -5000, Y = -5000 }
            }, false);
            refresh();
            dump("規劃失敗後");
            shown = lines();
            Check("規劃失敗：第一行為錯誤原因，下方保留上一筆成功路徑", !bad.Success && shown[0].StartsWith("[AGVMap 錯誤] ") && shown[0].Contains("路徑規劃失敗")
                && shown.Contains("上一筆成功路徑：") && shown.Contains("狀態　　：已派送給 MR"), shown[0]);

            var again = map.PlanFreeRoute(new List<RoutePoint>
            {
                new RoutePoint { X = from.X, Y = from.Y, IsCurrentPosition = true },
                new RoutePoint { X = to.X, Y = to.Y, StationId = to.ID, Theta = to.Yaw }
            }, false);
            refresh();
            Check("再次規劃成功後錯誤清除", again.Success && lines().Length == 6 && lines()[0] == "狀態　　：已規劃 (未派送)", lines()[0]);
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL  例外：" + (ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex));
            _fail++;
        }
        finally
        {
            try { if (client != null) client.Dispose(); } catch { }
            try { if (server != null) Task.Run(() => server.StopAsync(new MQTTnet.Server.MqttServerStopOptions())).GetAwaiter().GetResult(); } catch { }
        }
        Console.WriteLine(_fail == 0 ? "RESULT: ALL PASS" : "RESULT: " + _fail + " FAILED");
        return _fail == 0 ? 0 : 1;
    }
}
