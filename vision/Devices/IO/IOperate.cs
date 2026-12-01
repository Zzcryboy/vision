using csENC7480;
using csIOC0640;
using Microsoft.Office.Interop.Excel;
using MultiCardCS;
using NPOI.SS.UserModel;
using NsIOControllerSDK;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using vision.Service;
using vision.Utils;

namespace vision
{
    class IOperate
    {

        private static IOperate _instance = null;
        public static IOperate GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new IOperate();
                }
                return _instance;
            }
        }
        public class IO_PARAMETER
        {
            //IO
            public int io_apply { get; set; } = 0;
            public int io_type { get; set; } = 0;
            public int motion_type { get; set; } = 0;
            public int signal_type { get; set; } = 0;
            public int pulse_width { get; set; } = 100;
            public int io_control_mode { get; set; } = 0;
            public int ready_source { get; set; } = 0;
            public int pro_source { get; set; } = 0;

            //适应多相机选择
            public int[] trigger_source = new int[6];
            public int[] ok_source = new int[6];
            public int[] ng_source = new int[6];
            public int[] eoc_source = new int[6];

            //RS232
            public int rs232_apply { get; set; } = 0;
            public int comm_port { get; set; } = 0;
            public int comm_baud_rate { get; set; } = 0;
            public int comm_parity { get; set; } = 0;
            public int comm_data_bit { get; set; } = 0;
            public int comm_stop_bit { get; set; } = 0;
            public int comm_protocol { get; set; } = 0;
            public int ethernet_apply { get; set; } = 0;

            //Ethernet
            public int ethernet_mode { get; set; } = 0;
            public int ethernet_add_enter { get; set; } = 0;
            public int ethernet_port { get; set; } = 502;
            public int ethernet_protocol { get; set; } = 0;
            public int ethernet_protocol_type { get; set; } = 0;
            public string ethernet_ip_address { get; set; } = "127.0.0.1";


        };


        [DllImport("AC6652.DLL")]
        public static extern IntPtr AC6652_OpenDevice(Int32 dev_num);

        [DllImport("AC6652.DLL")]
        public static extern Int32 AC6652_DI(IntPtr hDevice, Int32 ionum);

        [DllImport("AC6652.DLL")]
        public static extern Int32 AC6652_DO(IntPtr hDevice, Int32 ionum, Int32 iodata);

        [DllImport("AC6652.DLL")]
        public static extern IntPtr AC6652_CloseDevice(IntPtr hHandle);
        IntPtr hDevice;

        //DLL 模块PCI1761
        [DllImport("ADVAPI.dll")]
        public static extern void open_device();
        [DllImport("ADVAPI.dll")]
        public static extern void init_device();
        [DllImport("ADVAPI.dll")]
        public static extern void write_bit(int Channel, ushort BIT, bool LineState);
        [DllImport("ADVAPI.dll")]
        public static extern void write_byte(int Channel, ushort InputByte);
        [DllImport("ADVAPI.dll")]
        public static extern void read_inputbit(byte[] SignalState);
        [DllImport("ADVAPI.dll")]
        public static extern void close_device();

        public List<IO_PARAMETER> io_parameter = new List<IO_PARAMETER>();

        SerialPort serial_port = new SerialPort();
        Data_Operate data_operate = new Data_Operate();
        FileOperate FileOP = new FileOperate();

        CIOControllerSDK.MV_IO_SERIAL m_stSerial = new CIOControllerSDK.MV_IO_SERIAL();

        StringBuilder builder = new StringBuilder();//避免在事件处理方法中反复的创建，定义到外面。  
        string serial_receive = "";



        /**********************************IO通讯方式********************************************************/
        public void _init()
        {
            //读取IO信息
            for (int i = 0; i < Memery_Operate.io_configure_no; i++)   //现在可以配置两个IO端口
            {
                IO_PARAMETER local_parameter = new IO_PARAMETER();
                io_parameter.Add(local_parameter);   //init

                read_io_parameter(i);
                read_rs232_parameter(i);
                read_ethernet_parameter(i);
            }

        }

        private void read_io_parameter(int configure_port)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                string FileName = "io_parameter_port" + (configure_port + 1).ToString() + ".xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    var node_io_parameter = root_xele.Element("io_parameter");
                    if (node_io_parameter.Element("io_apply") != null) io_parameter[configure_port].io_apply = Convert.ToInt16(node_io_parameter.Element("io_apply").Value);
                    if (node_io_parameter.Element("io_type") != null) io_parameter[configure_port].io_type = Convert.ToInt16(node_io_parameter.Element("io_type").Value);
                    if (node_io_parameter.Element("motion_type") != null) io_parameter[configure_port].motion_type = Convert.ToInt16(node_io_parameter.Element("motion_type").Value);
                    if (node_io_parameter.Element("signal_type") != null) io_parameter[configure_port].signal_type = Convert.ToInt16(node_io_parameter.Element("signal_type").Value);
                    if (node_io_parameter.Element("pulse_width") != null) io_parameter[configure_port].pulse_width = Convert.ToInt16(node_io_parameter.Element("pulse_width").Value);
                    if (node_io_parameter.Element("io_control_mode") != null) io_parameter[configure_port].io_control_mode = Convert.ToInt16(node_io_parameter.Element("io_control_mode").Value);
                    if (node_io_parameter.Element("ready_source") != null) io_parameter[configure_port].ready_source = Convert.ToInt16(node_io_parameter.Element("ready_source").Value);
                    if (node_io_parameter.Element("pro_source") != null) io_parameter[configure_port].pro_source = Convert.ToInt16(node_io_parameter.Element("pro_source").Value);

                    //获取每一个相机的配置参数信息
                    var node_cam_source = node_io_parameter.Element("cam_source");
                    for (int i = 0; i < 6; i++)
                    {
                        var node_cam = node_cam_source.Element("cam" + (i + 1).ToString());

                        if (node_cam.Element("trigger_source") != null) io_parameter[configure_port].trigger_source[i] = Convert.ToInt16(node_cam.Element("trigger_source").Value);
                        if (node_cam.Element("ok_source") != null) io_parameter[configure_port].ok_source[i] = Convert.ToInt16(node_cam.Element("ok_source").Value);
                        if (node_cam.Element("ng_source") != null) io_parameter[configure_port].ng_source[i] = Convert.ToInt16(node_cam.Element("ng_source").Value);
                        if (node_cam.Element("eoc_source") != null) io_parameter[configure_port].eoc_source[i] = Convert.ToInt16(node_cam.Element("eoc_source").Value);
                    }
                }
            }
            catch (Exception)
            {


            }
        }

        private void read_rs232_parameter(int configure_port)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                string FileName = "rs232_parameter_port" + (configure_port + 1).ToString() + ".xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    //RS232参数
                    var node_rs232_parameter = root_xele.Element("rs232_parameter");
                    if (node_rs232_parameter.Element("rs232_apply") != null) io_parameter[configure_port].rs232_apply = Convert.ToInt16(node_rs232_parameter.Element("rs232_apply").Value);
                    if (node_rs232_parameter.Element("comm_protocol") != null) io_parameter[configure_port].comm_protocol = Convert.ToInt16(node_rs232_parameter.Element("comm_protocol").Value);
                    if (node_rs232_parameter.Element("comm_port") != null) io_parameter[configure_port].comm_port = Convert.ToInt16(node_rs232_parameter.Element("comm_port").Value);
                    if (node_rs232_parameter.Element("comm_baud_rate") != null) io_parameter[configure_port].comm_baud_rate = Convert.ToInt16(node_rs232_parameter.Element("comm_baud_rate").Value);
                    if (node_rs232_parameter.Element("comm_parity") != null) io_parameter[configure_port].comm_parity = Convert.ToInt16(node_rs232_parameter.Element("comm_parity").Value);
                    if (node_rs232_parameter.Element("comm_data_bit") != null) io_parameter[configure_port].comm_data_bit = Convert.ToInt16(node_rs232_parameter.Element("comm_data_bit").Value);
                    if (node_rs232_parameter.Element("comm_stop_bit") != null) io_parameter[configure_port].comm_stop_bit = Convert.ToInt16(node_rs232_parameter.Element("comm_stop_bit").Value);
                }
            }
            catch (Exception)
            {


            }
        }

        private void read_ethernet_parameter(int configure_port)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                string FileName = "ethernet_parameter_port" + (configure_port + 1).ToString() + ".xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    //以太网参数
                    var node_ethernet_parameter = root_xele.Element("ethernet_parameter");
                    if (node_ethernet_parameter.Element("ethernet_apply") != null) io_parameter[configure_port].ethernet_apply = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_apply").Value);
                    if (node_ethernet_parameter.Element("ethernet_protocol") != null) io_parameter[configure_port].ethernet_protocol = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_protocol").Value);
                    if (node_ethernet_parameter.Element("ethernet_protocol_type") != null) io_parameter[configure_port].ethernet_protocol_type = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_protocol_type").Value);
                    if (node_ethernet_parameter.Element("ethernet_mode") != null) io_parameter[configure_port].ethernet_mode = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_mode").Value);
                    if (node_ethernet_parameter.Element("ethernet_add_enter") != null) io_parameter[configure_port].ethernet_add_enter = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_add_enter").Value);
                    if (node_ethernet_parameter.Element("ethernet_ip_address") != null) io_parameter[configure_port].ethernet_ip_address = (node_ethernet_parameter.Element("ethernet_ip_address").Value).ToString();
                    if (node_ethernet_parameter.Element("ethernet_port") != null) io_parameter[configure_port].ethernet_port = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_port").Value);
                }
            }
            catch (Exception)
            {


            }
        }

        public void save_ethernet_parameter(int configure_port)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                //ethernet
                XElement root_xel_ethernet = new XElement("ethernet_parameter");
                XElement ethernet_apply = new XElement("ethernet_apply", io_parameter[configure_port].ethernet_apply);
                XElement ethernet_protocol = new XElement("ethernet_protocol", io_parameter[configure_port].ethernet_protocol);
                XElement ethernet_protocol_type = new XElement("ethernet_protocol_type", io_parameter[configure_port].ethernet_protocol_type);
                XElement ethernet_mode = new XElement("ethernet_mode", io_parameter[configure_port].ethernet_mode);
                XElement ethernet_add_enter = new XElement("ethernet_add_enter", io_parameter[configure_port].ethernet_add_enter);
                XElement ethernet_ip_address = new XElement("ethernet_ip_address", io_parameter[configure_port].ethernet_ip_address);
                XElement ethernet_port = new XElement("ethernet_port", io_parameter[configure_port].ethernet_port);

                root_xel_ethernet.Add(ethernet_apply);
                root_xel_ethernet.Add(ethernet_protocol);
                root_xel_ethernet.Add(ethernet_protocol_type);
                root_xel_ethernet.Add(ethernet_mode);
                root_xel_ethernet.Add(ethernet_add_enter);
                root_xel_ethernet.Add(ethernet_ip_address);
                root_xel_ethernet.Add(ethernet_port);

                root_xel.Add(root_xel_ethernet);

                XDoc.Add(root_xel);

                string FileName = "ethernet_parameter_port" + (configure_port + 1).ToString() + ".xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (Exception ex)
            {


            }
        }

        public void save_io_parameter(int configure_port)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                //IO
                XElement root_xel_io = new XElement("io_parameter");
                XElement io_apply = new XElement("io_apply", io_parameter[configure_port].io_apply);
                XElement io_type = new XElement("io_type", io_parameter[configure_port].io_type);
                XElement motion_type = new XElement("motion_type", io_parameter[configure_port].motion_type);
                XElement signal_type = new XElement("signal_type", io_parameter[configure_port].signal_type);
                XElement pulse_width = new XElement("pulse_width", io_parameter[configure_port].pulse_width);
                XElement io_control_mode = new XElement("io_control_mode", io_parameter[configure_port].io_control_mode);
                XElement ready_source = new XElement("ready_source", io_parameter[configure_port].ready_source);
                XElement pro_source = new XElement("pro_source", io_parameter[configure_port].pro_source);

                XElement root_cam_source = new XElement("cam_source");
                for (int i = 0; i < 6; i++)
                {
                    XElement root_cam_local = new XElement("cam" + (i + 1).ToString());
                    XElement trigger_source = new XElement("trigger_source", io_parameter[configure_port].trigger_source[i]);
                    XElement ok_source = new XElement("ok_source", io_parameter[configure_port].ok_source[i]);
                    XElement ng_source = new XElement("ng_source", io_parameter[configure_port].ng_source[i]);
                    XElement eoc_source = new XElement("eoc_source", io_parameter[configure_port].eoc_source[i]);

                    root_cam_local.Add(trigger_source);
                    root_cam_local.Add(ok_source);
                    root_cam_local.Add(ng_source);
                    root_cam_local.Add(eoc_source);
                    root_cam_source.Add(root_cam_local);
                }

                root_xel_io.Add(io_apply);
                root_xel_io.Add(io_type);
                root_xel_io.Add(motion_type);
                root_xel_io.Add(signal_type);
                root_xel_io.Add(pulse_width);
                root_xel_io.Add(io_control_mode);
                root_xel_io.Add(ready_source);
                root_xel_io.Add(pro_source);
                root_xel_io.Add(root_cam_source);

                root_xel.Add(root_xel_io);

                XDoc.Add(root_xel);

                string FileName = "io_parameter_port" + (configure_port + 1).ToString() + ".xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (Exception ex)
            {


            }
        }

        public void save_232_parameter(int configure_port)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                //RS232
                XElement root_xel_rs232 = new XElement("rs232_parameter");
                XElement rs232_apply = new XElement("rs232_apply", io_parameter[configure_port].rs232_apply);
                XElement comm_protocol = new XElement("comm_protocol", io_parameter[configure_port].comm_protocol);
                XElement comm_port = new XElement("comm_port", io_parameter[configure_port].comm_port);
                XElement comm_baud_rate = new XElement("comm_baud_rate", io_parameter[configure_port].comm_baud_rate);
                XElement comm_parity = new XElement("comm_parity", io_parameter[configure_port].comm_parity);
                XElement comm_data_bit = new XElement("comm_data_bit", io_parameter[configure_port].comm_data_bit);
                XElement comm_stop_bit = new XElement("comm_stop_bit", io_parameter[configure_port].comm_stop_bit);

                root_xel_rs232.Add(rs232_apply);
                root_xel_rs232.Add(comm_protocol);
                root_xel_rs232.Add(comm_port);
                root_xel_rs232.Add(comm_baud_rate);
                root_xel_rs232.Add(comm_parity);
                root_xel_rs232.Add(comm_data_bit);
                root_xel_rs232.Add(comm_stop_bit);

                root_xel.Add(root_xel_rs232);

                XDoc.Add(root_xel);

                string FileName = "rs232_parameter_port" + (configure_port + 1).ToString() + ".xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (Exception ex)
            {


            }
        }

        //精确延时函数
        public double QueryPerformance_delay_time(double time)
        {
            Stopwatch stopTime = new Stopwatch();

            stopTime.Start();
            while (stopTime.Elapsed.TotalMilliseconds < time) { }
            stopTime.Stop();

            return stopTime.Elapsed.TotalMilliseconds;

        }

        /**********************************IO板卡********************************************************/
        public bool InitIO(int io_port)
        {
            bool flag = true;

            try
            {
                switch (io_parameter[io_port].io_type)
                {
                    case 0:   //雷塞
                        {
                            int nCard = 0;
                            nCard = IOC0640.ioc_board_init();
                            if (nCard <= 0)//控制卡初始化
                            {
                                MessageBox.Show("未找到IOC0640控制卡!", "警告");
                                flag = false;
                            }

                            break;
                        }
                    case 1:   //研华
                        {
                            open_device();
                            break;
                        }
                    case 2:   //其他
                        {
                            hDevice = AC6652_OpenDevice(0);
                            break;
                        }
                    case 3:   //运动控制卡
                        {
                            flag = motion_control.GetInstance.control_init(io_parameter[io_port].motion_type);

                            if (flag) motion_control.GetInstance.get_io_output(ref communication.GetInstance.in_out_state, io_parameter[io_port].motion_type);

                            //回原点取消
                            //mpc08_operate_origin();

                            break;
                        }
                    case 4:   //ENC7480
                        {
                            int nCard = 0;

                            nCard = ENC7480.Enc7480_Init();

                            if (nCard <= 0)//控制卡初始化
                            {
                                flag = false;
                                MessageBox.Show("未找到Enc7480控制卡!", "警告");
                            }
                            else
                            {
                                flag = true;
                            }
                            break;
                        }
                }

                return flag;

            }
            catch (System.Exception ex)
            {
                return false;
            }

        }
        public void WriteBit(int io_port, ushort BIT, bool LineState)
        {
            try
            {
                switch (io_parameter[io_port].io_type)
                {
                    case 0:  //雷塞
                        {
                            IOC0640.ioc_write_outbit(0, BIT, Convert.ToInt16(LineState));
                            break;
                        }
                    case 1:   //研华
                        {
                            if (BIT <= 7) write_bit(0, BIT, LineState);
                            else write_bit(1, (ushort)(BIT - 8), LineState);
                            break;
                        }
                    case 2:  //其他
                        {

                            break;

                        }
                    case 3:
                        {

                            break;

                        }
                    case 4:  //
                        {
                            ENC7480.Enc7480_Write_OutBit(BIT, Convert.ToInt16(LineState));
                            break;

                        }
                }

            }
            catch (System.Exception ex)
            {
            }

        }
        public void WriteByte(int io_port, int Channel, uint InputByte)
        {
            try
            {
                switch (io_parameter[io_port].io_type)
                {
                    case 0:   //雷塞
                        {
                            IOC0640.ioc_write_outport(0, 0, InputByte);
                            break;
                        }
                    case 1:   //研华
                        {
                            write_byte(Channel, (ushort)InputByte);
                            break;

                        }
                    case 2:   //双诺
                        {
                            AC6652_DO(hDevice, 0, (ushort)InputByte);
                            break;

                        }
                    case 4:
                        {
                            ENC7480.Enc7480_Write_OutPort(0, InputByte);
                            break;

                        }
                }

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

        }
        public void ReadBit(int io_port, ref byte[] LineState)
        {
            try
            {

                switch (io_parameter[io_port].io_type)
                {
                    case 0:   //雷塞
                        {
                            for (int i = 0; i < 32; i++)
                            {
                                if (Convert.ToByte(IOC0640.ioc_read_inbit(0, (ushort)(i + 1))) == 0) LineState[i] = 1;
                                else LineState[i] = 0;

                            }
                            break;
                        }
                    case 1:   //研华
                        {
                            read_inputbit(LineState);
                            break;
                        }
                    case 2:   //双诺
                        {
                            int in_port = 0;
                            in_port = AC6652_DI(hDevice, 0);

                            LineState[0] = Convert.ToByte(in_port & 0x01);
                            LineState[1] = Convert.ToByte(in_port & 0x02);
                            LineState[2] = Convert.ToByte(in_port & 0x04);
                            LineState[3] = Convert.ToByte(in_port & 0x08);
                            LineState[4] = Convert.ToByte(in_port & 0x10);
                            LineState[5] = Convert.ToByte(in_port & 0x20);
                            LineState[6] = Convert.ToByte(in_port & 0x40);
                            LineState[7] = Convert.ToByte(in_port & 0x80);
                            break;

                        }
                    case 4:
                        {
                            uint iBitValue = 0;
                            uint iCardReturn = ENC7480.Enc7480_Read_InPort(0);

                            for (int i = 0; i < 8; i++)   //总共是32位置  这里检索前8位
                            {
                                iBitValue = iCardReturn & 1;

                                LineState[i] = (byte)iBitValue;

                                iCardReturn = iCardReturn >> 1;
                            }

                            break;
                        }
                }

            }
            catch (System.Exception ex)
            {
            }
        }
        public void CloseDevice(IO_PARAMETER parameter)
        {
            try
            {
                switch (parameter.io_type)
                {
                    case 0:   //雷塞
                        {
                            IOC0640.ioc_board_close();
                            break;
                        }
                    case 1:   //研华
                        {
                            close_device();
                            break;

                        }
                    case 2:  //双诺
                        {
                            AC6652_CloseDevice(hDevice);
                            break;

                        }
                    case 3:  //
                        {
                            motion_control.GetInstance.control_close();
                            break;

                        }
                    case 4:
                        {
                            ENC7480.Enc7480_Close();
                            break;
                        }
                }
            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        /**********************************以太网通讯方式********************************************************/
        public bool init_ethernet(int io_port)
        {
            bool flag = true;

            try
            {
                switch (io_parameter[io_port].ethernet_protocol)
                {
                    case 0:  //无协议模式
                        {
                            //flag = open_socket(parameter);
                            flag = false;
                            break;
                        }
                    case 1:  //MODBUS TCP 主站
                        {
                            flag = modbus.GetInstance.init_modbus(io_parameter[io_port].ethernet_ip_address, io_parameter[io_port].ethernet_port);
                            break;
                        }
                    case 2:  //MODBUS TCP 从站
                        {
                            flag = modbus.GetInstance.init_modbus_slave(io_parameter[io_port].ethernet_port);
                            break;
                        }
                    case 3:  //FINS UDP
                        {
                            flag = Omron_Fins.GetInstance.init_fins_udp(io_parameter[io_port].ethernet_ip_address, (short)io_parameter[io_port].ethernet_port);
                            break;
                        }
                    case 4:  //FINS TCP
                        {
                            flag = Omron_Fins.GetInstance.init_fins_tcp(io_parameter[io_port].ethernet_ip_address, (short)io_parameter[io_port].ethernet_port);
                            break;
                        }
                    case 5:  //基恩士PLC
                        {
                            flag = Keyence_PLC.GetInstance.init_plc(io_parameter[io_port].ethernet_ip_address, io_parameter[io_port].ethernet_port, io_parameter[io_port].ethernet_protocol_type);
                            break;
                        }
                    case 6:  //三菱MC协议
                        {
                            flag = Mitsubishi.GetInstance.init_ethernet_mc(io_parameter[io_port].ethernet_ip_address, io_parameter[io_port].ethernet_port, io_parameter[io_port].ethernet_protocol_type);

                            break;
                        }
                    case 7:  //汇川机器人
                        {
                            flag = Yaskawa.GetInstance.init_yaskawa(io_parameter[io_port].ethernet_ip_address, io_parameter[io_port].ethernet_port);
                            break;
                        }
                    case 8:  //西门子S7协议
                        {
                            flag = Siemens.GetInstance.init_plc(io_parameter[io_port].ethernet_ip_address, io_parameter[io_port].ethernet_port);
                            break;
                        }
                    default: break;
                }

                return flag;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool close_ethernet(int io_port)
        {
            bool flag = false;

            try
            {
                switch (io_parameter[io_port].ethernet_protocol)
                {
                    case 0:  //无协议模式
                        {
                            //Ethernet_TCP_IP.GetInstance.close_socket();
                            break;
                        }
                    case 1:  //MODBUS
                        {
                            modbus.GetInstance.close_port_tcp();
                            break;
                        }
                    case 2:  //MODBUS
                        {
                            modbus.GetInstance.close_port_tcp();
                            break;
                        }
                    case 3:  //FINS UDP
                        {
                            Omron_Fins.GetInstance.close_fins_udp();
                            break;
                        }
                    case 4:  //FINS TCP
                        {
                            Omron_Fins.GetInstance.close_fins_tcp();
                            break;
                        }
                    case 5:  //基恩士
                        {
                            Keyence_PLC.GetInstance.Close_PLC();
                            break;
                        }
                    case 6:  //三菱
                        {
                            Mitsubishi.GetInstance.close_ethernet_mc();
                            break;
                        }
                    default: break;
                }

                return flag;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /**********************************232通讯方式********************************************************/
        //获取波特率
        private int get_baudrate(int baudrate)
        {
            switch (baudrate)
            {
                case 0:
                    return 300;
                case 1:
                    return 600;
                case 2:
                    return 1200;
                case 3:
                    return 2400;
                case 4:
                    return 4800;
                case 5:
                    return 9600;
                case 6:
                    return 19200;
                case 7:
                    return 38400;
                case 8:
                    return 43000;
                case 9:
                    return 56000;
                case 10:
                    return 57600;
                case 11:
                    return 115200;
                default:
                    return 9600;

            }
        }
        //获取校验位
        private Parity get_parity(int parity)
        {
            switch (parity)
            {
                case 0:  //无
                    {
                        return Parity.None;
                    }
                case 1:  //奇校验
                    {
                        return Parity.Odd;

                    }
                case 2:  //偶校验
                    {
                        return Parity.Even;
                    }
                default:
                    {
                        return Parity.None;
                    }
            }
        }
        //获取数据位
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
        //获取停止位
        private StopBits get_stop_bit(int stop_bit)
        {
            switch (stop_bit)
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
                default:
                    {
                        return StopBits.One;
                    }
            }
        }

        public bool init_rs232(int io_port)
        {
            bool flag = true;

            try
            {
                switch (io_parameter[io_port].comm_protocol)
                {
                    case 0:  //无协议
                        {
                            if (!serial_port.IsOpen)
                            {
                                //添加事件注册  
                                serial_port.DataReceived += new SerialDataReceivedEventHandler(comm_DataReceived);

                                serial_port.PortName = "COM" + (io_parameter[io_port].comm_port + 1).ToString();
                                serial_port.BaudRate = get_baudrate(io_parameter[io_port].comm_baud_rate);
                                serial_port.Parity = get_parity(io_parameter[io_port].comm_parity);
                                serial_port.DataBits = get_data_bit(io_parameter[io_port].comm_data_bit);
                                serial_port.StopBits = get_stop_bit(io_parameter[io_port].comm_stop_bit);

                                serial_port.Open();     //打开串口
                            }
                            break;
                        }
                    case 1: //串口IO
                        {

                            string comm = "COM" + (io_parameter[io_port].comm_port + 1).ToString();
                            int BaudRate = get_baudrate(io_parameter[io_port].comm_baud_rate);

                            modbus.GetInstance.init_modbus_serial(comm, BaudRate, io_parameter[io_port].comm_parity, io_parameter[io_port].comm_data_bit, io_parameter[io_port].comm_stop_bit);
                            break;
                        }
                    case 2: //三菱FX
                        {
                            modbus.GetInstance.init_modbus_serial("COM" + (io_parameter[io_port].comm_port + 1).ToString(), io_parameter[io_port].comm_baud_rate, io_parameter[io_port].comm_parity, io_parameter[io_port].comm_data_bit, io_parameter[io_port].comm_stop_bit);
                            break;
                        }
                    case 3: //台达PLC
                        {

                            break;
                        }
                    case 4: //GPIO
                        {
                            HikRobot.GetInstance.comm_port = io_parameter[io_port].comm_port;
                            HikRobot.GetInstance.init_rs232();

                            break;
                        }
                    case 5: //MODBUS
                        {
                            modbus.GetInstance.init_modbus_serial("COM" + (io_parameter[io_port].comm_port + 1).ToString(), io_parameter[io_port].comm_baud_rate, io_parameter[io_port].comm_parity, io_parameter[io_port].comm_data_bit, io_parameter[io_port].comm_stop_bit);
                            break;
                        }

                    default: break;
                }
                return flag;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void close_rs232(int io_port)
        {
            try
            {
                switch (io_parameter[io_port].comm_protocol)
                {
                    case 0:  //无协议
                        {
                            if (serial_port.IsOpen) serial_port.Close();
                            break;
                        }
                    case 1: //串口IO
                        {
                            modbus.GetInstance.close_port_serial();
                            break;
                        }
                    case 2: //三菱FX
                        {
                            modbus.GetInstance.close_port_serial();
                            break;
                        }
                    case 3: //台达PLC
                        {
                            if (serial_port.IsOpen) serial_port.Close();
                            break;
                        }
                    case 4:
                        {
                            // 关闭串口
                            break;
                        }

                    default: break;
                }
            }
            catch (Exception)
            {

            }
        }
        public void write_byte_232(ushort port_data)
        {
            try
            {
                string s_send, s_port, s_crc;
                s_port = s_send = s_crc = "";

                s_send = "01 0F 00 00 00 08 01 ";  //写多个线圈
                s_port = data_operate.dec_to_hex(port_data, 2);

                s_crc = data_operate.calculate_crc(s_send + s_port);

                s_send = s_send + s_port + " " + s_crc;

                serial_port.Write(s_send);
            }
            catch (Exception)
            {


            }
        }
        public void write_bit_232(int bit, bool value)
        {
            try
            {
                string s_send, s_port, s_crc, s_value;
                byte[] b_data;
                s_port = s_crc = s_value = "";

                s_send = "0105";  //写多个线圈
                s_port = data_operate.dec_to_hex(bit, 4);

                if (value) s_value = "FF00";
                else s_value = "0000";

                s_crc = data_operate.calculate_crc(s_send + s_port + s_value);

                s_send = s_send + s_port + s_value + s_crc;

                b_data = data_operate.strToToHexByte(s_send);

                serial_port.Write(b_data, 0, b_data.Length);   //写入16进制数据
            }
            catch (Exception)
            {


            }
        }
        public void read_input_232(ref byte[] LineState)
        {
            try
            {
                string s_send, s_value;
                byte[] b_data;

                s_send = "01020000000879CC";  //写单个线圈
                b_data = data_operate.strToToHexByte(s_send);
                serial_port.Write(b_data, 0, b_data.Length);   //写入16进制数据

                //读取数据 解析数据
                Thread.Sleep(100);

                if (serial_receive.Length >= 12)  //01 02 01 C2 20 19
                {
                    s_value = data_operate.StringToBinary(serial_receive.Substring(6, 2));

                    for (int i = 7; i >= 0; i--) LineState[7 - i] = Convert.ToByte(s_value.Substring(i, 1));
                }
                else for (int i = 0; i < 8; i++) LineState[i] = 0;
            }
            catch (Exception)
            {


            }
        }

        void comm_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!serial_port.IsOpen) return;//如果正在关闭，忽略操作，直接返回，尽快的完成串口监听线程的一次循环
            try
            {
                Thread.Sleep(20);  //延时20ms

                int n = serial_port.BytesToRead;//先记录下来，避免某种原因，人为的原因，操作几次之间时间长，缓存不一致

                byte[] buf = new byte[n];//声明一个临时数组存储当前来的串口数据

                serial_port.Read(buf, 0, n);//读取缓冲数据

                //赋值串口数据
                serial_receive = data_operate.byteToHexStr(buf);

                //clear the buffer
                builder.Remove(0, builder.Length);
            }
            catch (Exception)
            {

            }

        }

        private void GPIO_GetIOParams(IO_PARAMETER parameter)
        {
            //cbOutputPort.SelectedItem = PORT_NUMBER.端口1;
            int outputSelectIndex = 1;
            GPIO_GetOutputSet(outputSelectIndex, parameter);
        }

        // 获取输出设置信息
        private int GPIO_GetOutputSet(Int32 nPort, IO_PARAMETER parameter)
        {
            int nRet = CIOControllerSDK.MV_OK;
            try
            {
                int nPortFlag = Convert.ToInt32(Math.Pow(2, (double)(nPort - 1)));
                //获取输出参数
                //MV_IO_GetPortInputParam_CS

                CIOControllerSDK.MV_IO_SET_OUTPUT stOutput = new CIOControllerSDK.MV_IO_SET_OUTPUT();
                stOutput.nPort = Convert.ToUInt32(nPortFlag);
                nRet = CIOControllerSDK.MV_IO_GetPortOutputParam_CS(CIOControllerSDK.m_hDeviceHandleList[parameter.comm_port], ref stOutput);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    MessageBox.Show("获取输出端口" + nPort.ToString() + "设置信息失败，错误码：" + Convert.ToString(nRet, 16));
                }
                else
                {
                    //MessageBox.Show("获取输出端口" + nPort.ToString() + "设置信息成功");
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return nRet;
        }

        public void GPIO_WriteBit(ushort BIT, bool LineState, IO_PARAMETER parameter)
        {
            try
            {
                int nRet = CIOControllerSDK.MV_OK;

                CIOControllerSDK.MV_IO_SET_OUTPUT stOutput = new CIOControllerSDK.MV_IO_SET_OUTPUT();

                if (BIT == 0) stOutput.nPort = (UInt32)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_1);
                else if (BIT == 1) stOutput.nPort = (UInt32)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_2);
                else if (BIT == 2) stOutput.nPort = (UInt32)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_3);
                else if (BIT == 3) stOutput.nPort = (UInt32)(CIOControllerSDK.MV_IO_PORT_NUMBER.MV_IO_PORT_4);

                stOutput.nType = (UInt32)(CIOControllerSDK.MV_IO_PATTERN_OUT.MV_IO_PATTERN_SINGLE);
                stOutput.nPulseWidth = 0;
                stOutput.nPulsePeriod = 0;
                stOutput.nDurationTime = 0;

                if (LineState) stOutput.nValidLevel = (UInt32)(CIOControllerSDK.MV_IO_LEVEL.MV_IO_LEVEL_HIGH);
                else stOutput.nValidLevel = (UInt32)(CIOControllerSDK.MV_IO_LEVEL.MV_IO_LEVEL_LOW);

                nRet = CIOControllerSDK.MV_IO_SetOutput_CS(CIOControllerSDK.m_hDeviceHandleList[parameter.comm_port], ref stOutput);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    MessageBox.Show("输出设置命令发送失败，错误码：" + Convert.ToString(nRet, 16));
                    return;
                }
                else
                {
                    //LOG("输出设置命令发送成功！");
                }

            }
            catch (System.Exception ex)
            {
            }

        }

        public void GPIO_ReadBit(ref byte[] input_status, IO_PARAMETER parameter)
        {
            try
            {
                int nRet = CIOControllerSDK.MV_OK;

                CIOControllerSDK.MV_IO_INPUT_LEVEL stInputLevel = new CIOControllerSDK.MV_IO_INPUT_LEVEL();
                stInputLevel.nPortNumber = 0x0F;
                nRet = CIOControllerSDK.MV_IO_GetInputLevel_CS(CIOControllerSDK.m_hDeviceHandleList[parameter.comm_port], ref stInputLevel);
                if (CIOControllerSDK.MV_OK != nRet)
                {
                    // LOG("获取电平状态失败！");
                    // goto MyExit;
                }

                input_status[0] = stInputLevel.nLevel0;
                input_status[1] = stInputLevel.nLevel1;
                input_status[2] = stInputLevel.nLevel2;
                input_status[3] = stInputLevel.nLevel3;

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /**********************************运动控制卡********************************************************/
        int check_control_time = 200;  //轴等待时间

        //获取轴的位置
        public void get_axis_position(ref double[] position)
        {
            if (motion_control.GetInstance.motion_type == 0)   //MPC08D
            {
                for (ushort i = 0; i < 4; i++)
                {
                    MPC08DDLL.get_abs_pos(i + 1, ref position[i]);    //X轴

                    position[i] = position[i] * motion_control.GetInstance.local_motion_parameter[i].axis_scale;
                }

            }
            else  //2860
            {

                for (int i = 0; i < 4; i++)
                {
                    MPC2860DLL.get_abs_pos(i + 1, ref position[i]);
                    position[i] = position[i] * motion_control.GetInstance.local_motion_parameter[i].axis_scale;

                }

            }


        }
        public void get_axis_encoder(ref double[] position)
        {
            if (motion_control.GetInstance.motion_type == 0)   //MPC08D
            {

            }
            else  //2860
            {
                motion_control.GetInstance.get_encoder(1, ref position[0]);

            }


        }

        public void get_axis_io_in(ref bool[] status)
        {
            motion_control.GetInstance.get_io_input(ref status);   //读本地输入口的值

        }
        public void set_axis_io_out(bool[] io_status)
        {
            motion_control.GetInstance.set_io_output(io_status);
        }
        public void get_axis_status(ref bool[,] status)
        {
            if (motion_control.GetInstance.motion_type == 0)
            {
                int origin, limit;
                for (int i = 0; i < 4; i++)
                {
                    origin = MPC08DDLL.check_home(i + 1);  //X轴
                    limit = MPC08DDLL.check_limit(i + 1);

                    status[i, 0] = Convert.ToBoolean(origin);      //原点
                    status[i, 1] = limit == 1 ? true : false;      //负极线
                    status[i, 2] = limit == -1 ? true : false;     //正极线
                }

            }
            else
            {
                /*int ststus = 0;

                for (int i = 1; i <= 4; i++)
                {
                    ststus = MPC2860DLL.check_status(i);

                    status[i - 1, 0] = (ststus & 0x40000000) == 0x40000000 ? true : false;   //原点
                    status[i - 1, 1] = (ststus & 0x10000000) == 0x10000000 ? true : false;   //负限位
                    status[i - 1, 2] = (ststus & 0x20000000) == 0x20000000 ? true : false;   //正限位
                    status[i - 1, 3] = (ststus & 0x01) == 0x01 ? false : true;               //停止中
                    status[i - 1, 4] = (ststus & 0x2000000) == 0x2000000 ? true : false;     //轴报警

                }*/

                motion_control.GetInstance.get_status(ref status);

            }
        }

        public void get_trigger_count(int axis, ref int p_count)
        {
            try
            {
                MPC2860DLL.get_compareStatus(axis, ref p_count);
            }
            catch (Exception)
            {

            }
        }


        //回原点
        private bool ch_move_home1(int ch, bool _stop)
        {
            bool flag = false;
            try
            {
                //label_origin.Text = "回零过程中，请勿操作...";

                if (communication.GetInstance.axis_status[ch - 1, 0])   //已经在原点了
                {
                    MOP08.GetInstance.move_step_origin(ch, -18);

                    Thread.Sleep(check_control_time);

                    MOP08.GetInstance.wait_move_done(ch, _stop);

                    MOP08.GetInstance.move_origin(ch, 0);

                    Thread.Sleep(check_control_time);

                    MOP08.GetInstance.wait_move_done(ch, _stop);

                    return true;
                }
                else
                {
                    MOP08.GetInstance.move_origin(ch, 1);  //启动回零

                    if (communication.GetInstance.axis_status[ch - 1, 2]) //如果到了正极限位
                    {
                        MOP08.GetInstance.move_emergency_stop(ch);

                        Thread.Sleep(1000);

                        MOP08.GetInstance.move_origin(ch, 0);   //如果到了正极限位，则反向回零

                        //等待回零完成
                        Thread.Sleep(check_control_time);
                        MOP08.GetInstance.wait_move_done(ch, _stop);

                        //多走5mm
                        MOP08.GetInstance.move_step_origin(ch, -18);
                        Thread.Sleep(check_control_time);
                        MOP08.GetInstance.wait_move_done(ch, _stop);
                        MOP08.GetInstance.move_origin(ch, 0);  //再次回零

                        Thread.Sleep(check_control_time);
                        MOP08.GetInstance.wait_move_done(ch, _stop);

                        return true;
                    }
                    else
                    {
                        //等待回零完成
                        //Thread.Sleep(check_control_time);
                        //wait_move_done_ch(ch, _stop);

                        if (communication.GetInstance.axis_status[ch - 1, 0]) return true;
                    }
                }


            }
            catch (System.Exception ex)
            {

            }

            return flag;
        }

        private void mpc08_operate_origin()
        {
            int current1, last1;
            current1 = last1 = 0;
            bool hmove1;
            Form_note frmwait = null;

            int mpc08_ch = 1;

            while (true)
            {
                if (motion_control.GetInstance.b_hmove)
                {
                    hmove1 = ch_move_home1(mpc08_ch, motion_control.GetInstance.emergency_stop);  //X轴

                    if (hmove1)
                    {
                        MPC08DDLL.set_abs_pos(mpc08_ch, 0);
                        Thread.Sleep(check_control_time);

                        MOP08.GetInstance.move_to_position(mpc08_ch, motion_control.GetInstance.local_motion_parameter[mpc08_ch - 1].standby, false);

                        Thread.Sleep(check_control_time);

                        MOP08.GetInstance.wait_move_done(mpc08_ch, motion_control.GetInstance.emergency_stop);

                        Thread.Sleep(check_control_time);

                        motion_control.GetInstance.b_hmove = false;

                    }
                }

                //检测到上升沿，显示回原点对话框
                current1 = Convert.ToInt32(motion_control.GetInstance.b_hmove);
                if (current1 > 0)
                {
                    if (current1 > last1)
                    {
                        GlobalVariables.display_note = "系统回原点中,请稍后,......";
                        frmwait = new Form_note();
                        frmwait.Show();
                        frmwait.Refresh();
                    }
                }
                else
                {
                    if (current1 < last1)
                    {
                        frmwait.Close();
                    }
                }
                last1 = current1;



                Thread.Sleep(10);
            }
        }

    }
}
