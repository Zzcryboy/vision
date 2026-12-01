using HslCommunication.ModBus;
using Modbus.Data;
using Modbus.Device;
using Modbus.Utility;
using System;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace vision
{
    class modbus
    {
        private static modbus _instance = null;
        public static modbus GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new modbus();
                }
                return _instance;
            }
        }


        bool modbus_connect;
        bool Is_connect { get => modbus_connect; }   //获取连接状态

        ModbusTcpNet busTcpClient;
        ModbusRtu rtuTcpClient;

        ModbusTcpServer busTcpServer;   //服务器
        ModbusTcpSlave slave;  //mosbud从机模式

        private Parity get_comm_parity(int in_parity)
        {

            switch (in_parity)
            {
                case 0:
                    {
                        return Parity.None;
                    }
                case 1:
                    {
                        return Parity.Odd;
                    }
                case 2:
                    {
                        return Parity.Even;
                    }
                default: return Parity.None;
            }


        }

        private int get_data_bit(int data_bit)
        {
            switch (data_bit)
            {
                case 0:  //无
                    {
                        return 6;
                    }
                case 1:  //奇校验
                    {
                        return 7;

                    }
                case 2:  //偶校验
                    {
                        return 8;
                    }
                default:
                    {
                        return 8;
                    }
            }
        }
        private StopBits get_StopBits(int m_StopBits)
        {

            switch (m_StopBits)
            {
                case 0:
                    {
                        return StopBits.One;
                    }
                case 1:
                    {
                        return StopBits.OnePointFive;
                    }
                case 2:
                    {
                        return StopBits.Two;
                    }
                default: return StopBits.One;
            }

        }

        //TCP/IP
        public bool init_modbus(string IP_Address, int port)
        {
            try
            {
                busTcpClient = new ModbusTcpNet(IP_Address, port, 0x01);   // 站号1
                HslCommunication.OperateResult connection = busTcpClient.ConnectServer();

                if (connection.IsSuccess)
                {
                    busTcpClient.IsStringReverse = true;  //字符串颠倒
                    busTcpClient.DataFormat = HslCommunication.Core.DataFormat.CDAB;
                    modbus_connect = true;

                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                return false;
            }
        }


        public void close_port_tcp()
        {
            try
            {
                if (Is_connect) busTcpClient.ConnectClose();
            }
            catch (Exception)
            {

            }

        }

        //读取线圈数据
        public bool modbus_read_coil(string start_address, ref bool b_r_data)
        {
            try
            {
                //总共需要读取M100~M140
                b_r_data = busTcpClient.ReadBool(start_address).Content;   // 读取线圈100的通断

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool modbus_read_coils(string start_address, ushort length, ref bool[] b_r_data)
        {
            try
            {
                //总共需要读取M100~M140
                HslCommunication.OperateResult<bool[]> read = busTcpClient.ReadBool(start_address, length);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < length; i++) b_r_data[i] = read.Content[i];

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

        //读取寄存器16位
        public bool modbus_read_register(string start_address, ref short short_data)
        {
            try
            {
                // 读取寄存器100的short值
                short_data = busTcpClient.ReadInt16(start_address).Content;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        //读取寄存器32位
        public bool modbus_read_register(string start_address, ref int int_data)
        {
            try
            {
                //读取寄存器100的short值
                int_data = busTcpClient.ReadInt32(start_address).Content;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //读取寄存器16位
        public bool modbus_read_registers(string start_address, ushort length, ref short[] d_r_data)
        {
            try
            {
                HslCommunication.OperateResult<byte[]> read = busTcpClient.Read(start_address, (ushort)(length * 2));

                if (read.IsSuccess)
                {
                    for (int i = 0; i < length; i++)
                    {
                        d_r_data[i] = busTcpClient.ByteTransform.TransInt16(read.Content, i * 2);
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
                return false;

            }

        }

        //读取寄存器32位
        public bool modbus_read_registers(string start_address, ushort length, ref int[] d_r_data)
        {
            try
            {
                HslCommunication.OperateResult<byte[]> read = busTcpClient.Read(start_address, (ushort)(length * 4));

                if (read.IsSuccess)
                {
                    for (int i = 0; i < length; i++)
                    {
                        d_r_data[i] = busTcpClient.ByteTransform.TransInt32(read.Content, i * 4);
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
                return false;

            }

        }

        public bool modbus_write_coil(string start_address, bool local_b_write_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, local_b_write_data);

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
        public bool modbus_write_coils(string start_address, bool[] local_b_write_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, local_b_write_data);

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
        public bool modbus_write_register(string start_address, short d_w_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, d_w_data);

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
        public bool modbus_write_register(string start_address, int d_w_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, d_w_data);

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
        public bool modbus_write_registers(string start_address, short[] d_w_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, d_w_data);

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
        public bool modbus_write_registers(string start_address, int[] d_w_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, d_w_data);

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

        public bool modbus_write_register(string start_address, string s_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, s_data);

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

        public bool modbus_write_string(string start_address, string s_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpClient.Write(start_address, s_data);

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


        public bool modbus_read_string(string start_address, ref string s_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult<string> read = busTcpClient.ReadString(start_address, 20);

                if (read.IsSuccess)
                {
                    s_data = read.Content;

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

        public bool get_connectin_state()
        {
            //return modbusClient.Connected;

            return true;
        }

        /**************************MODBUS 从站方式***********************************************************************************/
        public bool init_modbus_slave(int port)
        {
            try
            {
                busTcpServer = new ModbusTcpServer();    // 实例化对象
                busTcpServer.DataFormat = HslCommunication.Core.DataFormat.ABCD;
                busTcpServer.IsStringReverse = false;
                busTcpServer.ServerStart(port);

                return true;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                return false;
            }
        }

        public void close_modbus_slave()
        {
            try
            {
                busTcpServer.ServerClose();
            }
            catch (Exception)
            {

            }
        }

        //读取寄存器16位
        public bool modbus_read_register_slave(string start_address, ref short short_data)
        {
            try
            {
                // 读取寄存器100的short值
                short_data = busTcpServer.ReadInt16(start_address).Content;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool modbus_read_register_slave(string start_address, ushort length, ref short[] r_data)
        {
            try
            {
                HslCommunication.OperateResult<byte[]> read = busTcpServer.Read(start_address, (ushort)(length * 2));

                if (read.IsSuccess)
                {
                    for (int i = 0; i < length; i++)
                    {
                        r_data[i] = busTcpServer.ByteTransform.TransInt16(read.Content, i * 2);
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
        public bool modbus_read_register_slave(string start_address, ushort length, ref int[] r_data)
        {
            try
            {
                HslCommunication.OperateResult<byte[]> read = busTcpServer.Read(start_address, (ushort)(length * 4));

                if (read.IsSuccess)
                {
                    for (int i = 0; i < length; i++)
                    {
                        r_data[i] = busTcpServer.ByteTransform.TransInt32(read.Content, i * 4);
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
                return false;

            }
        }

        public bool modbus_write_registers_slave(string start_address, short d_w_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpServer.Write(start_address, d_w_data);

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

        public bool modbus_write_registers_slave(string start_address, int d_w_data)
        {
            try
            {

                //写入M200~M219
                HslCommunication.OperateResult write = busTcpServer.Write(start_address, d_w_data);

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


        public bool modbus_write_registers_slave(string start_address, short[] d_w_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpServer.Write(start_address, d_w_data);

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

        public bool modbus_write_registers_slave(string start_address, int[] d_w_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = busTcpServer.Write(start_address, d_w_data);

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

        /**************************MODBUS 485方式***********************************************************************************/
        //串口modbus RTU方式
        public bool init_modbus_serial(string COMM, int baudrate, int p_Parity, int databits, int m_StopBits)
        {
            try
            {
                if (rtuTcpClient != null)
                {
                    if (rtuTcpClient.IsOpen()) rtuTcpClient.Close();
                }


                rtuTcpClient = new ModbusRtu();

                rtuTcpClient.SerialPortInni(sp =>
                {
                    sp.PortName = COMM;
                    sp.BaudRate = baudrate;
                    sp.DataBits = get_data_bit(databits);
                    sp.StopBits = get_StopBits(m_StopBits);
                    sp.Parity = get_comm_parity(p_Parity);
                });

                rtuTcpClient.Open(); // 打开

                modbus_connect = true;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

        }

        public void close_port_serial()
        {
            try
            {
                if (Is_connect)
                {
                    if (rtuTcpClient.IsOpen()) rtuTcpClient.Close();
                }
            }
            catch (Exception)
            {

            }

        }

        public bool modbus_read_discrete_rtu(string start_address, ushort length, ref bool[] b_r_data)
        {
            try
            {
                //总共需要读取M100~M140
                HslCommunication.OperateResult<bool[]> read = rtuTcpClient.ReadDiscrete(start_address, length);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < length; i++) b_r_data[i] = read.Content[i];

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

        public bool modbus_write_coil_rtu(string start_address, bool b_state)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = rtuTcpClient.Write(start_address, b_state);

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

        public bool modbus_write_coils_rtu(string start_address, bool[] local_b_write_data)
        {
            try
            {
                //写入M200~M219
                HslCommunication.OperateResult write = rtuTcpClient.Write(start_address, local_b_write_data);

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
