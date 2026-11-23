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

        //=====Core=====
        public const int CoreAutoRunSequenceError = 9900000;
        public const int CoreCycleRunFail = 9900001;
        public const int CoreMissionFail = 9900002;

        private static readonly Dictionary<int, string> Table = Build();

        private static Dictionary<int, string> Build()
        {
            var t = new Dictionary<int, string>
            {
                { URDisconnect, "UR_Robot abnormal disconnect" },
                { URDisconnectInMotion, "UR_Robot disconnect during motion" },
                { MRDockFail, "MR Dock fail" },
                { MRTranslateFail, "MR translateKeepingYaw fail" },
                { MRUndockFail, "MR Undock fail" },
                { MRUndockTimeout, "MR Undock timeout" },
                { MRDisconnect, "MR MQTT disconnect" },
                { CoreAutoRunSequenceError, "Core auto run sequence error" },
                { CoreCycleRunFail, "Core cycle run fail" },
                { CoreMissionFail, "Core MRMP mission fail" },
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
            };
            foreach (UR_Robot.URCommand cmd in Enum.GetValues(typeof(UR_Robot.URCommand)))
            {
                t[URAckTimeoutBase + (int)cmd] = "UR_Robot " + cmd + " Ack timeout";
                t[URAckFailBase + (int)cmd] = "UR_Robot " + cmd + " Ack fail";
                t[UREndTimeoutBase + (int)cmd] = "UR_Robot " + cmd + " End timeout";
            }
            return t;
        }

        public static string GetDescription(int alid)
        {
            string desc;
            return Table.TryGetValue(alid, out desc) ? desc : "Undefined alarm " + alid;
        }

        public static IEnumerable<KeyValuePair<int, string>> All { get { return Table; } }
    }
}
