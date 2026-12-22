using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Newtonsoft.Json;
using MySql.Data.MySqlClient;

namespace AML
{
    /// <summary>
    /// MRMP Mission 相關資料表存取 (mr_mission / mr_step / mr_station / mr_event_log)。
    /// 連線字串沿用 MySQL.ConnString。
    /// </summary>
    public static class MrmpDb
    {
        private static readonly object _lock = new object();

        //===== 建表 (不存在才建立) =====
        public static void EnsureTables()
        {
            Exec(@"CREATE TABLE IF NOT EXISTS mr_mission (
                    mission_id VARCHAR(64) NOT NULL PRIMARY KEY,
                    job_id VARCHAR(64) NULL,
                    command_type VARCHAR(32) NULL,
                    state VARCHAR(16) NOT NULL,
                    priority INT NOT NULL DEFAULT 0,
                    plan_json MEDIUMTEXT NULL,
                    error VARCHAR(255) NULL,
                    create_time DATETIME NOT NULL,
                    start_time DATETIME NULL,
                    end_time DATETIME NULL,
                    INDEX idx_state (state))");
            var col = Select("1", "information_schema.COLUMNS", "TABLE_SCHEMA=DATABASE() AND TABLE_NAME='mr_mission' AND COLUMN_NAME='priority'");
            if (col == null || col.Rows.Count == 0)
                Exec("ALTER TABLE mr_mission ADD COLUMN priority INT NOT NULL DEFAULT 0");
            Exec(@"CREATE TABLE IF NOT EXISTS mr_step (
                    mission_id VARCHAR(64) NOT NULL,
                    seq INT NOT NULL,
                    station_id VARCHAR(64) NOT NULL,
                    action_id VARCHAR(32) NOT NULL,
                    carrier_id VARCHAR(64) NULL,
                    mrmp_action VARCHAR(32) NULL,
                    action_param TEXT NULL,
                    source_tool_port INT NULL,
                    target_tool_port INT NULL,
                    buffer_slot INT NULL,
                    feeder_id VARCHAR(64) NULL,
                    source_station VARCHAR(64) NULL,
                    target_station VARCHAR(64) NULL,
                    create_time DATETIME NULL,
                    start_time DATETIME NULL,
                    end_time DATETIME NULL,
                    state VARCHAR(16) NOT NULL,
                    error VARCHAR(255) NULL,
                    PRIMARY KEY (mission_id, seq))");
            foreach (var stepColumn in new[] { "source_tool_port", "target_tool_port", "buffer_slot" })
            {
                var stepCol = Select("1", "information_schema.COLUMNS", "TABLE_SCHEMA=DATABASE() AND TABLE_NAME='mr_step' AND COLUMN_NAME='" + stepColumn + "'");
                if (stepCol == null || stepCol.Rows.Count == 0)
                    Exec("ALTER TABLE mr_step ADD COLUMN " + stepColumn + " INT NULL");
            }
            if (!ColumnExists("mr_step", "feeder_id"))
                Exec("ALTER TABLE mr_step ADD COLUMN feeder_id VARCHAR(64) NULL AFTER buffer_slot");
            foreach (var column in new[] { "source_station", "target_station" })
                if (!ColumnExists("mr_step", column))
                    Exec("ALTER TABLE mr_step ADD COLUMN " + column + " VARCHAR(64) NULL");
            foreach (var column in new[] { "create_time", "start_time", "end_time" })
                if (!ColumnExists("mr_step", column))
                    Exec("ALTER TABLE mr_step ADD COLUMN " + column + " DATETIME NULL");
            Exec(@"CREATE TABLE IF NOT EXISTS mr_station (
                    station_id VARCHAR(64) NOT NULL PRIMARY KEY,
                    name VARCHAR(64) NULL,
                    type VARCHAR(32) NOT NULL DEFAULT 'WORK_STATION',
                    map_name VARCHAR(64) NULL,
                    e84_1_id VARCHAR(16) NULL,
                    e84_1_ch INT NULL,
                    e84_2_id VARCHAR(16) NULL,
                    e84_2_ch INT NULL,
                    e84_enable TINYINT(1) NOT NULL DEFAULT 1,
                    ur_stage VARCHAR(16) NULL,
                    `enable` TINYINT NOT NULL DEFAULT 1,
                    update_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP)");
            MigrateStationTable();
            Exec(@"CREATE TABLE IF NOT EXISTS mr_event_log (
                    id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    mission_id VARCHAR(64) NULL,
                    event_type VARCHAR(32) NOT NULL,
                    location_id VARCHAR(64) NULL,
                    carrier_id VARCHAR(64) NULL,
                    details_json TEXT NULL,
                    event_time DATETIME NOT NULL,
                    sent TINYINT NOT NULL DEFAULT 0,
                    INDEX idx_sent (sent))");
        }

