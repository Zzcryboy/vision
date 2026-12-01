using System;
using System.Windows.Forms;
using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using vision.Data;

namespace vision.FORM_SET
{
    public delegate void SendEvenHandle_updata_pretreatment();

    public partial class Form_pretreatment : Form
    {

        bool b_mouse_press;
        int img_memery, camera, regedit;
        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        Form_set ParentFrom = null;//主窗体

        public event SendEvenHandle_updata_pretreatment send_updata_pretreatment_event;

        DevComponents.DotNetBar.RangeValue value_r;
        DevComponents.DotNetBar.RangeValue value_g;
        DevComponents.DotNetBar.RangeValue value_b;

        public Form_pretreatment(Form_set ParentFrom)
        {
            InitializeComponent();

            comboBox_pretreatment_type.Items.Add("颜色挑选");
            comboBox_pretreatment_type.Items.Add("图像增益");
            comboBox_pretreatment_type.Items.Add("图像对比度");
            comboBox_pretreatment_type.Items.Add("图像膨胀");
            comboBox_pretreatment_type.Items.Add("图像收缩");
            comboBox_pretreatment_type.Items.Add("中值滤波");

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }

        private void Form_pretreatment_Load(object sender, EventArgs e)
        {
            init();
        }

        private void init()
        {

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
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.pretreatment) return;

                //加载窗口列表
                Pretreatment_Measure.GetInstance.Load_Window(ref comboBox_pretreatment_winlist, camera, regedit);

                //读取图片
                updata_regedit_img();

