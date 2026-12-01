using HalconDotNet;
using System;
using System.Windows.Forms;

namespace View_Configure
{
    public partial class Form_main : Form
    {
        FileOperate fileoperate = new FileOperate();

        public Form_main()
        {
            InitializeComponent();

            comboBox_cam_product.Items.Add("大恒");
            comboBox_cam_product.Items.Add("海康");
            comboBox_cam_product.Items.Add("巴斯勒");
            comboBox_cam_product.Items.Add("大华");
            comboBox_cam_product.Items.Add("迈德威视");

            comboBox_acquisition_interface.Items.Add("GigEVision2");
            comboBox_acquisition_interface.Items.Add("USB3Vision");
            comboBox_acquisition_interface.Items.Add("MVision");
            comboBox_acquisition_interface.Items.Add("HMV3rdParty");
            comboBox_acquisition_interface.Items.Add("MindVision17_X64");

            comboBox_view_layout.Items.Add("1画面");
            comboBox_view_layout.Items.Add("2画面");
            comboBox_view_layout.Items.Add("3画面");
            comboBox_view_layout.Items.Add("4画面");
            comboBox_view_layout.Items.Add("5画面");
            comboBox_view_layout.Items.Add("6画面");
            comboBox_view_layout.Items.Add("7画面");
            comboBox_view_layout.Items.Add("8画面");
            comboBox_view_layout.Items.Add("9画面");
        }

        private void Form_main_Load(object sender, EventArgs e)
        {
          
            read_configure();

            SystemConfigure.GetInstance.read_io_parameter();
            SystemConfigure.GetInstance.ReadSystemConfigure();
            SystemConfigure.GetInstance.read_advanced_cam_parameter();

            comboBox_acquisition_interface.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.acquisition_interface;
            comboBox_cam_product.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.camera_product;
            comboBox_view_layout.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.view_layout;

            checkBox_io_board_apply.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.io_parameter.io_apply);
            checkBox_io_rs232_apply.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.io_parameter.rs232_apply);
            checkBox_io_ethernet_apply.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.io_parameter.ethernet_apply);



        }

        private void button_system_advanced_Click(object sender, EventArgs e)
        {
            try
            {
                Form_Cam_Configure_Advanced from = new Form_Cam_Configure_Advanced();
                from.ShowDialog();

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            try
            {
                //首先读取参数信息
                SystemConfigure.GetInstance.ReadSystemConfigure();

                SystemConfigure.GetInstance.SysConfigurePara.acquisition_interface = comboBox_acquisition_interface.SelectedIndex;
                SystemConfigure.GetInstance.SysConfigurePara.camera_product = comboBox_cam_product.SelectedIndex;
                SystemConfigure.GetInstance.SysConfigurePara.view_layout = comboBox_view_layout.SelectedIndex;

                SystemConfigure.GetInstance.SaveSystemConfigure();

                MessageBox.Show("配置成功!");

            }
            catch (Exception)
            {


            }

        }

        private void button_save2_Click(object sender, EventArgs e)
        {
            try
            {
                fileoperate.IniWriteValue("检测工具", "边缘检测", Convert.ToInt16(checkBox_edge_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "面积检测", Convert.ToInt16(checkBox_area_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "拟合圆心", Convert.ToInt16(checkBox_fitcircle_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "亮度检测", Convert.ToInt16(checkBox_intensity_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "颜色面积", Convert.ToInt16(checkBox_color_area_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "缺陷检测", Convert.ToInt16(checkBox_defect_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "划伤检测", Convert.ToInt16(checkBox_scratch_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "条码识别", Convert.ToInt16(checkBox_code_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "字符识别", Convert.ToInt16(checkBox_ocr_apply.Checked).ToString(), "D:\\Configure.ini");
                fileoperate.IniWriteValue("检测工具", "计算", Convert.ToInt16(checkBox_calculate_apply.Checked).ToString(), "D:\\Configure.ini");

                MessageBox.Show("配置成功!");
            }
            catch (Exception)
            {

            }
        }

        private void read_configure()
        {
            try
            {
                if (fileoperate.FileExist("D:\\", "Configure.ini"))
                {
                    checkBox_edge_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "边缘检测", "D:\\Configure.ini")));
                    checkBox_area_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "面积检测", "D:\\Configure.ini")));
                    checkBox_fitcircle_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "拟合圆心", "D:\\Configure.ini")));
                    checkBox_intensity_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "亮度检测", "D:\\Configure.ini")));
                    checkBox_color_area_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "颜色面积", "D:\\Configure.ini")));
                    checkBox_defect_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "缺陷检测", "D:\\Configure.ini")));
                    checkBox_scratch_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "划伤检测", "D:\\Configure.ini")));
                    checkBox_code_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "条码识别", "D:\\Configure.ini")));
                    checkBox_ocr_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "字符识别", "D:\\Configure.ini")));
                    checkBox_calculate_apply.Checked = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("检测工具", "计算", "D:\\Configure.ini")));
                }
                else
                {
                    checkBox_edge_apply.Checked = true;
                    checkBox_area_apply.Checked = true;
                    checkBox_fitcircle_apply.Checked = true;
                    checkBox_intensity_apply.Checked = true;
                    checkBox_color_area_apply.Checked = true;
                    checkBox_defect_apply.Checked = true;
                    checkBox_scratch_apply.Checked = true;
                    checkBox_code_apply.Checked = true;
                    checkBox_ocr_apply.Checked = true;
                    checkBox_calculate_apply.Checked = true;
                }
            }
            catch (Exception e)
            {

            }
        }

        private void button_io_save_Click(object sender, EventArgs e)
        {
            try
            {
                SystemConfigure.GetInstance.read_io_parameter();


                SystemConfigure.GetInstance.io_parameter.io_apply = Convert.ToInt16(checkBox_io_board_apply.Checked);
                SystemConfigure.GetInstance.io_parameter.rs232_apply = Convert.ToInt16(checkBox_io_rs232_apply.Checked);
                SystemConfigure.GetInstance.io_parameter.ethernet_apply = Convert.ToInt16(checkBox_io_ethernet_apply.Checked);

                SystemConfigure.GetInstance.save_io_parameter();
              
            }
            catch (System.Exception ex)
            {

            }

        }





    }
}
