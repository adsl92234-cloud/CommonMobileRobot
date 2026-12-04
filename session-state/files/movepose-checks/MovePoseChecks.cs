extern alias sim;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AML;
using MobileRobot;
using UrSim = sim::MRSimulator.UrSimulator;

internal static class MovePoseChecks
{
    private static readonly MethodInfo ReceiveMethod = typeof(UR_Robot).GetMethod("ToolReceiveHandler", BindingFlags.Instance | BindingFlags.NonPublic);

    private static void Receive(UR_Robot robot, string frame)
    {
        ReceiveMethod.Invoke(robot, new object[] { frame.Split(',') });
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void PumpUntil(Func<bool> done, int milliseconds)
    {
        var timer = Stopwatch.StartNew();
        while (!done())
        {
            if (timer.ElapsedMilliseconds > milliseconds) throw new Exception("Verification timed out");
            Application.DoEvents();
            Thread.Sleep(5);
        }
        Application.DoEvents();
    }

    private static void RemainsWaiting(Task task)
    {
        var timer = Stopwatch.StartNew();
        while (timer.ElapsedMilliseconds < 150)
        {
            Application.DoEvents();
            Check(!task.IsCompleted, "Cycle advanced before MovePose END");
            Thread.Sleep(5);
        }
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            Run();
            return 0;
        }
        catch (Exception ex)
        {
            while (ex != null)
            {
                Console.WriteLine(ex.GetType().FullName + ": " + ex.Message);
                Console.WriteLine(ex.StackTrace);
                ex = ex.InnerException;
            }
            return 1;
        }
    }

