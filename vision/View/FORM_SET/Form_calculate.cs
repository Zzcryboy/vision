using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;
using vision.Data;
using vision.View;

namespace vision.FORM_SET
{
    public partial class Form_calculate : Form
    {
        Form_set ParentFrom = null;//主窗体
        Form_variable form_var = new Form_variable();

        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_calculate(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            for (int i = 1; i <= Memery_Operate.define_camera_no; i++)
            {
                comboBox_calculate_cam_v1.Items.Add("相机" + i.ToString());
                comboBox_calculate_cam_v2.Items.Add("相机" + i.ToString());
            }
            for (int i = 1; i <= Memery_Operate.define_regedit_no; i++)
            {
                comboBox_calculate_regedit_v1.Items.Add("图片" + i.ToString());
                comboBox_calculate_regedit_v2.Items.Add("图片" + i.ToString());
            }

            comboBox_variable_calculation_mode.Items.Add("角度");
            comboBox_variable_calculation_mode.Items.Add("距离");

            comboBox_calculate_io_select.Items.Add("无");
            comboBox_calculate_coordinate.Items.Add("无");
            comboBox_calculate_io_select.Items.Add("无");

            comboBox_calculate_operation.Items.Add("+");
            comboBox_calculate_operation.Items.Add("-");
            comboBox_calculate_operation.Items.Add("x");
            comboBox_calculate_operation.Items.Add("÷");
            comboBox_calculate_operation.Items.Add("|+|");
            comboBox_calculate_operation.Items.Add("|-|");

            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_calculate_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_calculate_io_select.Items.Add("输出端口" + i.ToString());
            for (int i = 0; i < 10; i++) comboBox_calculate_data_memery.Items.Add("内存组" + (i + 1).ToString());

            comboBox_calculate_mode.Items.Add("生成坐标点");
            comboBox_calculate_mode.Items.Add("生成直线");
            comboBox_calculate_mode.Items.Add("选择坐标点输出");
            comboBox_calculate_mode.Items.Add("计算中点");
            comboBox_calculate_mode.Items.Add("计算中线");
            comboBox_calculate_mode.Items.Add("点到点距离,与X轴夹角");
            comboBox_calculate_mode.Items.Add("点到直线距离");
            comboBox_calculate_mode.Items.Add("直线与直线距离");
            comboBox_calculate_mode.Items.Add("直线与直线交点");
            comboBox_calculate_mode.Items.Add("直线与直线夹角");
            comboBox_calculate_mode.Items.Add("直线与X轴夹角");
            comboBox_calculate_mode.Items.Add("直线与Y轴夹角");
            comboBox_calculate_mode.Items.Add("点到点X距离");
            comboBox_calculate_mode.Items.Add("点到点Y距离");
            comboBox_calculate_mode.Items.Add("两点生成直线");
            comboBox_calculate_mode.Items.Add("直线与圆交点");
            comboBox_calculate_mode.Items.Add("变量比较");
            comboBox_calculate_mode.SelectedIndex = 0;

            comboBox_calculate_angle_mode.Items.Add("360范围");
            comboBox_calculate_angle_mode.Items.Add("±180范围");

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;

            //设置窗体显示字体大小
            HOperatorSet.SetFont(SettingWindow, "Arial-" + SystemConfigure.GetInstance.SysConfigurePara.img_font_size);


        }

        private void Form_calculate_Load(object sender, EventArgs e)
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.calculate) return;

