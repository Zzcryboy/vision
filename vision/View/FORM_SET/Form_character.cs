using HalconDotNet;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using vision.Data;
using vision.Utils;
using vision.View.FORM_CONFIGURE;

namespace vision.View.FORM_SET
{
    public partial class Form_character : Form
    {
        Form_set ParentFrom = null;
        HTuple SettingWindow = null;

        int img_memery, camera, regedit;

        public Form_character(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_location.Items.Add("第一排");
            comboBox_location.Items.Add("第二排");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_coordinate.Items.Add("坐标系" + (i - 1).ToString());


            SettingWindow = common_memory.GetInstance.SettingWindow;
        }

        private void updata_img_memery(int tool_code)
        {
            try
            {    //获取变量数据
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.character) return;

                updata_regedit_img();
                updata_measure_parameter(false);
            }
            catch (Exception)
            {


            }
        }

        private void updata_parameter(int tool_code)
        {
            try
            {
                //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.character) return;

                //加载窗口列表
                Character_Measure.GetInstance.Load_Window(ref comboBox_winlist, camera, regedit);

                //读取注册图片
                //updata_regedit_img();

                //读取模板匹配参数
                updata_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }
        private void updata_regedit_img()
        {
            CameraOperate.GetInstance.display_template_img(common_memory.GetInstance.SettingWindow, camera, regedit, img_memery, common_memory.GetInstance.HWindow_port);
        }

        private void updata_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_winlist.Text);

                Character_Measure.GetInstance.ReadPara(0, camera, regedit, WinNO);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Character_Measure.GetInstance.local_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }

                Character_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true);
                Character_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());

                comboBox_coordinate.SelectedIndex = Character_Measure.GetInstance.local_parameter[camera].coordinate;
                comboBox_location.SelectedIndex = Character_Measure.GetInstance.local_parameter[camera].location;
                checkBox_mk_display.Checked = Convert.ToBoolean(Character_Measure.GetInstance.local_parameter[camera].mk_display_apply);
                textBox_mk_threshold.Text = Character_Measure.GetInstance.local_parameter[camera].mk_threshold.ToString();
                textBox_mk_score.Text = Character_Measure.GetInstance.local_parameter[camera].score.ToString();
                textBox_mk_defect_threshold1.Text = Character_Measure.GetInstance.local_parameter[camera].threshold.ToString();
                textBox_mk_defect_threshold2.Text = Character_Measure.GetInstance.local_parameter[camera].threshold2.ToString();
                textBox_mk_area_select.Text = Character_Measure.GetInstance.local_parameter[camera].area_select.ToString();
                textBox_mk_area_select2.Text = Character_Measure.GetInstance.local_parameter[camera].area_select2.ToString();
                textBox_area_upper_precent.Text = Character_Measure.GetInstance.local_parameter[camera].area_upper_precent.ToString();
                textBox_area_upper.Text = Character_Measure.GetInstance.local_parameter[camera].area_upper.ToString();
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                Character_Measure.GetInstance.NewWindow(ref comboBox_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_winlist.Items.Count == 0) return;

                if (Character_Measure.GetInstance.DeleteWindow(ref comboBox_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }

            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_winlist.Text);

            Character_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
            Character_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO);
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_winlist.Text);

                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].location = comboBox_location.SelectedIndex;
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].coordinate = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].mk_display_apply = Convert.ToInt16(checkBox_mk_display.Checked);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].mk_threshold = Convert.ToInt16(textBox_mk_threshold.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].score = Convert.ToDouble(textBox_mk_score.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].threshold = Convert.ToDouble(textBox_mk_defect_threshold1.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].threshold2 = Convert.ToDouble(textBox_mk_defect_threshold2.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].area_select = Convert.ToDouble(textBox_mk_area_select.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].area_select2 = Convert.ToDouble(textBox_mk_area_select2.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].area_upper_precent = Convert.ToDouble(textBox_area_upper_precent.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].area_upper = Convert.ToDouble(textBox_area_upper.Text);
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].ref_point_x = Character_Measure.GetInstance.local_parameter[camera].ref_point_x;
                Memery_Operate.GetInstance.character_parameter[camera, regedit, WinNO].ref_point_y = Character_Measure.GetInstance.local_parameter[camera].ref_point_y;

                Character_Measure.GetInstance.SavePara(camera, regedit, WinNO);


            }
            catch (Exception)
            {


            }
        }

        private void button_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_winlist.Text);

                Character_Measure.GetInstance.local_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Character_Measure.GetInstance.local_parameter[camera].coordinate = comboBox_coordinate.SelectedIndex;
                Character_Measure.GetInstance.local_parameter[camera].location = comboBox_location.SelectedIndex;
                Character_Measure.GetInstance.local_parameter[camera].mk_display_apply = Convert.ToInt16(checkBox_mk_display.Checked);
                Character_Measure.GetInstance.local_parameter[camera].mk_threshold = Convert.ToInt16(textBox_mk_threshold.Text);
                Character_Measure.GetInstance.local_parameter[camera].score = Convert.ToDouble(textBox_mk_score.Text);
                Character_Measure.GetInstance.local_parameter[camera].threshold = Convert.ToDouble(textBox_mk_defect_threshold1.Text);
                Character_Measure.GetInstance.local_parameter[camera].threshold2 = Convert.ToDouble(textBox_mk_defect_threshold2.Text);
                Character_Measure.GetInstance.local_parameter[camera].area_select = Convert.ToDouble(textBox_mk_area_select.Text);
                Character_Measure.GetInstance.local_parameter[camera].area_select2 = Convert.ToDouble(textBox_mk_area_select2.Text);
                Character_Measure.GetInstance.local_parameter[camera].area_upper_precent = Convert.ToDouble(textBox_area_upper_precent.Text);
                Character_Measure.GetInstance.local_parameter[camera].area_upper = Convert.ToDouble(textBox_area_upper.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[Character_Measure.GetInstance.local_parameter[camera].color_img_memery], SettingWindow);

                Character_Measure.GetInstance.detect(common_memory.GetInstance.template_img, SettingWindow, SettingWindow, ref Character_Measure.GetInstance.local_parameter[camera],null,camera,regedit, WinNO, true);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");


            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_mk_model_Click(object sender, EventArgs e)
        {
            Form_character_model form = new Form_character_model();
            form.ShowDialog();
        }

        private void button_previous_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_winlist.SelectedIndex > 0) comboBox_winlist.SelectedIndex = comboBox_winlist.SelectedIndex - 1;

                updata_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_next_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_winlist.SelectedIndex < comboBox_winlist.Items.Count - 1) comboBox_winlist.SelectedIndex = comboBox_winlist.SelectedIndex + 1;

                updata_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
