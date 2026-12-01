using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;
using vision.Data;

namespace vision.FORM_SET
{
    public partial class Form_camera : Form
    {
        Form_set ParentFrom = null;//主窗体

        bool b_mouse_press;
        int img_memery, camera, regedit;

        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        public Form_camera(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);
            this.ParentFrom.send_updata_img_memery_event += new SendEvenHandle_updata_image_memery(updata_img_memery);
        }

        private void Form_camera_Load(object sender, EventArgs e)
        {
            init();
        }

        private void init()
        {
            try
            {
                SettingWindow = common_memory.GetInstance.SettingWindow;
                hWindowControl_set = common_memory.GetInstance.HWindow_port;

                timer_grab.Interval = 10;

            }
            catch (Exception ex)
            {

            }

        }

        private void updata_regedit_img()
        {
            try
            {
                CameraOperate.GetInstance.display_template_img(SettingWindow, camera, regedit, img_memery, hWindowControl_set);
            }
            catch (Exception ex)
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
                img_memery = GlobalVariables.global_input_varible.img_memery;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.camera)
                {
                    timer_grab.Stop();
                    button_snap.Enabled = true;
                    button_save_img.Enabled = true;
                    button_save_para.Enabled = true;
                    button_cam_real.BackColor = Color.Silver;
                    button_cam_once.BackColor = Color.FromArgb(0, 255, 0);
                    button_cam_once.Enabled = false;
                    button_cam_real.Enabled = true;

                    CameraOperate.GetInstance.b_grabing = false;
                    return;
                }

                //读取注册图片
                updata_regedit_img();

                //读取参数信息
                updata_control();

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

                if (tool_code != (int)Memery_Operate.TOOL_NAME.camera) return;

