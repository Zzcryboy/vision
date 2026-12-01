using HslCommunication;
using HslCommunication.Robot.YASKAWA;
using System;
using System.Windows;

namespace vision
{

    //汇川机器人通讯

    class Yaskawa
    {
        private static Yaskawa _instance = null;
        public static Yaskawa GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Yaskawa();
                }
                return _instance;
            }
        }

        public bool connection { get; set; }

        private YRC1000TcpNet YRC1000Tcp = null;

        public bool init_yaskawa(string IP_Address, int port)
        {
            connection = false;
            YRC1000Tcp?.ConnectClose();
            YRC1000Tcp = new YRC1000TcpNet(IP_Address, port);

            try
            {
                OperateResult connect = YRC1000Tcp.ConnectServer();
                if (connect.IsSuccess)
                {
                    connection = true;

                    return true;
                }
                else
                {

                    MessageBox.Show("机器人连接失败！");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

        }

        public void close_yaskawa()
        {
            if (connection) YRC1000Tcp.ConnectClose();
        }


        public bool read_data(string address, ref string r_data)
        {
            try
            {
                if (!connection) return false;

                OperateResult<string> read = YRC1000Tcp.ReadString(address);
                if (read.IsSuccess)
                {
                    r_data = read.Content;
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

        public bool write_data(string address, string value)
        {
            try
            {
                if (!connection) return false;

                OperateResult write = YRC1000Tcp.Write(address, value);
                if (write.IsSuccess)
                {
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


    }
}
