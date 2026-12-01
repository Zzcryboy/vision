using System;
using HslCommunication.Profinet.Siemens;
using HslCommunication;
using System.Windows;

namespace vision
{
    internal class Siemens
    {
        private static Siemens _instance = null;
        public static Siemens GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Siemens();
                }
                return _instance;
            }
        }

        public bool connection { get; set; }

        private SiemensS7Net siemensTcpNet = null;

        public bool init_plc(string IP_Address, int port)
        {
            try
            {
                siemensTcpNet = new SiemensS7Net(SiemensPLCS.S1200);

                siemensTcpNet.IpAddress = IP_Address;
                siemensTcpNet.Port = port;

                //siemensTcpNet.ConnectionType = 1;
                //siemensTcpNet.LocalTSAP = 258;

                OperateResult connect = siemensTcpNet.ConnectServer();
                if (connect.IsSuccess)
                {
                    connection = true;
                }
                else
                {
                    connection = false;
                }

                return connection;
            }
            catch (Exception)
            {
                connection = false;
                return false;
            }

        }

        public void close_plc()
        {
            if (!connection) return;

            siemensTcpNet.ConnectClose();
        }

        public bool read_registers(string start_address, ushort length, ref short[] r_data)
        {
            try
            {
                if (!connection) return false;

                OperateResult<byte[]> read = siemensTcpNet.Read(start_address, length);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < length / 2; i++)
                    {
                        r_data[i] = siemensTcpNet.ByteTransform.TransInt16(read.Content, i * 2);
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return false;



            }
        }

        public bool write_register(string start_address, short d_w_data)
        {
            try
            {
                if (!connection) return false;

                OperateResult write = siemensTcpNet.Write(start_address, d_w_data);

                if (write.IsSuccess)
                {
                    // 写入成功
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

        public bool write_registers(string start_address, short[] d_w_data)
        {
            try
            {
                //写入M200~M219
                OperateResult write = siemensTcpNet.Write(start_address, d_w_data);

                if (write.IsSuccess)
                {
                    // 写入成功
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }

    }
}
