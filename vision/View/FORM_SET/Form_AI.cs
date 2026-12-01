using HalconDotNet;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ViewWindow.Model;
using vision.Data;

namespace vision.View.FORM_SET
{
    public partial class Form_AI : Form
    {
        Form_set ParentFrom = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        HTuple SettingWindow = null;

        List<string> label_list = new List<string>();

        public Form_AI(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            SettingWindow = common_memory.GetInstance.SettingWindow;
            comboBox_io_select.Items.Add("无");
            comboBox_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_coordinate.Items.Add("坐标系" + (i - 1).ToString());


        }
        private void load_ai_ng()
        {
            try
            {
                //获取AI不良标签分类
                label_list = AI_Measure.GetInstance.get_ai_label(camera, regedit);
                comboBox_ng_type.Items.Clear();
                if (label_list.Count > 0)
                {
                    for (int i = 0; i < label_list.Count; i++)
                    {
                        if (label_list[i] != "OK" && label_list[i] != "ok")
                            comboBox_ng_type.Items.Add(label_list[i]);
                    }
                    comboBox_ng_type.SelectedIndex = 0;
                }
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.AI) return;

                //加载窗口列表
                AI_Measure.GetInstance.Load_Window(ref comboBox_winlist, camera, regedit);

                //读取模板匹配参数

                updata_ai_measure_parameter(true);
                updata_ai_measure_parameter_ng_type(false, false);
            }
            catch (Exception)
            {


            }
        }
        private void updata_img_memery(int tool_code)
        {
            try
            {    //获取变量数据
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.AI) return;

                updata_regedit_img();

                updata_ai_measure_parameter(false);
                updata_ai_measure_parameter_ng_type(false, false);
            }
            catch (Exception)
            {

            }
        }

        private void updata_regedit_img()
        {
            CameraOperate.GetInstance.display_template_img(common_memory.GetInstance.SettingWindow, camera, regedit, img_memery, common_memory.GetInstance.HWindow_port);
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

                if (comboBox_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                if (comboBox_ng_type.Text == "")
                {
                    MessageBox.Show("请先定义NG类型");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_winlist.Text);
                int ng_win_no = comboBox_ng_type.SelectedIndex;

                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].ai_apply = Convert.ToInt16(checkBox_ai_apply.Checked);
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].save_ai_img = Convert.ToInt16(checkBox_save_ai_img.Checked);
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].coordinate = comboBox_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].io_select = comboBox_io_select.SelectedIndex;

                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].ROI_apply = Convert.ToInt32(checkBox_roi_apply.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_area_apply = Convert.ToInt32(checkBox_Select_Area.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_area_max = Convert.ToDouble(textBox_select_area_max.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_area_min = Convert.ToDouble(textBox_select_area_min.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_width_apply = Convert.ToInt32(checkBox_area_width_select.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_width_min = Convert.ToDouble(textBox_select_width_min.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_width_max = Convert.ToDouble(textBox_select_width_max.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_height_apply = Convert.ToInt32(checkBox_area_height_select.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_height_min = Convert.ToDouble(textBox_select_height_min.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_height_max = Convert.ToDouble(textBox_select_height_max.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].open_area_apply = Convert.ToInt32(checkBox_areaopen.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].open_area_width = Convert.ToDouble(textBox_area_open_width.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].open_area_height = Convert.ToDouble(textBox_area_open_height.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].close_area_apply = Convert.ToInt32(checkBox_areaclose.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].close_area_width = Convert.ToDouble(textBox_area_close_width.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].close_area_height = Convert.ToDouble(textBox_area_close_height.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].area_judge_apply = Convert.ToInt32(checkBox_area_apply.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].area_detect_upper = Convert.ToDouble(textBox_areaupper.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].area_detect_lower = Convert.ToDouble(textBox_arealower.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].count_judge_apply = Convert.ToInt32(checkBox_count_apply.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].count_detect_upper = Convert.ToInt32(textBox_count_upper.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].count_detect_lower = Convert.ToInt32(textBox_count_lower.Text);

                AI_Measure.GetInstance.save_parameter(camera, regedit, WinNO);
                AI_Measure.GetInstance.save_parameter_ng_type(camera, regedit, WinNO, ng_win_no);

            }
            catch (Exception)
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
            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_winlist.Text);

            AI_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
            AI_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO);

            HTuple roi_data = ROI_Control.GetInstance.get_roi_data();
            ROI_Control.GetInstance.style = ROI_Control.GetInstance.get_roi_shape(0);

            if (ROI_Control.GetInstance.style == 0) //rect1
            {
                //获取图像大小
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].base_width = Convert.ToInt32((roi_data.TupleSelect(3) - roi_data.TupleSelect(1)).ToDArr()[0]);
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].base_height = Convert.ToInt32((roi_data.TupleSelect(2) - roi_data.TupleSelect(0)).ToDArr()[0]);
            }
            else
            {
                HTuple row1, column1, row2, column2;
                HOperatorSet.SmallestRectangle1(CameraOperate.GetInstance._draw_roi_object, out row1, out column1, out row2, out column2);
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].base_width = column2 - column1;
                Memery_Operate.GetInstance.ai_parameter[camera, regedit, WinNO].base_height = row2 - row1;

            }

        }
        private void button_train_Click(object sender, EventArgs e)
        {
            Form_ai_train form = new Form_ai_train();
            form.ShowDialog();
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

                if (comboBox_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }


                int WinNO = Convert.ToInt16(comboBox_winlist.Text);

                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].ROI_apply = Convert.ToInt32(checkBox_roi_apply.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_area_apply = Convert.ToInt32(checkBox_Select_Area.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_area_max = Convert.ToDouble(textBox_select_area_max.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_area_min = Convert.ToDouble(textBox_select_area_min.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_width_apply = Convert.ToInt32(checkBox_area_width_select.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_width_min = Convert.ToDouble(textBox_select_width_min.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_width_max = Convert.ToDouble(textBox_select_width_max.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_height_apply = Convert.ToInt32(checkBox_area_height_select.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_height_min = Convert.ToDouble(textBox_select_height_min.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_height_max = Convert.ToDouble(textBox_select_height_max.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].open_area_apply = Convert.ToInt32(checkBox_areaopen.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].open_area_width = Convert.ToDouble(textBox_area_open_width.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].open_area_height = Convert.ToDouble(textBox_area_open_height.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].close_area_apply = Convert.ToInt32(checkBox_areaclose.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].close_area_width = Convert.ToDouble(textBox_area_close_width.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].close_area_height = Convert.ToDouble(textBox_area_close_height.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].area_judge_apply = Convert.ToInt32(checkBox_area_apply.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].area_detect_upper = Convert.ToDouble(textBox_areaupper.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].area_detect_lower = Convert.ToDouble(textBox_arealower.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].count_judge_apply = Convert.ToInt32(checkBox_count_apply.Checked);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].count_detect_upper = Convert.ToInt32(textBox_count_upper.Text);
                AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].count_detect_lower = Convert.ToInt32(textBox_count_lower.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);

                AI_Measure.GetInstance.excute_ai(common_memory.GetInstance.template_img, SettingWindow, SettingWindow, null, camera, regedit, WinNO, false);
            }
            catch (Exception)
            {

            }
        }

        private void comboBox_ng_type_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                updata_ai_measure_parameter_ng_type(true, true);
            }
            catch (Exception)
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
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
                if (comboBox_ng_type.Text == "")
                {
                    MessageBox.Show("请先定义NG类型");
                    return;
                }
                int WinNO = Convert.ToInt16(comboBox_winlist.Text);
                int ng_win_no = comboBox_ng_type.SelectedIndex;

                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].ROI_apply = Convert.ToInt32(checkBox_roi_apply.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_area_apply = Convert.ToInt32(checkBox_Select_Area.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_area_max = Convert.ToDouble(textBox_select_area_max.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_area_min = Convert.ToDouble(textBox_select_area_min.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_width_apply = Convert.ToInt32(checkBox_area_width_select.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_width_min = Convert.ToDouble(textBox_select_width_min.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_width_max = Convert.ToDouble(textBox_select_width_max.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_height_apply = Convert.ToInt32(checkBox_area_height_select.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_height_min = Convert.ToDouble(textBox_select_height_min.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].select_height_max = Convert.ToDouble(textBox_select_height_max.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].open_area_apply = Convert.ToInt32(checkBox_areaopen.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].open_area_width = Convert.ToDouble(textBox_area_open_width.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].open_area_height = Convert.ToDouble(textBox_area_open_height.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].close_area_apply = Convert.ToInt32(checkBox_areaclose.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].close_area_width = Convert.ToDouble(textBox_area_close_width.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].close_area_height = Convert.ToDouble(textBox_area_close_height.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].area_judge_apply = Convert.ToInt32(checkBox_area_apply.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].area_detect_upper = Convert.ToDouble(textBox_areaupper.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].area_detect_lower = Convert.ToDouble(textBox_arealower.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].count_judge_apply = Convert.ToInt32(checkBox_count_apply.Checked);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].count_detect_upper = Convert.ToInt32(textBox_count_upper.Text);
                Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit, WinNO, ng_win_no].count_detect_lower = Convert.ToInt32(textBox_count_lower.Text);

                AI_Measure.GetInstance.save_parameter_ng_type(camera, regedit, WinNO, ng_win_no);

                if (checkBox_roi_apply.Checked)
                {
                    if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                    {
                        UIMessageBox.ShowError("请先创建检测区域!");
                        return;
                    }

                    AI_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
                    AI_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO);
                }

            }
            catch (Exception)
            {


            }
        }

        private void button3_Click(object sender, EventArgs e)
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
            if (comboBox_ng_type.Text == "")
            {
                MessageBox.Show("请先定义NG类型");
                return;
            }

            int WinNO = comboBox_winlist.SelectedIndex;
            int ng_win_no = comboBox_ng_type.SelectedIndex;

            AI_Measure.GetInstance.SaveROI_NG_type(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO, ng_win_no);
            AI_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO, ng_win_no);
        }

        private void updata_ai_measure_parameter(bool updata_img_memery)
        {
            try
            {


                int WinNO = 0;
                if (comboBox_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_winlist.Text);

                AI_Measure.GetInstance.read_parameter(0, camera, regedit, WinNO);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = AI_Measure.GetInstance.local_ai_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }
                load_ai_ng();
                AI_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true);
                AI_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO);

                checkBox_ai_apply.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter[camera].ai_apply);
                checkBox_save_ai_img.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter[camera].save_ai_img);
                comboBox_coordinate.SelectedIndex = AI_Measure.GetInstance.local_ai_parameter[camera].coordinate;
                comboBox_io_select.SelectedIndex = AI_Measure.GetInstance.local_ai_parameter[camera].io_select;

            }
            catch (System.Exception ex)
            {

            }
        }

        private void Form_AI_Load(object sender, EventArgs e)
        {
            //加载NG列表
            load_ai_ng();
        }

        private void button4_Click(object sender, EventArgs e)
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
                if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                {
                    UIMessageBox.ShowError("请先创建检测区域!");
                    return;
                }
                if (comboBox_ng_type.Text == "")
                {
                    MessageBox.Show("请先定义NG类型");
                    return;
                }

                int WinNO = comboBox_winlist.SelectedIndex;
                int ng_win_no = comboBox_ng_type.SelectedIndex;

                AI_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO, ng_win_no);

            }
            catch (Exception)
            {

            }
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

                AI_Measure.GetInstance.NewWindow(ref comboBox_winlist, camera, regedit);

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
                if (comboBox_winlist.Items.Count == 0) return;

                if (AI_Measure.GetInstance.DeleteWindow(ref comboBox_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_ai_measure_parameter(true);
                    updata_ai_measure_parameter_ng_type(false, false);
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

                if (comboBox_winlist.SelectedIndex > 0) comboBox_winlist.SelectedIndex = comboBox_winlist.SelectedIndex - 1;

                updata_ai_measure_parameter(true);
                updata_ai_measure_parameter_ng_type(false, false);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_area_next_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_winlist.SelectedIndex < comboBox_winlist.Items.Count - 1) comboBox_winlist.SelectedIndex = comboBox_winlist.SelectedIndex + 1;

                updata_ai_measure_parameter(true);
                updata_ai_measure_parameter_ng_type(false, false);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_ai_measure_parameter(true);
            updata_ai_measure_parameter_ng_type(false, false);
        }

        private void updata_ai_measure_parameter_ng_type(bool updata_img_memery, bool load_roi)
        {
            try
            {
                int WinNO = comboBox_winlist.SelectedIndex;
                int ng_winno = comboBox_ng_type.SelectedIndex;

                if (ng_winno == -1) ng_winno = 0;

                AI_Measure.GetInstance.read_parameter_ng_type(0, camera, regedit, WinNO, ng_winno);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = AI_Measure.GetInstance.local_ai_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }

                if (load_roi)
                {
                    AI_Measure.GetInstance.ReadROI_NG_type(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, ng_winno, true);
                    AI_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO, ng_winno);
                }

                checkBox_roi_apply.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].ROI_apply);
                checkBox_Select_Area.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_area_apply);
                textBox_select_area_max.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_area_max.ToString();
                textBox_select_area_min.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_area_min.ToString();

                checkBox_area_width_select.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_width_apply);
                textBox_select_width_max.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_width_max.ToString();
                textBox_select_width_min.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_width_min.ToString();

                checkBox_area_height_select.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_height_apply);
                textBox_select_height_max.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_height_max.ToString();
                textBox_select_height_min.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].select_height_min.ToString();
                checkBox_areaopen.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].open_area_apply);
                textBox_area_open_width.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].open_area_width.ToString();
                textBox_area_open_height.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].open_area_height.ToString();
                checkBox_areaclose.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].close_area_apply);
                textBox_area_close_width.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].close_area_width.ToString();
                textBox_area_close_height.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].close_area_height.ToString();
                checkBox_area_apply.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].area_judge_apply);
                textBox_areaupper.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].area_detect_upper.ToString();
                textBox_arealower.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].area_detect_lower.ToString();
                checkBox_count_apply.Checked = Convert.ToBoolean(AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].count_judge_apply);
                textBox_count_upper.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].count_detect_upper.ToString();
                textBox_count_lower.Text = AI_Measure.GetInstance.local_ai_parameter_ng_type[camera].count_detect_lower.ToString();

            }
            catch (System.Exception ex)
            {

            }
        }


        private void create_new_roi(double center_x, double center_y, double width, double height)
        {
            try
            {
                HOperatorSet.GenRectangle1(out CameraOperate.GetInstance._draw_roi_object, center_y, center_x, center_y + height, center_x + width);


                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");  //open display
                updata_regedit_img();

                HOperatorSet.SetColor(SettingWindow, "green");
                HOperatorSet.SetDraw(SettingWindow, "margin");
                HOperatorSet.SetLineWidth(SettingWindow, 1);
                HOperatorSet.DispObj(CameraOperate.GetInstance._draw_roi_object, SettingWindow);




            }
            catch (Exception)
            {
            }
        }

    }
}
