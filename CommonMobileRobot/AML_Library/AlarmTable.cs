using System;
using System.Collections.Generic;
using MobileRobot;

namespace AML
{
    /// <summary>集中 Alarm 定義表 (ALID → 固定描述)，啟動時同步至 SQL am 表</summary>
    public static class AlarmTable
    {
        //=====UR Robot=====
        public const int URDisconnect = 1000000;
        public const int URDisconnectInMotion = 1000001;
        public const int URAckTimeoutBase = 2000000;
        public const int URAckFailBase = 3000000;
        public const int UREndTimeoutBase = 4000000;

        //=====MR=====
        public const int MRDockFail = 5000001;
        public const int MRTranslateFail = 5000002;
        public const int MRUndockFail = 5000003;
        public const int MRUndockTimeout = 5000004;
        public const int MRDisconnect = 5000005;
        public const int MRLowBattery = 5000006;
        public const int MRChargeFail = 5000007; // Legacy: retained for existing alarm history
        public const int MRChargeBeforeFail = 5000008;
        public const int MRChargingFail = 5000009;

        //=====E84 (ALID = E84Base + E84 錯誤碼)=====
        public const int E84Base = 80000000;
        public const int E84GoHoAvTimeout = E84Base + 4318401;
        public const int E84HoAvOff = E84Base + 4318402;
        public const int E84EsOff = E84Base + 4318403;
        public const int E84TD0Timeout = E84Base + 4318404;
        public const int E84TA1Timeout = E84Base + 4318405;
        public const int E84CsOff = E84Base + 4318406;
        public const int E84LoadButPassiveUnload = E84Base + 4318407;
        public const int E84UnloadButPassiveLoad = E84Base + 4318408;
        public const int E84SequenceError = E84Base + 4318409;
        public const int E84TA2Timeout = E84Base + 4318410;
        public const int E84TA3Timeout = E84Base + 4318411;
        public const int E84TA6Timeout = E84Base + 4318412;
        public const int E84GoOff = E84Base + 4318413;
        public const int E84StationInvalid = E84Base + 4318414;
        public const int E84TransferStartFail = E84Base + 4318421;
        public const int E84TransferFinishFail = E84Base + 4318422;
        public const int E84Rs232IllegalPacket = E84Base + 901;
        public const int E84Rs232SumError = E84Base + 902;
        public const int E84Rs232SelectState = E84Base + 903;
        public const int E84Rs232Timeout = E84Base + 904;
        public const int E84Rs232ResponseMismatch = E84Base + 905;
        public const int E84Rs232Exception = E84Base + 909;
        public const int E84Rs232AdamDisconnect = E84Base + 910;

        //=====Core=====
        public const int CoreAutoRunSequenceError = 9900000;
        public const int CoreCycleRunFail = 9900001;
        public const int CoreMissionFail = 9900002;
        public const int CoreMissionLoopException = 9900003;
        public const int CoreStationTableEmpty = 9900004;

        private static readonly Dictionary<int, string> Table = Build();

        private static Dictionary<int, string> Build()
        {
            var alarmTable = new Dictionary<int, string>
            {
                { URDisconnect, "UR_Robot abnormal disconnect" },
                { URDisconnectInMotion, "UR_Robot disconnect during motion" },
                { MRDockFail, "MR Dock fail" },
                { MRTranslateFail, "MR translateKeepingYaw fail" },
                { MRUndockFail, "MR Undock fail" },
                { MRUndockTimeout, "MR Undock timeout" },
                { MRDisconnect, "MR MQTT disconnect" },
                { MRLowBattery, "MR battery low" },
                { MRChargeFail, "MR charge fail" },
                { MRChargeBeforeFail, "MR charge failed before charging" },
                { MRChargingFail, "MR charging interrupted or timed out" },
                { CoreAutoRunSequenceError, "Core auto run sequence error" },
                { CoreCycleRunFail, "Core cycle run fail" },
                { CoreMissionFail, "Core MRMP mission fail" },
                { CoreMissionLoopException, "Core MRMP mission loop exception" },
                { CoreStationTableEmpty, "Core mr_station table is empty" },
                { E84GoHoAvTimeout, "E84 GO ON and wait HO_AV ON timeout" },
                { E84HoAvOff, "E84 HO_AV OFF during handshake" },
                { E84EsOff, "E84 ES OFF during handshake" },
                { E84TD0Timeout, "E84 TD0 timeout: VALID not ON in time" },
                { E84TA1Timeout, "E84 TA1 timeout: L_REQ/U_REQ not ON in time" },
                { E84CsOff, "E84 CS OFF or abnormal signal after CS ON" },
                { E84LoadButPassiveUnload, "E84 Load job but passive requests Unload" },
                { E84UnloadButPassiveLoad, "E84 Unload job but passive requests Load" },
                { E84SequenceError, "E84 handshake sequence error" },
                { E84TA2Timeout, "E84 TA2 timeout: READY not ON in time" },
                { E84GoOff, "E84 GO1/GO2 OFF during handshake" },
                { E84StationInvalid, "E84 station number invalid (must be 1~7)" },
                { E84TransferStartFail, "E84 TransferStart fail (not in READY state)" },
                { E84TransferFinishFail, "E84 TransferFinish fail" },
                { E84Rs232IllegalPacket, "E84 RS232 set fail: illegal data packet (N)" },
                { E84Rs232SumError, "E84 RS232 set fail: SUM check error (n)" },
                { E84Rs232SelectState, "E84 RS232 set fail: not in SELECT ON state (t)" },
                { E84Rs232Timeout, "E84 RS232 set fail: response timeout" },
                { E84Rs232ResponseMismatch, "E84 RS232 set fail: response mismatch" },
                { E84Rs232Exception, "E84 RS232 set fail: exception (COM open/write error)" },
                { E84Rs232AdamDisconnect, "E84 RS232 set fail: Adam disconnected, cannot SELECT" },
            };
            foreach (UR_Robot.URCommand cmd in Enum.GetValues(typeof(UR_Robot.URCommand)))
            {
                alarmTable[URAckTimeoutBase + (int)cmd] = "UR_Robot " + cmd + " Ack timeout";
                alarmTable[URAckFailBase + (int)cmd] = "UR_Robot " + cmd + " Ack fail";
                alarmTable[UREndTimeoutBase + (int)cmd] = "UR_Robot " + cmd + " End timeout";
            }
            return alarmTable;
        }

        public static string GetDescription(int alid)
        {
            string desc;
            return Table.TryGetValue(alid, out desc) ? desc : "Undefined alarm " + alid;
        }

        public static IEnumerable<KeyValuePair<int, string>> All { get { return Table; } }
    }
}
