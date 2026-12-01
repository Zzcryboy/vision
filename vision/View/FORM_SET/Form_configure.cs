using Sunny.UI;
using System;
using System.Diagnostics;
using System.Windows.Forms;
using vision.Service;
using vision.View;

namespace vision.FORM_SET
{
    public partial class Form_configure : Form
    {
        Form_set ParentFrom = null;//主窗体

        int img_memery, camera, regedit;

        public Form_configure(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);

            init_control();
        }

        private void init_control()
        {
            comboBox_save_path.Items.Add("C:\\");
            comboBox_save_path.Items.Add("D:\\");
            comboBox_save_path.Items.Add("E:\\");
            comboBox_save_path.Items.Add("F:\\");
            comboBox_save_path.Items.Add("G:\\");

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
            comboBox_acquisition_interface.Items.Add("GenICamTL");

            comboBox_trigger_mode.Items.Add("软件触发");
            comboBox_trigger_mode.Items.Add("硬件触发");
            comboBox_trigger_mode.Items.Add("内部触发");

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

        private void updata_parameter(int tool_code)
        {
            try
            {
                //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.configure) return;

                Stopwatch sw_ccd = new Stopwatch();

                //读取模板匹配参数
                updata_configure_parameter();



            }
            catch (Exception)
            {

            }
        }

        private void updata_configure_parameter()
        {
            try
            {
                comboBox_acquisition_interface.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.acquisition_interface;
                comboBox_cam_product.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.camera_product;
                comboBox_trigger_mode.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.trigger_mode;
                comboBox_view_layout.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.view_layout;
                checkBox_ok_img_save.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.SysConfigurePara.img_save_ok);
                checkBox_ng_img_save.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.SysConfigurePara.img_save_ng);
                checkBox_save_identification_apply.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.SysConfigurePara.img_save_identification);
                checkBox_data_save.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.SysConfigurePara.data_save);
                textBox_font_size.Text = SystemConfigure.GetInstance.SysConfigurePara.img_font_size.ToString();
                textBox_trigger_interval.Text = SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time.ToString();
                textBox_img_save_day.Text = SystemConfigure.GetInstance.SysConfigurePara.img_save_day.ToString();
                comboBox_save_path.SelectedIndex = SystemConfigure.GetInstance.SysConfigurePara.save_path;
                checkBox_display_count.Checked = Convert.ToBoolean(SystemConfigure.GetInstance.SysConfigurePara.display_count);
                textBox_set_pulse.Text = SystemConfigure.GetInstance.SysConfigurePara.set_pluse.ToString();

                textBox_packag_count.Text = SystemConfigure.GetInstance.system_configure.packag_count.ToString();
                textBox_move1.Text = SystemConfigure.GetInstance.system_configure.move1.ToString();
                textBox_move2.Text = SystemConfigure.GetInstance.system_configure.move2.ToString();
                textBox_move3.Text = SystemConfigure.GetInstance.system_configure.move3.ToString();
                textBox_delay.Text = SystemConfigure.GetInstance.system_configure.delay_time.ToString();
                textBox_delay2.Text = SystemConfigure.GetInstance.system_configure.delay_time2.ToString();
                textBox_delay3.Text = SystemConfigure.GetInstance.system_configure.delay_time3.ToString();
            }
            catch (Exception ex)
            {


            }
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
        private void button1_Click(object sender, EventArgs e)
        {
            Form_offset form = new Form_offset();
            form.ShowDialog();
        }

        private void button_system_save_Click(object sender, EventArgs e)
        {
            try
            {
                //保存数据补偿信息
                SystemConfigure.GetInstance.system_configure.packag_count = Convert.ToInt16(textBox_packag_count.Text);
                SystemConfigure.GetInstance.system_configure.move1 = Convert.ToInt16(textBox_move1.Text);
                SystemConfigure.GetInstance.system_configure.move2 = Convert.ToInt16(textBox_move2.Text);
                SystemConfigure.GetInstance.system_configure.move3 = Convert.ToInt16(textBox_move3.Text);
                SystemConfigure.GetInstance.system_configure.delay_time = Convert.ToInt16(textBox_delay.Text);
                SystemConfigure.GetInstance.system_configure.delay_time2 = Convert.ToInt16(textBox_delay2.Text);
                SystemConfigure.GetInstance.system_configure.delay_time3 = Convert.ToInt16(textBox_delay3.Text);

                SystemConfigure.GetInstance.save_system_configure();

               
                UIMessageBox.ShowInfo("配置成功!");
            }
            catch (System.Exception ex)
            {
  
                UIMessageBox.ShowError("配置失败:" + ex.Message);
            }
        }

        private void button_sys_save_Click(object sender, EventArgs e)
        {
            try
            {
                SystemConfigure.GetInstance.SysConfigurePara.acquisition_interface = comboBox_acquisition_interface.SelectedIndex;
                SystemConfigure.GetInstance.SysConfigurePara.camera_product = comboBox_cam_product.SelectedIndex;
                SystemConfigure.GetInstance.SysConfigurePara.trigger_mode = comboBox_trigger_mode.SelectedIndex;
                SystemConfigure.GetInstance.SysConfigurePara.view_layout = comboBox_view_layout.SelectedIndex;
                SystemConfigure.GetInstance.SysConfigurePara.img_save_ok = Convert.ToInt16(checkBox_ok_img_save.Checked);
                SystemConfigure.GetInstance.SysConfigurePara.img_save_ng = Convert.ToInt16(checkBox_ng_img_save.Checked);
                SystemConfigure.GetInstance.SysConfigurePara.img_save_identification = Convert.ToInt16(checkBox_save_identification_apply.Checked);
                SystemConfigure.GetInstance.SysConfigurePara.data_save = Convert.ToInt16(checkBox_data_save.Checked);
                SystemConfigure.GetInstance.SysConfigurePara.img_font_size = Convert.ToInt16(textBox_font_size.Text);
                SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time = Convert.ToInt16(textBox_trigger_interval.Text);
                SystemConfigure.GetInstance.SysConfigurePara.img_save_day = Convert.ToInt16(textBox_img_save_day.Text);
                SystemConfigure.GetInstance.SysConfigurePara.save_path = comboBox_save_path.SelectedIndex;
                SystemConfigure.GetInstance.SysConfigurePara.display_count = Convert.ToInt16(checkBox_display_count.Checked);
                SystemConfigure.GetInstance.SysConfigurePara.set_pluse = Convert.ToInt32(textBox_set_pulse.Text);

                SystemConfigure.GetInstance.SaveSystemConfigure();

                UIMessageBox.ShowInfo("配置成功");

                auto_run.GetInstance.b_save_identification_apply = Convert.ToBoolean(SystemConfigure.GetInstance.SysConfigurePara.img_save_identification);

                if (auto_run.GetInstance.b_save_identification_apply) ParentFrom.init_save_window();

            }
            catch (System.Exception ex)
            {
                UIMessageBox.ShowError("配置失败");
            }
        }
    }
}
