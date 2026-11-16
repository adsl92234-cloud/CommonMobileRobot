using AML;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Diagnostics;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Net;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace AML
{
    public partial class MQTT : UserControl
    {
        private IMqttClient mqttClient;
        private List<JsonNode> rootNodes = new List<JsonNode>();
        private Dictionary<string, string> templates = new Dictionary<string, string>();
        private string templateFolder;
        private WT_MsgBox MsgBox = new WT_MsgBox();
        public event Action<string, string> OnMessageReceived; //new
        public bool IsConnected => mqttClient != null && mqttClient.IsConnected;

        public MQTT()
        {
            InitializeComponent();

            // 避免在 Visual Studio 設計工具預覽時執行初始化代碼導致報錯
            if (!DesignMode)
            {

            }
        }
        public void Initial()
        {
            cmbQosPub.SelectedIndex = 0;
            cmbQosSub.SelectedIndex = 0;



            templateFolder = Path.Combine(Application.StartupPath, "templates");
            if (!Directory.Exists(templateFolder))
                Directory.CreateDirectory(templateFolder);

            LoadTemplateList();
            RefreshTree();

            string LogFolder = XML.Read("Setting", "Setting/Form1/Logfolder", "D:\\AML");
            int LogCountLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));

            // 初始化 Log（不輸出Console, 輸出檔案, 路徑, 單檔行數上限, 資料夾數量上限）
            LogTab.Initial(false, true, LogFolder, LogCountLimit, LogFolderLimit);

            // 綁定事件：將 Log 輸出到 UI 上方的即時顯示區
            LogTab.OutputSystemLog += new AML_LogTab.SystemLogEvent(WriteTopLog);
        }
        // ==================== Log 處理 ====================
        private void AppendLog(string message)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action(() => AppendLog(message)));
                return;
            }

            // 寫入介面的 RichTextBox
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");

            // 同時寫入實體檔案 Log
            LogTab.WriteSystemLog("MQTT", message);
            rtbLog.ScrollToCaret();
        }


        private void WriteTopLog(DateTime Time, string SubTitle, string Description)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate () { WriteTopLog(Time, SubTitle, Description); }));
                return;
            }
            // 顯示在 rtbLog 上
            rtbLog.AppendText($"[{Time:HH:mm:ss}] [{SubTitle}] {Description}\n");
            rtbLog.ScrollToCaret();
        }

        // 為了相容原本程式碼中呼叫 Log() 的地方，將其導向至 AppendLog
        private void Log(string message)
        {
            AppendLog(message);
        }

        private void SetConnectedUI(bool connected)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetConnectedUI(connected)));
                return;
            }
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            btnPublish.Enabled = connected;
            btnSubscribe.Enabled = connected;
            btnUnsubscribe.Enabled = connected;
            lblStatus.Text = connected ? "已連線" : "已斷線";
            lblStatus.BackColor = connected ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        // ==================== MQTT 連線 ====================
        public async Task ConnectAsync()
        {
            try
            {
                var factory = new MqttFactory();
                mqttClient = factory.CreateMqttClient();

                var builder = new MqttClientOptionsBuilder()
                    .WithTcpServer(txtBroker.Text.Trim(), int.Parse(txtPort.Text.Trim()))
                    .WithClientId(txtClientId.Text.Trim())
                    .WithCleanSession();

                if (!string.IsNullOrEmpty(txtUsername.Text))
                    builder.WithCredentials(txtUsername.Text.Trim(), txtPassword.Text);

                mqttClient.ApplicationMessageReceivedAsync += ea =>
                {
                    var payload = Encoding.UTF8.GetString(ea.ApplicationMessage.PayloadSegment.ToArray());
                    AppendLog($" 123 收到 [{ea.ApplicationMessage.Topic}]: {payload}");
                    OnMessageReceived?.Invoke(ea.ApplicationMessage.Topic, payload);
                    return Task.CompletedTask;
                };

                mqttClient.DisconnectedAsync += ea =>
                {
                    AppendLog("⚠ 已斷線");
                    SetConnectedUI(false);
                    return Task.CompletedTask;
                };

                await mqttClient.ConnectAsync(builder.Build(), CancellationToken.None);
                SetConnectedUI(true);
                AppendLog($" 已連線到 {txtBroker.Text}:{txtPort.Text}");
            }
            catch (Exception ex)
            {
                AppendLog($" 連線失敗: {ex.Message}");
            }
        }
        public async Task ConnectAsync(string broker, int port, string clientId, string username = "", string password = "")
        {
            try
            {
                var factory = new MqttFactory();
                mqttClient = factory.CreateMqttClient();

                var builder = new MqttClientOptionsBuilder()
                    .WithTcpServer(broker, port)
                    .WithClientId(clientId)
                    .WithCleanSession();

                if (!string.IsNullOrEmpty(username))
                    builder.WithCredentials(username, password);

                mqttClient.ApplicationMessageReceivedAsync += ea =>
                {
                    var payload = Encoding.UTF8.GetString(ea.ApplicationMessage.PayloadSegment.ToArray());
                    AppendLog($" 456 收到 [{ea.ApplicationMessage.Topic}]: {payload}");
                    OnMessageReceived?.Invoke(ea.ApplicationMessage.Topic, payload);
                    return Task.CompletedTask;
                };

                mqttClient.DisconnectedAsync += ea =>
                {
                    AppendLog("⚠ 已斷線");
                    SetConnectedUI(false);
                    return Task.CompletedTask;
                };

                await mqttClient.ConnectAsync(builder.Build(), CancellationToken.None);
                SetConnectedUI(true);
                AppendLog($"✅ 已連線到 {broker}:{port}");
            }
            catch (Exception ex)
            {
                AppendLog($"❌ 連線失敗: {ex.Message}");
            }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            await ConnectAsync();
        }

        public async Task DisconnectAsync()
        {
            try
            {
                if (mqttClient != null && mqttClient.IsConnected)
                {
                    await mqttClient.DisconnectAsync();
                    AppendLog("🔌 已手動斷線");
                }
            }
            catch (Exception ex)
            {
                AppendLog($"❌ 斷線失敗: {ex.Message}");
            }
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            await DisconnectAsync();
        }

        // ==================== 訂閱 ====================
        public async Task SubscribeAsync(string topic, int qos = 0)
        {
            try
            {
                var qosLevel = (MqttQualityOfServiceLevel)qos;
                var topicFilter = new MqttTopicFilterBuilder()
                    .WithTopic(topic)
                    .WithQualityOfServiceLevel(qosLevel)
                    .Build();
                await mqttClient.SubscribeAsync(topicFilter, CancellationToken.None);
                AppendLog($"✅ 已訂閱: {topic}");
            }
            catch (Exception ex) { AppendLog($"❌ 訂閱失敗: {ex.Message}"); }
        }
        private async void btnSubscribe_Click(object sender, EventArgs e)
        {
            await SubscribeAsync(txtSubTopic.Text.Trim(), cmbQosSub.SelectedIndex);
        }
        public async Task UnsubscribeAsync(string topic)
        {
            try
            {
                await mqttClient.UnsubscribeAsync(topic, CancellationToken.None);
                AppendLog($"🚫 已取消訂閱: {topic}");
            }
            catch (Exception ex) { AppendLog($"❌ 取消訂閱失敗: {ex.Message}"); }
        }


        private async void btnUnsubscribe_Click(object sender, EventArgs e)
        {
            await UnsubscribeAsync(txtSubTopic.Text.Trim());
        }

        // ==================== TreeView ↔ JsonNode 同步 ====================
        private void RefreshTree()
        {
            treePayload.Nodes.Clear();
            var root = treePayload.Nodes.Add("📁 {root}");
            root.Tag = null;
            foreach (var node in rootNodes)
            {
                AddTreeNode(root, node);
            }
            root.ExpandAll();
        }

        private void AddTreeNode(TreeNode parent, JsonNode jsonNode)
        {
            var tNode = parent.Nodes.Add(jsonNode.GetDisplayText());
            tNode.Tag = jsonNode;

            if (jsonNode.ValueType == JsonValueType.Object || jsonNode.ValueType == JsonValueType.Array)
            {
                foreach (var child in jsonNode.Children)
                {
                    AddTreeNode(tNode, child);
                }
            }
        }

        private JsonNode GetSelectedJsonNode()
        {
            return treePayload.SelectedNode?.Tag as JsonNode;
        }

        private List<JsonNode> GetParentList(JsonNode target)
        {
            return FindParentList(rootNodes, target);
        }

        private List<JsonNode> FindParentList(List<JsonNode> list, JsonNode target)
        {
            foreach (var node in list)
            {
                if (node == target) return list;
                if (node.Children != null)
                {
                    var result = FindParentList(node.Children, target);
                    if (result != null) return result;
                }
            }
            return null;
        }

        // ==================== 節點操作 ====================
        private void btnAddChild_Click(object sender, EventArgs e)
        {
            var selected = treePayload.SelectedNode;

            JsonNode parentJsonNode = selected?.Tag as JsonNode;

            bool isRoot = (selected == null || selected.Parent == null);
            bool isArrayParent = false;

            if (isRoot)
            {
                // 加到 root
            }
            else if (parentJsonNode != null &&
                     (parentJsonNode.ValueType == JsonValueType.Object || parentJsonNode.ValueType == JsonValueType.Array))
            {
                isArrayParent = parentJsonNode.ValueType == JsonValueType.Array;
            }
            else
            {
                MessageBox.Show("只能在 root、Object 或 Array 節點下新增子節點！", "提示");
                return;
            }

            string defaultKey = isArrayParent ? $"[{parentJsonNode.Children.Count}]" : "";

            using (var dlg = new NodeEditDialog("新增子節點", defaultKey, JsonValueType.String, "", isArrayParent))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    var newNode = new JsonNode
                    {
                        Key = dlg.NodeKey,
                        ValueType = dlg.NodeValueType,
                        Value = dlg.NodeValue
                    };

                    if (isRoot)
                        rootNodes.Add(newNode);
                    else
                        parentJsonNode.Children.Add(newNode);

                    RefreshTree();
                }
            }
        }

        private void btnAddSibling_Click(object sender, EventArgs e)
        {
            var jsonNode = GetSelectedJsonNode();
            if (jsonNode == null)
            {
                MessageBox.Show("請先選擇一個節點！", "提示");
                return;
            }

            var parentList = GetParentList(jsonNode);
            if (parentList == null) return;

            bool isArrayItem = jsonNode.Key.StartsWith("[");

            using (var dlg = new NodeEditDialog("新增同層節點", "", JsonValueType.String, "", isArrayItem))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    var newNode = new JsonNode
                    {
                        Key = dlg.NodeKey,
                        ValueType = dlg.NodeValueType,
                        Value = dlg.NodeValue
                    };

                    int idx = parentList.IndexOf(jsonNode);
                    parentList.Insert(idx + 1, newNode);
                    RefreshTree();
                }
            }
        }

        private void btnEditNode_Click(object sender, EventArgs e)
        {
            var jsonNode = GetSelectedJsonNode();
            if (jsonNode == null)
            {
                MessageBox.Show("請先選擇一個節點！", "提示");
                return;
            }

            bool isArrayItem = jsonNode.Key.StartsWith("[");

            using (var dlg = new NodeEditDialog("編輯節點", jsonNode.Key, jsonNode.ValueType, jsonNode.Value, isArrayItem))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    jsonNode.Key = dlg.NodeKey;
                    jsonNode.Value = dlg.NodeValue;

                    var oldType = jsonNode.ValueType;
                    var newType = dlg.NodeValueType;
                    jsonNode.ValueType = newType;

                    if ((oldType == JsonValueType.Object || oldType == JsonValueType.Array) &&
                        newType != JsonValueType.Object && newType != JsonValueType.Array)
                    {
                        jsonNode.Children.Clear();
                    }

                    RefreshTree();
                }
            }
        }

        private void btnDeleteNode_Click(object sender, EventArgs e)
        {
            var jsonNode = GetSelectedJsonNode();
            if (jsonNode == null)
            {
                MessageBox.Show("請先選擇一個節點！", "提示");
                return;
            }

            if (MessageBox.Show($"確定刪除「{jsonNode.Key}」及其所有子節點？", "確認刪除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var parentList = GetParentList(jsonNode);
                parentList?.Remove(jsonNode);
                RefreshTree();
            }
        }

        private void btnMoveUp_Click(object sender, EventArgs e)
        {
            var jsonNode = GetSelectedJsonNode();
            if (jsonNode == null) return;
            var list = GetParentList(jsonNode);
            if (list == null) return;
            int idx = list.IndexOf(jsonNode);
            if (idx <= 0) return;
            list.RemoveAt(idx);
            list.Insert(idx - 1, jsonNode);
            RefreshTree();
        }

        private void btnMoveDown_Click(object sender, EventArgs e)
        {
            var jsonNode = GetSelectedJsonNode();
            if (jsonNode == null) return;
            var list = GetParentList(jsonNode);
            if (list == null) return;
            int idx = list.IndexOf(jsonNode);
            if (idx >= list.Count - 1) return;
            list.RemoveAt(idx);
            list.Insert(idx + 1, jsonNode);
            RefreshTree();
        }

        // ==================== JSON 匯入/預覽/發佈 ====================
        public void ImportJson(string json)
        {
            try
            {
                rootNodes = JsonBuilder.ParseJson(json);
                RefreshTree();
                AppendLog("✅ JSON 匯入成功");
            }
            catch (Exception ex)
            {
                AppendLog($"❌ JSON 解析失敗：{ex.Message}");
            }
        }
        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using (var dlg = new JsonImportDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    ImportJson(dlg.JsonText);
                }
            }
        }

        private void btnPreviewJson_Click(object sender, EventArgs e)
        {
            string json = JsonBuilder.ToJson(rootNodes);

            using (var previewForm = new Form())
            {
                previewForm.Text = "JSON 預覽";
                previewForm.Size = new System.Drawing.Size(550, 450);
                previewForm.StartPosition = FormStartPosition.CenterParent;

                var txtPreview = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Both,
                    Dock = DockStyle.Fill,
                    Font = new System.Drawing.Font("Consolas", 10F),
                    WordWrap = false,
                    Text = json
                };

                var btnCopy = new Button
                {
                    Text = "複製到剪貼簿",
                    Dock = DockStyle.Bottom,
                    Height = 35
                };
                btnCopy.Click += (s2, e2) =>
                {
                    Clipboard.SetText(json);
                    MessageBox.Show("已複製！");
                };

                previewForm.Controls.Add(txtPreview);
                previewForm.Controls.Add(btnCopy);
                previewForm.ShowDialog();
            }
        }

        public async Task PublishMessageAsync(string topic, string payload)
        {
            try
            {
                // ✅ 修正：跨執行緒安全地讀取 UI 控件
                MqttQualityOfServiceLevel qosLevel = MqttQualityOfServiceLevel.AtMostOnce;
                bool retain = false;

                if (cmbQosPub.InvokeRequired)
                {
                    cmbQosPub.Invoke(new Action(() =>
                    {
                        qosLevel = (MqttQualityOfServiceLevel)cmbQosPub.SelectedIndex;
                        retain = chkRetain.Checked;
                    }));
                }
                else
                {
                    qosLevel = (MqttQualityOfServiceLevel)cmbQosPub.SelectedIndex;
                    retain = chkRetain.Checked;
                }

                var message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(payload)
                    .WithQualityOfServiceLevel(qosLevel)
                    .WithRetainFlag(retain)
                    .Build();

                await mqttClient.PublishAsync(message, CancellationToken.None);
                AppendLog($"📤 已發佈到 [{topic}]");
                AppendLog($"   Payload:\n{payload}");
            }
            catch (Exception ex)
            {
                AppendLog($"❌ 發佈失敗: {ex.Message}");
            }
        }

        private async void btnPublish_Click(object sender, EventArgs e)
        {
            string json = JsonBuilder.ToJson(rootNodes);
            await PublishMessageAsync(txtPubTopic.Text.Trim(), json);
            //await PublishMessageAsync();
        }

        // ==================== 範本管理 ====================
        private void LoadTemplateList()
        {
            cmbTemplates.Items.Clear();
            if (Directory.Exists(templateFolder))
            {
                foreach (var file in Directory.GetFiles(templateFolder, "*.json"))
                {
                    cmbTemplates.Items.Add(Path.GetFileNameWithoutExtension(file));
                }
            }
        }

        private void btnSaveTemplate_Click(object sender, EventArgs e)
        {
            // 建立一個簡單的輸入視窗
            Form prompt = new Form()
            {
                Width = 400,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "儲存範本",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Width = 350, Text = "請輸入範本名稱：" };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340, Text = "Template_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") };
            Button confirmation = new Button() { Text = "確定", Left = 260, Width = 100, Top = 90, DialogResult = DialogResult.OK };

            confirmation.Click += (senderPrompt, ePrompt) => { prompt.Close(); };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            string name = "";
            if (prompt.ShowDialog() == DialogResult.OK)
            {
                name = textBox.Text;
            }

            if (string.IsNullOrWhiteSpace(name)) return;

            string json = JsonBuilder.ToJson(rootNodes);
            string filePath = Path.Combine(templateFolder, name + ".json");
            File.WriteAllText(filePath, json, Encoding.UTF8);
            LoadTemplateList();
            AppendLog($"💾 已儲存範本: {name}");
        }

        private void btnLoadTemplate_Click(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedIndex < 0)
            {
                MessageBox.Show("請先選擇一個範本！", "提示");
                return;
            }

            string name = cmbTemplates.SelectedItem.ToString();
            string filePath = Path.Combine(templateFolder, name + ".json");

            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                rootNodes = JsonBuilder.ParseJson(json);
                RefreshTree();
                AppendLog($"📂 已載入範本: {name}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"載入失敗：{ex.Message}", "錯誤");
            }
        }
        public void ClearLog()
        {
            rtbLog.Clear();
        }
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            ClearLog();
        }

        private void LogOpenFolderBtn_Click(object sender, EventArgs e)
        {
            Process.Start(LogTab.FolderPath);
        }

        private void LogRefreshBtn_Click(object sender, EventArgs e)
        {
            LogTree.Nodes.Clear();
            if (HistorylogStart.Value.Date > HistorylogEnd.Value.Date)
            {
                MsgBox.ShowMsg("時間範圍選取錯誤");
                return;
            }
            double datecount = HistorylogEnd.Value.AddDays(1).Date.Subtract(HistorylogStart.Value.Date).TotalDays;
            if (datecount > 60)
            {
                MsgBox.ShowMsg("為避免資料量過大，選取時間範圍請在兩個月以內");
                return;
            }

            for (int i = 0; i < datecount + 1; i++)
            {
                List<string> dirs = new List<string>(Directory.EnumerateDirectories(LogTab.FolderPath, HistorylogStart.Value.Date.AddDays(i).ToString("yyyyMMdd")));
                foreach (var dir in dirs)
                {
                    TreeNode TestNode = new TreeNode();
                    TestNode.Nodes.Add("");
                    TestNode.Text = dir.Substring(dir.LastIndexOf("\\") + 1);
                    LogTree.Nodes.Add(TestNode);
                }
            }
        }

        // ==================== To MR 對外用  ====================
        /// <summary>
        /// 3.5.4 任務狀態解析結果
        /// </summary>
        public class MissionStatusResult
        {
            public bool Success;           // 解析是否成功
            public string MissionId;       // 任務編號
            public int StatusCode;         // 狀態碼 (2/5/6)
            public string StatusText;      // 狀態文字 (STARTED/COMPLETED/FAILED)
            public string FailPoint;       // 失敗點位（僅 FAILED 時有值）
        }
        /// <summary>
        /// 給程式端呼叫的 Publish（無 UI 依賴），供 MR.cs 使用
        /// </summary>
        /// <param name="topic">發佈的 Topic</param>
        /// <param name="payload">JSON 字串</param>
        /// <param name="qos">QoS 等級 (0, 1, 2)，預設 0</param>
        /// <param name="retain">是否保留訊息，預設 false</param>
        /// <returns>true: 發送成功 / false: 發送失敗</returns>
        /// /// <summary>
        /// 給程式端呼叫的 Publish（無 UI 依賴），供 MR.cs 使用
        /// </summary>
        public async Task<bool> PublishMessageAsync(string topic, string payload, int qos = 1, bool retain = false)
        {
            try
            {
                if (mqttClient == null || !mqttClient.IsConnected)
                {
                    Console.WriteLine("[MQTT] 尚未連線，無法發佈訊息");
                    return false;
                }

                MqttQualityOfServiceLevel qosLevel;
                switch (qos)
                {
                    case 0:
                        qosLevel = MqttQualityOfServiceLevel.AtMostOnce;
                        break;
                    case 1:
                        qosLevel = MqttQualityOfServiceLevel.AtLeastOnce;
                        break;
                    case 2:
                        qosLevel = MqttQualityOfServiceLevel.ExactlyOnce;
                        break;
                    default:
                        qosLevel = MqttQualityOfServiceLevel.AtLeastOnce;
                        break;
                }

                var message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(payload)
                    .WithQualityOfServiceLevel(qosLevel)
                    .WithRetainFlag(retain)
                    .Build();

                await mqttClient.PublishAsync(message);

                Console.WriteLine("[MQTT] 發佈成功 | Topic: " + topic);
                Console.WriteLine("[MQTT] Payload: " + payload);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[MQTT] 發佈失敗 | " + ex.Message);
                return false;
            }
        }
        /// <summary>
        /// 組裝 3.2.2 MissionByPlan 移動指令 JSON
        /// </summary>
        /// <param name="missionId">任務編號</param>
        /// <param name="path">路徑點位清單，例如 [29, 28, 27, 26]</param>
        /// <returns>JSON 字串</returns>
        public string BuildMoveCommandJson(string missionId, List<int> path)
        {
            // recipe / carrier_id 先寫死，日後由 Host 下達再改
            string recipe = "default";
            string carrierId = "CR001";

            // 組裝 mission_plan 陣列
            var missionPlan = new List<object>();
            foreach (int point in path)
            {
                missionPlan.Add(new
                {
                    type = "station",
                    value = point.ToString()
                });
            }

            // 組裝完整指令
            var command = new
            {
                command_type = "MissionByPlan",
                mission_id = missionId,
                recipe = recipe,
                carrier_id = carrierId,
                mission_plan = missionPlan
            };

            string json = JsonConvert.SerializeObject(command, Formatting.Indented);

            Console.WriteLine("[MQTT] 組裝 3.2.2 指令:");
            Console.WriteLine(json);

            return json;
        }
        /// <summary>
        /// 解析 3.5.4 任務狀態回報
        /// </summary>
        /// <param name="payload">收到的 JSON 字串</param>
        /// <returns>MissionStatusResult</returns>
        public MissionStatusResult ParseMissionStatus(string payload)
        {
            MissionStatusResult result = new MissionStatusResult();
            result.Success = false;

            try
            {
                if (string.IsNullOrEmpty(payload))
                {
                    Console.WriteLine("[MQTT] 3.5.4 解析失敗：payload 為空");
                    return result;
                }

                JObject json = JObject.Parse(payload);

                // 取得 mission_id
                if (json["mission_id"] != null)
                {
                    result.MissionId = json["mission_id"].ToString();
                }

                // 取得 mission_status_code
                if (json["mission_status_code"] != null)
                {
                    result.StatusCode = (int)json["mission_status_code"];
                }

                // 取得 fail_point（僅 FAILED 時有值）
                if (json["fail_point"] != null)
                {
                    result.FailPoint = json["fail_point"].ToString();
                }

                // 轉換狀態文字
                switch (result.StatusCode)
                {
                    case 2:
                        result.StatusText = "STARTED";
                        break;
                    case 5:
                        result.StatusText = "COMPLETED";
                        break;
                    case 6:
                        result.StatusText = "FAILED";
                        break;
                    default:
                        result.StatusText = "UNKNOWN";
                        break;
                }

                result.Success = true;

                Console.WriteLine("[MQTT] 3.5.4 解析成功 | Mission: " + result.MissionId
                    + " | Status: " + result.StatusText
                    + " (" + result.StatusCode + ")");

                if (result.StatusCode == 6 && !string.IsNullOrEmpty(result.FailPoint))
                {
                    Console.WriteLine("[MQTT] 失敗點位: " + result.FailPoint);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[MQTT] 3.5.4 解析失敗 | " + ex.Message);
            }

            return result;
        }
        /// <summary>
        /// 輕量判斷訊息類型（不做完整 JSON Parse）
        /// </summary>
        public string IdentifyMessageType(string payload)
        {
            if (string.IsNullOrEmpty(payload))
            {
                return "UNKNOWN";
            }

            // 用字串搜尋，比 JObject.Parse 快 10 倍以上
            if (payload.Contains("mission_status_code"))
            {
                return "3.5.4";
            }

            if (payload.Contains("current_point"))
            {
                return "3.5.2";
            }

            return "UNKNOWN";
        }
        // ==================== To MR 對外用V2  ====================
        /// <summary>
        /// 異步發佈 MQTT 訊息 (供 MRControl / 上層非同步呼叫使用)
        /// </summary>
        /// <param name="topic">發送主題</param>
        /// <param name="payload">JSON 字串內容</param>
        /// <param name="qos">品質等級 (預設 QoS 1)</param>
        /// <returns>發送是否成功</returns>
        public async Task<bool> PublishAsync(string topic, string payload, MqttQualityOfServiceLevel qos = MqttQualityOfServiceLevel.AtLeastOnce)
        {
            if (mqttClient == null || !mqttClient.IsConnected)
            {
                LogTab?.WriteSystemLog($"[MQTT PublishAsync 失敗] MQTT 未連線，無法發布至: {topic}");
                return false;
            }

            try
            {
                var message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(payload)
                    .WithQualityOfServiceLevel(qos)
                    .WithRetainFlag(false)
                    .Build();

                await mqttClient.PublishAsync(message);
                LogTab?.WriteSystemLog($"[MQTT PublishAsync 成功] Topic: {topic}");
                return true;
            }
            catch (Exception ex)
            {
                LogTab?.WriteSystemLog($"[MQTT PublishAsync 例外] {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// 同步訂閱指定的 MQTT Topic (供 MRControl.Initial 直接呼叫)
        /// </summary>
        /// <param name="topic">主題名稱</param>
        /// <param name="qos">QoS 等級</param>
        /// <returns>訂閱是否成功</returns>
        public async Task<bool> Subscribe(string topic, MqttQualityOfServiceLevel qos = MqttQualityOfServiceLevel.AtLeastOnce)
        {
            try
            {
                //return SubscribeAsync(topic, qos).GetAwaiter().GetResult(); // 有過久問題 10/15 JAY => 會卡在 Line 70 AppendLog()方法 
                return await SubscribeAsync(topic, qos); //10/15, GPM_JW  Subscribe方法改非同步 
            }
            catch (Exception ex)
            {
                LogTab?.WriteSystemLog($"[MQTT Subscribe Exception] {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// 異步訂閱指定的 MQTT Topic (支援 QoS 設定)
        /// </summary>
        /// <param name="topic">主題名稱 (例如: mrmp/AMR_01/report/mission/status)</param>
        /// <param name="qos">QoS 等級 (預設 QoS 1)</param>
        /// <returns>訂閱是否成功</returns>
        public async Task<bool> SubscribeAsync(string topic, MqttQualityOfServiceLevel qos = MqttQualityOfServiceLevel.AtLeastOnce)
        {
            if (mqttClient == null || !mqttClient.IsConnected)
            {
                LogTab?.WriteSystemLog($"[MQTT 訂閱失敗] MQTT 尚未連線，無法訂閱: {topic}");
                return false;
            }

            try
            {
                var topicFilter = new MqttTopicFilterBuilder()
                    .WithTopic(topic)
                    .WithQualityOfServiceLevel(qos)
                    .Build();

                await mqttClient.SubscribeAsync(topicFilter);
                LogTab?.WriteSystemLog($"[MQTT 訂閱成功] Topic: {topic}");
                
                return true;
            }
            catch (Exception ex)
            {
                LogTab?.WriteSystemLog($"[MQTT 訂閱例外] Topic: {topic}, Error: {ex.Message}");
                return false;
            }
        }
    }
}