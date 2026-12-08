using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Threading;
using Advantech.Adam;

namespace AML
{
    public class Adam6000s
    {
        private object LockObject = new object();
        public delegate void Digital_ChangeEvent(string AdamName, int Index, bool Result);
        public delegate void AdamCmdResult(string AdamName, string AdamCmd, bool Result);
        public event Digital_ChangeEvent DI_Change;
        public event Digital_ChangeEvent DO_Change;
        public event AdamCmdResult AdamResult;

        private AdamSocket ADAM6000s;
        private Thread AdamControl;
        private AML_LogPage Log;
        private bool[] DI_data;
        private bool[] DO_data;
        private int[] AI_data;
        private int[] AO_data;
        private int DOCount = 2;
        private int DICount = 2;
        private int AICount = 6;
        private int AOCount = 2;
        private int DIStartAddress = 1;
        private int DOStartAddress = 33;
        private int AIStartAddress = 1;
        private int AOStartAddress = 11;
        private int AdamPort = 502;
        private string AdamIP = "192.168.0.1";
        private bool AdamConnectStatus = false;

        public bool RefreshOutput = false;
        public enum AnalogIO_Type { Voltage, Current_0_20mA, Current_4_20mA }
        public enum AdammSeries { Adam6050, Adam6052, Adam6024, Adam6066, Adam6017, Adam6350 }
        public string Name = "AdamIO";
        private AnalogIO_Type[] AITypes;
        private AnalogIO_Type[] AOTypes;

        public Adam6000s(AdammSeries Adam_Series, AML_LogPage LOG, string IO_Name, string IP, int Port = 502, int SetTimeout = 500)
        {
            switch (Adam_Series)
            {
                case AdammSeries.Adam6017:
                    DOCount = 2;
                    DICount = 0;
                    AICount = 8;
                    AOCount = 0;
                    break;
                case AdammSeries.Adam6024:
                    DOCount = 2;
                    DICount = 2;
                    AICount = 6;
                    AOCount = 2;
                    break;
                case AdammSeries.Adam6050:
                    DOCount = 6;
                    DICount = 12;
                    AICount = 0;
                    AOCount = 0;
                    break;
                case AdammSeries.Adam6052:
                    DOCount = 8;
                    DICount = 8;
                    AICount = 0;
                    AOCount = 0;
                    break;
                case AdammSeries.Adam6350:
                    DOCount = 18;
                    DICount = 18;
                    AICount = 0;
                    AOCount = 0;
                    break;
                case AdammSeries.Adam6066:
                    DOCount = 6;
                    DICount = 6;
                    AICount = 0;
                    AOCount = 0;
                    break;
                
            }
            Name = IO_Name;
            RefreshOutput = false;
            DI_data = new bool[DICount];
            DO_data = new bool[DOCount];
            AI_data = new int[AICount];
            AO_data = new int[AOCount];
            AITypes = new AnalogIO_Type[AICount];
            AOTypes = new AnalogIO_Type[AOCount];
            for (int i = 0; i < AICount; i++)
                AITypes[i] = AnalogIO_Type.Voltage;
            for (int i = 0; i < AOCount; i++)
                AOTypes[i] = AnalogIO_Type.Voltage;

            ADAM6000s = new Advantech.Adam.AdamSocket(Advantech.Adam.AdamType.Adam6000);
            ADAM6000s.SetTimeout(SetTimeout, SetTimeout, SetTimeout);
            AdamIP = IP;
            AdamPort = Port;
            Log = LOG;

            AdamControl = new Thread(BGAdamControl_DoWork);
            AdamControl.Name = IO_Name + " Adam";
        }
        public void StartAdam()
        {
            AdamConnect();
            AdamControl.IsBackground = true;
            AdamControl.Start();
        }
        public void AdamConnect()
        {
            if (ADAM6000s.Connected)
                ADAM6000s.Disconnect();
            if (ADAM6000s.Connect(AdamIP, System.Net.Sockets.ProtocolType.Tcp, AdamPort))
                AdamConnectStatus = true;
        }
        public void AdamConnect(string IP, int Port = 502)
        {
            AdamIP = IP;
            AdamPort = Port;
            AdamConnect();
        }

