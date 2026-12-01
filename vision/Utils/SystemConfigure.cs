using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Media3D;
using System.Xml.Linq;

namespace vision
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
        private bool isInit = false;

        public bool IsInit { get { return isInit; } }

        FileOperate FileOP = new FileOperate();

        //初始化变量
        public SysConfigureParameter SysConfigurePara = new SysConfigureParameter();
        public SYSTEM_CAM_ADVANCED cam_advanced_parameter = new SYSTEM_CAM_ADVANCED();
        public SYSTEM_Global_Settings system_global_settings = new SYSTEM_Global_Settings();
        public SYSTEM_DATA_CONFIGURE system_configure = new SYSTEM_DATA_CONFIGURE();
        public List<GLOBAL_ACCURATE_OFFSET>[] system_accurate_offset = new List<GLOBAL_ACCURATE_OFFSET>[Memery_Operate.define_camera_no];

        //初始化
        public void _init(int program, bool b_read_offset)
        {
            if (b_read_offset)
            {
                int cam_no = 0;
                List<string> cam_list = new List<string>();

                string ProgramName = "PM" + program.ToString();
                string FilePath = Environment.CurrentDirectory + "\\configure\\" + ProgramName + "\\";
                FileOP.GetFolderName(FilePath, ref cam_list);

                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    system_accurate_offset[i] = new List<GLOBAL_ACCURATE_OFFSET>();
                }

                for (int i = 0; i < cam_list.Count; i++)  //for camera
                {
                    cam_no = Convert.ToInt16(cam_list[i].Substring(3, cam_list[i].Length - 3)) - 1;

                    if (cam_no < Memery_Operate.define_camera_no)
                    {
   
                        read_accurate_offset_data(cam_no);
                    }

                }
            }

            read_system_configure();
            read_advanced_cam_parameter();
            ReadSystemConfigure();
            read_global_settings();

            isInit = true;

        }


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
                XElement img_font_size = new XElement("img_font_size", SysConfigurePara.img_font_size);
                XElement trigger_interval_time = new XElement("trigger_interval_time", SysConfigurePara.trigger_interval_time);
                XElement img_save_day = new XElement("img_save_day", SysConfigurePara.img_save_day);
                XElement save_path = new XElement("save_path", SysConfigurePara.save_path);
                XElement display_count = new XElement("display_count", SysConfigurePara.display_count);
                XElement set_pluse = new XElement("set_pluse", SysConfigurePara.set_pluse);

                root_xel.Add(acquisition_interface);
                root_xel.Add(camera_product);
                root_xel.Add(trigger_mode);
                root_xel.Add(view_layout);
                root_xel.Add(img_save_ok);
                root_xel.Add(img_save_ng);
                root_xel.Add(img_save_identification);
                root_xel.Add(data_save);
                root_xel.Add(img_font_size);
                root_xel.Add(trigger_interval_time);
                root_xel.Add(img_save_day);
                root_xel.Add(save_path);
                root_xel.Add(display_count);
                root_xel.Add(set_pluse);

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
                    if (root_xele.Element("img_font_size") != null) SysConfigurePara.img_font_size = Convert.ToInt16(root_xele.Element("img_font_size").Value);
                    if (root_xele.Element("trigger_interval_time") != null) SysConfigurePara.trigger_interval_time = Convert.ToInt16(root_xele.Element("trigger_interval_time").Value);
                    if (root_xele.Element("img_save_day") != null) SysConfigurePara.img_save_day = Convert.ToInt16(root_xele.Element("img_save_day").Value);
                    if (root_xele.Element("save_path") != null) SysConfigurePara.save_path = Convert.ToInt16(root_xele.Element("save_path").Value);
                    if (root_xele.Element("display_count") != null) SysConfigurePara.display_count = Convert.ToInt16(root_xele.Element("display_count").Value);
                    if (root_xele.Element("set_pluse") != null) SysConfigurePara.set_pluse = Convert.ToInt32(root_xele.Element("set_pluse").Value);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        public void save_system_configure()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                string FileName = "system_configure.xml";

                //1、创建一个XDocument对象
                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));

                //2、创建一个根元素
                XElement root_xel = new XElement("Configure");

                XElement packag_count = new XElement("packag_count", system_configure.packag_count);
                XElement move1 = new XElement("move1", system_configure.move1);
                XElement move2 = new XElement("move2", system_configure.move2);
                XElement move3 = new XElement("move3", system_configure.move3);
                XElement delay_time = new XElement("delay_time", system_configure.delay_time);
                XElement delay_time2 = new XElement("delay_time2", system_configure.delay_time2);
                XElement delay_time3 = new XElement("delay_time3", system_configure.delay_time3);

                root_xel.Add(packag_count);
                root_xel.Add(move1);
                root_xel.Add(move2);
                root_xel.Add(move3);
                root_xel.Add(delay_time);
                root_xel.Add(delay_time2);
                root_xel.Add(delay_time3);

                XDoc.Add(root_xel);
                XDoc.Save(FilePath + FileName);


            }
            catch (System.Exception ex)
            {

            }

        }

        public void read_system_configure()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\";
                string FileName = "system_configure.xml";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("packag_count") != null) system_configure.packag_count = Convert.ToInt16(root_xele.Element("packag_count").Value);
                    if (root_xele.Element("move1") != null) system_configure.move1 = Convert.ToInt16(root_xele.Element("move1").Value);
                    if (root_xele.Element("move2") != null) system_configure.move2 = Convert.ToInt16(root_xele.Element("move2").Value);
                    if (root_xele.Element("move3") != null) system_configure.move3 = Convert.ToInt16(root_xele.Element("move3").Value);
                    if (root_xele.Element("delay_time") != null) system_configure.delay_time = Convert.ToInt16(root_xele.Element("delay_time").Value);
                    if (root_xele.Element("delay_time2") != null) system_configure.delay_time2 = Convert.ToInt16(root_xele.Element("delay_time2").Value);
                    if (root_xele.Element("delay_time3") != null) system_configure.delay_time3 = Convert.ToInt16(root_xele.Element("delay_time3").Value);
                }
                else
                {
                    system_configure.packag_count = 2001;
                    system_configure.move1 = 0;
                    system_configure.move2 = 0;
                    system_configure.move3 = 0;
                    system_configure.delay_time=1000;
                    system_configure.delay_time2 = 1000;
                    system_configure.delay_time3 = 1000;
                }
            }
            catch (System.Exception ex)
            {

            }

        }

        public void read_accurate_offset_data(int camera)
        {
            try
            {
                int row_count, column_count;
                double _data = 0;
                double[] data = new double[5];
                GLOBAL_ACCURATE_OFFSET local_offset = new GLOBAL_ACCURATE_OFFSET();

                string cam_name = "CAM" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\configure\\" + GlobalVariables.global_input_varible.program_name + "\\" + cam_name + "\\";
                string FileName = "accurate_offset.xml";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    system_accurate_offset[camera].Clear();

                    row_count = root_xele.Elements().Count();
                    for (int i = 0; i < row_count - 1; i++)
                    {
                        var node_row = root_xele.Descendants("row" + (i + 1).ToString());
                        var node_column = node_row.FirstOrDefault();  //获取子项目

                        if (node_column != null)
                        {
                            column_count = node_column.Elements().Count();
                            for (int j = 0; j < column_count; j++)
                            {
                                _data = 0;
                                if (node_row.FirstOrDefault().Element("column" + (j + 1).ToString()) != null) _data = Convert.ToDouble(node_row.FirstOrDefault().Element("column" + (j + 1).ToString()).Value);

                                if (j == 0) local_offset.order = _data;
                                else if (j == 1) local_offset.lower = _data;
                                else if (j == 2) local_offset.upper = _data;
                                else if (j == 3) local_offset.offset = _data;
                            }

                            system_accurate_offset[camera].Add(local_offset);

                        }
                    }
                }
            }
            catch (System.Exception ex)
            {

            }

        }


        public void save_global_settings()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\system\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                string FileName = "system_global_settings.xml";

                //1、创建一个XDocument对象
                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));

                //2、创建一个根元素
                XElement root_xel = new XElement("Configure");

                XElement date_out_mode = new XElement("date_out_mode", system_global_settings.date_out_mode);
                XElement cam_dist = new XElement("cam_dist", system_global_settings.cam_dist);
                XElement angle_scale = new XElement("angle_scale", system_global_settings.angle_scale);
                XElement mes_apply = new XElement("mes_apply", system_global_settings.mes_apply);
                XElement post_address = new XElement("post_address", system_global_settings.post_address);
                XElement device_code = new XElement("device_code", system_global_settings.device_code);
                XElement sfcNo = new XElement("sfcNo", system_global_settings.sfcNo);

                root_xel.Add(date_out_mode);
                root_xel.Add(cam_dist);
                root_xel.Add(angle_scale);
                root_xel.Add(mes_apply);
                root_xel.Add(post_address);
                root_xel.Add(device_code);
                root_xel.Add(sfcNo);

                XDoc.Add(root_xel);
                XDoc.Save(FilePath + FileName);


            }
            catch (System.Exception ex)
            {

            }

        }

        public void read_global_settings()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\system\\";
                string FileName = "system_global_settings.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("date_out_mode") != null) system_global_settings.date_out_mode = Convert.ToInt16(root_xele.Element("date_out_mode").Value);
                    if (root_xele.Element("cam_dist") != null) system_global_settings.cam_dist = Convert.ToDouble(root_xele.Element("cam_dist").Value);
                    if (root_xele.Element("angle_scale") != null) system_global_settings.angle_scale = Convert.ToDouble(root_xele.Element("angle_scale").Value);
                    if (root_xele.Element("mes_apply") != null) system_global_settings.mes_apply = Convert.ToInt16(root_xele.Element("mes_apply").Value);
                    if (root_xele.Element("post_address") != null) system_global_settings.post_address = Convert.ToString(root_xele.Element("post_address").Value);
                    if (root_xele.Element("device_code") != null) system_global_settings.device_code = Convert.ToString(root_xele.Element("device_code").Value);
                    if (root_xele.Element("sfcNo") != null) system_global_settings.sfcNo = Convert.ToString(root_xele.Element("sfcNo").Value);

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
                XElement camera_port7 = new XElement("camera_port7", cam_advanced_parameter.camera_port[6]);
                XElement camera_port8 = new XElement("camera_port8", cam_advanced_parameter.camera_port[7]);
                XElement camera_port9 = new XElement("camera_port9", cam_advanced_parameter.camera_port[8]);
                XElement camera_product1 = new XElement("camera_product1", cam_advanced_parameter.camera_product[0]);
                XElement camera_product2 = new XElement("camera_product2", cam_advanced_parameter.camera_product[1]);
                XElement camera_product3 = new XElement("camera_product3", cam_advanced_parameter.camera_product[2]);
                XElement camera_product4 = new XElement("camera_product4", cam_advanced_parameter.camera_product[3]);
                XElement camera_product5 = new XElement("camera_product5", cam_advanced_parameter.camera_product[4]);
                XElement camera_product6 = new XElement("camera_product6", cam_advanced_parameter.camera_product[5]);
                XElement camera_product7 = new XElement("camera_product7", cam_advanced_parameter.camera_product[6]);
                XElement camera_product8 = new XElement("camera_product8", cam_advanced_parameter.camera_product[7]);
                XElement camera_product9 = new XElement("camera_product9", cam_advanced_parameter.camera_product[8]);

                root_xel.Add(advanced_configure_apply);
                root_xel.Add(acquisition_interface);
                root_xel.Add(camera_port1);
                root_xel.Add(camera_port2);
                root_xel.Add(camera_port3);
                root_xel.Add(camera_port4);
                root_xel.Add(camera_port5);
                root_xel.Add(camera_port6);
                root_xel.Add(camera_port7);
                root_xel.Add(camera_port8);
                root_xel.Add(camera_port9);
                root_xel.Add(camera_product1);
                root_xel.Add(camera_product2);
                root_xel.Add(camera_product3);
                root_xel.Add(camera_product4);
                root_xel.Add(camera_product5);
                root_xel.Add(camera_product6);
                root_xel.Add(camera_product7);
                root_xel.Add(camera_product8);
                root_xel.Add(camera_product9);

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
                    if (root_xele.Element("camera_port7") != null) cam_advanced_parameter.camera_port[6] = root_xele.Element("camera_port7").Value;
                    if (root_xele.Element("camera_port8") != null) cam_advanced_parameter.camera_port[7] = root_xele.Element("camera_port8").Value;
                    if (root_xele.Element("camera_port9") != null) cam_advanced_parameter.camera_port[8] = root_xele.Element("camera_port9").Value;
                    if (root_xele.Element("camera_product1") != null) cam_advanced_parameter.camera_product[0] = Convert.ToInt16(root_xele.Element("camera_product1").Value);
                    if (root_xele.Element("camera_product2") != null) cam_advanced_parameter.camera_product[1] = Convert.ToInt16(root_xele.Element("camera_product2").Value);
                    if (root_xele.Element("camera_product3") != null) cam_advanced_parameter.camera_product[2] = Convert.ToInt16(root_xele.Element("camera_product3").Value);
                    if (root_xele.Element("camera_product4") != null) cam_advanced_parameter.camera_product[3] = Convert.ToInt16(root_xele.Element("camera_product4").Value);
                    if (root_xele.Element("camera_product5") != null) cam_advanced_parameter.camera_product[4] = Convert.ToInt16(root_xele.Element("camera_product5").Value);
                    if (root_xele.Element("camera_product6") != null) cam_advanced_parameter.camera_product[5] = Convert.ToInt16(root_xele.Element("camera_product6").Value);
                    if (root_xele.Element("camera_product7") != null) cam_advanced_parameter.camera_product[6] = Convert.ToInt16(root_xele.Element("camera_product7").Value);
                    if (root_xele.Element("camera_product8") != null) cam_advanced_parameter.camera_product[7] = Convert.ToInt16(root_xele.Element("camera_product8").Value);
                    if (root_xele.Element("camera_product9") != null) cam_advanced_parameter.camera_product[8] = Convert.ToInt16(root_xele.Element("camera_product9").Value);
                }

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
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
        public int img_font_size { get; set; } = 20;
        public int img_save_day { get; set; } = 60;
        public int save_path { get; set; } = 1;

        public int display_count { get; set; } = 1;

        public int set_pluse { get; set; } = 1;

    }

    public class SYSTEM_DATA_CONFIGURE
    {
        public int move1 { get; set; } = 0;
        public int move2 { get; set; } = 0;
        public int move3 { get; set; } = 0;

        public int packag_count { get; set; } = 2001;

        public int delay_time { get; set; } = 1000;
        public int delay_time2 { get; set; } = 1000;
        public int delay_time3 { get; set; } = 1000;


    }

    public class SYSTEM_Global_Settings
    {
        public int date_out_mode { get; set; } = 0;
        public double cam_dist { get; set; } = 170;
        public double angle_scale { get; set; } = 1;

        public int mes_apply { get; set; } = 0;
        public string post_address { get; set; } = "http://172.16.8.69:9009/api/ProductStationInSfcNo";
        public string device_code { get; set; } = "EOL-8275";
        public string sfcNo { get; set; } = "YT20180730-001";
    }

    public class SYSTEM_CAM_ADVANCED
    {
        public int advanced_configure_apply { get; set; } = 0;

        public int acquisition_interface { get; set; } = 0;
        public string[] camera_port { get; set; } = { "", "", "", "", "", "", "", "", "" };
        public int[] camera_product { get; set; } = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    }

    public class GLOBAL_ACCURATE_OFFSET
    {

        public double order { get; set; } = 0;
        public double lower { get; set; } = 0;
        public double upper { get; set; } = 0;
        public double offset { get; set; } = 0;
    }

}
