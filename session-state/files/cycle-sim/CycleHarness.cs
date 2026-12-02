extern alias sim;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AML;
using AGVMap;
using MobileRobot;
using Vehicle = sim::MRSimulator.VdaVehicleClient;
using Map = sim::MRSimulator.OccupancyMap;
using UrSim = sim::MRSimulator.UrSimulator;
using Pose = sim::MRSimulator.Pose2D;

internal static class CycleHarness
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        var host = new Form();
        var core = new CoreControl();
        var mapControl = new AGVMapControl();
        var robot = new MRControl();
        var log = new AML_LogTab();
        host.Controls.Add(core);
        host.Controls.Add(mapControl);
        host.Controls.Add(robot);
        host.Controls.Add(log);
        host.Shown += async (sender, args) =>
        {
            Vehicle vehicle = null;
            UrSim ur = null;
            try
            {
                var settings = new XmlDocument();
                settings.Load("Setting.xml");
                Func<string, string> read = path => ((XmlElement)settings.SelectSingleNode(path)).GetAttribute("value");
                MySQL.Initial(read("Setting/Form1/DB_IP"), read("Setting/Form1/DB_User"), read("Setting/Form1/DB_Password"), read("Setting/Form1/DB_Name"));
                MrmpDb.EnsureTables();
                foreach (var id in new[] { "LWDA77", "LOHBM1", "dock_3" })
                    MrmpDb.UpsertStation(new MrStation { StationId = id, Name = id, MapName = id, Type = id == "dock_3" ? MrStationType.ChargeStation : MrStationType.WorkStation, UrStage = "TOOL", E84Enable = true, Enable = true });
                log.Initial(false, true, read("Setting/Form1/Logfolder"), 300, 30);
                log.Add(robot.Log);
                log.Add(mapControl.Log);
                log.Add(robot.UR.Log);
                core.Initial(log, mapControl, robot);
                if (!mapControl.IsMapLoaded) throw new Exception("Map not loaded");
                var map = new Map();
                map.Load("GT MAP Cycle 1125.txt", 30);
                var random = new Random(11);
                var gateway = map.Data.PointDict["1"];
                map.MapToWorld(gateway.X, gateway.Y, out double x, out double y);
                double battery = Environment.GetEnvironmentVariable("SIM_LOW") == "1" ? 29 : 30;
                bool dockFail = Environment.GetEnvironmentVariable("SIM_DOCK_FAIL") == "1";
                vehicle = new Vehicle(map, random) { DockDelayMs = 100, BatteryPercent = battery, DockFailRate = dockFail ? 1 : 0 };
                vehicle.Robot.MaxVx = vehicle.Robot.MaxVy = 1.2;
                vehicle.Robot.MaxAccel = 1.0;
                vehicle.OnLog += message => Console.WriteLine("VEHICLE " + message);
                vehicle.ResetPose(new Pose(x, y, 0));
                if (!await vehicle.ConnectAsync("127.0.0.1", 28883)) throw new Exception("Vehicle MQTT connect failed");
                vehicle.Start();
                int transfers = 0;
                string positionError = null;
                ur = new UrSim { MotionDelayMs = 100 };
                ur.Log += message =>
                {
                    Console.WriteLine("UR " + message);
                    if (!message.StartsWith("UR <- Cmd,Transfer,")) return;
                    int index = System.Threading.Interlocked.Increment(ref transfers);
                    if (index > 12) return;
                    var station = map.Data.PointDict[index <= 6 ? "LWDA77" : "LOHBM1"];
                    map.MapToWorld(station.X, station.Y, out double sx, out double sy);
                    var pose = vehicle.Robot.OdomPose;
                    double error = Math.Sqrt((pose.X - sx) * (pose.X - sx) + (pose.Y - sy) * (pose.Y - sy));
                    if (error > 0.1) positionError = $"Transfer {index} station position error {error:F3}m";
                    Console.WriteLine($"POSITION transfer={index} error={error:F3}m");
                };
                if (!ur.Connect("127.0.0.1", 33001)) throw new Exception("UR connect failed");
                var deadline = DateTime.UtcNow.AddSeconds(25);
                while ((robot.CheckReadyForDispatch() != null || !robot.UR.IsReady) && DateTime.UtcNow < deadline) await Task.Delay(100);
                if (robot.CheckReadyForDispatch() != null || !robot.UR.IsReady) throw new Exception($"Devices not ready: {robot.CheckReadyForDispatch()} UR state={robot.UR.ControlState} busy={robot.UR.Busy} remotePending={robot.UR.IsCommandPending(UR_Robot.URCommand.Remote)}");
                Console.WriteLine("START CYCLE");
                if (!core.TriggerCycleRun()) throw new Exception("Unable to start cycle");
                deadline = DateTime.UtcNow.AddMinutes(5);
                bool sawCharge = false, sawUndock = false;
                DateTime chargeStart = DateTime.MinValue;
                while (DateTime.UtcNow < deadline && core.BG_CycleRun.IsBusy)
                {
                    if (robot.IsCharging && !sawCharge) { sawCharge = true; chargeStart = DateTime.UtcNow; }
                    if (sawCharge && !robot.IsCharging && !robot.IsDocked && core.CycleTime >= 1) { sawUndock = true; break; }
                    await Task.Delay(100);
                }
                if (transfers < 12 || positionError != null) throw new Exception(positionError ?? $"Only {transfers} transfers");
                if (dockFail)
                {
                    if (core.BG_CycleRun.IsBusy || core.CycleTime != 0 || sawCharge || robot.DockState != VdaDockState.Failed)
                        throw new Exception("Dock failure was not handled correctly");
                    Console.WriteLine("PASS: dock failure stopped cycle without charging");
                    Environment.ExitCode = 0;
                    return;
                }
                if (core.CycleTime < 1 || !sawCharge || !sawUndock) throw new Exception($"Cycle incomplete: cycles={core.CycleTime} chargingSeen={sawCharge} undockSeen={sawUndock} busy={core.BG_CycleRun.IsBusy}");
                double chargeElapsed = (DateTime.UtcNow - chargeStart).TotalSeconds;
                if (chargeElapsed < (battery < 30 ? 1.5 : 9.5)) throw new Exception($"Charge duration too short: {chargeElapsed:F1}s");
                Console.WriteLine($"CHARGE battery={battery} duration={chargeElapsed:F1}s");
                core.Interrupt();
                deadline = DateTime.UtcNow.AddSeconds(20);
                while (core.BG_CycleRun.IsBusy && DateTime.UtcNow < deadline) await Task.Delay(100);
                if (core.BG_CycleRun.IsBusy) throw new Exception("Cycle did not stop");
                Console.WriteLine("PASS: full cycle, charging and next-cycle undock");
                Environment.ExitCode = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL: " + ex);
                Environment.ExitCode = 1;
            }
            finally
            {
                core.Interrupt();
                core.CloseSeq();
                ur?.Dispose();
                vehicle?.Dispose();
                host.Close();
            }
        };
        Application.Run(host);
    }
}
