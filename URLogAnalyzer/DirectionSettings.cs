using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace URLogAnalyzer
{
    internal enum VehicleDirection
    {
        Forward,
        Backward,
        Right,
        Left,
        Up,
        Down
    }

    internal sealed class DirectionSettings
    {
        private readonly Dictionary<string, VehicleDirection[]> mappings;

        private DirectionSettings(Dictionary<string, VehicleDirection[]> mappings)
        {
            this.mappings = mappings;
        }

        public static DirectionSettings Load()
        {
            return new DirectionSettings(new Dictionary<string, VehicleDirection[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "StDoor", LoadGroup("St", new[] { VehicleDirection.Forward, VehicleDirection.Up, VehicleDirection.Left }) },
                { "ToolDoor", LoadGroup("Tool", new[] { VehicleDirection.Backward, VehicleDirection.Up, VehicleDirection.Left }) }
            });
        }

        private static VehicleDirection[] LoadGroup(string prefix, VehicleDirection[] defaults)
        {
            var values = new VehicleDirection[3];
            for (int i = 0; i < values.Length; i++)
            {
                string key = prefix + "Axis" + Exporter.Axes[i] + "Direction";
                string configured = ConfigurationManager.AppSettings[key];
                if (string.IsNullOrWhiteSpace(configured))
                {
                    values[i] = defaults[i];
                    continue;
                }
                VehicleDirection parsed;
                if (!Enum.TryParse(configured.Trim(), true, out parsed))
                    throw new ConfigurationErrorsException(key + " 設定值無效：" + configured + "。允許 Forward、Backward、Right、Left、Up、Down。");
                values[i] = parsed;
            }
            ValidateGroup(prefix, values);
            return values;
        }

        private static void ValidateGroup(string prefix, VehicleDirection[] values)
        {
            int[] dimensions = values.Select(DirectionDimension).ToArray();
            if (dimensions.Distinct().Count() != 3)
                throw new ConfigurationErrorsException(prefix + " 的 X、Y、Z 必須各自對應前後、左右、上下其中一種，不能重複或缺少。");
        }

        private static int DirectionDimension(VehicleDirection direction)
        {
            if (direction == VehicleDirection.Forward || direction == VehicleDirection.Backward) return 0;
            if (direction == VehicleDirection.Right || direction == VehicleDirection.Left) return 1;
            return 2;
        }

        public VehicleDirection GetDirection(Measurement measurement, int axis)
        {
            string group = measurement.Name.StartsWith("StDoor", StringComparison.OrdinalIgnoreCase) ? "StDoor" : "ToolDoor";
            return mappings[group][axis];
        }

        public string GetAxisDescription(string name, int axis)
        {
            string group = name.StartsWith("StDoor", StringComparison.OrdinalIgnoreCase) ? "StDoor" : "ToolDoor";
            return DirectionText(mappings[group][axis]);
        }

        public VehicleOffset Convert(Measurement measurement)
        {
            var offset = new VehicleOffset();
            for (int axis = 0; axis < 3; axis++)
            {
                double value = measurement.Values[axis];
                switch (GetDirection(measurement, axis))
                {
                    case VehicleDirection.Forward: offset.Forward = value; break;
                    case VehicleDirection.Backward: offset.Forward = -value; break;
                    case VehicleDirection.Right: offset.Right = value; break;
                    case VehicleDirection.Left: offset.Right = -value; break;
                    case VehicleDirection.Up: offset.Up = value; break;
                    case VehicleDirection.Down: offset.Up = -value; break;
                }
            }
            return offset;
        }

        private static string DirectionText(VehicleDirection direction)
        {
            switch (direction)
            {
                case VehicleDirection.Forward: return "車頭";
                case VehicleDirection.Backward: return "車尾";
                case VehicleDirection.Right: return "右";
                case VehicleDirection.Left: return "左";
                case VehicleDirection.Up: return "上";
                default: return "下";
            }
        }
    }

    internal sealed class VehicleOffset
    {
        public double Forward;
        public double Right;
        public double Up;
    }
}
