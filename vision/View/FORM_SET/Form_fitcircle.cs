using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Windows.Forms;
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_fitcircle : Form
    {
        Form_set ParentFrom = null;//主窗体

        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_fitcircle(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_fitcircle_io_select.Items.Add("无");
            comboBox_fitcircle_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_fitcircle_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_fitcircle_io_select.Items.Add("输出端口" + i.ToString());
            for (int i = 0; i < 10; i++) comboBox_memery_out.Items.Add("内存组" + (i + 1).ToString());

            comboBox_fit_circle_direction.Items.Add("从内到外");
            comboBox_fit_circle_direction.Items.Add("从外到内");
            comboBox_fit_circle_direction.SelectedIndex = 0;
            comboBox_edge_transition.Items.Add("所有");
            comboBox_edge_transition.Items.Add("从黑到白");
            comboBox_edge_transition.Items.Add("从白到黑");
            comboBox_edge_transition.SelectedIndex = 0;

            comboBox_fitcircle_mode.Items.Add("坐标拟合");
            comboBox_fitcircle_mode.Items.Add("轮廓拟合");

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }

        private void Form_fitcircle_Load(object sender, EventArgs e)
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.fitclrcle) return;

                updata_regedit_img();
                updata_fitcircle_measure_parameter(false);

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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.fitclrcle) return;


                //加载窗口列表
                FitCircle_Measure.GetInstance.Load_Window(ref comboBox_fitcircle_winlist, camera, regedit);


                //读取模板匹配参数
                updata_fitcircle_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void button_fitcircle_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                FitCircle_Measure.GetInstance.NewWindow(ref comboBox_fitcircle_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_fitcircle_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_fitcircle_winlist.Items.Count == 0) return;

                if (FitCircle_Measure.GetInstance.DeleteWindow(ref comboBox_fitcircle_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_fitcircle_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_fitcircle_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_fitcircle_winlist.SelectedIndex > 0) comboBox_fitcircle_winlist.SelectedIndex = comboBox_fitcircle_winlist.SelectedIndex - 1;



                updata_fitcircle_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_fitcircle_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_fitcircle_winlist.SelectedIndex < comboBox_fitcircle_winlist.Items.Count - 1) comboBox_fitcircle_winlist.SelectedIndex = comboBox_fitcircle_winlist.SelectedIndex + 1;


                updata_fitcircle_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_fitcircle_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_fitcircle_measure_parameter(true);
        }

        private void button_fitcircle_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_fitcircle_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }
            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_fitcircle_winlist.Text);

            try
            {
                //保存ROI
                FitCircle_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
                FitCircle_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO.ToString());
                FitCircle_Measure.GetInstance.create_arc_roi(CameraOperate.GetInstance._draw_roi_object, SettingWindow, camera, regedit, WinNO);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            //hWindowControl_set.DrawModel = false;
            //button_fitcircle_roi.Enabled = true;

        }

        private void button_fitcircle_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_fitcircle_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_fitcircle_winlist.Text);

                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fit_mode = comboBox_fitcircle_mode.SelectedIndex;
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_fitcircle_img_process.Checked);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].Mult = Convert.ToDouble(textBox_fitcircle_mult.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].Add = Convert.ToDouble(textBox_fitcircle_add.Text);

                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fit_mode = comboBox_fitcircle_mode.SelectedIndex;
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].coordinate = comboBox_fitcircle_coordinate.SelectedIndex;
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].io_select = comboBox_fitcircle_io_select.SelectedIndex;
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;

                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].xld_alpha = Convert.ToDouble(textBox_alpha.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].xld_low = Convert.ToDouble(textBox_low.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].xld_high = Convert.ToDouble(textBox_high.Text);

                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].arc_width = Convert.ToInt16(textBox_arc_width.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].roi_count = Convert.ToInt16(textBox_roi_count.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].roi_width = Convert.ToInt16(textBox_roi_width.Text);

                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].edge_threshold = Convert.ToInt16(textBox_edge_threshold.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].edge_direction = comboBox_fit_circle_direction.SelectedIndex;
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].transition = comboBox_edge_transition.SelectedIndex;
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].edge_sigma = Convert.ToInt16(textBox_fitcircle_sigma.Text);

                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].display_cross = Convert.ToInt16(checkBox_fitcircle_display_cross.Checked);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].display_roi = Convert.ToInt16(checkBox_display_roi.Checked);

                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fitcircle_radius_lower = Convert.ToDouble(textBox_fitcircle_lower.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fitcircle_radius_upper = Convert.ToDouble(textBox_fitcircle_upper.Text);
                FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fitcircle_radius_offset = Convert.ToDouble(textBox_fitcircle_offset.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].color_img_memery], SettingWindow);

                FitCircle_Measure.GetInstance.fit_circle_detect(common_memory.GetInstance.template_img, SettingWindow, null, null, 0, camera, regedit, comboBox_fitcircle_winlist.Text, false, false);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                label_fitcircle_x.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_point_x.ToString("0.000");
                label_fitcircle_y.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_point_y.ToString("0.000");
                label_fitcircle_radius.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_radius.ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_fitcircle_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_fitcircle_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_fitcircle_winlist.Text);

                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].CheckImageProcess = Convert.ToInt16(checkBox_fitcircle_img_process.Checked);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_fitcircle_mult.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_fitcircle_add.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].coordinate = comboBox_fitcircle_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].io_select = comboBox_fitcircle_io_select.SelectedIndex;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].fit_mode = comboBox_fitcircle_mode.SelectedIndex;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].win_describe = textBox_fitcircle_winname.Text;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].display_roi = Convert.ToInt16(checkBox_display_roi.Checked);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].xld_alpha = Convert.ToDouble(textBox_alpha.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].xld_low = Convert.ToDouble(textBox_low.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].xld_high = Convert.ToDouble(textBox_high.Text);

                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_center_apply = Convert.ToInt16(checkBox_fitcircle_out_center_apply.Checked);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_deviation_center_apply = Convert.ToInt16(checkBox_fitcircle_deviation_center_apply.Checked);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_radius_apply = Convert.ToInt16(checkBox_diameter_out.Checked);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].display_cross = Convert.ToInt16(checkBox_fitcircle_display_cross.Checked);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].data_out_memery = comboBox_memery_out.SelectedIndex;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].arc_width = Convert.ToInt16(textBox_arc_width.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].roi_count = Convert.ToInt16(textBox_roi_count.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].roi_width = Convert.ToInt16(textBox_roi_width.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].edge_threshold = Convert.ToInt16(textBox_edge_threshold.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].edge_direction = comboBox_fit_circle_direction.SelectedIndex;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].transition = comboBox_edge_transition.SelectedIndex;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].edge_sigma = Convert.ToInt16(textBox_fitcircle_sigma.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].fitcircle_radius_lower = Convert.ToDouble(textBox_fitcircle_lower.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].fitcircle_radius_upper = Convert.ToDouble(textBox_fitcircle_upper.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].fitcircle_radius_offset = Convert.ToDouble(textBox_fitcircle_offset.Text);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_point_x = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_point_x;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_point_y = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_point_y;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_radius = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_radius;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_start_phi = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_start_phi;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].out_end_phi = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_end_phi;
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].accurate_apply = Convert.ToInt16(checkBox_accurate_apply.Checked);
                Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNO].accurate_stand = Convert.ToDouble(textBox_stand.Text);

                FitCircle_Measure.GetInstance.SavePara(camera, regedit, WinNO);


            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_arc_width_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_arc_width_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_arc_width_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_arc_width.Text = trackBar_arc_width.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_roi_count_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_roi_count.Text = trackBar_roi_count.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_roi_width_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_roi_width.Text = trackBar_roi_width.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_fitcircle_sigma_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_fitcircle_sigma.Text = trackBar_fitcircle_sigma.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_edge_threshold_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_edge_threshold.Text = trackBar_edge_threshold.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_fitcircle_mult_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_fitcircle_mult_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_fitcircle_mult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {

                    FitCircleMeasureParameter parameter = new FitCircleMeasureParameter();

                    textBox_fitcircle_mult.Text = ((double)trackBar_fitcircle_mult.Value / 10).ToString("0.0");

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_fitcircle_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_fitcircle_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_fitcircle_add.Text);

                    FitCircle_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[ParentFrom.comboBox_color_memery.SelectedIndex], SettingWindow, parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_arc_width_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_arc_width.Value = Convert.ToInt32(textBox_arc_width.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_roi_count_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_roi_count.Value = Convert.ToInt32(textBox_roi_count.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_roi_width_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_roi_width.Value = Convert.ToInt32(textBox_roi_width.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_fitcircle_sigma_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_fitcircle_sigma.Value = Convert.ToInt32(textBox_fitcircle_sigma.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_edge_threshold_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_edge_threshold.Value = Convert.ToInt32(textBox_edge_threshold.Text);
            }
            catch (Exception)
            {

            }
        }

        private void trackBar_alpha_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_alpha_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_alpha_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_alpha.Text = trackBar_alpha.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_low_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_low.Text = trackBar_low.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_high_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_high.Text = trackBar_high.Value.ToString();

                if (b_mouse_press) button_fitcircle_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_alpha_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_alpha.Value = Convert.ToInt32(textBox_alpha.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_low_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_low.Value = Convert.ToInt32(textBox_low.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_high_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_high.Value = Convert.ToInt32(textBox_high.Text);
            }
            catch (Exception)
            {


            }
        }

        private void trackBar_fitcircle_add_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    FitCircleMeasureParameter parameter = new FitCircleMeasureParameter();

                    textBox_fitcircle_add.Text = trackBar_fitcircle_add.Value.ToString();

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_fitcircle_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_fitcircle_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_fitcircle_add.Text);

                    FitCircle_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[ParentFrom.comboBox_color_memery.SelectedIndex], SettingWindow, parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void updata_fitcircle_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_fitcircle_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_fitcircle_winlist.Text);

                FitCircle_Measure.GetInstance.read_parameter(0, camera, regedit, WinNO);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].color_img_memery;

                    //显示内存图片
                    HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                    updata_regedit_img();
                }

                if (FitCircle_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true))
                {
                    FitCircle_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());
                    FitCircle_Measure.GetInstance.create_arc_roi(CameraOperate.GetInstance._draw_roi_object, SettingWindow, camera, regedit, WinNO);

                }

                checkBox_fitcircle_img_process.Checked = Convert.ToBoolean(FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].CheckImageProcess);
                textBox_fitcircle_mult.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].Mult.ToString();
                textBox_fitcircle_add.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].Add.ToString();

                checkBox_fitcircle_out_center_apply.Checked = Convert.ToBoolean(FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_center_apply);
                checkBox_fitcircle_deviation_center_apply.Checked = Convert.ToBoolean(FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_deviation_center_apply);
                checkBox_diameter_out.Checked = Convert.ToBoolean(FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_radius_apply);
                checkBox_fitcircle_display_cross.Checked = Convert.ToBoolean(FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].display_cross);
                checkBox_display_roi.Checked = Convert.ToBoolean(FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].display_roi);

                comboBox_fitcircle_coordinate.SelectedIndex = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].coordinate;
                comboBox_fitcircle_io_select.SelectedIndex = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].io_select;
                textBox_fitcircle_winname.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].win_describe;

                textBox_arc_width.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].arc_width.ToString();
                textBox_roi_count.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].roi_count.ToString();
                textBox_roi_width.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].roi_width.ToString();
                textBox_edge_threshold.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].edge_threshold.ToString();
                textBox_fitcircle_sigma.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].edge_sigma.ToString();

                comboBox_fit_circle_direction.SelectedIndex = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].edge_direction;
                comboBox_edge_transition.SelectedIndex = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].transition;
                comboBox_memery_out.SelectedIndex = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].data_out_memery;
                textBox_fitcircle_lower.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fitcircle_radius_lower.ToString();
                textBox_fitcircle_upper.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fitcircle_radius_upper.ToString();
                textBox_fitcircle_offset.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fitcircle_radius_offset.ToString();

                label_fitcircle_x.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_point_x.ToString();
                label_fitcircle_y.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_point_y.ToString();
                label_fitcircle_radius.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].out_radius.ToString();

                comboBox_fitcircle_mode.SelectedIndex = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].fit_mode;
                textBox_alpha.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].xld_alpha.ToString();
                textBox_low.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].xld_low.ToString();
                textBox_high.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].xld_high.ToString();

                checkBox_accurate_apply.Checked = Convert.ToBoolean(FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].accurate_apply);
                textBox_stand.Text = FitCircle_Measure.GetInstance.local_fitcircle_parameter[camera].accurate_stand.ToString();


                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
            }
            catch (System.Exception ex)
            {

            }
        }

    }
}
