using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Windows.Data;
using System.Windows.Forms;
using ViewWindow.Model;
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_template : Form
    {
        Form_set ParentFrom = null;//主窗体
        int img_memery, camera, regedit;
        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;
        bool b_mouse_press;

        public Form_template(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;

            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);


            TemplateMatch.GetInstance.templateWindow = hWindowControl_template_img.HalconWindow;


            comboBox_template_match_mode.Items.Add("基于形状");
            comboBox_template_match_mode.Items.Add("基于相关性");

            comboBox_template_io_out.Items.Add("无");
            for (int i = 1; i <= 10; i++) comboBox_template_io_out.Items.Add("输出端口" + i.ToString());

            comboBox_match_metric.Items.Add("ignore_color_polarity");
            comboBox_match_metric.Items.Add("ignore_global_polarity");
            comboBox_match_metric.Items.Add("ignore_local_polarity");
            comboBox_match_metric.Items.Add("use_polarity");

            comboBox_template_level.Items.Add("自动");
            comboBox_template_level.Items.Add("0");
            comboBox_template_level.Items.Add("1");
            comboBox_template_level.Items.Add("2");
            comboBox_template_level.Items.Add("3");
            comboBox_template_level.Items.Add("4");
            comboBox_template_level.Items.Add("5");
            comboBox_template_level.Items.Add("6");
            comboBox_template_level.Items.Add("7");
            comboBox_template_level.Items.Add("8");
            comboBox_template_level.Items.Add("9");
            comboBox_template_level.Items.Add("10");

            comboBox_template_angle_step.Items.Add("自动");
            comboBox_template_angle_step.Items.Add("PI/180");
            comboBox_template_angle_step.Items.Add("PI/90");
            comboBox_template_angle_step.Items.Add("PI/60");
            comboBox_template_angle_step.Items.Add("PI/45");
            comboBox_template_angle_step.Items.Add("PI/35");
            comboBox_template_angle_step.Items.Add("PI/30");
            comboBox_template_angle_step.Items.Add("PI/25");
            comboBox_template_angle_step.Items.Add("PI/22");
            comboBox_template_angle_step.Items.Add("PI/18");
            comboBox_template_angle_step.Items.Add("PI/16");

            comboBox_template_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_match_model; i++) comboBox_template_match_no.Items.Add("模板" + i.ToString());
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_template_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 0; i <= 10; i++) comboBox_match_memery_out.Items.Add("内存组" + (i + 1).ToString());

            comboBox_template_match_no.SelectedIndex = 0;

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;

        }

        private void Form_template_Load(object sender, EventArgs e)
        {
            init();
        }

        private void init()
        {

        }

        private void updata_regedit_img()
        {

            if (comboBox_template_match_no.SelectedIndex == 0)
                CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, img_memery, hWindowControl_set);
            else
                TemplateMatch.GetInstance.read_model_new_img(SettingWindow, camera, regedit, img_memery, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex, hWindowControl_set);

        }

        private void updata_parameter(int tool_code)
        {
            try
            {
                //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.template) return;

                //加载窗口列表
                TemplateMatch.GetInstance.Load_Window(ref comboBox_template_winlist, camera, regedit);

                //读取模板匹配参数
                updata_template_pamerater(false, true);

            }
            catch (Exception)
            {


            }
        }

        private void updata_img_memery(int tool_code)
        {
            try
            {
                //获取变量数据
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.template) return;

                updata_regedit_img();

                updata_template_pamerater(false, false);
            }
            catch (Exception)
            {


            }
        }


        private void button_template_new_win_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                TemplateMatch.GetInstance.NewWindow(ref comboBox_template_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_template_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_template_winlist.SelectedIndex > 0) comboBox_template_winlist.SelectedIndex = comboBox_template_winlist.SelectedIndex - 1;

                updata_template_pamerater(false, true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_template_next_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_template_winlist.SelectedIndex < comboBox_template_winlist.Items.Count - 1) comboBox_template_winlist.SelectedIndex = comboBox_template_winlist.SelectedIndex + 1;

                //读取模板匹配参数
                updata_template_pamerater(false, true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_template_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_template_pamerater(false, true);
        }

        private void button_template_create_model_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    UIMessageBox.ShowError("请先创建程序!");
                    return;
                }

                if (comboBox_template_winlist.Items.Count == 0)
                {
                    UIMessageBox.ShowError("请先创建窗口!");
                    return;
                }

                if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                {
                    UIMessageBox.ShowError("请先创建检测区域!");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_template_winlist.Text);

                TemplateMatch.GetInstance.local_template_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_template_img_process.Checked);
                TemplateMatch.GetInstance.local_template_parameter[camera].Mult = Convert.ToDouble(textBox_template_mult.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].Add = Convert.ToDouble(textBox_template_add.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].threshold_apply = Convert.ToInt16(checkBox_threshold_apply.Checked);
                TemplateMatch.GetInstance.local_template_parameter[camera].threshold_lower = Convert.ToInt16(textBox_threshold_lower.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].threshold_upper = Convert.ToInt16(textBox_threshold_upper.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].MatchMode = comboBox_template_match_mode.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].MatchMode = comboBox_template_match_mode.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].match_angle = Convert.ToDouble(textBox_template_angle.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].Contrast = Convert.ToDouble(textBox_template_min_contrast.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].Contrast_Filter = Convert.ToDouble(textBox_template_contrast_filter.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].level = comboBox_template_level.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].angle_step = comboBox_template_angle_step.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].metric = comboBox_match_metric.SelectedIndex;

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                TemplateMatch.GetInstance.ShapeMatchCreateModel(common_memory.GetInstance.template_img, CameraOperate.GetInstance._draw_roi_object, SettingWindow, camera, regedit, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_template_create_search_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    UIMessageBox.ShowError("请先创建程序!");
                    return;
                }

                if (comboBox_template_winlist.Items.Count == 0)
                {
                    UIMessageBox.ShowError("请先创建窗口!");
                    return;
                }

                if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                {
                    UIMessageBox.ShowError("请先创建检测区域!");
                    return;
                }

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                TemplateMatch.GetInstance.CreateSearchArea(CameraOperate.GetInstance._draw_roi_object, camera, regedit, comboBox_template_winlist.Text);

                //保存带数据的ROI区域
                TemplateMatch.GetInstance.write_roi_xlm(camera, regedit, comboBox_template_winlist.Text);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_template_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_template_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_template_winlist.Text);

                TemplateMatch.GetInstance.local_template_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_template_img_process.Checked);
                TemplateMatch.GetInstance.local_template_parameter[camera].Mult = Convert.ToDouble(textBox_template_mult.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].Add = Convert.ToDouble(textBox_template_add.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].threshold_apply = Convert.ToInt16(checkBox_threshold_apply.Checked);
                TemplateMatch.GetInstance.local_template_parameter[camera].threshold_lower = Convert.ToInt16(textBox_threshold_lower.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].threshold_upper = Convert.ToInt16(textBox_threshold_upper.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].MatchMode = comboBox_template_match_mode.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].match_angle = Convert.ToDouble(textBox_template_angle.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].Contrast = Convert.ToDouble(textBox_template_min_contrast.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].MinScore = Convert.ToDouble(textBox_template_min_score.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].MatchNum = Convert.ToInt16(textBox_template_match_no.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].level = comboBox_template_level.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].angle_step = comboBox_template_angle_step.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].overlap = Convert.ToDouble(textBox_match_overlap.Text);
                TemplateMatch.GetInstance.local_template_parameter[camera].coordinate = comboBox_template_coordinate.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].io_select = comboBox_template_io_out.SelectedIndex;
                TemplateMatch.GetInstance.local_template_parameter[camera].match_count_apply = Convert.ToInt16(checkBox_match_count_apply.Checked);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                TemplateMatch.GetInstance.template_detect(common_memory.GetInstance.template_img, SettingWindow, ref TemplateMatch.GetInstance.local_template_parameter[camera], camera, regedit, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex);

                label_template_px.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_x.Count > 0 ? TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_x[0].ToString("0.000") : "0";
                label_template_py.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_y.Count > 0 ? TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_y[0].ToString("0.000") : "0";
                label_template_pa.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_a.Count > 0 ? TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_a[0].ToString("0.000") : "0";
                label_template_ps.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_s.Count > 0 ? TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_s[0].ToString("0.000") : "0";
                label_template_count.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_match_count.ToString();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_template_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_template_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_template_winlist.Text);

                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].CheckImageProcess = Convert.ToInt16(checkBox_template_img_process.Checked);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_template_mult.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_template_add.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].threshold_apply = Convert.ToInt16(checkBox_threshold_apply.Checked);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].threshold_lower = Convert.ToInt16(textBox_threshold_lower.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].threshold_upper = Convert.ToInt16(textBox_threshold_upper.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].MatchMode = comboBox_template_match_mode.SelectedIndex;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].match_angle = Convert.ToDouble(textBox_template_angle.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].Contrast = Convert.ToDouble(textBox_template_min_contrast.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].MinScore = Convert.ToDouble(textBox_template_min_score.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].MatchNum = Convert.ToInt16(textBox_template_match_no.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].level = comboBox_template_level.SelectedIndex;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].angle_step = comboBox_template_angle_step.SelectedIndex;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].Contrast_Filter = Convert.ToDouble(textBox_template_contrast_filter.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].metric = comboBox_match_metric.SelectedIndex;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].overlap = Convert.ToDouble(textBox_match_overlap.Text);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].coordinate = comboBox_template_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].io_select = comboBox_template_io_out.SelectedIndex;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].identification_apply = Convert.ToInt16(checkBox_match_identification.Checked);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].win_describe = textBox_template_win_name.Text;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].match_count_apply = Convert.ToInt16(checkBox_match_count_apply.Checked);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].center_points_out_apply = Convert.ToInt16(checkBox_match_center_out_apply.Checked);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].center_points_deviation_out_apply = Convert.ToInt16(checkBox_match_center_deviation_apply.Checked);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].angle_out_apply = Convert.ToInt16(checkBox_angle_apply.Checked);
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].data_out_memery = comboBox_match_memery_out.SelectedIndex;

                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].detect_match_count = TemplateMatch.GetInstance.local_template_parameter[camera].detect_match_count;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].detect_point_x = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_x;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].detect_point_y = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_y;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].detect_point_a = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_a;
                Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].detect_point_s = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_s;

                TemplateMatch.GetInstance.SaveParameter(camera, regedit, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex);


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox_template_match_no_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                updata_template_pamerater(true, true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_match_snap_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_template_match_no.SelectedIndex == 0)
                {
                    MessageBox.Show("只有在多模版条件下使用该模式");
                    return;
                }

                CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[camera, regedit], camera);

                CameraOperate.GetInstance.GrabImage(ref common_memory.GetInstance.template_img[0], 0, camera, CameraOperate.GetInstance.camera_parameter[camera, regedit].ImageRotate);
                hWindowControl_set.var_add_image(common_memory.GetInstance.template_img[0]);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");  //close display
                HOperatorSet.ClearWindow(SettingWindow);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);

                if (comboBox_template_match_no.SelectedIndex >= 1)
                {
                    //保存到模板2以后的文件夹中

                    TemplateMatch.GetInstance.save_model_new_img(common_memory.GetInstance.template_img[0], camera, regedit, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex);

                    common_memory.GetInstance.load_img_memery(GlobalVariables.global_input_varible.program_no, camera, regedit);
                }
            }
            catch (Exception)
            {

            }
        }
        private void button_template_delete_model_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_template_match_no.SelectedIndex == 0)
                {
                    MessageBox.Show("只有在多模版条件下使用该模式");
                    return;
                }


                TemplateMatch.GetInstance.TemplateDeleteModel(comboBox_template_match_mode.SelectedIndex, comboBox_template_match_no.SelectedIndex, camera, regedit, comboBox_template_winlist.Text);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_match_load_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_template_match_no.SelectedIndex == 0)
                {
                    MessageBox.Show("只有在多模版条件下使用该模式");
                    return;
                }


                common_memory.GetInstance.template_img[0].Dispose();
                HOperatorSet.CopyObj(common_memory.GetInstance.run_img[camera][regedit][0], out common_memory.GetInstance.template_img[0], 1, -1);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");  //close display
                HOperatorSet.ClearWindow(SettingWindow);
                hWindowControl_set.var_add_image(common_memory.GetInstance.template_img[0]);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);
            }
            catch (Exception)
            {


            }

        }

        private void trackBar_threshold_lower_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_threshold_lower_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_threshold_lower_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_threshold_lower.Text = trackBar_threshold_lower.Value.ToString();

                if (b_mouse_press)
                {
                    TemplateMatch.GetInstance.local_template_parameter[camera].threshold_apply = Convert.ToInt16(checkBox_threshold_apply.Checked);
                    TemplateMatch.GetInstance.local_template_parameter[camera].threshold_lower = Convert.ToInt16(textBox_threshold_lower.Text);
                    TemplateMatch.GetInstance.local_template_parameter[camera].threshold_upper = Convert.ToInt16(textBox_threshold_upper.Text);

                    TemplateMatch.GetInstance.match_threshold_display(common_memory.GetInstance.template_img[img_memery], SettingWindow, camera,regedit, comboBox_template_winlist.Text);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_threshold_upper_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_threshold_upper.Text = trackBar_threshold_upper.Value.ToString();

                if (b_mouse_press)
                {
                    TemplateMatch.GetInstance.local_template_parameter[camera].threshold_apply = Convert.ToInt16(checkBox_threshold_apply.Checked);
                    TemplateMatch.GetInstance.local_template_parameter[camera].threshold_lower = Convert.ToInt16(textBox_threshold_lower.Text);
                    TemplateMatch.GetInstance.local_template_parameter[camera].threshold_upper = Convert.ToInt16(textBox_threshold_upper.Text);

                    TemplateMatch.GetInstance.match_threshold_display(common_memory.GetInstance.template_img[img_memery], SettingWindow, camera, regedit, comboBox_template_winlist.Text);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_threshold_lower_TextChanged(object sender, EventArgs e)
        {
            trackBar_threshold_lower.Value = Convert.ToInt16(textBox_threshold_lower.Text);
        }

        private void textBox_threshold_upper_TextChanged(object sender, EventArgs e)
        {
            trackBar_threshold_upper.Value = Convert.ToInt16(textBox_threshold_upper.Text);
        }

        private void button_template_del_win_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_template_winlist.Items.Count == 0) return;

                if (TemplateMatch.GetInstance.DeleteWindow(ref comboBox_template_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_template_pamerater(false, true);
                }


            }
            catch (System.Exception ex)
            {

            }
        }

        private void updata_template_pamerater(bool restart_load_memery, bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;

                if (comboBox_template_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_template_winlist.Text);

                //首先读取参数
                TemplateMatch.GetInstance.read_match_parameter(0, camera, regedit, WinNO.ToString(), false);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].color_img_memery;

                    //需要读取原始图像
                    if (restart_load_memery)
                    {
                        if (comboBox_template_match_no.SelectedIndex == 0)
                            CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, 0, hWindowControl_set);
                        else
                            TemplateMatch.GetInstance.read_model_new_img(SettingWindow, camera, regedit, 0, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex, hWindowControl_set);

                        common_memory.GetInstance.load_img_memery(GlobalVariables.global_input_varible.program_no, camera, regedit);

                        //显示需要的图像
                        if (img_memery != 0)
                        {
                            if (comboBox_template_match_no.SelectedIndex == 0)
                                CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, img_memery, hWindowControl_set);
                            else
                                TemplateMatch.GetInstance.read_model_new_img(SettingWindow, camera, regedit, img_memery, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex, hWindowControl_set);
                        }

                    }
                    else
                    {
                        if (comboBox_template_match_no.SelectedIndex == 0)
                            CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, img_memery, hWindowControl_set);
                        else
                            TemplateMatch.GetInstance.read_model_new_img(SettingWindow, camera, regedit, img_memery, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex, hWindowControl_set);
                    }
                }

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                TemplateMatch.GetInstance.read_global_parameter(ref CameraOperate.GetInstance._draw_roi_object, ref CameraOperate.GetInstance._draw_roi_object, ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, comboBox_template_winlist.Text, true, false);
                TemplateMatch.GetInstance.read_model_img(0, camera, regedit, comboBox_template_winlist.Text, comboBox_template_match_no.SelectedIndex);
                TemplateMatch.GetInstance.read_roi_xlm(camera, regedit, comboBox_template_winlist.Text);

                checkBox_template_img_process.Checked = Convert.ToBoolean(TemplateMatch.GetInstance.local_template_parameter[camera].CheckImageProcess);
                textBox_template_mult.Text = TemplateMatch.GetInstance.local_template_parameter[camera].Mult.ToString();
                textBox_template_add.Text = TemplateMatch.GetInstance.local_template_parameter[camera].Add.ToString();

                comboBox_template_match_mode.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].MatchMode;
                textBox_template_angle.Text = TemplateMatch.GetInstance.local_template_parameter[camera].match_angle.ToString();
                textBox_template_min_contrast.Text = TemplateMatch.GetInstance.local_template_parameter[camera].Contrast.ToString();
                textBox_template_min_score.Text = TemplateMatch.GetInstance.local_template_parameter[camera].MinScore.ToString();
                textBox_template_match_no.Text = TemplateMatch.GetInstance.local_template_parameter[camera].MatchNum.ToString();
                comboBox_template_level.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].level;
                comboBox_template_angle_step.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].angle_step;
                comboBox_match_metric.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].metric;
                textBox_match_overlap.Text = TemplateMatch.GetInstance.local_template_parameter[camera].overlap.ToString();
                textBox_template_contrast_filter.Text = TemplateMatch.GetInstance.local_template_parameter[camera].Contrast_Filter.ToString();
                checkBox_match_count_apply.Checked = Convert.ToBoolean(TemplateMatch.GetInstance.local_template_parameter[camera].match_count_apply);
                label_template_count.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_match_count.ToString();
                comboBox_template_coordinate.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].coordinate;
                comboBox_template_io_out.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].io_select;
                checkBox_match_identification.Checked = Convert.ToBoolean(TemplateMatch.GetInstance.local_template_parameter[camera].identification_apply);
                textBox_template_win_name.Text = TemplateMatch.GetInstance.local_template_parameter[camera].win_describe;
                checkBox_match_center_out_apply.Checked = Convert.ToBoolean(TemplateMatch.GetInstance.local_template_parameter[camera].center_points_out_apply);
                checkBox_match_center_deviation_apply.Checked = Convert.ToBoolean(TemplateMatch.GetInstance.local_template_parameter[camera].center_points_deviation_out_apply);
                checkBox_angle_apply.Checked = Convert.ToBoolean(TemplateMatch.GetInstance.local_template_parameter[camera].angle_out_apply);
                comboBox_match_memery_out.SelectedIndex = TemplateMatch.GetInstance.local_template_parameter[camera].data_out_memery;
                checkBox_threshold_apply.Checked = Convert.ToBoolean(TemplateMatch.GetInstance.local_template_parameter[camera].threshold_apply);
                textBox_threshold_lower.Text = TemplateMatch.GetInstance.local_template_parameter[camera].threshold_lower.ToString();
                textBox_threshold_upper.Text = TemplateMatch.GetInstance.local_template_parameter[camera].threshold_upper.ToString();

                if (TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_x.Count > 0)
                    label_template_px.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_x[0].ToString("0.000");
                if (TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_y.Count > 0)
                    label_template_py.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_y[0].ToString("0.000");
                if (TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_a.Count > 0)
                    label_template_pa.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_a[0].ToString("0.000");
                if (TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_s.Count > 0)
                    label_template_ps.Text = TemplateMatch.GetInstance.local_template_parameter[camera].detect_point_s[0].ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
