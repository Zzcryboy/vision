using HslCommunication;
using HslCommunication.Profinet.Melsec;
using System;

namespace vision
{
    class Mitsubishi
    {

        private static Mitsubishi _instance = null;
        public static Mitsubishi GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Mitsubishi();
                }
                return _instance;
            }
        }

        public bool connection { get; set; }

        int mc_type { get; set; }   //0:A-1E  1: 二进制

        MelsecMcNet MelsecMc;
        MelsecMcAsciiNet MelsecMc_ascii;
        MelsecA1ENet Melsec_A1_E;
        MelsecA1ENet/*MelsecA1EAsciiNet*/ Melsec_A1_E_ascii;     //需要高版本HSL
        public bool init_ethernet_mc(string IP_Address, int port, int type)
        {
            bool flag = true;

            try
            {
                mc_type = type;

                if (type == 0)  //MC ASCII
                {
                    MelsecMc_ascii = new MelsecMcAsciiNet(IP_Address, port);

                    OperateResult connect = MelsecMc_ascii.ConnectServer();
                    if (!connect.IsSuccess) flag = false;
                    else flag = true;
                }
                else if (type == 1) //MC 二进制
                {
                    MelsecMc = new MelsecMcNet(IP_Address, port);

                    OperateResult connect = MelsecMc.ConnectServer();
                    if (!connect.IsSuccess) flag = false;
                    else flag = true;

                }
                else if (type == 2)   //A-1E ASCII
                {
                    Melsec_A1_E_ascii = new MelsecA1ENet();
                    Melsec_A1_E_ascii.IpAddress = IP_Address;
                    Melsec_A1_E_ascii.Port = port;

                    OperateResult connect = Melsec_A1_E_ascii.ConnectServer();

                    if (!connect.IsSuccess) flag = false;
                    else flag = true;
                }
                else if (type == 3)  //A-1E 二进制
                {
                    Melsec_A1_E = new MelsecA1ENet();
                    Melsec_A1_E.IpAddress = IP_Address;
                    Melsec_A1_E.Port = port;

                    OperateResult connect = Melsec_A1_E.ConnectServer();

                    if (!connect.IsSuccess) flag = false;
                    else flag = true;
                }

            }
            catch (Exception)
            {
                flag = false;

            }

            this.connection = flag;

            return flag;
        }

        public void close_ethernet_mc()
        {
            try
            {
                if (connection)
                {
                    if (mc_type == 0) MelsecMc_ascii.ConnectClose();
                    else if (mc_type == 1) MelsecMc.ConnectClose();
                    else if (mc_type == 2) Melsec_A1_E_ascii.ConnectClose();
                    else if (mc_type == 3) Melsec_A1_E.ConnectClose();

                    this.connection = false;
                }


            }
            catch (Exception)
            {


            }
        }

        public bool read_dms(string address, ushort count, ref short[] r_dm_data)
        {
            if (!connection) return false;

            try
            {


                OperateResult<short[]> read = new OperateResult<short[]>();

                if (mc_type == 0) read = MelsecMc_ascii.ReadInt16(address, count);
                else if (mc_type == 1) read = MelsecMc.ReadInt16(address, count);
                else if (mc_type == 2) read = Melsec_A1_E_ascii.ReadInt16(address, count);
                else if (mc_type == 3) read = Melsec_A1_E.ReadInt16(address, count);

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

                if (mc_type == 0) read = MelsecMc_ascii.ReadInt16(address);
                else if (mc_type == 1) read = MelsecMc.ReadInt16(address);
                else if (mc_type == 2) read = Melsec_A1_E_ascii.ReadInt16(address);
                else if (mc_type == 3) read = Melsec_A1_E.ReadInt16(address);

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
                    if (mc_type == 0) MelsecMc_ascii.Write(address, w_dm_data);
                    else if (mc_type == 1) MelsecMc.Write(address, w_dm_data);
                    else if (mc_type == 2) Melsec_A1_E_ascii.Write(address, w_dm_data);
                    else if (mc_type == 3) Melsec_A1_E.Write(address, w_dm_data);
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
                    if (mc_type == 0) MelsecMc_ascii.Write(address, w_dm_data);
                    else if (mc_type == 1) MelsecMc.Write(address, w_dm_data);
                    else if (mc_type == 2) Melsec_A1_E_ascii.Write(address, w_dm_data);
                    else if (mc_type == 3) Melsec_A1_E.Write(address, w_dm_data);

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
                    if (mc_type == 0) MelsecMc_ascii.Write(address, w_dm_data);
                    else if (mc_type == 1) MelsecMc.Write(address, w_dm_data);
                    else if (mc_type == 2) Melsec_A1_E_ascii.Write(address, w_dm_data);
                    else if (mc_type == 3) Melsec_A1_E.Write(address, w_dm_data);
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
                    if (mc_type == 0) MelsecMc_ascii.Write(address, w_dm_data);
                    else if (mc_type == 1) MelsecMc.Write(address, w_dm_data);
                    else if (mc_type == 2) Melsec_A1_E_ascii.Write(address, w_dm_data);
                    else if (mc_type == 3) Melsec_A1_E.Write(address, w_dm_data);
                }

                return true;

            }
            catch (Exception)
            {

                return false;
            }
        }

    }
}
