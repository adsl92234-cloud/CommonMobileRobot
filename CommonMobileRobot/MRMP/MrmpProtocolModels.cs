using System.Collections.Generic;
using Newtonsoft.Json;

namespace MobileRobot
{
    /// <summary>
    /// MRMP protocol DTOs. These types contain only the JSON contract and
    /// can be reused by a host, simulator, or robot client.
    /// </summary>
    #region Mission by Plan

    /// <summary>
    /// One item in a MissionByPlan command.
    /// </summary>
    public class MissionPlanItem
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("parameters", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, object> Parameters { get; set; }
    }

    /// <summary>
    /// MRMP mission command payload.
    /// Topic: mrmp/{robot_id}/remote_command/mission
    /// </summary>
    public class MissionByPlanCommand
    {
        [JsonProperty("command_type")]
        public string CommandType { get; set; } = "MissionByPlan";

        [JsonProperty("mission_id")]
        public string MissionId { get; set; }

        [JsonProperty("mission_plan")]
        public List<MissionPlanItem> MissionPlan { get; set; } = new List<MissionPlanItem>();
    }

    #endregion

    #region Reports

    /// <summary>
    /// MRMP mission status report.
    /// Topic: mrmp/{robot_id}/report/mission/status
    /// </summary>
    public class MissionStatusReport
    {
        [JsonProperty("mission_id")]
        public string MissionId { get; set; }

        [JsonProperty("mission_status_code")]
        public int MissionStatusCode { get; set; }

        [JsonProperty("mission_status_message")]
        public string MissionStatusMessage { get; set; }

        [JsonProperty("start_point")]
        public string StartPoint { get; set; }

        [JsonProperty("current_target")]
        public string CurrentTarget { get; set; }

        [JsonProperty("remaining_time")]
        public double? RemainingTime { get; set; }
    }

    /// <summary>
    /// MRMP robot location report.
    /// Topic: mrmp/{robot_id}/report/robot/loc
    /// </summary>
    public class RobotLocationReport
    {
        [JsonProperty("robot_pos_x")]
        public double RobotPosX { get; set; }

        [JsonProperty("robot_pos_y")]
        public double RobotPosY { get; set; }

        [JsonProperty("robot_theta")]
        public double RobotTheta { get; set; }

        [JsonProperty("map_id")]
        public string MapId { get; set; }

        [JsonProperty("current_point")]
        public string CurrentPoint { get; set; }
    }

    #endregion
}
