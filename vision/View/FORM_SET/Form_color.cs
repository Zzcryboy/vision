using ChoiceTech.Halcon.Control;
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

namespace vision.FORM_SET
{
    public partial class Form_color : Form
    {
        Form_set ParentFrom = null;//主窗体

        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        DevComponents.DotNetBar.RangeValue value_r;
        DevComponents.DotNetBar.RangeValue value_g;
        DevComponents.DotNetBar.RangeValue value_b;

        public Form_color(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_color_area_io_select.Items.Add("无");
            comboBox_color_area_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_color_area_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_color_area_io_select.Items.Add("识别结果" + i.ToString());
            for (int i = 0; i < 10; i++) comboBox_area_memery_out.Items.Add("内存组" + (i + 1).ToString());


            comboBox_color_mode.Items.Add("RGB");
            comboBox_color_mode.Items.Add("HSV");

            comboBox_area_display_mode.Items.Add("轮廓模式");
            comboBox_area_display_mode.Items.Add("填充模式");

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }

        private void Form_color_Load(object sender, EventArgs e)
        {
            init();
        }

        private void init()
        {
         
        }

        private void updata_img_memery(int tool_code)
        {
            try
            {
                //获取变量数据
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.color) return;

                updata_regedit_img();
                updata_colorarea_measure_parameter(false);

            }
            catch (Exception)
            {


            }
        }


