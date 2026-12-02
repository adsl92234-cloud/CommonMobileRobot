extern alias sim;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using AML;
using MobileRobot;
using UrSim = sim::MRSimulator.UrSimulator;

internal static class TransferEventChecks
{
    [STAThread]
    private static void Main()
    {
        var robot = new UR_Robot();
        robot.Log.Initial("UR_Test", false, true, Path.Combine(Environment.CurrentDirectory, "transfer-event-logs"), 300, 30);
        robot.Connect = true;
        if (!robot.CmdTransfer(UR_Robot.RobotStageType.MR, 1, UR_Robot.RobotStageType.TOOL, 1, "")) throw new Exception("Transfer not sent");
        var handle = typeof(UR_Robot).GetMethod("ToolReceiveHandler", BindingFlags.NonPublic | BindingFlags.Instance);
        Action<string> receive = frame => handle.Invoke(robot, new object[] { frame.Split(',') });
        receive("Ack,Transfer,0");
        receive("Evt,20020,Transfer,Start,None,0,MR,1,Tool,1");
        receive("Evt,20007,Transfer,MR,1,Tool,1");
        if (!robot.IsCommandPending(UR_Robot.URCommand.Transfer) || !robot.Busy) throw new Exception("20007 incorrectly completed transfer");
        receive("Evt,20021,Home,End,None,0");
        if (!robot.IsCommandPending(UR_Robot.URCommand.Transfer) || !robot.Busy) throw new Exception("Unrelated 20021 completed transfer");
        receive("Evt,20021,Transfer,End,None,0,MR,1,Tool,1");
        if (robot.IsCommandPending(UR_Robot.URCommand.Transfer) || robot.Busy || !robot.TryGetCommandResult(UR_Robot.URCommand.Transfer, out bool ok, out string reason) || !ok) throw new Exception("20021 failed to complete transfer");
        Console.WriteLine("PASS: 20007 and unrelated 20021 do not finish Transfer; Transfer 20021 finishes it");

        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        using (var simulator = new UrSim { MotionDelayMs = 20 })
        {
            if (!simulator.Connect("127.0.0.1", port)) throw new Exception("Simulator connect failed");
            using (var client = listener.AcceptTcpClient())
            using (var stream = client.GetStream())
            {
                stream.ReadTimeout = 5000;
                var command = Encoding.ASCII.GetBytes("~Cmd,Transfer,MR,1,Tool,1@");
                stream.Write(command, 0, command.Length);
                var buffer = new byte[4096];
                var result = new StringBuilder();
                while (!result.ToString().Contains("~Evt,20021,Transfer,End,None,0,MR,1,Tool,1@"))
                {
                    int count = stream.Read(buffer, 0, buffer.Length);
                    if (count == 0) throw new Exception("Simulator disconnected");
                    result.Append(Encoding.ASCII.GetString(buffer, 0, count));
                }
                string frames = result.ToString();
                if (!frames.Contains("~Ack,Transfer,0@") || !frames.Contains("~Evt,20020,Transfer,Start,None,0,MR,1,Tool,1@") || frames.Contains("20007")) throw new Exception("Incorrect simulator frames: " + frames);
                Console.WriteLine("PASS: simulator emits real 20020 and 20021 frames");
            }
        }
        listener.Stop();
        robot.Dispose();
    }
}
