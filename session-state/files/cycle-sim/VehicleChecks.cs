extern alias sim;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Map = sim::MRSimulator.OccupancyMap;
using Vehicle = sim::MRSimulator.VdaVehicleClient;
using Pose = sim::MRSimulator.Pose2D;
using Order = sim::MobileRobot.VdaOrderMessage;
using Node = sim::MobileRobot.VdaNode;
using Position = sim::MobileRobot.VdaNodePosition;
using Action = sim::MobileRobot.VdaAction;
using State = sim::MobileRobot.VdaActionState;
using Instant = sim::MobileRobot.VdaInstantActionsMessage;
using Factory = sim::MobileRobot.VdaActionFactory;

internal static class VehicleChecks
{
    private static void Main()
    {
        var map = new Map();
        map.Load("GT MAP Cycle 1125.txt", 30);
        var vehicle = new Vehicle(map, new Random(2)) { DockDelayMs = 300 };
        vehicle.Robot.ExecNoise = vehicle.Robot.OdomDistErr = vehicle.Robot.OdomAngleErr = 0;
        vehicle.ResetPose(new Pose(0, 0, 0));
        var type = typeof(Vehicle);
        var order = type.GetMethod("HandleOrder", BindingFlags.NonPublic | BindingFlags.Instance);
        var step = type.GetMethod("StepControl", BindingFlags.NonPublic | BindingFlags.Instance);
        var instant = type.GetMethod("HandleInstant", BindingFlags.NonPublic | BindingFlags.Instance);
        var states = (List<State>)type.GetField("_actionStates", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(vehicle);
        var nodes = (List<Node>)type.GetField("_nodes", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(vehicle);
        var a = Factory.TranslateKeepingYaw(1, 0, "absolute", 0, map.MapId);
        var b = Factory.TranslateKeepingYaw(2, 0, "absolute", 0, map.MapId);
        var n1 = new Node { nodeId = "one", sequenceId = 0, released = true, nodePosition = new Position { x = 0, y = 0, theta = 0 }, actions = new List<Action> { a, b } };
        var n2 = new Node { nodeId = "two", sequenceId = 2, released = true, nodePosition = new Position { x = 3, y = 0, theta = 0 } };
        order.Invoke(vehicle, new object[] { new Order { orderId = "sequence", nodes = new List<Node> { n1, n2 } } });
        bool first = false, second = false;
        for (int i = 0; i < 3000 && nodes.Count > 0; i++)
        {
            step.Invoke(vehicle, new object[] { 0.05 });
            if (!first && states[0].actionStatus == "FINISHED")
            {
                if (Math.Abs(vehicle.Robot.OdomPose.X - 1) > 0.04 || states[1].actionStatus != "RUNNING") throw new Exception("First action position/order");
                first = true;
            }
            if (!second && states[1].actionStatus == "FINISHED")
            {
                if (Math.Abs(vehicle.Robot.OdomPose.X - 2) > 0.04 || nodes.Count != 1) throw new Exception("Second action position/order");
                second = true;
            }
        }
        if (!first || !second || nodes.Count != 0 || Math.Abs(vehicle.Robot.OdomPose.X - 3) > 0.04) throw new Exception("Intermediate node actions failed");
        Console.WriteLine("PASS sequential actions and intermediate node");
        vehicle.ResetPose(new Pose(0, 0, 0));
        var bad = Factory.TranslateKeepingYaw(1, 0, "absolute", 0, "wrong-map");
        n1.actions = new List<Action> { bad };
        order.Invoke(vehicle, new object[] { new Order { orderId = "bad", nodes = new List<Node> { n1, n2 } } });
        for (int i = 0; i < 200; i++) step.Invoke(vehicle, new object[] { 0.05 });
        if (states[0].actionStatus != "FAILED" || Math.Abs(vehicle.Robot.OdomPose.X) > 0.01 || nodes.Count != 1) throw new Exception("Invalid action did not stop movement");
        Console.WriteLine("PASS invalid map fails and blocks subsequent node");
        vehicle.ResetPose(new Pose(0, 0, 0));
        n1.actions = new List<Action> { Factory.DockById("dock_3") };
        order.Invoke(vehicle, new object[] { new Order { orderId = "cancel", nodes = new List<Node> { n1 } } });
        step.Invoke(vehicle, new object[] { 0.05 });
        instant.Invoke(vehicle, new object[] { new Instant { actions = new List<Action> { Factory.CancelOrder() } } });
        Thread.Sleep(500);
        bool charging = (bool)type.GetField("_charging", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(vehicle);
        if (charging) throw new Exception("Cancelled dock started charging");
        Console.WriteLine("PASS cancelled dock cannot start charging");
        vehicle.Dispose();
    }
}