                updata_regedit_img();
                updata_calculate_measure_parameter(false);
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.calculate) return;

                //加载窗口列表
                Calculate_Measure.GetInstance.Load_Window(ref comboBox_calculate_winlist, camera, regedit);

                //读取模板匹配参数
                updata_calculate_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void button_calculate_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                Calculate_Measure.GetInstance.NewWindow(ref comboBox_calculate_winlist, camera, regedit);



            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_calculate_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_calculate_winlist.SelectedIndex > 0) comboBox_calculate_winlist.SelectedIndex = comboBox_calculate_winlist.SelectedIndex - 1;

                updata_calculate_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_calculate_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_calculate_winlist.SelectedIndex < comboBox_calculate_winlist.Items.Count - 1) comboBox_calculate_winlist.SelectedIndex = comboBox_calculate_winlist.SelectedIndex + 1;

                updata_calculate_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_calculate_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_calculate_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_calculate_winlist.Text);

                Calculate_Measure.GetInstance.local_calculate_parameter[camera].io_select = comboBox_calculate_io_select.SelectedIndex;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode = comboBox_calculate_mode.SelectedIndex;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_operation = comboBox_calculate_operation.SelectedIndex;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_calculate_mode = comboBox_calculate_mode.Text;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_calculate_mode = comboBox_calculate_angle_mode.SelectedIndex;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_point_x = Convert.ToInt16(checkBox_calculate_x_judge.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_point_y = Convert.ToInt16(checkBox_calculate_y_judge.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_dist = Convert.ToInt16(checkBox_calculate_dist_judge.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_angle = Convert.ToInt16(checkBox_calculate_angle_judge.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_x_offset = Convert.ToDouble(textBox_calculate_x_offset.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_x_lower = Convert.ToDouble(textBox_calculate_x_lower.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_x_upper = Convert.ToDouble(textBox_calculate_x_upper.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_y_offset = Convert.ToDouble(textBox_calculate_y_offset.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_y_lower = Convert.ToDouble(textBox_calculate_y_lower.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_y_upper = Convert.ToDouble(textBox_calculate_y_upper.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].dist_offset = Convert.ToDouble(textBox_calculate_dist_offset.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].dist_lower = Convert.ToDouble(textBox_calculate_dist_lower.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].dist_upper = Convert.ToDouble(textBox_calculate_dist_upper.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_offset = Convert.ToDouble(textBox_calculate_angle_offset.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_lower = Convert.ToDouble(textBox_calculate_angle_lower.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_upper = Convert.ToDouble(textBox_calculate_angle_upper.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_point_xy_apply = Convert.ToInt16(checkBox_calculate_out_xy_apply.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_point_a_apply = Convert.ToInt16(checkBox_calculate_out_a_apply.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_point_deviation_apply = Convert.ToInt16(checkBox_calculate_out_deviation_apply.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_angle_deviation_apply = Convert.ToInt16(checkBox_calculate_angle_deviation_apply.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_dist_apply = Convert.ToInt16(checkBox_dist_apply.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_dist_deviation_apply = Convert.ToInt16(checkBox_dist_deviation_apply.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].cam_select1 = Convert.ToInt16(comboBox_calculate_cam_v1.SelectedIndex);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].cam_select2 = Convert.ToInt16(comboBox_calculate_cam_v2.SelectedIndex);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].accurate_apply = Convert.ToInt16(checkBox_accurate_apply.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].accurate_stand = Convert.ToDouble(textBox_stand.Text);

                if (checkBox_constant_v1.Checked) Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node1 = "计算";
                if (checkBox_constant_v2.Checked) Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node2 = "计算";
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_constant_v1 = Convert.ToInt16(checkBox_constant_v1.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_constant_v2 = Convert.ToInt16(checkBox_constant_v2.Checked);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].constant_v1 = Convert.ToDouble(textBox_constant_v1.Text);
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].constant_v2 = Convert.ToDouble(textBox_constant_v2.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[ParentFrom.comboBox_color_memery.SelectedIndex], SettingWindow);

                if (Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode == 0 || Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode == 1)
                {
                    if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                    {
                        UIMessageBox.ShowError("请先创建检测区域!");
                        return;
                    }

                    Calculate_Measure.GetInstance.save_roi(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
                    Calculate_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO);

                    HTuple roi_data = ROI_Control.GetInstance.get_roi_data();
                    ROI_Control.GetInstance.style = ROI_Control.GetInstance.get_roi_shape(0);

                    if (ROI_Control.GetInstance.style == 6) //point
                    {
                        if (Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode == 0)
                        {
                            CameraOperate.GetInstance.PointRow = roi_data.TupleSelect(0);
                            CameraOperate.GetInstance.PointColumn = roi_data.TupleSelect(1);

                            textBox_calculate_edit_point_x.Text = CameraOperate.GetInstance.PointRow.ToDArr()[0].ToString("0.000");
                            textBox_calculate_edit_point_y.Text = CameraOperate.GetInstance.PointColumn.ToDArr()[0].ToString("0.000");

                            CameraOperate.GetInstance.line_column1 = 0;
                            CameraOperate.GetInstance.line_row1 = 0;
                            CameraOperate.GetInstance.line_column2 = 0;
                            CameraOperate.GetInstance.line_row2 = 0;

                        }

                    }
                    else if (ROI_Control.GetInstance.style == 5)  //line
                    {
                        if (Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode == 1)
                        {
                            CameraOperate.GetInstance.line_row1 = roi_data.TupleSelect(0);
                            CameraOperate.GetInstance.line_column1 = roi_data.TupleSelect(1);
                            CameraOperate.GetInstance.line_row2 = roi_data.TupleSelect(2);
                            CameraOperate.GetInstance.line_column2 = roi_data.TupleSelect(3);

                            CameraOperate.GetInstance.PointRow = 0; CameraOperate.GetInstance.PointColumn = 0;

                            textBox_calculate_edit_line_x1.Text = CameraOperate.GetInstance.line_column1.ToDArr()[0].ToString("0.000");
                            textBox_calculate_edit_line_y1.Text = CameraOperate.GetInstance.line_row1.ToDArr()[0].ToString("0.000");
                            textBox_calculate_edit_line_x2.Text = CameraOperate.GetInstance.line_column2.ToDArr()[0].ToString("0.000");
                            textBox_calculate_edit_line_y2.Text = CameraOperate.GetInstance.line_row2.ToDArr()[0].ToString("0.000");
                        }
                           
                    }

                    //ROI坐标赋值
                    textBox_calculate_edit_point_x.Text = CameraOperate.GetInstance.PointColumn.ToDArr()[0].ToString("0.000");
                    textBox_calculate_edit_point_y.Text = CameraOperate.GetInstance.PointRow.ToDArr()[0].ToString("0.000");
                    textBox_calculate_edit_line_x1.Text = CameraOperate.GetInstance.line_column1.ToDArr()[0].ToString("0.000");
                    textBox_calculate_edit_line_y1.Text = CameraOperate.GetInstance.line_row1.ToDArr()[0].ToString("0.000");
                    textBox_calculate_edit_line_x2.Text = CameraOperate.GetInstance.line_column2.ToDArr()[0].ToString("0.000");
                    textBox_calculate_edit_line_y2.Text = CameraOperate.GetInstance.line_row2.ToDArr()[0].ToString("0.000");

                    Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_x = Convert.ToDouble(textBox_calculate_edit_point_x.Text);
                    Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_y = Convert.ToDouble(textBox_calculate_edit_point_y.Text);
                    Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x1 = Convert.ToDouble(textBox_calculate_edit_line_x1.Text);
                    Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y1 = Convert.ToDouble(textBox_calculate_edit_line_y1.Text);
                    Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x2 = Convert.ToDouble(textBox_calculate_edit_line_x2.Text);
                    Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y2 = Convert.ToDouble(textBox_calculate_edit_line_y2.Text);

                }
                else
                {
                    textBox_calculate_edit_point_x.Text = textBox_calculate_edit_point_y.Text = "0";
                    textBox_calculate_edit_line_x1.Text = textBox_calculate_edit_line_y1.Text = textBox_calculate_edit_line_x2.Text = textBox_calculate_edit_line_y2.Text = "0";
                }

                Calculate_Measure.GetInstance.CalculateDeetctMeasure(SettingWindow, null, ref Calculate_Measure.GetInstance.local_calculate_parameter[camera], null, false, false, 0, camera, regedit, WinNO);

                label_x_calculate_detect.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_point_x.ToString("0.000");
                label_y_calculate_detect.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_point_y.ToString("0.000");
                label_calculate_angle.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_angle.ToString("0.000");
                label_dist_calculate_detect.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_dist.ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_calculate_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_calculate_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_calculate_winlist.Text);

                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].roi_point_x = Convert.ToDouble(textBox_calculate_edit_point_x.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].roi_point_y = Convert.ToDouble(textBox_calculate_edit_point_y.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].roi_line_x1 = Convert.ToDouble(textBox_calculate_edit_line_x1.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].roi_line_y1 = Convert.ToDouble(textBox_calculate_edit_line_y1.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].roi_line_x2 = Convert.ToDouble(textBox_calculate_edit_line_x2.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].roi_line_y2 = Convert.ToDouble(textBox_calculate_edit_line_y2.Text);

                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].io_select = comboBox_calculate_io_select.SelectedIndex;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].calculate_mode = comboBox_calculate_mode.SelectedIndex;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].calculate_operation = comboBox_calculate_operation.SelectedIndex;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].s_calculate_mode = comboBox_calculate_mode.Text;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].coordinate = comboBox_calculate_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].win_describe = textBox_calculate_winame.Text;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].angle_calculate_mode = comboBox_calculate_angle_mode.SelectedIndex;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].variable_calculation_mode = comboBox_variable_calculation_mode.SelectedIndex;

                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].check_point_x = Convert.ToInt16(checkBox_calculate_x_judge.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].check_point_y = Convert.ToInt16(checkBox_calculate_y_judge.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].check_dist = Convert.ToInt16(checkBox_calculate_dist_judge.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].check_angle = Convert.ToInt16(checkBox_calculate_angle_judge.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].point_x_offset = Convert.ToDouble(textBox_calculate_x_offset.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].point_x_lower = Convert.ToDouble(textBox_calculate_x_lower.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].point_x_upper = Convert.ToDouble(textBox_calculate_x_upper.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].point_y_offset = Convert.ToDouble(textBox_calculate_y_offset.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].point_y_lower = Convert.ToDouble(textBox_calculate_y_lower.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].point_y_upper = Convert.ToDouble(textBox_calculate_y_upper.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].dist_offset = Convert.ToDouble(textBox_calculate_dist_offset.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].dist_lower = Convert.ToDouble(textBox_calculate_dist_lower.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].dist_upper = Convert.ToDouble(textBox_calculate_dist_upper.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].angle_offset = Convert.ToDouble(textBox_calculate_angle_offset.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].angle_lower = Convert.ToDouble(textBox_calculate_angle_lower.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].angle_upper = Convert.ToDouble(textBox_calculate_angle_upper.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_out_point_xy_apply = Convert.ToInt16(checkBox_calculate_out_xy_apply.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_out_point_a_apply = Convert.ToInt16(checkBox_calculate_out_a_apply.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_out_point_deviation_apply = Convert.ToInt16(checkBox_calculate_out_deviation_apply.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_out_angle_deviation_apply = Convert.ToInt16(checkBox_calculate_angle_deviation_apply.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_out_dist_apply = Convert.ToInt16(checkBox_dist_apply.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_out_dist_deviation_apply = Convert.ToInt16(checkBox_dist_deviation_apply.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_out_memery = comboBox_calculate_data_memery.SelectedIndex;

                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].cam_select1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].cam_select1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].regedit_select1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].regedit_select1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].s_calculate_mode = Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_calculate_mode;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].parent_node1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_mode1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_mode1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].node_win_no1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_win_no1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].node_serial_number1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_serial_number1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].s_ocr_data1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_ocr_data1;

                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].cam_select2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].cam_select2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].regedit_select2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].regedit_select2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].parent_node2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].data_mode2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_mode2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].node_win_no2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_win_no2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].node_serial_number2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_serial_number2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].s_ocr_data2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_ocr_data2;

                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_apply = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_apply;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_type = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_type;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].detect_point_x = Convert.ToDouble(Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_point_x.ToString("0.000"));
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].detect_point_y = Convert.ToDouble(Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_point_y.ToString("0.000"));
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].detect_angle = Convert.ToDouble(Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_angle.ToString("0.000"));
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].detect_dist = Convert.ToDouble(Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_dist.ToString("0.000"));
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_point_x = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_point_x;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_point_y = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_point_y;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_line_x1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_line_x1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_line_y1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_line_y1;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_line_x2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_line_x2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_line_y2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_line_y2;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_angle = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_angle;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_dist = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_dist;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].out_data = Calculate_Measure.GetInstance.local_calculate_parameter[camera].out_data;
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].accurate_apply = Convert.ToInt16(checkBox_accurate_apply.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].accurate_stand = Convert.ToDouble(textBox_stand.Text);

                if (checkBox_constant_v1.Checked) Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].parent_node1 = "计算";
                if (checkBox_constant_v2.Checked) Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].parent_node2 = "计算";
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].check_constant_v1 = Convert.ToInt16(checkBox_constant_v1.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].check_constant_v2 = Convert.ToInt16(checkBox_constant_v2.Checked);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].constant_v1 = Convert.ToDouble(textBox_constant_v1.Text);
                Memery_Operate.GetInstance.calculate_parameter[camera, regedit, WinNO].constant_v2 = Convert.ToDouble(textBox_constant_v2.Text);


                Calculate_Measure.GetInstance.SavePara(camera, regedit, WinNO);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_calculate_modufy_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_calculate_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_calculate_winlist.Text);

                CameraOperate.GetInstance.PointRow = Convert.ToDouble(textBox_calculate_edit_point_y.Text);
                CameraOperate.GetInstance.PointColumn = Convert.ToDouble(textBox_calculate_edit_point_x.Text);

                CameraOperate.GetInstance.line_row1 = Convert.ToDouble(textBox_calculate_edit_line_y1.Text);
                CameraOperate.GetInstance.line_column1 = Convert.ToDouble(textBox_calculate_edit_line_x1.Text);
                CameraOperate.GetInstance.line_row2 = Convert.ToDouble(textBox_calculate_edit_line_y2.Text);
                CameraOperate.GetInstance.line_column2 = Convert.ToDouble(textBox_calculate_edit_line_x2.Text);

                Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode = comboBox_calculate_mode.SelectedIndex;

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], SettingWindow);

                Calculate_Measure.GetInstance.modify_roi(Calculate_Measure.GetInstance.local_calculate_parameter[camera], SettingWindow, camera, regedit, WinNO);

            }
            catch (Exception)
            {

            }
        }

        private void comboBox_calculate_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_calculate_measure_parameter(true);
        }


        private void ux_event_view_display(object sender, EventArgs e)
        {
            try
            {
                //显示工具坐标信息
                Calculate_Measure.GetInstance.display_tool_information(common_memory.GetInstance.template_img[img_memery], SettingWindow, form_var.out_Data.parent_node, form_var.out_Data.p_serial_number, camera, regedit, form_var.out_Data.win_no);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_variable1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_calculate_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                form_var.cam_select = comboBox_calculate_cam_v1.SelectedIndex;
                form_var.regedit_select = comboBox_calculate_regedit_v1.SelectedIndex;

                form_var.view_display += new EventHandler(ux_event_view_display);    //事件处理函数
                form_var.ShowDialog();

                if (form_var.cancale_mode)
                {
                    MessageBox.Show("请注意变量类型(POINT或者LINE)");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_calculate_winlist.Text);

                string mode = "";
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node1 = form_var.out_Data.parent_node;    //模式
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_mode1 = form_var.out_Data.data_mode;        //0:POINT  1:LINE   2:TOTAL
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_win_no1 = form_var.out_Data.win_no;         //窗口号
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_serial_number1 = form_var.out_Data.p_serial_number;  //选择是同一个窗口中的第N个点坐标
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_ocr_data1 = form_var.out_Data.parent_out_data;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_calculate_mode = comboBox_calculate_mode.Text;

                if (Calculate_Measure.GetInstance.get_calculate_match_infom(Calculate_Measure.GetInstance.local_calculate_parameter[camera], 0))  //开始匹配，点，或者直线是否吻合
                {
                    if (Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_mode1 == 0) mode = "POINT";
                    else mode = "LINE";

                    label_variable1.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node1 + ".窗口" + Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_win_no1.ToString() + "." + mode;

                    button_variable1.BackColor = Color.FromArgb(0, 255, 0);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_variable2_Click(object sender, EventArgs e)
        {
            try
            {

                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_calculate_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                form_var.cam_select = comboBox_calculate_cam_v2.SelectedIndex;
                form_var.regedit_select = comboBox_calculate_regedit_v2.SelectedIndex;
                form_var.view_display += new EventHandler(ux_event_view_display);    //事件处理函数
                form_var.ShowDialog();

                if (form_var.cancale_mode)
                {
                    MessageBox.Show("请注意变量类型(POINT或者LINE)");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_calculate_winlist.Text);

                string mode = "";

                Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node2 = form_var.out_Data.parent_node;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_mode2 = form_var.out_Data.data_mode;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_win_no2 = form_var.out_Data.win_no;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_serial_number2 = form_var.out_Data.p_serial_number;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_ocr_data2 = form_var.out_Data.parent_out_data;
                Calculate_Measure.GetInstance.local_calculate_parameter[camera].s_calculate_mode = comboBox_calculate_mode.Text;

                if (Calculate_Measure.GetInstance.get_calculate_match_infom(Calculate_Measure.GetInstance.local_calculate_parameter[camera], 1))
                {
                    if (Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_mode2 == 0) mode = "POINT";
                    else mode = "LINE";

                    label_variable2.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].parent_node2 + ".窗口" + Calculate_Measure.GetInstance.local_calculate_parameter[camera].node_win_no2.ToString() + "." + mode;

                    button_variable2.BackColor = Color.FromArgb(0, 255, 0);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_calculate_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_calculate_winlist.Items.Count == 0) return;

                if (Calculate_Measure.GetInstance.DeleteWindow(ref comboBox_calculate_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_calculate_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_calculate_mode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                switch (comboBox_calculate_mode.Text)
                {
                    case "生成坐标点":
                        {
                            button_variable1.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable2.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable1.Enabled = false;
                            button_variable2.Enabled = false;
                            break;
                        }
                    case "选择坐标点输出":
                    case "直线与X轴夹角":
                    case "直线与Y轴夹角":
                        {
                            label_variable2.Text = "--";
                            button_variable2.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable1.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable1.Enabled = true;
                            button_variable2.Enabled = false;

                            break;
                        }
                    default:
                        {
                            button_variable1.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable2.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable1.Enabled = true;
                            button_variable2.Enabled = true;
                            break;
                        }
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_calculate_mode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox_constant_v1_TextChanged(object sender, EventArgs e)
        {

        }

        private void updata_calculate_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_calculate_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_calculate_winlist.Text);

                Calculate_Measure.GetInstance.current_win = WinNO;
                Calculate_Measure.GetInstance.ReadPara(0, camera, regedit, WinNO);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }

                if (Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode == 0 || Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode == 1)
                {
                    Calculate_Measure.GetInstance.read_roi(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true);
                    Calculate_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());
                }

                comboBox_variable_calculation_mode.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].variable_calculation_mode;
                comboBox_calculate_coordinate.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].coordinate;
                comboBox_calculate_io_select.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].io_select;
                textBox_calculate_winame.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].win_describe;
                comboBox_calculate_mode.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_mode;
                comboBox_calculate_operation.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].calculate_operation;
                checkBox_calculate_x_judge.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_point_x);
                checkBox_calculate_y_judge.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_point_y);
                checkBox_calculate_dist_judge.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_dist);
                checkBox_calculate_angle_judge.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_angle);
                comboBox_calculate_angle_mode.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_calculate_mode;

                textBox_calculate_x_offset.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_x_offset.ToString();
                textBox_calculate_x_lower.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_x_lower.ToString();
                textBox_calculate_x_upper.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_x_upper.ToString();
                textBox_calculate_y_offset.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_y_offset.ToString();
                textBox_calculate_y_lower.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_y_lower.ToString();
                textBox_calculate_y_upper.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].point_y_upper.ToString();
                textBox_calculate_dist_offset.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].dist_offset.ToString();
                textBox_calculate_dist_lower.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].dist_lower.ToString();
                textBox_calculate_dist_upper.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].dist_upper.ToString();
                textBox_calculate_angle_offset.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_offset.ToString();
                textBox_calculate_angle_lower.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_lower.ToString();
                textBox_calculate_angle_upper.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].angle_upper.ToString();

                checkBox_calculate_out_xy_apply.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_point_xy_apply);
                checkBox_calculate_out_a_apply.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_point_a_apply);
                checkBox_calculate_out_deviation_apply.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_point_deviation_apply);
                checkBox_calculate_angle_deviation_apply.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_angle_deviation_apply);
                checkBox_dist_apply.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_dist_apply);
                checkBox_dist_deviation_apply.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_dist_deviation_apply);
                comboBox_calculate_data_memery.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].data_out_memery;

                textBox_calculate_edit_point_x.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_x.ToString("0.000");
                textBox_calculate_edit_point_y.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_y.ToString("0.000");
                textBox_calculate_edit_line_x1.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x1.ToString("0.000");
                textBox_calculate_edit_line_y1.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y1.ToString("0.000");
                textBox_calculate_edit_line_x2.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x2.ToString("0.000");
                textBox_calculate_edit_line_y2.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y2.ToString("0.000");

                label_x_calculate_detect.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_point_x.ToString();
                label_y_calculate_detect.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_point_y.ToString();
                label_calculate_angle.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_angle.ToString();
                label_dist_calculate_detect.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].detect_dist.ToString();

                comboBox_calculate_cam_v1.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].cam_select1;
                comboBox_calculate_cam_v2.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].cam_select2;
                comboBox_calculate_regedit_v1.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].regedit_select1;
                comboBox_calculate_regedit_v2.SelectedIndex = Calculate_Measure.GetInstance.local_calculate_parameter[camera].regedit_select2;

                checkBox_constant_v1.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_constant_v1);
                checkBox_constant_v2.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].check_constant_v2);
                textBox_constant_v1.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].constant_v1.ToString();
                textBox_constant_v2.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].constant_v2.ToString();

                create_variable_string(Calculate_Measure.GetInstance.local_calculate_parameter[camera]);

                textBox_calculate_edit_point_x.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_x.ToString();
                textBox_calculate_edit_point_y.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_y.ToString();
                textBox_calculate_edit_line_x1.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x1.ToString();
                textBox_calculate_edit_line_y1.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y1.ToString();
                textBox_calculate_edit_line_x2.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x2.ToString();
                textBox_calculate_edit_line_y2.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y2.ToString();

                checkBox_accurate_apply.Checked = Convert.ToBoolean(Calculate_Measure.GetInstance.local_calculate_parameter[camera].accurate_apply);
                textBox_stand.Text = Calculate_Measure.GetInstance.local_calculate_parameter[camera].accurate_stand.ToString();

                CameraOperate.GetInstance.PointColumn = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_x;
                CameraOperate.GetInstance.PointRow = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.point_y;
                CameraOperate.GetInstance.line_row1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y1;
                CameraOperate.GetInstance.line_column1 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x1;
                CameraOperate.GetInstance.line_row2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_y2;
                CameraOperate.GetInstance.line_column2 = Calculate_Measure.GetInstance.local_calculate_parameter[camera].roi_data.line_x2;


            }
            catch (System.Exception ex)
            {

            }
        }

        private void create_variable_string(CalaulateMeasureParameter parameter)
        {
            try
            {
                bool b_judge_node1, b_judge_node2;
                string mode = "";

                b_judge_node1 = b_judge_node2 = true;

                label_variable1.Text = "--";
                label_variable2.Text = "--";
                button_variable1.BackColor = Color.FromArgb(255, 0, 0);
                button_variable2.BackColor = Color.FromArgb(255, 0, 0);

                switch (parameter.s_calculate_mode)
                {
                    case "生成坐标点":
                    case "生成直线":
                        {
                            label_variable1.Text = "--";
                            label_variable2.Text = "--";
                            button_variable1.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable2.BackColor = Color.FromArgb(0, 255, 0);

                            button_variable1.Enabled = false;
                            button_variable2.Enabled = false;

                            b_judge_node1 = b_judge_node2 = false;

                            break;
                        }
                    case "选择坐标点输出":
                    case "直线与X轴夹角":
                    case "直线与Y轴夹角":
                        {
                            label_variable2.Text = "--";
                            button_variable2.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable2.Enabled = false;

                            b_judge_node1 = true;
                            b_judge_node2 = false;
                            break;
                        }
                    default:
                        {
                            button_variable1.BackColor = Color.FromArgb(0, 255, 0);
                            button_variable2.BackColor = Color.FromArgb(0, 255, 0);

                            button_variable1.Enabled = true;
                            button_variable2.Enabled = true;

                            b_judge_node1 = b_judge_node2 = true;

                            break;
                        }
                }

                if (b_judge_node1 && parameter.parent_node1 != "")
                {
                    if (parameter.data_mode1 == 0) mode = "POINT";
                    else mode = "LINE";

                    label_variable1.Text = parameter.parent_node1 + ".窗口" + parameter.node_win_no1.ToString() + "." + mode;

                    button_variable1.BackColor = Color.FromArgb(0, 255, 0);
                }
                if (b_judge_node2 && parameter.parent_node2 != "")
                {
                    if (parameter.data_mode2 == 0) mode = "POINT";
                    else mode = "LINE";

                    label_variable2.Text = parameter.parent_node2 + ".窗口" + parameter.node_win_no2.ToString() + "." + mode;

                    button_variable2.BackColor = Color.FromArgb(0, 255, 0);
                }
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
