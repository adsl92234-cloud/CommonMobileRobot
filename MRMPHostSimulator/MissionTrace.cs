using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace MRMPHostSimulator
{
    public enum EntryKind { Command, Response, Status, Battery, Location, Event, Other }

    /// <summary>規格檢查結果：Warn = 提示 (md 範例有出入但無法判定必填)，否則為不符</summary>
    public class Issue
    {
        public bool Warn;
        public string Text;
    }

    /// <summary>一則 MQTT 訊息 (下發、回應或 Report)</summary>
    public class TraceEntry
    {
        public MissionTrace Trace;
        public EntryKind Kind;
        public int Seq;                 // Report 序號 (md 第 3 節的 #)，下發 / 回應為 0
        public DateTime Time;
        public string Topic;
        public string ResponseTopic;
        public string Payload;
        public string Summary;
        public string MissionId;
        public JObject Json;
        public readonly List<KeyValuePair<string, string>> UserProperties = new List<KeyValuePair<string, string>>();
        public readonly List<Issue> Issues = new List<Issue>();

        /// <summary>相對派送時間的秒數 (md 的 T(s))</summary>
        public double? T { get { return Trace == null ? (double?)null : (Time - Trace.SentTime).TotalSeconds; } }

        public int FailCount { get { int n = 0; foreach (var i in Issues) if (!i.Warn) n++; return n; } }
        public int WarnCount { get { int n = 0; foreach (var i in Issues) if (i.Warn) n++; return n; } }

        public string CheckText
        {
            get
            {
                int fail = FailCount, warn = WarnCount;
                if (fail == 0 && warn == 0) return "OK";
                return (fail > 0 ? "不符 " + fail : "") + (fail > 0 && warn > 0 ? " / " : "") + (warn > 0 ? "提示 " + warn : "");
            }
        }

        public string KindText
        {
            get
            {
                switch (Kind)
                {
                    case EntryKind.Command: return "下發";
                    case EntryKind.Response: return "回應";
                    case EntryKind.Status: return "Mission Status";
                    case EntryKind.Battery: return "Battery";
                    case EntryKind.Location: return "Location";
                    case EntryKind.Event: return "Event";
                    default: return "其他";
                }
            }
        }

        public void Fail(string text) { Issues.Add(new Issue { Text = text }); }
        public void Warn(string text) { Issues.Add(new Issue { Warn = true, Text = text }); }

        /// <summary>User Property 值，沒有該 key 時回傳 null</summary>
        public string Prop(string name)
        {
            foreach (var kv in UserProperties) if (kv.Key == name) return kv.Value;
            return null;
        }
    }

    /// <summary>一次派送 (一個 request) 的完整紀錄</summary>
    public class MissionTrace
    {
        public string MissionId;
        public string JobId;
        public string RequestId;
        public string RobotId;
        public JObject Body;
        public DateTime SentTime;
        public int ReportCount;
        public int? ReturnCode;
        public int FinalCode;
        public string FinalMessage;
        public MissionChecker Checker;
        public readonly List<TraceEntry> Entries = new List<TraceEntry>();
        public readonly TaskCompletionSource<JObject> Reply = new TaskCompletionSource<JObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        public readonly TaskCompletionSource<int> Final = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

        public List<TraceEntry> Snapshot()
        {
            lock (Entries) return new List<TraceEntry>(Entries);
        }

        public void CountIssues(out int fail, out int warn)
        {
            fail = 0; warn = 0;
            foreach (var e in Snapshot()) { fail += e.FailCount; warn += e.WarnCount; }
        }

        public string ResultText
        {
            get
            {
                if (!ReturnCode.HasValue) return "尚未收到回應";
                if (ReturnCode.Value != 0) return "未受理 return_code=" + ReturnCode.Value;
                return FinalCode == 0 ? "執行中" : "終態 " + FinalMessage + " (" + FinalCode + ")";
            }
        }
    }
}
