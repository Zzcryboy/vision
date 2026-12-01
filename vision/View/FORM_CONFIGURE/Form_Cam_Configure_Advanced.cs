using HalconDotNet;
using System;
using System.Windows.Forms;

namespace vision
{
    public partial class Form_Cam_Configure_Advanced : Form
    {

        HTuple DeviceListGigE;

        public Form_Cam_Configure_Advanced()
        {
            InitializeComponent();

            comboBox_cam_product1.Items.Add("大恒");
            comboBox_cam_product1.Items.Add("海康");
            comboBox_cam_product1.Items.Add("巴斯勒");
            comboBox_cam_product1.Items.Add("大华");
            comboBox_cam_product1.Items.Add("迈德威视");

            comboBox_cam_product2.Items.Add("大恒");
            comboBox_cam_product2.Items.Add("海康");
            comboBox_cam_product2.Items.Add("巴斯勒");
            comboBox_cam_product2.Items.Add("大华");
            comboBox_cam_product2.Items.Add("迈德威视");

            comboBox_cam_product3.Items.Add("大恒");
            comboBox_cam_product3.Items.Add("海康");
            comboBox_cam_product3.Items.Add("巴斯勒");
            comboBox_cam_product3.Items.Add("大华");
            comboBox_cam_product3.Items.Add("迈德威视");

            comboBox_cam_product4.Items.Add("大恒");
            comboBox_cam_product4.Items.Add("海康");
            comboBox_cam_product4.Items.Add("巴斯勒");
            comboBox_cam_product4.Items.Add("大华");
            comboBox_cam_product4.Items.Add("迈德威视");

            comboBox_cam_product5.Items.Add("大恒");
            comboBox_cam_product5.Items.Add("海康");
            comboBox_cam_product5.Items.Add("巴斯勒");
            comboBox_cam_product5.Items.Add("迈德威视");

            comboBox_cam_product6.Items.Add("大恒");
            comboBox_cam_product6.Items.Add("海康");
            comboBox_cam_product6.Items.Add("巴斯勒");
            comboBox_cam_product6.Items.Add("大华");
            comboBox_cam_product6.Items.Add("迈德威视");

            comboBox_cam_product7.Items.Add("大恒");
            comboBox_cam_product7.Items.Add("海康");
            comboBox_cam_product7.Items.Add("巴斯勒");
            comboBox_cam_product7.Items.Add("大华");
            comboBox_cam_product7.Items.Add("迈德威视");

            comboBox_cam_product8.Items.Add("大恒");
            comboBox_cam_product8.Items.Add("海康");
            comboBox_cam_product8.Items.Add("巴斯勒");
            comboBox_cam_product8.Items.Add("大华");
            comboBox_cam_product8.Items.Add("迈德威视");

            comboBox_cam_product9.Items.Add("大恒");
            comboBox_cam_product9.Items.Add("海康");
            comboBox_cam_product9.Items.Add("巴斯勒");
            comboBox_cam_product9.Items.Add("大华");
            comboBox_cam_product9.Items.Add("迈德威视");

            comboBox_acquisition_interface.Items.Add("GigEVision2");
            comboBox_acquisition_interface.Items.Add("USB3Vision");
            comboBox_acquisition_interface.Items.Add("MVision");
            comboBox_acquisition_interface.Items.Add("HMV3rdParty");
            comboBox_acquisition_interface.Items.Add("MindVision17_X64");
            comboBox_acquisition_interface.Items.Add("GenICamTL");

            //加载相机列表
            comboBox_cam_port1.Items.Add("模拟文件");
            comboBox_cam_port2.Items.Add("模拟文件");
            comboBox_cam_port3.Items.Add("模拟文件");
            comboBox_cam_port4.Items.Add("模拟文件");
            comboBox_cam_port5.Items.Add("模拟文件");
            comboBox_cam_port6.Items.Add("模拟文件");
            comboBox_cam_port7.Items.Add("模拟文件");
            comboBox_cam_port8.Items.Add("模拟文件");
            comboBox_cam_port9.Items.Add("模拟文件");

        }

