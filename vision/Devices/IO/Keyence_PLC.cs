using HslCommunication;
using HslCommunication.Profinet.Keyence;
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace vision
{
    class Keyence_PLC
    {

        private static Keyence_PLC _instance = null;
        public static Keyence_PLC GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Keyence_PLC();
                }
                return _instance;
            }
        }

        public bool connection { get; set; }

        Socket socket;
        byte[] arrRecvmsg = new byte[1024];

        int mc_type { get; set; }   //0:ASCII  1: 二进制

        //KeyenceMcNet keyenceMC;

        KeyenceMcNet keyenceMC;
        KeyenceMcAsciiNet keyenceMC_ASCII;
        //KeyenceNanoSerialOverTcp keyenceNano;

        //初始化以太网连接
        public bool init_plc(string IP_Address, int port, int type)
        {
            bool flag = true;

            mc_type = type;

            if (type == 0)
            {
                //ASCII
                keyenceMC_ASCII = new KeyenceMcAsciiNet(IP_Address, port);

                OperateResult connect = keyenceMC_ASCII.ConnectServer();

                if (!connect.IsSuccess) flag = false;
                else flag = true;
            }
            else
            {
                //二进制
                keyenceMC = new KeyenceMcNet(IP_Address, port);
                OperateResult connect = keyenceMC.ConnectServer();

                if (!connect.IsSuccess) flag = false;
                else flag = true;

            }

            this.connection = flag;

            return flag;

            //等待连接
            /*IPAddress ip = IPAddress.Parse(IP_Address);
            try
            {
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                socket.Connect(ip, port);

                connection = true;

                return true;
            }
            catch (Exception)
            {
                connection = false;
                return false;
            }*/

        }

        public bool Close_PLC()
        {
            try
            {
                if (connection)
                {
                    if (mc_type == 0) keyenceMC_ASCII.ConnectClose();
                    else keyenceMC.ConnectClose();

                    this.connection = false;
                }


                //socket.Close();

                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        public bool read_dms(string address, ushort count, ref short[] r_dm_data)
        {
            if (!connection) return false;
            try
            {
                OperateResult<short[]> read = new OperateResult<short[]>();

                if (mc_type == 0) read = keyenceMC_ASCII.ReadInt16(address, count);
                else read = keyenceMC.ReadInt16(address, count);

                if (read.IsSuccess)
                {
                    for (int i = 0; i < count; i++) r_dm_data[i] = read.Content[i];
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

        public bool read_dm(string address, ref short r_dm_data)
        {
            if (!connection) return false;

            try
            {
                OperateResult<short> read = new OperateResult<short>();

                if (mc_type == 0) read = keyenceMC_ASCII.ReadInt16(address);
                else read = keyenceMC.ReadInt16(address);

                if (read.IsSuccess)
                {
                    r_dm_data = read.Content;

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

        public bool write_dms(string address, int[] w_dm_data)
        {
            try
            {
                if (connection)
                {
                    if (mc_type == 0) keyenceMC_ASCII.Write(address, w_dm_data);
                    else keyenceMC.Write(address, w_dm_data);

                }

                return true;

            }
            catch (Exception)
            {

                return false;
            }
        }
        public bool write_dms(string address, short[] w_dm_data)
        {
            try
            {
                if (connection)
                {
                    if (mc_type == 0) keyenceMC_ASCII.Write(address, w_dm_data);
                    else keyenceMC.Write(address, w_dm_data);

                }

                return true;

            }
            catch (Exception)
            {

                return false;
            }
        }

        public bool write_dm(string address, int w_dm_data)
        {
            try
            {
                if (connection)
                {
                    if (mc_type == 0) keyenceMC_ASCII.Write(address, w_dm_data);
                    else keyenceMC.Write(address, w_dm_data);
                }

                return true;

            }
            catch (Exception)
            {

                return false;
            }
        }

        public bool write_dm(string address, short w_dm_data)
        {
            try
            {
                if (connection)
                {
                    if (mc_type == 0) keyenceMC_ASCII.Write(address, w_dm_data);
                    else keyenceMC.Write(address, w_dm_data);
                }

                return true;

            }
            catch (Exception)
            {

                return false;
            }
        }

        //读取数据RD指令
        public bool read_dm(string address, int count, ref int[] r_dm_data)
        {
            try
            {
                string r_ss = "";
                string data = "";
                string[] row_data = new string[2];

                //.U:16位无符号类型
                string ss = "RDS DM" + address + ".U " + count.ToString() + "\r\n";

                send_socket(ref socket, ss);

                Thread.Sleep(5);

                read_socket(ref socket, ref r_ss);

                //索引数据
                data = r_ss.Substring(0, r_ss.Length - 2);
                row_data = data.Split(' ');

                for (int i = 0; i < count; i++) r_dm_data[i] = Convert.ToInt32(row_data[i]);

                return true;


            }
            catch (Exception)
            {
                return false;
            }
        }

        //写入数据WD指令
        public bool write_dm(string address, int count, int[] w_dm_data)   //DM150 ~ DM167
        {
            try
            {
                string r_ss = "";

                //.U:16位无符号类型
                //string ss = "WRS DM" + address + ".U 20 " + combination_plc_data() + "\r\n";
                string ss = "WRS DM" + address + ".U " + count.ToString() + " " + combination_plc_data(count, w_dm_data) + "\r\n";
                send_socket(ref socket, ss);

                Thread.Sleep(5);
                read_socket(ref socket, ref r_ss);

                if (r_ss == "OK\r\n") return true;
                else return false;

                //return true;


            }
            catch (Exception)
            {
                return false;
            }
        }

        //组和数据
        private string combination_plc_data(int count, int[] w_dm_data)
        {
            string data = "";

            try
            {

                data = "";
                for (int i = 0; i < count; i++)
                {
                    data += w_dm_data[i].ToString() + " ";
                }

                data = data.Substring(0, data.Length - 1);
            }
            catch (Exception)
            {
            }

            return data;
        }

        //发送通讯指令
        private bool send_socket(ref Socket socket, string send_data)
        {
            try
            {
                byte[] send = Encoding.ASCII.GetBytes(send_data);
                socket.Send(send);

                return true;

            }
            catch (System.Exception ex)
            {
                return false;
            }

        }

        //读取通讯反馈指令
        public void read_socket(ref Socket socket, ref string in_str)
        {
            try
            {
                in_str = "";

                int length = socket.Receive(arrRecvmsg, arrRecvmsg.Length, 0);//从客户端接受信息

                in_str = Encoding.UTF8.GetString(arrRecvmsg, 0, length);

            }
            catch (System.Exception ex)
            {

            }

        }

    }
}
