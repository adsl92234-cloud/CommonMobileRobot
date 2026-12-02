using System;
using System.Linq;
using System.Threading.Tasks;
using AGVMap;
using MobileRobot;

namespace AML
{
    /// <summary>窄巷進出實機測試 (UI 主畫面測試按鈕使用)</summary>
    public partial class CoreControl
    {
        public class LaneTestParam
        {
            public string Station;
            public UR_Robot.RobotStageType Tool = UR_Robot.RobotStageType.TOOL;
            public int StationSlot = 1;
            public int MrSlot = 1;
            public bool DoTransfer;
            public bool Pick = true;
        }

        private volatile bool _laneTestBusy;
        public bool LaneTestBusy => _laneTestBusy;

        /// <summary>測試面板站點清單 (地圖具名點位)</summary>
        public string[] GetMapStationNames()
        {
            if (MR_PathFinder == null || !MR_PathFinder.IsMapLoaded) return new string[0];
            return MR_PathFinder.GetNamedPoints().Select(p => p.Name).Distinct().OrderBy(n => n).ToArray();
        }

        public int DefaultMrSlot => Mobile_Robot?.MrBufferSlot ?? 1;

        /// <summary>清除窄巷記憶 (translate 失敗後人工復歸用)</summary>
        public void ClearLaneMemory()
        {
            Log.WriteSystemLog("LaneTest", $"清除窄巷記錄 (原為 {Mobile_Robot.CurrentInteractionStation ?? "無"})");
            Mobile_Robot.CurrentInteractionStation = null;
        }

        /// <summary>依序移動到 stations，最後一站可選擇執行 UR 取放；背景執行，回傳 null 表成功，否則失敗原因</summary>
        public Task<string> RunLaneTestAsync(string title, string[] stations, LaneTestParam prm)
        {
            lock (_autoRunLock)
            {
                if (Busy || _laneTestBusy)
                {
                    Log.WriteSystemLog("LaneTest", $"{title} 觸發失敗：流程執行中");
                    return Task.FromResult("流程執行中，請待完成或先 Interrupt");
                }
                _laneTestBusy = true;
                BreakFlag = false;
            }
            return Task.Run(() =>
            {
                try
                {
                    if (!MR_PathFinder.IsMapLoaded) return "地圖尚未載入";
                    Log.WriteSystemLog("LaneTest", $"{title} 開始：{string.Join(" → ", stations)}");
                    foreach (var name in stations)
                    {
                        var pt = MR_PathFinder.FindStationByName(name);
                        if (pt == null) return "地圖找不到站點 " + name;
                        Log.WriteSystemLog("LaneTest", $"前往 {name} (目前窄巷節點 {Mobile_Robot.CurrentInteractionStation ?? "無"})");
                        if (!MoveToMapPoint(pt, out string reason)) return $"前往 {name} 失敗：{reason}";
                    }
                    if (prm != null && prm.DoTransfer)
                    {
                        string stName = stations.Length > 0 ? stations.Last() : (prm.Station ?? Mobile_Robot.CurrentInteractionStation ?? "");
                        var st = new MrStation { StationId = stName, MapName = stName, UrStage = prm.Tool.ToString() };
                        Log.WriteSystemLog("LaneTest", $"UR {(prm.Pick ? "Pick" : "Place")}：{prm.Tool} slot {prm.StationSlot} ↔ MR slot {prm.MrSlot}");
                        //if (!(Mobile_Robot.UR?.IsReady ?? false)) return "UR 未就緒";
                        if (!UrTransferAndWait(st, prm.StationSlot, prm.MrSlot, prm.Pick, out string urReason)) return "UR 取放失敗：" + (urReason ?? "UrFail");
                    }
                    Log.WriteSystemLog("LaneTest", $"{title} 完成");
                    return null;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
                finally
                {
                    _laneTestBusy = false;
                }
            }).ContinueWith(t =>
            {
                string r = t.Result;
                if (r != null)
                {
                    if (BreakFlag) r = "使用者中斷";
                    Log.WriteSystemLog("LaneTest", $"{title} 失敗：{r}");
                }
                return r;
            });
        }
    }
}
