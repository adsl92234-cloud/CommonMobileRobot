using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AML;
using Newtonsoft.Json.Linq;
using AGVMap;

namespace CommonMobileRobot.MR
{
    public partial class MRCycleRun : Form
    {
        private MapDataManager _mapData;
        private MapRenderer _renderer;
        private PathFinder _pathFinder;
        private CoreControl _core;

        // ====== Boundary Condition 設定 ======
        private const int NUM_GROUPS = 10;
        private int? CURRENT_POSITION_TAG = null;
        private int MAX_POINTS_PER_GROUP = int.MaxValue;

        // 儲存產生的測試組合
        private Dictionary<string, List<int>> _testGroups;

        // 執行控制旗標
        private bool _isRunning = false;
        private bool _cancelRequested = false;

        public MRCycleRun()
        {
            InitializeComponent();
        }

        // ====== CoreControl 注入 ======
        public void SetCoreControl(CoreControl core)
        {
            _core = core ?? throw new ArgumentNullException(nameof(core));
        }

        // ====== 點位名稱輔助（同參考檔案） ======
        private string GetPointLabel(int id)
        {
            if (_mapData.PointDict.TryGetValue(id, out var pt))
            {
                return string.IsNullOrEmpty(pt.Name) ? $"[{id}]" : $"{pt.Name}";
            }
            return $"[{id}]";
        }

