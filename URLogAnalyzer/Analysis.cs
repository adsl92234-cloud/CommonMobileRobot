using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace URLogAnalyzer
{
    internal sealed class Measurement
    {
        public DateTime Date;
        public DateTime? Timestamp;
        public string Name;
        public string Door;
        public string Source;
        public int Line;
        public double[] Values;
    }

    internal sealed class AnalysisResult
    {
        public readonly List<Measurement> Measurements = new List<Measurement>();
        public readonly List<string> Warnings = new List<string>();
        public int FileCount;
        public int InvalidCount;
        public int UnknownDateCount;
    }

    internal sealed class AxisStatistics
    {
        public int Count;
        public double Mean;
        public double Min;
        public double Max;
        public double PopulationStdDev;
        public double? SampleStdDev;

        public static AxisStatistics Calculate(IEnumerable<double> source)
        {
            double mean = 0, m2 = 0, min = double.PositiveInfinity, max = double.NegativeInfinity;
            int count = 0;
            foreach (double value in source)
            {
                count++;
                double delta = value - mean;
                mean += delta / count;
                m2 += delta * (value - mean);
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }
            if (count == 0) throw new ArgumentException("至少需要一筆資料。", "source");
            return new AxisStatistics
            {
                Count = count, Mean = mean, Min = min, Max = max,
                PopulationStdDev = Math.Sqrt(Math.Max(0, m2 / count)),
                SampleStdDev = count > 1 ? (double?)Math.Sqrt(Math.Max(0, m2 / (count - 1))) : null
            };
        }
    }

    internal static class Analyzer
    {
        private static readonly Regex PathDate = new Regex(@"(?<!\d)(?<date>\d{4}(?:[-_]\d{2}[-_]\d{2}|\d{4}))(?!\d)", RegexOptions.Compiled);
        private static readonly Regex LogDate = new Regex(@"^\s*(?<timestamp>\d{4}[/-]\d{2}[/-]\d{2}\s+\d{2}:\d{2}:\d{2}(?::\d+|\.\d+)?)", RegexOptions.Compiled);
        private static readonly Regex RawLine = new Regex(@"^\s*(?:(?<timestamp>\d{4}[/-]\d{2}[/-]\d{2}\s+\d{2}:\d{2}:\d{2}(?::\d+|\.\d+)?)\s+)?(?:\[UR\s*->\s*AML\]:\s*)?~?(?<event>Evt\s*,.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex Candidate = new Regex(@"^Evt\s*,\s*(?<id>23001|22001)(?=\s*(?:,|@|$))", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex Event = new Regex(@"^Evt\s*,\s*(?<id>23001|22001)\s*,\s*(?<name>StDoor(?<st>\d+)|ToolDoor(?<tool>\d+))\s*,\s*p\s*\[(?<values>[^\]]*)\]\s*@\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static AnalysisResult Analyze(IEnumerable<string> paths, DateTime start, DateTime end)
        {
            if (start.Date > end.Date) throw new ArgumentException("起始日期不可晚於結束日期。");
            var result = new AnalysisResult();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string input in paths)
            {
                string path;
                try { path = Path.GetFullPath(input); }
                catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
                {
                    result.Warnings.Add("無效路徑：" + input + "：" + ex.Message);
                    continue;
                }
                if (!seen.Add(path)) continue;
                DateTime? pathDate;
                bool conflict;
                FindPathDate(path, out pathDate, out conflict);
                if (conflict)
                {
                    result.Warnings.Add("路徑包含互相衝突的日期，已略過：" + path);
                    continue;
                }
                try
                {
                    int lineNumber = 0;
                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    using (var reader = new StreamReader(stream, true))
                    {
                        result.FileCount++;
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            lineNumber++;
                            ParseLine(line, path, lineNumber, pathDate, start.Date, end.Date, result);
                        }
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
                {
                    result.Warnings.Add("讀取失敗：" + path + "：" + ex.Message);
                }
            }
            return result;
        }

        private static void FindPathDate(string path, out DateTime? date, out bool conflict)
        {
            date = null;
            conflict = false;
            foreach (Match match in PathDate.Matches(path))
            {
                DateTime parsed;
                string value = match.Groups["date"].Value.Replace("-", "").Replace("_", "");
                if (!DateTime.TryParseExact(value, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed)) continue;
                if (date.HasValue && date.Value != parsed) { conflict = true; return; }
                date = parsed;
            }
        }

        private static void ParseLine(string line, string path, int number, DateTime? pathDate, DateTime start, DateTime end, AnalysisResult result)
        {
            Match raw = RawLine.Match(line);
            if (!raw.Success) return;
            string message = raw.Groups["event"].Value;
            if (!Candidate.IsMatch(message)) return;
            Match match = Event.Match(message);
            double[] values = new double[6];
            bool valid = match.Success;
            if (valid)
            {
                valid = (match.Groups["id"].Value == "23001" && match.Groups["st"].Success) ||
                    (match.Groups["id"].Value == "22001" && match.Groups["tool"].Success);
                string[] parts = match.Groups["values"].Value.Split(',');
                valid = valid && parts.Length == values.Length;
                if (valid)
                {
                    for (int i = 0; i < values.Length; i++)
                    {
                        if (!double.TryParse(parts[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]) ||
                            double.IsNaN(values[i]) || double.IsInfinity(values[i]))
                        { valid = false; break; }
                        if (i < 3)
                        {
                            values[i] *= 1000;
                            if (double.IsInfinity(values[i])) { valid = false; break; }
                        }
                    }
                }
            }
            if (!valid)
            {
                result.InvalidCount++;
                result.Warnings.Add(path + " 第 " + number + " 行：偏移事件格式無效。");
                return;
            }
            DateTime? timestampValue = ParseTimestamp(raw.Groups["timestamp"].Value);
            DateTime? date = pathDate ?? (timestampValue.HasValue ? (DateTime?)timestampValue.Value.Date : null);
            if (!date.HasValue)
            {
                Match timestamp = LogDate.Match(line);
                timestampValue = timestamp.Success ? ParseTimestamp(timestamp.Groups["timestamp"].Value) : null;
                if (timestampValue.HasValue) date = timestampValue.Value.Date;
            }
            if (!date.HasValue)
            {
                result.UnknownDateCount++;
                result.Warnings.Add(path + " 第 " + number + " 行：無法判定日期，已略過。");
                return;
            }
            if (date.Value < start || date.Value > end) return;
            string door = match.Groups["st"].Success ? match.Groups["st"].Value : match.Groups["tool"].Value;
            string prefix = match.Groups["st"].Success ? "StDoor" : "ToolDoor";
            result.Measurements.Add(new Measurement { Date = date.Value, Timestamp = timestampValue, Name = prefix + door, Door = door, Source = path, Line = number, Values = values });
        }

        private static DateTime? ParseTimestamp(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            DateTime parsed;
            string normalized = value.Replace('-', '/');
            string[] formats = { "yyyy/MM/dd HH:mm:ss", "yyyy/MM/dd HH:mm:ss:fff", "yyyy/MM/dd HH:mm:ss:FF", "yyyy/MM/dd HH:mm:ss:ffff", "yyyy/MM/dd HH:mm:ss:fffff", "yyyy/MM/dd HH:mm:ss:ffffff", "yyyy/MM/dd HH:mm:ss:fffffff", "yyyy/MM/dd HH:mm:ss.FFF", "yyyy/MM/dd HH:mm:ss.FF", "yyyy/MM/dd HH:mm:ss.FFFF", "yyyy/MM/dd HH:mm:ss.FFFFF", "yyyy/MM/dd HH:mm:ss.FFFFFF", "yyyy/MM/dd HH:mm:ss.FFFFFFF" };
            return DateTime.TryParseExact(normalized, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed) ? (DateTime?)parsed : null;
        }

        public static List<string> FindFiles(string root, List<string> warnings)
        {
            var files = new List<string>();
            var pending = new Stack<string>();
            pending.Push(Path.GetFullPath(root));
            while (pending.Count > 0)
            {
                string directory = pending.Pop();
                try
                {
                    files.AddRange(Directory.GetFiles(directory, "UR_Robot*.txt"));
                    foreach (string child in Directory.GetDirectories(directory))
                    {
                        if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) == 0) pending.Push(child);
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
                {
                    warnings.Add("無法掃描目錄：" + directory + "：" + ex.Message);
                }
            }
            return files;
        }
    }
}
