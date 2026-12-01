using System;
using OmronFinsTCP.Net;
using HslCommunication.Profinet.Omron;
using HslCommunication;

namespace vision
{
    class Omron_Fins
    {

        private static Omron_Fins _instance = null;
        public static Omron_Fins GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Omron_Fins();
                }
                return _instance;
            }
        }

        public bool connection { get; set; }

        EtherNetPLC finsClient = new EtherNetPLC();

        //HSL DLL
        OmronFinsUdp finsUdp_Handle;
        OmronFinsNet finsUdp_Handle_tcp;
     
        //TCP/IP
        public bool init_fins(string IP_Address, short port)
        {
            try
            {
                short r_;

                r_ = finsClient.Link(IP_Address, port, 1000);

                if (r_ == -1) return false;
                else return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool close_fins()
        {
            try
            {
                finsClient.Close();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool fins_read_words(short ch, short count, ref short[] r_data)
        {
            try
            {
                finsClient.ReadWords(PlcMemory.DM, ch, count, out r_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool fins_write_words(short ch, short count, short[] w_data)
        {
            try
            {
                finsClient.WriteWords(PlcMemory.DM, ch, count, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /*************************************FINS TCP模式****************************************************************/
        public bool init_fins_tcp(string IP_Address, int port)
        {
            try
            {
                //finsudp_handle.DA1 = 0x0A;   //DA1:目标节点号；对于以太网来说，即该网络IP地址最后一位的值   PLC
                //finsudp_handle.DA2 = 0x00;   //目标单元号；对于CPU来说，固定为00;
                //finsudp_handle.SA1 = 0x05;   //源节点号；IP地址最后一位的值；  PC
                //finsudp_handle.SA2 = 0x00;   //源单元号：可设置为与目标单元号相同；

                finsUdp_Handle_tcp = new OmronFinsNet(IP_Address, port);
                connection = true;

                return true;

            }
            catch (Exception)
            {
                connection = false;

                return false;
            }
        }

        public bool close_fins_tcp()
        {
            try
            {
                finsUdp_Handle_tcp.ConnectClose();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool fins_tcp_read_data(string address, ushort count, ref bool[] w_data)
        {
            try
            {
                OperateResult<bool[]> read = finsUdp_Handle_tcp.ReadBool(address, count);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < count; i++)
                    {
                        w_data[i] = read.Content[i];
                    }

                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_tcp_read_data(string address, ref short int16_value)
        {
            try
            {
                OperateResult<short> read = finsUdp_Handle_tcp.ReadInt16(address);

                if (read.IsSuccess)
                {
                    int16_value = read.Content;

                    return true;
                }
                else return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_tcp_read_data(string address, ushort count, ref short[] r_data)
        {
            try
            {
                OperateResult<short[]> read = finsUdp_Handle_tcp.ReadInt16(address, count);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < count; i++)
                    {
                        r_data[i] = read.Content[i];
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_tcp_read_data(string address, ushort count, ref int[] r_data)
        {
            try
            {
                OperateResult<int[]> read = finsUdp_Handle_tcp.ReadInt32(address, count);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < count; i++)
                    {
                        r_data[i] = read.Content[i];
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_tcp_write_data(string address, short w_data)
        {
            try
            {
                finsUdp_Handle_tcp.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_tcp_write_data(string address, short[] w_data)
        {
            try
            {
                finsUdp_Handle_tcp.Write(address, w_data);
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }
        public bool fins_tcp_write_data(string address, bool[] w_data)
        {
            try
            {
                finsUdp_Handle_tcp.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }
        public bool fins_tcp_write_data(string address, int w_data)
        {
            try
            {
                finsUdp_Handle_tcp.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_tcp_write_data(string address, int[] w_data)
        {
            try
            {
                finsUdp_Handle_tcp.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /*************************************FINS UDP模式****************************************************************/
        public bool init_fins_udp(string IP_Address, int port)
        {
            try
            {
                //finsudp_handle.DA1 = 0x0A;   //DA1:目标节点号；对于以太网来说，即该网络IP地址最后一位的值   PLC
                //finsudp_handle.DA2 = 0x00;   //目标单元号；对于CPU来说，固定为00;
                //finsudp_handle.SA1 = 0x05;   //源节点号；IP地址最后一位的值；  PC
                //finsudp_handle.SA2 = 0x00;   //源单元号：可设置为与目标单元号相同；

                finsUdp_Handle = new OmronFinsUdp(IP_Address, port);


                connection = true;

                /*if (finsClient_udp.Link(IP_Address, port) == 1)
                {
                    return true;
                }
                else return false;*/

                return true;

            }
            catch (Exception)
            {
                connection = false;

                return false;
            }
        }

        public bool close_fins_udp()
        {
            try
            {
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool fins_udp_read_data(string address, ushort count, ref bool[] w_data)
        {
            try
            {
                OperateResult<bool[]> read = finsUdp_Handle.ReadBool(address, count);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < count; i++)
                    {
                        w_data[i] = read.Content[i];
                    }

                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_udp_read_data(string address, ref short int16_value)
        {
            try
            {
                OperateResult<short> read = finsUdp_Handle.ReadInt16(address);

                if (read.IsSuccess)
                {
                    int16_value = read.Content;

                    return true;
                }
                else return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_udp_read_data(string address, ushort count, ref short[] r_data)
        {
            try
            {
                OperateResult<short[]> read = finsUdp_Handle.ReadInt16(address, count);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < count; i++)
                    {
                        r_data[i] = read.Content[i];
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_udp_read_data(string address, ushort count, ref int[] r_data)
        {
            try
            {
                OperateResult<int[]> read = finsUdp_Handle.ReadInt32(address, count);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < count; i++)
                    {
                        r_data[i] = read.Content[i];
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_udp_write_data(string address, short w_data)
        {
            try
            {
                finsUdp_Handle.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_udp_write_data(string address, short[] w_data)
        {
            try
            {
                finsUdp_Handle.Write(address, w_data);
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }
        public bool fins_udp_write_data(string address, bool[] w_data)
        {
            try
            {
                finsUdp_Handle.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }
        public bool fins_udp_write_data(string address, int w_data)
        {
            try
            {
                finsUdp_Handle.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool fins_udp_write_data(string address, int[] w_data)
        {
            try
            {
                finsUdp_Handle.Write(address, w_data);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
