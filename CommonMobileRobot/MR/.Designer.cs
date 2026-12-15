namespace MobileRobot
{
    partial class MRControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.gbRobotInfo = new System.Windows.Forms.GroupBox();
            this.lblMrNumberTitle = new System.Windows.Forms.Label();
            this.lblMrNumberVal = new System.Windows.Forms.Label();
            this.lblFirmwareTitle = new System.Windows.Forms.Label();
            this.lblFirmwareVal = new System.Windows.Forms.Label();
            this.lblErrorCodeTitle = new System.Windows.Forms.Label();
            this.lblErrorCodeVal = new System.Windows.Forms.Label();
            this.gbRobotControl = new System.Windows.Forms.GroupBox();
            this.BT_InstantTest = new System.Windows.Forms.Button();
            this.BT_OrderTest = new System.Windows.Forms.Button();
            this.mrBuffer1 = new MobileRobot.MR_Buffer();
            this.gbMotorStatus = new System.Windows.Forms.GroupBox();
            this.e84Panel1 = new MobileRobot.E84Panel();
            this.lblTemperatureTitle = new System.Windows.Forms.Label();
            this.lblTemperatureVal = new System.Windows.Forms.Label();
            this.lblBatteryTitle = new System.Windows.Forms.Label();
            this.lblBatteryVal = new System.Windows.Forms.Label();
            this.lblChargingTitle = new System.Windows.Forms.Label();
            this.lblChargingVal = new System.Windows.Forms.Label();
            this.gbSensorStatus = new System.Windows.Forms.GroupBox();
            this.urRobot1 = new MobileRobot.UR_Robot();
            this.gbMqttAndMission = new System.Windows.Forms.GroupBox();
            this.lblOperation = new System.Windows.Forms.Label();
            this.lblTopicStatusTitle = new System.Windows.Forms.Label();
            this.lblTopicStatusVal = new System.Windows.Forms.Label();
            this.lblMissionIdTitle = new System.Windows.Forms.Label();
            this.lblMissionIdVal = new System.Windows.Forms.Label();
            this.lblMissionStatusTitle = new System.Windows.Forms.Label();
            this.lblMissionStatusVal = new System.Windows.Forms.Label();
            this.lblStartPointTitle = new System.Windows.Forms.Label();
            this.lblStartPointVal = new System.Windows.Forms.Label();
            this.lblCurrentTargetTitle = new System.Windows.Forms.Label();
            this.lblCurrentTargetVal = new System.Windows.Forms.Label();
            this.PelMqttOperation = new System.Windows.Forms.Panel();
            this.BT_MqttDisconnect = new System.Windows.Forms.Button();
            this.BT_MqttReconnect = new System.Windows.Forms.Button();
            this.gbLocation = new System.Windows.Forms.GroupBox();
            this.lblPosXTitle = new System.Windows.Forms.Label();
            this.lblPosXVal = new System.Windows.Forms.Label();
            this.lblPosYTitle = new System.Windows.Forms.Label();
            this.lblPosYVal = new System.Windows.Forms.Label();
            this.lblThetaTitle = new System.Windows.Forms.Label();
            this.lblThetaVal = new System.Windows.Forms.Label();
            this.lblMapIdTitle = new System.Windows.Forms.Label();
            this.lblMapIdVal = new System.Windows.Forms.Label();
            this.lblCurrentPointTitle = new System.Windows.Forms.Label();
            this.lblCurrentPointVal = new System.Windows.Forms.Label();
            this.gbRobotInfo.SuspendLayout();
            this.gbRobotControl.SuspendLayout();
            this.gbMotorStatus.SuspendLayout();
            this.gbSensorStatus.SuspendLayout();
            this.gbMqttAndMission.SuspendLayout();
            this.PelMqttOperation.SuspendLayout();
            this.gbLocation.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbRobotInfo (合併 MR Information + MR Status，僅保留 MR Number/Firmware/Error Code/Temperature/Battery/Charging)
            // 
            this.gbRobotInfo.Controls.Add(this.lblMrNumberTitle);
            this.gbRobotInfo.Controls.Add(this.lblMrNumberVal);
            this.gbRobotInfo.Controls.Add(this.lblFirmwareTitle);
            this.gbRobotInfo.Controls.Add(this.lblFirmwareVal);
            this.gbRobotInfo.Controls.Add(this.lblErrorCodeTitle);
            this.gbRobotInfo.Controls.Add(this.lblErrorCodeVal);
            this.gbRobotInfo.Controls.Add(this.lblTemperatureTitle);
            this.gbRobotInfo.Controls.Add(this.lblTemperatureVal);
            this.gbRobotInfo.Controls.Add(this.lblBatteryTitle);
            this.gbRobotInfo.Controls.Add(this.lblBatteryVal);
            this.gbRobotInfo.Controls.Add(this.lblChargingTitle);
            this.gbRobotInfo.Controls.Add(this.lblChargingVal);
            this.gbRobotInfo.Location = new System.Drawing.Point(30, 20);
            this.gbRobotInfo.Name = "gbRobotInfo";
            this.gbRobotInfo.Size = new System.Drawing.Size(520, 380);
            this.gbRobotInfo.TabIndex = 0;
            this.gbRobotInfo.TabStop = false;
            this.gbRobotInfo.Text = "MR Status";
            // 
            // lblMrNumberTitle
            // 
            this.lblMrNumberTitle.Location = new System.Drawing.Point(30, 45);
            this.lblMrNumberTitle.Name = "lblMrNumberTitle";
            this.lblMrNumberTitle.Size = new System.Drawing.Size(150, 30);
            this.lblMrNumberTitle.TabIndex = 2;
            this.lblMrNumberTitle.Text = "MR Number :";
            // 
            // lblMrNumberVal
            // 
            this.lblMrNumberVal.Location = new System.Drawing.Point(200, 45);
            this.lblMrNumberVal.Name = "lblMrNumberVal";
            this.lblMrNumberVal.Size = new System.Drawing.Size(300, 30);
            this.lblMrNumberVal.TabIndex = 3;
            this.lblMrNumberVal.Text = "AMR-2000";
            // 
            // lblFirmwareTitle
            // 
            this.lblFirmwareTitle.Location = new System.Drawing.Point(30, 105);
            this.lblFirmwareTitle.Name = "lblFirmwareTitle";
            this.lblFirmwareTitle.Size = new System.Drawing.Size(150, 30);
            this.lblFirmwareTitle.TabIndex = 4;
            this.lblFirmwareTitle.Text = "Firmware :";
            // 
            // lblFirmwareVal
            // 
            this.lblFirmwareVal.Location = new System.Drawing.Point(200, 105);
            this.lblFirmwareVal.Name = "lblFirmwareVal";
            this.lblFirmwareVal.Size = new System.Drawing.Size(300, 30);
            this.lblFirmwareVal.TabIndex = 5;
            this.lblFirmwareVal.Text = "v3.2.1";
            // 
            // lblErrorCodeTitle
            // 
            this.lblErrorCodeTitle.Location = new System.Drawing.Point(30, 165);
            this.lblErrorCodeTitle.Name = "lblErrorCodeTitle";
            this.lblErrorCodeTitle.Size = new System.Drawing.Size(150, 30);
            this.lblErrorCodeTitle.TabIndex = 8;
            this.lblErrorCodeTitle.Text = "Error Code :";
            // 
            // lblErrorCodeVal
            // 
            this.lblErrorCodeVal.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblErrorCodeVal.Location = new System.Drawing.Point(200, 165);
            this.lblErrorCodeVal.Name = "lblErrorCodeVal";
            this.lblErrorCodeVal.Size = new System.Drawing.Size(300, 30);
            this.lblErrorCodeVal.TabIndex = 9;
            this.lblErrorCodeVal.Text = "None";
            // 
            // lblTemperatureTitle
            // 
            this.lblTemperatureTitle.Location = new System.Drawing.Point(30, 225);
            this.lblTemperatureTitle.Name = "lblTemperatureTitle";
            this.lblTemperatureTitle.Size = new System.Drawing.Size(150, 30);
            this.lblTemperatureTitle.TabIndex = 10;
            this.lblTemperatureTitle.Text = "Temperature :";
            // 
            // lblTemperatureVal
            // 
            this.lblTemperatureVal.Location = new System.Drawing.Point(200, 225);
            this.lblTemperatureVal.Name = "lblTemperatureVal";
            this.lblTemperatureVal.Size = new System.Drawing.Size(300, 30);
            this.lblTemperatureVal.TabIndex = 11;
            this.lblTemperatureVal.Text = "35.2 °C";
            // 
            // lblBatteryTitle
            // 
            this.lblBatteryTitle.Location = new System.Drawing.Point(30, 285);
            this.lblBatteryTitle.Name = "lblBatteryTitle";
            this.lblBatteryTitle.Size = new System.Drawing.Size(150, 30);
            this.lblBatteryTitle.TabIndex = 12;
            this.lblBatteryTitle.Text = "Battery :";
            // 
            // lblBatteryVal
            // 
            this.lblBatteryVal.Location = new System.Drawing.Point(200, 285);
            this.lblBatteryVal.Name = "lblBatteryVal";
            this.lblBatteryVal.Size = new System.Drawing.Size(300, 30);
            this.lblBatteryVal.TabIndex = 13;
            this.lblBatteryVal.Text = "- %";
            // 
            // lblChargingTitle
            // 
            this.lblChargingTitle.Location = new System.Drawing.Point(30, 345);
            this.lblChargingTitle.Name = "lblChargingTitle";
            this.lblChargingTitle.Size = new System.Drawing.Size(150, 30);
            this.lblChargingTitle.TabIndex = 14;
            this.lblChargingTitle.Text = "Charging :";
            // 
            // lblChargingVal
            // 
            this.lblChargingVal.Location = new System.Drawing.Point(200, 345);
            this.lblChargingVal.Name = "lblChargingVal";
            this.lblChargingVal.Size = new System.Drawing.Size(300, 30);
            this.lblChargingVal.TabIndex = 15;
            this.lblChargingVal.Text = "-";
            // 
            // gbRobotControl
            // 
            this.gbRobotControl.Controls.Add(this.mrBuffer1);
            this.gbRobotControl.Location = new System.Drawing.Point(580, 20);
            this.gbRobotControl.Name = "gbRobotControl";
            this.gbRobotControl.Size = new System.Drawing.Size(520, 380);
            this.gbRobotControl.TabIndex = 1;
            this.gbRobotControl.TabStop = false;
            this.gbRobotControl.Text = "MR Buffer";
            // 
            // BT_InstantTest
            // 
            this.BT_InstantTest.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.BT_InstantTest.Location = new System.Drawing.Point(145, 3);
            this.BT_InstantTest.Name = "BT_InstantTest";
            this.BT_InstantTest.Size = new System.Drawing.Size(115, 30);
            this.BT_InstantTest.TabIndex = 15;
            this.BT_InstantTest.Text = "InstantTest";
            this.BT_InstantTest.UseVisualStyleBackColor = true;
            this.BT_InstantTest.Click += new System.EventHandler(this.BT_InstantTest_Click);
            // 
            // BT_OrderTest
            // 
            this.BT_OrderTest.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.BT_OrderTest.Location = new System.Drawing.Point(275, 3);
            this.BT_OrderTest.Name = "BT_OrderTest";
            this.BT_OrderTest.Size = new System.Drawing.Size(115, 30);
            this.BT_OrderTest.TabIndex = 14;
            this.BT_OrderTest.Text = "OrderTest";
            this.BT_OrderTest.UseVisualStyleBackColor = true;
            this.BT_OrderTest.Click += new System.EventHandler(this.BT_OrderTest_Click);
            // 
            // mrBuffer1
            // 
            this.mrBuffer1.Controls.Add(this.BT_InstantTest);
            this.mrBuffer1.Controls.Add(this.BT_OrderTest);
            this.mrBuffer1.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.mrBuffer1.Location = new System.Drawing.Point(6, 23);
            this.mrBuffer1.Name = "mrBuffer1";
            this.mrBuffer1.Size = new System.Drawing.Size(492, 347);
            this.mrBuffer1.TabIndex = 17;
            // 
            // gbMotorStatus (左下角：E84 Monitor，單一 E84 整合面板入口)
            // 
            this.gbMotorStatus.Controls.Add(this.e84Panel1);
            this.gbMotorStatus.Location = new System.Drawing.Point(30, 420);
            this.gbMotorStatus.Name = "gbMotorStatus";
            this.gbMotorStatus.Size = new System.Drawing.Size(520, 390);
            this.gbMotorStatus.TabIndex = 2;
            this.gbMotorStatus.TabStop = false;
            this.gbMotorStatus.Text = "E84 Monitor";
            // 
            // e84Panel1
            // 
            this.e84Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.e84Panel1.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.e84Panel1.Location = new System.Drawing.Point(3, 23);
            this.e84Panel1.Name = "e84Panel1";
            this.e84Panel1.Size = new System.Drawing.Size(514, 362);
            this.e84Panel1.TabIndex = 0;
            // 
            // gbSensorStatus
            // 
            this.gbSensorStatus.Controls.Add(this.urRobot1);
            this.gbSensorStatus.Location = new System.Drawing.Point(580, 420);
            this.gbSensorStatus.Name = "gbSensorStatus";
            this.gbSensorStatus.Size = new System.Drawing.Size(520, 390);
            this.gbSensorStatus.TabIndex = 3;
            this.gbSensorStatus.TabStop = false;
            this.gbSensorStatus.Text = "UR Robot";
            // 
            // urRobot1
            // 
            this.urRobot1.Busy = false;
            this.urRobot1.Connect = false;
            this.urRobot1.ControlState = MobileRobot.UR_Robot.ToolControlState.Offline;
            this.urRobot1.CurrentAction = "Idle";
            this.urRobot1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urRobot1.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.urRobot1.Location = new System.Drawing.Point(3, 25);
            this.urRobot1.Lock = false;
            this.urRobot1.Name = "urRobot1";
            this.urRobot1.Size = new System.Drawing.Size(514, 362);
            this.urRobot1.TabIndex = 0;
            // 
            // gbMqttAndMission
            // 
            this.gbMqttAndMission.Controls.Add(this.lblOperation);
            this.gbMqttAndMission.Controls.Add(this.lblTopicStatusTitle);
            this.gbMqttAndMission.Controls.Add(this.lblTopicStatusVal);
            this.gbMqttAndMission.Controls.Add(this.lblMissionIdTitle);
            this.gbMqttAndMission.Controls.Add(this.lblMissionIdVal);
            this.gbMqttAndMission.Controls.Add(this.lblMissionStatusTitle);
            this.gbMqttAndMission.Controls.Add(this.lblMissionStatusVal);
            this.gbMqttAndMission.Controls.Add(this.lblStartPointTitle);
            this.gbMqttAndMission.Controls.Add(this.lblStartPointVal);
            this.gbMqttAndMission.Controls.Add(this.lblCurrentTargetTitle);
            this.gbMqttAndMission.Controls.Add(this.lblCurrentTargetVal);
            this.gbMqttAndMission.Controls.Add(this.PelMqttOperation);
            this.gbMqttAndMission.Location = new System.Drawing.Point(1130, 20);
            this.gbMqttAndMission.Name = "gbMqttAndMission";
            this.gbMqttAndMission.Size = new System.Drawing.Size(560, 380);
            this.gbMqttAndMission.TabIndex = 4;
            this.gbMqttAndMission.TabStop = false;
            this.gbMqttAndMission.Text = "MQTT & Mission Status (3.5.4)";
            // 
            // lblOperation
            // 
            this.lblOperation.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblOperation.Location = new System.Drawing.Point(25, 322);
            this.lblOperation.Name = "lblOperation";
            this.lblOperation.Size = new System.Drawing.Size(160, 30);
            this.lblOperation.TabIndex = 10;
            this.lblOperation.Text = "Operation";
            // 
            // lblTopicStatusTitle
            // 
            this.lblTopicStatusTitle.Location = new System.Drawing.Point(25, 45);
            this.lblTopicStatusTitle.Name = "lblTopicStatusTitle";
            this.lblTopicStatusTitle.Size = new System.Drawing.Size(160, 30);
            this.lblTopicStatusTitle.TabIndex = 0;
            this.lblTopicStatusTitle.Text = "Topic Status :";
            // 
            // lblTopicStatusVal
            // 
            this.lblTopicStatusVal.Location = new System.Drawing.Point(200, 45);
            this.lblTopicStatusVal.Name = "lblTopicStatusVal";
            this.lblTopicStatusVal.Size = new System.Drawing.Size(340, 30);
            this.lblTopicStatusVal.TabIndex = 1;
            this.lblTopicStatusVal.Text = "Disconnected / Idle";
            // 
            // lblMissionIdTitle
            // 
            this.lblMissionIdTitle.Location = new System.Drawing.Point(25, 100);
            this.lblMissionIdTitle.Name = "lblMissionIdTitle";
            this.lblMissionIdTitle.Size = new System.Drawing.Size(160, 30);
            this.lblMissionIdTitle.TabIndex = 2;
            this.lblMissionIdTitle.Text = "Mission ID :";
            // 
            // lblMissionIdVal
            // 
            this.lblMissionIdVal.Location = new System.Drawing.Point(200, 100);
            this.lblMissionIdVal.Name = "lblMissionIdVal";
            this.lblMissionIdVal.Size = new System.Drawing.Size(340, 30);
            this.lblMissionIdVal.TabIndex = 3;
            this.lblMissionIdVal.Text = "-";
            // 
            // lblMissionStatusTitle
            // 
            this.lblMissionStatusTitle.Location = new System.Drawing.Point(25, 155);
            this.lblMissionStatusTitle.Name = "lblMissionStatusTitle";
            this.lblMissionStatusTitle.Size = new System.Drawing.Size(160, 30);
            this.lblMissionStatusTitle.TabIndex = 4;
            this.lblMissionStatusTitle.Text = "Mission Status :";
            // 
            // lblMissionStatusVal
            // 
            this.lblMissionStatusVal.Location = new System.Drawing.Point(200, 155);
            this.lblMissionStatusVal.Name = "lblMissionStatusVal";
            this.lblMissionStatusVal.Size = new System.Drawing.Size(340, 30);
            this.lblMissionStatusVal.TabIndex = 5;
            this.lblMissionStatusVal.Text = "-";
            // 
            // lblStartPointTitle
            // 
            this.lblStartPointTitle.Location = new System.Drawing.Point(25, 210);
            this.lblStartPointTitle.Name = "lblStartPointTitle";
            this.lblStartPointTitle.Size = new System.Drawing.Size(160, 30);
            this.lblStartPointTitle.TabIndex = 6;
            this.lblStartPointTitle.Text = "Start Point :";
            // 
            // lblStartPointVal
            // 
            this.lblStartPointVal.Location = new System.Drawing.Point(200, 210);
            this.lblStartPointVal.Name = "lblStartPointVal";
            this.lblStartPointVal.Size = new System.Drawing.Size(340, 30);
            this.lblStartPointVal.TabIndex = 7;
            this.lblStartPointVal.Text = "-";
            // 
            // lblCurrentTargetTitle
            // 
            this.lblCurrentTargetTitle.Location = new System.Drawing.Point(25, 265);
            this.lblCurrentTargetTitle.Name = "lblCurrentTargetTitle";
            this.lblCurrentTargetTitle.Size = new System.Drawing.Size(160, 30);
            this.lblCurrentTargetTitle.TabIndex = 8;
            this.lblCurrentTargetTitle.Text = "Current Target :";
            // 
            // lblCurrentTargetVal
            // 
            this.lblCurrentTargetVal.Location = new System.Drawing.Point(200, 265);
            this.lblCurrentTargetVal.Name = "lblCurrentTargetVal";
            this.lblCurrentTargetVal.Size = new System.Drawing.Size(340, 30);
            this.lblCurrentTargetVal.TabIndex = 9;
            this.lblCurrentTargetVal.Text = "-";
            // 
            // PelMqttOperation
            // 
            this.PelMqttOperation.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.PelMqttOperation.Controls.Add(this.BT_MqttDisconnect);
            this.PelMqttOperation.Controls.Add(this.BT_MqttReconnect);
            this.PelMqttOperation.Location = new System.Drawing.Point(0, 315);
            this.PelMqttOperation.Name = "PelMqttOperation";
            this.PelMqttOperation.Size = new System.Drawing.Size(560, 65);
            this.PelMqttOperation.TabIndex = 14;
            // 
            // BT_MqttDisconnect
            // 
            this.BT_MqttDisconnect.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.BT_MqttDisconnect.Location = new System.Drawing.Point(369, 29);
            this.BT_MqttDisconnect.Name = "BT_MqttDisconnect";
            this.BT_MqttDisconnect.Size = new System.Drawing.Size(115, 30);
            this.BT_MqttDisconnect.TabIndex = 14;
            this.BT_MqttDisconnect.Text = "Disconnect";
            this.BT_MqttDisconnect.UseVisualStyleBackColor = true;
            this.BT_MqttDisconnect.Click += new System.EventHandler(this.BT_MqttDisconnect_Click);
            // 
            // BT_MqttReconnect
            // 
            this.BT_MqttReconnect.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.BT_MqttReconnect.Location = new System.Drawing.Point(225, 29);
            this.BT_MqttReconnect.Name = "BT_MqttReconnect";
            this.BT_MqttReconnect.Size = new System.Drawing.Size(115, 30);
            this.BT_MqttReconnect.TabIndex = 13;
            this.BT_MqttReconnect.Text = "Reconnect";
            this.BT_MqttReconnect.UseVisualStyleBackColor = true;
            this.BT_MqttReconnect.Click += new System.EventHandler(this.BT_MqttReconnect_Click);
            // 
            // gbLocation
            // 
            this.gbLocation.Controls.Add(this.lblPosXTitle);
            this.gbLocation.Controls.Add(this.lblPosXVal);
            this.gbLocation.Controls.Add(this.lblPosYTitle);
            this.gbLocation.Controls.Add(this.lblPosYVal);
            this.gbLocation.Controls.Add(this.lblThetaTitle);
            this.gbLocation.Controls.Add(this.lblThetaVal);
            this.gbLocation.Controls.Add(this.lblMapIdTitle);
            this.gbLocation.Controls.Add(this.lblMapIdVal);
            this.gbLocation.Controls.Add(this.lblCurrentPointTitle);
            this.gbLocation.Controls.Add(this.lblCurrentPointVal);
            this.gbLocation.Location = new System.Drawing.Point(1130, 420);
            this.gbLocation.Name = "gbLocation";
            this.gbLocation.Size = new System.Drawing.Size(560, 390);
            this.gbLocation.TabIndex = 5;
            this.gbLocation.TabStop = false;
            this.gbLocation.Text = "MR Location";
            // 
            // lblPosXTitle
            // 
            this.lblPosXTitle.Location = new System.Drawing.Point(25, 55);
            this.lblPosXTitle.Name = "lblPosXTitle";
            this.lblPosXTitle.Size = new System.Drawing.Size(160, 30);
            this.lblPosXTitle.TabIndex = 0;
            this.lblPosXTitle.Text = "MR Pos X :";
            // 
            // lblPosXVal
            // 
            this.lblPosXVal.Location = new System.Drawing.Point(200, 55);
            this.lblPosXVal.Name = "lblPosXVal";
            this.lblPosXVal.Size = new System.Drawing.Size(340, 30);
            this.lblPosXVal.TabIndex = 1;
            this.lblPosXVal.Text = "0.0";
            // 
            // lblPosYTitle
            // 
            this.lblPosYTitle.Location = new System.Drawing.Point(25, 115);
            this.lblPosYTitle.Name = "lblPosYTitle";
            this.lblPosYTitle.Size = new System.Drawing.Size(160, 30);
            this.lblPosYTitle.TabIndex = 2;
            this.lblPosYTitle.Text = "MR Pos Y :";
            // 
            // lblPosYVal
            // 
            this.lblPosYVal.Location = new System.Drawing.Point(200, 115);
            this.lblPosYVal.Name = "lblPosYVal";
            this.lblPosYVal.Size = new System.Drawing.Size(340, 30);
            this.lblPosYVal.TabIndex = 3;
            this.lblPosYVal.Text = "0.0";
            // 
            // lblThetaTitle
            // 
            this.lblThetaTitle.Location = new System.Drawing.Point(25, 175);
            this.lblThetaTitle.Name = "lblThetaTitle";
            this.lblThetaTitle.Size = new System.Drawing.Size(160, 30);
            this.lblThetaTitle.TabIndex = 4;
            this.lblThetaTitle.Text = "MR Theta :";
            // 
            // lblThetaVal
            // 
            this.lblThetaVal.Location = new System.Drawing.Point(200, 175);
            this.lblThetaVal.Name = "lblThetaVal";
            this.lblThetaVal.Size = new System.Drawing.Size(340, 30);
            this.lblThetaVal.TabIndex = 5;
            this.lblThetaVal.Text = "0.0°";
            // 
            // lblMapIdTitle
            // 
            this.lblMapIdTitle.Location = new System.Drawing.Point(25, 235);
            this.lblMapIdTitle.Name = "lblMapIdTitle";
            this.lblMapIdTitle.Size = new System.Drawing.Size(160, 30);
            this.lblMapIdTitle.TabIndex = 6;
            this.lblMapIdTitle.Text = "Map ID :";
            // 
            // lblMapIdVal
            // 
            this.lblMapIdVal.Location = new System.Drawing.Point(200, 235);
            this.lblMapIdVal.Name = "lblMapIdVal";
            this.lblMapIdVal.Size = new System.Drawing.Size(340, 30);
            this.lblMapIdVal.TabIndex = 7;
            this.lblMapIdVal.Text = "-";
            // 
            // lblCurrentPointTitle
            // 
            this.lblCurrentPointTitle.Location = new System.Drawing.Point(25, 295);
            this.lblCurrentPointTitle.Name = "lblCurrentPointTitle";
            this.lblCurrentPointTitle.Size = new System.Drawing.Size(160, 30);
            this.lblCurrentPointTitle.TabIndex = 8;
            this.lblCurrentPointTitle.Text = "Current Point :";
            // 
            // lblCurrentPointVal
            // 
            this.lblCurrentPointVal.Location = new System.Drawing.Point(200, 295);
            this.lblCurrentPointVal.Name = "lblCurrentPointVal";
            this.lblCurrentPointVal.Size = new System.Drawing.Size(340, 30);
            this.lblCurrentPointVal.TabIndex = 9;
            this.lblCurrentPointVal.Text = "-";
            // 
            // MRControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.gbRobotInfo);
            this.Controls.Add(this.gbRobotControl);
            this.Controls.Add(this.gbMotorStatus);
            this.Controls.Add(this.gbSensorStatus);
            this.Controls.Add(this.gbMqttAndMission);
            this.Controls.Add(this.gbLocation);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "MRControl";
            this.Size = new System.Drawing.Size(1720, 840);
            this.gbRobotInfo.ResumeLayout(false);
            this.gbRobotControl.ResumeLayout(false);
            this.gbMotorStatus.ResumeLayout(false);
            this.gbSensorStatus.ResumeLayout(false);
            this.gbMqttAndMission.ResumeLayout(false);
            this.PelMqttOperation.ResumeLayout(false);
            this.gbLocation.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void SetupButton(System.Windows.Forms.Button btn, string text, System.Drawing.Color backColor, System.Drawing.Point loc, System.EventHandler onClick)
        {
            btn.Text = text;
            btn.Location = loc;
            btn.Size = new System.Drawing.Size(140, 100);
            btn.BackColor = backColor;
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btn.UseVisualStyleBackColor = false;
            btn.Click += onClick;
        }

        #endregion

        // UI 元件宣告
        private System.Windows.Forms.GroupBox gbRobotInfo;
        private System.Windows.Forms.Label lblMrNumberTitle;
        private System.Windows.Forms.Label lblMrNumberVal;
        private System.Windows.Forms.Label lblFirmwareTitle;
        private System.Windows.Forms.Label lblFirmwareVal;
        private System.Windows.Forms.Label lblErrorCodeTitle;
        private System.Windows.Forms.Label lblErrorCodeVal;
        private System.Windows.Forms.Label lblTemperatureTitle;
        private System.Windows.Forms.Label lblTemperatureVal;
        private System.Windows.Forms.Label lblBatteryTitle;
        private System.Windows.Forms.Label lblBatteryVal;
        private System.Windows.Forms.Label lblChargingTitle;
        private System.Windows.Forms.Label lblChargingVal;

        private System.Windows.Forms.GroupBox gbRobotControl;
        public MobileRobot.MR_Buffer mrBuffer1;

        private System.Windows.Forms.GroupBox gbMotorStatus;
        public MobileRobot.E84Panel e84Panel1;

        private System.Windows.Forms.GroupBox gbSensorStatus;
        public MobileRobot.UR_Robot urRobot1;

        private System.Windows.Forms.GroupBox gbMqttAndMission;
        private System.Windows.Forms.Label lblTopicStatusTitle;
        private System.Windows.Forms.Label lblTopicStatusVal;
        private System.Windows.Forms.Label lblMissionIdTitle;
        private System.Windows.Forms.Label lblMissionIdVal;
        private System.Windows.Forms.Label lblMissionStatusTitle;
        private System.Windows.Forms.Label lblMissionStatusVal;
        private System.Windows.Forms.Label lblStartPointTitle;
        private System.Windows.Forms.Label lblStartPointVal;
        private System.Windows.Forms.Label lblCurrentTargetTitle;
        private System.Windows.Forms.Label lblCurrentTargetVal;

        private System.Windows.Forms.GroupBox gbLocation;
        private System.Windows.Forms.Label lblPosXTitle;
        private System.Windows.Forms.Label lblPosXVal;
        private System.Windows.Forms.Label lblPosYTitle;
        private System.Windows.Forms.Label lblPosYVal;
        private System.Windows.Forms.Label lblThetaTitle;
        private System.Windows.Forms.Label lblThetaVal;
        private System.Windows.Forms.Label lblMapIdTitle;
        private System.Windows.Forms.Label lblMapIdVal;
        private System.Windows.Forms.Label lblCurrentPointTitle;
        private System.Windows.Forms.Label lblCurrentPointVal;
        private System.Windows.Forms.Label lblOperation;
        public System.Windows.Forms.Button BT_MqttReconnect;
        private System.Windows.Forms.Panel PelMqttOperation;
        public System.Windows.Forms.Button BT_MqttDisconnect;
        public System.Windows.Forms.Button BT_InstantTest;
        public System.Windows.Forms.Button BT_OrderTest;
    }
}