        private static bool ColumnExists(string table, string column)
        {
            var dt = Select("1", "information_schema.COLUMNS", "TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@t AND COLUMN_NAME=@c", P("@t", table), P("@c", column));
            return dt != null && dt.Rows.Count > 0;
        }

        /// <summary>舊版 mr_station (e84_index / e84_station_no / ur_target / ur_slot、e84_id / e84_ch) 轉為新欄位</summary>
        private static void MigrateStationTable()
        {
            if (ColumnExists("mr_station", "e84_index") && !ColumnExists("mr_station", "e84_1_id"))
            {
                Exec("ALTER TABLE mr_station CHANGE e84_index e84_1_id VARCHAR(16) NULL DEFAULT NULL");
                // 舊版 e84_index 為 E84 模組序號，-1 / 0 不是有效的 RS232 ID
                Exec("UPDATE mr_station SET e84_1_id=NULL WHERE e84_1_id IN ('-1','0')");
            }
            if (ColumnExists("mr_station", "e84_id") && !ColumnExists("mr_station", "e84_1_id"))
                Exec("ALTER TABLE mr_station CHANGE e84_id e84_1_id VARCHAR(16) NULL DEFAULT NULL");
            if (ColumnExists("mr_station", "e84_station_no") && !ColumnExists("mr_station", "e84_1_ch"))
                Exec("ALTER TABLE mr_station CHANGE e84_station_no e84_1_ch INT NULL DEFAULT NULL");
            if (ColumnExists("mr_station", "e84_ch") && !ColumnExists("mr_station", "e84_1_ch"))
                Exec("ALTER TABLE mr_station CHANGE e84_ch e84_1_ch INT NULL DEFAULT NULL");
            if (!ColumnExists("mr_station", "e84_2_id"))
                Exec("ALTER TABLE mr_station ADD COLUMN e84_2_id VARCHAR(16) NULL DEFAULT NULL AFTER e84_1_ch");
            if (!ColumnExists("mr_station", "e84_2_ch"))
                Exec("ALTER TABLE mr_station ADD COLUMN e84_2_ch INT NULL DEFAULT NULL AFTER e84_2_id");
            if (!ColumnExists("mr_station", "e84_enable"))
                Exec("ALTER TABLE mr_station ADD COLUMN e84_enable TINYINT(1) NOT NULL DEFAULT 1 AFTER e84_2_ch");
            // 舊版 e84_stn (STN 編號) 改為 e84_enable，WORK_STATION 原本一律做 E84，轉換後皆為 1
            if (ColumnExists("mr_station", "e84_stn"))
                Exec("ALTER TABLE mr_station DROP COLUMN e84_stn");
            if (ColumnExists("mr_station", "ur_target") && !ColumnExists("mr_station", "ur_stage"))
                Exec("ALTER TABLE mr_station CHANGE ur_target ur_stage VARCHAR(16) NULL DEFAULT NULL");
            if (ColumnExists("mr_station", "ur_slot"))
                Exec("ALTER TABLE mr_station DROP COLUMN ur_slot");
            if (!ColumnExists("mr_station", "enable"))
                Exec("ALTER TABLE mr_station ADD COLUMN `enable` TINYINT NOT NULL DEFAULT 1");
            if (!ColumnExists("mr_station", "update_time"))
            {
                Exec("ALTER TABLE mr_station ADD COLUMN update_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
                // 既有資料列加欄位後會是 0000-00-00，.NET 讀取會出錯
                Exec("UPDATE mr_station SET update_time=NOW()");
            }
            // CHARGE_STATION 不做 E84 / UR，這些欄位必須允許 NULL
            if (!IsNullable("mr_station", "e84_1_ch"))
                Exec("ALTER TABLE mr_station MODIFY e84_1_ch INT NULL DEFAULT NULL");
            if (!IsNullable("mr_station", "ur_stage"))
                Exec("ALTER TABLE mr_station MODIFY ur_stage VARCHAR(16) NULL DEFAULT NULL");

            var typeCol = Select("COLUMN_DEFAULT", "information_schema.COLUMNS", "TABLE_SCHEMA=DATABASE() AND TABLE_NAME='mr_station' AND COLUMN_NAME='type'");
            if (typeCol != null && typeCol.Rows.Count > 0 && typeCol.Rows[0][0].ToString().Trim('\'') != MrStationType.WorkStation)
                Exec("ALTER TABLE mr_station MODIFY type VARCHAR(32) NOT NULL DEFAULT 'WORK_STATION'");
            Exec("UPDATE mr_station SET type='WORK_STATION' WHERE type IN ('Station','Tool','')");
            Exec("UPDATE mr_station SET type='CHARGE_STATION' WHERE type IN ('Charger','Charge')");
            Exec("UPDATE mr_station SET ur_stage='TOOL' WHERE type='WORK_STATION' AND ur_stage IN ('Tool','Stocker','')");
            Exec("UPDATE mr_station SET ur_stage='STATION' WHERE type='WORK_STATION' AND ur_stage='Station'");
            Exec(@"UPDATE mr_station SET e84_1_id=NULL, e84_1_ch=NULL, e84_2_id=NULL, e84_2_ch=NULL, e84_enable=0, ur_stage=NULL
                   WHERE type='CHARGE_STATION' AND (e84_1_id IS NOT NULL OR e84_1_ch IS NOT NULL OR e84_2_id IS NOT NULL OR e84_2_ch IS NOT NULL OR e84_enable<>0 OR ur_stage IS NOT NULL)");
        }

        private static bool IsNullable(string table, string column)
        {
            var dt = Select("IS_NULLABLE", "information_schema.COLUMNS", "TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@t AND COLUMN_NAME=@c", P("@t", table), P("@c", column));
            return dt == null || dt.Rows.Count == 0 || string.Equals(dt.Rows[0][0].ToString(), "YES", StringComparison.OrdinalIgnoreCase);
        }

        //===== Station =====
        private static MrStation ToStation(DataRow row)
        {
            return new MrStation
            {
                StationId = row["station_id"].ToString(),
                Name = row["name"].ToString(),
                Type = MrStationType.Normalize(row["type"].ToString()),
                MapName = row["map_name"].ToString(),
                E84Id1 = StrOrNull(row["e84_1_id"]),
                E84Ch1 = IntOrNull(row["e84_1_ch"]),
                E84Id2 = StrOrNull(row["e84_2_id"]),
                E84Ch2 = IntOrNull(row["e84_2_ch"]),
                E84Enable = Convert.ToInt32(row["e84_enable"]) != 0,
                UrStage = StrOrNull(row["ur_stage"]),
                Enable = Convert.ToInt32(row["enable"]) != 0,
                UpdateTime = row["update_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["update_time"])
            };
        }

        private static string StrOrNull(object value) { return value == DBNull.Value ? null : value.ToString().Trim(); }
        private static int? IntOrNull(object value) { return value == DBNull.Value ? (int?)null : Convert.ToInt32(value); }

        public static MrStation GetStation(string stationId)
        {
            var dt = Select("*", "mr_station", "station_id=@id", P("@id", stationId));
            if (dt == null || dt.Rows.Count == 0) return null;
            return ToStation(dt.Rows[0]);
        }

        /// <summary>取得第一筆已啟用、指定類型的站點 (例如充電站)，找不到回傳 null</summary>
        public static MrStation GetFirstStationByType(string type)
        {
            var dt = Select("*", "mr_station", "type=@type AND `enable`=1 ORDER BY station_id", P("@type", type));
            if (dt == null || dt.Rows.Count == 0) return null;
            return ToStation(dt.Rows[0]);
        }

        public static void UpsertStation(MrStation station)
        {
            string type = MrStationType.Normalize(station.Type);
            bool work = type == MrStationType.WorkStation;
            // CHARGE_STATION 不做 E84 / UR，相關欄位一律寫 NULL
            Exec(@"REPLACE INTO mr_station (station_id,name,type,map_name,e84_1_id,e84_1_ch,e84_2_id,e84_2_ch,e84_enable,ur_stage,`enable`)
                   VALUES (@id,@name,@type,@map,@e84id1,@e84ch1,@e84id2,@e84ch2,@e84en,@urs,@en)",
                P("@id", station.StationId), P("@name", station.Name), P("@type", type), P("@map", station.MapName),
                P("@e84id1", work && !string.IsNullOrWhiteSpace(station.E84Id1) ? station.E84Id1.Trim() : null),
                P("@e84ch1", work ? station.E84Ch1 : null),
                P("@e84id2", work && !string.IsNullOrWhiteSpace(station.E84Id2) ? station.E84Id2.Trim() : null),
                P("@e84ch2", work ? station.E84Ch2 : null),
                P("@e84en", work && station.E84Enable ? 1 : 0),
                P("@urs", work ? (string.IsNullOrWhiteSpace(station.UrStage) ? "TOOL" : station.UrStage.Trim()) : null),
                P("@en", station.Enable ? 1 : 0));
        }

        public static void DeleteStation(string stationId)
        {
            Exec("DELETE FROM mr_station WHERE station_id=@id", P("@id", stationId));
        }

        public static int CountStations()
        {
            var dt = Select("COUNT(*)", "mr_station", "1=1");
            return dt == null || dt.Rows.Count == 0 ? 0 : Convert.ToInt32(dt.Rows[0][0]);
        }

        public static DataTable GetStationList()
        {
            return Select("*", "mr_station", "1=1 ORDER BY station_id");
        }

        /// <summary>取得全部站點 (含停用)，依 station_id 排序；供 UI 選擇 Cycle 站點用</summary>
        public static List<MrStation> GetAllStations()
        {
            var list = new List<MrStation>();
            var dt = GetStationList();
            if (dt == null) return list;
            foreach (DataRow row in dt.Rows)
                list.Add(ToStation(row));
            return list;
        }

        //===== Mission =====
        public static bool MissionExists(string missionId)
        {
            var dt = Select("1", "mr_mission", "mission_id=@id", P("@id", missionId));
            return dt != null && dt.Rows.Count > 0;
        }

        public static void InsertMission(MrMission mission)
        {
            lock (_lock)
            {
                using (var conn = new MySqlConnection(MySQL.ConnString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        ExecInTransaction(conn, transaction, @"INSERT INTO mr_mission (mission_id,job_id,command_type,state,priority,plan_json,create_time)
                               VALUES (@id,@job,@cmd,@st,@pri,@plan,@ct)",
                            P("@id", mission.MissionId), P("@job", mission.JobId), P("@cmd", mission.CommandType), P("@st", mission.State.ToString()), P("@pri", mission.Priority),
                            P("@plan", mission.PlanJson), P("@ct", mission.CreateTime));
                        foreach (var step in mission.Steps)
                        {
                            ExecInTransaction(conn, transaction, @"INSERT INTO mr_step (mission_id,seq,station_id,action_id,carrier_id,mrmp_action,action_param,source_tool_port,target_tool_port,buffer_slot,feeder_id,source_station,target_station,create_time,state)
                                   VALUES (@mid,@seq,@sid,@act,@car,@mact,@apar,@stp,@ttp,@bs,@fid,@source,@target,@ct,@st)",
                                P("@mid", mission.MissionId), P("@seq", step.Seq), P("@sid", step.StationId),
                                P("@act", ActionToId(step.Action)), P("@car", step.CarrierId),
                                P("@mact", step.MrmpActionId), P("@apar", step.ActionParamJson),
                                P("@stp", step.SourceToolPort), P("@ttp", step.TargetToolPort), P("@bs", step.BufferSlot), P("@fid", step.FeederId),
                                P("@source", step.SourceStation), P("@target", step.TargetStation), P("@ct", mission.CreateTime),
                                P("@st", step.State.ToString()));
                        }
                        transaction.Commit();
                    }
                }
            }
        }

        /// <summary>取得優先度最高 (同優先度取最早) 的指定狀態 Mission (含 Steps)</summary>
        public static MrMission GetNextMission(params MissionState[] states)
        {
            var names = new List<string>();
            foreach (var state in states) names.Add("'" + state + "'");
            var ids = MySQL.Read1DArray_Data("mission_id", "mr_mission", "state IN (" + string.Join(",", names) + ") ORDER BY priority DESC, create_time ASC LIMIT 1");
            if (ids == null || ids.Length == 0) return null;
            return GetMission(ids[0]);
        }

        public static MrMission GetMission(string missionId)
        {
            var dt = Select("*", "mr_mission", "mission_id=@id", P("@id", missionId));
            if (dt == null || dt.Rows.Count == 0) return null;
            return LoadMission(dt.Rows[0]);
        }

        public static DataTable GetMissionList(int top = 50)
        {
            return Select("mission_id,job_id,state,priority,error,create_time,end_time", "mr_mission", "1=1 ORDER BY create_time DESC LIMIT " + top);
        }

        /// <summary>Dispatch List 顯示用：Mission 與起訖站點 (第一步 / 最後一步)</summary>
        public static DataTable GetDispatchList(int top = 50)
        {
            return Select(@"m.mission_id, m.state, m.priority, m.command_type,
                    (SELECT station_id FROM mr_step WHERE mission_id=m.mission_id AND state NOT IN ('Done','Skipped') ORDER BY seq ASC LIMIT 1) AS current_target,
                    (SELECT station_id FROM mr_step WHERE mission_id=m.mission_id ORDER BY seq ASC LIMIT 1) AS from_station,
                    (SELECT station_id FROM mr_step WHERE mission_id=m.mission_id ORDER BY seq DESC LIMIT 1) AS to_station",
                "mr_mission m", "1=1 ORDER BY m.create_time DESC LIMIT " + top);
        }

        /// <summary>Operation 頁 mr_step 顯示用：指定 Mission (空白 = 最近一筆) 的 mission_id / state；0 或 1 列，讀取失敗回傳 null</summary>
        public static DataTable GetMissionHeader(string missionId)
        {
            return string.IsNullOrEmpty(missionId)
                ? Select("mission_id,state", "mr_mission", "1=1 ORDER BY create_time DESC LIMIT 1")
                : Select("mission_id,state", "mr_mission", "mission_id=@id", P("@id", missionId));
        }

        /// <summary>Operation 頁 mr_step 顯示用：指定 Mission 的所有 Step (依 seq)，讀取失敗回傳 null</summary>
        public static DataTable GetStepList(string missionId)
        {
            return Select("seq,station_id,action_id,carrier_id,buffer_slot,state,error", "mr_step", "mission_id=@id ORDER BY seq", P("@id", missionId));
        }

        private static MrMission LoadMission(DataRow row)
        {
            var mission = new MrMission
            {
                MissionId = row["mission_id"].ToString(),
                JobId = row["job_id"].ToString(),
                CommandType = row["command_type"].ToString(),
                Priority = Convert.ToInt32(row["priority"]),
                PlanJson = row["plan_json"].ToString(),
                Error = row["error"].ToString(),
                CreateTime = Convert.ToDateTime(row["create_time"])
            };
            MissionState missionState;
            mission.State = Enum.TryParse(row["state"].ToString(), out missionState) ? missionState : MissionState.Failed;

            var stepTable = Select("*", "mr_step", "mission_id=@id ORDER BY seq", P("@id", mission.MissionId));
            if (stepTable != null)
            {
                foreach (DataRow stepRow in stepTable.Rows)
                {
                    StepState stepState;
                    mission.Steps.Add(new MrStep
                    {
                        MissionId = mission.MissionId,
                        Seq = Convert.ToInt32(stepRow["seq"]),
                        StationId = stepRow["station_id"].ToString(),
                        SourceStation = StrOrNull(stepRow["source_station"]),
                        TargetStation = StrOrNull(stepRow["target_station"]),
                        CreateTime = stepRow["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(stepRow["create_time"]),
                        StartTime = stepRow["start_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(stepRow["start_time"]),
                        EndTime = stepRow["end_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(stepRow["end_time"]),
                        Action = IdToAction(stepRow["action_id"].ToString()),
                        CarrierId = stepRow["carrier_id"].ToString(),
                        MrmpActionId = stepRow["mrmp_action"].ToString(),
                        ActionParamJson = stepRow["action_param"].ToString(),
                        SourceToolPort = NullableInt(stepRow["source_tool_port"]),
                        TargetToolPort = NullableInt(stepRow["target_tool_port"]),
                        BufferSlot = NullableInt(stepRow["buffer_slot"]),
                        FeederId = stepRow["feeder_id"].ToString(),
                        State = Enum.TryParse(stepRow["state"].ToString(), out stepState) ? stepState : StepState.Wait,
                        Error = stepRow["error"].ToString()
                    });
                }
            }
            return mission;
        }

        public static void SetMissionState(string missionId, MissionState state, string error = null)
        {
            string extra = string.Empty;
            if (state == MissionState.Started) extra = ",start_time=NOW()";
            else if (state == MissionState.Completed || state == MissionState.Failed || state == MissionState.Aborted) extra = ",end_time=NOW()";
            Exec("UPDATE mr_mission SET state=@st,error=COALESCE(@err,error)" + extra + " WHERE mission_id=@id",
                P("@st", state.ToString()), P("@err", error), P("@id", missionId));
        }

        public static void SetStepState(string missionId, int seq, StepState state, string error = null)
        {
            string extra = state == StepState.Wait ? "" : ",start_time=COALESCE(start_time,NOW())";
            if (state == StepState.Done || state == StepState.Failed || state == StepState.Skipped)
                extra += ",end_time=COALESCE(end_time,NOW())";
            Exec("UPDATE mr_step SET state=@st,error=COALESCE(@err,error)" + extra + " WHERE mission_id=@mid AND seq=@seq",
                P("@st", state.ToString()), P("@err", error), P("@mid", missionId), P("@seq", seq));
        }

        /// <summary>Acquire 時 MR 選定的車上 Buffer/port 回寫</summary>
        public static void SetStepBufferSlot(string missionId, int seq, int bufferSlot)
        {
            Exec("UPDATE mr_step SET buffer_slot=@bs WHERE mission_id=@mid AND seq=@seq",
                P("@bs", bufferSlot), P("@mid", missionId), P("@seq", seq));
        }

        private static int? NullableInt(object value)
        {
            int parsedValue;
            return value != null && int.TryParse(value.ToString(), out parsedValue) ? parsedValue : (int?)null;
        }

        /// <summary>啟動時將上次未完成的 Mission 標為 Aborted (重啟清理)</summary>
        public static int AbortUnfinishedMissions(string reason)
        {
            lock (_lock)
            {
                using (var conn = new MySqlConnection(MySQL.ConnString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        ExecInTransaction(conn, transaction, @"UPDATE mr_step s INNER JOIN mr_mission m ON s.mission_id=m.mission_id
                            SET s.state='Failed',s.error=@r,s.end_time=COALESCE(s.end_time,NOW())
                            WHERE m.state IN ('Started','Executing','Paused') AND s.start_time IS NOT NULL AND s.state NOT IN ('Done','Failed','Skipped')", P("@r", reason));
                        int count = ExecInTransaction(conn, transaction, "UPDATE mr_mission SET state='Aborted',error=@r,end_time=NOW() WHERE state IN ('Started','Executing','Paused')", P("@r", reason));
                        transaction.Commit();
                        return count;
                    }
                }
            }
        }

        //===== Event log =====
        public static long InsertEvent(MrEventRecord eventRecord)
        {
            Exec(@"INSERT INTO mr_event_log (mission_id,event_type,location_id,carrier_id,details_json,event_time,sent)
                   VALUES (@mid,@et,@loc,@car,@det,@t,0)",
                P("@mid", eventRecord.MissionId), P("@et", eventRecord.EventType), P("@loc", eventRecord.LocationId),
                P("@car", eventRecord.CarrierId), P("@det", eventRecord.DetailsJson), P("@t", eventRecord.Time));
            var dt = Select("LAST_INSERT_ID() AS id", "mr_event_log", "1=1");
            return dt != null && dt.Rows.Count > 0 ? Convert.ToInt64(dt.Rows[0]["id"]) : 0;
        }

        public static void MarkEventSent(long id)
        {
            Exec("UPDATE mr_event_log SET sent=1 WHERE id=@id", P("@id", id));
        }

        //===== 轉換 =====
        public static string ActionToId(StepAction action)
        {
            return action == StepAction.Acquire ? MrmpAction.StationAcquire : MrmpAction.StationDeposit;        }

        public static StepAction IdToAction(string id)
        {
            return id == MrmpAction.StationAcquire ? StepAction.Acquire : StepAction.Deposit;
        }

        //===== 基礎 (參數化) =====
        private static KeyValuePair<string, object> P(string name, object value)
        {
            return new KeyValuePair<string, object>(name, value ?? DBNull.Value);
        }

        private static int Exec(string sql, params KeyValuePair<string, object>[] parameters)
        {
            lock (_lock)
            {
                using (var conn = new MySqlConnection(MySQL.ConnString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    foreach (var parameter in parameters) cmd.Parameters.AddWithValue(parameter.Key, parameter.Value);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private static int ExecInTransaction(MySqlConnection conn, MySqlTransaction transaction, string sql, params KeyValuePair<string, object>[] parameters)
        {
            using (var cmd = new MySqlCommand(sql, conn, transaction))
            {
                foreach (var parameter in parameters) cmd.Parameters.AddWithValue(parameter.Key, parameter.Value);
                return cmd.ExecuteNonQuery();
            }
        }

        private static DataTable Select(string columns, string table, string condition, params KeyValuePair<string, object>[] parameters)
        {
            var dict = new Dictionary<string, object>();
            foreach (var parameter in parameters) dict[parameter.Key] = parameter.Value;
            return MySQL.Read2DArray_Data(columns, table, condition, dict);
        }
    }
}
