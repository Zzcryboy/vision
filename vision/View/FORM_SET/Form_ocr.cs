using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_ocr : Form
    {
        Form_set ParentFrom = null;//主窗体
        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_ocr(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;

            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_ocr_mode.Items.Add("常规算法");
            comboBox_ocr_mode.Items.Add("深度OCR");

            comboBox_ocr_io_select.Items.Add("无");
            comboBox_ocr_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_ocr_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_ocr_io_select.Items.Add("输出端口" + i.ToString());

            comboBox_ocr_part_no.Items.Add(0);
            comboBox_ocr_part_no.Items.Add(1);
            comboBox_ocr_part_no.Items.Add(2);
            comboBox_ocr_part_no.Items.Add(3);
            comboBox_ocr_part_no.Items.Add(4);
            comboBox_ocr_part_no.SelectedIndex = 0;

            //加载自定义OCR文件
            OCR_Measure.GetInstance.load_ocr_model_files(ref comboBox_ocr_char_model);

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }
        private void Form_ocr_Load(object sender, EventArgs e)
        {
            init();
        }

        private void init()
        {


            timer1.Interval = 10;
        }
        private void updata_img_memery(int tool_code)
        {
            try
            {
                //获取变量数据
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.ocr) return;

                updata_regedit_img();
                updata_ocr_measure_parameter(false);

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
                if (tool_code != (int)Memery_Operate.TOOL_NAME.ocr)
                {
                    timer1.Stop();
                    return;
                }


                timer1.Start();

                //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                //加载窗口列表
                OCR_Measure.GetInstance.Load_Window(ref comboBox_ocr_winlist, camera, regedit);

                //读取模板匹配参数
                updata_ocr_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void button_ocr_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                OCR_Measure.GetInstance.NewWindow(ref comboBox_ocr_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_ocr_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_ocr_winlist.Items.Count == 0) return;

                if (OCR_Measure.GetInstance.DeleteWindow(ref comboBox_ocr_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_ocr_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_ocr_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_ocr_winlist.SelectedIndex > 0) comboBox_ocr_winlist.SelectedIndex = comboBox_ocr_winlist.SelectedIndex - 1;

                updata_ocr_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_ocr_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_ocr_winlist.SelectedIndex < comboBox_ocr_winlist.Items.Count - 1) comboBox_ocr_winlist.SelectedIndex = comboBox_ocr_winlist.SelectedIndex + 1;

                updata_ocr_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_ocr_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_ocr_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }
            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_ocr_winlist.Text);
            int ocr_part_no = comboBox_ocr_part_no.SelectedIndex;

            OCR_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO, ocr_part_no);
            OCR_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO.ToString(), ocr_part_no);
        }

        private void button_ocr_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_ocr_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_ocr_winlist.Text);
                int ocr_part_no = comboBox_ocr_part_no.SelectedIndex;
                int ocr_mode = comboBox_ocr_mode.SelectedIndex;

                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].coordinate = comboBox_ocr_coordinate.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].CheckImageProcess = Convert.ToInt16(checkBox_ocr_img_process.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].Mult = Convert.ToDouble(textBox_ocr_mult.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].Add = Convert.ToDouble(textBox_ocr_add.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].invert_apply = Convert.ToInt16(checkBox_invert_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].rorato_apply = Convert.ToInt16(checkBox_ocr_rotato.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].rorato_phi = Convert.ToDouble(textBox_ocr_rotato_phi.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].threshold_lower = Convert.ToDouble(textBox_ocr_threshold_lower.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].threshold_upper = Convert.ToDouble(textBox_ocr_threshold_upper.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_model = comboBox_ocr_char_model.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_model_name = comboBox_ocr_char_model.Text;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_width = Convert.ToDouble(textBox_ocr_char_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_height = Convert.ToDouble(textBox_ocr_char_height.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_apply = Convert.ToInt16(checkBox_ocr_close_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_width = Convert.ToDouble(textBox_ocr_close_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_height = Convert.ToDouble(textBox_ocr_close_height.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_apply = Convert.ToInt16(checkBox_ocr_open_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_width = Convert.ToDouble(textBox_ocr_open_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_height = Convert.ToDouble(textBox_ocr_open_height.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].select_area_apply = Convert.ToInt16(checkBox_ocr_select_area_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].select_area_min = Convert.ToDouble(textBox_ocr_select_area_min.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].dilation_apply = Convert.ToInt16(checkBox_ocr_dilation_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].dilation_width = Convert.ToDouble(textBox_ocr_dilation_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].fill_up_apply = Convert.ToInt16(checkBox_ocr_fill.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].single_apply = Convert.ToInt16(checkBox_ocr_single_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].set_ocr_score = Convert.ToDouble(textBox_set_ocr_score.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], SettingWindow);

                if (ocr_mode == 0)
                {
                    OCR_Measure.GetInstance.OCRDeetctMeasure(common_memory.GetInstance.template_img[img_memery], SettingWindow, null, ref OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no], false, true, camera, regedit, WinNO, ocr_part_no);
                    OCR_Measure.GetInstance.load_ocr_data(ref dataGridView_ocr);

                }
                else
                {
                    OCR_Measure.GetInstance.deep_ocr_measure(common_memory.GetInstance.template_img[img_memery], SettingWindow, null, ref OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no], false, true, camera, regedit, WinNO, ocr_part_no);
                }

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_ocr_read_section.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].read_ocr_code;

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_ocr_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_ocr_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_ocr_winlist.Text);
                int ocr_part_no = comboBox_ocr_part_no.SelectedIndex;

                //全局变量
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].ocr_mode = comboBox_ocr_mode.SelectedIndex;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].io_select = comboBox_ocr_io_select.SelectedIndex;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].win_describe = textBox_ocr_winname.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].remove1 = Convert.ToInt16(textBox_remove1.Text);
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].remove2 = Convert.ToInt16(textBox_remove2.Text);
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].insert1 = Convert.ToInt16(textBox_insert1.Text);
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].insert2 = Convert.ToInt16(textBox_insert2.Text);
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].insert3 = Convert.ToInt16(textBox_insert3.Text);
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].insert4 = Convert.ToInt16(textBox_insert4.Text);
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].insert5 = Convert.ToInt16(textBox_insert5.Text);
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].define_char1 = textBox_replace1.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].define_char2 = textBox_replace2.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].define_char3 = textBox_replace3.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].define_char4 = textBox_replace4.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].define_char5 = textBox_replace5.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].set_code = textBox_ocr_set_data.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].read_code = textBox_ocr_read_data.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].train_name = textBox_learning_ocr_path.Text;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].out_center_px = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].out_center_px;
                Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].out_center_py = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].out_center_py;

                //分段变量
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].coordinate = comboBox_ocr_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].CheckImageProcess = Convert.ToInt16(checkBox_ocr_img_process.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].Mult = Convert.ToDouble(textBox_ocr_mult.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].Add = Convert.ToDouble(textBox_ocr_add.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].invert_apply = Convert.ToInt16(checkBox_invert_apply.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].rorato_apply = Convert.ToInt16(checkBox_ocr_rotato.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].rorato_phi = Convert.ToDouble(textBox_ocr_rotato_phi.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].threshold_lower = Convert.ToDouble(textBox_ocr_threshold_lower.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].threshold_upper = Convert.ToDouble(textBox_ocr_threshold_upper.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].char_model = comboBox_ocr_char_model.SelectedIndex;
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].char_model_name = comboBox_ocr_char_model.Text;
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].char_width = Convert.ToDouble(textBox_ocr_char_width.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].char_height = Convert.ToDouble(textBox_ocr_char_height.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].close_area_apply = Convert.ToInt16(checkBox_ocr_close_apply.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].close_area_width = Convert.ToDouble(textBox_ocr_close_width.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].close_area_height = Convert.ToDouble(textBox_ocr_close_height.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].open_area_apply = Convert.ToInt16(checkBox_ocr_open_apply.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].open_area_width = Convert.ToDouble(textBox_ocr_open_width.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].open_area_height = Convert.ToDouble(textBox_ocr_open_height.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].select_area_apply = Convert.ToInt16(checkBox_ocr_select_area_apply.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].select_area_min = Convert.ToDouble(textBox_ocr_select_area_min.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].dilation_apply = Convert.ToInt16(checkBox_ocr_dilation_apply.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].dilation_width = Convert.ToDouble(textBox_ocr_dilation_width.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].fill_up_apply = Convert.ToInt16(checkBox_ocr_fill.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].single_apply = Convert.ToInt16(checkBox_ocr_single_apply.Checked);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].set_ocr_score = Convert.ToDouble(textBox_set_ocr_score.Text);
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].read_ocr_code = textBox_ocr_read_section.Text;
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].ocr_points_x = Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].ocr_points_x;
                Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].ocr_points_y = Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].ocr_points_y;

                OCR_Measure.GetInstance.save_global_parameter(camera, regedit, WinNO);
                OCR_Measure.GetInstance.save_parameter(camera, regedit, WinNO, ocr_part_no);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_ocr_run_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_ocr_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_ocr_winlist.Text);
                int ocr_part_no = comboBox_ocr_part_no.SelectedIndex;

                //全局变量
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].ocr_mode = comboBox_ocr_mode.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].io_select = comboBox_ocr_io_select.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].win_describe = textBox_ocr_winname.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].remove1 = Convert.ToInt16(textBox_remove1.Text);
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].remove2 = Convert.ToInt16(textBox_remove2.Text);
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert1 = Convert.ToInt16(textBox_insert1.Text);
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert2 = Convert.ToInt16(textBox_insert2.Text);
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert3 = Convert.ToInt16(textBox_insert3.Text);
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert4 = Convert.ToInt16(textBox_insert4.Text);
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert5 = Convert.ToInt16(textBox_insert5.Text);
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char1 = textBox_replace1.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char2 = textBox_replace2.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char3 = textBox_replace3.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char4 = textBox_replace4.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char5 = textBox_replace5.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].set_code = textBox_ocr_set_data.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].read_code = textBox_ocr_read_data.Text;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].out_center_px = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].out_center_px;
                OCR_Measure.GetInstance.local_ocr_global_parameter[camera].out_center_py = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit, WinNO].out_center_py;

                //分段变量
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].coordinate = comboBox_ocr_coordinate.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].CheckImageProcess = Convert.ToInt16(checkBox_ocr_img_process.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].Mult = Convert.ToDouble(textBox_ocr_mult.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].Add = Convert.ToDouble(textBox_ocr_add.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].invert_apply = Convert.ToInt16(checkBox_invert_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].rorato_apply = Convert.ToInt16(checkBox_ocr_rotato.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].rorato_phi = Convert.ToDouble(textBox_ocr_rotato_phi.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].threshold_lower = Convert.ToDouble(textBox_ocr_threshold_lower.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].threshold_upper = Convert.ToDouble(textBox_ocr_threshold_upper.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_model = comboBox_ocr_char_model.SelectedIndex;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_model_name = comboBox_ocr_char_model.Text;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_width = Convert.ToDouble(textBox_ocr_char_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_height = Convert.ToDouble(textBox_ocr_char_height.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_apply = Convert.ToInt16(checkBox_ocr_close_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_width = Convert.ToDouble(textBox_ocr_close_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_height = Convert.ToDouble(textBox_ocr_close_height.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_apply = Convert.ToInt16(checkBox_ocr_open_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_width = Convert.ToDouble(textBox_ocr_open_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_height = Convert.ToDouble(textBox_ocr_open_height.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].select_area_apply = Convert.ToInt16(checkBox_ocr_select_area_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].select_area_min = Convert.ToDouble(textBox_ocr_select_area_min.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].dilation_apply = Convert.ToInt16(checkBox_ocr_dilation_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].dilation_width = Convert.ToDouble(textBox_ocr_dilation_width.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].fill_up_apply = Convert.ToInt16(checkBox_ocr_fill.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].single_apply = Convert.ToInt16(checkBox_ocr_single_apply.Checked);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].set_ocr_score = Convert.ToDouble(textBox_set_ocr_score.Text);
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].read_ocr_code = Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].read_ocr_code;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].ocr_points_x = Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].ocr_points_x;
                OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].ocr_points_y = Memery_Operate.GetInstance.ocr_parameter[camera, regedit, WinNO, ocr_part_no].ocr_points_y;

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], SettingWindow);

                OCR_Measure.GetInstance.run_ocr_win(common_memory.GetInstance.template_img, SettingWindow, ref OCR_Measure.GetInstance.local_ocr_global_parameter[camera], 0, camera, regedit, WinNO);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_ocr_read_data.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].read_code;

            }
            catch (System.Exception ex)
            {

            }
        }

        private void timer_updata_Tick(object sender, EventArgs e)
        {
            try
            {
                pictureBox_status1.BackColor = textBox_replace1.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status2.BackColor = textBox_replace2.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status3.BackColor = textBox_replace3.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status4.BackColor = textBox_replace4.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status5.BackColor = textBox_replace5.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
            }
            catch (Exception)
            {


            }

        }

        private void trackBar_ocr_threshold_lower_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_ocr_threshold_lower_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_ocr_threshold_lower_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_ocr_threshold_lower.Text = trackBar_ocr_threshold_lower.Value.ToString();

                if (b_mouse_press) button_ocr_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_ocr_threshold_upper_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_ocr_threshold_upper.Text = trackBar_ocr_threshold_upper.Value.ToString();

                if (b_mouse_press) button_ocr_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_ocr_threshold_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_ocr_threshold_lower.Value = Convert.ToInt16(textBox_ocr_threshold_lower.Text);
            }
            catch (Exception)
            {
            }
        }

        private void comboBox_ocr_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_ocr_measure_parameter(true);
        }

        private void comboBox_ocr_part_no_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_ocr_measure_parameter(true);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                pictureBox_status1.BackColor = textBox_replace1.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status2.BackColor = textBox_replace2.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status3.BackColor = textBox_replace3.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status4.BackColor = textBox_replace4.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
                pictureBox_status5.BackColor = textBox_replace5.Text.Length == 0 ? Color.FromArgb(128, 128, 128) : Color.FromArgb(0, 255, 0);
            }
            catch (Exception)
            {

            }
        }

        private void button_ocr_train_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_learning_ocr.Text == "")
                {
                    //UIMessageDialog.ShowMessageDialog("请输入需要识别的正确字符", UILocalize.InfoTitle, false, UIStyle.Red);
                    UIMessageBox.ShowError("请输入需要识别的正确字符");
                    return;
                }
                if (textBox_learning_ocr_path.Text == "")
                {
                    //UIMessageDialog.ShowMessageDialog("请输入OCR模型文件名称", UILocalize.InfoTitle, false, UIStyle.Red);
                    UIMessageBox.ShowError("请输入OCR模型文件名称");
                    return;
                }

                //检查路径中
                if (OCR_Measure.GetInstance.create_ocr_files(common_memory.GetInstance.template_img[img_memery], textBox_learning_ocr.Text, textBox_learning_ocr_path.Text))
                {
                    //UIMessageDialog.ShowMessageDialog("训练成功!", UILocalize.InfoTitle, false, UIStyle.Black);
                    UIMessageBox.ShowInfo("训练成功");

                    OCR_Measure.GetInstance.load_ocr_model_files(ref comboBox_ocr_char_model);

                    textBox_trainsed_ocr.Text = OCR_Measure.GetInstance.read_trains_ocr(textBox_learning_ocr_path.Text);
                }


            }
            catch (Exception)
            {

            }
        }

        private void button_delete_ocr_Click(object sender, EventArgs e)
        {

            if (textBox_learning_ocr_path.Text == "")
            {
                //UIMessageDialog.ShowMessageDialog("请输入需要删除的OCR模型文件名称", UILocalize.InfoTitle, false, UIStyle.Red);
                UIMessageBox.ShowError("请输入需要删除的OCR模型文件名称");
                return;
            }

            if (MessageBox.Show("是否删除当前OCR文件?", "小提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (OCR_Measure.GetInstance.delete_trains_ocr(textBox_learning_ocr_path.Text))
                {
                    //UIMessageDialog.ShowMessageDialog("删除成功!", UILocalize.InfoTitle, false, UIStyle.Black);
                    UIMessageBox.ShowInfo("删除成功!");
                    OCR_Measure.GetInstance.load_ocr_model_files(ref comboBox_ocr_char_model);
                }
                else
                {
                    //UIMessageDialog.ShowMessageDialog("文件不存在或已经被删除!", UILocalize.InfoTitle, false, UIStyle.Red);
                    UIMessageBox.ShowError("文件不存在或已经被删除!");
                }
            }
        }

        private void button_read_trains_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_learning_ocr_path.Text == "")
                {
                    //UIMessageDialog.ShowMessageDialog("请输入需要删除的OCR模型文件名称", UILocalize.InfoTitle, false, UIStyle.Red);
                    UIMessageBox.ShowError("请输入需要删除的OCR模型文件名称!");
                    return;
                }

                textBox_trainsed_ocr.Text = OCR_Measure.GetInstance.read_trains_ocr(textBox_learning_ocr_path.Text);

            }
            catch (Exception)
            {

            }
        }

        private void textBox_ocr_threshold_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_ocr_threshold_upper.Value = Convert.ToInt16(textBox_ocr_threshold_upper.Text);
            }
            catch (Exception)
            {
            }
        }

        private void updata_ocr_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_ocr_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_ocr_winlist.Text);
                int ocr_part_no = comboBox_ocr_part_no.SelectedIndex;

                OCR_Measure.GetInstance.read_global_parameter(0, camera, regedit, WinNO);
                OCR_Measure.GetInstance.read_parameter(0, camera, regedit, WinNO, ocr_part_no);

                if (updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }


                OCR_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, ocr_part_no, true);
                OCR_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString(), ocr_part_no);

                int index = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_model;
                if (index >= comboBox_ocr_char_model.Items.Count || index == -1) comboBox_ocr_char_model.SelectedIndex = 0;
                else comboBox_ocr_char_model.SelectedIndex = index;

                comboBox_ocr_coordinate.SelectedIndex = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].coordinate;
                checkBox_ocr_img_process.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].CheckImageProcess);
                textBox_ocr_mult.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].Mult.ToString();
                textBox_ocr_add.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].Add.ToString();
                checkBox_invert_apply.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].invert_apply);
                checkBox_ocr_rotato.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].rorato_apply);
                textBox_ocr_rotato_phi.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].rorato_phi.ToString();
                textBox_ocr_threshold_lower.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].threshold_lower.ToString();
                textBox_ocr_threshold_upper.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].threshold_upper.ToString();

                textBox_ocr_char_width.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_width.ToString();
                textBox_ocr_char_height.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].char_height.ToString();
                checkBox_ocr_close_apply.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_apply);
                textBox_ocr_close_width.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_width.ToString();
                textBox_ocr_close_height.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].close_area_height.ToString();
                checkBox_ocr_open_apply.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_apply);
                textBox_ocr_open_width.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_width.ToString();
                textBox_ocr_open_height.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].open_area_height.ToString();
                checkBox_ocr_select_area_apply.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].select_area_apply);
                textBox_ocr_select_area_min.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].select_area_min.ToString();
                checkBox_ocr_dilation_apply.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].dilation_apply);
                textBox_ocr_dilation_width.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].dilation_width.ToString();
                checkBox_ocr_fill.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].fill_up_apply);
                checkBox_ocr_single_apply.Checked = Convert.ToBoolean(OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].single_apply);
                textBox_ocr_read_section.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].read_ocr_code;
                textBox_set_ocr_score.Text = OCR_Measure.GetInstance.local_ocr_parameter[camera, ocr_part_no].set_ocr_score.ToString();

                comboBox_ocr_mode.SelectedIndex = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].ocr_mode;
                comboBox_ocr_io_select.SelectedIndex = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].io_select;
                textBox_ocr_winname.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].win_describe;
                textBox_remove1.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].remove1.ToString();
                textBox_remove2.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].remove2.ToString();
                textBox_insert1.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert1.ToString();
                textBox_insert2.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert2.ToString();
                textBox_insert3.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert3.ToString();
                textBox_insert4.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert4.ToString();
                textBox_insert5.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].insert5.ToString();
                textBox_replace1.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char1;
                textBox_replace2.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char2;
                textBox_replace3.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char3;
                textBox_replace4.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char4;
                textBox_replace5.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].define_char5;
                textBox_ocr_read_data.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].read_code;
                textBox_ocr_set_data.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].set_code;
                textBox_learning_ocr_path.Text = OCR_Measure.GetInstance.local_ocr_global_parameter[camera].train_name;
            }
            catch (System.Exception ex)
            {

            }

        }

    }
}
