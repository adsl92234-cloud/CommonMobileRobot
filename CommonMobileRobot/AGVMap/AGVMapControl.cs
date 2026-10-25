using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AML;

namespace AGVMap
{
    // ==========================================
    //  Delegate 定義
    // ==========================================

    public delegate void RoutePlanedEvent(RouteRequest request, RouteResponse response);
    public delegate void RouteProgressEvent(int currentTag, int nextTag, int currentIndex, int totalStops);
    public delegate void RouteCompletedEvent(int finalTag, List<int> fullRoute);
    public delegate void MapErrorEvent(string errorMessage);

    // ==========================================
    //  AGVMapControl
    // ==========================================

    public partial class AGVMapControl : UserControl
    {
        private MapDataManager _mapData;
        private MapRenderer _renderer;
        private PathFinder _pathFinder;

        public AML_LogPage Log = new AML_LogPage();
        // 導航狀態
        private List<int> _navigationRoute;
        private int _navigationIndex;
        private bool _isNavigating;

        // ============ 事件（AGVMap → Core）============
        public event RoutePlanedEvent OnRoutePlaned;
        public event RouteProgressEvent OnRouteProgress;
        public event RouteCompletedEvent OnRouteCompleted;
        public event MapErrorEvent OnMapError;

        // ============ 屬性 ============
        public bool IsMapLoaded => _mapData != null && _mapData.Points.Count > 0;

        // ============ 變數 ============
        public string ModuleName =  "MR_PathFinder";

        #region 建構子

        public AGVMapControl()
        {
            InitializeComponent();
            panelMap.Paint += PanelMap_Paint;
            panelMap.Resize += PanelMap_Resize;
            TryAutoLoad();
        }

        #endregion

        #region 初始化
        public void Initial()
        {
            string MapPath = XML.Read("Setting", "Setting/AGVMap/MapPath", "3FDemoRoom.json");
            string LogPath = XML.Read("Setting", "Setting/Form1/Logfolder", "D:\\AML");
            int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
            int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));