        private void Form_Cam_Configure_Advanced_Load(object sender, EventArgs e)
        {

            SYSTEM_CAM_ADVANCED cam_advanced_parameter = SystemConfigure.GetInstance.cam_advanced_parameter;

            if (cam_advanced_parameter.advanced_configure_apply == 1) comboBox_acquisition_interface.SelectedIndex = cam_advanced_parameter.acquisition_interface;
            else comboBox_acquisition_interface.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.acquisition_interface;

            QueryCamera(comboBox_acquisition_interface.SelectedIndex);  //查询相机列表

            checkBox_advanced_configure.Checked = Convert.ToBoolean(cam_advanced_parameter.advanced_configure_apply);
            comboBox_cam_product1.SelectedIndex = cam_advanced_parameter.camera_product[0];
            comboBox_cam_product2.SelectedIndex = cam_advanced_parameter.camera_product[1];
            comboBox_cam_product3.SelectedIndex = cam_advanced_parameter.camera_product[2];
            comboBox_cam_product4.SelectedIndex = cam_advanced_parameter.camera_product[3];
            comboBox_cam_product5.SelectedIndex = cam_advanced_parameter.camera_product[4];
            comboBox_cam_product6.SelectedIndex = cam_advanced_parameter.camera_product[5];
            comboBox_cam_product7.SelectedIndex = cam_advanced_parameter.camera_product[6];
            comboBox_cam_product8.SelectedIndex = cam_advanced_parameter.camera_product[7];
            comboBox_cam_product9.SelectedIndex = cam_advanced_parameter.camera_product[8];

            //解析相机列表索引
            comboBox_cam_port1.SelectedIndex = get_cam_list(comboBox_cam_port1, cam_advanced_parameter.camera_port[0]);
            comboBox_cam_port2.SelectedIndex = get_cam_list(comboBox_cam_port2, cam_advanced_parameter.camera_port[1]);
            comboBox_cam_port3.SelectedIndex = get_cam_list(comboBox_cam_port3, cam_advanced_parameter.camera_port[2]);
            comboBox_cam_port4.SelectedIndex = get_cam_list(comboBox_cam_port4, cam_advanced_parameter.camera_port[3]);
            comboBox_cam_port5.SelectedIndex = get_cam_list(comboBox_cam_port5, cam_advanced_parameter.camera_port[4]);
            comboBox_cam_port6.SelectedIndex = get_cam_list(comboBox_cam_port6, cam_advanced_parameter.camera_port[5]);
            comboBox_cam_port7.SelectedIndex = get_cam_list(comboBox_cam_port7, cam_advanced_parameter.camera_port[6]);
            comboBox_cam_port8.SelectedIndex = get_cam_list(comboBox_cam_port8, cam_advanced_parameter.camera_port[7]);
            comboBox_cam_port9.SelectedIndex = get_cam_list(comboBox_cam_port9, cam_advanced_parameter.camera_port[8]);

            updata_cam_state(checkBox_advanced_configure.Checked);

        }

        private void button_save_Click(object sender, EventArgs e)
        {
            try
            {

                SystemConfigure.GetInstance.cam_advanced_parameter.advanced_configure_apply = Convert.ToInt16(checkBox_advanced_configure.Checked);
                SystemConfigure.GetInstance.cam_advanced_parameter.acquisition_interface = comboBox_acquisition_interface.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[0] = comboBox_cam_port1.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[1] = comboBox_cam_port2.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[2] = comboBox_cam_port3.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[3] = comboBox_cam_port4.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[4] = comboBox_cam_port5.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[5] = comboBox_cam_port6.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[6] = comboBox_cam_port7.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[7] = comboBox_cam_port8.Text;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[8] = comboBox_cam_port9.Text;

                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[0] = comboBox_cam_product1.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[1] = comboBox_cam_product2.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[2] = comboBox_cam_product3.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[3] = comboBox_cam_product4.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[4] = comboBox_cam_product5.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[5] = comboBox_cam_product6.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[6] = comboBox_cam_product7.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[7] = comboBox_cam_product8.SelectedIndex;
                SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[8] = comboBox_cam_product9.SelectedIndex;

                SystemConfigure.GetInstance.save_advanced_cam_parameter();
            }
            catch (System.Exception ex)
            {

            }
        }

