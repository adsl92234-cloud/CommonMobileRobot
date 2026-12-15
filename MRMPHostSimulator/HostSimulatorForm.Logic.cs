using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using Newtonsoft.Json.Linq;
using Formatting = Newtonsoft.Json.Formatting;

namespace MRMPHostSimulator
{
    public partial class HostSimulatorForm
    {
        private const string AllMissions = "(全部)";
        private static string SettingFile { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Setting.xml"); } }
        private static string ScenarioDir { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Scenarios"); } }

        private void InitLogic()
        {
            // 預設值：To MRMP Sample LogV2.txt 的 4 筆 TRANSFER_SWAP
            SetTransfer(0, "CARRIER-0001", "FEEDER-0001", "LOHBM1", "LWDA77", "2", "1");
            SetTransfer(1, "CARRIER-0002", "FEEDER-0002", "LOHBM1", "LWDA77", "3", "2");
            SetTransfer(2, "CARRIER-0003", "FEEDER-0003", "LWDA77", "LOHBM1", "3", "4");
            SetTransfer(3, "CARRIER-0004", "FEEDER-0004", "LWDA77", "LOHBM1", "4", "7");
            LoadSettings();
            ApplySwapForm();
            LoadScenarioList();
            cboFilter.Items.Add(AllMissions);
            cboFilter.SelectedIndex = 0;

            btnConnect.Click += async (s, e) => await ToggleConnectAsync();
            btnDispatch.Click += async (s, e) => await DispatchAsync();
            btnApplyForm.Click += (s, e) => ApplySwapForm();
            for (int i = 1; i < TransferRows; i++)
            {
                int row = i;
                chkRow[row].CheckedChanged += (s, e) => { txtMaterial[row].Enabled = txtFeeder[row].Enabled = txtMaterialType[row].Enabled = cboSource[row].Enabled = cboDest[row].Enabled = txtSourcePort[row].Enabled = txtTargetPort[row].Enabled = chkRow[row].Checked; };
                txtMaterial[row].Enabled = txtFeeder[row].Enabled = txtMaterialType[row].Enabled = cboSource[row].Enabled = cboDest[row].Enabled = txtSourcePort[row].Enabled = txtTargetPort[row].Enabled = chkRow[row].Checked;
            }
            cboScenario.SelectedIndexChanged += (s, e) => LoadMissionList();
            btnLoadMission.Click += (s, e) => LoadScenarioMission();
            btnBatch.Click += async (s, e) => await RunBatchAsync();
            cboFilter.SelectedIndexChanged += (s, e) => { RebuildTimeline(); _mdDirty = true; };
            chkPeriodic.CheckedChanged += (s, e) => RebuildTimeline();
            chkSpec.CheckedChanged += (s, e) => { RebuildTimeline(); ShowDetail(); _mdDirty = true; };
            lvTimeline.SelectedIndexChanged += (s, e) => { ShowDetail(); _mdDirty = true; };
            btnClear.Click += (s, e) => { _entries.Clear(); _traces.Clear(); cboFilter.Items.Clear(); cboFilter.Items.Add(AllMissions); cboFilter.SelectedIndex = 0; txtDetail.Clear(); txtMd.Clear(); };
            btnCopyMd.Click += (s, e) => { var t = CurrentTrace(); if (t != null) Clipboard.SetText(MdLogWriter.Build(t, chkSpec.Checked)); };
            btnSaveMd.Click += (s, e) => SaveMdAs();
            uiTimer.Tick += (s, e) => RefreshMd();
            uiTimer.Start();

            _session.Log += AddLog;
            _session.ConnectionChanged += connected => OnUi(UpdateConnection);
            _session.MissionStarted += trace => OnUi(() => { _traces.Add(trace); cboFilter.Items.Add(trace.MissionId + "  [" + trace.RequestId + "]"); });
            _session.EntryAdded += entry => OnUi(() => { _entries.Add(entry); if (IsShown(entry)) AddRow(entry); _mdDirty = true; });
            _session.MissionFinished += trace => OnUi(() => OnMissionFinished(trace));
            FormClosing += (s, e) => { SaveSettings(); if (_batchCancel != null) _batchCancel.Cancel(); _session.Dispose(); };
            UpdateConnection();
        }

        //===== 設定 =====
        /// <summary>優先讀本程式的 Setting.xml (Setting/MRMPHost)，沒有則沿用主程式 bin\Debug\Setting.xml 的 Setting/MRMP</summary>
        private void LoadSettings()
        {
            string[][] sources =
            {
                new[] { SettingFile, "Setting/MRMPHost/" },
                new[] { Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CommonMobileRobot\bin\Debug\Setting.xml")), "Setting/MRMP/" }
            };
            foreach (var source in sources)
            {
                if (!File.Exists(source[0])) continue;
                try
                {
                    var doc = new XmlDocument();
                    doc.Load(source[0]);
                    if (doc.SelectSingleNode(source[1].TrimEnd('/')) == null) continue;
                    Func<string, string> read = key => { var node = doc.SelectSingleNode(source[1] + key) as XmlElement; return node == null ? null : node.GetAttribute("value"); };
                    int port;
                    if (!string.IsNullOrEmpty(read("Broker"))) txtBroker.Text = read("Broker");
                    if (int.TryParse(read("Port"), out port) && port >= 1 && port <= 65535) numPort.Value = port;
                    if (!string.IsNullOrEmpty(read("TopicRoot"))) txtRoot.Text = read("TopicRoot");
                    if (!string.IsNullOrEmpty(read("RobotId"))) txtRobotId.Text = read("RobotId");
                    if (read("MissionId") != null) txtMissionId.Text = read("MissionId");
                    if (read("JobId") != null) txtJobId.Text = read("JobId");
                    AddLog("讀取設定 " + source[0]);
                    return;
                }
                catch (Exception ex) { AddLog("讀取 " + source[0] + " 失敗：" + ex.Message); }
            }
        }

        private void SaveSettings()
        {
            try
            {
                var doc = new XmlDocument();
                var host = doc.AppendChild(doc.CreateElement("Setting")).AppendChild(doc.CreateElement("MRMPHost"));
                Action<string, string> write = (key, value) => { var node = doc.CreateElement(key); node.SetAttribute("value", value); host.AppendChild(node); };
                write("Broker", txtBroker.Text.Trim());
                write("Port", ((int)numPort.Value).ToString());
                write("TopicRoot", txtRoot.Text.Trim());
                write("RobotId", txtRobotId.Text.Trim());
                write("MissionId", txtMissionId.Text.Trim());
                write("JobId", txtJobId.Text.Trim());
                doc.Save(SettingFile);
            }
            catch (Exception ex) { AddLog("儲存 Setting.xml 失敗：" + ex.Message); }
        }

        //===== 連線 =====
        private async Task ToggleConnectAsync()
        {
            btnConnect.Enabled = false;
            try
            {
                if (_session.IsConnected) await _session.DisconnectAsync();
                else
                {
                    await _session.ConnectAsync(txtBroker.Text.Trim(), (int)numPort.Value, txtRoot.Text.Trim(), txtRobotId.Text.Trim());
                    SaveSettings();
                }
            }
            catch (Exception ex) { AddLog("連線失敗：" + ex.Message); }
            btnConnect.Enabled = true;
            UpdateConnection();
        }

        private void UpdateConnection()
        {
            bool connected = _session.IsConnected;
            lblConn.Text = connected ? "已連線 " + _session.BaseTopic : "未連線";
            lblConn.BackColor = connected ? Color.LightGreen : Color.LightPink;
            btnConnect.Text = connected ? "中斷" : "連線";
            txtBroker.Enabled = numPort.Enabled = txtRoot.Enabled = txtRobotId.Enabled = !connected;
            btnDispatch.Enabled = btnBatch.Enabled = connected;
        }

        //===== 下發內容 =====
        private void SetTransfer(int i, string material, string feeder, string source, string dest, string sourcePort, string targetPort)
        {
            txtMaterial[i].Text = material; txtFeeder[i].Text = feeder; cboSource[i].Text = source; cboDest[i].Text = dest;
            txtSourcePort[i].Text = sourcePort; txtTargetPort[i].Text = targetPort;
        }

        private static string Location(string station, string port)
        {
            station = station.Trim(); port = port.Trim();
            return port == "" ? station : station + "_" + port;
        }

        private void ApplySwapForm()
        {
            var info = new JArray();
            for (int i = 0; i < TransferRows; i++)
            {
                if (!chkRow[i].Checked) continue;
                var transfer = new JObject
                {
                    ["carrier_id"] = txtMaterial[i].Text.Trim(),
                    ["carrier_info"] = new JObject { ["feeder_id"] = txtFeeder[i].Text.Trim(), ["material_type"] = txtMaterialType[i].Text.Trim() }
                };
                transfer["source"] = Location(cboSource[i].Text, txtSourcePort[i].Text);
                transfer["dest"] = Location(cboDest[i].Text, txtTargetPort[i].Text);
                info.Add(transfer);
            }
            var plan = new JArray { new JObject { ["type"] = "action", ["value"] = "TRANSFER_SWAP", ["parameters"] = new JObject { ["transfer_info"] = info } } };
            SetBody(new JObject { ["command_type"] = "MissionByPlan", ["mission_id"] = txtMissionId.Text.Trim(), ["mission_plan"] = plan });
        }

        private void SetBody(JObject body)
        {
            txtBody.Text = body.ToString(Formatting.Indented);
        }

        private async Task DispatchAsync()
        {
            JObject body;
            try { body = JObject.Parse(txtBody.Text); }
            catch (Exception ex) { MessageBox.Show(this, "下發內容不是合法的 JSON：\r\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string missionId = txtMissionId.Text.Trim();
            if (missionId == "") missionId = (string)body["mission_id"] ?? "";
            body["mission_id"] = missionId.Replace("{ts}", stamp);
            try
            {
                var trace = await _session.DispatchAsync(body, txtJobId.Text.Trim().Replace("{ts}", stamp));
                AddLog("派送 " + trace.MissionId + " (" + trace.RequestId + ")");
            }
            catch (Exception ex) { AddLog("派送失敗：" + ex.Message); UpdateConnection(); }
        }

        //===== 腳本 =====
        private void LoadScenarioList()
        {
            cboScenario.Items.Clear();
            if (Directory.Exists(ScenarioDir))
                foreach (string file in Directory.GetFiles(ScenarioDir, "*.json")) cboScenario.Items.Add(Path.GetFileName(file));
            if (cboScenario.Items.Count == 0) return;
            int index = cboScenario.Items.IndexOf("transfer_swap.json");
            cboScenario.SelectedIndex = Math.Max(0, index);
            LoadMissionList();
        }

        private JObject ReadScenario()
        {
            if (cboScenario.SelectedItem == null) return null;
            try { return JObject.Parse(File.ReadAllText(Path.Combine(ScenarioDir, (string)cboScenario.SelectedItem), Encoding.UTF8)); }
            catch (Exception ex) { AddLog("讀取腳本失敗：" + ex.Message); return null; }
        }

        private void LoadMissionList()
        {
            cboMission.Items.Clear();
            var scenario = ReadScenario();
            if (scenario == null) return;
            foreach (var m in scenario["missions"] as JArray ?? new JArray()) cboMission.Items.Add(ScenarioRunner.Str(m["name"], "(未命名)"));
            if (cboMission.Items.Count > 0) cboMission.SelectedIndex = 0;
        }

        private void LoadScenarioMission()
        {
            var scenario = ReadScenario();
            var missions = scenario == null ? null : scenario["missions"] as JArray;
            if (missions == null || cboMission.SelectedIndex < 0 || cboMission.SelectedIndex >= missions.Count) return;
            var mission = missions[cboMission.SelectedIndex];
            txtMissionId.Text = ScenarioRunner.Str(mission["mission_id"], "m-{ts}");
            SetBody(ScenarioRunner.BuildBody(txtMissionId.Text, mission));
        }

        private async Task RunBatchAsync()
        {
            if (_batchCancel != null) { _batchCancel.Cancel(); return; }
            var scenario = ReadScenario();
            if (scenario == null) return;
            _batchCancel = new CancellationTokenSource();
            btnBatch.Text = "停止批次";
            tabs.SelectedTab = tabLog;
            AddLog("批次執行 " + cboScenario.SelectedItem);
            try { await ScenarioRunner.RunAsync(_session, scenario, AddLog, _batchCancel.Token); }
            catch (OperationCanceledException) { AddLog("批次已停止"); }
            catch (Exception ex) { AddLog("批次失敗：" + ex.Message); }
            _batchCancel = null;
            btnBatch.Text = "批次執行整份腳本";
            UpdateConnection();
        }

        //===== 紀錄顯示 =====
        private MissionTrace FilterTrace { get { return cboFilter.SelectedIndex > 0 && cboFilter.SelectedIndex <= _traces.Count ? _traces[cboFilter.SelectedIndex - 1] : null; } }

        /// <summary>md 分頁顯示的 Mission：篩選的 → 選取列的 → 最後派送的</summary>
        private MissionTrace CurrentTrace()
        {
            if (FilterTrace != null) return FilterTrace;
            if (lvTimeline.SelectedItems.Count > 0 && ((TraceEntry)lvTimeline.SelectedItems[0].Tag).Trace != null) return ((TraceEntry)lvTimeline.SelectedItems[0].Tag).Trace;
            return _traces.Count > 0 ? _traces[_traces.Count - 1] : null;
        }

        private bool IsShown(TraceEntry e)
        {
            if (!chkPeriodic.Checked && (e.Kind == EntryKind.Location || e.Kind == EntryKind.Battery)) return false;
            return FilterTrace == null || e.Trace == FilterTrace;
        }

        private void RebuildTimeline()
        {
            lvTimeline.BeginUpdate();
            lvTimeline.Items.Clear();
            foreach (var e in _entries) if (IsShown(e)) AddRow(e, false);
            lvTimeline.EndUpdate();
            if (chkAutoScroll.Checked && lvTimeline.Items.Count > 0) lvTimeline.Items[lvTimeline.Items.Count - 1].EnsureVisible();
        }

        private void AddRow(TraceEntry e, bool follow = true)
        {
            // 只長度超過 ListView 單格上限時截斷，完整內容在「訊息內容」分頁
            string json = e.Payload.Length > 250 ? e.Payload.Substring(0, 250) + "..." : e.Payload;
            string topic = e.Topic.StartsWith(_session.BaseTopic + "/", StringComparison.Ordinal) ? e.Topic.Substring(_session.BaseTopic.Length + 1) : e.Topic;
            var item = new ListViewItem(new[]
            {
                e.Time.ToString("HH:mm:ss.fff"), e.Seq > 0 ? e.Seq.ToString() : "", e.T.HasValue ? e.T.Value.ToString("0.0") : "",
                e.KindText, e.Summary, chkSpec.Checked && e.Kind != EntryKind.Command ? e.CheckText : "", topic, json, e.MissionId
            }) { Tag = e };
            if (e.Kind == EntryKind.Command) item.BackColor = Color.FromArgb(220, 235, 250);
            else if (chkSpec.Checked && e.FailCount > 0) item.BackColor = Color.FromArgb(255, 222, 222);
            else if (chkSpec.Checked && e.WarnCount > 0) item.BackColor = Color.FromArgb(255, 248, 205);

            // 自動捲動時，若未選取或正選著最後一列，就跟著選到最新一則，讓「訊息內容」隨時顯示最新的 Topic 與 JSON
            int count = lvTimeline.Items.Count;
            bool tail = lvTimeline.SelectedIndices.Count == 0 || lvTimeline.SelectedIndices[0] == count - 1;
            lvTimeline.Items.Add(item);
            if (!follow || !chkAutoScroll.Checked) return;
            if (tail) item.Selected = true;
            item.EnsureVisible();
        }

        private void ShowDetail()
        {
            if (lvTimeline.SelectedItems.Count == 0) return;
            var e = (TraceEntry)lvTimeline.SelectedItems[0].Tag;
            var sb = new StringBuilder();
            sb.AppendLine((e.Seq > 0 ? "#" + e.Seq + " " : "") + e.KindText + "  " + e.Time.ToString("HH:mm:ss.fff") + (e.T.HasValue ? "  T=" + e.T.Value.ToString("0.0") + "s" : ""));
            sb.AppendLine("Topic: " + e.Topic);
            if (!string.IsNullOrEmpty(e.ResponseTopic)) sb.AppendLine("Response Topic: " + e.ResponseTopic);
            sb.AppendLine("User Properties:");
            foreach (var kv in e.UserProperties) sb.AppendLine("  " + kv.Key + " = " + kv.Value);
            sb.AppendLine("Payload:");
            sb.AppendLine(e.Json != null ? e.Json.ToString(Formatting.Indented) : e.Payload);
            if (chkSpec.Checked && e.Kind != EntryKind.Command)
            {
                sb.AppendLine();
                sb.AppendLine("規格檢查: " + e.CheckText);
                foreach (var issue in e.Issues) sb.AppendLine("  [" + (issue.Warn ? "提示" : "不符") + "] " + issue.Text);
            }
            txtDetail.Text = sb.ToString();
        }

        private void RefreshMd()
        {
            if (!_mdDirty || tabs.SelectedTab != tabMd) return;
            _mdDirty = false;
            var trace = CurrentTrace();
            string text = trace == null ? "" : MdLogWriter.Build(trace, chkSpec.Checked);
            if (text != txtMd.Text) txtMd.Text = text;
        }

        private void OnMissionFinished(MissionTrace trace)
        {
            int fail, warn;
            trace.CountIssues(out fail, out warn);
            string saved;
            try { saved = "，md 紀錄 " + MdLogWriter.Save(trace, Program.LogDir, true); }
            catch (Exception ex) { saved = "，md 紀錄寫入失敗：" + ex.Message; }
            AddLog("Mission " + trace.MissionId + " " + trace.ResultText + "，Report " + trace.ReportCount + " 則，規格不符 " + fail + " 項、提示 " + warn + " 項" + saved);
        }

        private void SaveMdAs()
        {
            var trace = CurrentTrace();
            if (trace == null) return;
            using (var dialog = new SaveFileDialog { Filter = "Markdown (*.md)|*.md", FileName = trace.MissionId + ".md" })
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    File.WriteAllText(dialog.FileName, MdLogWriter.Build(trace, chkSpec.Checked), new UTF8Encoding(true));
        }

        private void AddLog(string message)
        {
            OnUi(() =>
            {
                string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + message;
                lstLog.Items.Add(line);
                if (lstLog.Items.Count > 2000) lstLog.Items.RemoveAt(0);
                lstLog.TopIndex = lstLog.Items.Count - 1;
                lblStatus.Text = line;
            });
        }

        /// <summary>MQTT 回呼在背景執行緒，統一轉回 UI 執行緒</summary>
        private void OnUi(Action action)
        {
            if (IsDisposed) return;
            if (!IsHandleCreated || !InvokeRequired) { action(); return; }
            try { BeginInvoke(action); } catch (ObjectDisposedException) { } catch (InvalidOperationException) { }
        }
    }
}