            bool MapSuccess = LoadMap(MapPath);
            // 初始化 Log（不輸出Console, 輸出檔案, 路徑, 單檔行數上限, 資料夾數量上限）
            Log.Initial(ModuleName,false, true, LogPath, LogCounterLimit, LogFolderLimit);
            if (MapSuccess)
                Log.Write(ModuleName, "啟用 MR Path Finding Functn，預設地圖為 : " + MapPath);
            else
                Log.Write(ModuleName, "Map 載入 Fail，無法執行路徑規劃");
        }

        #endregion

        #region 公開方法（Core 呼叫這些）

        /// <summary>
        /// 載入地圖（檔案路徑或 JSON 字串）
        /// </summary>
        public bool LoadMap(string jsonOrFilePath)
        {
            try
            {
                if (File.Exists(jsonOrFilePath))
                    jsonOrFilePath = File.ReadAllText(jsonOrFilePath);

                LoadMapInternal(jsonOrFilePath);
                return true;
            }
            catch (Exception ex)
            {
                OnMapError?.Invoke($"載入地圖失敗: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 規劃路徑（RouteRequest）
        /// </summary>
        public RouteResponse PlanRoute(RouteRequest request)
        {
            return PlanRoute(request.StartTag, request.WaypointTag, request.EndTag);
        }

        /// <summary>
        /// 規劃路徑（簡易版）
        /// </summary>
        public RouteResponse PlanRoute(int startTag, int endTag)
        {
            return PlanRoute(startTag, -1, endTag);
        }

        /// <summary>
        /// 規劃路徑（帶中繼點）
        /// </summary>
        public RouteResponse PlanRoute(int startTag, int waypointTag, int endTag)
        {
            if (!IsMapLoaded)
                return Fail("地圖尚未載入");

            try
            {
                // TagNumber → ID
                int startId = FindIdByTag(startTag);
                int endId = FindIdByTag(endTag);
                int waypointId = waypointTag > 0 ? FindIdByTag(waypointTag) : -1;

                if (startId < 0) return Fail($"找不到起點 Tag:{startTag}");
                if (endId < 0) return Fail($"找不到終點 Tag:{endTag}");
                if (waypointTag > 0 && waypointId < 0) return Fail($"找不到中繼點 Tag:{waypointTag}");

                // 呼叫 PathFinder
                RouteResult result = _pathFinder.FindRoute(startId, waypointId, endId);

                if (!result.Success)
                    return Fail(result.ErrorMessage);

                // 轉成 Response（內部 ID → 外部 TagNumber）
                var response = new RouteResponse
                {
                    Success = true,
                    TotalDistance = result.TotalDistance,
                    RouteTagNumbers = result.FullPathPoints
                        .Select(p => p.TagNumber)
                        .ToList()
                };

                // 更新 Renderer
                _renderer.HighlightStart = startId;
                _renderer.HighlightWaypoint = waypointId;
                _renderer.HighlightEnd = endId;
                _renderer.CurrentRoute = result;

                // 更新 UI
                UpdateUI(() =>
                {
                    txtResult.Text = FormatRouteResult(result);
                    panelMap.Invalidate();
                });

                // 觸發事件
                var request = new RouteRequest
                {
                    StartTag = startTag,
                    WaypointTag = waypointTag,
                    EndTag = endTag
                };
                OnRoutePlaned?.Invoke(request, response);

                return response;
            }
            catch (Exception ex)
            {
                OnMapError?.Invoke($"路徑規劃失敗: {ex.Message}");
                return Fail(ex.Message);
            }
        }

        /// <summary>
        /// 開始導航
        /// </summary>
        public bool StartNavigation(RouteRequest request)
        {
            var response = PlanRoute(request);
            if (!response.Success) return false;

            _navigationRoute = response.RouteTagNumbers;
            _navigationIndex = 0;
            _isNavigating = true;

            // 回報起點
            ReportNavigationProgress();
            return true;
        }

        /// <summary>
        /// Core 轉發 MR 到站回報
        /// </summary>
        public void ReportArrival(int tagNumber)
        {
            if (!_isNavigating || _navigationRoute == null)
            {
                OnMapError?.Invoke("目前沒有在導航中");
                return;
            }

            int expectedIndex = _navigationIndex + 1;

            if (expectedIndex >= _navigationRoute.Count)
            {
                OnMapError?.Invoke("已經到達終點");
                return;
            }

            if (_navigationRoute[expectedIndex] != tagNumber)
            {
                OnMapError?.Invoke(
                    $"預期 Tag:{_navigationRoute[expectedIndex]}，收到 Tag:{tagNumber}");
                return;
            }

            _navigationIndex = expectedIndex;

            // 更新地圖上 AGV 位置
            UpdateAGVPosition(tagNumber);

            // 回報進度
            ReportNavigationProgress();
        }

        /// <summary>
        /// 取消導航
        /// </summary>
        public void CancelNavigation()
        {
            _isNavigating = false;
            _navigationRoute = null;
            _navigationIndex = 0;

            if (_renderer != null)
                _renderer.CurrentAGVPosition = -1;

            UpdateUI(() => panelMap.Invalidate());
        }
        /// <summary>
        /// 取得所有可用站點的 TagNumber 列表
        /// </summary>
        public List<int> GetAvailableTagNumbers()
        {
            if (_mapData == null) return new List<int>();

            return _mapData.GetStationPoints()
                .Select(p => p.TagNumber)
                .Where(t => t > 0)
                .ToList();
        }
        #endregion

        #region 導航內部方法

        private void ReportNavigationProgress()
        {
            if (_navigationRoute == null) return;

            int currentTag = _navigationRoute[_navigationIndex];
            bool isComplete = _navigationIndex >= _navigationRoute.Count - 1;

            if (isComplete)
            {
                _isNavigating = false;
                OnRouteCompleted?.Invoke(currentTag, _navigationRoute);
            }
            else
            {
                int nextTag = _navigationRoute[_navigationIndex + 1];
                OnRouteProgress?.Invoke(currentTag, nextTag, _navigationIndex, _navigationRoute.Count);
            }
        }

        private void UpdateAGVPosition(int tagNumber)
        {
            if (_renderer == null) return;

            int pointId = FindIdByTag(tagNumber);
            if (pointId >= 0)
            {
                _renderer.CurrentAGVPosition = pointId;
                UpdateUI(() => panelMap.Invalidate());
            }
        }

        private int FindIdByTag(int tagNumber)
        {
            var point = _mapData.Points.FirstOrDefault(p => p.TagNumber == tagNumber);
            return point?.ID ?? -1;
        }

        private RouteResponse Fail(string message)
        {
            return new RouteResponse { Success = false, ErrorMessage = message };
        }

        #endregion

        #region UI 事件

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files|*.json";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LoadMapInternal(File.ReadAllText(ofd.FileName));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"載入地圖失敗：{ex.Message}", "錯誤",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnPlan_Click(object sender, EventArgs e)
        {
            if (!EnsureMapLoaded()) return;

            var start = cboStart.SelectedItem as MapPoint;
            var end = cboEnd.SelectedItem as MapPoint;

            if (start == null || end == null)
            {
                MessageBox.Show("請選擇起點和終點。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var waypoint = cboWaypoint.SelectedItem as MapPoint;

            var response = PlanRoute(
                start.TagNumber,
                waypoint?.TagNumber ?? -1,
                end.TagNumber);

            if (!response.Success)
            {
                txtResult.Text = $"❌ {response.ErrorMessage}";
                ClearRouteDisplay();
            }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (!EnsureMapLoaded()) return;

            var start = cboStart.SelectedItem as MapPoint;
            var end = cboEnd.SelectedItem as MapPoint;

            if (start == null || end == null)
            {
                MessageBox.Show("請選擇起點和終點。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var waypoint = cboWaypoint.SelectedItem as MapPoint;

            var request = new RouteRequest
            {
                StartTag = start.TagNumber,
                WaypointTag = waypoint?.TagNumber ?? -1,
                EndTag = end.TagNumber
            };

            bool ok = StartNavigation(request);

            if (ok)
                txtResult.AppendText(Environment.NewLine + "🚀 導航已開始");
            else
                txtResult.AppendText(Environment.NewLine + "❌ 導航啟動失敗");
        }

        private void PanelMap_Paint(object sender, PaintEventArgs e)
        {
            if (_renderer == null) return;
            _renderer.Render(e.Graphics, panelMap);
        }

        private void PanelMap_Resize(object sender, EventArgs e)
        {
            if (_renderer != null)
            {
                _renderer.InvalidateTransform();
                panelMap.Invalidate();
            }
        }

        private void DisplayOption_Changed(object sender, EventArgs e)
        {
            SyncDisplayOptions();
            panelMap.Invalidate();
        }

        #endregion

        #region 地圖載入

        private void TryAutoLoad()
        {
            try
            {
                string defaultPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "map.json");
                if (File.Exists(defaultPath))
                    LoadMapInternal(File.ReadAllText(defaultPath));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AGVMapControl] TryAutoLoad: {ex.Message}");
            }
        }

        private void LoadMapInternal(string json)
        {
            _mapData = new MapDataManager();
            _mapData.LoadFromJson(json);

            _renderer = new MapRenderer(_mapData);
            _pathFinder = new PathFinder(_mapData);

            SyncDisplayOptions();
            PopulateComboBoxes();
            ClearRouteDisplay();

            txtResult.Text = _mapData.GetMapInfo();
            panelMap.Invalidate();
        }

        #endregion

        #region 顯示選項

        private void SyncDisplayOptions()
        {
            if (_renderer == null) return;
            _renderer.Options.ShowLabels = chkShowLabels.Checked;
            _renderer.Options.ShowPaths = chkShowPaths.Checked;
            _renderer.Options.ShowPolygons = chkShowPolygons.Checked;
            _renderer.Options.ShowLegend = chkShowLegend.Checked;
            _renderer.Options.ShowVirtualPoints = chkShowVirtualPoints.Checked;
            _renderer.InvalidateTransform();
        }

        #endregion

        #region ComboBox

        private void PopulateComboBoxes()
        {
            if (_mapData == null) return;
            var stationPoints = _mapData.GetStationPoints();

            BindCombo(cboStart, stationPoints);
            BindComboWithEmpty(cboWaypoint, stationPoints);
            BindCombo(cboEnd, stationPoints);
        }

        private void BindCombo(ComboBox cbo, List<MapPoint> points)
        {
            cbo.DataSource = null;
            cbo.Items.Clear();
            foreach (var pt in points) cbo.Items.Add(pt);
            cbo.SelectedIndex = -1;
        }

        private void BindComboWithEmpty(ComboBox cbo, List<MapPoint> points)
        {
            cbo.DataSource = null;
            cbo.Items.Clear();
            cbo.Items.Add("(無)");
            foreach (var pt in points) cbo.Items.Add(pt);
            cbo.SelectedIndex = 0;
        }

        #endregion

        #region Helper

        private bool EnsureMapLoaded()
        {
            if (!IsMapLoaded)
            {
                MessageBox.Show("請先載入地圖。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private string FormatRouteResult(RouteResult route)
        {
            var lines = new List<string>
            {
                "✔ 路徑規劃成功",
                "",
                $"總距離: {route.TotalDistance:F2}",
                $"路徑點數: {route.FullPath.Count}",
            };

            if (route.PathToWaypoint != null)
            {
                lines.Add("");
                lines.Add($"起點→中繼: {route.DistanceToWaypoint:F2} ({route.PathToWaypoint.Count} 點)");
                lines.Add($"中繼→終點: {route.DistanceFromWaypoint:F2} ({route.PathFromWaypoint.Count} 點)");
            }

            lines.Add("");
            lines.Add("路徑 (TagNumber):");
            foreach (var pt in route.FullPathPoints)
                lines.Add($"  → Tag:{pt.TagNumber}");

            return string.Join(Environment.NewLine, lines);
        }

        private void ClearRouteDisplay()
        {
            if (_renderer != null)
            {
                _renderer.HighlightStart = -1;
                _renderer.HighlightWaypoint = -1;
                _renderer.HighlightEnd = -1;
                _renderer.CurrentAGVPosition = -1;
                _renderer.CurrentRoute = null;
            }
            panelMap.Invalidate();
        }

        /// <summary>
        /// 安全更新 UI（處理跨執行緒）
        /// </summary>
        private void UpdateUI(Action action)
        {
            if (!IsHandleCreated) return;
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        #endregion

        #region Dispose

        private bool _disposed;

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 直接清狀態，不呼叫 UpdateUI
                    _isNavigating = false;
                    _navigationRoute = null;
                    _navigationIndex = 0;

                    _renderer?.Dispose();
                    components?.Dispose();
                }
                _disposed = true;
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}