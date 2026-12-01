using ChoiceTech.Halcon.Control;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using vision.Data;
using vision.Service;
using vision.Utils;

namespace vision.View.FORM_SET
{
    public partial class Form_motion : Form
    {
        Form_set ParentFrom = null;//主窗体

        int img_memery, camera, regedit;
        HTuple SettingWindow = null;
        HWindow_Final hWindowControl_set = null;

        CAMERA_PARAMETER parameter = new CAMERA_PARAMETER();

        public Form_motion(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);

            SettingWindow = common_memory.GetInstance.SettingWindow;
            hWindowControl_set = common_memory.GetInstance.HWindow_port;

            for (int i = 0; i < 4; i++) comboBox_axis_select.Items.Add("轴" + i.ToString());
            comboBox_axis_select.SelectedIndex = 0;

            timer1.Interval = 10;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            textBox_axis0.Text = communication.GetInstance.axis_position[0].ToString();
            textBox_axis1.Text = communication.GetInstance.axis_position[1].ToString();
            textBox_axis2.Text = communication.GetInstance.axis_position[2].ToString();
            textBox_axis3.Text = communication.GetInstance.axis_position[3].ToString();

            lbLed_axis_origin0.LedColor = communication.GetInstance.axis_status[0, 4] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_origin1.LedColor = communication.GetInstance.axis_status[1, 4] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_origin2.LedColor = communication.GetInstance.axis_status[2, 4] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_origin3.LedColor = communication.GetInstance.axis_status[3, 4] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_p1.LedColor = communication.GetInstance.axis_status[0, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_p2.LedColor = communication.GetInstance.axis_status[1, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_p3.LedColor = communication.GetInstance.axis_status[2, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_p4.LedColor = communication.GetInstance.axis_status[3, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_r1.LedColor = communication.GetInstance.axis_status[0, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_r2.LedColor = communication.GetInstance.axis_status[1, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_r3.LedColor = communication.GetInstance.axis_status[2, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_axis_el_r4.LedColor = communication.GetInstance.axis_status[3, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);

            lbLed_in0.LedColor = communication.GetInstance.io_in[0] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in1.LedColor = communication.GetInstance.io_in[1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in2.LedColor = communication.GetInstance.io_in[2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in3.LedColor = communication.GetInstance.io_in[3] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in4.LedColor = communication.GetInstance.io_in[4] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in5.LedColor = communication.GetInstance.io_in[5] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in6.LedColor = communication.GetInstance.io_in[6] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in7.LedColor = communication.GetInstance.io_in[7] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in8.LedColor = communication.GetInstance.io_in[8] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in9.LedColor = communication.GetInstance.io_in[9] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in10.LedColor = communication.GetInstance.io_in[10] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in11.LedColor = communication.GetInstance.io_in[11] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in12.LedColor = communication.GetInstance.io_in[12] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in13.LedColor = communication.GetInstance.io_in[13] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in14.LedColor = communication.GetInstance.io_in[14] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in15.LedColor = communication.GetInstance.io_in[15] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);

            lbLed_l_limit1.LedColor = communication.GetInstance.axis_status[0, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_l_limit2.LedColor = communication.GetInstance.axis_status[1, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_l_limit3.LedColor = communication.GetInstance.axis_status[2, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_l_limit4.LedColor = communication.GetInstance.axis_status[3, 1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_origin_limit1.LedColor = communication.GetInstance.axis_status[0, 0] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_origin_limit2.LedColor = communication.GetInstance.axis_status[1, 0] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_origin_limit3.LedColor = communication.GetInstance.axis_status[2, 0] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_origin_limit4.LedColor = communication.GetInstance.axis_status[3, 0] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_u_limit1.LedColor = communication.GetInstance.axis_status[0, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_u_limit2.LedColor = communication.GetInstance.axis_status[1, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_u_limit3.LedColor = communication.GetInstance.axis_status[2, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_u_limit4.LedColor = communication.GetInstance.axis_status[3, 2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
        }

        private void checkBox_out0_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[0] = checkBox_out0.Checked;
        }

        private void checkBox_out1_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[1] = checkBox_out1.Checked;
        }

        private void checkBox_out2_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[2] = checkBox_out2.Checked;
        }

        private void checkBox_out3_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[3] = checkBox_out3.Checked;
        }

        private void checkBox_out4_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[4] = checkBox_out4.Checked;
        }

        private void checkBox_out5_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[5] = checkBox_out5.Checked;
        }

        private void checkBox_out6_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[6] = checkBox_out6.Checked;
        }

        private void checkBox_out7_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[7] = checkBox_out7.Checked;
        }

        private void checkBox_out8_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[8] = checkBox_out8.Checked;
        }

        private void checkBox_out9_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[9] = checkBox_out9.Checked;
        }

        private void checkBox_out10_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[10] = checkBox_out10.Checked;
        }

        private void checkBox_out11_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[11] = checkBox_out11.Checked;
        }

        private void checkBox_out12_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[12] = checkBox_out12.Checked;
        }

        private void checkBox_out13_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[13] = checkBox_out13.Checked;
        }

        private void checkBox_out14_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[14] = checkBox_out14.Checked;
        }

