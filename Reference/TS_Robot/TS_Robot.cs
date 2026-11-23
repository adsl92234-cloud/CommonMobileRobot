using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;

namespace AML
{
    public partial class TS_Robot : Form
    {
        #region CommandList
        public enum RobotCommandList
        {
            ______________Get_State_______________,
            Qry_RobotStatus,     // 確認 Alarm 開真空 有無片 是否在home點
            Qry_RobotPose,
            Qry_RobotCurrentPose,
            Qry_UltraSonicResponse,
            ______________System_Action___________,
            Cmd_UltraSonicReconnect,
            Cmd_SetRobotSpeed,   // Set One Speed
            ______________Motion_Action___________,
            Cmd_Home,
            Cmd_ServoOn,
            Cmd_ServoOff,
            Cmd_Transfer, 
            Cmd_Get,
            Cmd_Put,
            Cmd_TeachGet,
            Cmd_TeachTrigger,
            Cmd_Mapping,
            Cmd_ClampOn,
            Cmd_ClampOff,
            Cmd_ClampLock,
            Cmd_ClampUnlock,
            Cmd_HomeDirectly,
            Cmd_Zup2Safe,
            Cmd_Zdw2Target,
            Cmd_Cart1Safe,
            Cmd_Cart2Safe,
            Cmd_MappingRetry,
            Cmd_RobotCycle,
            ______________Set_Foup_______________,
            Cmd_SetFoupInfo,
            ________________Reset_________________,
            Cmd_RunMotion,
            Cmd_StopMotion,
            Cmd_ResetError,
            Clr_Busy, 
            
        }
        #endregion

        public string[] RobotPose = new string[6];
        private RobotControl Robot;
        private WT_MsgBox MsgBox = new WT_MsgBox();

        private string StageName;
        private int PortNumber;

