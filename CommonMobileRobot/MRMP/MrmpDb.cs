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
                    current_target VARCHAR(64) NULL,
                    plan_json MEDIUMTEXT NULL,
                    error VARCHAR(255) NULL,
                    create_time DATETIME NOT NULL,
                    start_time DATETIME NULL,
                    end_time DATETIME NULL,
                    INDEX idx_state (state))");
            Exec(@"CREATE TABLE IF NOT EXISTS mr_step (
                    id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    mission_id VARCHAR(64) NOT NULL,
                    seq INT NOT NULL,
                    station_id VARCHAR(64) NOT NULL,
                    action_id VARCHAR(32) NOT NULL,
                    carrier_id VARCHAR(64) NULL,
                    mrmp_action VARCHAR(32) NULL,
                    action_param TEXT NULL,
                    state VARCHAR(16) NOT NULL,
                    error VARCHAR(255) NULL,
                    INDEX idx_mission (mission_id, seq))");
            Exec(@"CREATE TABLE IF NOT EXISTS mr_station (
                    station_id VARCHAR(64) NOT NULL PRIMARY KEY,
                    name VARCHAR(64) NULL,
                    type VARCHAR(16) NOT NULL DEFAULT 'Station',
                    map_name VARCHAR(64) NULL,
                    e84_index INT NOT NULL DEFAULT -1,
                    e84_station_no INT NOT NULL DEFAULT 1,
                    ur_target VARCHAR(16) NOT NULL DEFAULT 'Tool',
                    ur_slot INT NOT NULL DEFAULT 1)");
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

        //===== Station =====
        public static MrStation GetStation(string stationId)
        {
            var dt = Query("SELECT * FROM mr_station WHERE station_id=@id", P("@id", stationId));
            if (dt == null || dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new MrStation
            {
                StationId = r["station_id"].ToString(),
                Name = r["name"].ToString(),
                Type = r["type"].ToString(),
                MapName = r["map_name"].ToString(),
                E84Index = Convert.ToInt32(r["e84_index"]),
                E84StationNo = Convert.ToInt32(r["e84_station_no"]),
                UrTarget = r["ur_target"].ToString(),
                UrSlot = Convert.ToInt32(r["ur_slot"])
            };
        }

        public static void UpsertStation(MrStation s)
        {
            Exec(@"REPLACE INTO mr_station (station_id,name,type,map_name,e84_index,e84_station_no,ur_target,ur_slot)
                   VALUES (@id,@name,@type,@map,@e84,@e84no,@urt,@urs)",
                P("@id", s.StationId), P("@name", s.Name), P("@type", s.Type), P("@map", s.MapName),
                P("@e84", s.E84Index), P("@e84no", s.E84StationNo), P("@urt", s.UrTarget), P("@urs", s.UrSlot));
        }

        public static DataTable GetStationList()
        {
            return Query("SELECT * FROM mr_station ORDER BY station_id");
        }

        /// <summary>從 JSON 檔匯入站點 (upsert)，檔案不存在時回傳 -1</summary>
        public static int ImportStations(string jsonPath)
        {
            if (!File.Exists(jsonPath)) return -1;
            var list = JsonConvert.DeserializeObject<List<MrStation>>(File.ReadAllText(jsonPath));
            if (list == null) return 0;
            int n = 0;
            foreach (var s in list)
            {
                if (string.IsNullOrWhiteSpace(s.StationId)) continue;
                if (string.IsNullOrEmpty(s.MapName)) s.MapName = s.StationId;
                UpsertStation(s);
                n++;
            }
            return n;
        }

        //===== Mission =====
        public static bool MissionExists(string missionId)
        {
            var dt = Query("SELECT 1 FROM mr_mission WHERE mission_id=@id", P("@id", missionId));
            return dt != null && dt.Rows.Count > 0;
        }

        public static void InsertMission(MrMission m)
        {
            Exec(@"INSERT INTO mr_mission (mission_id,job_id,command_type,state,current_target,plan_json,create_time)
                   VALUES (@id,@job,@cmd,@st,@tgt,@plan,@ct)",
                P("@id", m.MissionId), P("@job", m.JobId), P("@cmd", m.CommandType), P("@st", m.State.ToString()),
                P("@tgt", m.CurrentTarget), P("@plan", m.PlanJson), P("@ct", m.CreateTime));
            foreach (var s in m.Steps)
            {
                Exec(@"INSERT INTO mr_step (mission_id,seq,station_id,action_id,carrier_id,mrmp_action,action_param,state)
                       VALUES (@mid,@seq,@sid,@act,@car,@mact,@apar,@st)",
                    P("@mid", m.MissionId), P("@seq", s.Seq), P("@sid", s.StationId),
                    P("@act", ActionToId(s.Action)), P("@car", s.CarrierId),
                    P("@mact", s.MrmpActionId), P("@apar", s.ActionParamJson), P("@st", s.State.ToString()));
            }
        }

        /// <summary>取得最早一筆指定狀態的 Mission (含 Steps)</summary>
        public static MrMission GetNextMission(params MissionState[] states)
        {
            var names = new List<string>();
            foreach (var s in states) names.Add("'" + s + "'");
            var dt = Query("SELECT * FROM mr_mission WHERE state IN (" + string.Join(",", names) + ") ORDER BY create_time LIMIT 1");
            if (dt == null || dt.Rows.Count == 0) return null;
            return LoadMission(dt.Rows[0]);
        }

        public static MrMission GetMission(string missionId)
        {
            var dt = Query("SELECT * FROM mr_mission WHERE mission_id=@id", P("@id", missionId));
            if (dt == null || dt.Rows.Count == 0) return null;
            return LoadMission(dt.Rows[0]);
        }

        public static DataTable GetMissionList(int top = 50)
        {
            return Query("SELECT mission_id,job_id,state,current_target,error,create_time,end_time FROM mr_mission ORDER BY create_time DESC LIMIT " + top);
        }

        private static MrMission LoadMission(DataRow r)
        {
            var m = new MrMission
            {
                MissionId = r["mission_id"].ToString(),
                JobId = r["job_id"].ToString(),
                CommandType = r["command_type"].ToString(),
                CurrentTarget = r["current_target"].ToString(),
                PlanJson = r["plan_json"].ToString(),
                Error = r["error"].ToString(),
                CreateTime = Convert.ToDateTime(r["create_time"])
            };
            MissionState st;
            m.State = Enum.TryParse(r["state"].ToString(), out st) ? st : MissionState.Failed;

            var sd = Query("SELECT * FROM mr_step WHERE mission_id=@id ORDER BY seq", P("@id", m.MissionId));
            if (sd != null)
            {
                foreach (DataRow sr in sd.Rows)
                {
                    StepState ss;
                    m.Steps.Add(new MrStep
                    {
                        Id = Convert.ToInt64(sr["id"]),
                        MissionId = m.MissionId,
                        Seq = Convert.ToInt32(sr["seq"]),
                        StationId = sr["station_id"].ToString(),
                        Action = IdToAction(sr["action_id"].ToString()),
                        CarrierId = sr["carrier_id"].ToString(),
                        MrmpActionId = sr["mrmp_action"].ToString(),
                        ActionParamJson = sr["action_param"].ToString(),
                        State = Enum.TryParse(sr["state"].ToString(), out ss) ? ss : StepState.Wait,
                        Error = sr["error"].ToString()
                    });
                }
            }
            return m;
        }

        public static void SetMissionState(string missionId, MissionState state, string currentTarget = null, string error = null)
        {
            string extra = string.Empty;
            if (state == MissionState.Started) extra = ",start_time=NOW()";
            else if (state == MissionState.Completed || state == MissionState.Failed || state == MissionState.Aborted) extra = ",end_time=NOW()";
            Exec("UPDATE mr_mission SET state=@st,current_target=COALESCE(@tgt,current_target),error=COALESCE(@err,error)" + extra + " WHERE mission_id=@id",
                P("@st", state.ToString()), P("@tgt", currentTarget), P("@err", error), P("@id", missionId));
        }

        public static void SetStepState(long stepId, StepState state, string error = null)
        {
            Exec("UPDATE mr_step SET state=@st,error=COALESCE(@err,error) WHERE id=@id",
                P("@st", state.ToString()), P("@err", error), P("@id", stepId));
        }

        /// <summary>啟動時將上次未完成的 Mission 標為 Aborted (重啟清理)</summary>
        public static int AbortUnfinishedMissions(string reason)
        {
            return Exec("UPDATE mr_mission SET state='Aborted',error=@r,end_time=NOW() WHERE state IN ('Started','Executing','Paused')",
                P("@r", reason));
        }

        //===== Event log =====
        public static long InsertEvent(MrEventRecord e)
        {
            Exec(@"INSERT INTO mr_event_log (mission_id,event_type,location_id,carrier_id,details_json,event_time,sent)
                   VALUES (@mid,@et,@loc,@car,@det,@t,0)",
                P("@mid", e.MissionId), P("@et", e.EventType), P("@loc", e.LocationId),
                P("@car", e.CarrierId), P("@det", e.DetailsJson), P("@t", e.Time));
            var dt = Query("SELECT LAST_INSERT_ID() AS id");
            return dt != null && dt.Rows.Count > 0 ? Convert.ToInt64(dt.Rows[0]["id"]) : 0;
        }

        public static void MarkEventSent(long id)
        {
            Exec("UPDATE mr_event_log SET sent=1 WHERE id=@id", P("@id", id));
        }

        //===== 轉換 =====
        public static string ActionToId(StepAction a)
        {
            return a == StepAction.Acquire ? MrmpAction.StationAcquire : MrmpAction.StationDeposit;
        }

        public static StepAction IdToAction(string id)
        {
            return id == MrmpAction.StationAcquire ? StepAction.Acquire : StepAction.Deposit;
        }

        //===== 基礎 (參數化) =====
        private static KeyValuePair<string, object> P(string name, object value)
        {
            return new KeyValuePair<string, object>(name, value ?? DBNull.Value);
        }

        private static int Exec(string sql, params KeyValuePair<string, object>[] ps)
        {
            lock (_lock)
            {
                using (var conn = new MySqlConnection(MySQL.ConnString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    foreach (var p in ps) cmd.Parameters.AddWithValue(p.Key, p.Value);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private static DataTable Query(string sql, params KeyValuePair<string, object>[] ps)
        {
            lock (_lock)
            {
                using (var conn = new MySqlConnection(MySQL.ConnString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    foreach (var p in ps) cmd.Parameters.AddWithValue(p.Key, p.Value);
                    conn.Open();
                    var dt = new DataTable();
                    using (var ad = new MySqlDataAdapter(cmd)) ad.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