        private void checkBox_out15_CheckedChanged(object sender, EventArgs e)
        {
            communication.GetInstance.in_out_state[15] = checkBox_out15.Checked;
        }

        private void button_io_para_save_Click(object sender, EventArgs e)
        {
            try
            {
                int axis = comboBox_axis_select.SelectedIndex;



                Memery_Operate.GetInstance.motion_parameter[axis].axis_scale = Convert.ToDouble(textBox_axis_scale.Text);
                Memery_Operate.GetInstance.motion_parameter[axis].init_speed = Convert.ToDouble(textBox_move_low_speed.Text);
                Memery_Operate.GetInstance.motion_parameter[axis].run_speed = Convert.ToDouble(textBox_move_high_speed.Text);
                Memery_Operate.GetInstance.motion_parameter[axis].acc = Convert.ToDouble(textBox_move_acc.Text);
                Memery_Operate.GetInstance.motion_parameter[axis].dec = Convert.ToDouble(textBox_move_dec.Text);
                Memery_Operate.GetInstance.motion_parameter[axis].snap_dist = Convert.ToDouble(textBox_snap_dist.Text);
                Memery_Operate.GetInstance.motion_parameter[axis].standby = Convert.ToDouble(textBox_standby.Text);

                motion_control.GetInstance.save_parameter(axis);



            }
            catch (Exception)
            {

            }
        }

        private void comboBox_axis_select_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_configure_parameter();
        }

        private void button_stop_Click(object sender, EventArgs e)
        {
            ushort axis = (ushort)comboBox_axis_select.SelectedIndex;

            motion_control.GetInstance.axis_stop(axis);
        }

        private void button_jog_p_MouseDown(object sender, MouseEventArgs e)
        {
            ushort axis = (ushort)comboBox_axis_select.SelectedIndex;

            motion_control.GetInstance.local_motion_parameter[axis].axis_scale = Convert.ToDouble(textBox_axis_scale.Text);
            motion_control.GetInstance.local_motion_parameter[axis].init_speed = Convert.ToDouble(textBox_move_low_speed.Text);
            motion_control.GetInstance.local_motion_parameter[axis].run_speed = Convert.ToDouble(textBox_move_high_speed.Text);
            motion_control.GetInstance.local_motion_parameter[axis].acc = Convert.ToDouble(textBox_move_acc.Text);
            motion_control.GetInstance.local_motion_parameter[axis].dec = Convert.ToDouble(textBox_move_dec.Text);

            motion_control.GetInstance.run_jog((ushort)(axis + 1), motion_control.GetInstance.local_motion_parameter[axis], 1);
        }

        private void button_jog_p_MouseUp(object sender, MouseEventArgs e)
        {
            ushort axis = (ushort)(comboBox_axis_select.SelectedIndex + 1);
            motion_control.GetInstance.axis_stop(axis);
        }

        private void button_jog_r_MouseUp(object sender, MouseEventArgs e)
        {
            ushort axis = (ushort)(comboBox_axis_select.SelectedIndex + 1);
            motion_control.GetInstance.axis_stop(axis);
        }

        private void button_jog_r_MouseDown(object sender, MouseEventArgs e)
        {
            ushort axis = (ushort)comboBox_axis_select.SelectedIndex;

            motion_control.GetInstance.local_motion_parameter[axis].axis_scale = Convert.ToDouble(textBox_axis_scale.Text);
            motion_control.GetInstance.local_motion_parameter[axis].init_speed = Convert.ToDouble(textBox_move_low_speed.Text);
            motion_control.GetInstance.local_motion_parameter[axis].run_speed = Convert.ToDouble(textBox_move_high_speed.Text);
            motion_control.GetInstance.local_motion_parameter[axis].acc = Convert.ToDouble(textBox_move_acc.Text);
            motion_control.GetInstance.local_motion_parameter[axis].dec = Convert.ToDouble(textBox_move_dec.Text);

            motion_control.GetInstance.run_jog((ushort)(axis + 1), motion_control.GetInstance.local_motion_parameter[axis], -1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text.Contains("摄像模式开"))
            {
                button1.Text = "摄像模式关";
                button1.BackColor = Color.White;

                //关闭摄像模式
                CameraOperate.GetInstance.b_grabing = false;
                timer_grab.Stop();

            }
            else
            {
                button1.Text = "摄像模式开";
                button1.BackColor = Color.FromArgb(0, 255, 0);

                //打开摄像模式
                CameraOperate.GetInstance.b_grabing = true;
                timer_grab.Interval = 100;
                timer_grab.Start();
            }
        }