        private string _currentRobotPose;
        public string CurrentRobotPose
        {
            set
            {
                if (InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate() { CurrentRobotPose = value; }));
                    return;
                }
                _currentRobotPose = value;
                //string[] 
            }
            get { return _currentRobotPose; }
        }

        //=====Initial=====
        public TS_Robot(RobotControl Ref_Robot)
        {
            InitializeComponent();
            Robot = Ref_Robot;
        }
        public void Initial()
        {
            List<string> CmdStage = new List<string>(Enum.GetNames(typeof(RobotControl.RobotStageType)));
            CmdStage.Remove(RobotControl.RobotStageType.Robot.ToString());
            CB_SourceModule.DataSource = CmdStage;
            CB_SourceModule.SelectedIndex = -1;
            CB_GetModule.DataSource = Enum.GetNames(typeof(RobotControl.RobotStageType));
            CB_GetModule.SelectedIndex = -1;
            CB_PutModule.DataSource = Enum.GetNames(typeof(RobotControl.RobotStageType));
            CB_PutModule.SelectedIndex = -1;
            List<string> CmdTransType = new List<string>(Enum.GetNames(typeof(RobotControl.RobotTransType)));
            CmdTransType.Add("TransCycle");
            CB_TransType.DataSource = CmdTransType;
            CB_TransType.SelectedIndex = -1;
            for (int i = 1; i <= 9; i++)
                CB_SourceIndex.Items.Add(i.ToString());
            CB_SourceIndex.SelectedIndex = -1;

            RobotCommand.DataSource = Enum.GetNames(typeof(RobotCommandList));
            RobotCommand.SelectedIndex = -1;
        }

        //=====Event=====
        private void RobotCommand_SelectedIndexChanged(object sender, EventArgs e)
        {
            BtnCycleStop.Enabled = false;
            panGeneral.Enabled = false;
            panTransfer.Enabled = false;
            CB_SourceModule.SelectedIndex = -1;
            CB_SourceIndex.SelectedIndex = -1;
            TB_CarrierID.Text = string.Empty;
            TB_DeveloperVar.Text = string.Empty;

            CB_GetModule.SelectedIndex = -1;
            CB_GetIndex.SelectedIndex = -1;
            CB_PutModule.SelectedIndex = -1;
            CB_PutIndex.SelectedIndex = -1;
            CB_TransType.SelectedIndex = 1;
            
            RobotCommandList RobotCmd;
            Enum.TryParse<RobotCommandList>(RobotCommand.Text, out RobotCmd);
            switch (RobotCmd)
            {
                case RobotCommandList.Qry_RobotStatus:
                case RobotCommandList.Qry_RobotCurrentPose:
                case RobotCommandList.Qry_UltraSonicResponse:
                case RobotCommandList.Cmd_UltraSonicReconnect:
                case RobotCommandList.Cmd_Home:
                case RobotCommandList.Cmd_ClampOn:
                case RobotCommandList.Cmd_ClampOff:
                case RobotCommandList.Cmd_ClampLock:
                case RobotCommandList.Cmd_ClampUnlock:
                case RobotCommandList.Cmd_ServoOn:
                case RobotCommandList.Cmd_ServoOff:
                case RobotCommandList.Cmd_HomeDirectly:
                case RobotCommandList.Cmd_Zup2Safe:
                case RobotCommandList.Cmd_Cart1Safe:
                case RobotCommandList.Cmd_Cart2Safe:
                case RobotCommandList.Cmd_RunMotion:
                case RobotCommandList.Cmd_StopMotion:
                case RobotCommandList.Cmd_ResetError:
                case RobotCommandList.Clr_Busy:
                    panGeneral.Enabled = false;
                    panTransfer.Enabled = false;
                    panSetPanelInfo.Enabled = false;
                    panDeveloper.Enabled = false;
                    SendRobotCommand.Enabled = true;
                    break;
                case RobotCommandList.Cmd_Zdw2Target:
                    panGeneral.Enabled = false;
                    panTransfer.Enabled = false;
                    panSetPanelInfo.Enabled = false;
                    panDeveloper.Enabled = true;
                    SendRobotCommand.Enabled = true;
                    break;
                case RobotCommandList.Qry_RobotPose:
                case RobotCommandList.Cmd_Get:
                case RobotCommandList.Cmd_Put:
                case RobotCommandList.Cmd_TeachGet:
                case RobotCommandList.Cmd_TeachTrigger:
                case RobotCommandList.Cmd_Mapping:
                    panGeneral.Enabled = true;
                    panTransfer.Enabled = false;
                    panSetPanelInfo.Enabled = false;
                    panDeveloper.Enabled = false;
                    SendRobotCommand.Enabled = true;
                    break;
                case RobotCommandList.Cmd_MappingRetry:
                    panGeneral.Enabled = true;
                    panTransfer.Enabled = false;
                    panSetPanelInfo.Enabled = false;
                    panDeveloper.Enabled = true;
                    SendRobotCommand.Enabled = true;
                    break;
                case RobotCommandList.Cmd_RobotCycle:
                    panGeneral.Enabled = true;
                    panTransfer.Enabled = false;
                    panSetPanelInfo.Enabled = false;
                    panDeveloper.Enabled = true;
                    SendRobotCommand.Enabled = true;
                    break;
                case RobotCommandList.Cmd_Transfer:
                    panGeneral.Enabled = false;
                    panTransfer.Enabled = true;
                    panSetPanelInfo.Enabled = false;
                    panDeveloper.Enabled = false;
                    SendRobotCommand.Enabled = true;
                    break;
                case RobotCommandList.Cmd_SetFoupInfo:
                    panGeneral.Enabled = false;
                    panTransfer.Enabled = false;
                    panSetPanelInfo.Enabled = true;
                    panDeveloper.Enabled = false;
                    SendRobotCommand.Enabled = true;
                    break;
                case RobotCommandList.Cmd_SetRobotSpeed:
                    panGeneral.Enabled = false;
                    panDeveloper.Enabled = false;
                    SendRobotCommand.Enabled = true;
                    break;
                default:
                    SendRobotCommand.Enabled = false;
                    break;
            }
        }
        private void TB_CarrierID_TextChanged(object sender, EventArgs e)
        {
            SendRobotCommand.Enabled = (CB_SourceModule.Text != string.Empty) && (CB_SourceIndex.Text != string.Empty);
        }
        private void TS_Robot_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }
        private void SendRobotCommand_Click(object sender, EventArgs e)
        {
            try
            {
                RobotCommandList RobotCmd = (RobotCommandList)RobotCommand.SelectedIndex;
                RobotControl.RobotStageType Stage;
                int PositionIndex = 0;
                //Enum.TryParse<RobotCommandList>(RobotCommand.SelectedText, out temp);
                switch (RobotCmd)
                {
                    //=========== System Cmd=================
                    case RobotCommandList.Cmd_SetRobotSpeed:
                        break;
                    case RobotCommandList.Cmd_UltraSonicReconnect:
                        Robot.SocketUltraSonicConnect();
                        break;
                    //=========== Motion Cmd=================
                    case RobotCommandList.Qry_RobotStatus:
                        Robot.QryRobotStatus();
                        break;
                    case RobotCommandList.Qry_RobotCurrentPose:
                        Robot.QryRobotCurrentPose(false);
                        break;
                    case RobotCommandList.Qry_RobotPose:
                        if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Module/Index輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                        PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                        Robot.QryRobotPose(Stage, PositionIndex);
                        break;
                    case RobotCommandList.Qry_UltraSonicResponse:
                        Robot.QryUltraSonicValue();
                        break;
                    case RobotCommandList.Cmd_Home:
                        Robot.CmdHome(false);
                        break;
                    case RobotCommandList.Cmd_ClampOn:
                        Robot.CmdClamp(true);
                        break;
                    case RobotCommandList.Cmd_ClampOff:
                        Robot.CmdClamp(false);
                        break;
                    case RobotCommandList.Cmd_ClampLock:
                        Robot.CmdClampLock(true);
                        break;
                    case RobotCommandList.Cmd_ClampUnlock:
                        Robot.CmdClampLock(false);
                        break;
                    case RobotCommandList.Cmd_ServoOn:
                        Robot.CmdServo(true);
                        break;
                    case RobotCommandList.Cmd_ServoOff:
                        Robot.CmdServo(false);
                        break;
                    case RobotCommandList.Cmd_RunMotion:
                        Robot.CmdRunMotion();
                        break;
                    case RobotCommandList.Cmd_StopMotion:
                        Robot.CmdStopMotion();
                        break;
                    case RobotCommandList.Cmd_HomeDirectly:
                        DialogResult CheckInfo = MsgBox.ShowYesNo("請確認是否Robot活動範圍，是否不管Sensor作用直接回Home?");
                        if (CheckInfo == DialogResult.No)
                            return;
                        Robot.CmdDeveloper(RobotControl.RobotDevelopType.HomeDirectly, string.Empty);
                        break;
                    case RobotCommandList.Cmd_Zup2Safe:
                        Robot.CmdDeveloper(RobotControl.RobotDevelopType.Zup2Safe, string.Empty);
                        break;
                    case RobotCommandList.Cmd_Zdw2Target:
                        if (TB_DeveloperVar.Text == string.Empty || TB_DeveloperVar.Text == null)
                            throw new Exception("請輸入Developer Variable 目標高度");
                        Robot.CmdDeveloper(RobotControl.RobotDevelopType.Zdw2Target, TB_DeveloperVar.Text);
                        break;
                    case RobotCommandList.Cmd_Cart1Safe:
                        Robot.CmdCartSafe(1);
                        //Robot.CmdDeveloper(RobotControl.RobotDevelopType.Cart1Safe, (Robot.Home) ? "mvs" : "mov");
                        break;
                    case RobotCommandList.Cmd_Cart2Safe:
                        Robot.CmdCartSafe(2);
                        //Robot.CmdDeveloper(RobotControl.RobotDevelopType.Cart2Safe, (Robot.Home) ? "mvs" : "mov");
                        break;
                    case RobotCommandList.Cmd_Get:
                        if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Module/Index輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                        PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                        Robot.CmdGet_Offset(Stage, PositionIndex);
                        //Robot.CmdGet(Stage, PositionIndex);
                        break;
                    case RobotCommandList.Cmd_Put:
                        if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Module/Index輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                        PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                        Robot.CmdPut_Offset(Stage, PositionIndex);
                        //Robot.CmdPut(Stage, PositionIndex);
                        break;
                    case RobotCommandList.Cmd_TeachGet:
                        if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Module/Index輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                        PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                        Robot.CmdTeachGet_Offset(Stage, PositionIndex);
                        //Robot.CmdTeachGet(Stage, PositionIndex);
                        break;
                    case RobotCommandList.Cmd_TeachTrigger:
                        if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Module/Index輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                        PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                        Robot.CmdDeveloper(RobotControl.RobotDevelopType.h_trigger, string.Empty);
                        break;
                    case RobotCommandList.Cmd_MappingRetry:
                        if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Module/Index輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                        if (Stage.ToString().Contains(RobotControl.RobotStageType.Shelf.ToString()))
                            throw new Exception("指令" + RobotCmd.ToString() + " 不適用於Shelf");
                        if (TB_DeveloperVar.Text == null || TB_DeveloperVar.Text == string.Empty)
                            throw new Exception("指令" + RobotCmd.ToString() + " 請輸入實機子車儲位狀態");
                        PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                        Robot.CmdMappingRetry(Stage, PositionIndex, TB_DeveloperVar.Text);
                        break;
                    case RobotCommandList.Cmd_Mapping:
                        if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Module/Index輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Stage);
                        if (Stage.ToString().Contains(RobotControl.RobotStageType.Shelf.ToString()))
                            throw new Exception("指令" + RobotCmd.ToString() + " 不適用於Shelf");
                        PositionIndex = Convert.ToInt16(CB_SourceIndex.Text);
                        //Robot.CmdMapping_Offset(Stage, PositionIndex);
                        Robot.CmdMapping(Stage, PositionIndex);
                        break;
                    case RobotCommandList.Cmd_RobotCycle:
                        int Cycle_Time = Convert.ToInt32(TB_DeveloperVar.Text);
                        RobotControl.RobotStageType port;
                        Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out port);
                        Robot.TransCycleStop = false;
                        BtnCycleStop.Enabled = true;
                        CmdCycleRobot(Cycle_Time, port, Convert.ToInt16(CB_SourceIndex.Text));
                        break;
                    case RobotCommandList.Cmd_Transfer:
                        RobotControl.RobotStageType GetStage, PutStage;
                        int GetIndex, PutIndex;
                        RobotControl.RobotTransType TransType;
                        if (CB_GetModule.SelectedIndex == -1 || CB_GetIndex.SelectedIndex == -1 || CB_PutModule.SelectedIndex == -1 || CB_PutIndex.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " Get/Put Module/Index輸入錯誤");
                        if (CB_TransType.SelectedIndex == -1)
                            throw new Exception("指令" + RobotCmd.ToString() + " TransType輸入錯誤");
                        Enum.TryParse<RobotControl.RobotStageType>(CB_GetModule.Text, out GetStage);
                        Enum.TryParse<RobotControl.RobotStageType>(CB_PutModule.Text, out PutStage);
                        GetIndex = Convert.ToInt16(CB_GetIndex.Text);
                        PutIndex = Convert.ToInt16(CB_PutIndex.Text);                        
                        if (CB_TransType.Text != "TransCycle")
                        {
                            Enum.TryParse<RobotControl.RobotTransType>(CB_TransType.Text, out TransType);
                            //Robot.CmdTransfer_Offset(GetStage, GetIndex, PutStage, PutIndex, TransType);
                            Robot.CmdTransfer(GetStage, GetIndex, PutStage, PutIndex, TransType);
                        }
                        else
                        {
                            if (BtnCycleStop.Enabled)
                            {
                                MsgBox.ShowMsg("Robot TransferCycle執行中，請先中斷目前動作，才可再次執行");
                                return;
                            }
                            int CycleTime = Convert.ToInt32(TB_DeveloperVar.Text);
                            Robot.TransCycleStop = false;
                            BtnCycleStop.Enabled = true;
                            CmdRobotTransCycle(CycleTime, GetStage, GetIndex, PutStage, PutIndex);
                        }
                        break;
                    case RobotCommandList.Cmd_SetFoupInfo:
                        string Info = CB_SourceModule.Text + "," + CB_SourceIndex.Text;
                        string ID = TB_CarrierID.Text;
                        DialogResult CheckFoupInfo = MsgBox.ShowYesNo("請確認Robot 設置Info: " + Info + ", ID: " + ID + "?");
                        if (CheckFoupInfo == DialogResult.No)
                            return;
                        SetPanelInfo(CB_SourceModule.Text, Convert.ToInt16(CB_SourceIndex.Text), TB_CarrierID.Text);
                        break;
                    case RobotCommandList.Clr_Busy:
                        Robot.Busy = false;
                        break;
                }
                Robot.Log.WriteOperationLog("Send robot command:" + RobotCommand.Text);
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot 指令錯誤: " + ex.Message);
            }
        }

        //=====Function=====
        private bool WaitRobot(int timeout)
        {
            int i = 0;
            int time = timeout * 10;
            while (Robot.Busy)
            {
                if (i > time)
                {
                    Robot.Log.WriteSystemLog(Robot.ModuleName, Robot.ModuleName + " status/command timeout:" + timeout.ToString() + "s");
                    return false;
                }
                if (Robot.TransCycleStop)//外部中斷
                    return false;
                Thread.Sleep(100);
                i++;
            }
            return true;
        }
        private void SetPanelInfo(string Stage, int Index, string CarrierID = "")
        {
            if (!Robot.Foup.CarrierPresent && !Robot.Board.CarrierPresent)
            {
                MsgBox.ShowMsg("Robot 上無在籍，無法建立帳料資訊，請於現場確認");
                return;
            }
            bool JobExist1 = (MySQL.Read_data("foupid", "pool_foupinfo", "SrcStage = '" + Stage + "' and SrcIndex = '" + Index + "'") != null);
            bool JobExist2 = (MySQL.Read_data("foupid", "pool_foupinfo", "DestStage = '" + Stage + "' and DestIndex = '" + Index + "'") != null);
            if (!JobExist1 && !JobExist2)
            {
                DialogResult Result = MsgBox.ShowYesNo("Carrier: (" + Stage + "," + Index + ") 查無帳籍, 確定要進行設置 ?");
                if (Result == System.Windows.Forms.DialogResult.No)
                    return;
            }
            if (Robot.Foup.CarrierPresent)
            {
                Robot.Foup.CarrierInfo = Stage + "," + Index;
                Robot.Foup.CarrierId = CarrierID;
            }
            else
            {
                Robot.Board.CarrierInfo = Stage + "," + Index;
                Robot.Board.CarrierId = CarrierID;
            }
        }
        private async void CmdRobotTransCycle(int CycleTime, RobotControl.RobotStageType GetStage, int GetIndex, RobotControl.RobotStageType PutStage, int PutIndex)
        {
            int CurrentTime = 0;
            if (Robot.Busy || Robot.AlarmStatus)
            {
                MsgBox.ShowMsg("Robot is Busy/Alarm and is NOT Ready for TransferCycle");
                return;
            }
            await Task.Run(delegate()
            {                
                while (!Robot.TransCycleStop && CurrentTime < CycleTime)
                {
                    try
                    {
                        CurrentTime++;
                        Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot TransferCycle Count: " + CurrentTime);
                        int Action = CurrentTime % 2;
                        if (Action == 1)
                        {
                            //Robot.CmdTransfer(GetStage, GetIndex, PutStage, PutIndex, RobotControl.RobotTransType.Put_Home);
                            Robot.CmdTransfer_Offset(GetStage, GetIndex, PutStage, PutIndex, RobotControl.RobotTransType.Put_Home);
                            if (!WaitRobot(Robot.BusyTime))  //等待時間待確認
                                throw new Exception("Robot Motion timeout: " + Robot.BusyTime + "s");
                        }
                        else
                        {
                            //Robot.CmdTransfer(PutStage, PutIndex, GetStage, GetIndex, RobotControl.RobotTransType.Put_Home);
                            Robot.CmdTransfer_Offset(PutStage, PutIndex, GetStage, GetIndex, RobotControl.RobotTransType.Put_Home);
                            if (!WaitRobot(Robot.BusyTime))  //等待時間待確認
                                throw new Exception("Robot Motion timeout: " + Robot.BusyTime + "s");
                        }
                    }
                    catch (Exception ex)
                    {
                        Robot.TransCycleStop = true;
                        Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot TransferCycle Error: " + ex.Message);
                    }
                }
                if (Robot.TransCycleStop)
                    Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot TransferCycle is forced to STOP");
                else
                    Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot TransferCycle is Completed. CycleCount: " + CurrentTime);
            });
            BtnCycleStop.Enabled = false;
        }
        private async void CmdCycleRobot(int CycleTime, RobotControl.RobotStageType Port, int GetIndex)
        {
            int CurrentTime = 0;
            if (Robot.Busy || Robot.AlarmStatus)
            {
                MsgBox.ShowMsg("Robot is Busy/Alarm and is NOT Ready for RobotCycle");
                return;
            }
            if(Port != RobotControl.RobotStageType.Port1 && Port != RobotControl.RobotStageType.Port2)
            {
                MsgBox.ShowMsg("請選擇Port 1或2");
                return;
            }
            if(GetIndex>6 || GetIndex < 1)
            {
                MsgBox.ShowMsg("Foup 不應存在於該位置");
                return;
            }
            await Task.Run(delegate ()
            {
                while (!Robot.TransCycleStop && CurrentTime < CycleTime)
                {
                    try
                    {
                        CurrentTime++;
                        Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot Cycle Count: " + CurrentTime);
                        int index = CurrentTime % 6 + GetIndex;
                        if (index>=1 && index <=3)
                        {
                            Robot.CmdTransfer(Port, index, Port, index + 1, RobotControl.RobotTransType.Put_Home);
                            if (!WaitRobot(Robot.BusyTime))  //等待時間待確認
                                throw new Exception("Robot Motion timeout: " + Robot.BusyTime + "s");
                            Robot.CmdTransfer(Port, index + 6, RobotControl.RobotStageType.Shelf, index, RobotControl.RobotTransType.Put_Home);
                            if (!WaitRobot(Robot.BusyTime))  //等待時間待確認
                                throw new Exception("Robot Motion timeout: " + Robot.BusyTime + "s");
                        }
                        else
                        {
                            int PutIndex = index >= 6 ? 1 : index + 1;
                            Robot.CmdTransfer(Port, index, Port, PutIndex, RobotControl.RobotTransType.Put_Home);
                            if (!WaitRobot(Robot.BusyTime))  //等待時間待確認
                                throw new Exception("Robot Motion timeout: " + Robot.BusyTime + "s");
                            Robot.CmdTransfer(RobotControl.RobotStageType.Shelf, 7 - index, Port, index + 3, RobotControl.RobotTransType.Put_Home);
                            if (!WaitRobot(Robot.BusyTime))  //等待時間待確認
                                throw new Exception("Robot Motion timeout: " + Robot.BusyTime + "s");
                        }
                    }
                    catch (Exception ex)
                    {
                        Robot.TransCycleStop = true;
                        Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot RobotCycle Error: " + ex.Message);
                    }
                }
                if (Robot.TransCycleStop)
                    Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot RobotCycle is forced to STOP");
                else
                    Robot.Log.WriteSystemLog(Robot.ModuleName, "Robot RobotCycle is Completed. CycleCount: " + CurrentTime);
            });
            BtnCycleStop.Enabled = false;
        }
        //==== UI Event ====
        private void CB_SourceModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            CB_SourceIndex.Items.Clear();
            if (CB_SourceModule.SelectedIndex != -1)
            {
                int indexNum = 0;
                RobotControl.RobotStageType Module;
                Enum.TryParse<RobotControl.RobotStageType>(CB_SourceModule.Text, out Module);
                switch (Module)
                {
                    case RobotControl.RobotStageType.Port1:
                    case RobotControl.RobotStageType.Port2:
                        indexNum = 9;
                        break;
                    case RobotControl.RobotStageType.Shelf:
                        indexNum = 3;
                        break;
                    case RobotControl.RobotStageType.Stocker:
                        indexNum = 2;
                        break;
                }
                for (int i = 1; i <= indexNum; i++)
                    CB_SourceIndex.Items.Add(i.ToString());
                CB_SourceIndex.SelectedIndex = -1;
            }           
        }
        private void CB_GetModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            CB_GetIndex.Items.Clear();
            if (CB_GetModule.SelectedIndex != -1)
            {
                int indexNum = 0;
                RobotControl.RobotStageType Module;
                Enum.TryParse<RobotControl.RobotStageType>(CB_GetModule.Text, out Module);
                switch (Module)
                {
                    case RobotControl.RobotStageType.Port1:
                    case RobotControl.RobotStageType.Port2:
                        indexNum = 9;
                        break;
                    case RobotControl.RobotStageType.Shelf:
                        indexNum = 3;
                        break;
                    case RobotControl.RobotStageType.Stocker:
                        indexNum = 2;
                        break;
                }
                for (int i = 1; i <= indexNum; i++)
                    CB_GetIndex.Items.Add(i.ToString());
                CB_GetIndex.SelectedIndex = -1;
            }
        }
        private void CB_PutModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            CB_PutIndex.Items.Clear();
            if (CB_PutModule.SelectedIndex != -1)
            {
                int indexNum = 0;
                RobotControl.RobotStageType Module;
                Enum.TryParse<RobotControl.RobotStageType>(CB_PutModule.Text, out Module);
                switch (Module)
                {
                    case RobotControl.RobotStageType.Port1:
                    case RobotControl.RobotStageType.Port2:
                        indexNum = 9;
                        break;
                    case RobotControl.RobotStageType.Shelf:
                        indexNum = 3;
                        break;
                    case RobotControl.RobotStageType.Stocker:
                        indexNum = 2;
                        break;
                }
                for (int i = 1; i <= indexNum; i++)
                    CB_PutIndex.Items.Add(i.ToString());
                CB_PutIndex.SelectedIndex = -1;
            }
        }
        private void CB_TransType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_TransType.Text == "TransCycle")
                TB_DeveloperVar.Text = "請輸入 Robot Transfer Cycle 次數";
            else
                TB_DeveloperVar.Text = string.Empty;
            panDeveloper.Enabled = (CB_TransType.Text == "TransCycle");
        }
        private void BtnPoseExchange_Click(object sender, EventArgs e)
        {
            string GetModule = CB_GetModule.Text + "," + CB_GetIndex.Text;
            string PutModule = CB_PutModule.Text + "," + CB_PutIndex.Text;

            CB_GetModule.Text = PutModule.Split(',')[0];
            CB_GetIndex.Text = PutModule.Split(',')[1];
            CB_PutModule.Text = GetModule.Split(',')[0];
            CB_PutIndex.Text = GetModule.Split(',')[1];
        }
        private void BtnGetCarrierID_Click(object sender, EventArgs e)
        {
            try
            {
                TB_CarrierID.Text = string.Empty;
                if (CB_SourceModule.SelectedIndex == -1 || CB_SourceIndex.SelectedIndex == -1)
                    throw new Exception("未知帳籍 GetCarrierID，Module/Index輸入錯誤");
                string SrcCID = MySQL.Read_data("carrierid", "pool_foupinfo", "SrcStage ='" + CB_SourceModule.SelectedText + "' and SrcIndex ='" + CB_SourceIndex.Text + "'");
                if(SrcCID == null || SrcCID == string.Empty)
                    throw new Exception("未知帳籍 GetCarrierID，查無此帳籍紀錄");
                TB_CarrierID.Text = SrcCID;
            }
            catch (Exception ex)
            {
                MsgBox.ShowMsg("Robot 指令錯誤: " + ex.Message);
            }
        }
        private void BtnCycleStop_Click(object sender, EventArgs e)
        {
            Robot.TransCycleStop = true;
        }

    }
}
