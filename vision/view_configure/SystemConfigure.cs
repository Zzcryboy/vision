using System;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace View_Configure
{
    public class SystemConfigure
    {
        private static SystemConfigure _instance = null;
        public static SystemConfigure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SystemConfigure();
                }
                return _instance;
            }
        }

        FileOperate FileOP = new FileOperate();

        //初始化变量
        public SysConfigureParameter SysConfigurePara = new SysConfigureParameter();
        public SYSTEM_DATA_OFFSET system_offset = new SYSTEM_DATA_OFFSET();
        public SYSTEM_CAM_ADVANCED cam_advanced_parameter = new SYSTEM_CAM_ADVANCED();
        public IO_PARAMETER io_parameter = new IO_PARAMETER();

        public void SaveSystemConfigure()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\system\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                string FileName = "SysConfigure.xml";

                //1、创建一个XDocument对象
                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));

                //2、创建一个根元素
                XElement root_xel = new XElement("Configure");

                XElement acquisition_interface = new XElement("acquisition_interface", SysConfigurePara.acquisition_interface);
                XElement camera_product = new XElement("camera_product", SysConfigurePara.camera_product);
                XElement trigger_mode = new XElement("trigger_mode", SysConfigurePara.trigger_mode);
                XElement view_layout = new XElement("view_layout", SysConfigurePara.view_layout);
                XElement img_save_ok = new XElement("img_save_ok", SysConfigurePara.img_save_ok);
                XElement img_save_ng = new XElement("img_save_ng", SysConfigurePara.img_save_ng);
                XElement img_save_identification = new XElement("img_save_identification", SysConfigurePara.img_save_identification);
                XElement data_save = new XElement("data_save", SysConfigurePara.data_save);
                XElement data_export_mode = new XElement("data_export_mode", SysConfigurePara.data_export_mode);
                XElement product_mix_detect = new XElement("product_mix_detect", SysConfigurePara.product_mix_detect);
                XElement img_font_size = new XElement("img_font_size", SysConfigurePara.img_font_size);
                XElement screenshot_font_size = new XElement("screenshot_font_size", SysConfigurePara.screenshot_font_size);
                XElement multiple_match_apply = new XElement("multiple_match_apply", SysConfigurePara.multiple_match_apply);
                XElement trigger_interval_time = new XElement("trigger_interval_time", SysConfigurePara.trigger_interval_time);
                XElement auto_switch_program = new XElement("auto_switch_program", SysConfigurePara.auto_switch_program);
                XElement img_save_day = new XElement("img_save_day", SysConfigurePara.img_save_day);
                XElement save_path = new XElement("save_path", SysConfigurePara.save_path);
                XElement display_count = new XElement("display_count", SysConfigurePara.display_count);

                root_xel.Add(acquisition_interface);
                root_xel.Add(camera_product);
                root_xel.Add(trigger_mode);
                root_xel.Add(view_layout);
                root_xel.Add(img_save_ok);
                root_xel.Add(img_save_ng);
                root_xel.Add(data_save);
                root_xel.Add(data_export_mode);
                root_xel.Add(product_mix_detect);
                root_xel.Add(img_font_size);
                root_xel.Add(multiple_match_apply);
                root_xel.Add(trigger_interval_time);
                root_xel.Add(auto_switch_program);
                root_xel.Add(img_save_day);
                root_xel.Add(save_path);

                XDoc.Add(root_xel);
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception)
            {

            }

        }

        public void ReadSystemConfigure()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\system\\";
                string FileName = "SysConfigure.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("acquisition_interface") != null) SysConfigurePara.acquisition_interface = Convert.ToInt16(root_xele.Element("acquisition_interface").Value);
                    if (root_xele.Element("camera_product") != null) SysConfigurePara.camera_product = Convert.ToInt16(root_xele.Element("camera_product").Value);
                    if (root_xele.Element("trigger_mode") != null) SysConfigurePara.trigger_mode = Convert.ToInt16(root_xele.Element("trigger_mode").Value);
                    if (root_xele.Element("view_layout") != null) SysConfigurePara.view_layout = Convert.ToInt16(root_xele.Element("view_layout").Value);
                    if (root_xele.Element("img_save_ok") != null) SysConfigurePara.img_save_ok = Convert.ToInt16(root_xele.Element("img_save_ok").Value);
                    if (root_xele.Element("img_save_ng") != null) SysConfigurePara.img_save_ng = Convert.ToInt16(root_xele.Element("img_save_ng").Value);
                    if (root_xele.Element("img_save_identification") != null) SysConfigurePara.img_save_identification = Convert.ToInt16(root_xele.Element("img_save_identification").Value);
                    if (root_xele.Element("data_save") != null) SysConfigurePara.data_save = Convert.ToInt16(root_xele.Element("data_save").Value);
                    if (root_xele.Element("data_export_mode") != null) SysConfigurePara.data_export_mode = Convert.ToInt16(root_xele.Element("data_export_mode").Value);
                    if (root_xele.Element("product_mix_detect") != null) SysConfigurePara.product_mix_detect = Convert.ToInt16(root_xele.Element("product_mix_detect").Value);
                    if (root_xele.Element("img_font_size") != null) SysConfigurePara.img_font_size = Convert.ToInt16(root_xele.Element("img_font_size").Value);
                    if (root_xele.Element("screenshot_font_size") != null) SysConfigurePara.screenshot_font_size = Convert.ToInt16(root_xele.Element("screenshot_font_size").Value);
                    if (root_xele.Element("multiple_match_apply") != null) SysConfigurePara.multiple_match_apply = Convert.ToInt16(root_xele.Element("multiple_match_apply").Value);
                    if (root_xele.Element("trigger_interval_time") != null) SysConfigurePara.trigger_interval_time = Convert.ToInt16(root_xele.Element("trigger_interval_time").Value);
                    if (root_xele.Element("auto_switch_program") != null) SysConfigurePara.auto_switch_program = Convert.ToInt16(root_xele.Element("auto_switch_program").Value);
                    if (root_xele.Element("img_save_day") != null) SysConfigurePara.img_save_day = Convert.ToInt16(root_xele.Element("img_save_day").Value);
                    if (root_xele.Element("save_path") != null) SysConfigurePara.save_path = Convert.ToInt16(root_xele.Element("save_path").Value);
                    if (root_xele.Element("display_count") != null) SysConfigurePara.display_count = Convert.ToInt16(root_xele.Element("display_count").Value);

                }
            }
            catch (System.Exception ex)
            {

            }
        }

      
        public void save_advanced_cam_parameter()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\system\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                
                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement advanced_configure_apply = new XElement("advanced_configure_apply", cam_advanced_parameter.advanced_configure_apply);
                XElement acquisition_interface = new XElement("acquisition_interface", cam_advanced_parameter.acquisition_interface);
                XElement camera_port1 = new XElement("camera_port1", cam_advanced_parameter.camera_port[0]);
                XElement camera_port2 = new XElement("camera_port2", cam_advanced_parameter.camera_port[1]);
                XElement camera_port3 = new XElement("camera_port3", cam_advanced_parameter.camera_port[2]);
                XElement camera_port4 = new XElement("camera_port4", cam_advanced_parameter.camera_port[3]);
                XElement camera_port5 = new XElement("camera_port5", cam_advanced_parameter.camera_port[4]);
                XElement camera_port6 = new XElement("camera_port6", cam_advanced_parameter.camera_port[5]);
                XElement camera_product1 = new XElement("camera_product1", cam_advanced_parameter.camera_product[0]);
                XElement camera_product2 = new XElement("camera_product2", cam_advanced_parameter.camera_product[1]);
                XElement camera_product3 = new XElement("camera_product3", cam_advanced_parameter.camera_product[2]);
                XElement camera_product4 = new XElement("camera_product4", cam_advanced_parameter.camera_product[3]);
                XElement camera_product5 = new XElement("camera_product5", cam_advanced_parameter.camera_product[4]);
                XElement camera_product6 = new XElement("camera_product6", cam_advanced_parameter.camera_product[5]);

                root_xel.Add(advanced_configure_apply);
                root_xel.Add(acquisition_interface);
                root_xel.Add(camera_port1);
                root_xel.Add(camera_port2);
                root_xel.Add(camera_port3);
                root_xel.Add(camera_port4);
                root_xel.Add(camera_port5);
                root_xel.Add(camera_port6);
                root_xel.Add(camera_product1);
                root_xel.Add(camera_product2);
                root_xel.Add(camera_product3);
                root_xel.Add(camera_product4);
                root_xel.Add(camera_product5);
                root_xel.Add(camera_product6);

                XDoc.Add(root_xel);

                string FileName = "cam_advanced.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {

            }

        }

        public void read_advanced_cam_parameter()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\system\\";
                string FileName = "cam_advanced.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("advanced_configure_apply") != null) cam_advanced_parameter.advanced_configure_apply = Convert.ToInt16(root_xele.Element("advanced_configure_apply").Value);
                    if (root_xele.Element("acquisition_interface") != null) cam_advanced_parameter.acquisition_interface = Convert.ToInt16(root_xele.Element("acquisition_interface").Value);
                    if (root_xele.Element("camera_port1") != null) cam_advanced_parameter.camera_port[0] = root_xele.Element("camera_port1").Value;
                    if (root_xele.Element("camera_port2") != null) cam_advanced_parameter.camera_port[1] = root_xele.Element("camera_port2").Value;
                    if (root_xele.Element("camera_port3") != null) cam_advanced_parameter.camera_port[2] = root_xele.Element("camera_port3").Value;
                    if (root_xele.Element("camera_port4") != null) cam_advanced_parameter.camera_port[3] = root_xele.Element("camera_port4").Value;
                    if (root_xele.Element("camera_port5") != null) cam_advanced_parameter.camera_port[4] = root_xele.Element("camera_port5").Value;
                    if (root_xele.Element("camera_port6") != null) cam_advanced_parameter.camera_port[5] = root_xele.Element("camera_port6").Value;
                    if (root_xele.Element("camera_product1") != null) cam_advanced_parameter.camera_product[0] = Convert.ToInt16(root_xele.Element("camera_product1").Value);
                    if (root_xele.Element("camera_product2") != null) cam_advanced_parameter.camera_product[1] = Convert.ToInt16(root_xele.Element("camera_product2").Value);
                    if (root_xele.Element("camera_product3") != null) cam_advanced_parameter.camera_product[2] = Convert.ToInt16(root_xele.Element("camera_product3").Value);
                    if (root_xele.Element("camera_product4") != null) cam_advanced_parameter.camera_product[3] = Convert.ToInt16(root_xele.Element("camera_product4").Value);
                    if (root_xele.Element("camera_product5") != null) cam_advanced_parameter.camera_product[4] = Convert.ToInt16(root_xele.Element("camera_product5").Value);
                    if (root_xele.Element("camera_product6") != null) cam_advanced_parameter.camera_product[5] = Convert.ToInt16(root_xele.Element("camera_product6").Value);
                }

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

        }

        public void read_io_parameter()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                string FileName = "io_configure.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    var node_io_parameter = root_xele.Element("io_parameter");
                    if (node_io_parameter.Element("io_apply") != null) io_parameter.io_apply = Convert.ToInt16(node_io_parameter.Element("io_apply").Value);
                    if (node_io_parameter.Element("io_type") != null) io_parameter.io_type = Convert.ToInt16(node_io_parameter.Element("io_type").Value);
                    if (node_io_parameter.Element("signal_type") != null) io_parameter.signal_type = Convert.ToInt16(node_io_parameter.Element("signal_type").Value);
                    if (node_io_parameter.Element("pulse_width") != null) io_parameter.pulse_width = Convert.ToInt16(node_io_parameter.Element("pulse_width").Value);
                    if (node_io_parameter.Element("io_control_mode") != null) io_parameter.io_control_mode = Convert.ToInt16(node_io_parameter.Element("io_control_mode").Value);
                    if (node_io_parameter.Element("ready_source") != null) io_parameter.ready_source = Convert.ToInt16(node_io_parameter.Element("ready_source").Value);
                    if (node_io_parameter.Element("pro_source") != null) io_parameter.pro_source = Convert.ToInt16(node_io_parameter.Element("pro_source").Value);

                    //获取每一个相机的配置参数信息
                    var node_cam_source = node_io_parameter.Element("cam_source");
                    for (int i = 0; i < 6; i++)
                    {
                        var node_cam = node_cam_source.Element("cam" + (i + 1).ToString());

                        if (node_cam.Element("trigger_source") != null) io_parameter.trigger_source[i] = Convert.ToInt16(node_cam.Element("trigger_source").Value);
                        if (node_cam.Element("ok_source") != null) io_parameter.ok_source[i] = Convert.ToInt16(node_cam.Element("ok_source").Value);
                        if (node_cam.Element("ng_source") != null) io_parameter.ng_source[i] = Convert.ToInt16(node_cam.Element("ng_source").Value);
                        if (node_cam.Element("eoc_source") != null) io_parameter.eoc_source[i] = Convert.ToInt16(node_cam.Element("eoc_source").Value);
                    }

                    //RS232参数
                    var node_rs232_parameter = root_xele.Element("rs232_parameter");
                    if (node_rs232_parameter.Element("rs232_apply") != null) io_parameter.rs232_apply = Convert.ToInt16(node_rs232_parameter.Element("rs232_apply").Value);
                    if (node_rs232_parameter.Element("comm_protocol") != null) io_parameter.comm_protocol = Convert.ToInt16(node_rs232_parameter.Element("comm_protocol").Value);
                    if (node_rs232_parameter.Element("comm_port") != null) io_parameter.comm_port = Convert.ToInt16(node_rs232_parameter.Element("comm_port").Value);
                    if (node_rs232_parameter.Element("comm_baud_rate") != null) io_parameter.comm_baud_rate = Convert.ToInt16(node_rs232_parameter.Element("comm_baud_rate").Value);
                    if (node_rs232_parameter.Element("comm_parity") != null) io_parameter.comm_parity = Convert.ToInt16(node_rs232_parameter.Element("comm_parity").Value);
                    if (node_rs232_parameter.Element("comm_data_bit") != null) io_parameter.comm_data_bit = Convert.ToInt16(node_rs232_parameter.Element("comm_data_bit").Value);
                    if (node_rs232_parameter.Element("comm_stop_bit") != null) io_parameter.comm_stop_bit = Convert.ToInt16(node_rs232_parameter.Element("comm_stop_bit").Value);

                    //以太网参数
                    var node_ethernet_parameter = root_xele.Element("ethernet_parameter");
                    if (node_ethernet_parameter.Element("ethernet_apply") != null) io_parameter.ethernet_apply = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_apply").Value);
                    if (node_ethernet_parameter.Element("ethernet_protocol") != null) io_parameter.ethernet_protocol = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_protocol").Value);
                    if (node_ethernet_parameter.Element("ethernet_mode") != null) io_parameter.ethernet_mode = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_mode").Value);
                    if (node_ethernet_parameter.Element("ethernet_add_enter") != null) io_parameter.ethernet_add_enter = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_add_enter").Value);
                    if (node_ethernet_parameter.Element("ethernet_ip_address") != null) io_parameter.ethernet_ip_address = (node_ethernet_parameter.Element("ethernet_ip_address").Value).ToString();
                    if (node_ethernet_parameter.Element("ethernet_port") != null) io_parameter.ethernet_port = Convert.ToInt16(node_ethernet_parameter.Element("ethernet_port").Value);
                }
            }
            catch (Exception)
            {


            }
        }

        public void save_io_parameter()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\io\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                //IO
                XElement root_xel_io = new XElement("io_parameter");
                XElement io_apply = new XElement("io_apply", io_parameter.io_apply);
                XElement io_type = new XElement("io_type", io_parameter.io_type);
                XElement signal_type = new XElement("signal_type", io_parameter.signal_type);
                XElement pulse_width = new XElement("pulse_width", io_parameter.pulse_width);
                XElement io_control_mode = new XElement("io_control_mode", io_parameter.io_control_mode);
                XElement ready_source = new XElement("ready_source", io_parameter.ready_source);
                XElement pro_source = new XElement("pro_source", io_parameter.pro_source);

                XElement root_cam_source = new XElement("cam_source");
                for (int i = 0; i < 6; i++)
                {
                    XElement root_cam_local = new XElement("cam" + (i + 1).ToString());
                    XElement trigger_source = new XElement("trigger_source", io_parameter.trigger_source[i]);
                    XElement ok_source = new XElement("ok_source", io_parameter.ok_source[i]);
                    XElement ng_source = new XElement("ng_source", io_parameter.ng_source[i]);
                    XElement eoc_source = new XElement("eoc_source", io_parameter.eoc_source[i]);

                    root_cam_local.Add(trigger_source);
                    root_cam_local.Add(ok_source);
                    root_cam_local.Add(ng_source);
                    root_cam_local.Add(eoc_source);
                    root_cam_source.Add(root_cam_local);
                }

                //RS232
                XElement root_xel_rs232 = new XElement("rs232_parameter");
                XElement rs232_apply = new XElement("rs232_apply", io_parameter.rs232_apply);
                XElement comm_protocol = new XElement("comm_protocol", io_parameter.comm_protocol);
                XElement comm_port = new XElement("comm_port", io_parameter.comm_port);
                XElement comm_baud_rate = new XElement("comm_baud_rate", io_parameter.comm_baud_rate);
                XElement comm_parity = new XElement("comm_parity", io_parameter.comm_parity);
                XElement comm_data_bit = new XElement("comm_data_bit", io_parameter.comm_data_bit);
                XElement comm_stop_bit = new XElement("comm_stop_bit", io_parameter.comm_stop_bit);

                //ethernet
                XElement root_xel_ethernet = new XElement("ethernet_parameter");
                XElement ethernet_apply = new XElement("ethernet_apply", io_parameter.ethernet_apply);
                XElement ethernet_protocol = new XElement("ethernet_protocol", io_parameter.ethernet_protocol);
                XElement ethernet_mode = new XElement("ethernet_mode", io_parameter.ethernet_mode);
                XElement ethernet_add_enter = new XElement("ethernet_add_enter", io_parameter.ethernet_add_enter);
                XElement ethernet_ip_address = new XElement("ethernet_ip_address", io_parameter.ethernet_ip_address);
                XElement ethernet_port = new XElement("ethernet_port", io_parameter.ethernet_port);

                root_xel_io.Add(io_apply);
                root_xel_io.Add(io_type);
                root_xel_io.Add(signal_type);
                root_xel_io.Add(pulse_width);
                root_xel_io.Add(io_control_mode);
                root_xel_io.Add(ready_source);
                root_xel_io.Add(pro_source);
                root_xel_io.Add(root_cam_source);

                root_xel_rs232.Add(rs232_apply);
                root_xel_rs232.Add(comm_protocol);
                root_xel_rs232.Add(comm_port);
                root_xel_rs232.Add(comm_baud_rate);
                root_xel_rs232.Add(comm_parity);
                root_xel_rs232.Add(comm_data_bit);
                root_xel_rs232.Add(comm_stop_bit);

                root_xel_ethernet.Add(ethernet_apply);
                root_xel_ethernet.Add(ethernet_protocol);
                root_xel_ethernet.Add(ethernet_mode);
                root_xel_ethernet.Add(ethernet_add_enter);
                root_xel_ethernet.Add(ethernet_ip_address);
                root_xel_ethernet.Add(ethernet_port);

                root_xel.Add(root_xel_io);
                root_xel.Add(root_xel_rs232);
                root_xel.Add(root_xel_ethernet);

                XDoc.Add(root_xel);

                string FileName = "io_configure.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (Exception ex)
            {


            }
        }


    }

    //配置参数结构体
    public class SysConfigureParameter
    {
        public int acquisition_interface { get; set; } = 0;
        public int camera_product { get; set; } = 0;
        public int trigger_mode { get; set; } = 0;
        public int view_layout { get; set; } = 0;
        public int trigger_interval_time { get; set; } = 10;
        public int img_save_ok { get; set; } = 0;
        public int img_save_ng { get; set; } = 0;
        public int img_save_identification { get; set; } = 0;
        public int data_save { get; set; } = 0;
        public int data_export_mode { get; set; } = 0;
        public int product_mix_detect { get; set; } = 0;
        public int img_font_size { get; set; } = 20;
        public int screenshot_font_size { get; set; } = 60;
        public int multiple_match_apply { get; set; } = 0;
        public int auto_switch_program { get; set; } = 0;
        public int img_save_day { get; set; } = 60;
        public int save_path { get; set; } = 1;

        public int display_count { get; set; } = 1;

    }

    public class SYSTEM_DATA_OFFSET
    {
        public int x_offset_judge_apply { get; set; } = 0;
        public int y_offset_judge_apply { get; set; } = 0;
        public int a_offset_judge_apply { get; set; } = 0;

        public int x_reverse_apply { get; set; } = 0;
        public int y_reverse_apply { get; set; } = 0;
        public int a_reverse_apply { get; set; } = 0;

        public double x_lower { get; set; } = 0;
        public double x_upper { get; set; } = 10;
        public double y_lower { get; set; } = 0;
        public double y_upper { get; set; } = 10;
        public double a_lower { get; set; } = 0;
        public double a_upper { get; set; } = 10;
        public double x_offset { get; set; } = 0;
        public double y_offset { get; set; } = 0;
        public double a_offset { get; set; } = 0;

    }

    public class SYSTEM_CAM_ADVANCED
    {
        public int advanced_configure_apply { get; set; } = 0;

        public int acquisition_interface { get; set; } = 0;
        public string[] camera_port { get; set; } = { "", "", "", "", "", "" };
        public int[] camera_product { get; set; } = { 0, 0, 0, 0, 0, 0 };

    }

    public class IO_PARAMETER
    {
        //IO
        public int io_apply { get; set; } = 0;
        public int io_type { get; set; } = 0;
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
        public string ethernet_ip_address { get; set; } = "127.0.0.1";


    };

}
