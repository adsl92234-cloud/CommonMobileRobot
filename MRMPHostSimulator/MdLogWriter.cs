using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MRMPHostSimulator
{
    /// <summary>訊息的一行摘要 (md 第 3 節「內容」欄) 與標題</summary>
    public static class Describe
    {
        public static int Int(JToken t, int defaultValue)
        {
            int value;
            return t != null && int.TryParse(t.ToString(), out value) ? value : defaultValue;
        }

        public static string Str(JToken t)
        {
            return t == null || t.Type == JTokenType.Null ? "" : t.ToString();
        }

        public static string Summary(TraceEntry e)
        {
            var j = e.Json;
            if (j == null) return "(非 JSON) " + e.Payload;
            switch (e.Kind)
            {
                case EntryKind.Command: return Str(j["command_type"]) + "：" + PlanText(j["mission_plan"] as JArray);
                case EntryKind.Response: return "return_code=" + Str(j["return_code"]) + " command_type=" + Str(j["command_type"]) + "：" + Str(j["description"]);
                case EntryKind.Status:
                    return Str(j["mission_status_message"]) + "（target=" + Str(j["current_target"]) + (j["remaining_time"] != null ? "，remaining_time=" + Str(j["remaining_time"]) : "") + "）";
                case EntryKind.Battery: return Str(j["battery_percentage"]) + "% " + Str(j["charging_status"]);
                case EntryKind.Location: return "x=" + Str(j["robot_pos_x"]) + " y=" + Str(j["robot_pos_y"]) + " theta=" + Str(j["robot_theta"]) + " map=" + Str(j["map_id"]);
                case EntryKind.Event: return EventText(j);
                default: return e.Topic;
            }
        }

        /// <summary>md 第 4 節小節標題</summary>
        public static string Title(TraceEntry e)
        {
            var j = e.Json ?? new JObject();
            switch (e.Kind)
            {
                case EntryKind.Status: return "Mission Status：" + Str(j["mission_status_message"]);
                case EntryKind.Battery: return "Battery：" + Str(j["battery_percentage"]) + "%";
                case EntryKind.Location: return "Location";
                case EntryKind.Event: return "Event：" + EventText(j);
                default: return e.KindText;
            }
        }

        public static string MqttSpec(EntryKind kind)
        {
            switch (kind)
            {
                case EntryKind.Status: return "4.5.4";
                case EntryKind.Battery: return "4.5.3";
                case EntryKind.Location: return "4.5.2";
                case EntryKind.Event: return "4.5.7";
                default: return "";
            }
        }

        private static string EventText(JObject j)
        {
            string material = (string)j["material_id"] ?? (string)j["carrier_id"];
            return Str(j["event_type"]) + (string.IsNullOrEmpty(material) ? "" : " (" + material + ")") + " @ " + Str(j["location_id"]);
        }

        private static string PlanText(JArray plan)
        {
            if (plan == null || plan.Count == 0) return "(空的 mission_plan)";
            var parts = new List<string>();
            foreach (var item in plan)
            {
                if ((string)item["type"] == "station")
                {
                    var actions = new List<string>();
                    foreach (var a in item["action_list"] as JArray ?? new JArray())
                        actions.Add(Str(a["action_id"]) + " " + ((string)a.SelectToken("parameters.material_id") ?? (string)a.SelectToken("parameters.carrier_id")));
                    parts.Add(Str(item["station_id"]) + " [" + string.Join(", ", actions) + "]");
                }
                else
                {
                    var transfers = new List<string>();
                    foreach (var t in item.SelectToken("parameters.transfer_info") as JArray ?? new JArray())
                        transfers.Add(((string)t["material_id"] ?? (string)t["carrier_id"]) + " " + Str(t["source"]) + "→" + Str(t["dest"]));
                    parts.Add(Str(item["value"]) + " " + string.Join("、", transfers));
                }
            }
            return string.Join(" → ", parts);
        }
    }

    /// <summary>把一筆 Mission 的紀錄輸出成 TRANSFER_SWAP_example.md 第 2~4 節的格式</summary>
    public static class MdLogWriter
    {
        public static string Build(MissionTrace trace, bool includeCheck)
        {
            var entries = trace.Snapshot();
            var sb = new StringBuilder();
            sb.AppendLine("# MRMP Host 模擬紀錄");
            sb.AppendLine();
            sb.AppendLine("| 項目 | 值 |");
            sb.AppendLine("| :--- | :--- |");
            sb.AppendLine("| robot_id | `" + trace.RobotId + "` |");
            sb.AppendLine("| mission_id | `" + trace.MissionId + "` |");
            sb.AppendLine("| job_id | `" + trace.JobId + "` |");
            sb.AppendLine("| 派送時間 (T=0) | " + trace.SentTime.ToString("yyyy-MM-dd HH:mm:ss.fff") + " |");
            sb.AppendLine("| 結果 | " + trace.ResultText + " |");
            if (includeCheck)
            {
                int fail, warn;
                trace.CountIssues(out fail, out warn);
                sb.AppendLine("| 規格檢查 | 不符 " + fail + " 項、提示 " + warn + " 項 |");
            }
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 2. 階段 0：下發與受理");
            sb.AppendLine();
            var command = entries.Find(x => x.Kind == EntryKind.Command);
            var response = entries.Find(x => x.Kind == EntryKind.Response);
            sb.AppendLine("### 2.2 MRMP → Robot（MQTT：MissionByPlan，mqttSpec 4.2.2）");
            if (command != null) AppendMessage(sb, command, includeCheck);
            sb.AppendLine("### 2.3 Robot → MRMP（命令回應，mqttSpec 4.2.4）");
            if (response != null) AppendMessage(sb, response, includeCheck);
            else { sb.AppendLine("（未收到回應）"); sb.AppendLine(); }

            var reports = entries.FindAll(x => x.Seq > 0);
            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 3. 時間序主線（Robot → MRMP 的 Report）");
            sb.AppendLine();
            sb.AppendLine("| # | T(s) | 類型 | 內容 | mqttSpec |" + (includeCheck ? " 檢查 |" : ""));
            sb.AppendLine("| :--: | :--: | :--- | :--- | :--- |" + (includeCheck ? " :--- |" : ""));
            foreach (var e in reports)
                sb.AppendLine("| " + e.Seq + " | " + TimeText(e) + " | " + e.KindText + " | " + e.Summary.Replace("|", "\\|") + " | " + Describe.MqttSpec(e.Kind) + " |" + (includeCheck ? " " + e.CheckText + " |" : ""));
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 4. 各訊息完整 Payload");
            sb.AppendLine();
            foreach (var e in reports)
            {
                sb.AppendLine("### 4." + e.Seq + " " + Describe.Title(e) + "（#" + e.Seq + "，T=" + TimeText(e) + "）");
                AppendMessage(sb, e, includeCheck);
            }

            if (includeCheck)
            {
                sb.AppendLine("---");
                sb.AppendLine();
                sb.AppendLine("## 5. 規格檢查（以 Reference 的 md 範例為準）");
                sb.AppendLine();
                bool any = false;
                foreach (var e in entries)
                    foreach (var issue in e.Issues)
                    {
                        if (!any) { sb.AppendLine("| # | 類型 | 等級 | 說明 |"); sb.AppendLine("| :--: | :--- | :--- | :--- |"); any = true; }
                        sb.AppendLine("| " + (e.Seq > 0 ? e.Seq.ToString() : "-") + " | " + e.KindText + " | " + (issue.Warn ? "提示" : "不符") + " | " + issue.Text.Replace("|", "\\|") + " |");
                    }
                if (!any) sb.AppendLine("全部符合。");
            }
            return sb.ToString();
        }

        private static void AppendMessage(StringBuilder sb, TraceEntry e, bool includeCheck)
        {
            sb.AppendLine("- **Topic**：`" + e.Topic + "`");
            if (!string.IsNullOrEmpty(e.ResponseTopic)) sb.AppendLine("- **Response Topic（header）**：`" + e.ResponseTopic + "`");
            var props = new List<string>();
            foreach (var kv in e.UserProperties) props.Add("`" + kv.Key + "=\"" + kv.Value + "\"`");
            sb.AppendLine("- **User Properties**：" + (props.Count == 0 ? "（無）" : string.Join(", ", props)));
            sb.AppendLine("```json");
            sb.AppendLine(e.Json != null ? e.Json.ToString(Formatting.Indented) : e.Payload);
            sb.AppendLine("```");
            if (includeCheck)
                foreach (var issue in e.Issues) sb.AppendLine("- **" + (issue.Warn ? "提示" : "不符") + "**：" + issue.Text);
            sb.AppendLine();
        }

        private static string TimeText(TraceEntry e)
        {
            return e.T.HasValue ? e.T.Value.ToString("0.0") : "";
        }

        /// <summary>存成 {dir}\{時間}_{mission_id}.md，回傳完整路徑</summary>
        public static string Save(MissionTrace trace, string dir, bool includeCheck)
        {
            Directory.CreateDirectory(dir);
            string name = trace.MissionId;
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            string path = Path.Combine(dir, trace.SentTime.ToString("yyyyMMdd_HHmmss") + "_" + trace.RequestId + "_" + name + ".md");
            File.WriteAllText(path, Build(trace, includeCheck), new UTF8Encoding(true));
            return path;
        }
    }
}