                //读取参数信息
                updata_pretreatment_measure_parameter();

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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.pretreatment) return;

            
                updata_regedit_img();
            }
            catch (Exception)
            {


            }
        }

        private void button_pretreatment_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                Pretreatment_Measure.GetInstance.NewWindow(ref comboBox_pretreatment_winlist, camera, regedit);

                //内存输入栏目需要增加一项
                Pretreatment_Measure.GetInstance.load_memery_select_input(ref comboBox_pretreatment_memery_in, comboBox_pretreatment_winlist);

                //发送事件
                send_updata_pretreatment_event();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void button_pretreatment_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_pretreatment_winlist.Items.Count == 0) return;

                if (Pretreatment_Measure.GetInstance.DeleteWindow(ref comboBox_pretreatment_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_pretreatment_measure_parameter();

                    //发送事件
                    send_updata_pretreatment_event();

                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_pretreatment_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_pretreatment_winlist.SelectedIndex > 0) comboBox_pretreatment_winlist.SelectedIndex = comboBox_pretreatment_winlist.SelectedIndex - 1;

                updata_pretreatment_measure_parameter();



            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_pretreatment_next_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBox_pretreatment_winlist.SelectedIndex < comboBox_pretreatment_winlist.Items.Count - 1) comboBox_pretreatment_winlist.SelectedIndex = comboBox_pretreatment_winlist.SelectedIndex + 1;

                //读取模板匹配参数
                updata_pretreatment_measure_parameter();

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_pretreatment_test_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_pretreatment_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }

            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }
            try
            {
                PretreatmentMeasureParameter parameter = new PretreatmentMeasureParameter();

                HTuple roi_data = ROI_Control.GetInstance.get_roi_data();
                ROI_Control.GetInstance.style = ROI_Control.GetInstance.get_roi_shape(0);

                if (ROI_Control.GetInstance.style == 6) //point
                {
                    CameraOperate.GetInstance.PointRow = roi_data.TupleSelect(0);
                    CameraOperate.GetInstance.PointColumn = roi_data.TupleSelect(1);
                }

                //保存ROI
                Pretreatment_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, comboBox_pretreatment_winlist.Text);
                Pretreatment_Measure.GetInstance.write_roi_xlm(camera, regedit, comboBox_pretreatment_winlist.Text);

                //测试
                parameter.color_img_memery = comboBox_pretreatment_memery_in.SelectedIndex;
                parameter.pretreatment_type = comboBox_pretreatment_type.SelectedIndex;
                parameter.pretreatment_name = comboBox_pretreatment_type.Text;
                parameter.color_sen = Convert.ToInt32(textBox_pretreatment_sen.Text);
                parameter.color_area = Convert.ToInt32(textBox_pretreatment_area.Text);
                parameter.pretreatment_parameter1 = Convert.ToDouble(textBox_pretreatment_parameter1.Text);
                parameter.pretreatment_parameter2 = Convert.ToDouble(textBox_pretreatment_parameter2.Text);
                parameter.pretreatment_parameter3 = Convert.ToDouble(textBox_pretreatment_parameter3.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                Pretreatment_Measure.GetInstance.pretreatment_measure(ref common_memory.GetInstance.template_img, SettingWindow, ref parameter, 0, camera, regedit, comboBox_pretreatment_winlist.Text, true);

                textBox_pretreatment_h_lower.Text = parameter.color_h_lower.ToString();
                textBox_pretreatment_h_upper.Text = parameter.color_h_upper.ToString();
                textBox_pretreatment_s_lower.Text = parameter.color_s_lower.ToString();
                textBox_pretreatment_s_upper.Text = parameter.color_s_upper.ToString();
                textBox_pretreatment_v_lower.Text = parameter.color_v_lower.ToString();
                textBox_pretreatment_v_upper.Text = parameter.color_v_upper.ToString();

                value_r.Min = parameter.color_h_lower;
                value_r.Max = parameter.color_h_upper;
                value_g.Min = parameter.color_s_lower;
                value_g.Max = parameter.color_s_upper;
                value_b.Min = parameter.color_v_lower;
                value_b.Max = parameter.color_v_upper;

                rangeSlider_pretreatment_h.Value = value_r;
                rangeSlider_pretreatment_s.Value = value_g;
                rangeSlider_pretreatment_v.Value = value_b;
            }
            catch (Exception)
            {


            }
        }

        private void button_pretreatment_test2_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_pretreatment_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }

            try
            {
                PretreatmentMeasureParameter parameter = new PretreatmentMeasureParameter();

                //保存ROI
                Pretreatment_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, comboBox_pretreatment_winlist.Text);

                //测试
                parameter.color_img_memery = comboBox_pretreatment_memery_in.SelectedIndex;
                parameter.pretreatment_type = comboBox_pretreatment_type.SelectedIndex;
                parameter.pretreatment_name = comboBox_pretreatment_type.Text;
                parameter.color_sen = Convert.ToInt32(textBox_pretreatment_sen.Text);
                parameter.color_area = Convert.ToInt32(textBox_pretreatment_area.Text);
                parameter.color_h_lower = Convert.ToInt32(textBox_pretreatment_h_lower.Text);
                parameter.color_h_upper = Convert.ToInt32(textBox_pretreatment_h_upper.Text);
                parameter.color_s_lower = Convert.ToInt32(textBox_pretreatment_s_lower.Text);
                parameter.color_s_upper = Convert.ToInt32(textBox_pretreatment_s_upper.Text);
                parameter.color_v_lower = Convert.ToInt32(textBox_pretreatment_v_lower.Text);
                parameter.color_v_upper = Convert.ToInt32(textBox_pretreatment_v_upper.Text);
                parameter.pretreatment_parameter1 = Convert.ToDouble(textBox_pretreatment_parameter1.Text);
                parameter.pretreatment_parameter2 = Convert.ToDouble(textBox_pretreatment_parameter2.Text);
                parameter.pretreatment_parameter3 = Convert.ToDouble(textBox_pretreatment_parameter3.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                Pretreatment_Measure.GetInstance.pretreatment_measure(ref common_memory.GetInstance.template_img, SettingWindow, ref parameter, 0, camera, regedit, comboBox_pretreatment_winlist.Text, false);

            }
            catch (Exception)
            {


            }

        }

        private void rangeSlider_pretreatment_h_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void rangeSlider_pretreatment_h_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void rangeSlider_pretreatment_s_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                value_g.Min = rangeSlider_pretreatment_s.Value.Min;
                value_g.Max = rangeSlider_pretreatment_s.Value.Max;

                textBox_pretreatment_s_upper.Text = rangeSlider_pretreatment_s.Value.Max.ToString();
                textBox_pretreatment_s_lower.Text = rangeSlider_pretreatment_s.Value.Min.ToString();

                if (b_mouse_press) button_pretreatment_test2_Click(this, null);


            }
            catch (System.Exception ex)
            {

            }
        }

        private void rangeSlider_pretreatment_v_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                value_b.Min = rangeSlider_pretreatment_v.Value.Min;
                value_b.Max = rangeSlider_pretreatment_v.Value.Max;
                textBox_pretreatment_v_upper.Text = rangeSlider_pretreatment_v.Value.Max.ToString();
                textBox_pretreatment_v_lower.Text = rangeSlider_pretreatment_v.Value.Min.ToString();

                if (b_mouse_press) button_pretreatment_test2_Click(this, null);


            }
            catch (System.Exception ex)
            {

            }
        }

        private void rangeSlider_pretreatment_h_ValueChanged(object sender, EventArgs e)
        {
            try
            {


                value_r.Min = rangeSlider_pretreatment_h.Value.Min;
                value_r.Max = rangeSlider_pretreatment_h.Value.Max;

                textBox_pretreatment_h_lower.Text = rangeSlider_pretreatment_h.Value.Min.ToString();
                textBox_pretreatment_h_upper.Text = rangeSlider_pretreatment_h.Value.Max.ToString();

                if (b_mouse_press) button_pretreatment_test2_Click(this, null);


            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_pretreatment_h_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {

                value_r.Min = Convert.ToInt16(textBox_pretreatment_h_lower.Text);
                value_r.Max = Convert.ToInt16(textBox_pretreatment_h_upper.Text);

                rangeSlider_pretreatment_h.Value = value_r;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_pretreatment_h_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {

                value_r.Min = Convert.ToInt16(textBox_pretreatment_h_lower.Text);
                value_r.Max = Convert.ToInt16(textBox_pretreatment_h_upper.Text);

                rangeSlider_pretreatment_h.Value = value_r;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_pretreatment_s_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {

                value_g.Min = Convert.ToInt16(textBox_pretreatment_s_lower.Text);
                value_g.Max = Convert.ToInt16(textBox_pretreatment_s_upper.Text);

                rangeSlider_pretreatment_s.Value = value_g;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_pretreatment_s_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {

                value_g.Min = Convert.ToInt16(textBox_pretreatment_s_lower.Text);
                value_g.Max = Convert.ToInt16(textBox_pretreatment_s_upper.Text);

                rangeSlider_pretreatment_s.Value = value_g;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_pretreatment_v_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {

                value_b.Min = Convert.ToInt16(textBox_pretreatment_v_lower.Text);
                value_b.Max = Convert.ToInt16(textBox_pretreatment_v_upper.Text);

                rangeSlider_pretreatment_v.Value = value_b;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_pretreatment_v_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {

                value_b.Min = Convert.ToInt16(textBox_pretreatment_v_lower.Text);
                value_b.Max = Convert.ToInt16(textBox_pretreatment_v_upper.Text);

                rangeSlider_pretreatment_v.Value = value_b;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_pretreatment_save_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_pretreatment_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }

            try
            {

                int WinNO = Convert.ToInt16(comboBox_pretreatment_winlist.Text);

                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_img_memery = comboBox_pretreatment_memery_in.SelectedIndex;
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_type = comboBox_pretreatment_type.SelectedIndex;
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_name = comboBox_pretreatment_type.Text;
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_sen = Convert.ToInt32(textBox_pretreatment_sen.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_area = Convert.ToInt32(textBox_pretreatment_area.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_h_lower = Convert.ToInt32(textBox_pretreatment_h_lower.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_h_upper = Convert.ToInt32(textBox_pretreatment_h_upper.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_s_lower = Convert.ToInt32(textBox_pretreatment_s_lower.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_s_upper = Convert.ToInt32(textBox_pretreatment_s_upper.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_v_lower = Convert.ToInt32(textBox_pretreatment_v_lower.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_v_upper = Convert.ToInt32(textBox_pretreatment_v_upper.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_parameter1 = Convert.ToDouble(textBox_pretreatment_parameter1.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_parameter2 = Convert.ToDouble(textBox_pretreatment_parameter2.Text);
                Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_parameter3 = Convert.ToDouble(textBox_pretreatment_parameter3.Text);

                Pretreatment_Measure.GetInstance.SavePara(camera, regedit, comboBox_pretreatment_winlist.Text);

            }
            catch (Exception)
            {


            }
        }

        private void comboBox_pretreatment_type_SelectionChangeCommitted(object sender, EventArgs e)
        {
            display_parameter_name();
        }

        private void comboBox_pretreatment_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_pretreatment_measure_parameter();
        }

        private void updata_pretreatment_measure_parameter()
        {
            try
            {
                int WinNO = 0;
                if (comboBox_pretreatment_winlist.Items.Count != 0) WinNO = Convert.ToInt16(comboBox_pretreatment_winlist.Text);

                Pretreatment_Measure.GetInstance.load_memery_select_input(ref comboBox_pretreatment_memery_in, comboBox_pretreatment_winlist);

                Pretreatment_Measure.GetInstance.read_roi(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow,0, camera, regedit, comboBox_pretreatment_winlist.Text, true);
                Pretreatment_Measure.GetInstance.read_roi_xlm(camera, regedit, comboBox_pretreatment_winlist.Text);

                Pretreatment_Measure.GetInstance.read_roi_points(0,camera, regedit, comboBox_pretreatment_winlist.Text);
                Pretreatment_Measure.GetInstance.read_parameter(0,camera, regedit, comboBox_pretreatment_winlist.Text);

                comboBox_pretreatment_memery_in.SelectedIndex = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_img_memery;
                comboBox_pretreatment_type.SelectedIndex = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_type;
                textBox_pretreatment_sen.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_sen.ToString();
                textBox_pretreatment_area.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_area.ToString();
                textBox_pretreatment_h_lower.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_h_lower.ToString();
                textBox_pretreatment_h_upper.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_h_upper.ToString();
                textBox_pretreatment_s_lower.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_s_lower.ToString();
                textBox_pretreatment_s_upper.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_s_upper.ToString();
                textBox_pretreatment_v_lower.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_v_lower.ToString();
                textBox_pretreatment_v_upper.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].color_v_upper.ToString();
                textBox_pretreatment_parameter1.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_parameter1.ToString();
                textBox_pretreatment_parameter2.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_parameter2.ToString();
                textBox_pretreatment_parameter3.Text = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].pretreatment_parameter3.ToString();

                CameraOperate.GetInstance.PointRow = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].roi_py;
                CameraOperate.GetInstance.PointColumn = Pretreatment_Measure.GetInstance.pretreatment_measure_parameter[camera, regedit, WinNO].roi_px;

                //显示参数名称
                display_parameter_name();

            }
            catch (Exception)
            {


            }
        }

        private void display_parameter_name()
        {
            try
            {
                switch (comboBox_pretreatment_type.SelectedIndex)
                {
                    case 0:
                        {
                            groupBox49.Enabled = true;
                            groupBox51.Enabled = true;
                            groupBox50.Enabled = false;
                            button_pretreatment_test.Enabled = true;

                            label_parameter1.Text = "参数1";
                            label_parameter2.Text = "参数2";
                            label_parameter3.Text = "参数3";

                            break;
                        }
                    case 1:
                    case 2:
                    case 3:
                        {
                            label_parameter1.Text = "增益";
                            label_parameter2.Text = "对比度";
                            label_parameter3.Text = "参数3";

                            groupBox49.Enabled = false;
                            groupBox51.Enabled = false;
                            groupBox50.Enabled = true;
                            button_pretreatment_test.Enabled = false;
                            break;
                        }

                }
            }
            catch (Exception)
            {
            }
        }

    }
}
