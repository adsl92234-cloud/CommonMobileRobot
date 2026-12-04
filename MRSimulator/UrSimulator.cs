using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MRSimulator
{
    /// <summary>
    /// UR 手臂 Socket 模擬 (Client)：連到主程式 UR_Robot Socket Server，
    /// 收 ~Cmd,...@ 回 ~Ack,...,0@ 及對應 ~Evt,...@。
    /// </summary>
    public class UrSimulator : IDisposable
    {
        public event Action<string> Log;
        public int MotionDelayMs { get; set; } = 3000;
        public double FailRate { get; set; } = 0;

        private readonly Random _rnd = new Random();
        private readonly object _sendLock = new object();
        private TcpClient _client;
        private NetworkStream _stream;
        private CancellationTokenSource _cts;

        public bool Connected => _client?.Connected ?? false;

        /// <summary>Offline / Connected / Remote / Local / Busy:{action}</summary>
        public string State { get; private set; } = "Offline";
        public event Action<string> StateChanged;
        private void SetState(string s)
        {
            if (State == s) return;
            State = s;
            StateChanged?.Invoke(s);
        }
        private string _idleState = "Connected";

        public bool Connect(string ip, int port)
        {
            try
            {
                Disconnect();
                _client = new TcpClient();
                _client.Connect(ip, port);
                _stream = _client.GetStream();
                _cts = new CancellationTokenSource();
                var token = _cts.Token;
                Task.Run(() => ReceiveLoop(token));
                Log?.Invoke($"UR 模擬已連線 {ip}:{port}");
                _idleState = "Connected";
                SetState(_idleState);
                return true;
            }
            catch (Exception ex)
            {
                Log?.Invoke("UR 模擬連線失敗：" + ex.Message);
                return false;
            }
        }

        public void Disconnect()
        {
            try { _cts?.Cancel(); } catch { }
            try { _stream?.Close(); } catch { }
            try { _client?.Close(); } catch { }
            _client = null;
            _stream = null;
            SetState("Offline");
        }

        private void ReceiveLoop(CancellationToken token)
        {
            var buf = new byte[4096];
            var sb = new StringBuilder();
            try
            {
                while (!token.IsCancellationRequested)
                {
                    int n = _stream.Read(buf, 0, buf.Length);
                    if (n <= 0) break;
                    sb.Append(Encoding.ASCII.GetString(buf, 0, n));
                    string all = sb.ToString();
                    int end;
                    while ((end = all.IndexOf('@')) >= 0)
                    {
                        string frame = all.Substring(0, end);
                        all = all.Substring(end + 1);
                        int st = frame.LastIndexOf('~');
                        if (st >= 0) Handle(frame.Substring(st + 1));
                    }
                    sb.Clear().Append(all);
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested) Log?.Invoke("UR 模擬接收中斷：" + ex.Message);
            }
            Log?.Invoke("UR 模擬已斷線");
            SetState("Offline");
        }

        private void Handle(string msg)
        {
            Log?.Invoke("UR <- " + msg);
            var p = msg.Split(',');
            if (p.Length < 2 || !p[0].Trim().Equals("Cmd", StringComparison.OrdinalIgnoreCase)) return;
            string action = NormalizeAction(p[1].Trim());
            string args = p.Length > 2 ? "," + string.Join(",", p, 2, p.Length - 2) : "";
            bool fail = FailRate > 0 && _rnd.NextDouble() < FailRate;

            switch (action)
            {
                case "Remote":
                case "Local":
                    Send($"Ack,{action}{args},0");
                    _idleState = action == "Remote" ? "Ready (Remote)" : "Local";
                    SetState(_idleState);
                    break;
                case "Home":
                    Task.Run(() => Motion(action, args, fail, null, "20000"));
                    break;
                case "MovePose":
                    Task.Run(() => Motion(action, args, fail, null, "20003"));
                    break;
                case "Transfer":
                    Task.Run(() => Motion(action, args, fail, "20020", "20021"));
                    break;
                case "GoBarcode":
                    Task.Run(() => Motion(action, args, fail, "20001", "20002"));
                    break;
                case "Clamp":
                    Send($"Ack,{action}{args},0");
                    Send("Evt,20102,Clamp");
                    break;
                case "Unclamp":
                    Send($"Ack,{action}{args},0");
                    Send("Evt,20101,Unclamp");
                    break;
                default:
                    Send($"Ack,{action}{args},0");
                    break;
            }
        }

        private static readonly string[] KnownActions = { "Remote", "Local", "Home", "MovePose", "Transfer", "GoBarcode", "Clamp", "Unclamp" };

        private static string NormalizeAction(string action)
        {
            foreach (var a in KnownActions)
                if (a.Equals(action, StringComparison.OrdinalIgnoreCase)) return a;
            return action;
        }

        private void Motion(string action, string args, bool fail, string startEvt, string endEvt)
        {
            if (fail)
            {
                Send($"Ack,{action}{args},1");
                Log?.Invoke($"UR 模擬 {action} 失敗 (FailRate)");
                return;
            }
            Send(action == "Transfer" ? $"Ack,{action},0" : $"Ack,{action}{args},0");
            SetState("Busy: " + action + args);
            if (startEvt != null) Send(action == "Transfer"
                ? $"Evt,{startEvt},{action},Start,None,0{args}"
                : $"Evt,{startEvt},{action}{args}");
            Thread.Sleep(Math.Max(0, MotionDelayMs));
            // 實機 Transfer 回到原點後，先送 HomeEnd 再送 RobotEnd
            if (action == "Transfer") Send("Evt,20000,Home");
            Send(action == "GoBarcode"
                ? $"Evt,{endEvt},{action}{args},SIM{_rnd.Next(1000, 9999)},"
                : action == "Transfer" ? $"Evt,{endEvt},{action},End,None,0{args}"
                : $"Evt,{endEvt},{action}{args}");
            if (Connected) SetState(_idleState);
        }

        private void Send(string body)
        {
            try
            {
                var data = Encoding.ASCII.GetBytes("~" + body + "@");
                lock (_sendLock) _stream?.Write(data, 0, data.Length);
                Log?.Invoke("UR -> " + body);
            }
            catch (Exception ex)
            {
                Log?.Invoke("UR 模擬送出失敗：" + ex.Message);
            }
        }

        public void Dispose() => Disconnect();
    }
}
