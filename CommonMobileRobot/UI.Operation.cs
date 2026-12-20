using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MobileRobot;

namespace AML
{
    /// <summary>Operation 頁 (PageOp)：左側地圖，右側 MR 狀態 / UR 手臂 / mr_step / 操作按鈕</summary>
    public partial class UI
    {
        private static readonly Color OpColorOk = Color.ForestGreen;
        private static readonly Color OpColorWarn = Color.DarkOrange;
        private static readonly Color OpColorNg = Color.Red;
        private static readonly Color OpColorText = SystemColors.ControlText;

        private Panel pnlOpMap;
        private Rectangle _mapDetailBounds;
        private volatile bool _opStepRefreshing;

        private void InitialOperationPage()
        {
            pnlOpMap = operationPage1.pnlOpMap;
            operationPage1.btnNavigation.Click += btnNavigation_Click;
            operationPage1.btnInterrupt.Click += btnInterrupt_Click;
            operationPage1.btnDispatch.Click += btnDispatch_Click;
            operationPage1.btnCycle.Click += btnCycle_Click;
            operationPage1.btnMRDetail.Click += btnMRDetail_Click;
            operationPage1.btnCharging.Click += btnCharging_Click;
            operationPage1.btnManualMove.Click += btnManualMove_Click;
            operationPage1.btnCamera.Click += btnCamera_Click;
            operationPage1.btnDiagnostics.Click += btnDiagnostics_Click;
            operationPage1.btnEmergencyStop.Click += btnEmergencyStop_Click;

            _mapDetailBounds = agvMapControl1.Bounds;
            Optab.SelectedIndexChanged += (s, e) => PlaceMap();
            PlaceMap();
        }

        // ============================
        // 地圖：agvMapControl1 只有一個實例，Operation 頁顯示精簡版，Dispatch 頁顯示完整版
        // ============================
        private void PlaceMap()
        {
            if (Optab.SelectedTab == PageOp) MoveMap(pnlOpMap, true);
            else if (Optab.SelectedTab == PageDispatchDetail) MoveMap(PageDispatchDetail, false);
        }

        private void MoveMap(Control host, bool compact)
        {
            if (agvMapControl1.Parent == host) return;
            agvMapControl1.Parent = host;
            agvMapControl1.Dock = compact ? DockStyle.Fill : DockStyle.None;
            if (!compact) agvMapControl1.Bounds = _mapDetailBounds;
            agvMapControl1.CompactView = compact;
        }

        // ============================
        // 更新 (Timer1，每秒)
        // ============================
        private void RefreshOperationPage()
        {
            if (pnlOpMap == null || SystemPanel.SelectedTab != tabMain || Optab.SelectedTab != PageOp) return;
            operationPage1.UpdateMrStatus(mrControl1.MrConnectionState, mrControl1.IsConnected, mrControl1.LastState, mrControl1.PoseX, mrControl1.PoseY, mrControl1.PoseTheta);
            operationPage1.UpdateUrStatus(mrControl1.UR, mrControl1.Buffer);
            RefreshOpStepList();
        }

        private static void SetOp(Label label, string text, Color color)
        {
            if (label.Text != text) label.Text = text;
            if (label.ForeColor != color) label.ForeColor = color;
        }

        // ============================
        // mr_step：執行中 Mission 的所有 Step；閒置時顯示最近一筆 Mission
        // ============================
        private void RefreshOpStepList()
        {
            if (_opStepRefreshing) return;
            _opStepRefreshing = true;
            string liveId = Core.CurrentMissionId;
            Task.Run(() =>
            {
                try
                {
                    bool live = !string.IsNullOrEmpty(liveId);
                    var header = MrmpDb.GetMissionHeader(liveId);
                    if (header == null) return;     // DB 讀取失敗，保留目前畫面
                    DataRow mission = header.Rows.Count > 0 ? header.Rows[0] : null;
                    string missionId = mission != null ? mission["mission_id"].ToString() : liveId;
                    DataTable steps = null;
                    if (!string.IsNullOrEmpty(missionId))
                    {
                        steps = MrmpDb.GetStepList(missionId);
                        if (steps == null) return;
                    }
                    string title = string.IsNullOrEmpty(missionId)
                        ? "mr_step：無 Mission"
                        : (live ? "mr_step：Mission " : "mr_step：閒置，上一筆 Mission ") + missionId + (mission != null ? " (" + mission["state"] + ")" : "");
                    if (IsDisposed) return;
                    BeginInvoke(new MethodInvoker(() => operationPage1.SetStepList(title, missionId, live, steps)));
                }
                catch { }
                finally { _opStepRefreshing = false; }
            });
        }
    }
}
