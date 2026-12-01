using HalconDotNet;
using Sunny.UI;
using System;
using System.Windows.Forms;
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_area : Form
    {
        Form_set ParentFrom = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        HTuple SettingWindow = null;

        public Form_area(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_area_display_mode.Items.Add("轮廓模式");
            comboBox_area_display_mode.Items.Add("填充模式");

            comboBox_area_mode.Items.Add("二值化");
            comboBox_area_mode.Items.Add("白色范围抓黑色");
            comboBox_area_mode.Items.Add("黑色范围抓白色");
            comboBox_area_mode.Items.Add("自动ROI");
            comboBox_area_mode.Items.Add("黑色范围向外延伸");

            comboBox_area_io_select.Items.Add("无");
            comboBox_area_coordinate.Items.Add("无");

            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_area_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 0; i < 10; i++) comboBox_area_memery_out.Items.Add("内存组" + (i + 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_area_io_select.Items.Add("输出" + i.ToString());

            SettingWindow = common_memory.GetInstance.SettingWindow;
        }

        private void Form_area_Load(object sender, EventArgs e)
        {
            init();
        }

        private void init()
        {

        }

        private void updata_img_memery(int tool_code)
        {
            try
            {    //获取变量数据
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.area) return;

                updata_regedit_img();
                updata_area_measure_parameter(false);
            }
            catch (Exception)
            {


            }
        }

        private void updata_regedit_img()
        {
            CameraOperate.GetInstance.display_template_img(common_memory.GetInstance.SettingWindow, camera, regedit, img_memery, common_memory.GetInstance.HWindow_port);
        }

        private void button_area_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                Area_Measure.GetInstance.NewWindow(ref comboBox_areawinlist, camera, regedit);

                //加载面积检测ROI窗口
                Area_Measure.GetInstance.load_win_roi(camera, regedit, comboBox_areawinlist.Text, ref comboBox_area_input_roi);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_area_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_areawinlist.Items.Count == 0) return;

                if (Area_Measure.GetInstance.DeleteWindow(ref comboBox_areawinlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_area_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }


        private void button_area_previous_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_areawinlist.SelectedIndex > 0) comboBox_areawinlist.SelectedIndex = comboBox_areawinlist.SelectedIndex - 1;

                updata_area_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }

        }

        private void button_area_next_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_areawinlist.SelectedIndex < comboBox_areawinlist.Items.Count - 1) comboBox_areawinlist.SelectedIndex = comboBox_areawinlist.SelectedIndex + 1;

                updata_area_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_area_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_areawinlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }

            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_areawinlist.Text);

            Area_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
            Area_Measure.GetInstance.write_roi_xlm( camera, regedit, WinNO);
        }

        private void button_area_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_areawinlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_areawinlist.Text);

                if (comboBox_area_mode.SelectedIndex == 0)
                {
                    if (trackBar_area_threshold_lower.Value > trackBar_area_threshold_upper.Value)
                    {
                        //UIMessageDialog.ShowMessageDialog("二值化下限不能超过上限", UILocalize.InfoTitle, false, UIStyle.Red)
                        UIMessageBox.ShowError("二值化下限不能超过上限");

                        if (trackBar_area_threshold_upper.Value > 0) trackBar_area_threshold_lower.Value = trackBar_area_threshold_upper.Value - 1;
                        else
                        {
                            trackBar_area_threshold_lower.Value = 0;
                            trackBar_area_threshold_upper.Value = 128;
                        }

                        return;
                    }
                }

                Area_Measure.GetInstance.local_area_parameter[camera].area_input_roi_select = comboBox_area_input_roi.Text;
                Area_Measure.GetInstance.local_area_parameter[camera].area_fill_apply = Convert.ToInt16(checkBox_area_fill_apply.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_areaimageprocess.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].Mult = Convert.ToDouble(textBox_areamult.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].Add = Convert.ToDouble(textBox_areaadd.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].coordinate = comboBox_area_coordinate.SelectedIndex;
                Area_Measure.GetInstance.local_area_parameter[camera].io_select = comboBox_area_io_select.SelectedIndex;
                Area_Measure.GetInstance.local_area_parameter[camera].display_mode = comboBox_area_display_mode.SelectedIndex;
                Area_Measure.GetInstance.local_area_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Area_Measure.GetInstance.local_area_parameter[camera].area_mode = comboBox_area_mode.SelectedIndex;
                Area_Measure.GetInstance.local_area_parameter[camera].area_mark_apply = Convert.ToInt16(checkBox_areaimageprocess.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].threshold_lower = Convert.ToInt16(trackBar_area_threshold_lower.Value);
                Area_Measure.GetInstance.local_area_parameter[camera].threshold_upper = Convert.ToInt16(trackBar_area_threshold_upper.Value);
                Area_Measure.GetInstance.local_area_parameter[camera].select_area_apply = Convert.ToInt32(checkBox_Select_Area.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].select_area_max = Convert.ToDouble(textBox_select_area_max.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].select_area_min = Convert.ToDouble(textBox_select_area_min.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].select_width_apply = Convert.ToInt32(checkBox_area_width_select.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].select_width_min = Convert.ToDouble(textBox_select_width_min.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].select_width_max = Convert.ToDouble(textBox_select_width_max.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].select_height_apply = Convert.ToInt32(checkBox_area_height_select.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].select_height_min = Convert.ToDouble(textBox_select_height_min.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].select_height_max = Convert.ToDouble(textBox_select_height_max.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].open_area_apply = Convert.ToInt32(checkBox_areaopen.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].open_area_width = Convert.ToDouble(textBox_area_open_width.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].open_area_height = Convert.ToDouble(textBox_area_open_height.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].close_area_apply = Convert.ToInt32(checkBox_areaclose.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].close_area_width = Convert.ToDouble(textBox_area_close_width.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].close_area_height = Convert.ToDouble(textBox_area_close_height.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].area_judge_apply = Convert.ToInt32(checkBox_area_apply.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].area_detect_upper = Convert.ToDouble(textBox_areaupper.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].area_detect_lower = Convert.ToDouble(textBox_arealower.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].count_judge_apply = Convert.ToInt32(checkBox_count_apply.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].count_detect_upper = Convert.ToInt32(textBox_count_upper.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].count_detect_lower = Convert.ToInt32(textBox_count_lower.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].area_contract = Convert.ToInt32(textBox_contract.Text);

                Area_Measure.GetInstance.local_area_parameter[camera].center_calculate_apply = Convert.ToInt16(checkBox_area_calculate_apply.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].area_dist_min_lower = Convert.ToDouble(textBox_area_min_dist_lower.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].area_dist_min_upper = Convert.ToDouble(textBox_area_min_dist_upper.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].area_dist_max_lower = Convert.ToDouble(textBox_area_max_dist_lower.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].area_dist_max_upper = Convert.ToDouble(textBox_area_max_dist_upper.Text);

                Area_Measure.GetInstance.local_area_parameter[camera].threshold_lower_scope = Convert.ToInt16(textBox_threshold_lower_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].threshold_upper_scope = Convert.ToInt16(textBox_threshold_upper_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].open_apply_scope = Convert.ToInt16(checkBox_area_open_apply_scope.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].open_width_scope = Convert.ToInt32(textBox_area_open_width_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].open_height_scope = Convert.ToInt32(textBox_area_open_height_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].close_apply_scope = Convert.ToInt16(checkBox_area_close_apply_scope.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].close_width_scope = Convert.ToInt32(textBox_area_close_width_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].close_height_scope = Convert.ToInt32(textBox_area_close_height_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].open_radius_apply_scope = Convert.ToInt16(checkBox_area_radius_open_apply_scope.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].open_radius_width_scope = Convert.ToInt32(textBox_area_radius_open_width_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].close_radius_apply_scope = Convert.ToInt16(checkBox_area_radius_close_apply_scope.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].close_radius_width_scope = Convert.ToInt32(textBox_area_radius_close_width_scope.Text);
                Area_Measure.GetInstance.local_area_parameter[camera].area_select_apply_scope = Convert.ToInt16(checkBox_area_select_apply_scope.Checked);
                Area_Measure.GetInstance.local_area_parameter[camera].area_select_min_scope = Convert.ToInt32(textBox_area_select_min_scope.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[Area_Measure.GetInstance.local_area_parameter[camera].color_img_memery], SettingWindow);

                Area_Measure.GetInstance.AreaDeetctMeasure(common_memory.GetInstance.template_img, SettingWindow, null, null, camera, regedit, comboBox_areawinlist.Text, false, true, false, 2);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_areadetect.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_area.ToString();
                textBox_count_detect.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_count.ToString();
                textBox_area_min_dist.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_area_dist_min.ToString("0.000");
                textBox_area_max_dist.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_area_dist_max.ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_area_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_areawinlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_areawinlist.Text);

                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_input_roi_select = comboBox_area_input_roi.Text;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_fill_apply = Convert.ToInt16(checkBox_area_fill_apply.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].center_points_out_apply = Convert.ToInt16(checkBox_area_center_out_apply.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].center_points_deviation_out_apply = Convert.ToInt16(checkBox_area_center_deviation_apply.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].CheckImageProcess = Convert.ToInt16(checkBox_areaimageprocess.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_areamult.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_areaadd.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].coordinate = comboBox_area_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].io_select = comboBox_area_io_select.SelectedIndex;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].win_describe = textBox_area_winname.Text;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].display_mode = comboBox_area_display_mode.SelectedIndex;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].data_out_memery = comboBox_area_memery_out.SelectedIndex;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_mode = comboBox_area_mode.SelectedIndex;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_mark_apply = Convert.ToInt16( checkBox_mark_apply.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].threshold_lower = Convert.ToInt16(trackBar_area_threshold_lower.Value);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].threshold_upper = Convert.ToInt16(trackBar_area_threshold_upper.Value);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_area_apply = Convert.ToInt32(checkBox_Select_Area.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_area_max = Convert.ToDouble(textBox_select_area_max.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_area_min = Convert.ToDouble(textBox_select_area_min.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_width_apply = Convert.ToInt32(checkBox_area_width_select.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_width_min = Convert.ToDouble(textBox_select_width_min.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_width_max = Convert.ToDouble(textBox_select_width_max.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_height_apply = Convert.ToInt32(checkBox_area_height_select.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_height_min = Convert.ToDouble(textBox_select_height_min.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].select_height_max = Convert.ToDouble(textBox_select_height_max.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_area_apply = Convert.ToInt32(checkBox_areaopen.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_area_width = Convert.ToDouble(textBox_area_open_width.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_area_height = Convert.ToDouble(textBox_area_open_height.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_area_apply = Convert.ToInt32(checkBox_areaclose.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_area_width = Convert.ToDouble(textBox_area_close_width.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_area_height = Convert.ToDouble(textBox_area_close_height.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_judge_apply = Convert.ToInt32(checkBox_area_apply.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_detect_upper = Convert.ToDouble(textBox_areaupper.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_detect_lower = Convert.ToDouble(textBox_arealower.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].count_judge_apply = Convert.ToInt32(checkBox_count_apply.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].count_detect_upper = Convert.ToInt32(textBox_count_upper.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].count_detect_lower = Convert.ToInt32(textBox_count_lower.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].center_calculate_apply = Convert.ToInt16(checkBox_area_calculate_apply.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_dist_min_lower = Convert.ToDouble(textBox_area_min_dist_lower.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_dist_min_upper = Convert.ToDouble(textBox_area_min_dist_upper.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_dist_max_lower = Convert.ToDouble(textBox_area_max_dist_lower.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_dist_max_upper = Convert.ToDouble(textBox_area_max_dist_upper.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_contract = Convert.ToInt16(textBox_contract.Text);

                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].threshold_lower_scope = Convert.ToInt16(textBox_threshold_lower_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].threshold_upper_scope = Convert.ToInt16(textBox_threshold_upper_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_apply_scope = Convert.ToInt16(checkBox_area_open_apply_scope.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_width_scope = Convert.ToInt32(textBox_area_open_width_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_height_scope = Convert.ToInt32(textBox_area_open_height_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_apply_scope = Convert.ToInt16(checkBox_area_close_apply_scope.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_width_scope = Convert.ToInt32(textBox_area_close_width_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_height_scope = Convert.ToInt32(textBox_area_close_height_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_radius_apply_scope = Convert.ToInt16(checkBox_area_radius_open_apply_scope.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].open_radius_width_scope = Convert.ToInt32(textBox_area_radius_open_width_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_radius_apply_scope = Convert.ToInt16(checkBox_area_radius_close_apply_scope.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].close_radius_width_scope = Convert.ToInt32(textBox_area_radius_close_width_scope.Text);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_select_apply_scope = Convert.ToInt16(checkBox_area_select_apply_scope.Checked);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].area_select_min_scope = Convert.ToInt32(textBox_area_select_min_scope.Text);

                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].array_point_x = Data_Operate.GetInstance.Clone(Area_Measure.GetInstance.local_area_parameter[camera].detect_point_x);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].array_point_y = Data_Operate.GetInstance.Clone(Area_Measure.GetInstance.local_area_parameter[camera].detect_point_y);
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].out_area = Area_Measure.GetInstance.local_area_parameter[camera].out_area;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].out_count = Area_Measure.GetInstance.local_area_parameter[camera].out_count;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].out_area_dist_min = Area_Measure.GetInstance.local_area_parameter[camera].out_area_dist_min;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].out_area_dist_max = Area_Measure.GetInstance.local_area_parameter[camera].out_area_dist_max;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].out_center_x = Area_Measure.GetInstance.local_area_parameter[camera].out_center_x;
                Memery_Operate.GetInstance.area_parameter[camera, regedit, WinNO].out_center_y = Area_Measure.GetInstance.local_area_parameter[camera].out_center_y;

                Area_Measure.GetInstance.SavePara(camera, regedit, WinNO);

            }
            catch (Exception)
            {


            }
        }

        private void button_area_run_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_areawinlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                //读取跟踪定位的多模板匹配信息
                /*template_match.create_multiple_match_coordinate_from_file(camera, regedit, comboBox_area_coordinate.SelectedIndex);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(SettingImage[area_measure_parameter.color_img_memery], SettingWindow);

                area_measure_handle.AreaDeetctMeasure(SettingImage, SettingWindow, ref area_measure_parameter, ref area_measure_out_data, null, camera, regedit, comboBox_areawinlist.Text, true, false, 1);

                HOperatorSet.FlushBuffer(SettingWindow);

                //保存当前外接矩形参数坐标
                area_measure_handle.save_out_data(area_measure_out_data, camera, regedit, comboBox_areawinlist.Text);*/
            }
            catch (Exception)
            {

            }
        }

        private void trackBar_area_threshold_lower_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_area_threshold_lower_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_area_threshold_lower_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_threshold_lower.Text = trackBar_area_threshold_lower.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_area_threshold_upper_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_threshold_upper.Text = trackBar_area_threshold_upper.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_area_threshold_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_threshold_lower.Value = Convert.ToInt16(textBox_area_threshold_lower.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_area_threshold_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_threshold_upper.Value = Convert.ToInt16(textBox_area_threshold_upper.Text);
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.area) return;

                //加载窗口列表
                Area_Measure.GetInstance.Load_Window(ref comboBox_areawinlist, camera, regedit);

                //读取注册图片
                //updata_regedit_img();

                //读取模板匹配参数
                updata_area_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void comboBox_area_mode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (comboBox_area_mode.SelectedIndex == 0)
            {
                label52.Text = "下限";
                label53.Text = "上限";
            }
            else if (comboBox_area_mode.SelectedIndex == 1)
            {
                label52.Text = "白色范围";
                label53.Text = "黑色缺陷";
            }
            else if (comboBox_area_mode.SelectedIndex == 2)
            {
                label52.Text = "黑色范围";
                label53.Text = "白色缺陷";
            }
        }

        private void trackBar_area_open_width_scope_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_area_open_width_scope_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_area_open_width_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_open_width_scope.Text = trackBar_area_open_width_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_area_open_height_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_open_height_scope.Text = trackBar_area_open_height_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_area_open_close_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_close_width_scope.Text = trackBar_area_open_close_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_area_close_height_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_close_height_scope.Text = trackBar_area_close_height_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_area_radius_close_width_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_radius_close_width_scope.Text = trackBar_area_radius_close_width_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_area_select_min_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_select_min_scope.Text = trackBar_area_select_min_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_area_open_width_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_open_width_scope.Value = Convert.ToInt16(textBox_area_open_width_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void textBox_area_open_height_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_open_height_scope.Value = Convert.ToInt16(textBox_area_open_height_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void textBox_area_close_width_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_open_close_scope.Value = Convert.ToInt16(textBox_area_close_width_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void textBox_area_close_height_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_close_height_scope.Value = Convert.ToInt16(textBox_area_close_height_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void textBox_area_radius_close_width_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_radius_close_width_scope.Value = Convert.ToInt16(textBox_area_radius_close_width_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void textBox_area_select_min_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_area_select_min_scope.Value = Convert.ToInt32(textBox_area_select_min_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void comboBox_areawinlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_area_measure_parameter(true);
        }

        private void trackBar_threshold_lower_scope_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_threshold_lower_scope_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_threshold_lower_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_threshold_lower_scope.Text = trackBar_threshold_lower_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_threshold_upper_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_threshold_upper_scope.Text = trackBar_threshold_upper_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_threshold_lower_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_threshold_lower_scope.Value = Convert.ToInt16(textBox_threshold_lower_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void textBox_threshold_upper_scope_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_threshold_upper_scope.Value = Convert.ToInt16(textBox_threshold_upper_scope.Text);

            }
            catch (Exception)
            {


            }
        }

        private void trackBar_area_radius_open_width_scope_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_area_radius_open_width_scope_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_area_radius_open_width_scope_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_area_radius_open_width_scope.Text = trackBar_area_radius_open_width_scope.Value.ToString();

                if (b_mouse_press) button_area_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private bool display_area_input_roi_select(string r_win)
        {
            try
            {
                if (comboBox_area_input_roi.Items.Count == 1 || r_win == "none")
                {
                    comboBox_area_input_roi.SelectedIndex = 0;
                    return false;
                }

                for (int i = 1; i < comboBox_area_input_roi.Items.Count; i++)
                {
                    if (r_win == comboBox_area_input_roi.Items[i].ToString())
                    {
                        comboBox_area_input_roi.SelectedIndex = i;
                        return true;
                    }
                }

                comboBox_area_input_roi.SelectedIndex = 0;
                return false;


            }
            catch (Exception)
            {
                return false;
            }
        }

        private void updata_area_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                int last_win = 0;
                if (comboBox_areawinlist.Text != "") WinNO = Convert.ToInt16(comboBox_areawinlist.Text);

                Area_Measure.GetInstance.load_win_roi(camera, regedit, comboBox_areawinlist.Text, ref comboBox_area_input_roi);
                Area_Measure.GetInstance.ReadPara(0, camera, regedit, WinNO);

                if(updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Area_Measure.GetInstance.local_area_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }

                if (display_area_input_roi_select(Area_Measure.GetInstance.local_area_parameter[camera].area_input_roi_select))
                {
                    last_win = Convert.ToInt16(Area_Measure.GetInstance.local_area_parameter[camera].area_input_roi_select);
                    Area_Measure.GetInstance.read_area_region(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, last_win, true);
                }
                else
                {
                    Area_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true);
                    Area_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());
                }

                checkBox_areaimageprocess.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].CheckImageProcess);
                textBox_areamult.Text = Area_Measure.GetInstance.local_area_parameter[camera].Mult.ToString();
                textBox_areaadd.Text = Area_Measure.GetInstance.local_area_parameter[camera].Add.ToString();
                comboBox_area_coordinate.SelectedIndex = Area_Measure.GetInstance.local_area_parameter[camera].coordinate;
                comboBox_area_io_select.SelectedIndex = Area_Measure.GetInstance.local_area_parameter[camera].io_select;
                textBox_area_winname.Text = Area_Measure.GetInstance.local_area_parameter[camera].win_describe;
                comboBox_area_display_mode.SelectedIndex = Area_Measure.GetInstance.local_area_parameter[camera].display_mode;
                checkBox_area_center_out_apply.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].center_points_out_apply);
                checkBox_area_center_deviation_apply.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].center_points_deviation_out_apply);
                checkBox_area_fill_apply.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].area_fill_apply);
                comboBox_area_memery_out.SelectedIndex = Area_Measure.GetInstance.local_area_parameter[camera].data_out_memery;
                comboBox_area_mode.SelectedIndex = Area_Measure.GetInstance.local_area_parameter[camera].area_mode;
                checkBox_mark_apply.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].area_mark_apply);
                textBox_area_threshold_lower.Text = Area_Measure.GetInstance.local_area_parameter[camera].threshold_lower.ToString();
                textBox_area_threshold_upper.Text = Area_Measure.GetInstance.local_area_parameter[camera].threshold_upper.ToString();

                checkBox_Select_Area.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].select_area_apply);
                textBox_select_area_max.Text = Area_Measure.GetInstance.local_area_parameter[camera].select_area_max.ToString();
                textBox_select_area_min.Text = Area_Measure.GetInstance.local_area_parameter[camera].select_area_min.ToString();

                checkBox_area_width_select.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].select_width_apply);
                textBox_select_width_max.Text = Area_Measure.GetInstance.local_area_parameter[camera].select_width_max.ToString();
                textBox_select_width_min.Text = Area_Measure.GetInstance.local_area_parameter[camera].select_width_min.ToString();

                checkBox_area_height_select.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].select_height_apply);
                textBox_select_height_max.Text = Area_Measure.GetInstance.local_area_parameter[camera].select_height_max.ToString();
                textBox_select_height_min.Text = Area_Measure.GetInstance.local_area_parameter[camera].select_height_min.ToString();
                checkBox_areaopen.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].open_area_apply);
                textBox_area_open_width.Text = Area_Measure.GetInstance.local_area_parameter[camera].open_area_width.ToString();
                textBox_area_open_height.Text = Area_Measure.GetInstance.local_area_parameter[camera].open_area_height.ToString();
                checkBox_areaclose.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].close_area_apply);
                textBox_area_close_width.Text = Area_Measure.GetInstance.local_area_parameter[camera].close_area_width.ToString();
                textBox_area_close_height.Text = Area_Measure.GetInstance.local_area_parameter[camera].close_area_height.ToString();
                checkBox_area_apply.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].area_judge_apply);
                textBox_areaupper.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_detect_upper.ToString();
                textBox_arealower.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_detect_lower.ToString();
                checkBox_count_apply.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].count_judge_apply);
                textBox_count_upper.Text = Area_Measure.GetInstance.local_area_parameter[camera].count_detect_upper.ToString();
                textBox_count_lower.Text = Area_Measure.GetInstance.local_area_parameter[camera].count_detect_lower.ToString();
                checkBox_area_calculate_apply.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].center_calculate_apply);
                textBox_area_min_dist_lower.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_dist_min_lower.ToString();
                textBox_area_min_dist_upper.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_dist_min_upper.ToString();
                textBox_area_max_dist_lower.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_dist_max_lower.ToString();
                textBox_area_max_dist_upper.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_dist_max_upper.ToString();

                textBox_threshold_lower_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].threshold_lower_scope.ToString();
                textBox_threshold_upper_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].threshold_upper_scope.ToString();
                checkBox_area_open_apply_scope.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].open_apply_scope);
                textBox_area_open_width_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].open_width_scope.ToString();
                textBox_area_open_height_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].open_height_scope.ToString();
                checkBox_area_close_apply_scope.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].close_apply_scope);
                textBox_area_close_width_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].close_width_scope.ToString();
                textBox_area_close_height_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].close_height_scope.ToString();
                checkBox_area_radius_open_apply_scope.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].open_radius_apply_scope);
                textBox_area_radius_open_width_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].open_radius_width_scope.ToString();
                checkBox_area_radius_close_apply_scope.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].close_radius_apply_scope);
                textBox_area_radius_close_width_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].close_radius_width_scope.ToString();
                checkBox_area_select_apply_scope.Checked = Convert.ToBoolean(Area_Measure.GetInstance.local_area_parameter[camera].area_select_apply_scope);
                textBox_area_select_min_scope.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_select_min_scope.ToString();

                textBox_areadetect.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_area.ToString();
                textBox_count_detect.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_count.ToString();
                textBox_area_min_dist.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_area_dist_min.ToString();
                textBox_area_max_dist.Text = Area_Measure.GetInstance.local_area_parameter[camera].out_area_dist_max.ToString();
                textBox_contract.Text = Area_Measure.GetInstance.local_area_parameter[camera].area_contract.ToString();

                if (comboBox_area_mode.SelectedIndex == 0)
                {
                    label52.Text = "下限";
                    label53.Text = "上限";
                }
                else if (comboBox_area_mode.SelectedIndex == 1)
                {
                    label52.Text = "白色范围";
                    label53.Text = "黑色缺陷";
                }
                else if (comboBox_area_mode.SelectedIndex == 2)
                {
                    label52.Text = "黑色范围";
                    label53.Text = "白色缺陷";
                }





            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