                updata_regedit_img();
            }
            catch (Exception)
            {


            }
        }

        private void button_cam_once_Click(object sender, EventArgs e)
        {
            try
            {
                timer_grab.Stop();
                button_snap.Enabled = true;
                button_save_img.Enabled = true;
                button_save_para.Enabled = true;

                button_cam_real.BackColor = Color.Silver;
                button_cam_once.BackColor = Color.FromArgb(0, 255, 0);

                CameraOperate.GetInstance.b_grabing = false;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            button_cam_once.Enabled = false;
            button_cam_real.Enabled = true;
        }

        private void button_cam_real_Click(object sender, EventArgs e)
        {
            try
            {
                timer_grab.Start();
                button_snap.Enabled = false;
                button_save_img.Enabled = false;
                button_save_para.Enabled = false;

                button_cam_real.BackColor = Color.FromArgb(0, 255, 0);
                button_cam_once.BackColor = Color.Silver;

                CameraOperate.GetInstance.b_grabing = true;


            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

            button_cam_once.Enabled = true;
            button_cam_real.Enabled = false;
        }

        private void button_save_para_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }
                CameraOperate.GetInstance.camera_parameter[camera, regedit].shutter = Convert.ToDouble(textBox_shutter.Text);
                CameraOperate.GetInstance.camera_parameter[camera, regedit].gain = Convert.ToDouble(textBox_gain.Text);
                CameraOperate.GetInstance.camera_parameter[camera, regedit].ImageRotate = Convert.ToDouble(textBox_offset_rotato.Text);
                CameraOperate.GetInstance.camera_parameter[camera, regedit].DelayTime = Convert.ToInt32(textBox_trigger_delay.Text);

                CameraOperate.GetInstance.SaveCamParameter(camera, regedit);

               

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_load_img_Click(object sender, EventArgs e)
        {
            try
            {
                common_memory.GetInstance.template_img[0].Dispose();
                HOperatorSet.CopyObj(common_memory.GetInstance.run_img[camera][regedit][0], out common_memory.GetInstance.template_img[0], 1, -1);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");  //close display
                HOperatorSet.ClearWindow(SettingWindow);
                hWindowControl_set.var_add_image(common_memory.GetInstance.template_img[0]);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_scale_9_point_Click(object sender, EventArgs e)
        {
            try
            {
                Form_scale_9_point from = new Form_scale_9_point();
                from.ShowDialog();

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_scale_calculate_Click(object sender, EventArgs e)
        {
            try
            {
                CAMERA_SCALE_INFORMATION parameter = new CAMERA_SCALE_INFORMATION();

                if (!ROI_Control.GetInstance.roi_exist(ref CameraOperate.GetInstance._draw_roi_object))
                {
                    UIMessageBox.ShowError("请先创建检测区域!");
                    return;
                }

                HTuple roi_data = ROI_Control.GetInstance.get_roi_data();
                ROI_Control.GetInstance.style = ROI_Control.GetInstance.get_roi_shape(0);

                if (ROI_Control.GetInstance.style == 1) //rect2
                {
                    //ROI参数加载
                    parameter.Rectangle2_Row = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Row = roi_data.TupleSelect(0);
                    parameter.Rectangle2_Column = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Column = roi_data.TupleSelect(1);
                    parameter.Rectangle2_Phi = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Phi = roi_data.TupleSelect(2);
                    parameter.Rectangle2_Length1 = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Length1 = roi_data.TupleSelect(3);
                    parameter.Rectangle2_Length2 = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Length2 = roi_data.TupleSelect(4);
                }

                double local_dist = 0;

                CameraOperate.GetInstance.save_scale_roi_parameter(CameraOperate.GetInstance._draw_roi_object, camera);

                //计算
                parameter.edge_strength = trackBar_scale_edge_strength.Value;
                parameter.detect_pixel_x = Convert.ToDouble(textBox_x_detect_pixel.Text);
                parameter.detect_pixel_y = Convert.ToDouble(textBox_y_detect_pixel.Text);
                parameter.stand_x = Convert.ToDouble(textBox_stand_x.Text);
                parameter.stand_y = Convert.ToDouble(textBox_stand_y.Text);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], SettingWindow);
                local_dist = CameraOperate.GetInstance.edge_calculate_scale(common_memory.GetInstance.template_img[img_memery], SettingWindow, ref parameter, camera);

                if (radioButton_x_scale_apply.Checked)
                {
                    textBox_x_detect_pixel.Text = local_dist.ToString("0.00");

                    parameter.x_scale_data = parameter.stand_x / local_dist;
                    textBox_x_scale.Text = parameter.x_scale_data.ToString("0.0000000");
                }

                if (radioButton_y_scale_apply.Checked)
                {
                    textBox_y_detect_pixel.Text = local_dist.ToString("0.00");

                    parameter.y_scale_data = parameter.stand_y / local_dist;
                    textBox_y_scale.Text = parameter.y_scale_data.ToString("0.0000000");
                }


            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_scale_save_Click(object sender, EventArgs e)
        {
            try
            {

                //保存标定参数
                if (radioButton_scale_easy.Checked) CameraOperate.GetInstance.camera_attributes[camera].scale_algorithm = 0;
                else CameraOperate.GetInstance.camera_attributes[camera].scale_algorithm = 1;

                CameraOperate.GetInstance.camera_attributes[camera].edge_strength = trackBar_scale_edge_strength.Value;
                CameraOperate.GetInstance.camera_attributes[camera].detect_pixel_x = Convert.ToDouble(textBox_x_detect_pixel.Text);
                CameraOperate.GetInstance.camera_attributes[camera].detect_pixel_y = Convert.ToDouble(textBox_y_detect_pixel.Text);
                CameraOperate.GetInstance.camera_attributes[camera].stand_x = Convert.ToDouble(textBox_stand_x.Text);
                CameraOperate.GetInstance.camera_attributes[camera].stand_y = Convert.ToDouble(textBox_stand_y.Text);
                CameraOperate.GetInstance.camera_attributes[camera].x_scale_data = Convert.ToDouble(textBox_x_scale.Text);
                CameraOperate.GetInstance.camera_attributes[camera].y_scale_data = Convert.ToDouble(textBox_y_scale.Text);

                CameraOperate.GetInstance.save_scale_information(camera);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_scale_edge_strength_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_scale_edge_strength_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_scale_edge_strength_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_scale_edge_strength.Text = trackBar_scale_edge_strength.Value.ToString();

                    button_scale_calculate_Click(this, null);

                }

       ;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_scale_edge_strength_TextChanged(object sender, EventArgs e)
        {
            try
            {
                trackBar_scale_edge_strength.Value = Convert.ToInt16(textBox_scale_edge_strength.Text);
            }
            catch (Exception)
            {

            }
        }

        private void button_save_img_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("请先创建程序");
                    return;
                }

                CameraOperate.GetInstance.SaveRegisterImage(common_memory.GetInstance.template_img[0], camera, regedit);

                button_save_para_Click(this, null);

                common_memory.GetInstance.load_img_memery(GlobalVariables.global_input_varible.program_no, camera, regedit);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void timer_grab_Tick(object sender, EventArgs e)
        {
            try
            {
                HTuple img_width, img_height;

                CAMERA_PARAMETER parameter = new CAMERA_PARAMETER();

                parameter.shutter = Convert.ToDouble(textBox_shutter.Text);
                parameter.gain = Convert.ToDouble(textBox_gain.Text);
                parameter.ImageRotate = Convert.ToDouble(textBox_offset_rotato.Text);

                CameraOperate.GetInstance.Set_CamShutter(parameter, camera);

                CameraOperate.GetInstance.set_trigger(camera);

                /*CameraOperate.GetInstance.GrabImage(ref common_memory.GetInstance.template_img[0], 1, camera, parameter.ImageRotate);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");  //close display
                hWindowControl_set.var_add_image(common_memory.GetInstance.template_img[0]);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);

                if (checkBox_display_line.Checked)
                {
                    HOperatorSet.GetImageSize(common_memory.GetInstance.template_img[0], out img_width, out img_height);

                    HOperatorSet.SetColor(SettingWindow, "red");
                    HOperatorSet.DispLine(SettingWindow, img_height / 2, 0, img_height / 2, img_width);
                    HOperatorSet.DispLine(SettingWindow, 0, img_width / 2, img_height, img_width / 2);
                }*/
            }
            catch (Exception ex)
            {

            }

        }

        private void 载入图片ToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            try
            {
                common_memory.GetInstance.load_img_file(camera,regedit, true);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");  //close display
                hWindowControl_set.var_add_image(common_memory.GetInstance.template_img[0]);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);


            }
            catch (Exception)
            {

            }
        }
        private void button_snap_Click(object sender, EventArgs e)
        {
            try
            {
                HTuple img_width, img_height;

                CAMERA_PARAMETER parameter = new CAMERA_PARAMETER();

                parameter.shutter = Convert.ToDouble(textBox_shutter.Text);
                parameter.gain = Convert.ToDouble(textBox_gain.Text);
                parameter.ImageRotate = Convert.ToDouble(textBox_offset_rotato.Text);

                CameraOperate.GetInstance.Set_CamShutter(parameter, camera);

                CameraOperate.GetInstance.set_trigger(camera);

                /*CameraOperate.GetInstance.GrabImage(ref common_memory.GetInstance.template_img[0], 0, camera, parameter.ImageRotate);

                HOperatorSet.SetWindowParam(SettingWindow, "flush", "true");  //close display
                HOperatorSet.ClearWindow(SettingWindow);
                hWindowControl_set.var_add_image(common_memory.GetInstance.template_img[0]);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], SettingWindow);

                if (checkBox_display_line.Checked)
                {
                    HOperatorSet.GetImageSize(common_memory.GetInstance.template_img[0], out img_width, out img_height);

                    HOperatorSet.SetColor(SettingWindow, "red");
                    HOperatorSet.DispLine(SettingWindow, img_height / 2, 0, img_height / 2, img_width);
                    HOperatorSet.DispLine(SettingWindow, 0, img_width / 2, img_height, img_width / 2);
                }*/

            }
            catch (System.Exception ex)
            {
                //timer_camera.Stop();
                //MessageBox.Show(ex.Message);
            }
        }

        private void updata_control()
        {
            textBox_shutter.Text = CameraOperate.GetInstance.camera_parameter[camera, regedit].shutter.ToString();
            textBox_gain.Text = CameraOperate.GetInstance.camera_parameter[camera, regedit].gain.ToString();
            textBox_trigger_delay.Text = CameraOperate.GetInstance.camera_parameter[camera, regedit].DelayTime.ToString();
            textBox_offset_rotato.Text = CameraOperate.GetInstance.camera_parameter[camera, regedit].ImageRotate.ToString();

            if (CameraOperate.GetInstance.camera_attributes[camera].scale_algorithm == 0)
            {
                radioButton_scale_easy.Checked = true;
                radioButton_scale_9_point.Checked = false;
            }
            else
            {
                radioButton_scale_easy.Checked = false;
                radioButton_scale_9_point.Checked = true;
            }

            textBox_scale_edge_strength.Text = CameraOperate.GetInstance.camera_attributes[camera].edge_strength.ToString();
            textBox_x_detect_pixel.Text = CameraOperate.GetInstance.camera_attributes[camera].detect_pixel_x.ToString();
            textBox_y_detect_pixel.Text = CameraOperate.GetInstance.camera_attributes[camera].detect_pixel_y.ToString();
            textBox_stand_x.Text = CameraOperate.GetInstance.camera_attributes[camera].stand_x.ToString();
            textBox_stand_y.Text = CameraOperate.GetInstance.camera_attributes[camera].stand_y.ToString();
            textBox_x_scale.Text = CameraOperate.GetInstance.camera_attributes[camera].x_scale_data.ToString();
            textBox_y_scale.Text = CameraOperate.GetInstance.camera_attributes[camera].y_scale_data.ToString();

            CameraOperate.GetInstance._draw_roi_object = CameraOperate.GetInstance.camera_attributes[camera].ROI;
            CameraOperate.GetInstance.rect2_Row = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Row;
            CameraOperate.GetInstance.rect2_Column = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Column;
            CameraOperate.GetInstance.rect2_Phi = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Phi;
            CameraOperate.GetInstance.rect2_Length1 = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Length1;
            CameraOperate.GetInstance.rect2_Length2 = CameraOperate.GetInstance.camera_attributes[camera].Rectangle2_Length2;

            //HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], SettingWindow);
            //HOperatorSet.SetColor(SettingWindow, "green");
            //HOperatorSet.DispObj(CameraOperate.GetInstance._draw_roi_object, SettingWindow);

        }
    }
}
