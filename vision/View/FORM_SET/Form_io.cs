using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;
using vision.Service;

namespace vision.FORM_SET
{
    public partial class Form_io : Form
    {
        Form_set ParentFrom = null;//主窗体

        int ethernet_io_win;   //以太网配置配方
        int rs232_io_win;      //232配置配方
        int io_win;            //IO配置配方

        public Form_io(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_updata_parameter_event += new SendEvenHandle_updata_parameter(updata_parameter);

            for (int i = 0; i < Memery_Operate.define_camera_no; i++) comboBox_io_cam_select.Items.Add("相机" + (i + 1).ToString());
            comboBox_io_cam_select.SelectedIndex = 0;

            comboBox_io_control_mode.Items.Add("合并输出");
            comboBox_io_control_mode.Items.Add("各相机输出");
            comboBox_io_control_mode.Items.Add("各窗口输出");

            comboBox_io_type.Items.Add("雷塞IO");
            comboBox_io_type.Items.Add("研华IO");
            comboBox_io_type.Items.Add("AC6652B");
            comboBox_io_type.Items.Add("运动控制卡");
            comboBox_io_type.Items.Add("雷赛ENC7480");

            comboBox_motion_type.Items.Add("MPC08D");
            comboBox_motion_type.Items.Add("MPC2860");

            comboBox_232_protocol.Items.Add("无协议");
            comboBox_232_protocol.Items.Add("串口IO");
            comboBox_232_protocol.Items.Add("三菱FX");
            comboBox_232_protocol.Items.Add("台达PLC");
            comboBox_232_protocol.Items.Add("海康GPIO");
            comboBox_232_protocol.Items.Add("Modbus");

            comboBox_ethernet_protocol.Items.Add("无协议");
            comboBox_ethernet_protocol.Items.Add("Modbus主站");
            comboBox_ethernet_protocol.Items.Add("Modbus从站");
            comboBox_ethernet_protocol.Items.Add("FINS UDP");
            comboBox_ethernet_protocol.Items.Add("FINS TCP");
            comboBox_ethernet_protocol.Items.Add("基恩士PLC");
            comboBox_ethernet_protocol.Items.Add("三菱MC");
            comboBox_ethernet_protocol.Items.Add("安川机器人");
            comboBox_ethernet_protocol.Items.Add("西门子S7");

            comboBox_signal_type.Items.Add("开关量");
            comboBox_signal_type.Items.Add("脉冲");

            for (int i = 1; i < 33; i++)
            {
                comboBox_trigger_source.Items.Add("输入" + i.ToString());
                comboBox_io_ready_source.Items.Add("输出" + i.ToString());
                comboBox_io_ok_source.Items.Add("输出" + i.ToString());
                comboBox_io_ng_source.Items.Add("输出" + i.ToString());
                comboBox_io_eoc_source.Items.Add("输出" + i.ToString());
                comboBox_pro_list.Items.Add("输入" + i.ToString());
                comboBox_io_comm_port.Items.Add("COM" + i.ToString());

            }

            comboBox_io_comm_baud_rate.Items.Add("300");
            comboBox_io_comm_baud_rate.Items.Add("600");
            comboBox_io_comm_baud_rate.Items.Add("1200");
            comboBox_io_comm_baud_rate.Items.Add("2400");
            comboBox_io_comm_baud_rate.Items.Add("4800");
            comboBox_io_comm_baud_rate.Items.Add("9600");
            comboBox_io_comm_baud_rate.Items.Add("19200");
            comboBox_io_comm_baud_rate.Items.Add("38400");
            comboBox_io_comm_baud_rate.Items.Add("43000");
            comboBox_io_comm_baud_rate.Items.Add("56000");
            comboBox_io_comm_baud_rate.Items.Add("57600");
            comboBox_io_comm_baud_rate.Items.Add("115200");
            comboBox_io_comm_parity_bit.Items.Add("None");
            comboBox_io_comm_parity_bit.Items.Add("奇校验");
            comboBox_io_comm_parity_bit.Items.Add("偶校验");
            comboBox_io_comm_data_bit.Items.Add("6位");
            comboBox_io_comm_data_bit.Items.Add("7位");
            comboBox_io_comm_data_bit.Items.Add("8位");
            comboBox_io_comm_stop_bit.Items.Add("1位");
            comboBox_io_comm_stop_bit.Items.Add("1.5位");
            comboBox_io_comm_stop_bit.Items.Add("2位");
            comboBox_ethernet_mode.Items.Add("客户端");
            comboBox_ethernet_mode.Items.Add("服务器");

            comboBox_ethernet_protocol_type.Items.Add("MC ASCII");
            comboBox_ethernet_protocol_type.Items.Add("MC 二进制");
            comboBox_ethernet_protocol_type.Items.Add("A-1E ASCII");
            comboBox_ethernet_protocol_type.Items.Add("A-1E 二进制");
            //comboBox_ethernet_protocol_type.Items.Add("Nano");

            timer1.Interval = 10;
            timer1.Start();

            io_win = ethernet_io_win = rs232_io_win = 0;
            button_io_ethernet_p1.BackColor = Color.FromArgb(0, 255, 0);
        }


