using System;
using System.IO;
using System.Reflection;
using MobileRobot;

internal static class HomeEndChecks
{
    [STAThread]
    private static int Main()
    {
        try
        {
            using (var robot = new UR_Robot())
            {
                robot.Log.Initial("Home_End_Check", false, true, Path.Combine(Environment.CurrentDirectory, "logs"), 300, 30);
                robot.Connect = true;
                var method = typeof(UR_Robot).GetMethod("ToolReceiveHandler", BindingFlags.NonPublic | BindingFlags.Instance);
                Action<string> receive = frame => method.Invoke(robot, new object[] { frame.Split(',') });
                if (!robot.CmdHome()) throw new Exception("Home not sent");
                foreach (string frame in new[] { "Ack,Home,0", "Evt,20021,Home,End", "Evt,20021,Transfer,End", "Evt,20003,MovePose" })
                {
                    receive(frame);
                    if (!robot.IsCommandPending(UR_Robot.URCommand.Home) || !robot.Busy || robot.IsHome != false)
                        throw new Exception("Home incorrectly completed on " + frame);
                }
                receive("Evt,20001,Home");
                bool ok;
                string reason;
                if (robot.IsCommandPending(UR_Robot.URCommand.Home) || robot.Busy || robot.IsHome != true || !robot.TryGetCommandResult(UR_Robot.URCommand.Home, out ok, out reason) || !ok)
                    throw new Exception("20001 failed to complete Home");
                Console.WriteLine("PASS: ACK, 20021 and 20003 do not complete Home; only 20001 completes Home and updates IsHome/Busy/result.");
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.GetType().FullName + ": " + ex.Message);
            return 1;
        }
    }
}
