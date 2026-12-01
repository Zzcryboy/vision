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
    public partial class Form_defect : Form
    {
        Form_set ParentFrom = null;//主窗体

        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_defect(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_area_diff_io_select.Items.Add("无");
            comboBox_area_diff_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_area_diff_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_area_diff_io_select.Items.Add("输出端口" + i.ToString());

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }

        private void Form_defect_Load(object sender, EventArgs e)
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.defect) return;

                updata_regedit_img();
                updata_areadefect_measure_parameter(false);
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.defect) return;

                //加载窗口列表
                AreaDefect_Measure.GetInstance.Load_Window(ref comboBox_area_diff_winlist, camera, regedit);

                //读取模板匹配参数
                updata_areadefect_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void button_defect_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                AreaDefect_Measure.GetInstance.NewWindow(ref comboBox_area_diff_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_defect_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_area_diff_winlist.Items.Count == 0) return;

                if (AreaDefect_Measure.GetInstance.DeleteWindow(ref comboBox_area_diff_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_areadefect_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_defect_learn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_area_diff_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }
                if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                {
                    UIMessageBox.ShowError("请先创建检测区域!");
                    return;
                }

                //第一步：保存ROI

                int WinNO = Convert.ToInt16(comboBox_area_diff_winlist.Text);

                AreaDefect_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
                AreaDefect_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO.ToString());

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_sobel = Convert.ToDouble(textBox_area_diff_sobel.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_threshold = Convert.ToDouble(textBox_area_diff_threshold.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_light_lower = Convert.ToDouble(textBox_area_diff_threshold_light_lower.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_light_upper = Convert.ToDouble(textBox_area_diff_threshold_light_upper.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area = Convert.ToInt32(checkBox_area_diff_dilation.Checked);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area_width = Convert.ToDouble(textBox_area_diff_dilation_width.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area_height = Convert.ToDouble(textBox_area_diff_dilation_height.Text);

                //保存注册图片模板
                AreaDefect_Measure.GetInstance.AreaDeetctTrans(common_memory.GetInstance.template_img[img_memery], ref AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera], camera, regedit, WinNO);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_defect_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_area_diff_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }
                int WinNO = Convert.ToInt16(comboBox_area_diff_winlist.Text);

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_defect_img_process.Checked);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].Mult = Convert.ToDouble(textBox_defect_mult.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].Add = Convert.ToDouble(textBox_defect_add.Text);

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].coordinate = comboBox_area_diff_coordinate.SelectedIndex;
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].io_select = comboBox_area_diff_io_select.SelectedIndex;

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_sobel = Convert.ToDouble(textBox_area_diff_sobel.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_threshold = Convert.ToDouble(textBox_area_diff_threshold.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_light_lower = Convert.ToDouble(textBox_area_diff_threshold_light_lower.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_light_upper = Convert.ToDouble(textBox_area_diff_threshold_light_upper.Text);

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area = Convert.ToInt32(checkBox_area_diff_dilation.Checked);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area_width = Convert.ToDouble(textBox_area_diff_dilation_width.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area_height = Convert.ToDouble(textBox_area_diff_dilation_height.Text);

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].open_area_apply = Convert.ToInt16(checkBox_defect_open_apply.Checked);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].open_area_width = Convert.ToDouble(textBox_defect_open_width.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].open_area_height = Convert.ToDouble(textBox_defect_open_height.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].close_area_apply = Convert.ToInt16(checkBox_defect_close_apply.Checked);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].close_area_width = Convert.ToDouble(textBox_defect_close_width.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].close_area_height = Convert.ToDouble(textBox_defect_close_height.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].select_area_apply = Convert.ToInt16(checkBox_defect_area_apply.Checked);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].select_area_min = Convert.ToDouble(textBox_defect_area_min.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].select_area_max = Convert.ToDouble(textBox_defect_area_max.Text);

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_judge_apply = Convert.ToInt16(checkBox_area_diff_areajudge_apply.Checked);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].mark_center = Convert.ToInt16(checkBox_mark_center.Checked);

                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_detect_lower = Convert.ToDouble(textBox_area_diff_lower.Text);
                AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_detect_upper = Convert.ToDouble(textBox_area_diff_upper.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], SettingWindow);

                AreaDefect_Measure.GetInstance.AreaDeetctMeasure(common_memory.GetInstance.template_img, SettingWindow,null, ref AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera], null, false, false, 0, camera, regedit, WinNO);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_area_diff_detect.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].out_area.ToString();



            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_defect_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_area_diff_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_area_diff_winlist.Text);

                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].CheckImageProcess = Convert.ToInt16(checkBox_defect_img_process.Checked);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_defect_mult.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_defect_add.Text);

                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].coordinate = comboBox_area_diff_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].io_select = comboBox_area_diff_io_select.SelectedIndex;
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].win_describe = textBox_area_diff_winname.Text;
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;

                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].threshold_sobel = Convert.ToDouble(textBox_area_diff_sobel.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].area_threshold = Convert.ToDouble(textBox_area_diff_threshold.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].threshold_light_lower = Convert.ToDouble(textBox_area_diff_threshold_light_lower.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].threshold_light_upper = Convert.ToDouble(textBox_area_diff_threshold_light_upper.Text);

                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].dilation_area = Convert.ToInt32(checkBox_area_diff_dilation.Checked);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].dilation_area_width = Convert.ToDouble(textBox_area_diff_dilation_width.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].dilation_area_height = Convert.ToDouble(textBox_area_diff_dilation_height.Text);

                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].open_area_apply = Convert.ToInt16(checkBox_defect_open_apply.Checked);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].open_area_width = Convert.ToDouble(textBox_defect_open_width.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].open_area_height = Convert.ToDouble(textBox_defect_open_height.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].close_area_apply = Convert.ToInt16(checkBox_defect_close_apply.Checked);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].close_area_width = Convert.ToDouble(textBox_defect_close_width.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].close_area_height = Convert.ToDouble(textBox_defect_close_height.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].select_area_apply = Convert.ToInt16(checkBox_defect_area_apply.Checked);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].select_area_min = Convert.ToDouble(textBox_defect_area_min.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].select_area_max = Convert.ToDouble(textBox_defect_area_max.Text);

                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].area_judge_apply = Convert.ToInt16(checkBox_area_diff_areajudge_apply.Checked);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].mark_center = Convert.ToInt16(checkBox_mark_center.Checked);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].area_detect_lower = Convert.ToDouble(textBox_area_diff_lower.Text);
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].area_detect_upper = Convert.ToDouble(textBox_area_diff_upper.Text);


                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].out_area = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].out_area;
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].out_point_x = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].out_point_x;
                Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, WinNO].out_point_y = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].out_point_y;

                AreaDefect_Measure.GetInstance.SavePara(camera, regedit, WinNO);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_defect_mult_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_defect_mult_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_defect_mult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_defect_mult.Text = ((double)trackBar_defect_mult.Value / 10).ToString("0.0");

                    AreaDefectMeasureParameter parameter = new AreaDefectMeasureParameter();

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_defect_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_defect_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_defect_add.Text);

                    AreaDefect_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_defect_add_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_defect_add.Text = trackBar_defect_add.Value.ToString();

                    AreaDefectMeasureParameter parameter = new AreaDefectMeasureParameter();

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_defect_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_defect_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_defect_add.Text);

                    AreaDefect_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_defect_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_area_diff_winlist.SelectedIndex < comboBox_area_diff_winlist.Items.Count - 1) comboBox_area_diff_winlist.SelectedIndex = comboBox_area_diff_winlist.SelectedIndex + 1;

                updata_areadefect_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_area_diff_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_areadefect_measure_parameter(true);
        }

        private void button_defect_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_area_diff_winlist.SelectedIndex > 0) comboBox_area_diff_winlist.SelectedIndex = comboBox_area_diff_winlist.SelectedIndex - 1;

                updata_areadefect_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }



        private void updata_areadefect_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_area_diff_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_area_diff_winlist.Text);

                AreaDefect_Measure.GetInstance.ReadPara(0, camera, regedit, WinNO);


                if(updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }
             

                AreaDefect_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow,0, camera, regedit, WinNO,true);
                AreaDefect_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());

                checkBox_defect_img_process.Checked = Convert.ToBoolean(AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].CheckImageProcess);
                textBox_defect_mult.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].Mult.ToString();
                textBox_defect_add.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].Add.ToString();

                comboBox_area_diff_coordinate.SelectedIndex = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].coordinate;
                comboBox_area_diff_io_select.SelectedIndex = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].io_select;
                textBox_area_diff_winname.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].win_describe;

                textBox_area_diff_sobel.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_sobel.ToString();
                textBox_area_diff_threshold.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_threshold.ToString();
                textBox_area_diff_threshold_light_lower.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_light_lower.ToString();
                textBox_area_diff_threshold_light_upper.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].threshold_light_upper.ToString();

                checkBox_area_diff_dilation.Checked = Convert.ToBoolean(AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area);
                textBox_area_diff_dilation_width.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area_width.ToString();
                textBox_area_diff_dilation_height.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].dilation_area_height.ToString();

                checkBox_defect_open_apply.Checked = Convert.ToBoolean(AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].open_area_apply);
                textBox_defect_open_width.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].open_area_width.ToString();
                textBox_defect_open_height.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].open_area_height.ToString();
                checkBox_defect_close_apply.Checked = Convert.ToBoolean(AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].close_area_apply);
                textBox_defect_close_width.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].close_area_width.ToString();
                textBox_defect_close_height.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].close_area_height.ToString();
                checkBox_defect_area_apply.Checked = Convert.ToBoolean(AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].select_area_apply);
                textBox_defect_area_min.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].select_area_min.ToString();
                textBox_defect_area_max.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].select_area_max.ToString();

                checkBox_area_diff_areajudge_apply.Checked = Convert.ToBoolean(AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_judge_apply);
                checkBox_mark_center.Checked = Convert.ToBoolean(AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].mark_center);
                textBox_area_diff_detect.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].out_area.ToString();
                textBox_area_diff_lower.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_detect_lower.ToString();
                textBox_area_diff_upper.Text = AreaDefect_Measure.GetInstance.local_area_defect_parameter[camera].area_detect_upper.ToString();

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
