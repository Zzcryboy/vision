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
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_scratch : Form
    {
        Form_set ParentFrom = null;//主窗体
    
        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_scratch(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_scratch_io_select.Items.Add("无");
            comboBox_scratch_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_scratch_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_scratch_io_select.Items.Add("输出端口" + i.ToString());

            comboBox_scratch_dyn_mode.Items.Add("暗色");
            comboBox_scratch_dyn_mode.Items.Add("亮色");
            comboBox_scratch_dyn_mode.Items.Add("平均化");
            comboBox_scratch_dyn_mode.Items.Add("非平均化");

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }


        private void Form_scratch_Load(object sender, EventArgs e)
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.scratch) return;

                updata_regedit_img();
                updata_area_scratch_measure_parameter(false);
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.scratch) return;

                //加载窗口列表
                Area_Scratch_Measure.GetInstance.Load_Window(ref comboBox_scratch_winlist, camera, regedit);

                //读取模板匹配参数
                updata_area_scratch_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void button_scratch_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                Area_Scratch_Measure.GetInstance.NewWindow(ref comboBox_scratch_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_scratch_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_scratch_winlist.Items.Count == 0) return;

                if (Area_Scratch_Measure.GetInstance.DeleteWindow(ref comboBox_scratch_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_area_scratch_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_scratch_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_scratch_winlist.SelectedIndex > 0) comboBox_scratch_winlist.SelectedIndex = comboBox_scratch_winlist.SelectedIndex - 1;

                updata_area_scratch_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_scratch_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_scratch_winlist.SelectedIndex < comboBox_scratch_winlist.Items.Count - 1) comboBox_scratch_winlist.SelectedIndex = comboBox_scratch_winlist.SelectedIndex + 1;

                updata_area_scratch_measure_parameter(true);
            }
            catch (System.Exception ex)
            {
            }
        }

        private void button_scratch_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_scratch_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }
            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_scratch_winlist.Text);

            Area_Scratch_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
            Area_Scratch_Measure.GetInstance.write_roi_xlm( camera, regedit, WinNO.ToString());
        }

        private void button_scratch_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_scratch_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_scratch_winlist.Text);

   
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_scratch_img_process.Checked);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].Mult = Convert.ToDouble(textBox_scratch_mult.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].Add = Convert.ToDouble(textBox_scratch_add.Text);

                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].coordinate = comboBox_scratch_coordinate.SelectedIndex;
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].io_select = comboBox_scratch_io_select.SelectedIndex;
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].mean_x = Convert.ToDouble(textBox_scratch_mean_x.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].mean_y = Convert.ToDouble(textBox_scratch_mean_y.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].dyn_mode = comboBox_scratch_dyn_mode.SelectedIndex;
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].dyn_threshold_value = Convert.ToDouble(textBox_scratch_dyn_threshold.Text);

                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].open_area_apply = Convert.ToInt16(checkBox_scratch_open.Checked);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].open_area_width = Convert.ToDouble(textBox_scratch_open_width.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].open_area_height = Convert.ToDouble(textBox_scratch_open_height.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].close_area_apply = Convert.ToInt16(checkBox_scratch_close.Checked);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].close_area_width = Convert.ToDouble(textBox_scratch_close_width.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].close_area_height = Convert.ToDouble(textBox_scratch_close_height.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_area_apply = Convert.ToInt16(checkBox_scratch_area_select.Checked);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_area_min = Convert.ToDouble(textBox_scratch_select_area_min.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_area_max = Convert.ToDouble(textBox_scratch_select_area_max.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_length_apply = Convert.ToInt16(checkBox_scratch_length_select.Checked);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_length_min = Convert.ToDouble(textBox_scratch_select_length_min.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_length_max = Convert.ToDouble(textBox_scratch_select_length_max.Text);

                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].area_judge_apply = Convert.ToInt16(checkBox_scratch_area_apply.Checked);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].area_detect_lower = Convert.ToDouble(textBox_scratch_area_lower.Text);
                Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].area_detect_upper = Convert.ToDouble(textBox_scratch_area_upper.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");

                HOperatorSet.DispObj(common_memory.GetInstance.template_img[Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].color_img_memery], SettingWindow);
                Area_Scratch_Measure.GetInstance.AreaScratchDeetctMeasure(common_memory.GetInstance.template_img[Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].color_img_memery], SettingWindow, null, ref Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera], null, false, false, 0, camera, regedit, WinNO);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_scratch_area_detect.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].out_area.ToString();


            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_scratch_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_scratch_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_scratch_winlist.Text);

                Memery_Operate.GetInstance.area_scratch_parameter[camera,regedit,WinNO].CheckImageProcess = Convert.ToInt16(checkBox_scratch_img_process.Checked);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_scratch_mult.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_scratch_add.Text);

                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].coordinate = comboBox_scratch_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].io_select = comboBox_scratch_io_select.SelectedIndex;
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].win_describe = textBox_cratch_winname.Text;
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;

                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].mean_x = Convert.ToDouble(textBox_scratch_mean_x.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].mean_y = Convert.ToDouble(textBox_scratch_mean_y.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].dyn_mode = comboBox_scratch_dyn_mode.SelectedIndex;
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].dyn_threshold_value = Convert.ToDouble(textBox_scratch_dyn_threshold.Text);

                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].open_area_apply = Convert.ToInt16(checkBox_scratch_open.Checked);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].open_area_width = Convert.ToDouble(textBox_scratch_open_width.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].open_area_height = Convert.ToDouble(textBox_scratch_open_height.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].close_area_apply = Convert.ToInt16(checkBox_scratch_close.Checked);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].close_area_width = Convert.ToDouble(textBox_scratch_close_width.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].close_area_height = Convert.ToDouble(textBox_scratch_close_height.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].select_area_apply = Convert.ToInt16(checkBox_scratch_area_select.Checked);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].select_area_min = Convert.ToDouble(textBox_scratch_select_area_min.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].select_area_max = Convert.ToDouble(textBox_scratch_select_area_max.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].select_length_apply = Convert.ToInt16(checkBox_scratch_length_select.Checked);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].select_length_min = Convert.ToDouble(textBox_scratch_select_length_min.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].select_length_max = Convert.ToDouble(textBox_scratch_select_length_max.Text);

                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].area_judge_apply = Convert.ToInt16(checkBox_scratch_area_apply.Checked);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].area_detect_lower = Convert.ToDouble(textBox_scratch_area_lower.Text);
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].area_detect_upper = Convert.ToDouble(textBox_scratch_area_upper.Text);

                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].out_area = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].out_area;
                Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit, WinNO].out_count = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].out_count;

                Area_Scratch_Measure.GetInstance.SavePara( camera, regedit, WinNO);


            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_scratch_mult_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_scratch_mult_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_scratch_mult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_scratch_mult.Text = ((double)trackBar_scratch_mult.Value / 10).ToString("0.0");

                    AreaScratchMeasureParameter parameter = new AreaScratchMeasureParameter();

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_scratch_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_scratch_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_scratch_add.Text);

                    Area_Scratch_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_scratch_add_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_scratch_add.Text = trackBar_scratch_add.Value.ToString();

                    AreaScratchMeasureParameter parameter = new AreaScratchMeasureParameter();

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_scratch_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_scratch_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_scratch_add.Text);

                    Area_Scratch_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

    

        private void updata_area_scratch_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_scratch_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_scratch_winlist.Text);

                Area_Scratch_Measure.GetInstance.ReadPara(0, camera, regedit, WinNO);

                if(updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }

                Area_Scratch_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow,0, camera, regedit, WinNO,true);
                Area_Scratch_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());

                checkBox_scratch_img_process.Checked = Convert.ToBoolean(Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].CheckImageProcess);
                textBox_scratch_mult.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].Mult.ToString();
                textBox_scratch_add.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].Add.ToString();
                comboBox_scratch_coordinate.SelectedIndex = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].coordinate;
                comboBox_scratch_io_select.SelectedIndex = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].io_select;
                textBox_cratch_winname.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].win_describe;
                textBox_scratch_mean_x.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].mean_x.ToString();
                textBox_scratch_mean_y.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].mean_y.ToString();
                comboBox_scratch_dyn_mode.SelectedIndex = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].dyn_mode;
                textBox_scratch_dyn_threshold.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].dyn_threshold_value.ToString();
                checkBox_scratch_open.Checked = Convert.ToBoolean(Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].open_area_apply);
                textBox_scratch_open_width.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].open_area_width.ToString();
                textBox_scratch_open_height.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].open_area_height.ToString();
                checkBox_scratch_close.Checked = Convert.ToBoolean(Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].close_area_apply);
                textBox_scratch_close_width.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].close_area_width.ToString();
                textBox_scratch_close_height.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].close_area_height.ToString();
                checkBox_scratch_area_select.Checked = Convert.ToBoolean(Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_area_apply);
                textBox_scratch_select_area_min.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_area_min.ToString();
                textBox_scratch_select_area_max.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_area_max.ToString();
                checkBox_scratch_length_select.Checked = Convert.ToBoolean(Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_length_apply);
                textBox_scratch_select_length_min.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_length_min.ToString();
                textBox_scratch_select_length_max.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].select_length_max.ToString();
                checkBox_scratch_area_apply.Checked = Convert.ToBoolean(Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].area_judge_apply);
                textBox_scratch_area_detect.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].out_area.ToString();
                textBox_scratch_area_lower.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].area_detect_lower.ToString();
                textBox_scratch_area_upper.Text = Area_Scratch_Measure.GetInstance.local_area_scratch_parameter[camera].area_detect_upper.ToString();

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
