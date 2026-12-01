using NsIOControllerSDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace vision
{
    class HikRobot
    {
        private static HikRobot _instance = null;
        public static HikRobot GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new HikRobot();
                }
                return _instance;
            }
        }

        CIOControllerSDK.MV_IO_SERIAL m_stSerial = new CIOControllerSDK.MV_IO_SERIAL();

        public int comm_port;

        public bool init_rs232()
        {
            bool flag = true;

            int nRet = CIOControllerSDK.MV_OK;
            try
            {
                // 1.ch:创建句柄 | en:Create handle
                m_stSerial.strComName = "Com" + (comm_port + 1);

                if (IntPtr.Zero == CIOControllerSDK.m_hDeviceHandleList[comm_port]) // SelectedIndex也是从0开始
                {
                    IntPtr handle = new IntPtr();

                    nRet = CIOControllerSDK.MV_IO_CreateHandle_CS(ref handle);
                    if (CIOControllerSDK.MV_OK != nRet || IntPtr.Zero == handle)
                    {
                        //LOG(m_stSerial.strComName + "Creating the handle failed.Err code:" + Convert.ToString(nRet, 16));

                        return false;
                    }
                    else
                    {
                        CIOControllerSDK.m_hDeviceHandleList[comm_port] = handle;

                    }
                }
                else
                {
                    //LOG("Error. The serial port is open.");
                    return false;
                }

                // 2.ch:打开串口 | en:Connect Serial 
                nRet = CIOControllerSDK.MV_IO_Open_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref m_stSerial);
                if (CIOControllerSDK.MV_OK != nRet)
                {

                    CIOControllerSDK.MV_IO_Close_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port]);
                    CIOControllerSDK.MV_IO_DestroyHandle_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port]);
                    CIOControllerSDK.m_hDeviceHandleList[comm_port] = IntPtr.Zero;

                    return false;
                }
                else
                {

                }

                // 3.ch:获取固件版本信息 | en:Get firmware version information 
                /*nRet = RefreshFirmwareVersion(io_port);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    CIOControllerSDK.MV_IO_Close_CS(CIOControllerSDK.m_hDeviceHandleList[io_parameter[io_port].comm_port]);
                    CIOControllerSDK.MV_IO_DestroyHandle_CS(CIOControllerSDK.m_hDeviceHandleList[io_parameter[io_port].comm_port]);
                    CIOControllerSDK.m_hDeviceHandleList[io_parameter[io_port].comm_port] = IntPtr.Zero;

                    return false;
                }
                else
                {
                    MessageBox.Show("OK1");
                }*/

                //4.ch:加载参数 | en:Loading parameters 

                int inputSelectIndex = 1;

                GetInputSet(inputSelectIndex);

                GetOutputSet(1);


                return true;

            }
            catch (System.Exception ex)
            {
                //LOG("Sending the command failed. Parameters or operations exception occurs.");
                return false;
            }

        }

        // ch:获取输入端口参数设置信息 | en:Get input port parameter settings
        private int GetInputSet(int nPort) // ch:1~8，表示8个输入端口 | en:1 ~ 8, representing 8 input ports 
        {
            int nRet = CIOControllerSDK.MV_OK;
            try
            {
                int nPortFlag = Convert.ToInt32(Math.Pow(2, (double)(nPort - 1)));

                CIOControllerSDK.MV_IO_SET_INPUT stInput = new CIOControllerSDK.MV_IO_SET_INPUT();
                stInput.nPort = Convert.ToUInt32(nPortFlag);
                nRet = CIOControllerSDK.MV_IO_GetPortInputParam_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref stInput);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    //LOG("Getting input port " + nPort.ToString() + " information failed. Error code:" + Convert.ToString(nRet, 16));
                    goto MyExit;
                }

            MyExit:;

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return nRet;
        }

        /// <summary>
        /// ch:获取输出信息 | en:Output port selection changed 
        /// </summary>
        private int GetOutputSet(Int32 nPort)
        {
            int nRet = CIOControllerSDK.MV_OK;
            try
            {
                int nPortFlag = Convert.ToInt32(Math.Pow(2, (double)(nPort - 1)));

                CIOControllerSDK.MV_IO_PNP_TYPE nType = CIOControllerSDK.MV_IO_PNP_TYPE.MV_IO_ENABLE_PNP;
                nRet = CIOControllerSDK.MV_IO_GetPNPEnable_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref nType);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    //LOG("Getting the PNP status information failed. Error code:" + Convert.ToString(nRet, 16));
                }
                else
                {
                    //LOG("The PNP status information is obtained.");
                }

                //ch:获取输出参数 | en:Get output parameters 
                CIOControllerSDK.MV_IO_SET_OUTPUT stOutput = new CIOControllerSDK.MV_IO_SET_OUTPUT();
                stOutput.nPort = Convert.ToUInt32(nPortFlag);
                nRet = CIOControllerSDK.MV_IO_GetPortOutputParam_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref stOutput);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    //LOG("Getting the output port:" + nPort.ToString() + "information failed. Error code:" + Convert.ToString(nRet, 16));
                    goto MyExit;
                }
                else
                {
                    //LOG("The output port " + nPort.ToString() + " information is obtained.");
                }
            MyExit:;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return nRet;
        }

        public void GPIO_WriteBit(ushort BIT, bool LineState)
        {
            try
            {
                int nRet = CIOControllerSDK.MV_OK;

                CIOControllerSDK.MV_IO_SET_OUTPUT stOutput = new CIOControllerSDK.MV_IO_SET_OUTPUT();

                if (BIT == 0)
                {
                    stOutput.nPort = (uint)CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_1;
                }
                else if (BIT == 1)
                {
                    stOutput.nPort = (uint)CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_2;
                }
                else if (BIT == 2)
                {
                    stOutput.nPort = (uint)CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_3;
                }
                else if (BIT == 3)
                {
                    stOutput.nPort = (uint)CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_4;
                }

                stOutput.nType = (uint)CIOControllerSDK.MV_IO_PATTERN_OUT.MV_IO_PATTERN_PWM;
                stOutput.nPulseWidth = UInt32.Parse("1000");
                stOutput.nPulsePeriod = UInt32.Parse("2000");
                stOutput.nDurationTime = UInt32.Parse("2000");

                if (LineState) stOutput.nValidLevel = (uint)CIOControllerSDK.MV_IO_LEVEL.MV_IO_LEVEL_LOW;
                else stOutput.nValidLevel = (uint)CIOControllerSDK.MV_IO_LEVEL.MV_IO_LEVEL_HIGH;

                nRet = CIOControllerSDK.MV_IO_SetOutput_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref stOutput);

                if (CIOControllerSDK.MV_OK != nRet)
                {
                    //LOG("Sending the command of output settings failed. Error code:" + Convert.ToString(nRet, 16));
                    return;
                }
                else
                {
                    //LOG("The command of output settings is sent.");
                }
            }
            catch (System.Exception ex)
            {
                //LOG("Sending the command failed. Parameters or operations exception occurs.");
            }
            finally
            {
            }

        }

        public void GPIO_ReadBit(ref bool[] input_status)
        {
            int nRet = CIOControllerSDK.MV_OK;

            try
            {
                CIOControllerSDK.MV_IO_INPUT_LEVEL stInputLevel = new CIOControllerSDK.MV_IO_INPUT_LEVEL();
                stInputLevel.nPortNumber = 0x0F;
                nRet = CIOControllerSDK.MV_IO_GetInputLevel_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref stInputLevel);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    //LOG("Getting the electrical level status failed.");
                    //goto MyExit;
                }
                else
                {
                    input_status[0] = (0 == stInputLevel.nLevel0) ? false : true;
                    input_status[1] = (0 == stInputLevel.nLevel1) ? false : true;
                    input_status[2] = (0 == stInputLevel.nLevel2) ? false : true;
                    input_status[3] = (0 == stInputLevel.nLevel3) ? false : true;
                    input_status[4] = (0 == stInputLevel.nLevel4) ? false : true;
                    input_status[5] = (0 == stInputLevel.nLevel5) ? false : true;
                    input_status[6] = (0 == stInputLevel.nLevel6) ? false : true;
                    input_status[7] = (0 == stInputLevel.nLevel7) ? false : true;
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void set_light_value(int ch, ushort value)
        {
            try
            {
                int nRet = CIOControllerSDK.MV_OK;
                CIOControllerSDK.MV_IO_LIGHT_PARAM stParam = new CIOControllerSDK.MV_IO_LIGHT_PARAM();

                switch (ch)
                {
                    case 0:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_1);
                            break;
                        }
                    case 1:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_2);
                            break;
                        }
                    case 2:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_3);
                            break;
                        }
                    case 3:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_4);
                            break;
                        }
                    default: break;
                }

                stParam.nLightValue = value;
                stParam.nLightState = (UInt16)CIOControllerSDK.MV_IO_LIGHTSTATE.MV_IO_LIGHTSTATE_ON;
                stParam.nLightEdge = (UInt16)CIOControllerSDK.MV_IO_EDGE.MV_IO_EDGE_RISING;
                stParam.nDurationTime = 0;

                nRet = CIOControllerSDK.MV_IO_SetLightParam_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref stParam);
                if (CIOControllerSDK.MV_OK != nRet)
                {

                }

            }
            catch (Exception)
            {

            }
        }

        public void set_light_on(int ch, bool b_on)
        {
            try
            {
                int nRet = CIOControllerSDK.MV_OK;
                CIOControllerSDK.MV_IO_LIGHT_PARAM stParam = new CIOControllerSDK.MV_IO_LIGHT_PARAM();

                switch (ch)
                {
                    case 0:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_1);
                            break;
                        }
                    case 1:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_2);
                            break;
                        }
                    case 2:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_3);
                            break;
                        }
                    case 3:
                        {
                            stParam.nPortNumber = (Byte)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_4);
                            break;
                        }
                    default: break;
                }
                if (b_on) stParam.nLightState = (UInt16)CIOControllerSDK.MV_IO_LIGHTSTATE.MV_IO_LIGHTSTATE_ON;
                else stParam.nLightState = (UInt16)CIOControllerSDK.MV_IO_LIGHTSTATE.MV_IO_LIGHTSTATE_OFF;

                stParam.nLightEdge = (UInt16)CIOControllerSDK.MV_IO_EDGE.MV_IO_EDGE_RISING;
                stParam.nDurationTime = 0;

                nRet = CIOControllerSDK.MV_IO_SetLightParam_CS(CIOControllerSDK.m_hDeviceHandleList[comm_port], ref stParam);
                if (CIOControllerSDK.MV_OK != nRet)
                {

                }

            }
            catch (Exception)
            {

            }
        }

    }
}