        private void updata_regedit_img()
        {
            CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, img_memery, hWindowControl_set);
        }
        private void updata_parameter(int tool_code)
        {
            try
            {
                //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.color) return;

                //加载窗口列表
                ColorArea_Measure.GetInstance.Load_Window(ref comboBox_color_area_winlist, camera, regedit);

                //读取模板匹配参数
                updata_colorarea_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void button_colorarea_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                ColorArea_Measure.GetInstance.NewWindow(ref comboBox_color_area_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_colorarea_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_color_area_winlist.Items.Count == 0) return;

                if (ColorArea_Measure.GetInstance.DeleteWindow(ref comboBox_color_area_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_colorarea_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_colorarea_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_color_area_winlist.SelectedIndex > 0) comboBox_color_area_winlist.SelectedIndex = comboBox_color_area_winlist.SelectedIndex - 1;

                updata_colorarea_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_colorarea_next_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_color_area_winlist.SelectedIndex < comboBox_color_area_winlist.Items.Count - 1) comboBox_color_area_winlist.SelectedIndex = comboBox_color_area_winlist.SelectedIndex + 1;

                updata_colorarea_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_color_area_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_colorarea_measure_parameter(true);
        }

        private void button_colorarea_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_color_area_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }

            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_color_area_winlist.Text);

            ColorArea_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
            ColorArea_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO.ToString());
        }

        private void button_colorarea_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_color_area_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_color_area_winlist.Text);

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].CheckImageProcess = Convert.ToUInt16(checkBox_color_area_img_process.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].Mult = Convert.ToDouble(textBox_color_area_mult.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].Add = Convert.ToDouble(textBox_color_area_add.Text);

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].coordinate = comboBox_color_area_coordinate.SelectedIndex;
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].io_select = comboBox_color_area_io_select.SelectedIndex;
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].color_mode = comboBox_color_mode.SelectedIndex;

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].area_fill_apply = Convert.ToUInt16(checkBox_area_fill_apply.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].center_points_out_apply = Convert.ToUInt16(checkBox_area_center_out_apply.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].center_points_deviation_out_apply = Convert.ToUInt16(checkBox_area_center_deviation_apply.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].display_mode = comboBox_area_display_mode.SelectedIndex;
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].data_out_memery = comboBox_area_memery_out.SelectedIndex;

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].color_back = Convert.ToInt32(switchButton_back.Value);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].HueLower = Convert.ToInt32(textBox_colorarea_hue_lower.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].HueUpper = Convert.ToInt32(textBox_colorarea_hue_upper.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].SaturationLower = Convert.ToInt32(textBox_saturation_lower.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].SaturationUpper = Convert.ToInt32(textBox_saturation_upper.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ValueLower = Convert.ToInt32(textBox_colorarea_value_lower.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ValueUpper = Convert.ToInt32(textBox_colorarea_value_upper.Text);

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].open_area_apply = Convert.ToInt32(checkBox_colorarea_open.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].open_area_width = Convert.ToDouble(textBox_color_area_open_width.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].open_area_height = Convert.ToDouble(textBox_color_area_open_height.Text);

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].close_area_apply = Convert.ToInt32(checkBox_colorarea_close.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].close_area_width = Convert.ToDouble(textBox_color_area_close_width.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].close_area_height = Convert.ToDouble(textBox_color_area_close_height.Text);

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].select_area_apply = Convert.ToInt32(checkBox_colorarea_areaselect.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].select_area_min = Convert.ToDouble(textBox_color_area_areamin.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].select_area_max = Convert.ToDouble(textBox_color_area_areamax.Text);

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ColorAreaLower = Convert.ToInt32(textBox_color_area_lower.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ColorAreaUpper = Convert.ToInt32(textBox_color_area_upper.Text);

                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].colorarea_count_apply = Convert.ToInt32(checkBox_color_area_count_apply.Checked);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].colorarea_count_lower = Convert.ToInt32(textBox_color_area_count_lower.Text);
                ColorArea_Measure.GetInstance.local_color_area_parameter[camera].colorarea_count_upper = Convert.ToInt32(textBox_color_area_count_upper.Text);


                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");  //open display
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);

                ColorArea_Measure.GetInstance.ColorDeetctMeasure(common_memory.GetInstance.template_img, SettingWindow,null, ref ColorArea_Measure.GetInstance.local_color_area_parameter[camera], null, false, false, 0, camera, regedit,WinNO);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_color_area_data.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_area.ToString();
                textBox_color_area_count.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_count.ToString();


            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_colorarea_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_color_area_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }
                int WinNO = Convert.ToInt16(comboBox_color_area_winlist.Text);

                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].CheckImageProcess = Convert.ToUInt16(checkBox_color_area_img_process.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_color_area_mult.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_color_area_add.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].coordinate = comboBox_color_area_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].io_select = comboBox_color_area_io_select.SelectedIndex;
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].color_mode = comboBox_color_mode.SelectedIndex;
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].win_describe = textBox_color_area_winname.Text;

                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].area_fill_apply = Convert.ToUInt16(checkBox_area_fill_apply.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].center_points_out_apply = Convert.ToUInt16(checkBox_area_center_out_apply.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].center_points_deviation_out_apply = Convert.ToUInt16(checkBox_area_center_deviation_apply.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].display_mode = comboBox_area_display_mode.SelectedIndex;
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].data_out_memery = comboBox_area_memery_out.SelectedIndex;

                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].color_back = Convert.ToInt32(switchButton_back.Value);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].HueLower = Convert.ToInt32(textBox_colorarea_hue_lower.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].HueUpper = Convert.ToInt32(textBox_colorarea_hue_upper.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].SaturationLower = Convert.ToInt32(textBox_saturation_lower.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].SaturationUpper = Convert.ToInt32(textBox_saturation_upper.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].ValueLower = Convert.ToInt32(textBox_colorarea_value_lower.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].ValueUpper = Convert.ToInt32(textBox_colorarea_value_upper.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].open_area_apply = Convert.ToInt32(checkBox_colorarea_open.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].open_area_width = Convert.ToDouble(textBox_color_area_open_width.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].open_area_height = Convert.ToDouble(textBox_color_area_open_height.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].close_area_apply = Convert.ToInt32(checkBox_colorarea_close.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].close_area_width = Convert.ToDouble(textBox_color_area_close_width.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].close_area_height = Convert.ToDouble(textBox_color_area_close_height.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].select_area_apply = Convert.ToInt32(checkBox_colorarea_areaselect.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].select_area_min = Convert.ToDouble(textBox_color_area_areamin.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].select_area_max = Convert.ToDouble(textBox_color_area_areamax.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].ColorAreaLower = Convert.ToInt32(textBox_color_area_lower.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].ColorAreaUpper = Convert.ToInt32(textBox_color_area_upper.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].colorarea_count_apply = Convert.ToInt32(checkBox_color_area_count_apply.Checked);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].colorarea_count_lower = Convert.ToInt32(textBox_color_area_count_lower.Text);
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].colorarea_count_upper = Convert.ToInt32(textBox_color_area_count_upper.Text);

                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].out_count = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_count;
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].out_area = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_area;
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].out_rect_width = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_rect_width;
                Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].out_rect_height = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_rect_height;

                ColorArea_Measure.GetInstance.SaveParameter(camera, regedit, WinNO);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void rangeSlider_r_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void rangeSlider_r_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void rangeSlider_r_ValueChanged(object sender, EventArgs e)
        {
            try
            {


                value_r.Min = rangeSlider_r.Value.Min;
                value_r.Max = rangeSlider_r.Value.Max;

                textBox_colorarea_hue_upper.Text = rangeSlider_r.Value.Max.ToString();
                textBox_colorarea_hue_lower.Text = rangeSlider_r.Value.Min.ToString();

                if (b_mouse_press) button_colorarea_test_Click(this, null);




            }
            catch (System.Exception ex)
            {

            }
        }

        private void rangeSlider_g_ValueChanged(object sender, EventArgs e)
        {
            try
            {


                textBox_saturation_lower.Text = rangeSlider_g.Value.Min.ToString();
                textBox_saturation_upper.Text = rangeSlider_g.Value.Max.ToString();

                if (b_mouse_press) button_colorarea_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void rangeSlider_b_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_colorarea_value_lower.Text = rangeSlider_b.Value.Min.ToString();
                textBox_colorarea_value_upper.Text = rangeSlider_b.Value.Max.ToString();
                if (b_mouse_press) button_colorarea_test_Click(this, null);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_colorarea_hue_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {

                value_r.Min = Convert.ToInt16(textBox_colorarea_hue_lower.Text);
                value_r.Max = Convert.ToInt16(textBox_colorarea_hue_upper.Text);

                rangeSlider_r.Value = value_r;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_colorarea_hue_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {
                value_r.Min = Convert.ToInt16(textBox_colorarea_hue_lower.Text);
                value_r.Max = Convert.ToInt16(textBox_colorarea_hue_upper.Text);
                rangeSlider_r.Value = value_r;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_saturation_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {
                value_g.Min = Convert.ToInt16(textBox_saturation_lower.Text);
                value_g.Max = Convert.ToInt16(textBox_saturation_upper.Text);

                rangeSlider_g.Value = value_g;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_saturation_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {
                value_g.Min = Convert.ToInt16(textBox_saturation_lower.Text);
                value_g.Max = Convert.ToInt16(textBox_saturation_upper.Text);

                rangeSlider_g.Value = value_g;

            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_colorarea_value_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {
                value_b.Min = Convert.ToInt16(textBox_colorarea_value_lower.Text);
                value_b.Max = Convert.ToInt16(textBox_colorarea_value_upper.Text);

                rangeSlider_b.Value = value_b;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_colorarea_value_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {
                value_b.Min = Convert.ToInt16(textBox_colorarea_value_lower.Text);
                value_b.Max = Convert.ToInt16(textBox_colorarea_value_upper.Text);
                rangeSlider_b.Value = value_b;

            }
            catch (System.Exception ex)
            {

            }
        }



        private void updata_colorarea_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_color_area_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_color_area_winlist.Text);
             

                ColorArea_Measure.GetInstance.ReadParameter(0, camera, regedit, WinNO);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Memery_Operate.GetInstance.color_area_parameter[camera, regedit, WinNO].color_img_memery;
                    updata_regedit_img();
                }
         

                ColorArea_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true);
                ColorArea_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());
                checkBox_color_area_img_process.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].CheckImageProcess);
                textBox_color_area_mult.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].Mult.ToString();
                textBox_color_area_add.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].Add.ToString();
                comboBox_color_area_coordinate.SelectedIndex = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].coordinate;
                comboBox_color_area_io_select.SelectedIndex = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].io_select;
                comboBox_color_mode.SelectedIndex = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].color_mode;

                checkBox_area_fill_apply.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].area_fill_apply);
                checkBox_area_center_out_apply.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].center_points_out_apply);
                checkBox_area_center_deviation_apply.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].center_points_deviation_out_apply);
                comboBox_area_display_mode.SelectedIndex = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].display_mode;
                comboBox_area_memery_out.SelectedIndex = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].data_out_memery;

                textBox_color_area_winname.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].win_describe;
                switchButton_back.Value = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].color_back);
                textBox_colorarea_hue_lower.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].HueLower.ToString();
                textBox_colorarea_hue_upper.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].HueUpper.ToString();
                textBox_saturation_lower.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].SaturationLower.ToString();
                textBox_saturation_upper.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].SaturationUpper.ToString();
                textBox_colorarea_value_lower.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ValueLower.ToString();
                textBox_colorarea_value_upper.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ValueUpper.ToString();

                checkBox_colorarea_open.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].open_area_apply);
                textBox_color_area_open_width.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].open_area_width.ToString();
                textBox_color_area_open_height.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].open_area_height.ToString();

                checkBox_colorarea_close.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].close_area_apply);
                textBox_color_area_close_width.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].close_area_width.ToString();
                textBox_color_area_close_height.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].close_area_height.ToString();

                checkBox_colorarea_areaselect.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].select_area_apply);
                textBox_color_area_areamin.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].select_area_min.ToString();
                textBox_color_area_areamax.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].select_area_max.ToString();

                textBox_color_area_data.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_area.ToString();
                textBox_color_area_lower.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ColorAreaLower.ToString();
                textBox_color_area_upper.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ColorAreaUpper.ToString();

                checkBox_color_area_count_apply.Checked = Convert.ToBoolean(ColorArea_Measure.GetInstance.local_color_area_parameter[camera].colorarea_count_apply);
                textBox_color_area_count.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].out_count.ToString();
                textBox_color_area_count_lower.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].colorarea_count_lower.ToString();
                textBox_color_area_count_upper.Text = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].colorarea_count_upper.ToString();

                value_r.Min = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].HueLower;
                value_r.Max = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].HueUpper;
                value_g.Min = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].SaturationLower;
                value_g.Max = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].SaturationUpper;
                value_b.Min = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ValueLower;
                value_b.Max = ColorArea_Measure.GetInstance.local_color_area_parameter[camera].ValueUpper;

                rangeSlider_r.Value = value_r;
                rangeSlider_g.Value = value_g;
                rangeSlider_b.Value = value_b;

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
