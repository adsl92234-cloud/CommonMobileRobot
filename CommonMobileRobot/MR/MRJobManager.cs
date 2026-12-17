using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using AML;

namespace MobileRobot
{
    /// <summary>MR 取放 Job (整批下發，存於 MySQL mr_job)</summary>
    public class MRJob
    {
        public enum JobAction { Load, Unload }
        public enum JobStatus { Pending, Running, Done, Error }

        public int JobId;
        public string BatchId;
        public int Seq;
        public JobAction Action;
        public int StationNo;
        public string E84Channel = "";
        public string E84Id = "";
        public JobStatus Status = JobStatus.Pending;
        public string Step = "";
        public int ErrorCode;
    }

    /// <summary>接收 Core 下發的 Job 批次、存入 MySQL，並依序執行 (走動 -> E84 交握 -> Robot 取放 -> E84 完成)</summary>
    public class MRJobManager
    {
        private const string Table = "mr_job";
        private const int UrTimeoutMs = 120000;

        private readonly MRControl mr;
        private readonly AML_LogPage Log = new AML_LogPage();
        private int running;

        /// <summary>依 Job 取得路徑 (由 Core/AGVMap 提供)，走 MRControl.MoveAsync (VDA 5050 Order)</summary>
        public Func<MRJob, MapRouteData> RouteProvider;

        /// <summary>自訂走動邏輯 (優先於 RouteProvider)，回傳 true 表示已到站</summary>
        public Func<MRJob, Task<bool>> MoveToStation;

        /// <summary>Job 狀態變更通知</summary>
        public event Action<MRJob> JobChanged;

        public MRJobManager(MRControl mrControl)
        {
            mr = mrControl;
        }

        public void CreateTable()
        {
            MySQL.Raw("CREATE TABLE IF NOT EXISTS " + Table + " ("
                + "JobId INT AUTO_INCREMENT PRIMARY KEY,"
                + "BatchId VARCHAR(64) NOT NULL,"
                + "Seq INT NOT NULL,"
                + "Action VARCHAR(16) NOT NULL,"
                + "StationNo INT NOT NULL,"
                + "E84Channel VARCHAR(16) NOT NULL DEFAULT '',"
                + "E84Id VARCHAR(16) NOT NULL DEFAULT '',"
                + "Status VARCHAR(16) NOT NULL DEFAULT 'Pending',"
                + "Step VARCHAR(32) NOT NULL DEFAULT '',"
                + "ErrorCode INT NOT NULL DEFAULT 0,"
                + "UpdateTime DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,"
                + "INDEX idx_batch (BatchId, Seq))");
        }

        /// <summary>整批寫入 MySQL (Pending)</summary>
        public void SubmitBatch(string batchId, IList<MRJob> jobs)
        {
            for (int i = 0; i < jobs.Count; i++)
            {
                MRJob job = jobs[i];
                job.BatchId = batchId;
                job.Seq = i + 1;
                if (job.StationNo < 1 || job.StationNo > 7)
                    throw new ArgumentException("StationNo must be 1~7: " + job.StationNo);
                MySQL.Raw("INSERT INTO " + Table + " (BatchId,Seq,Action,StationNo,E84Channel,E84Id) VALUES ('"
                    + Esc(batchId) + "'," + job.Seq + ",'" + job.Action + "'," + job.StationNo + ",'" + Esc(job.E84Channel) + "','" + Esc(job.E84Id) + "')");
            }
        }

        /// <summary>依 Seq 執行批次中尚未完成的 Job (重啟後可續做 Pending；Running 需人工確認)</summary>
        public async Task<bool> RunBatchAsync(string batchId)
        {
            if (Interlocked.Exchange(ref running, 1) == 1)
                return false;
            try
            {
                List<MRJob> jobs = LoadBatch(batchId);
                for (int i = 0; i < jobs.Count; i++)
                {
                    MRJob job = jobs[i];
                    if (job.Status != MRJob.JobStatus.Pending)
                        continue;

                    MRJob next = i + 1 < jobs.Count ? jobs[i + 1] : null;
                    bool swap = job.Action == MRJob.JobAction.Unload && next != null
                        && next.Action == MRJob.JobAction.Load && next.StationNo == job.StationNo;

                    if (!await RunJobAsync(job, swap ? next : null))
                        return false;
                    if (swap)
                        i++;
                }
                return true;
            }
            finally
            {
                Interlocked.Exchange(ref running, 0);
            }
        }

        private async Task<bool> RunJobAsync(MRJob job, MRJob swapLoad)
        {
            SetState(job, MRJob.JobStatus.Running, "Move", 0);
            if (swapLoad != null)
                SetState(swapLoad, MRJob.JobStatus.Running, "Move", 0);

            if (MoveToStation != null)
            {
                if (!await MoveToStation(job))
                    return Fail(job, swapLoad, "Move", AlarmTable.MRDockFail);
            }
            else if (RouteProvider != null)
            {
                MapRouteData route = RouteProvider(job);
                if (route == null || !await mr.MoveAsync(route))
                    return Fail(job, swapLoad, "Move", AlarmTable.MRDockFail);
            }

            var e84 = mr.E84Cantops;
            bool handshakeStarted = e84 != null && e84.BeginStandaloneHandshakeLog(0, "JOB", swapLoad != null);
            bool success = false;
            try
            {
                SetState(job, MRJob.JobStatus.Running, "E84Ready", 0);
                bool ready;
                if (swapLoad != null)
                    ready = await mr.E84SwapStartAsync(job.StationNo, swapLoad.StationNo);
                else if (job.Action == MRJob.JobAction.Unload)
                    ready = await mr.E84UnloadStartAsync(job.StationNo);
                else
                    ready = await mr.E84LoadStartAsync(job.StationNo);
                if (!ready)
                    return Fail(job, swapLoad, "E84Ready", AlarmTable.E84GoHoAvTimeout);

                if (!await TransferAsync(job))
                    return false;

                success = swapLoad == null || await TransferAsync(swapLoad);
                return success;
            }
            finally
            {
                if (handshakeStarted && !success)
                    e84.EndStandaloneHandshakeLog(0, "FAILED");
            }
        }

