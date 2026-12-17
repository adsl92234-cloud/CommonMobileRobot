using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AML.E84
{
    public partial class E84Control_Cantops : UserControl
    {
        public AML_LogPage Log = new AML_LogPage();
        /// <summary>ADAM 寫入明細獨立記錄；失敗同時保留於 E84/System。</summary>
        public AML_LogPage AdamLog { get; } = new AML_LogPage();
        public string ModuleName = "E84";
        public E84Control_Cantops()
        {
            InitializeComponent();
        }

        private void WriteAdamLog(bool success, string message)
        {
            if (AdamLog.InvokeRequired)
            {
                AdamLog.BeginInvoke(new MethodInvoker(() => WriteAdamLog(success, message)));
                return;
            }

            AdamLog.Write(message);
            if (!success)
            {
                E84ActiveUnit1_WriteLog(2, message);
                WriteSystemLog("ADAM 輸出失敗 / ADAM output failed: " + message);
            }
        }

        private void WriteSystemLog(string message)
        {
            if (Log.InvokeRequired)
            {
                Log.BeginInvoke(new MethodInvoker(() => WriteSystemLog(message)));
                return;
            }

            Log.WriteSystemLog(message);
        }

        public void WriteSystemSummary(string message)
        {
            WriteSystemLog(message);
        }

        public E84Unit_Cantops[] E84_Unit;
        private int E84Count;
        private bool simulationMode;

        //一台 Adam6350 (18DI/18DO) 同時控制兩個 RF E84
        public Adam6000s Adam6350;
        public delegate void DOEventHandler(string moduleName, int index, bool result);

        public delegate void E84HandoffEvent(int index, E84Unit_Cantops.E84ActiveEvt EventType, bool Result);
        public event E84HandoffEvent E84ActiveEvent;
        public delegate void ErrorEvent(int index, int errcode, string Description);
        public event ErrorEvent E84ActiveErrorTrigger;
        public delegate void LogEvent(int level, string ErrDescription);
        public event LogEvent WriteLogEvt;
        public enum E84ActiveCtrl { StartLoad, StartUnLoad, StartSwap, TransferStart, TransferFinish, Reset };

        //Setting.xml 節點: Setting/E84/AdamIP, AdamPort, Count, TD0, TA1, TA2, TA3, TA6, WaitHOon
        //每個 E84: Setting/E84/E84_N/DIStart、DOStart (DI 取 6 點、DO 取 8 點，預設 #1=0/0)
        //E84 #2 (儲位資訊): Setting/E84/Station/Enable、StnDOStart(預設8，STN_1~7 以二進位表示 slot)、Valid2DO(預設15)、Go2DI(預設6)
        //Station 模式 (預設): 只有 E84 #1 做標準交握；E84 #2 不初始化交握狀態機/DIO (DO8~15 為 STN/VALID2)，只保留 RS232 ID/CH 設定
        public void Initial(int e84Count = -1, bool simulation = false)
        {
            try
            {
                simulationMode = simulation;
                string LogPath = XML.Read("Setting", "Setting/Form1/Logfolder", "C:\\AML");
                int LogCounterLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogCountLimit", "200"));
                int LogFolderLimit = Convert.ToUInt16(XML.Read("Setting", "Setting/Form1/LogFolderLimit", "30"));
                Log.Initial(ModuleName, false, true, LogPath, LogCounterLimit, LogFolderLimit);
                AdamLog.Initial("ADAM", false, true, LogPath, LogCounterLimit, LogFolderLimit);
                _ = AdamLog.Handle;

                string node = "Setting/E84/";
                string adamIP = XML.Read("Setting", node + "AdamIP", "192.168.8.40");
                int adamPort = Convert.ToInt32(XML.Read("Setting", node + "AdamPort", "502"));
                int count = e84Count >= 0 ? e84Count : Convert.ToInt32(XML.Read("Setting", node + "Count", "1"));

                E84_Unit = new E84Unit_Cantops[] { e84Unit_Cantops1, e84Unit_Cantops2 };
                E84Count = Math.Min(count, E84_Unit.Length);
                foreach (E84Unit_Cantops e84 in E84_Unit)
                    e84.Visible = false;
                e84Unit_Cantops3.Visible = false;
                e84Unit_Cantops4.Visible = false;

                Adam6350 = new Adam6000s(Adam6000s.AdammSeries.Adam6350, AdamLog, "ADAM6350", adamIP, adamPort, 200);
                StationMode = XML.Read("Setting", node + "Station/Enable", "1") == "1";

                for (int i = 0; i < E84Count; i++)
                {
                    if (StationMode && i > 0)
                    {
                        E84_Unit[i].Unitname = "E84#" + (i + 1);
                        WriteSystemLog(E84_Unit[i].Unitname + " Station mode: RS232 only (STN/VALID2/GO2 由 E84#1 管理)");
                        continue;
                    }
                    string unitNode = node + "E84_" + (i + 1) + "/";
                    int diStart = Convert.ToInt32(XML.Read("Setting", unitNode + "DIStart", (i * 8).ToString()));
                    int doStart = Convert.ToInt32(XML.Read("Setting", unitNode + "DOStart", (i * 8).ToString()));
                    int[] di_index = Enumerable.Range(diStart, 6).ToArray();
                    int[] do_index = Enumerable.Range(doStart, 8).ToArray();

                    E84Unit_Cantops unit = E84_Unit[i];
                    unit.Initialize(i, di_index, do_index);
                    unit.TD0 = Convert.ToInt32(XML.Read("Setting", node + "TD0", unit.TD0.ToString()));
                    unit.TA1 = Convert.ToInt32(XML.Read("Setting", node + "TA1", unit.TA1.ToString()));
                    unit.TA2 = Convert.ToInt32(XML.Read("Setting", node + "TA2", unit.TA2.ToString()));
                    unit.TA3 = Convert.ToInt32(XML.Read("Setting", node + "TA3", unit.TA3.ToString()));
                    unit.TA6 = Convert.ToInt32(XML.Read("Setting", node + "TA6", unit.TA6.ToString()));
                    unit.WaitHOon = Convert.ToInt32(XML.Read("Setting", node + "WaitHOon", unit.WaitHOon.ToString()));
                    if (i == 0 && StationMode)
                    {
                        int stnDOStart = Convert.ToInt32(XML.Read("Setting", node + "Station/StnDOStart", "8"));
                        int valid2DO = Convert.ToInt32(XML.Read("Setting", node + "Station/Valid2DO", "15"));
                        int go2DI = Convert.ToInt32(XML.Read("Setting", node + "Station/Go2DI", "6"));
                        unit.InitStation(Enumerable.Range(stnDOStart, 7).ToArray(), valid2DO, go2DI);
                        WriteSystemLog("E84#2 Station STN DO:" + stnDOStart + "~" + (stnDOStart + 6) + " VALID2 DO:" + valid2DO + " GO2 DI:" + go2DI);
                    }
                    unit.E84DOCtrl += E84ActiveUnit1_E84DOCtrl;
                    unit.WriteLog += (level, description) => E84ActiveUnit1_WriteLog(level, "[" + unit.Unitname + "] " + description);
                    unit.WriteSignalLog += (index, output, level, description) =>
                        E84ActiveUnit1_WriteLog(level, "[MR " + (output ? "->" : "<-") + " E84#" + (index + 1) + "] " + description);
                    unit.ErrorTrigger += E84ActiveControl_ErrorTrigger;
                    unit.E84Event += E84ActiveControl_E84Event;
                    Adam6350.DI_Change += unit.DAQ_DI_Change;
                    Adam6350.DO_Change += unit.DAQ_DO_Change;
                    unit.Visible = true;
                    WriteSystemLog(unit.Unitname + " DI:" + diStart + "~" + (diStart + 5) + " DO:" + doStart + "~" + (doStart + 7));
                }

                InitialRS232(node);
                if (simulationMode)
                {
                    WriteSystemLog("E84 模擬模式：不連接 ADAM 或設定實體 E84");
                    return;
                }

                Adam6350.StartAdam();
                Task.Run(() =>
                {
                    lock (channelLock)
                    {
                        for (int i = 0; i < E84Count; i++)
                            if (E84_Com[i] != null)
                                OpenSerialPort(i);
                        System.Threading.Thread.Sleep(1000);
                        SetAllE84Channels();
                    }
                });
            }
            catch (Exception ex)
            {
                WriteSystemLog("E84 Initial Fail: " + ex.Message);
            }
        }

        //RS232 (Cantops BC 命令): Setting/E84/E84_N/ComPort、BaudRate、Media、ID、CH、PortNo、OHTNo、SelectDO
        public class E84RS232Config
        {
            public string ComPort = "";
            public int BaudRate = 38400;
            public int Media = 2;
            public string ID = "111111";
            public string DefaultID = "111111";
            public int CH = 128;
            public int PortNo = 0;
            public string OHTNo = "000001";
            public int SelectDO = 7;
        }

        public E84RS232Config[] E84_RS232Cfg;
        public SerialPort[] E84_Com;
        //SELECT 共用 (DO7 同時接兩台)，SELECT ON 會清除設定，所有 RS232 設定共用一把鎖
        private readonly object channelLock = new object();
        private const int RS232Retry = 3;
        private const int RS232Timeout = 1000;
        private const int SelectOnDelay = 300;
        private const int ChannelGroupRetry = 2;
        private const int ConnectionTimeoutMs = 3000;
        private static readonly int[] ConnectionDI = { 5, 6 };

        public string GetChannelDisplay(int index)
        {
            if (E84_RS232Cfg == null || index < 0 || index >= E84Count || E84_RS232Cfg[index] == null)
                return "E84 #" + (index + 1) + " 未啟用";
            E84RS232Config c = E84_RS232Cfg[index];
            bool[] inputs = Adam6350 == null ? null : Adam6350.DI;
            bool? connected = Adam6350 != null && Adam6350.IsConnect && inputs != null && ConnectionDI[index] < inputs.Length
                ? (bool?)inputs[ConnectionDI[index]] : null;
            return FormatChannelDisplay(index, c, simulationMode, connected);
        }

        private static string FormatChannelDisplay(int index, E84RS232Config config, bool simulation, bool? connected)
        {
            string state = simulation ? "模擬" : !connected.HasValue ? "未知" : connected.Value ? "已連線" : "未連線";
            string idLabel = config.ID == config.DefaultID ? "預設 ID:" : "設定 ID:";
            return "E84 #" + (index + 1) + "  " + config.ComPort + "  " + idLabel + config.ID + "  CH:" + config.CH +
                "  (DI" + ConnectionDI[index] + ") " + state;
        }

        /// <summary>E84 #1 負責 STN/VALID2/GO2，E84 #2 只做 RS232 設定</summary>
        public bool StationMode { get; private set; }
        /// <summary>要跑標準交握的 E84 數量 (Station 模式只有 E84 #1)</summary>
        public int HandshakeCount { get { return StationMode ? Math.Min(1, E84Count) : E84Count; } }

        private void InitialRS232(string node)
        {
            E84_RS232Cfg = new E84RS232Config[E84_Unit.Length];
            E84_Com = new SerialPort[E84_Unit.Length];
            for (int i = 0; i < E84Count; i++)
            {
                string n = node + "E84_" + (i + 1) + "/";
                E84RS232Config c = new E84RS232Config();
                c.ComPort = XML.Read("Setting", n + "ComPort", "");
                c.BaudRate = Convert.ToInt32(XML.Read("Setting", n + "BaudRate", "38400"));
                c.Media = Convert.ToInt32(XML.Read("Setting", n + "Media", "2"));
                c.ID = XML.Read("Setting", n + "ID", (i + 1).ToString().PadLeft(6, (char)('1' + i)));
                c.DefaultID = c.ID;
                c.CH = Convert.ToInt32(XML.Read("Setting", n + "CH", "128"));
                c.PortNo = Convert.ToInt32(XML.Read("Setting", n + "PortNo", "0"));
                c.OHTNo = XML.Read("Setting", n + "OHTNo", "000001");
                int defaultSelect = StationMode && i > 0 ? E84_RS232Cfg[0].SelectDO :
                    Convert.ToInt32(XML.Read("Setting", n + "DOStart", (i * 8).ToString())) + 7;
                c.SelectDO = Convert.ToInt32(XML.Read("Setting", n + "SelectDO", defaultSelect.ToString()));
                E84_RS232Cfg[i] = c;
                if (c.ComPort != "")
                    E84_Com[i] = new SerialPort();
                WriteSystemLog(E84_Unit[i].Unitname + " RS232 " + c.ComPort + " " + c.BaudRate +
                    " Media:" + c.Media + " ID:" + c.ID + " CH:" + c.CH + " PortNo:" + c.PortNo +
                    " OHTNo:" + c.OHTNo + " SELECT DO:" + c.SelectDO);
            }
        }

        public bool OpenSerialPort(int index)
        {
            if (E84_RS232Cfg == null || index < 0 || index >= E84_Com.Length || E84_Com[index] == null)
                return false;
            E84RS232Config c = E84_RS232Cfg[index];
            SerialPort com = E84_Com[index];
            string name = E84_Unit[index].Unitname;
            try
            {
                if (com.IsOpen)
                    com.Close();
                com.ReadTimeout = 2000;
                com.WriteTimeout = 2000;
                com.PortName = c.ComPort;
                com.BaudRate = c.BaudRate;
                com.Parity = Parity.None;
                com.DataBits = 8;
                com.StopBits = StopBits.One;
                com.Open();
                E84ActiveUnit1_WriteLog(2, name + " E84 RS232 連線成功 (" + c.ComPort + ")");
                if (!simulationMode && !ClearOutputsExceptSelect())
                {
                    com.Close();
                    E84ActiveUnit1_WriteLog(2, name + " RS232 已關閉：連線後 DO 清除失敗");
                    E84ActiveControl_ErrorTrigger(index, 910, "RS232 連線後 DO 清除失敗");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                E84ActiveUnit1_WriteLog(2, name + " 與 E84 RS232 連線失敗 (" + c.ComPort + "): " + ex.Message);
                if (com.IsOpen)
                    CloseSerialPort(index);
                return false;
            }
        }

        public bool CloseSerialPort(int index)
        {
            if (E84_Com == null || index < 0 || index >= E84_Com.Length || E84_Com[index] == null)
                return false;
            try
            {
                if (E84_Com[index].IsOpen)
                {
                    E84_Com[index].Close();
                    E84ActiveUnit1_WriteLog(2, E84_Unit[index].Unitname + " 與 E84 RS232 連線終止");
                }
                return true;
            }
            catch (Exception ex)
            {
                E84ActiveUnit1_WriteLog(2, E84_Unit[index].Unitname + " 與 E84 RS232 連線終止失敗: " + ex.Message);
                return false;
            }
        }

        public static string CalcSum(string text)
        {
            int sum = 0;
            foreach (char ch in text)
                sum += (byte)ch;
            return (sum & 0xFF).ToString("X2");
        }

        public static string BuildBcCommand(int media, string id, int ch, int portNo, string oht)
        {
            string body = "BC=" + media + ":" + id + ":" + ch + ":" + portNo + ":" + oht;
            return "<" + body + CalcSum(body) + ">";
        }

        //回傳 0=成功, 1=N 封包錯誤, 2=n SUM 錯誤, 3=t 設定時點錯誤, 4=逾時, 5=回應內容/SUM 不符
        private int ParseBcResponse(string resp, string cmd)
        {
            if (string.IsNullOrEmpty(resp)) return 4;
            int s = resp.IndexOf('[');
            int e = resp.IndexOf(']', s < 0 ? 0 : s);
            if (s < 0 || e < 0) return 4;
            string body = resp.Substring(s + 1, e - s - 1);
            if (body.StartsWith("N ")) return 1;
            if (body.StartsWith("n ")) return 2;
            if (body.StartsWith("t ")) return 3;
            if (body.Length < 3 || !body.StartsWith("BC=")) return 5;
            string data = body.Substring(0, body.Length - 2);
            if (CalcSum(data) != body.Substring(body.Length - 2)) return 5;
            //回應: BC=2:569A-ID:CH:N:OHT ; 命令: BC=2:ID:CH:N:OHT
            string echo = data.Replace(":569A-", ":");
            return echo == cmd.Substring(1, cmd.Length - 4) ? 0 : 5;
        }

        public bool ClearOutputsExceptSelect()
        {
            lock (channelLock)
            {
                if (Adam6350 == null || !Adam6350.IsConnect || E84_RS232Cfg == null)
                {
                    E84ActiveUnit1_WriteLog(2, "E84 DO 清除失敗：ADAM 未連線或 E84 設定未完成");
                    return false;
                }

                var selectDOs = new HashSet<int>(E84_RS232Cfg.Take(E84Count)
                    .Where(c => c != null).Select(c => c.SelectDO));
                for (int i = 0; i < HandshakeCount; i++)
                    selectDOs.Add(E84_Unit[i].SelectOutputIndex);
                if (E84Count == 0 || selectDOs.Count == 0 || selectDOs.Any(i => i < 0 || i >= Adam6350.DigitalOutputCount))
                {
                    E84ActiveUnit1_WriteLog(2, "E84 DO 清除失敗：SELECT DO 設定無效");
                    return false;
                }

                for (int i = 0; i < HandshakeCount; i++)
                    E84_Unit[i].InterruptForOutputClear();

                bool success = ClearOutputChannels(Adam6350.DigitalOutputCount, selectDOs, i =>
                {
                    try
                    {
                        return E84ActiveUnit1_E84DOCtrl(i, false);
                    }
                    catch (Exception ex)
                    {
                        WriteAdamLog(false, "E84 DO" + i + " OFF 寫入例外: " + ex.Message);
                        return false;
                    }
                });
                if (success)
                    for (int i = 0; i < HandshakeCount; i++)
                        E84_Unit[i].StationOutputsCleared();
                E84ActiveUnit1_WriteLog(success ? 1 : 2,
                    "E84 DO 清除" + (success ? "完成" : "失敗") + "，保留 SELECT DO:" + string.Join(",", selectDOs));
                return success;
            }
        }

        internal static bool ClearOutputChannels(int count, ISet<int> selectDOs, Func<int, bool> clearOutput)
        {
            bool success = true;
            for (int i = 0; i < count; i++)
                if (!selectDOs.Contains(i))
                    success = clearOutput(i) && success;
            return success;
        }

        //[修改] 直接指定 DO 編號，回傳是否寫入成功
        private bool SetSelectDO(int selectDO, bool on)
        {
            return E84ActiveUnit1_E84DOCtrl(selectDO, on);
        }

        public bool SetE84SelectAll(bool on)
        {
            if (E84_RS232Cfg == null || E84Count == 0)
                return false;
            if (Adam6350 == null || !Adam6350.IsConnect)
            {
                E84ActiveUnit1_WriteLog(2, "E84 SELECT DO 寫入失敗: Adam 未連線");
                return false;
            }

            List<int> selectDOs = E84_RS232Cfg.Take(E84Count)
                .Where(c => c != null)
                .Select(c => c.SelectDO)
                .Distinct()
                .ToList();
            if (selectDOs.Count == 0)
                return false;

            lock (channelLock)
            {
                bool success = true;
                foreach (int d in selectDOs)
                    success = SetSelectDO(d, on) && success;
                E84ActiveUnit1_WriteLog(1, "E84 SELECT " + (on ? "ON" : "OFF") + ", DO:" + string.Join(",", selectDOs));
                return success;
            }
        }

        //只負責送 BC 命令 + 重試，不處理 SELECT。回傳 code: 0=成功
        //呼叫端需已持有 channelLock 且 SELECT 為 ON
        private int SendBcWithRetry(int index)
        {
            E84RS232Config c = E84_RS232Cfg[index];
            SerialPort com = E84_Com[index];
            string cmd = BuildBcCommand(c.Media, c.ID, c.CH, c.PortNo, c.OHTNo);
            int code = 4;

            if (!com.IsOpen && !OpenSerialPort(index))
                throw new InvalidOperationException("RS232 未開啟: " + c.ComPort);

            for (int t = 1; t <= RS232Retry; t++)
            {
                com.DiscardInBuffer();
                E84ActiveUnit1_WriteLog(1, "[MR -> E84#" + (index + 1) + "] RS232 attempt " + t + " TX: " + cmd);
                com.Write(cmd);
                string resp = "";
                DateTime end = DateTime.Now.AddMilliseconds(RS232Timeout);
                while (DateTime.Now < end && !resp.Contains("]"))
                {
                    if (com.BytesToRead > 0) resp += com.ReadExisting();
                    else System.Threading.Thread.Sleep(20);
                }
                code = ParseBcResponse(resp, cmd);
                if (resp.Length > 0)
                    E84ActiveUnit1_WriteLog(1, "[MR <- E84#" + (index + 1) + "] RS232 attempt " + t + " RX: " + resp + " 結果:" + code);
                else
                    E84ActiveUnit1_WriteLog(2, "[E84#" + (index + 1) + "] RS232 attempt " + t + " no response, 結果:" + code);
                if (code == 0) break;
                if (t < RS232Retry)
                {
                    CloseSerialPort(index);
                    System.Threading.Thread.Sleep(200);
                    if (!OpenSerialPort(index))
                        throw new InvalidOperationException("RS232 重新開啟失敗: " + c.ComPort);
                }
            }
            return code;
        }

        //SELECT ON (全部) -> 設定 #1 -> 設定 #2 -> SELECT OFF (全部)
        //SELECT 線共用且 SELECT ON 會立刻清除設定，所以必須在同一次 SELECT ON 內設定完所有 E84；
        //任一台失敗就整組重新 SELECT 並全部重設 (最多 ChannelGroupRetry 次)
        public bool SetAllE84Channels()
        {
            if (E84_RS232Cfg == null || E84_Com == null || E84Count == 0)
                return false;

            List<int> units = Enumerable.Range(0, E84Count).ToList();
            foreach (int i in units)
            {
                if (E84_Com[i] == null)
                {
                    E84ActiveUnit1_WriteLog(2, E84_Unit[i].Unitname + " 未設定 RS232 COM Port");
                    E84ActiveControl_ErrorTrigger(i, 910, "E84 未設定 RS232 COM Port");
                    return false;
                }
            }

            if (Adam6350 == null || !Adam6350.IsConnect)
            {
                foreach (int i in units)
                    E84ActiveControl_ErrorTrigger(i, 910, "E84 RS232 設定失敗: Adam 未連線，無法 SELECT");
                return false;
            }

            //SELECT DO 去重複 (兩台共用同一條 SELECT 線時只開一次)
            List<int> selectDOs = units.Select(i => E84_RS232Cfg[i].SelectDO).Distinct().ToList();
            int[] codes = Enumerable.Repeat(4, E84Count).ToArray();

            lock (channelLock)
            {
                for (int attempt = 1; attempt <= ChannelGroupRetry; attempt++)
                {
                    foreach (int i in units)
                        codes[i] = 4;
                    bool selectOn = true;
                    bool selectOff = true;
                    try
                    {
                        //1. 全部 SELECT ON (會清除所有 E84 設定)
                        foreach (int d in selectDOs)
                            selectOn = SetSelectDO(d, true) && selectOn;
                        if (!selectOn)
                            throw new InvalidOperationException("SELECT ON 寫入失敗");
                        E84ActiveUnit1_WriteLog(1, "E84 SELECT ON, DO:" + string.Join(",", selectDOs) + " (第" + attempt + "次)");
                        System.Threading.Thread.Sleep(SelectOnDelay);
                        if (!WaitForConnectionState(units, false))
                        {
                            selectOn = false;
                            throw new InvalidOperationException("SELECT ON 後 DI 未全部 OFF");
                        }

                        //2. 同一次 SELECT ON 內依序設定 #1 -> #2
                        foreach (int i in units)
                        {
                            try
                            {
                                codes[i] = SendBcWithRetry(i);
                            }
                            catch (Exception ex)
                            {
                                codes[i] = 9;
                                WriteSystemLog(E84_Unit[i].Unitname + " RS232 例外: " + ex.Message);
                            }
                            if (codes[i] != 0)
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteSystemLog("E84 SetAllE84Channels 例外: " + ex.Message);
                    }
                    finally
                    {
                        //3. 不論成功失敗，全部 SELECT OFF
                        foreach (int d in selectDOs)
                        {
                            try { selectOff = SetSelectDO(d, false) && selectOff; }
                            catch (Exception ex)
                            {
                                selectOff = false;
                                E84ActiveUnit1_WriteLog(2, "E84 SELECT DO" + d + " OFF 例外: " + ex.Message);
                            }
                        }
                        WriteAdamLog(selectOff, "E84 SELECT OFF, DO:" + string.Join(",", selectDOs) + (selectOff ? " 寫入成功" : " 寫入失敗"));
                    }

                    if (selectOn && selectOff && units.All(i => codes[i] == 0))
                    {
                        if (WaitForConnectionState(units, true))
                            return true;
                        foreach (int i in units)
                            codes[i] = 10;
                    }
                    else if (!selectOn || !selectOff)
                    {
                        foreach (int i in units)
                            codes[i] = 10;
                    }
                    if (!selectOff)
                        break;
                    if (attempt < ChannelGroupRetry)
                        E84ActiveUnit1_WriteLog(1, "E84 設定或連線確認失敗，重新 SELECT 並整組重設");
                }
            }

            //4. 最終失敗才回報錯誤
            foreach (int i in units)
            {
                if (codes[i] != 0)
                    E84ActiveControl_ErrorTrigger(i, 900 + codes[i], "E84 RS232 設定失敗(整組重試" + ChannelGroupRetry + "次), code=" + codes[i]);
            }
            return false;
        }

        private bool WaitForConnectionState(List<int> units, bool expected)
        {
            var timer = System.Diagnostics.Stopwatch.StartNew();
            bool[] inputs = null;
            do
            {
                inputs = Adam6350.IsConnect ? Adam6350.DI : null;
                if (ConnectionsMatch(units, inputs, expected))
                {
                    E84ActiveUnit1_WriteLog(1, "E84 SELECT " + (expected ? "OFF" : "ON") + " 後 DI 確認: " +
                        string.Join(", ", units.Select(i => "E84#" + (i + 1) + " DI" + ConnectionDI[i] + (expected ? " ON" : " OFF"))));
                    return true;
                }
                System.Threading.Thread.Sleep(200);
            } while (timer.ElapsedMilliseconds < ConnectionTimeoutMs);

            E84ActiveUnit1_WriteLog(2, "E84 SELECT " + (expected ? "OFF" : "ON") + " 後 DI 確認失敗: " +
                string.Join(", ", units.Select(i => "E84#" + (i + 1) + " DI" + ConnectionDI[i] + " " +
                    (inputs == null || ConnectionDI[i] >= inputs.Length ? "未知" : inputs[ConnectionDI[i]] ? "ON" : "OFF"))));
            return false;
        }

        internal static bool ConnectionsMatch(IEnumerable<int> units, bool[] inputs, bool expected)
        {
            return inputs != null && units.Any() && units.All(i => i >= 0 && i < ConnectionDI.Length &&
                ConnectionDI[i] < inputs.Length && inputs[ConnectionDI[i]] == expected);
        }

        /// <summary>
        /// 依站點切換 ID/CH (mr_station.e84_N_id / e84_N_ch) 後整組重設。
        /// ids/chs 索引對應 E84 序號 (0 起算)，空值/null 表示該台沿用目前設定。
        /// </summary>
        public bool SetStationChannels(string[] ids, int?[] chs)
        {
            if (E84_RS232Cfg == null)
                return false;
            lock (channelLock)
            {
                bool any = false;
                for (int i = 0; i < E84Count; i++)
                {
                    string id = (ids != null && i < ids.Length) ? ids[i] : null;
                    int? ch = (chs != null && i < chs.Length) ? chs[i] : null;
                    if (string.IsNullOrEmpty(id) && !ch.HasValue)
                        continue;
                    if (E84_RS232Cfg[i] == null)
                        return false;
                    if (!string.IsNullOrEmpty(id)) E84_RS232Cfg[i].ID = id;
                    if (ch.HasValue) E84_RS232Cfg[i].CH = ch.Value;
                    WriteSystemLog(E84_Unit[i].Unitname + " RS232 切換 ID:" + E84_RS232Cfg[i].ID + " CH:" + E84_RS232Cfg[i].CH);
                    any = true;
                }
                if (!any)
                    WriteSystemLog("站點未指定 ID/CH，使用目前設定並重新確認連線");
                if (simulationMode)
                {
                    WriteSystemLog("[SIM] 站點 E84 目標設定已更新，未操作硬體");
                    return true;
                }
                return SetAllE84Channels();
            }
        }

        //單台重設也會 SELECT ON 清除共用 SELECT 的其他 E84，故一律整組重設
        public bool SetE84Channel(int index)
        {
            if (E84_RS232Cfg == null || index < 0 || index >= E84Count || E84_Com[index] == null)
                return false;
            return SetAllE84Channels();
        }

        public void CloseRS232()
        {
            if (E84_Com == null) return;
            for (int i = 0; i < E84_Com.Length; i++)
                CloseSerialPort(i);
        }

        //Event 行為
        void E84ActiveControl_E84Event(int index, E84Unit_Cantops.E84ActiveEvt EventType, bool Result)
        {
            if (E84ActiveEvent != null)
                E84ActiveEvent(index, EventType, Result);

            string unit = "E84#" + (index + 1);
            switch (EventType)
            {
                case E84Unit_Cantops.E84ActiveEvt.E84Ready:
                    WriteSystemLog(unit + (Result ? " 交握就緒 / Handshake ready" : " 交握未就緒 / Handshake not ready"));
                    break;
                case E84Unit_Cantops.E84ActiveEvt.TransferStart:
                    WriteSystemLog(unit + (Result ? " 開始取放 / Transfer started" : " 取放未開始 / Transfer did not start"));
                    break;
                case E84Unit_Cantops.E84ActiveEvt.CarrierDetect:
                    if (Result)
                        WriteSystemLog(unit + " 載具確認完成 / Carrier check completed");
                    break;
                case E84Unit_Cantops.E84ActiveEvt.HandoverFInish:
                    WriteSystemLog(unit + (Result ? " 交握完成 / Handshake completed" : " 交握未完成 / Handshake incomplete"));
                    break;
            }

            //DEMO
            if (EventType == E84Unit_Cantops.E84ActiveEvt.E84Ready)
            {
                /*
                 * 這邊做些事情叫ROBOT開始動，OK的往下做
                 * */
                //E84StartControl(index, E84ActiveCtrl.TransferStart);
                E84ActiveUnit1_WriteLog(1, "[快訊] E84 通知手臂可以開始動了!!!");
            }
            if (EventType == E84Unit_Cantops.E84ActiveEvt.CarrierDetect)
            {
                E84ActiveUnit1_WriteLog(1, "[快訊] E84 通知POD處理完成!!!!!");
            }

        }
        private void E84ActiveControl_ErrorTrigger(int index, int errcode, string Description)
        {
            WriteSystemLog("E84#" + (index + 1) + " 交握異常 / Handshake error: " + Description);
            if (E84ActiveErrorTrigger != null)
                E84ActiveErrorTrigger(index, errcode, Description);
        }

        //DO Control
        bool E84ActiveUnit1_E84DOCtrl(int index, bool OnOff)
        {
            if (Adam6350 == null || !Adam6350.IsConnect)
            {
                WriteAdamLog(false, "E84 DO" + index + (OnOff ? " ON" : " OFF") + " 寫入失敗: ADAM 未連線");
                return false;
            }

            bool ok = Adam6350.SetDO(index, OnOff);
            WriteAdamLog(ok,
                "E84 DO" + index + (OnOff ? " ON" : " OFF") + (ok ? " 寫入成功" : " 寫入失敗"));
            return ok;
        }

        //User Control
        public bool E84StartControl(int index, E84ActiveCtrl Actiontype)
        {
            switch (Actiontype)
            {
                case E84ActiveCtrl.StartLoad:
                    return E84_Unit[index].HandShakeStart(E84Unit_Cantops.E84ActiveEvt.LoadStart);
                case E84ActiveCtrl.StartUnLoad:
                    return E84_Unit[index].HandShakeStart(E84Unit_Cantops.E84ActiveEvt.UnloadStart);
                case E84ActiveCtrl.StartSwap:
                    return E84_Unit[index].SwapStart();
                case E84ActiveCtrl.TransferStart:
                    return E84_Unit[index].TransferStart();
                case E84ActiveCtrl.TransferFinish:
                    return E84_Unit[index].TransferFinsih();
                case E84ActiveCtrl.Reset:
                    E84_Unit[index].ResetE84ActiveUnit();
                    return true;
                default:
                    return false;
            }
        }

        //Log Event
        private void E84ActiveUnit1_WriteLog(int LogLevel, string Description)
        {
            if (WriteLogEvt != null)
                WriteLogEvt(LogLevel, Description);
        }
    }
}