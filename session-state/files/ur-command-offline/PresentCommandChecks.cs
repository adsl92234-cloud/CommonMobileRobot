using System;
using System.Reflection;
using System.Windows.Forms;
using AML;
using MobileRobot;

internal static class PresentCommandChecks
{
    private static T Field<T>(object instance, string name)
    {
        return (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
    }

    [STAThread]
    private static int Main()
    {
        using (var robot = new UR_Robot())
        using (var form = new TS_UR(robot))
        {
            robot.Connect = true;
            var command = Field<ComboBox>(form, "URCommand");
            var send = Field<Button>(form, "SendURCommand");
            var panel = Field<Panel>(form, "panGeneral");
            command.SelectedItem = "Qry_BufferStatus";
            if (!send.Enabled || panel.Enabled) throw new Exception("PRESENT selection invalid");
            typeof(TS_UR).GetMethod("SendURCommand_Click", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { null, EventArgs.Empty });
            string sent = Field<BlockQueue<string>>(robot, "SendCmdQueue").DeQueue(100);
            if (sent != "Qry,PRESENT") throw new Exception("Unexpected command: " + sent);
            Console.WriteLine("PASS: Qry_BufferStatus requires no parameters and queues Qry,PRESENT");
        }
        return 0;
    }
}