        private void timer_grab_Tick(object sender, EventArgs e)
        {
            try
            {
                CameraOperate.GetInstance.Set_CamShutter(parameter, camera);
                CameraOperate.GetInstance.set_trigger(camera);

            }
            catch (Exception ex)
            {

            }
        }

        private void updata_io_state()
        {
            checkBox_out0.Checked = communication.GetInstance.in_out_state[0];
            checkBox_out1.Checked = communication.GetInstance.in_out_state[1];
            checkBox_out2.Checked = communication.GetInstance.in_out_state[2];
            checkBox_out3.Checked = communication.GetInstance.in_out_state[3];
            checkBox_out4.Checked = communication.GetInstance.in_out_state[4];
            checkBox_out5.Checked = communication.GetInstance.in_out_state[5];
            checkBox_out6.Checked = communication.GetInstance.in_out_state[6];
            checkBox_out7.Checked = communication.GetInstance.in_out_state[7];
            checkBox_out8.Checked = communication.GetInstance.in_out_state[8];
            checkBox_out9.Checked = communication.GetInstance.in_out_state[9];
            checkBox_out10.Checked = communication.GetInstance.in_out_state[10];
            checkBox_out11.Checked = communication.GetInstance.in_out_state[11];
            checkBox_out12.Checked = communication.GetInstance.in_out_state[12];
            checkBox_out13.Checked = communication.GetInstance.in_out_state[13];
            checkBox_out14.Checked = communication.GetInstance.in_out_state[14];
            checkBox_out15.Checked = communication.GetInstance.in_out_state[15];
        }
        private void updata_parameter(int tool_code)
        {
            try
            {
                //获取变量数据
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;

                if (tool_code != (int)Memery_Operate.TOOL_NAME.motion) return;

                //读取模板匹配参数
                updata_io_state();
                get_cam_parameter();
                updata_configure_parameter();

            }
            catch (Exception)
            {

            }
        }

        private void button_origin_Click(object sender, EventArgs e)
        {
            motion_control.GetInstance.b_hmove = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (button2.Text.Contains("使能开"))
            {
                button2.Text = "使能关";
                button2.BackColor = Color.White;

                //motion_control.GetInstance.Svon(1, 1);

                communication.GetInstance.in_out_state[1] = false;
            }
            else
            {
                button2.Text = "使能开";
                button2.BackColor = Color.FromArgb(0, 255, 0);

                //motion_control.GetInstance.Svon(1, 0);

                communication.GetInstance.in_out_state[1] = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            motion_control.GetInstance.run_move(1, -1);
        }

        private void get_cam_parameter()
        {
            parameter.shutter = CameraOperate.GetInstance.camera_parameter[camera, regedit].shutter;
            parameter.gain = CameraOperate.GetInstance.camera_parameter[camera, regedit].gain;
        }

        private void updata_configure_parameter()
        {
            int axis = comboBox_axis_select.SelectedIndex;

            motion_control.GetInstance.read_parameter(axis);
            motion_control.GetInstance.read_motion_position();

            textBox_axis_scale.Text = motion_control.GetInstance.local_motion_parameter[axis].axis_scale.ToString();
            textBox_move_low_speed.Text = motion_control.GetInstance.local_motion_parameter[axis].init_speed.ToString();
            textBox_move_high_speed.Text = motion_control.GetInstance.local_motion_parameter[axis].run_speed.ToString();
            textBox_move_acc.Text = motion_control.GetInstance.local_motion_parameter[axis].acc.ToString();
            textBox_move_dec.Text = motion_control.GetInstance.local_motion_parameter[axis].dec.ToString();
            textBox_snap_dist.Text = motion_control.GetInstance.local_motion_parameter[axis].snap_dist.ToString();
            textBox_standby.Text = motion_control.GetInstance.local_motion_parameter[axis].standby.ToString();
        }
    }
}
