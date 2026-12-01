using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using vision.Service;
using vision.Utils;

namespace vision.View.FORM_SET
{
    public partial class Form_io_monitor : Form
    {
        public Form_io_monitor()
        {
            InitializeComponent();
        }

        private void Form_io_monitor_Load(object sender, EventArgs e)
        {
            timer1.Interval = 1;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (IOperate.GetInstance.io_parameter[0].io_apply == 0) return;

            lbLed_in0.LedColor = communication.GetInstance.io_in[0] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in1.LedColor = communication.GetInstance.io_in[1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_in2.LedColor = communication.GetInstance.io_in[2] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);

            lbLed_out1.LedColor = auto_run.GetInstance.b_points_work ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_out2.LedColor = communication.GetInstance.in_out_state[1] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_run.LedColor = communication.GetInstance.axis_status[0, 3] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);
            lbLed_cylinder.LedColor = communication.GetInstance.in_out_state[0] ? Color.FromArgb(0, 255, 0) : Color.FromArgb(128, 128, 128);

            label_encoder.Text = communication.GetInstance.axis_position[0].ToString();
            label_speed.Text = GlobalVariables.s_speed;

            label6.Text ="运动控制扫描:" +communication.GetInstance.excute_time.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                motion_control.GetInstance.reset_encoder(1);
            }
            catch (Exception)
            {

            }
        }
        private bool _suppressCheckedChanged = false;   // 防止强制恢复勾选时触发递归

        private void checkBox_ingore_CheckedChanged(object sender, EventArgs e)
        {
            // 防止强制改回勾选时再次进入这个事件
            if (_suppressCheckedChanged) return;

            if (checkBox_ingore.Checked)
            {
               
                Form_verification frmVerify = new Form_verification();
                frmVerify.ShowDialog();   

                if (!frmVerify.Passed)
                {
                    _suppressCheckedChanged = true;
                    checkBox_ingore.Checked = false; 
                    _suppressCheckedChanged = false;

                    MessageBox.Show("操作已取消，勾选已恢复！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;  
                }
              
            }

            GlobalVariables.ingore_point = checkBox_ingore.Checked;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (auto_run.GetInstance.ThreadRunning)
            {
                MessageBox.Show("自动运行中,无法测试...");
                return;
            }
            if (auto_run.GetInstance.b_points_busy)
            {
                MessageBox.Show("打点忙碌中,请稍后...");
                return;
            }

            auto_run.GetInstance.b_points_work = true;

        }
    }
}