        private void updata_parameter(int tool_code)
        {
            try
            {
                if (tool_code != (int)Memery_Operate.TOOL_NAME.io) return;

                //读取模板匹配参数
                updata_io_parameter();

            }
            catch (Exception)
            {


            }
        }

        private void updata_io_parameter()
        {
            try
            {
                int cam_select = comboBox_io_cam_select.SelectedIndex;

                checkBox_io_board_apply.Checked = Convert.ToBoolean(IOperate.GetInstance.io_parameter[io_win].io_apply);
                comboBox_io_type.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].io_type;
                comboBox_motion_type.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].motion_type;
                comboBox_signal_type.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].signal_type;
                textBox_io_pulse_width.Text = IOperate.GetInstance.io_parameter[io_win].pulse_width.ToString();

                comboBox_io_control_mode.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].io_control_mode;
                comboBox_io_ready_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].ready_source;
                comboBox_pro_list.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].pro_source;

                comboBox_trigger_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].trigger_source[cam_select];
                comboBox_io_ok_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].ok_source[cam_select];
                comboBox_io_ng_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].ng_source[cam_select];
                comboBox_io_eoc_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].eoc_source[cam_select];

                checkBox_io_rs232_apply.Checked = Convert.ToBoolean(IOperate.GetInstance.io_parameter[rs232_io_win].rs232_apply);
                comboBox_232_protocol.SelectedIndex = IOperate.GetInstance.io_parameter[rs232_io_win].comm_protocol;
                comboBox_io_comm_port.SelectedIndex = IOperate.GetInstance.io_parameter[rs232_io_win].comm_port;
                comboBox_io_comm_baud_rate.SelectedIndex = IOperate.GetInstance.io_parameter[rs232_io_win].comm_baud_rate;
                comboBox_io_comm_parity_bit.SelectedIndex = IOperate.GetInstance.io_parameter[rs232_io_win].comm_parity;
                comboBox_io_comm_data_bit.SelectedIndex = IOperate.GetInstance.io_parameter[rs232_io_win].comm_data_bit;
                comboBox_io_comm_stop_bit.SelectedIndex = IOperate.GetInstance.io_parameter[rs232_io_win].comm_stop_bit;

                checkBox_io_ethernet_apply.Checked = Convert.ToBoolean(IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_apply);
                comboBox_ethernet_mode.SelectedIndex = IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_mode;
                checkBox_ethernet_add_enter.Checked = Convert.ToBoolean(IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_add_enter);
                textBox_ethernet_ip_address.Text = IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_ip_address;
                textBox_ethernet_port.Text = IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_port.ToString();
                comboBox_ethernet_protocol.SelectedIndex = IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_protocol;
                comboBox_ethernet_protocol_type.SelectedIndex = IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_protocol_type;

                //if (comboBox_ethernet_protocol.SelectedIndex == 5) comboBox_ethernet_protocol_type.Visible = true;
                //else comboBox_ethernet_protocol_type.Visible = false;
            }
            catch (Exception)
            {


            }
        }

        private void button_io_para_save_Click(object sender, EventArgs e)
        {
            try
            {
                int cam_select = comboBox_io_cam_select.SelectedIndex;

                IOperate.GetInstance.io_parameter[io_win].io_apply = Convert.ToInt16(checkBox_io_board_apply.Checked);
                IOperate.GetInstance.io_parameter[io_win].io_type = comboBox_io_type.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].motion_type = comboBox_motion_type.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].signal_type = comboBox_signal_type.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].pulse_width = Convert.ToInt16(textBox_io_pulse_width.Text);
                IOperate.GetInstance.io_parameter[io_win].io_control_mode = comboBox_io_control_mode.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].ready_source = comboBox_io_ready_source.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].pro_source = comboBox_pro_list.SelectedIndex;

                IOperate.GetInstance.io_parameter[io_win].trigger_source[cam_select] = comboBox_trigger_source.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].ok_source[cam_select] = comboBox_io_ok_source.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].ng_source[cam_select] = comboBox_io_ng_source.SelectedIndex;
                IOperate.GetInstance.io_parameter[io_win].eoc_source[cam_select] = comboBox_io_eoc_source.SelectedIndex;

                IOperate.GetInstance.io_parameter[rs232_io_win].rs232_apply = Convert.ToInt16(checkBox_io_rs232_apply.Checked);
                IOperate.GetInstance.io_parameter[rs232_io_win].comm_port = comboBox_io_comm_port.SelectedIndex;
                IOperate.GetInstance.io_parameter[rs232_io_win].comm_baud_rate = comboBox_io_comm_baud_rate.SelectedIndex;
                IOperate.GetInstance.io_parameter[rs232_io_win].comm_parity = comboBox_io_comm_parity_bit.SelectedIndex;
                IOperate.GetInstance.io_parameter[rs232_io_win].comm_data_bit = comboBox_io_comm_data_bit.SelectedIndex;
                IOperate.GetInstance.io_parameter[rs232_io_win].comm_stop_bit = comboBox_io_comm_stop_bit.SelectedIndex;
                IOperate.GetInstance.io_parameter[rs232_io_win].comm_protocol = comboBox_232_protocol.SelectedIndex;

                IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_apply = Convert.ToInt16(checkBox_io_ethernet_apply.Checked);
                IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_mode = comboBox_ethernet_mode.SelectedIndex;
                IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_add_enter = Convert.ToInt16(checkBox_ethernet_add_enter.Checked);
                IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_ip_address = textBox_ethernet_ip_address.Text;
                IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_port = Convert.ToInt32(textBox_ethernet_port.Text);
                IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_protocol = comboBox_ethernet_protocol.SelectedIndex;
                IOperate.GetInstance.io_parameter[ethernet_io_win].ethernet_protocol_type = comboBox_ethernet_protocol_type.SelectedIndex;

                IOperate.GetInstance.save_io_parameter(io_win);
                IOperate.GetInstance.save_232_parameter(rs232_io_win);
                IOperate.GetInstance.save_ethernet_parameter(ethernet_io_win);

                //UIMessageDialog.ShowMessageDialog("设定成功", UILocalize.InfoTitle, false, UIStyle.Black);
                UIMessageBox.ShowInfo("设定成功");
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_io_cam_select_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                int cam_select = comboBox_io_cam_select.SelectedIndex;

                comboBox_trigger_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].trigger_source[cam_select];
                comboBox_io_ok_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].ok_source[cam_select];
                comboBox_io_ng_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].ng_source[cam_select];
                comboBox_io_eoc_source.SelectedIndex = IOperate.GetInstance.io_parameter[io_win].eoc_source[cam_select];
            }
            catch (Exception)
            {


            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (Memery_Operate.GetInstance.tool_select != Memery_Operate.TOOL_NAME.io) return;

        }

        private void set_out_rs232()
        {
            if (!checkBox_io_rs232_apply.Checked) return;
            if (communication.GetInstance.Is_rs232_connect != 1) return;    //没有成功连接
        }

        private void checkBox_out0_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();

        }
        private void checkBox_out1_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();
        }

        private void checkBox_out2_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();
        }

        private void checkBox_out3_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();
        }

        private void checkBox_out4_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();
        }

        private void checkBox_out5_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();
        }

        private void checkBox_out6_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();
        }

        private void checkBox_out7_CheckedChanged(object sender, EventArgs e)
        {
            set_out_rs232();
        }

        private void button_ethernet_send_Click(object sender, EventArgs e)
        {
        }

        private void button_io_ethernet_p1_Click(object sender, EventArgs e)
        {
            ethernet_io_win = 0;
            button_io_ethernet_p1.BackColor = Color.FromArgb(0, 255, 0);
            button_io_ethernet_p2.BackColor = Color.Snow;

            updata_io_parameter();
        }

        private void button_io_ethernet_p2_Click(object sender, EventArgs e)
        {
            ethernet_io_win = 1;
            button_io_ethernet_p2.BackColor = Color.FromArgb(0, 255, 0);
            button_io_ethernet_p1.BackColor = Color.Snow;

            updata_io_parameter();
        }

        private void comboBox_ethernet_protocol_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (comboBox_ethernet_protocol.SelectedIndex == 5) comboBox_ethernet_protocol_type.Visible = true;
            //else comboBox_ethernet_protocol_type.Visible = false;
        }
    }
}
