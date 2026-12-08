using System;
using System.Reflection;
using System.Windows.Forms;
using AML;
using MobileRobot;

internal static class OfflineChecks
{
    private static T Field<T>(object instance, string name)
    {
        return (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
    }

    [STAThread]
    private static int Main()
    {
        using (var robot = new UR_Robot())
        {
            var button = Field<Button>(robot, "btnSend");
            if (robot.Connect || !button.Enabled) throw new Exception("Command entry unavailable while disconnected");
            robot.Connect = true;
            robot.Connect = false;
            if (!button.Enabled) throw new Exception("Command entry disabled after disconnect");
            if (robot.SendCommand(UR_Robot.URCommand.Home)) throw new Exception("Home accepted while disconnected");
            using (var form = new TS_UR(robot))
            {
                var command = Field<ComboBox>(form, "URCommand");
                var send = Field<Button>(form, "SendURCommand");
                foreach (string name in new[] { "Cmd_StartMainProgram", "Cmd_StopMainProgram", "Cmd_MovePose" })
                {
                    command.SelectedItem = name;
                    if (!send.Enabled) throw new Exception(name + " unavailable");
                }
            }
        }
        Console.WriteLine("PASS: offline command entry, dashboard options, MovePose and Home connection guard");
        return 0;
    }
}
