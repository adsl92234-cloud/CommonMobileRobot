using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AML_Library;

namespace MobileRobot
{
    public partial class UR_Robot
    {
        //=====System Socket (Port 29999)=====
        public void DashboardSocketConnect()
        {
            if (string.IsNullOrEmpty(Dashboard_IP))
            {
                Log.WriteSystemLog(ModuleName, "SystemIP 未設定，無法連線 UR System Server");
                return;
            }
            try
            {
                if (DashboardSocket.SckState == ClientState.Connect)
                    DashboardSocket.Socket_Close();
                DashboardSocket.Socket_Connect(Dashboard_IP, Dashboard_Port);
                Log.Write("System connecting " + Dashboard_IP + ":" + Dashboard_Port);
            }
            catch (Exception ex)
            {
                Log.WriteSystemLog(ModuleName + " System connect fail: " + ex.Message);
            }
        }

        public void SystemSocketDisconnect()
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            try { DashboardSocket.Socket_Close(); } catch { }
        }

        public async Task<bool> SystemSocketReconnectAsync()
        {
            if (!DashboardConfigured)
            {
                Log.WriteSystemLog(ModuleName, "SystemIP 未設定，無法重新連線");
                return false;
            }

            SystemSocketDisconnect();
            await Task.Delay(500);
            DashboardSocketConnect();
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(DashboardConnectTimeOut);
            while (!SystemConnect && !_shutdown && DateTime.UtcNow < deadline)
                await Task.Delay(50);
            return SystemConnect;
        }

        [Obsolete("請改用 SystemSocketDisconnect")]
        public void DashboardSocketDisconnect() { SystemSocketDisconnect(); }

        [Obsolete("請改用 SystemSocketReconnectAsync")]
        public Task<bool> DashboardSocketReconnectAsync() { return SystemSocketReconnectAsync(); }

        private void Dashboard_ConnectEvent()
        {
            lock (DashboardRecvBuffer)
                DashboardRecvBuffer.Clear();
            _systemConnect = true;
            UpdateConnectionDisplay();
            Log.WriteSystemLog(ModuleName, "UR System 已連線");
        }

        private void Dashboard_DisconnectEvent()
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            Log.WriteSystemLog(ModuleName, "UR System 已斷線");
        }

        private void Dashboard_ErrorEvent(string EX)
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            Log.WriteSystemLog(ModuleName, "UR System 異常斷線：" + EX);
        }

        private void Dashboard_CloseEvent()
        {
            _systemConnect = false;
            UpdateConnectionDisplay();
            Log.Write("Stop UR System connection");
        }

        private void Dashboard_DataArrivalEvent(string Data)
        {
            List<string> lines = new List<string>();
            lock (DashboardRecvBuffer)
            {
                DashboardRecvBuffer.Append(Data);
                string buffer = DashboardRecvBuffer.ToString();
                int end;
                while ((end = buffer.IndexOf('\n')) >= 0)
                {
                    string line = buffer.Substring(0, end).Trim();
                    buffer = buffer.Substring(end + 1);
                    if (line.Length > 0)
                        lines.Add(line);
                }
                if (buffer.Length > RecvBufferLimit)
                {
                    Log.Write("UR System -> AML buffer overflow, discard " + buffer.Length + " chars");
                    buffer = string.Empty;
                }
                DashboardRecvBuffer.Clear();
                DashboardRecvBuffer.Append(buffer);
            }

            foreach (string line in lines)
            {
                Log.Write("UR System -> AML", line);
                if (line.StartsWith(DashboardGreeting, StringComparison.OrdinalIgnoreCase))
                    continue;
                DashboardReplyQueue.EnQueue(line);
            }
        }

        /// <summary>
        /// 送出 System 指令並等待一行回覆；未連線或逾時回傳 null。
        /// 會阻塞等待回覆，請勿在 UI 執行緒呼叫。
        /// </summary>
        public string DashboardQuery(string Cmd)
        {
            if (IsOnUIThread)
            {
                Log.WriteSystemLog(ModuleName, "UR System 指令需等待回覆，不可在 UI 執行緒呼叫：" + Cmd);
                return null;
            }
            lock (DashboardLock)
            {
                if (!WaitDashboardConnect())
                {
                    Log.WriteSystemLog(ModuleName, "UR System 未連線，無法送出：" + Cmd);
                    return null;
                }
                DashboardReplyQueue.Clear();
                Log.Write("AML -> UR System", Cmd);
                if (!DashboardSocket.SendData(Cmd + "\n"))
                {
                    Log.WriteSystemLog(ModuleName, "UR System 送出失敗：" + Cmd);
                    return null;
                }
                string reply = DashboardReplyQueue.DeQueue(DashboardReplyTimeOut);
                if (reply == null)
                {
                    Log.WriteSystemLog(ModuleName, "UR System 回覆逾時：" + Cmd);
                    SystemSocketDisconnect();
                }
                return reply;
            }
        }

        private bool WaitDashboardConnect()
        {
            if (SystemConnect)
                return true;
            DashboardSocketConnect();
            DateTime deadline = DateTime.Now.AddMilliseconds(DashboardConnectTimeOut);
            while (!SystemConnect && !_shutdown && DateTime.Now < deadline)
                Thread.Sleep(50);
            return SystemConnect;
        }
    }
}