    private static void Run()
    {
        string logs = Path.Combine(Environment.CurrentDirectory, "logs");
        using (var robot = new UR_Robot())
        {
            robot.Log.Initial("UR_MovePose_Check", false, true, logs, 300, 30);
            robot.RobotBeforeAction += (action, stage, position, info) => true;
            robot.RobotAfterAction += (action, stage, position, info) => true;
            robot.Connect = true;
            Check(robot.SendCommand(UR_Robot.URCommand.MovePose), "MovePose was not sent");
            Check(robot.Busy && robot.IsCommandPending(UR_Robot.URCommand.MovePose), "MovePose did not set pending/busy");
            Check(!robot.CmdMovePose(), "Duplicate MovePose accepted while busy");
            Receive(robot, "Ack,MovePose,0");
            Check(robot.IsCommandPending(UR_Robot.URCommand.MovePose) && robot.Busy, "ACK completed MovePose");
            Receive(robot, "Evt,20021,Transfer,End,None,0,MR,2,Tool,2");
            Check(robot.IsCommandPending(UR_Robot.URCommand.MovePose) && robot.Busy, "Generic END completed MovePose");
            Receive(robot, "Evt,20004,Get,End,A,B");
            Check(robot.IsCommandPending(UR_Robot.URCommand.MovePose), "Get END completed MovePose");
            Receive(robot, "Evt,20003,MovePose");
            bool ok;
            string reason;
            Check(!robot.IsCommandPending(UR_Robot.URCommand.MovePose) && !robot.Busy, "20003 did not release pending/busy");
            Check(robot.TryGetCommandResult(UR_Robot.URCommand.MovePose, out ok, out reason) && ok && reason == null, "Missing successful MovePose result");
            Check(robot.IsHome == false, "MovePose incorrectly marked Home");
            Check(robot.CurrentAction == "Idle", "MovePose incorrectly became Start");
            Check(robot.CmdMovePose(), "Second MovePose not sent");
            Receive(robot, "Ack,MovePose,1");
            Check(robot.TryGetCommandResult(UR_Robot.URCommand.MovePose, out ok, out reason) && !ok && reason == "UrAckFail", "ACK failure was not propagated");
            robot.Lock = true;
            Check(!robot.CmdMovePose(), "MovePose accepted while locked");
            robot.Lock = false;
            Check(robot.CmdTransfer(UR_Robot.RobotStageType.MR, 1, UR_Robot.RobotStageType.TOOL, 1, ""), "Transfer not sent");
            Receive(robot, "Ack,Transfer,0");
            Receive(robot, "Evt,20020,Transfer,Start,None,0,MR,1,Tool,1");
            Receive(robot, "Evt,20003,MovePose");
            Check(robot.IsCommandPending(UR_Robot.URCommand.Transfer), "MovePose END completed Transfer");
            Receive(robot, "Evt,20021,Home,End,None,0");
            Check(robot.IsCommandPending(UR_Robot.URCommand.Transfer), "Unrelated END completed Transfer");
            Receive(robot, "Evt,20021,Transfer,End,None,0,MR,1,Tool,1");
            Check(!robot.Busy && robot.TryGetCommandResult(UR_Robot.URCommand.Transfer, out ok, out reason) && ok, "Transfer regression");
            robot.Connect = false;
            Check(!robot.CmdMovePose(), "Disconnected MovePose was accepted");
            Console.WriteLine("PASS: MovePose waits for 20003, ignores ACK/other END, rejects busy/lock/disconnect; Transfer behavior preserved");
        }

        using (var host = new Form())
        using (var core = new CoreControl())
        using (var mr = new MRControl())
        using (var log = new AML_LogTab())
        {
            log.Initial(false, true, logs, 300, 30);
            core.Log = log;
            typeof(CoreControl).GetField("Mobile_Robot", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(core, mr);
            host.Controls.Add(core);
            host.Controls.Add(mr);
            host.Controls.Add(log);
            host.Show();
            mr.UR.Log.Initial("Cycle_MovePose_Check", false, true, logs, 300, 30);
            mr.UR.Connect = true;
            mr.UR.TimeOut = 1;
            var prepare = typeof(CoreControl).GetMethod("CycleMovePoseAndWait", BindingFlags.NonPublic | BindingFlags.Instance);
            Func<Task> run = () => Task.Run(() => prepare.Invoke(core, null));
            Task wait = run();
            PumpUntil(() => mr.UR.IsCommandPending(UR_Robot.URCommand.MovePose), 2000);
            Receive(mr.UR, "Ack,MovePose,0");
            Receive(mr.UR, "Evt,20021,Transfer,End,None,0");
            RemainsWaiting(wait);
            Receive(mr.UR, "Evt,20003,MovePose");
            PumpUntil(() => wait.IsCompleted, 2000);
            wait.GetAwaiter().GetResult();

            wait = run();
            PumpUntil(() => mr.UR.IsCommandPending(UR_Robot.URCommand.MovePose), 2000);
            Receive(mr.UR, "Ack,MovePose,0");
            PumpUntil(() => wait.IsCompleted, 2500);
            Check(wait.IsFaulted && wait.Exception.ToString().Contains("UrEndTimeout"), "Cycle did not stop on missing MovePose END");
            typeof(UR_Robot).GetMethod("ClearPending", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(mr.UR, null);

            wait = run();
            PumpUntil(() => mr.UR.IsCommandPending(UR_Robot.URCommand.MovePose), 2000);
            Receive(mr.UR, "Ack,MovePose,1");
            PumpUntil(() => wait.IsCompleted, 2000);
            Check(wait.IsFaulted && wait.Exception.ToString().Contains("UrAckFail"), "Cycle did not stop on failed ACK");

            core.BreakFlag = true;
            wait = run();
            PumpUntil(() => wait.IsCompleted, 2000);
            Check(wait.IsFaulted && wait.Exception.ToString().Contains("OperationCanceledException") && !mr.UR.IsCommandPending(UR_Robot.URCommand.MovePose), "Interrupted Cycle sent MovePose");
            host.Hide();
            Console.WriteLine("PASS: actual Cycle wait blocks until 20003; timeout, ACK failure and interruption stop advancement");
        }

        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            using (var simulator = new UrSim { MotionDelayMs = 100 })
            {
                Check(simulator.Connect("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "Simulator did not connect");
                using (var client = listener.AcceptTcpClient())
                using (var stream = client.GetStream())
                {
                    stream.ReadTimeout = 3000;
                    byte[] command = Encoding.ASCII.GetBytes("~CMD,MOVEPOSE@");
                    stream.Write(command, 0, command.Length);
                    var frames = new StringBuilder();
                    var buffer = new byte[4096];
                    while (!frames.ToString().Contains("~Evt,20003,MovePose@"))
                    {
                        int count = stream.Read(buffer, 0, buffer.Length);
                        Check(count > 0, "Simulator disconnected before END");
                        frames.Append(Encoding.ASCII.GetString(buffer, 0, count));
                    }
                    string result = frames.ToString();
                    Check(result.IndexOf("~Ack,MovePose,0@", StringComparison.Ordinal) >= 0 && result.IndexOf("~Ack,MovePose,0@", StringComparison.Ordinal) < result.IndexOf("~Evt,20003,MovePose@", StringComparison.Ordinal), "Simulator emitted incorrect MovePose sequence: " + result);
                }
            }
        }
        finally
        {
            listener.Stop();
        }
        Console.WriteLine("PASS: simulator supports CMD,MOVEPOSE and ACK -> 20003 END");
    }
}