        private void QueryCamera(int acquisition_interface)
        {

            try
            {
                HTuple Information, interface_name;

                switch (acquisition_interface)
                {
                    case 0:
                        {
                            interface_name = "GigEVision2";
                            break;
                        }
                    case 1:
                        {
                            interface_name = "USB3Vision";
                            break;
                        }
                    case 2:
                        {
                            interface_name = "MVision";
                            break;
                        }
                    case 3:
                        {
                            interface_name = "HMV3rdParty";
                            break;
                        }
                    case 4:
                        {
                            interface_name = "MindVision17_X64";
                            break;
                        }
                    case 5:
                        {
                            interface_name = "GenICamTL";
                            break;
                        }
                    default:
                        {
                            interface_name = "GigEVision2";
                            break;
                        }

                }

                if (interface_name == "GigEVision2" || interface_name == "GenICamTL") HOperatorSet.InfoFramegrabber(interface_name, "info_boards", out Information, out DeviceListGigE);
                else HOperatorSet.InfoFramegrabber(interface_name, "device", out Information, out DeviceListGigE);

                DeviceListGigE = DeviceListGigE.TupleSort();

                if (DeviceListGigE.Length > 0)
                {
                    for (int i = 0; i < DeviceListGigE.Length; i++)
                    {
                        comboBox_cam_port1.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port2.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port3.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port4.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port5.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port6.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port7.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port8.Items.Add(DeviceListGigE[i].S.ToString());
                        comboBox_cam_port9.Items.Add(DeviceListGigE[i].S.ToString());
                    }

                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private int get_cam_list(ComboBox handle, HTuple current_cam_list_string)
        {
            int cursel = 0;

            try
            {
                for (int i = 0; i < handle.Items.Count; i++)
                {
                    if (current_cam_list_string == handle.Items[i].ToString())
                    {
                        cursel = i;
                        break;
                    }
                }
            }
            catch (System.Exception ex)
            {

            }

            return cursel;
        }

        private void updata_cam_state(bool state)
        {
            try
            {

                if (state)
                {
                    switch (Memery_Operate.define_camera_no)
                    {
                        case 1:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = false;
                                groupBox_cam3.Enabled = false;
                                groupBox_cam4.Enabled = false;
                                groupBox_cam5.Enabled = false;
                                groupBox_cam6.Enabled = false;
                                groupBox_cam7.Enabled = false;
                                groupBox_cam8.Enabled = false;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 2:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = false;
                                groupBox_cam4.Enabled = false;
                                groupBox_cam5.Enabled = false;
                                groupBox_cam6.Enabled = false;
                                groupBox_cam7.Enabled = false;
                                groupBox_cam8.Enabled = false;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 3:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = true;
                                groupBox_cam4.Enabled = false;
                                groupBox_cam5.Enabled = false;
                                groupBox_cam6.Enabled = false;
                                groupBox_cam7.Enabled = false;
                                groupBox_cam8.Enabled = false;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 4:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = true;
                                groupBox_cam4.Enabled = true;
                                groupBox_cam5.Enabled = false;
                                groupBox_cam6.Enabled = false;
                                groupBox_cam7.Enabled = false;
                                groupBox_cam8.Enabled = false;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 5:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = true;
                                groupBox_cam4.Enabled = true;
                                groupBox_cam5.Enabled = true;
                                groupBox_cam6.Enabled = false;
                                groupBox_cam7.Enabled = false;
                                groupBox_cam8.Enabled = false;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 6:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = true;
                                groupBox_cam4.Enabled = true;
                                groupBox_cam5.Enabled = true;
                                groupBox_cam6.Enabled = true;
                                groupBox_cam7.Enabled = false;
                                groupBox_cam8.Enabled = false;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 7:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = true;
                                groupBox_cam4.Enabled = true;
                                groupBox_cam5.Enabled = true;
                                groupBox_cam6.Enabled = true;
                                groupBox_cam7.Enabled = true;
                                groupBox_cam8.Enabled = false;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 8:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = true;
                                groupBox_cam4.Enabled = true;
                                groupBox_cam5.Enabled = true;
                                groupBox_cam6.Enabled = true;
                                groupBox_cam7.Enabled = true;
                                groupBox_cam8.Enabled = true;
                                groupBox_cam9.Enabled = false;
                                break;
                            }
                        case 9:
                            {
                                groupBox_cam1.Enabled = true;
                                groupBox_cam2.Enabled = true;
                                groupBox_cam3.Enabled = true;
                                groupBox_cam4.Enabled = true;
                                groupBox_cam5.Enabled = true;
                                groupBox_cam6.Enabled = true;
                                groupBox_cam7.Enabled = true;
                                groupBox_cam8.Enabled = true;
                                groupBox_cam9.Enabled = true;
                                break;
                            }
                    }
                }
                else
                {
                    groupBox_cam1.Enabled = false;
                    groupBox_cam2.Enabled = false;
                    groupBox_cam3.Enabled = false;
                    groupBox_cam4.Enabled = false;
                    groupBox_cam5.Enabled = false;
                    groupBox_cam6.Enabled = false;
                    groupBox_cam7.Enabled = false;
                    groupBox_cam8.Enabled = false;
                    groupBox_cam9.Enabled = false;
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void checkBox_advanced_configure_CheckedChanged(object sender, EventArgs e)
        {
            updata_cam_state(checkBox_advanced_configure.Checked);
        }

        private void button_cam_list_refresh_Click(object sender, EventArgs e)
        {
            try
            {
                SYSTEM_CAM_ADVANCED cam_advanced_parameter = SystemConfigure.GetInstance.cam_advanced_parameter;

                comboBox_cam_port1.Items.Clear();
                comboBox_cam_port2.Items.Clear();
                comboBox_cam_port3.Items.Clear();
                comboBox_cam_port4.Items.Clear();
                comboBox_cam_port5.Items.Clear();
                comboBox_cam_port6.Items.Clear();
                comboBox_cam_port7.Items.Clear();
                comboBox_cam_port8.Items.Clear();
                comboBox_cam_port9.Items.Clear();

                //加载相机列表
                comboBox_cam_port1.Items.Add("模拟文件");
                comboBox_cam_port2.Items.Add("模拟文件");
                comboBox_cam_port3.Items.Add("模拟文件");
                comboBox_cam_port4.Items.Add("模拟文件");
                comboBox_cam_port5.Items.Add("模拟文件");
                comboBox_cam_port6.Items.Add("模拟文件");
                comboBox_cam_port7.Items.Add("模拟文件");
                comboBox_cam_port8.Items.Add("模拟文件");
                comboBox_cam_port9.Items.Add("模拟文件");

                QueryCamera(comboBox_acquisition_interface.SelectedIndex);  //查询相机列表


                checkBox_advanced_configure.Checked = Convert.ToBoolean(cam_advanced_parameter.advanced_configure_apply);
                comboBox_cam_product1.SelectedIndex = cam_advanced_parameter.camera_product[0];
                comboBox_cam_product2.SelectedIndex = cam_advanced_parameter.camera_product[1];
                comboBox_cam_product3.SelectedIndex = cam_advanced_parameter.camera_product[2];
                comboBox_cam_product4.SelectedIndex = cam_advanced_parameter.camera_product[3];
                comboBox_cam_product5.SelectedIndex = cam_advanced_parameter.camera_product[4];
                comboBox_cam_product6.SelectedIndex = cam_advanced_parameter.camera_product[5];
                comboBox_cam_product7.SelectedIndex = cam_advanced_parameter.camera_product[6];
                comboBox_cam_product8.SelectedIndex = cam_advanced_parameter.camera_product[7];
                comboBox_cam_product9.SelectedIndex = cam_advanced_parameter.camera_product[8];

                //解析相机列表索引
                comboBox_cam_port1.SelectedIndex = get_cam_list(comboBox_cam_port1, cam_advanced_parameter.camera_port[0]);
                comboBox_cam_port2.SelectedIndex = get_cam_list(comboBox_cam_port2, cam_advanced_parameter.camera_port[1]);
                comboBox_cam_port3.SelectedIndex = get_cam_list(comboBox_cam_port3, cam_advanced_parameter.camera_port[2]);
                comboBox_cam_port4.SelectedIndex = get_cam_list(comboBox_cam_port4, cam_advanced_parameter.camera_port[3]);
                comboBox_cam_port5.SelectedIndex = get_cam_list(comboBox_cam_port5, cam_advanced_parameter.camera_port[4]);
                comboBox_cam_port6.SelectedIndex = get_cam_list(comboBox_cam_port6, cam_advanced_parameter.camera_port[5]);
                comboBox_cam_port7.SelectedIndex = get_cam_list(comboBox_cam_port7, cam_advanced_parameter.camera_port[6]);
                comboBox_cam_port8.SelectedIndex = get_cam_list(comboBox_cam_port8, cam_advanced_parameter.camera_port[7]);
                comboBox_cam_port9.SelectedIndex = get_cam_list(comboBox_cam_port9, cam_advanced_parameter.camera_port[8]);
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