        /// <summary>BUSY ON -> Robot 取/放 -> BUSY OFF/COMPT</summary>
        private async Task<bool> TransferAsync(MRJob job)
        {
            SetState(job, MRJob.JobStatus.Running, "E84Busy", 0);
            if (!await mr.E84TransferStartAsync())
                return Fail(job, null, "E84Busy", AlarmTable.E84TransferStartFail);

            SetState(job, MRJob.JobStatus.Running, "Robot", 0);
            bool ok = await RobotAsync(job);
            if (!ok)
                return Fail(job, null, "Robot", AlarmTable.URAckFailBase + (int)(job.Action == MRJob.JobAction.Unload ? UR_Robot.URCommand.Get : UR_Robot.URCommand.Put));

            SetState(job, MRJob.JobStatus.Running, "E84Finish", 0);
            if (!await mr.E84TransferFinishAsync())
                return Fail(job, null, "E84Finish", AlarmTable.E84TransferFinishFail);

            SetState(job, MRJob.JobStatus.Done, "Done", 0);
            return true;
        }

        private Task<bool> RobotAsync(MRJob job)
        {
            UR_Robot ur = mr.UR;
            UR_Robot.URCommand cmd = job.Action == MRJob.JobAction.Unload ? UR_Robot.URCommand.Get : UR_Robot.URCommand.Put;
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
            Action<UR_Robot.URCommand, bool, string> handler = null;
            handler = (c, success, reason) =>
            {
                if (c != cmd)
                    return;
                ur.CommandCompleted -= handler;
                tcs.TrySetResult(success);
            };
            ur.CommandCompleted += handler;

            bool sent = cmd == UR_Robot.URCommand.Get
                ? ur.CmdGet(UR_Robot.RobotStageType.STATION, job.StationNo)
                : ur.CmdPut(UR_Robot.RobotStageType.STATION, job.StationNo);
            if (!sent)
            {
                ur.CommandCompleted -= handler;
                return Task.FromResult(false);
            }

            Task.Delay(UrTimeoutMs).ContinueWith(t =>
            {
                ur.CommandCompleted -= handler;
                tcs.TrySetResult(false);
            });
            return tcs.Task;
        }

        private bool Fail(MRJob job, MRJob swapLoad, string step, int alid)
        {
            Log.WriteSystemLog("MRJob", "Job " + job.JobId + " fail at " + step + " ALID=" + alid);
            SetState(job, MRJob.JobStatus.Error, step, alid);
            if (swapLoad != null)
                SetState(swapLoad, MRJob.JobStatus.Error, step, alid);
            mr.E84Reset();
            return false;
        }

        private void SetState(MRJob job, MRJob.JobStatus status, string step, int errorCode)
        {
            job.Status = status;
            job.Step = step;
            job.ErrorCode = errorCode;
            MySQL.Raw("UPDATE " + Table + " SET Status='" + status + "',Step='" + step + "',ErrorCode=" + errorCode
                + ",UpdateTime=NOW() WHERE JobId=" + job.JobId);
            if (JobChanged != null)
                JobChanged(job);
        }

        private List<MRJob> LoadBatch(string batchId)
        {
            List<MRJob> list = new List<MRJob>();
            DataTable dt = MySQL.Read2DArray_Data("JobId,BatchId,Seq,Action,StationNo,E84Channel,E84Id,Status,Step,ErrorCode",
                Table, "BatchId = '" + Esc(batchId) + "' ORDER BY Seq");
            if (dt == null)
                return list;
            foreach (DataRow row in dt.Rows)
            {
                MRJob job = new MRJob();
                job.JobId = Convert.ToInt32(row["JobId"]);
                job.BatchId = Convert.ToString(row["BatchId"]);
                job.Seq = Convert.ToInt32(row["Seq"]);
                job.Action = (MRJob.JobAction)Enum.Parse(typeof(MRJob.JobAction), Convert.ToString(row["Action"]));
                job.StationNo = Convert.ToInt32(row["StationNo"]);
                job.E84Channel = Convert.ToString(row["E84Channel"]);
                job.E84Id = Convert.ToString(row["E84Id"]);
                job.Status = (MRJob.JobStatus)Enum.Parse(typeof(MRJob.JobStatus), Convert.ToString(row["Status"]));
                job.Step = Convert.ToString(row["Step"]);
                job.ErrorCode = Convert.ToInt32(row["ErrorCode"]);
                list.Add(job);
            }
            return list;
        }

        private static string Esc(string text)
        {
            return (text ?? "").Replace("\\", "\\\\").Replace("'", "''");
        }
    }
}
