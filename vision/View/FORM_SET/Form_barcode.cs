using HalconDotNet;
using Sunny.UI;
using System;
using System.Windows.Forms;
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_barcode : Form
    {
        Form_set ParentFrom = null;   //主窗体

        HTuple SettingWindow = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_barcode(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);

            comboBox_barcode_io_select.Items.Add("无");
            comboBox_barcode_coordinate.Items.Add("无");
            for (int i = 1; i <= Memery_Operate.define_win_no; i++) comboBox_barcode_coordinate.Items.Add("坐标系" + (i - 1).ToString());
            for (int i = 1; i <= 10; i++) comboBox_barcode_io_select.Items.Add("输出端口" + i.ToString());

            comboBox_barcode_select.Items.Add("一维码");
            comboBox_barcode_select.Items.Add("二维码");
            comboBox_data_matrix_polarity.Items.Add("dark_on_light");
            comboBox_data_matrix_polarity.Items.Add("light_on_dark");
            comboBox_data_matrix_polarity.Items.Add("any");

            comboBox_datamatrix_type.Items.Add("Data Matrix ECC 200");
            comboBox_datamatrix_type.Items.Add("QR Code");
            comboBox_datamatrix_type.Items.Add("Micro QR Code");
            comboBox_datamatrix_type.Items.Add("PDF417");
            comboBox_datamatrix_type.Items.Add("Aztec Code");
            comboBox_datamatrix_type.Items.Add("DotCode");
            comboBox_datamatrix_type.Items.Add("GS1 DataMatrix");

            comboBox_barcode_type.Items.Add("2/5 Industrial");
            comboBox_barcode_type.Items.Add("2/5 Interleaved");
            comboBox_barcode_type.Items.Add("Codabar");
            comboBox_barcode_type.Items.Add("Code 39");
            comboBox_barcode_type.Items.Add("Code 93");
            comboBox_barcode_type.Items.Add("Code 128");
            comboBox_barcode_type.Items.Add("EAN-13");
            comboBox_barcode_type.Items.Add("EAN-13 Add-On 2");
            comboBox_barcode_type.Items.Add("EAN-13 Add-On 5");
            comboBox_barcode_type.Items.Add("EAN-8");
            comboBox_barcode_type.Items.Add("EAN-8 Add-On 2");
            comboBox_barcode_type.Items.Add("EAN-8 Add-On 5");
            comboBox_barcode_type.Items.Add("UPC-A");
            comboBox_barcode_type.Items.Add("UPC-A Add-On 2");
            comboBox_barcode_type.Items.Add("UPC-A Add-On 5");
            comboBox_barcode_type.Items.Add("UPC-E");
            comboBox_barcode_type.Items.Add("UPC-E Add-On 2");
            comboBox_barcode_type.Items.Add("UPC-E Add-On 5");
            comboBox_barcode_type.Items.Add("MSI");
            comboBox_barcode_type.Items.Add("PharmaCode");
            comboBox_barcode_type.Items.Add("RSS-14");
            comboBox_barcode_type.Items.Add("RSS-14 Truncated");
            comboBox_barcode_type.Items.Add("RSS-14 Stacked");
            comboBox_barcode_type.Items.Add("RSS-14 Stacked Omnidir");
            comboBox_barcode_type.Items.Add("RSS Limited");
            comboBox_barcode_type.Items.Add("RSS Expanded");
            comboBox_barcode_type.Items.Add("RSS Expanded Stacked");
            comboBox_barcode_type.Items.Add("auto");

            SettingWindow = common_memory.GetInstance.SettingWindow;
  
        }

        private void Form_barcode_Load(object sender, EventArgs e)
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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.barcode) return;

                updata_regedit_img();
                updata_barcode_measure_parameter(false);
            }
            catch (Exception)
            {


            }
        }


        private void updata_regedit_img()
        {
            CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, img_memery, common_memory.GetInstance.HWindow_port);
        }

        private void updata_parameter(int tool_code)
        {
            try
            {
                //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.barcode) return;


                //加载窗口列表
                BarCode_Measure.GetInstance.Load_Window(ref comboBox_barcode_winlist, camera, regedit);

                //读取模板匹配参数
                updata_barcode_measure_parameter(true);

            }
            catch (Exception)
            {


            }
        }

        private void button_barcode_new_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                BarCode_Measure.GetInstance.NewWindow(ref comboBox_barcode_winlist, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_barcode_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_barcode_winlist.Items.Count == 0) return;

                if (BarCode_Measure.GetInstance.DeleteWindow(ref comboBox_barcode_winlist, camera, regedit))
                {
                    //读取当前模板参数
                    updata_barcode_measure_parameter(true);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_barcode_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_barcode_winlist.SelectedIndex > 0) comboBox_barcode_winlist.SelectedIndex = comboBox_barcode_winlist.SelectedIndex - 1;

                updata_barcode_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_barcode_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_barcode_winlist.SelectedIndex < comboBox_barcode_winlist.Items.Count - 1) comboBox_barcode_winlist.SelectedIndex = comboBox_barcode_winlist.SelectedIndex + 1;

                updata_barcode_measure_parameter(true);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_barcode_winlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_barcode_measure_parameter(true);
        }

        private void button_barcode_roi_Click(object sender, EventArgs e)
        {
            if (!GlobalVariables.global_input_varible.program_exist)
            {
                MessageBox.Show("请先创建程序");
                return;
            }

            if (comboBox_barcode_winlist.Items.Count == 0)
            {
                MessageBox.Show("请先创建窗口!", "小提示");
                return;
            }

            if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
            {
                UIMessageBox.ShowError("请先创建检测区域!");
                return;
            }

            int WinNO = Convert.ToInt16(comboBox_barcode_winlist.Text);

            BarCode_Measure.GetInstance.SaveROI(CameraOperate.GetInstance._draw_roi_object, camera, regedit, WinNO);
            BarCode_Measure.GetInstance.write_roi_xlm(camera, regedit, WinNO.ToString());


        }

        private void button_barcode_test_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_barcode_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_barcode_winlist.Text);

                BarCode_Measure.GetInstance.local_barcode_parameter[camera].CheckImageProcess = Convert.ToInt16(checkBox_barcode_img_process.Checked);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].Mult = Convert.ToDouble(textBox_barcode_mult.Text);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].Add = Convert.ToDouble(textBox_barcode_add.Text);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].coordinate = comboBox_barcode_coordinate.SelectedIndex;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].io_select = comboBox_barcode_io_select.SelectedIndex;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].cut_img_apply = Convert.ToInt16(checkBox_cut_img.Checked);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].code_select = comboBox_barcode_select.SelectedIndex;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].barcode_type = comboBox_barcode_type.SelectedIndex;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].element_size_min = Convert.ToDouble(textBox_barcode_element_size_min.Text);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].element_size_max = Convert.ToDouble(textBox_barcode_element_size_max.Text);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].datamatrix_type = comboBox_datamatrix_type.SelectedIndex;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].polarity = comboBox_data_matrix_polarity.SelectedIndex;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].module_size_min = Convert.ToDouble(textBox_module_size_min.Text);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].module_size_max = Convert.ToDouble(textBox_module_size_max.Text);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].contrast_min = Convert.ToDouble(textBox_data_matrix_contrast_min.Text);
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].set_code_key = textBox_code_key.Text;
                BarCode_Measure.GetInstance.local_barcode_parameter[camera].judge_apply = Convert.ToInt16(checkBox_judge_apply.Checked);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "false");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], SettingWindow);

                BarCode_Measure.GetInstance.BarCodeDeetctMeasure(common_memory.GetInstance.template_img[img_memery], SettingWindow, null, ref BarCode_Measure.GetInstance.local_barcode_parameter[camera], null, false, false, 0, camera, regedit, WinNO);

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");

                textBox_read_code.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].read_code_key;


            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_barcode_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                if (comboBox_barcode_winlist.Items.Count == 0)
                {
                    MessageBox.Show("请先创建窗口!", "小提示");
                    return;
                }

                int WinNO = Convert.ToInt16(comboBox_barcode_winlist.Text);

                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].CheckImageProcess = Convert.ToInt16(checkBox_barcode_img_process.Checked);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].Mult = Convert.ToDouble(textBox_barcode_mult.Text);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].Add = Convert.ToDouble(textBox_barcode_add.Text);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].coordinate = comboBox_barcode_coordinate.SelectedIndex;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].io_select = comboBox_barcode_io_select.SelectedIndex;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].win_describe = textBox_barcode_winname.Text;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].color_img_memery = ParentFrom.comboBox_color_memery.SelectedIndex;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].cut_img_apply = Convert.ToInt16(checkBox_cut_img.Checked);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].code_select = comboBox_barcode_select.SelectedIndex;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].barcode_type = comboBox_barcode_type.SelectedIndex;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].element_size_min = Convert.ToDouble(textBox_barcode_element_size_min.Text);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].element_size_max = Convert.ToDouble(textBox_barcode_element_size_max.Text);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].datamatrix_type = comboBox_datamatrix_type.SelectedIndex;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].polarity = comboBox_data_matrix_polarity.SelectedIndex;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].module_size_min = Convert.ToDouble(textBox_module_size_min.Text);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].module_size_max = Convert.ToDouble(textBox_module_size_max.Text);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].contrast_min = Convert.ToDouble(textBox_data_matrix_contrast_min.Text);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].set_code_key = textBox_code_key.Text;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].read_code_key = textBox_read_code.Text;
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].judge_apply = Convert.ToInt16(checkBox_judge_apply.Checked);
                Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].judge_key_apply = Convert.ToInt16(checkBox_key_apply.Checked);

                BarCode_Measure.GetInstance.SavePara(camera, regedit, WinNO);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_barcode_select_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_barcode_select.SelectedIndex == 0)
                {
                    groupBox_barcode.Enabled = true;
                    groupBox_data_matrix.Enabled = false;
                }
                else
                {
                    groupBox_barcode.Enabled = false;
                    groupBox_data_matrix.Enabled = true;
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_barcode_mult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_barcode_mult.Text = ((double)trackBar_barcode_mult.Value / 10).ToString("0.0");

                    BarCodeParameter parameter = new BarCodeParameter();

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_barcode_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_barcode_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_barcode_add.Text);

                    BarCode_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, parameter, common_memory.GetInstance.HWindow_port);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_barcode_add_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_barcode_add.Text = trackBar_barcode_add.Value.ToString();


                    BarCodeParameter parameter = new BarCodeParameter();

                    parameter.CheckImageProcess = Convert.ToUInt16(checkBox_barcode_img_process.Checked);
                    parameter.Mult = Convert.ToDouble(textBox_barcode_mult.Text);
                    parameter.Add = Convert.ToDouble(textBox_barcode_add.Text);

                    BarCode_Measure.GetInstance.preview_scale_img(common_memory.GetInstance.template_img[img_memery], SettingWindow, parameter, common_memory.GetInstance.HWindow_port);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_barcode_mult_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_barcode_mult.Value = Convert.ToInt16(Convert.ToDouble(textBox_barcode_mult.Text) * 10);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_barcode_mult_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_barcode_mult_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_barcode_add_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_barcode_add_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void panel34_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox_barcode_add_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_barcode_add.Value = Convert.ToInt16(textBox_barcode_add.Text);
            }
            catch (System.Exception ex)
            {

            }
        }


        private void updata_barcode_measure_parameter(bool updata_img_memery)
        {
            try
            {
                int WinNO = 0;
                if (comboBox_barcode_winlist.Text != "") WinNO = Convert.ToInt16(comboBox_barcode_winlist.Text);

                BarCode_Measure.GetInstance.ReadPara(0, camera, regedit, WinNO);


                if(updata_img_memery)
                {

                    GlobalVariables.global_input_varible.img_memery = img_memery = ParentFrom.comboBox_color_memery.SelectedIndex = Memery_Operate.GetInstance.barcode_parameter[camera, regedit, WinNO].color_img_memery;

                    //显示内存图片
                    updata_regedit_img();
                }


                BarCode_Measure.GetInstance.ReadROI(ref CameraOperate.GetInstance._draw_roi_object, SettingWindow, 0, camera, regedit, WinNO, true);
                BarCode_Measure.GetInstance.read_roi_xlm(camera, regedit, WinNO.ToString());

                checkBox_barcode_img_process.Checked = Convert.ToBoolean(BarCode_Measure.GetInstance.local_barcode_parameter[camera].CheckImageProcess);
                textBox_barcode_mult.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].Mult.ToString();
                textBox_barcode_add.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].Add.ToString();
                comboBox_barcode_coordinate.SelectedIndex = BarCode_Measure.GetInstance.local_barcode_parameter[camera].coordinate;
                comboBox_barcode_io_select.SelectedIndex = BarCode_Measure.GetInstance.local_barcode_parameter[camera].io_select;
                textBox_barcode_winname.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].win_describe;
                checkBox_cut_img.Checked = Convert.ToBoolean(BarCode_Measure.GetInstance.local_barcode_parameter[camera].cut_img_apply);
                comboBox_barcode_select.SelectedIndex = BarCode_Measure.GetInstance.local_barcode_parameter[camera].code_select;
                comboBox_barcode_type.SelectedIndex = BarCode_Measure.GetInstance.local_barcode_parameter[camera].barcode_type;
                textBox_barcode_element_size_min.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].element_size_min.ToString();
                textBox_barcode_element_size_max.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].element_size_max.ToString();
                comboBox_datamatrix_type.SelectedIndex = BarCode_Measure.GetInstance.local_barcode_parameter[camera].datamatrix_type;
                comboBox_data_matrix_polarity.SelectedIndex = BarCode_Measure.GetInstance.local_barcode_parameter[camera].polarity;
                textBox_module_size_min.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].module_size_min.ToString();
                textBox_module_size_max.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].module_size_max.ToString();
                textBox_data_matrix_contrast_min.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].contrast_min.ToString();
                textBox_read_code.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].read_code_key;
                textBox_code_key.Text = BarCode_Measure.GetInstance.local_barcode_parameter[camera].set_code_key;
                checkBox_judge_apply.Checked= Convert.ToBoolean(BarCode_Measure.GetInstance.local_barcode_parameter[camera].judge_apply);
                checkBox_key_apply.Checked = Convert.ToBoolean(BarCode_Measure.GetInstance.local_barcode_parameter[camera].judge_key_apply);

                if (comboBox_barcode_select.SelectedIndex == 0)
                {
                    groupBox_barcode.Enabled = true;
                    groupBox_data_matrix.Enabled = false;
                }
                else
                {
                    groupBox_barcode.Enabled = false;
                    groupBox_data_matrix.Enabled = true;
                }

                HOperatorSet.FlushBuffer(SettingWindow);
                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
