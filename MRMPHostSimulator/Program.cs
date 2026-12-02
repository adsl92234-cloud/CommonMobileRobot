using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace MRMPHostSimulator
{
    /// <summary>
    /// 模擬 MRMP Host。
    /// 不帶參數：開啟視窗，手動決定派送時機。
    /// 帶參數：MRMPHostSimulator.exe &lt;scenario.json&gt; [robotId]，依腳本批次派送並以結束碼回報 (0 = 全部 PASS)。
    /// </summary>
    internal static class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int processId);
        [DllImport("kernel32.dll")]
        private static extern IntPtr GetStdHandle(int handle);
        [DllImport("kernel32.dll")]
        private static extern bool SetStdHandle(int handle, IntPtr value);
        [DllImport("kernel32.dll")]
        private static extern int GetFileType(IntPtr handle);

        public static string LogDir { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log"); } }

        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new HostSimulatorForm());
                return 0;
            }

            // WinExe 沒有主控台：接到呼叫端的主控台，輸出才會顯示且編碼與呼叫端一致；輸出已被重導 (管線 / 檔案) 時維持原本的去處
            const int StdOutput = -11;
            IntPtr output = GetStdHandle(StdOutput);
            bool redirected = GetFileType(output) != 0;
            AttachConsole(-1);
            if (redirected) SetStdHandle(StdOutput, output);
            try { return RunBatch(args).GetAwaiter().GetResult(); }
            catch (Exception ex) { Console.WriteLine("執行失敗：" + ex); return 3; }
        }

        private static async Task<int> RunBatch(string[] args)
        {
            if (!File.Exists(args[0]))
            {
                Console.WriteLine("用法：MRMPHostSimulator.exe <scenario.json> [robotId]（不帶參數則開啟視窗）");
                return 2;
            }
            var scenario = JObject.Parse(File.ReadAllText(args[0], Encoding.UTF8));
            string broker = ScenarioRunner.Str(scenario["broker"], "127.0.0.1");
            int port = Describe.Int(scenario["port"], 1883);
            string root = ScenarioRunner.Str(scenario["topic_root"], "mrmp");
            string robotId = args.Length > 1 ? args[1] : ScenarioRunner.Str(scenario["robot_id"], "06bd4748-c983-11ef-80f9-43210b617fb8");

            Directory.CreateDirectory(LogDir);
            string logFile = Path.Combine(LogDir, "batch_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".log");
            var gate = new object();
            Action<string> log = line =>
            {
                lock (gate)
                {
                    Console.WriteLine(line);
                    File.AppendAllText(logFile, DateTime.Now.ToString("HH:mm:ss.fff") + " " + line + Environment.NewLine, Encoding.UTF8);
                }
            };

            using (var session = new HostSession())
            {
                session.Log += log;
                session.EntryAdded += e =>
                {
                    log("    " + (e.Seq > 0 ? "#" + e.Seq + " " : "") + e.KindText + " " + e.Summary + (e.Issues.Count > 0 ? "  [" + e.CheckText + "]" : ""));
                    log("        Topic: " + e.Topic);
                    log("        JSON : " + e.Payload);
                };
                session.MissionFinished += trace => Task.Run(() =>
                {
                    try { log("    md 紀錄：" + MdLogWriter.Save(trace, LogDir, true)); }
                    catch (Exception ex) { log("    md 紀錄寫入失敗：" + ex.Message); }
                });

                await session.ConnectAsync(broker, port, root, robotId);
                var result = await ScenarioRunner.RunAsync(session, scenario, log, CancellationToken.None);
                await Task.Delay(300);
                await session.DisconnectAsync();
                log("批次紀錄：" + logFile);
                return result.Fail == 0 ? 0 : 1;
            }
        }
    }
}
