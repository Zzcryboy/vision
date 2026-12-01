using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Windows.Forms;
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_intensity : Form
    {
        Form_set ParentFrom = null;//主窗体
      
    
        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_intensity(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;

            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_intensity_io_select.Items.Add("无");
            comboBox_intensity_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_intensity_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_intensity_io_select.Items.Add("输出端口" + i.ToString());

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;
        }

        private void Form_intensity_Load(object sender, EventArgs e)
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.intensity) return;

                updata_regedit_img();
                updata_intensity_measure_parameter(false);
            }
            catch (Exception)
            {


            }
        }
        private void updata_regedit_img()
        {
            CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, img_memery, hWindowControl_set);
        }

        private void button_intensity_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_intensity_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }
            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_intensity_winlist.Text);

            Intensity_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
            Intensity_Measure.GetInstance.write_roi_xlm( camera, regedit, WinNO.ToString());
        }

        private void button_intensity_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                Intensity_Measure.GetInstance.NewWindow(ref comboBox_intensity_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_intensity_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_intensity_winlist.Items.Count == 0) return;

                if (Intensity_Measure.GetInstance.DeleteWindow(ref comboBox_intensity_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_intensity_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

    

        private void button_intensity_previous_Click(object sender, EventArgs e)
        {
            try
            {


                if (comboBox_intensity_winlist.SelectedIndex > 0) comboBox_intensity_winlist.SelectedIndex = comboBox_intensity_winlist.SelectedIndex - 1;

                updata_intensity_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_intensity_next_Click(object sender, EventArgs e)
        {
            try
            {


                if (comboBox_intensity_winlist.SelectedIndex < comboBox_intensity_winlist.Items.Count - 1) comboBox_intensity_winlist.SelectedIndex = comboBox_intensity_winlist.SelectedIndex + 1;

                updata_intensity_measure_parameter(true);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_intensity_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_intensity_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_intensity_winlist.Text);
                int color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;

                Intensity_Measure.GetInstance.local_intensity_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_intensity_img_process.Checked);
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].Mult = Convert.ToDouble(textBox_intensity_mult.Text);
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].Add = Convert.ToDouble(textBox_intensity_add.Text);
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].coordinate = comboBox_intensity_coordinate.SelectedIndex;
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].io_select = comboBox_intensity_io_select.SelectedIndex;
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].threshold_apply = Convert.ToInt16(checkBox_intensity_threshold_apply.Checked);
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].ThresholdLower = Convert.ToInt16(textBox_intensity_th_lower.Text);
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].ThresholdUpper = Convert.ToInt16(textBox_intensity_th_upper.Text);
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].IntensityLower = Convert.ToDouble(textBox_intensity_judge_lower.Text);
                Intensity_Measure.GetInstance.local_intensity_parameter[camera].IntensityUpper = Convert.ToDouble(textBox_intensity_judge_upper.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[color_img_memery], SettingWindow);

                Intensity_Measure.GetInstance.IntensityDeetctMeasure(common_memory.GetInstance.template_img, SettingWindow,null, ref Intensity_Measure.GetInstance.local_intensity_parameter[camera], null, false, false, 0, camera, regedit, WinNO);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_intensity_data.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].IntensityValue.ToString();


            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_intensity_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_intensity_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_intensity_winlist.Text);

               Memery_Operate.GetInstance.intensity_parameter[camera,regedit,WinNO].CheckImageProcess = Convert.ToInt16(checkBox_intensity_img_process.Checked);
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_intensity_mult.Text);
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_intensity_add.Text);

                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].coordinate = comboBox_intensity_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].io_select = comboBox_intensity_io_select.SelectedIndex;
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].win_describe = textBox_intensity_winname.Text;
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;

                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].threshold_apply = Convert.ToInt16(checkBox_intensity_threshold_apply.Checked);
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].ThresholdLower = Convert.ToInt16(textBox_intensity_th_lower.Text);
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].ThresholdUpper = Convert.ToInt16(textBox_intensity_th_upper.Text);

                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].IntensityLower = Convert.ToDouble(textBox_intensity_judge_lower.Text);
                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].IntensityUpper = Convert.ToDouble(textBox_intensity_judge_upper.Text);

                Memery_Operate.GetInstance.intensity_parameter[camera, regedit, WinNO].IntensityValue = Intensity_Measure.GetInstance.local_intensity_parameter[camera].IntensityValue;

                Intensity_Measure.GetInstance.SavePara(camera, regedit, WinNO);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_intensity_mult_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_intensity_mult_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_intensity_mult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_intensity_mult.Text = ((double)trackBar_intensity_mult.Value / 10).ToString("0.0");

                    IntensityMeasureParameter parameter = new IntensityMeasureParameter();

                    parameter.color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_intensity_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_intensity_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_intensity_add.Text);

                    Intensity_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[parameter.color_img_memery], SettingWindow, parameter, hWindowControl_set);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_intensity_add_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_intensity_add.Text = trackBar_intensity_add.Value.ToString();

                    IntensityMeasureParameter parameter = new IntensityMeasureParameter();

                    parameter.color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_intensity_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_intensity_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_intensity_add.Text);

                    Intensity_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[parameter.color_img_memery], SettingWindow, parameter, hWindowControl_set);

                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_intensity_th_lower_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_intensity_th_lower.Text = trackBar_intensity_th_lower.Value.ToString();

                if (b_mouse_press) button_intensity_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_intensity_th_upper_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                textBox_intensity_th_upper.Text = trackBar_intensity_th_upper.Value.ToString();

                if (b_mouse_press) button_intensity_test_Click(this, null);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_intensity_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_intensity_measure_parameter(true);
        }

        private void textBox_intensity_th_lower_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_intensity_th_lower.Value = Convert.ToInt16(textBox_intensity_th_lower.Text);
            }
            catch (Exception)
            {

 
            }
        }

        private void textBox_intensity_th_upper_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_intensity_th_upper.Value = Convert.ToInt16(textBox_intensity_th_upper.Text);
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.intensity) return;

                //加载窗口列表
                Intensity_Measure.GetInstance.Load_Window(ref comboBox_intensity_winlist, camera, regedit);

                //读取模板匹配参数
                updata_intensity_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void updata_intensity_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_intensity_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_intensity_winlist.Text);

                Intensity_Measure.GetInstance.ReadPara(0 ,camera, regedit, WinNO);

                if(updata_img_memery)
                {
                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Intensity_Measure.GetInstance.local_intensity_parameter[camera].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }


                Intensity_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow,0, camera, regedit, WinNO,true);
                Intensity_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());

                checkBox_intensity_img_process.Checked = Convert.ToBoolean(Intensity_Measure.GetInstance.local_intensity_parameter[camera].CheckImageProcess);
                textBox_intensity_mult.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].Mult.ToString();
                textBox_intensity_add.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].Add.ToString();

                comboBox_intensity_coordinate.SelectedIndex = Intensity_Measure.GetInstance.local_intensity_parameter[camera].coordinate;
                comboBox_intensity_io_select.SelectedIndex = Intensity_Measure.GetInstance.local_intensity_parameter[camera].io_select;
                textBox_intensity_winname.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].win_describe;

                checkBox_intensity_threshold_apply.Checked = Convert.ToBoolean(Intensity_Measure.GetInstance.local_intensity_parameter[camera].threshold_apply);
                textBox_intensity_th_lower.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].ThresholdLower.ToString();
                textBox_intensity_th_upper.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].ThresholdUpper.ToString();

                textBox_intensity_data.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera]. IntensityValue.ToString();
                textBox_intensity_judge_lower.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].IntensityLower.ToString();
                textBox_intensity_judge_upper.Text = Intensity_Measure.GetInstance.local_intensity_parameter[camera].IntensityUpper.ToString();

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
