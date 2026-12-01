using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Windows.Forms;
using vision.Data;
using vision.View;

namespace vision.FORM_SET
{
    public partial class Form_edge : Form
    {

        Form_set ParentFrom = null;//主窗体
        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_edge(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_edge_io_select.Items.Add("无");
            comboBox_edge_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_edge_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 0; i < 10; i++) comboBox_memery_out.Items.Add("内存组" + (i + 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_edge_io_select.Items.Add("输出端口" + i.ToString());

            comboBox_EdgeMode.Items.Add("边缘检测");
            comboBox_EdgeMode.Items.Add("拟合直线");
            comboBox_EdgeMode.Items.Add("Pin宽度检测");
            comboBox_EdgeMode.Items.Add("Pin间距检测");
            comboBox_EdgeMode.Items.Add("Pin中心距");
            comboBox_EdgeMode.Items.Add("边缘宽度");
            comboBox_EdgeMode.Items.Add("趋势边缘宽度");

            comboBox_transition.Items.Add("所有");
            comboBox_transition.Items.Add("从黑到白");
            comboBox_transition.Items.Add("从白到黑");
            comboBox_select.Items.Add("所有");
            comboBox_select.Items.Add("第一条");
            comboBox_select.Items.Add("最后一条");

            comboBox_edge_width_mode.Items.Add("最近");
            comboBox_edge_width_mode.Items.Add("最远");
            comboBox_edge_width_mode.Items.Add("中心");
            comboBox_edge_width_mode.SelectedIndex = 0;

            listView_edge_pos.View = System.Windows.Forms.View.Details;
            listView_edge_pos.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView_edge_pos.Columns.Add("ID", 40, HorizontalAlignment.Center);
            listView_edge_pos.Columns.Add("已找到", 70, HorizontalAlignment.Center);
            listView_edge_pos.Columns.Add("X(mm)", 100, HorizontalAlignment.Center);
            listView_edge_pos.Columns.Add("Y(mm)", 100, HorizontalAlignment.Center);
            listView_edge_pos.Columns.Add("距离(mm)", 120, HorizontalAlignment.Center);

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }

        private void Form_edge_Load(object sender, EventArgs e)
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.edge) return;

                updata_regedit_img();
                updata_edge_measure_parameter(false);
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
            {   //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.edge) return;

                //加载窗口列表
                Edge_Measure.GetInstance.Load_Window(ref comboBox_edge_winlist, camera, regedit);

                //读取模板匹配参数
                updata_edge_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }


        private void button_edge_roi_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_edge_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }
                if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                {
                    UIMessageBox.ShowError("请先创建检测区域!");
                    return;
                }
                int WinNO = Convert.ToInt16(comboBox_edge_winlist.Text);

                HTuple roi_data = ROI_Control.GetInstance.get_roi_data();
                ROI_Control.GetInstance.style = ROI_Control.GetInstance.get_roi_shape(0);

                if (ROI_Control.GetInstance.style == 1) //rect2
                {
                    CameraOperate.GetInstance.rect2_Row = roi_data.TupleSelect(0);
                    CameraOperate.GetInstance.rect2_Column = roi_data.TupleSelect(1);
                    CameraOperate.GetInstance.rect2_Phi = roi_data.TupleSelect(2);
                    CameraOperate.GetInstance.rect2_Length1 = roi_data.TupleSelect(3);
                    CameraOperate.GetInstance.rect2_Length2 = roi_data.TupleSelect(4);
                }
                else if (ROI_Control.GetInstance.style == 5)  //line
                {
                    CameraOperate.GetInstance.line_row1 = roi_data.TupleSelect(0);
                    CameraOperate.GetInstance.line_column1 = roi_data.TupleSelect(1);
                    CameraOperate.GetInstance.line_row2 = roi_data.TupleSelect(2);
                    CameraOperate.GetInstance.line_column2 = roi_data.TupleSelect(3);
                }