        // ====== 載入地圖 ======
        private void BtnLoadMap_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON 地圖檔 (*.json)|*.json|所有檔案 (*.*)|*.*";
                ofd.Title = "選擇 AGV 地圖 JSON 檔";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadMapFile(ofd.FileName);
                }
            }
        }

        private void LoadMapFile(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                _mapData = new MapDataManager();
                _mapData.LoadFromJson(json);
                _pathFinder = new PathFinder(_mapData);
                _renderer = new MapRenderer(_mapData);

                txtResult.Text = _mapData.GetMapInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"地圖載入失敗:\r\n{ex.Message}", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== 點位取得 ======
        private List<int> GetPointIdsFromMap()
        {
            return _mapData.PointDict.Where(kp => kp.Value.StationType == 0).Select(p => p.Key).ToList();
        }

        // ====== 隨機取樣 ======
        private List<int> RandomSample(List<int> source, int k, Random rng)
        {
            return source.OrderBy(_ => rng.Next())
                         .Take(k)
                         .ToList();
        }

        // ====== 產生測試組合 ======
        private Dictionary<string, List<int>> GenerateTestGroups(List<int> pointIds)
        {
            var rng = new Random();
            var groups = new Dictionary<string, List<int>>();

            List<int> availablePoints = CURRENT_POSITION_TAG.HasValue
                ? pointIds.Where(p => p != CURRENT_POSITION_TAG.Value).ToList()
                : new List<int>(pointIds);

            int effectiveMax = Math.Min(availablePoints.Count, MAX_POINTS_PER_GROUP);

            // 強制邊界組
            groups["group_boundary_0"] = new List<int>();
            groups["group_boundary_1"] = new List<int> { availablePoints[rng.Next(availablePoints.Count)] };
            groups["group_boundary_all"] = new List<int>(availablePoints);

            // 隨機組
            for (int i = 0; i < NUM_GROUPS; i++)
            {
                int sampleSize = rng.Next(0, effectiveMax + 1);
                List<int> sampled = RandomSample(availablePoints, sampleSize, rng);
                groups[$"group_random_{i + 1}"] = sampled;
            }

            return groups;
        }

        // ====== 驗證 ======
        private string ValidateGroups(Dictionary<string, List<int>> groups)
        {
            var sb = new StringBuilder();
            sb.AppendLine("🔎 驗證檢查：");
            bool allPassed = true;

            foreach (var kvp in groups)
            {
                string name = kvp.Key;
                List<int> pts = kvp.Value;

                if (pts.Count != pts.Distinct().Count())
                {
                    sb.AppendLine($"  ❌ {name}: 存在重複點位！");
                    allPassed = false;
                }
                if (CURRENT_POSITION_TAG.HasValue && pts.Contains(CURRENT_POSITION_TAG.Value))
                {
                    sb.AppendLine($"  ❌ {name}: 包含當前起點 {CURRENT_POSITION_TAG}！");
                    allPassed = false;
                }
                if (pts.Count > MAX_POINTS_PER_GROUP)
                {
                    sb.AppendLine($"  ❌ {name}: 超過單組上限 {MAX_POINTS_PER_GROUP}！");
                    allPassed = false;
                }
            }

            if (allPassed)
                sb.AppendLine("  ✅ 全部驗證通過");

            return sb.ToString();
        }

        // ====== 格式化輸出 ======
        private string FormatGroups(Dictionary<string, List<int>> groups, List<int> availablePoints)
        {
            var sb = new StringBuilder();
            foreach (var kvp in groups)
            {
                string tag = "";
                if (kvp.Value.Count == 0)
                    tag = "⚠️  空路徑";
                else if (kvp.Value.Count == 1)
                    tag = "🔹 單點";
                else if (kvp.Value.Count == availablePoints.Count)
                    tag = "🔸 全點位";

                string points = string.Join(", ", kvp.Value);
                sb.AppendLine($"  {kvp.Key,-25} ({kvp.Value.Count,2} 點): [{points}]  {tag}");
            }
            return sb.ToString();
        }

        // ===========================================
        //         Plan：產生測試組合
        // ===========================================
        private void btnPlan_Click(object sender, EventArgs e)
        {
            if (_mapData == null)
            {
                MessageBox.Show("請先載入地圖檔！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<int> pointIds = GetPointIdsFromMap();

                if (pointIds == null || pointIds.Count == 0)
                {
                    MessageBox.Show("地圖中沒有任何點位！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<int> availablePoints = CURRENT_POSITION_TAG.HasValue
                    ? pointIds.Where(p => p != CURRENT_POSITION_TAG.Value).ToList()
                    : new List<int>(pointIds);

                _testGroups = GenerateTestGroups(pointIds);

                var sb = new StringBuilder();
                sb.AppendLine($"所有點位: [{string.Join(", ", pointIds)}]");
                sb.AppendLine($"點位總數: {pointIds.Count}");
                sb.AppendLine($"可用點位: {availablePoints.Count} (排除起點: {CURRENT_POSITION_TAG?.ToString() ?? "無"})");
                sb.AppendLine($"單組上限: {(MAX_POINTS_PER_GROUP == int.MaxValue ? "無限制" : MAX_POINTS_PER_GROUP.ToString())}");
                sb.AppendLine(new string('=', 50));
                sb.AppendLine();
                sb.AppendLine("📋 測試組合：");
                sb.Append(FormatGroups(_testGroups, availablePoints));
                sb.AppendLine();
                sb.Append(ValidateGroups(_testGroups));

                txtResult.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"路徑規劃失敗:\r\n{ex.Message}", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===========================================
        //   Start：依序規劃路線 → 打到 CoreControl
        // ===========================================
        private async void btnStart_Click(object sender, EventArgs e)
        {
            // ====== 前置檢查 ======
            if (_core == null)
            {
                MessageBox.Show("系統尚未初始化（CoreControl 未設定）！", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_testGroups == null || _testGroups.Count == 0)
            {
                MessageBox.Show("請先點擊「Plan」產生測試組合！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_pathFinder == null)
            {
                MessageBox.Show("PathFinder 尚未初始化，請先載入地圖！", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ====== 二次確認 ======
            int totalGroups = _testGroups.Count;
            int totalRoutes = _testGroups.Values.Sum(g => Math.Max(0, g.Count - 1));
            var confirm = MessageBox.Show(
                $"確定要執行 Cycle Test？\n\n" +
                $"測試組數：{totalGroups} 組\n" +
                $"預計路線段數：{totalRoutes} 段\n\n" +
                $"執行後將依序派遣 MR 走完所有路線。",
                "確認執行 Cycle Test",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // ====== 鎖定 UI ======
            _isRunning = true;
            _cancelRequested = false;
            btnStart.Text = "⏹ 停止";
            btnPlan.Enabled = false;

            var sb = new StringBuilder();
            sb.AppendLine("🚀 Cycle Test 開始執行");
            sb.AppendLine(new string('=', 50));

            int groupIndex = 0;
            int successCount = 0;
            int failCount = 0;
            int skipCount = 0;

            try
            {
                foreach (var kvp in _testGroups)
                {
                    if (_cancelRequested) break;

                    groupIndex++;
                    string groupName = kvp.Key;
                    List<int> points = kvp.Value;

                    sb.AppendLine();
                    sb.AppendLine($"━━━ [{groupIndex}/{totalGroups}] {groupName} ({points.Count} 點) ━━━");

                    // ------ 邊界處理：點數不足 ------
                    if (points.Count < 2)
                    {
                        string reason = points.Count == 0 ? "空路徑" : "僅單點，無法構成路線";
                        sb.AppendLine($"  ⏭ 略過 — {reason}");
                        skipCount++;
                        UpdateResult(sb);
                        continue;
                    }

                    // ------ 依序規劃每一段路線 ------
                    for (int i = 0; i < points.Count - 1; i++)
                    {
                        if (_cancelRequested) break;

                        int startId = points[i];
                        int endId = points[i + 1];
                        string segLabel = $"[段{i + 1}] {GetPointLabel(startId)} → {GetPointLabel(endId)}";

                        // 1. PathFinder 規劃
                        var result = _pathFinder.FindRoute(startId, -1, endId);

                        if (!result.Success)
                        {
                            sb.AppendLine($"  ✘ {segLabel}: 規劃失敗 — {result.ErrorMessage}");
                            failCount++;
                            UpdateResult(sb);
                            continue;
                        }

                        // 2. 封裝 RouteData
                        var routeData = new RouteData
                        {
                            Success = true,
                            StartID = startId,
                            EndID = endId,
                            WaypointID = -1,
                            StartName = GetPointLabel(startId),
                            EndName = GetPointLabel(endId),
                            TotalDistance = result.TotalDistance,
                            FullPath = result.FullPath.ToList(),
                            FullPathNames = result.FullPath
                                .Select(id => GetPointLabel(id)).ToList(),
                            RouteArray = result.FullPath
                                .Select(id => id.ToString()).ToArray()
                        };

                        // 3. ★ 打到 CoreControl 並等待完成
                        _core.SetRoute(routeData);
                        var execResult = await _core.ExecuteRouteAsync();

                        if (execResult.Success)
                        {
                            sb.AppendLine($"  ✔ {segLabel}: {result.TotalDistance:F2}m " +
                                          $"({result.FullPath.Count} 點) " +
                                          $"[{execResult.ElapsedSeconds:F1}s]");
                            sb.AppendLine($"    路線: {string.Join(" → ", result.FullPath.Select(id => GetPointLabel(id)))}");
                            successCount++;
                        }
                        else
                        {
                            sb.AppendLine($"  ✘ {segLabel}: 執行失敗 — {execResult.ErrorMessage}");
                            failCount++;
                        }

                        UpdateResult(sb);
                    }
                }

                // ====== 總結報告 ======
                sb.AppendLine();
                sb.AppendLine(new string('=', 50));
                sb.AppendLine("📊 Cycle Test 執行完畢");
                sb.AppendLine($"  ✔ 成功: {successCount} 段");
                sb.AppendLine($"  ✘ 失敗: {failCount} 段");
                sb.AppendLine($"  ⏭ 略過: {skipCount} 組");
                if (_cancelRequested)
                    sb.AppendLine("  ⚠️ 使用者手動中止");

                UpdateResult(sb);
            }
            catch (Exception ex)
            {
                sb.AppendLine($"\n❌ 執行異常: {ex.Message}");
                UpdateResult(sb);
                MessageBox.Show($"Cycle Test 執行失敗:\r\n{ex.Message}", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isRunning = false;
                _cancelRequested = false;
                btnStart.Text = "▶ Start";
                btnPlan.Enabled = true;
            }
        }

        /// <summary>
        /// 即時更新結果並捲到底部
        /// </summary>
        private void UpdateResult(StringBuilder sb)
        {
            txtResult.Text = sb.ToString();
            txtResult.SelectionStart = txtResult.Text.Length;
            txtResult.ScrollToCaret();
        }
    }
}