        //======執行緒=====
        private void BGAdamControl_DoWork()
        {
            while (true)
            {
                if (ADAM6000s.Connected)
                {
                    AdamConnectStatus = true;

                    ReadDI();
                    ReadDO();
                    //ReadAI();
                    //ReadAO();
                    Thread.Sleep(200);
                }
                else
                {
                    AdamConnectStatus = false;
                    AdamConnect(AdamIP, AdamPort);
                    Thread.Sleep(5000);
                }
            }   
            
        }

        //=====底層=====
        public int DigitalOutputCount { get { return DOCount; } }

        public bool SetDO(int DO, bool value)
        {
            lock (LockObject)
            {
                if (DO >= 0 && DO < DOCount)
                    return ADAM6000s.Modbus().ForceSingleCoil(DOStartAddress + DO, value);
                else
                    return false;
            }
        }
        private bool WriteDO(int value)
        {
            bool[] WriteValue = new bool[DOCount];
            for (int i = 0; i < DOCount; i++)
            {
                WriteValue[i] = ((value % 2) == 1);
                value /= 2;
            }
            return ADAM6000s.Modbus().ForceMultiCoils(DOStartAddress, WriteValue);
        }
        private bool WriteAOSingle(int AO, int value)
        {
            if (AO < AOCount)
                return ADAM6000s.Modbus().PresetSingleReg(AOStartAddress + AO, value);
            else
                return false;
        }

        private void ReadDI()
        {
            bool[] oldData;
            bool[] currentData;
            lock (LockObject)
            {
                oldData = (bool[])DI_data.Clone();
                if (DICount > 0)
                    ADAM6000s.Modbus().ReadInputStatus(DIStartAddress, DICount, out DI_data);
                currentData = (bool[])DI_data.Clone();
            }

            Digital_ChangeEvent change = DI_Change;
            for (int i = 0; i < DICount; i++)
            {
                if (oldData[i] != currentData[i] && change != null)
                    change(Name, i, currentData[i]);
            }
        }
        private void ReadDO()
        {
            bool[] oldData;
            bool[] currentData;
            lock (LockObject)
            {
                oldData = (bool[])DO_data.Clone();
                if (DOCount > 0)
                    ADAM6000s.Modbus().ReadCoilStatus(DOStartAddress, DOCount, out DO_data);
                currentData = (bool[])DO_data.Clone();
            }

            Digital_ChangeEvent change = DO_Change;
            for (int i = 0; i < DOCount; i++)
            {
                if (oldData[i] != currentData[i] && change != null)
                    change(Name, i, currentData[i]);
            }
        }
        private void ReadAI()
        {
            lock (LockObject)
            {
                if (AICount > 0)
                    ADAM6000s.Modbus().ReadHoldingRegs(AIStartAddress, AICount, out AI_data);
            }
        }
        private void ReadAO()
        {
            lock (LockObject)
            {
                if (AOCount > 0)
                    ADAM6000s.Modbus().ReadInputRegs(AOStartAddress, AOCount, out AO_data);
            }
        }

        //=====下面四個是主要被call的=====
    
        //=====抓狀態=====
        public bool[] DI
        {
            get { return DI_data; }
        }
        public bool[] DO
        {
            get { return DO_data; }
        }
        public double[] AI
        {
            get
            {
                double[] OutputAI = new double[AICount];
                for (int i = 0; i < AICount; i++)
                {
                    if (AITypes[i] == AnalogIO_Type.Voltage)
                        OutputAI[i] = (double)(AI_data[i] * 20.0 / 65535.0) - 10;
                    else if (AITypes[i] == AnalogIO_Type.Current_0_20mA)
                        OutputAI[i] = (double)(AI_data[i] * 20.0 / 65535.0);
                    else
                        OutputAI[i] = (double)(AI_data[i] * 16.0 / 65535.0) + 4;
                }
                return OutputAI;
            }
        }
        public double[] AO
        {
            get
            {
                double[] OutputAO = new double[AOCount];
                for (int i = 0; i < AOCount; i++)
                {
                    if (AOTypes[i] == AnalogIO_Type.Voltage)
                        OutputAO[i] = (double)(AO_data[i] * 10.0 / 4095.0);
                    else if (AOTypes[i] == AnalogIO_Type.Current_0_20mA)
                        OutputAO[i] = (double)(AO_data[i] * 20.0 / 4095.0);
                    else
                        OutputAO[i] = (double)(AO_data[i] * 16.0 / 4095.0) + 4;
                }
                return OutputAO;
            }
        }
        public bool IsConnect
        {
            get { return AdamConnectStatus; }
        }
    }
}