                //更新原始内存
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Offset = Convert.ToInt16(textBox_edge_offset.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Shift = Convert.ToInt16(textBox_edge_shift.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.ElementWidth = Convert.ToInt16(textBox_edge_width.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Row = CameraOperate.GetInstance.rect2_Row;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Column = CameraOperate.GetInstance.rect2_Column;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Phi = CameraOperate.GetInstance.rect2_Phi;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Length1 = CameraOperate.GetInstance.rect2_Length1;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Length2 = CameraOperate.GetInstance.rect2_Length2;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_row1 = CameraOperate.GetInstance.line_row1;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_column1 = CameraOperate.GetInstance.line_column1;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_row2 = CameraOperate.GetInstance.line_row2;
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_column2 = CameraOperate.GetInstance.line_column2;

                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Offset = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Offset;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Shift = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Shift;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].ElementWidth = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.ElementWidth;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Row = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Row;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Column = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Column;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Phi = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Phi;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Length1 = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Length1;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Length2 = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Rectangle2_Length2;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].line_row1 = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_row1;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].line_column1 = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_column1;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].line_row2 = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_row2;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].line_column2 = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.line_column2;

                //参数写入保存
                Edge_Measure.GetInstance.save_roi_parameter(CameraOperate.GetInstance._draw_roi_object, camera, regedit, comboBox_edge_winlist.Text);
                Edge_Measure.GetInstance.write_roi_xlm(camera, regedit, comboBox_edge_winlist.Text);
            }
            catch (Exception)
            {

            }

        }

        private void button_edge_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_edge_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_edge_winlist.Text);
                int color_memery = ParentFrom.comboBox_color_memery.SelectedIndex;

                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Offset = Convert.ToInt16(textBox_edge_offset.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Shift = Convert.ToInt16(textBox_edge_shift.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.ElementWidth = Convert.ToInt16(textBox_edge_width.Text);

                Edge_Measure.GetInstance.local_edge_parameter[camera].CheckImageProcess = Convert.ToUInt16(checkBox_dege_imageprocess.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].Mult = Convert.ToDouble(textBox_edge_mult.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].Add = Convert.ToDouble(textBox_edge_add.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].coordinate = comboBox_edge_coordinate.SelectedIndex;
                Edge_Measure.GetInstance.local_edge_parameter[camera].io_select = comboBox_edge_io_select.SelectedIndex;
                Edge_Measure.GetInstance.local_edge_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_mode = Convert.ToInt32(comboBox_EdgeMode.SelectedIndex);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_sigma = Convert.ToDouble(textBox_sigma.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_threshold = Convert.ToDouble(textBox_edge_threshold.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_transition = Convert.ToInt32(comboBox_transition.SelectedIndex);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_select = Convert.ToInt32(comboBox_select.SelectedIndex);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_width_mode = comboBox_edge_width_mode.SelectedIndex;
                Edge_Measure.GetInstance.local_edge_parameter[camera].x_point_judge = Convert.ToInt32(checkBox_XJudge.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].y_point_judge = Convert.ToInt32(checkBox_YJudge.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].x_point_lower = Convert.ToDouble(textBox_edge_X_min.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].x_point_upper = Convert.ToDouble(textBox_edge_X_max.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].y_point_lower = Convert.ToDouble(textBox_edge_Y_min.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].y_point_upper = Convert.ToDouble(textBox_edge_Y_max.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_judge = Convert.ToInt32(checkBox_edge_count_judge.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_lower = Convert.ToInt32(textBox_edge_count_lower.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_upper = Convert.ToInt32(textBox_edge_count_upper.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].dist_judge = Convert.ToInt32(checkBox_DistJudge.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].dist_offset = Convert.ToDouble(textBox_edge_dist_offset.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].dist_lower = Convert.ToDouble(textBox_dist_min.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].dist_upper = Convert.ToDouble(textBox_dist_max.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_judge = Convert.ToInt32(checkBox_fitline_judge.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_lower = Convert.ToDouble(textBox_fitline_lower.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_upper = Convert.ToDouble(textBox_fitline_upper.Text);
                Edge_Measure.GetInstance.local_edge_parameter[camera].out_edge_peak = Convert.ToInt32(checkBox_edge_out_peak.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].display_cross = Convert.ToInt16(checkBox_edge_display_cross.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].accurate_apply = Convert.ToInt16(checkBox_accurate_apply.Checked);
                Edge_Measure.GetInstance.local_edge_parameter[camera].accurate_stand = Convert.ToDouble(textBox_stand.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[color_memery], SettingWindow);

                Edge_Measure.GetInstance.EdgePosDeetctMeasure(common_memory.GetInstance.template_img, SettingWindow, ref Edge_Measure.GetInstance.local_edge_parameter[camera], listView_edge_pos, null, camera, regedit, comboBox_edge_winlist.Text);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                //输出参数
                textBox_edge_pos_count.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_detect.ToString();
                textBox_edge_dist_min.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].dist_detect_min.ToString("#0.000");
                textBox_edge_dist_max.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].dist_detect_max.ToString("#0.000");
                textBox_fitline_min.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_detect_min.ToString("#0.000");
                textBox_fitline_max.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_detect_max.ToString("#0.000");
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_edge_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_edge_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_edge_winlist.Text);

                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].CheckImageProcess = Convert.ToUInt16(checkBox_dege_imageprocess.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_edge_mult.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_edge_add.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].coordinate = comboBox_edge_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].io_select = comboBox_edge_io_select.SelectedIndex;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].win_describe = textBox_edge_winname.Text;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_mode = Convert.ToInt32(comboBox_EdgeMode.SelectedIndex);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_sigma = Convert.ToDouble(textBox_sigma.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_threshold = Convert.ToDouble(textBox_edge_threshold.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_transition = Convert.ToInt32(comboBox_transition.SelectedIndex);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_select = Convert.ToInt32(comboBox_select.SelectedIndex);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_width_mode = comboBox_edge_width_mode.SelectedIndex;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].x_point_judge = Convert.ToInt32(checkBox_XJudge.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].y_point_judge = Convert.ToInt32(checkBox_YJudge.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].x_point_lower = Convert.ToDouble(textBox_edge_X_min.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].x_point_upper = Convert.ToDouble(textBox_edge_X_max.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].y_point_lower = Convert.ToDouble(textBox_edge_Y_min.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].y_point_upper = Convert.ToDouble(textBox_edge_Y_max.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_count_judge = Convert.ToInt32(checkBox_edge_count_judge.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_count_detect = Convert.ToInt32(textBox_edge_pos_count.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_count_lower = Convert.ToInt32(textBox_edge_count_lower.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].edge_count_upper = Convert.ToInt32(textBox_edge_count_upper.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].dist_judge = Convert.ToInt32(checkBox_DistJudge.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].dist_offset = Convert.ToDouble(textBox_edge_dist_offset.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].dist_detect_min = Convert.ToDouble(textBox_edge_dist_min.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].dist_detect_max = Convert.ToDouble(textBox_edge_dist_max.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].dist_lower = Convert.ToDouble(textBox_dist_min.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].dist_upper = Convert.ToDouble(textBox_dist_max.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].fitline_judge = Convert.ToInt32(checkBox_fitline_judge.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].fitline_detect_min = Convert.ToDouble(textBox_fitline_min.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].fitline_detect_max = Convert.ToDouble(textBox_fitline_max.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].fitline_lower = Convert.ToDouble(textBox_fitline_lower.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].fitline_upper = Convert.ToDouble(textBox_fitline_upper.Text);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].out_edge_peak = Convert.ToInt16(checkBox_edge_out_peak.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].display_cross = Convert.ToInt16(checkBox_edge_display_cross.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].out_center_apply = Convert.ToInt16(checkBox_out_center_apply.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].out_deviation_center_apply = Convert.ToInt16(checkBox_deviation_center_apply.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].out_line_apply = Convert.ToInt16(checkBox_out_line_apply.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].data_out_memery = comboBox_memery_out.SelectedIndex;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].accurate_apply = Convert.ToInt16(checkBox_accurate_apply.Checked);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].accurate_stand = Convert.ToDouble(textBox_stand.Text);

                //将测量值赋值给内存变量
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].detect_point_x = Data_Operate.GetInstance.Clone(Edge_Measure.GetInstance.local_edge_parameter[camera].detect_point_x);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].detect_point_y = Data_Operate.GetInstance.Clone(Edge_Measure.GetInstance.local_edge_parameter[camera].detect_point_y);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].detect_line_x1 = Edge_Measure.GetInstance.local_edge_parameter[camera].detect_line_x1;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].detect_line_y1 = Edge_Measure.GetInstance.local_edge_parameter[camera].detect_line_y1;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].detect_line_x2 = Edge_Measure.GetInstance.local_edge_parameter[camera].detect_line_x2;
                Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].detect_line_y2 = Edge_Measure.GetInstance.local_edge_parameter[camera].detect_line_y2;

                Edge_Measure.GetInstance.save_edge_parameter(camera, regedit, comboBox_edge_winlist.Text);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_edge_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                Edge_Measure.GetInstance.NewWindow(ref comboBox_edge_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_edge_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_edge_winlist.Items.Count == 0) return;

                if (Edge_Measure.GetInstance.DeleteWindow(ref comboBox_edge_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_edge_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_edge_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_edge_winlist.SelectedIndex > 0) comboBox_edge_winlist.SelectedIndex = comboBox_edge_winlist.SelectedIndex - 1;

                updata_edge_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_edge_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_edge_winlist.SelectedIndex < comboBox_edge_winlist.Items.Count - 1) comboBox_edge_winlist.SelectedIndex = comboBox_edge_winlist.SelectedIndex + 1;

                updata_edge_measure_parameter(true);

                InitEdgeTab(comboBox_EdgeMode.SelectedIndex);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_edge_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                updata_edge_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_edge_mult_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_edge_mult_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_edge_offset_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_edge_offset_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_edge_mult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    EdgeMeasureParameter edge_measure_parameter = new EdgeMeasureParameter();

                    textBox_edge_mult.Text = ((double)trackBar_edge_mult.Value / 10).ToString("0.0");

                    edge_measure_parameter.CheckImageProcess = Convert.ToUInt16(checkBox_dege_imageprocess.Checked);
                    edge_measure_parameter.Mult = Convert.ToDouble(textBox_edge_mult.Text);
                    edge_measure_parameter.Add = Convert.ToDouble(textBox_edge_add.Text);

                    Edge_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, edge_measure_parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_edge_add_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    EdgeMeasureParameter edge_measure_parameter = new EdgeMeasureParameter();

                    textBox_edge_add.Text = trackBar_edge_add.Value.ToString();

                    edge_measure_parameter.CheckImageProcess = Convert.ToUInt16(checkBox_dege_imageprocess.Checked);
                    edge_measure_parameter.Mult = Convert.ToDouble(textBox_edge_mult.Text);
                    edge_measure_parameter.Add = Convert.ToDouble(textBox_edge_add.Text);

                    Edge_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, edge_measure_parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_edge_offset_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_edge_offset.Text = trackBar_edge_offset.Value.ToString();
                if (b_mouse_press) button_edge_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_edge_shift_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_edge_shift.Text = trackBar_edge_shift.Value.ToString();
                if (b_mouse_press) button_edge_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }

        }

        private void trackBar_edge_width_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_edge_width.Text = trackBar_edge_width.Value.ToString();
                if (b_mouse_press) button_edge_test_Click(this, null);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_EdgeMode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (comboBox_edge_winlist.Items.Count > 0) InitEdgeTab(comboBox_EdgeMode.SelectedIndex);
        }

        private void textBox_edge_offset_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_edge_offset.Value = Convert.ToInt16(textBox_edge_offset.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_edge_shift_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_edge_shift.Value = Convert.ToInt16(textBox_edge_shift.Text);
            }
            catch (Exception)
            {


            }
        }

        private void textBox_edge_width_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_edge_width.Value = Convert.ToInt16(textBox_edge_width.Text);
            }
            catch (Exception)
            {


            }
        }
        private void updata_edge_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_edge_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_edge_winlist.Text);

                Edge_Measure.GetInstance.read_edge_parameter(0, camera, regedit, WinNO);  //获取本地参数

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }


                Edge_Measure.GetInstance.read_roi(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true);
                Edge_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());
                Edge_Measure.GetInstance.read_roi_parameter(0, camera, regedit, WinNO, true);

                checkBox_dege_imageprocess.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].CheckImageProcess);
                textBox_edge_mult.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].Mult.ToString();
                textBox_edge_add.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].Add.ToString();

                comboBox_edge_coordinate.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].coordinate;
                comboBox_edge_io_select.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].io_select;
                textBox_edge_winname.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].win_describe;

                comboBox_EdgeMode.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_mode;
                textBox_sigma.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_sigma.ToString();
                textBox_edge_threshold.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_threshold.ToString();
                comboBox_transition.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_transition;
                comboBox_select.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_select;
                comboBox_edge_width_mode.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_width_mode;

                checkBox_XJudge.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].x_point_judge);
                checkBox_YJudge.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].y_point_judge);
                textBox_edge_X_min.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].x_point_lower.ToString();
                textBox_edge_X_max.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].x_point_upper.ToString();
                textBox_edge_Y_min.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].y_point_lower.ToString();
                textBox_edge_Y_max.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].y_point_upper.ToString();
                checkBox_edge_count_judge.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_judge);
                textBox_edge_pos_count.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_detect.ToString();
                textBox_edge_count_lower.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_lower.ToString();
                textBox_edge_count_upper.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].edge_count_upper.ToString();
                checkBox_DistJudge.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].dist_judge);
                textBox_edge_dist_offset.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].dist_offset.ToString();
                textBox_edge_dist_min.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].dist_detect_min.ToString();
                textBox_edge_dist_max.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].dist_detect_max.ToString();
                textBox_dist_min.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].dist_lower.ToString("0.000");
                textBox_dist_max.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].dist_upper.ToString("0.000");
                checkBox_fitline_judge.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_judge);
                textBox_fitline_min.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_detect_min.ToString();
                textBox_fitline_max.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_detect_max.ToString();
                textBox_fitline_lower.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_lower.ToString();
                textBox_fitline_upper.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].fitline_upper.ToString();
                checkBox_edge_out_peak.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].out_edge_peak);
                checkBox_edge_display_cross.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].display_cross);
                checkBox_out_center_apply.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].out_center_apply);
                checkBox_deviation_center_apply.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].out_deviation_center_apply);
                checkBox_out_line_apply.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].out_line_apply);
                comboBox_memery_out.SelectedIndex = Edge_Measure.GetInstance.local_edge_parameter[camera].data_out_memery;

                textBox_edge_offset.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Offset.ToString();
                textBox_edge_shift.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.Shift.ToString();
                textBox_edge_width.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].roi_parameter.ElementWidth.ToString();

                checkBox_accurate_apply.Checked = Convert.ToBoolean(Edge_Measure.GetInstance.local_edge_parameter[camera].accurate_apply);
                textBox_stand.Text = Edge_Measure.GetInstance.local_edge_parameter[camera].accurate_stand.ToString();

                InitEdgeTab(comboBox_EdgeMode.SelectedIndex);


                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

            }
            catch (System.Exception ex)
            {

            }
        }

        private void InitEdgeTab(int EdgeMode)
        {
            try
            {

                HObject RunROI;
                HOperatorSet.GenEmptyObj(out RunROI);

                int WinNO = 0;
                if (comboBox_edge_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_edge_winlist.Text);

                switch (EdgeMode)
                {
                    case 0:   //edgepos
                        {
                            groupBox_point.Enabled = true;
                            groupBox_edgecount.Enabled = true;
                            groupBox_distance.Enabled = false;
                            groupBox_fitline.Enabled = false;
                            groupBox_edge_roi.Enabled = false;

                            checkBox_DistJudge.Checked = false;
                            checkBox_fitline_judge.Checked = false;

                            break;
                        }
                    case 1://trandedgepos   需要重绘ROI
                        {

                            groupBox_point.Enabled = false;
                            groupBox_edgecount.Enabled = true;
                            groupBox_distance.Enabled = false;
                            groupBox_fitline.Enabled = true;
                            groupBox_edge_roi.Enabled = true;

                            checkBox_XJudge.Checked = false;
                            checkBox_YJudge.Checked = false;
                            checkBox_DistJudge.Checked = false;

                            /*HTuple element_count = (2 * edge_measure_roi_parameter[0].Rectangle2_Length1 - edge_measure_roi_parameter[0].Offset - 2 * edge_measure_roi_parameter[0].ElementWidth) / edge_measure_roi_parameter[0].Shift + 1;

                            for (int Index = 1; Index < element_count; Index++)
                            {
                                HTuple element_Row = edge_measure_roi_parameter[0].Rectangle2_Row + (edge_measure_roi_parameter[0].Rectangle2_Length1 - edge_measure_roi_parameter[0].Offset - edge_measure_roi_parameter[0].ElementWidth - edge_measure_roi_parameter[0].Shift * (Index - 1)) * Math.Sin(edge_measure_roi_parameter[0].Rectangle2_Phi);
                                HTuple element_Column = edge_measure_roi_parameter[0].Rectangle2_Column - (edge_measure_roi_parameter[0].Rectangle2_Length1 - edge_measure_roi_parameter[0].Offset - edge_measure_roi_parameter[0].ElementWidth - edge_measure_roi_parameter[0].Shift * (Index - 1)) * Math.Cos(edge_measure_roi_parameter[0].Rectangle2_Phi);

                                HOperatorSet.GenRectangle2(out RunROI, element_Row, element_Column, edge_measure_roi_parameter[0].Rectangle2_Phi + 4.71227, edge_measure_roi_parameter[0].Rectangle2_Length2, edge_measure_roi_parameter[0].ElementWidth);

                                HOperatorSet.SetColor(SettingWindow, "yellow");
                                HOperatorSet.DispObj(RunROI, SettingWindow);

                            }*/

                            break;
                        }
                    case 2://EdgeGapPitch
                        {

                            groupBox_point.Enabled = false;
                            groupBox_edgecount.Enabled = false;
                            groupBox_distance.Enabled = true;
                            groupBox_fitline.Enabled = false;
                            groupBox_edge_roi.Enabled = false;

                            checkBox_XJudge.Checked = false;
                            checkBox_YJudge.Checked = false;
                            checkBox_edge_count_judge.Checked = false;
                            checkBox_fitline_judge.Checked = false;

                            break;
                        }
                    case 3://EdgeCenterPitch
                        {
                            groupBox_point.Enabled = false;
                            groupBox_edgecount.Enabled = false;
                            groupBox_distance.Enabled = true;
                            groupBox_fitline.Enabled = false;
                            groupBox_edge_roi.Enabled = false;

                            checkBox_XJudge.Checked = false;
                            checkBox_YJudge.Checked = false;
                            checkBox_edge_count_judge.Checked = false;
                            checkBox_fitline_judge.Checked = false;

                            break;
                        }
                    case 4://EdgeCenterPitch
                        {

                            groupBox_point.Enabled = false;
                            groupBox_edgecount.Enabled = false;
                            groupBox_distance.Enabled = true;
                            groupBox_fitline.Enabled = false;
                            groupBox_edge_roi.Enabled = false;

                            checkBox_XJudge.Checked = false;
                            checkBox_YJudge.Checked = false;
                            checkBox_edge_count_judge.Checked = false;
                            checkBox_fitline_judge.Checked = false;

                            break;
                        }
                    case 5://EdgeWidth
                        {
                            groupBox_point.Enabled = false;
                            groupBox_edgecount.Enabled = false;
                            groupBox_distance.Enabled = true;
                            groupBox_fitline.Enabled = false;
                            groupBox_edge_roi.Enabled = false;

                            checkBox_XJudge.Checked = false;
                            checkBox_YJudge.Checked = false;
                            checkBox_edge_count_judge.Checked = false;
                            checkBox_fitline_judge.Checked = false;


                            break;
                        }
                    case 6: //TrandEdgeWidth
                        {

                            groupBox_point.Enabled = false;
                            groupBox_edgecount.Enabled = false;
                            groupBox_distance.Enabled = true;
                            groupBox_fitline.Enabled = false;
                            groupBox_edge_roi.Enabled = true;

                            checkBox_XJudge.Checked = false;
                            checkBox_YJudge.Checked = false;
                            checkBox_edge_count_judge.Checked = false;
                            checkBox_fitline_judge.Checked = false;

                            HTuple element_count = (2 * Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Length1 - Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Offset - 2 * Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].ElementWidth) / Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Shift + 1;

                            for (int Index = 1; Index < element_count; Index++)
                            {
                                HTuple element_Row = Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Row + (Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Length1 - Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Offset - Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].ElementWidth - Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Shift * (Index - 1)) * Math.Sin(Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Phi);
                                HTuple element_Column = Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Column - (Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Length1 - Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Offset - Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].ElementWidth - Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Shift * (Index - 1)) * Math.Cos(Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Phi);

                                HOperatorSet.GenRectangle2(out RunROI, element_Row, element_Column, Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Phi + 4.71227, Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].Rectangle2_Length2, Memery_Operate.GetInstance.edge_parameter[camera, regedit, WinNO].ElementWidth);

                                HOperatorSet.SetColor(SettingWindow, "yellow");
                                HOperatorSet.DispObj(RunROI, SettingWindow);

                            } //end for

                            break;
                        }
                    default: break;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}
