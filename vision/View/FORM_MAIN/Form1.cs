using DevComponents.AdvTree;
using HalconDotNet;
using Microsoft.Office.Interop.Excel;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewWindow.Model;
using vision.Data;
using vision.FORM_MAIN;
using vision.Service;
using vision.Utils;
using vision.View.FORM_CONFIGURE;
using vision.View.FORM_MAIN;
using Application = System.Windows.Forms.Application;

namespace vision
{
    public delegate void SendEvenHandle_manual_trigger(bool is_new_img, int canera, int regedit, bool b_single_test);

    public partial class Form1 : Form
    {

        [StructLayout(LayoutKind.Sequential)]
        public struct MSG
        {
            public IntPtr handle;
            public uint msg;
            public IntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public System.Drawing.Point p;
        }
        public static bool IsTimeBeginPeriod = false;

        [DllImport("dog_windows_x64_3149384.dll")]
        public static extern UInt32 dog_login(UInt32 feature_id, string vendor_code, out UInt32 handle);
        [DllImport("dog_windows_x64_3149384.dll")]
        public static extern UInt32 dog_read(UInt32 handle, UInt32 fileid, UInt32 offset, UInt32 length, StringBuilder buffer);

        //读取硬盘序列号
        [DllImport("kernel32.dll")]
        private static extern int GetVolumeInformation(string lpRootPathName, string lpVolumeNameBuffer, int nVolumeNameSize, ref int lpVolumeSerialNumber, int lpMaximumComponentLength, int lpFileSystemFlags, string lpFileSystemNameBuffer, int nFileSystemNameSize);

        public static Form1 P_Main_Form = null;

        bool b_user_licence;
        int min_count;

        //全新算法
        AutoSizeFormClass asc = new AutoSizeFormClass();
        FileOperate fileoperate = new FileOperate();
        Computer m_computer = new Computer();

        Form_set sub_form_set;
        Form_view_one sub_one_view;
        Form_view_two sub_two_view;
        Form_view_three sub_three_view;
        Form_view_four sub_four_view;
        Form_view_six sub_six_view;
        Form_view_eight sub_eight_view;
        Form_view_nine sub_nine_view;

        public event SendEvenHandle_manual_trigger send_manual_trigger_event;

        FuncDelegate delegateDisplay_alarm;

        UInt32 handle;

        DateTime mouse_current_time, mouse_lase_time;   //记录鼠标单机时间点
        int mouse_click_count = 0;

        public Form1()
        {
            InitializeComponent();

            GlobalVariables.analog_mode = false;

            P_Main_Form = this;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.run;

            dog_read();

            if (!GlobalVariables.analog_mode)
            {
                if (!get_licence())
                {
                    MessageBox.Show("系统无法启动！", "ERROR");
                    Environment.Exit(0);
                }
            }

            SystemConfigure.GetInstance._init(0, false);
            switch (SystemConfigure.GetInstance.SysConfigurePara.view_layout)
            {
                case 0:
                    {
                        //加载运行模块界面
                        sub_one_view = new Form_view_one(P_Main_Form);
                        sub_one_view.TopLevel = false;
                        sub_one_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_one_view);
                        break;
                    }
                case 1:
                    {

                        sub_two_view = new Form_view_two(P_Main_Form);
                        sub_two_view.TopLevel = false;
                        sub_two_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_two_view);

                        break;
                    }
                case 2:
                    {

                        sub_three_view = new Form_view_three(P_Main_Form);
                        sub_three_view.TopLevel = false;
                        sub_three_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_three_view);

                        break;
                    }
                case 3:
                    {

                        sub_four_view = new Form_view_four(P_Main_Form);
                        sub_four_view.TopLevel = false;
                        sub_four_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_four_view);

                        break;
                    }
                case 4:
                    {

                        sub_four_view = new Form_view_four(P_Main_Form);
                        sub_four_view.TopLevel = false;
                        sub_four_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_four_view);

                        break;
                    }
                case 5:
                    {

                        sub_six_view = new Form_view_six(P_Main_Form);
                        sub_six_view.TopLevel = false;
                        sub_six_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_six_view);

                        break;
                    }
                case 7:
                    {
                        sub_eight_view = new Form_view_eight(P_Main_Form);
                        sub_eight_view.TopLevel = false;
                        sub_eight_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_eight_view);

                        break;
                    }
                case 8:
                    {
                        sub_nine_view = new Form_view_nine(P_Main_Form);
                        sub_nine_view.TopLevel = false;
                        sub_nine_view.Parent = panel_main_form;
                        panel_main_form.Controls.Add(sub_nine_view);

                        break;
                    }
            }

            //加载设置模块界面
            sub_form_set = new Form_set();
            sub_form_set.TopLevel = false;
            sub_form_set.Parent = panel_main_form;
            panel_main_form.Controls.Add(sub_form_set);

            asc.controllInitializeSize(this);

            //软件序列号
            //query_soft_licence();

            //启动定时器
            timer_dog.Interval = 10;
            timer_dog.Start();

            timer1.Interval = 1000;
            timer1.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            asc.controlAutoSize(this);

            HOperatorSet.GenEmptyObj(out GlobalVariables.global_input_varible.init_image);

            GlobalVariables.display_note = "系统启动中，请稍后......";
            Form_note frmwait = new Form_note();
            frmwait.Show();
            frmwait.Refresh();

            this.Hide();

            CheckForIllegalCrossThreadCalls = false;

            frmwait.label_display.Text = "控件初始化完成......";
            Application.DoEvents();

            if (!GlobalVariables.analog_mode)
            {
                //初始化操作员权限
                GlobalVariables.user_accout = 1;
                toolStripStatus_log_name.Text = "操作员登录中...";
                user_level();
            }

            frmwait.label_display.Text = "IO初始化完成......";
            Application.DoEvents();

            //加载程序
            LoadProgram();
            frmwait.label_display.Text = "程序加载完成......";
            Application.DoEvents();

            sub_form_set.InitConfig();

            frmwait.label_display.Text = "相机初始化完成......";
            Application.DoEvents();

            toolStripStatusLabel_camera.Text = CameraOperate.GetInstance.Is_commect ? "相机连接成功" : "相机连接失败";
            toolStripStatusLabel_camera.BackColor = CameraOperate.GetInstance.Is_commect ? Color.FromArgb(0, 255, 0) : Color.FromArgb(255, 0, 0);

            init_time();

            auto_run.GetInstance.init_ai_model();

            frmwait.label_display.Text = "窗体初始化完成......";
            Application.DoEvents();

            frmwait.label_display.Text = "线程初始化完成......";
            Application.DoEvents();

            frmwait.Close();
            this.Show();

            frmwait.label_display.Text = "";
            Application.DoEvents();

            if (!GlobalVariables.analog_mode) init_control();

            GlobalVariables.ingore_point = true;

        }
        public bool get_licence()
        {
            bool success = false;
            try
            {
                string hardware = m_computer.GetCpuID() + "," + m_computer.GetDiskID();
                string licence = m_computer.ReadRegistryValue("SOFTWARE\\Camera", "licence");

                if (hardware == licence) success = true;

            }
            catch (Exception)
            {


            }

            return success;
        }
        private void query_soft_licence()
        {
            try
            {
                fileoperate.software_set_day = 60;

                fileoperate.read_user_count();
                if (fileoperate.read_licence_apply() != "1")
                {
                    timer_software.Interval = 1000;
                    timer_software.Start();
                }
            }
            catch (Exception)
            {


            }
        }

        private void dog_read()
        {
            try
            {
                uint error = 0;

                string code = "UMZkkZilqgPL+8cuKXdTJwmI7ayH12A0riYDuVH7MxzEa+/u5Z1vQknwBYae0JZjnYfSUbzgO2GdS7eoRXYEC7q2hWdzGP379YXyxs/fymTrLnDHm3BeebRE6UNFHexm6mMkXp4VVIw+uWviZDGbtlbJXNoFMmsmFtCnWhoDxBy1UWWkwQtI7Y5tjx/nUI0SViBmIdfgGPh1pyogESksfg74k5vtgC+Xdz7tSgpvbDhqt0TWwwHa4JUjSNhrJazLRD7QoUdJcq2rSB37fcaVSThYrIJlRcymQR71iKZIrKkGVNo3LLdd+c2HEO8FLHDSL9CGr8nl1+7YeMe+ttEFWbo7Ai3qu2UQ3n4mW7SU+pweEaFoGyZhi1CKGr4OYwfWyze9g5nKDen91K55DlSPczo5gNPbr6tjbQI02cZPq8evVn0BYmaA77MgrKH4TNOS1D9XcaUGtzwbWEeX4JL3531nBun65jZopXgsHROulDbWL2n8APJgx4jXiJamJuGzclzdw+fqCaKnQCcC7etHjfaWsuvYzSO4L0d8Q0ZGl64BgDA9jML6TzjTxETcviy+XMKoj6FXGonSz6XjS5bJvVg3wTogQxiwAxokGdR9OEWq+raYROV/2y6GN+Yo6DdX4esj5InA5j3PBgCcZnvHRxR1ZJnXgg6TYkS9StP1fqOl2tuB0ybRijII5tepk9pTC5CZDT/6ifDmeqC3RrFdsKOZmeGDlI/trR6EQekq/AP2IdojQ/1Vr5YpGOumTo17M5JajeZ7WI/thh4f9hlDYad3bdefspLHisGDFbN6KkkF+wdstT8FVKs1lg26rywUwVl+aDSV6WEY0WGaIexBoNgTcd1sLfx/VWFxtEFsSF9rc56fqp05gxjx+EVdbky4ihZhf9o9KbPXj2DawVMt3vSjR3lxrC13o609s5pwtDs+r5U6Tja+ZDqaiqfcW8vBrvLz1GJ/+u1ILoK5uWK/VQ==";

                error = dog_login(0, code, out handle);
            }
            catch (System.Exception ex)
            {

            }

        }
        private string getdogcode()
        {
            try
            {
                uint error = 0;

                UInt32 fileid, offset, length;
                string ss = "";

                //相关参数定义
                fileid = 65524;
                offset = 0;
                length = 16;

                StringBuilder bbuf = new StringBuilder();

                error = dog_read(handle, fileid, offset, length, bbuf);

                ss = bbuf.ToString(0, 11);

                bbuf = null;

                //GC.Collect();

                return ss;
            }
            catch (System.Exception ex)
            {
                return "-1";
            }
        }

        private void init_control()
        {
            motion_control.GetInstance.axis_stop(1);

            //同时关闭使能
            motion_control.GetInstance.Svon(1, 1);

            //打开相机实时模式
            GlobalVariables.b_camera_grab_mode = true;
        }

        private void refresh_communcation()
        {
            try
            {
                if (communication.GetInstance.b_updata_interface)
                {
                    if (communication.GetInstance.Is_io_connect == -1) toolStripStatusLabel_io_status.Text = "IO未连接";
                    else if (communication.GetInstance.Is_io_connect == 1)
                    {
                        toolStripStatusLabel_io_status.Text = "IO连接成功";
                        toolStripStatusLabel_io_status.BackColor = Color.FromArgb(0, 255, 0);
                    }
                    else
                    {
                        toolStripStatusLabel_io_status.Text = "IO连接失败";
                        toolStripStatusLabel_io_status.BackColor = Color.FromArgb(255, 0, 0);
                    }
                    if (communication.GetInstance.Is_rs232_connect == -1) toolStripStatusLabel_rs232.Text = "RS232未连接";
                    else if (communication.GetInstance.Is_rs232_connect == 1)
                    {
                        toolStripStatusLabel_rs232.Text = "RS232连接成功";
                        toolStripStatusLabel_rs232.BackColor = Color.FromArgb(0, 255, 0);
                    }
                    else
                    {
                        toolStripStatusLabel_rs232.Text = "RS232连接失败";
                        toolStripStatusLabel_rs232.BackColor = Color.FromArgb(255, 0, 0);
                    }

                    if (communication.GetInstance.Is_ethernet_connect == -1)
                    {
                        toolStripStatusLabel_ethernet.Text = "等待连接网络";
                        toolStripStatusLabel_ethernet.BackColor = Color.White;
                    }
                    else if (communication.GetInstance.Is_ethernet_connect == 0)
                    {
                        toolStripStatusLabel_ethernet.Text = "连接网络失败";
                        toolStripStatusLabel_ethernet.BackColor = Color.FromArgb(255, 0, 0);
                    }
                    else if (communication.GetInstance.Is_ethernet_connect == 1)
                    {
                        toolStripStatusLabel_ethernet.Text = "网络连接成功";
                        toolStripStatusLabel_ethernet.BackColor = Color.FromArgb(0, 255, 0);
                    }
                    else
                    {
                        toolStripStatusLabel_ethernet.Text = "已经连接客户端(" + (communication.GetInstance.Is_ethernet_connect - 1).ToString() + ")";
                        toolStripStatusLabel_ethernet.BackColor = Color.FromArgb(0, 255, 0);
                    }

                    communication.GetInstance.b_updata_interface = false;
                }



            }
            catch (Exception)
            {

            }
        }

        private void refresh_time()
        {
            if (auto_run.GetInstance.b_updata_excute_time)
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    if (i == 0)
                    {
                        toolStripStatusLabel_time1.Text = auto_run.GetInstance.excute_time[i].ToString() + "ms";
                    }
                    else if (i == 1)
                    {
                        toolStripStatusLabel_time2.Text = auto_run.GetInstance.excute_time[i].ToString() + "ms";

                    }
                    else if (i == 2)
                    {
                        toolStripStatusLabel_time3.Text = auto_run.GetInstance.excute_time[i].ToString() + "ms";

                    }
                    else if (i == 3)
                    {
                        toolStripStatusLabel_time4.Text = auto_run.GetInstance.excute_time[i].ToString() + "ms";

                    }
                    else if (i == 4)
                    {
                        toolStripStatusLabel_time5.Text = auto_run.GetInstance.excute_time[i].ToString() + "ms";

                    }
                    else if (i == 5)
                    {
                        toolStripStatusLabel_time6.Text = auto_run.GetInstance.excute_time[i].ToString() + "ms";

                    }
                }


                auto_run.GetInstance.b_updata_excute_time = false;
            }
        }


        private void clear_memory(int camera)
        {
            try
            {
                for (int i = 0; i < Memery_Operate.define_win_no; i++)
                {
                    //清空传输数据
                    GlobalVariables.tools_points_out[camera, i].data_out_actual_x = 0;
                    GlobalVariables.tools_points_out[camera, i].data_out_actual_y = 0;
                    GlobalVariables.tools_points_out[camera, i].data_out_actual_angle = 0;
                    GlobalVariables.tools_points_out[camera, i].data_out_actual_dist = 0;
                    GlobalVariables.tools_points_out[camera, i].data_out_pixel_x = 0;
                    GlobalVariables.tools_points_out[camera, i].data_out_pixel_y = 0;

                }

                for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                {
                    for (int k = 0; k < Memery_Operate.define_win_no; k++)
                    {
                        for (int m = 0; m < Memery_Operate.multiple_match_no; m++)
                        {

                            FitCircle_Measure.GetInstance.excute_results[camera, j, k, m] = true;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {

            }

        }


        private void set_data_position(HTuple WindowHandle, int camera)
        {
            try
            {
                string ss1 = "Arial-" + SystemConfigure.GetInstance.SysConfigurePara.img_font_size.ToString();
                string ss2 = "Arial-" + SystemConfigure.GetInstance.SysConfigurePara.img_font_size.ToString();

                HOperatorSet.SetFont(WindowHandle, ss1);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void StartThread()   //启动线程
        {

            auto_run.GetInstance.ThreadRunning = true;

        }
        private void StopThread()   //停止线程
        {

            auto_run.GetInstance.ThreadRunning = false;

        }

        private double calculate_offset_angle()
        {
            try
            {
                double new_angle;

                List<double> angle_diff = new List<double>();
                List<double> angle_diff_abs = new List<double>();
                double[] base_angle = new double[5];

                //相机1记录的3个角度信息
                base_angle[0] = GlobalVariables.tools_points_out[0, 0].data_out_actual_angle;
                base_angle[1] = GlobalVariables.tools_points_out[0, 1].data_out_actual_angle;
                base_angle[2] = GlobalVariables.tools_points_out[0, 2].data_out_actual_angle;

                new_angle = GlobalVariables.tools_points_out[1, 0].data_out_actual_angle;

                for (int i = 0; i < 3; i++) angle_diff.Add(new_angle - base_angle[i]);

                angle_diff_abs = angle_diff.Select(x => Math.Abs(x)).ToList();

                //获取绝对值最小值，极为需要旋转的最小角度
                double data = angle_diff_abs.Select(x => Math.Abs(x)).Min();

                int index = angle_diff_abs.IndexOf(data);

                if (index != -1) return angle_diff[index];
                else return 0;

            }
            catch (Exception)
            {
                return 0;
            }
        }

        public bool ProgramExist(int pro_no)
        {
            //folder exist
            bool Flag = true;
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\PM" + pro_no.ToString() + "\\";

                if (fileoperate.FolderExist(FilePath)) return true;
                else return false;
            }
            catch (System.Exception ex)
            {

                Flag = false;
            }
            return Flag;
        }

        private void delete_data(int camera)
        {
            try
            {
                DateTime ts = DateTime.Now;

                string RunData = ts.ToString("yyyy-MM-dd");

                string FilePath = "D:\\导出数据\\数据记录\\" + RunData;

                if (fileoperate.FolderExist(FilePath))
                {
                    fileoperate.DeleteFolder(FilePath);

                    MessageBox.Show("删除成功!");
                }


            }
            catch (System.Exception ex)
            {

            }
        }

        private void save_export_data(int camera)
        {
            try
            {
                if (SystemConfigure.GetInstance.SysConfigurePara.data_save == 1)
                {
                    string FileName;
                    DateTime ts = DateTime.Now;

                    string RunData = ts.ToString("yyyy-MM-dd");
                    string RunTime = ts.ToString("hh:mm:ss") + ":" + ts.Millisecond.ToString();

                    string cam_name = "相机" + (camera + 1).ToString();

                    string FilePath = "D:\\导出数据\\数据记录\\" + RunData + "\\" + GlobalVariables.global_input_varible.program_name + "\\";
                    if (!fileoperate.FolderExist(FilePath)) fileoperate.CreateFolder(FilePath);

                    //保存OK数据**********
                    FileName = "export_ok_data.txt";

                    if (!fileoperate.FileExist(FilePath, FileName))  //写入文件表头
                        fileoperate.save_testing_data(FilePath, FileName, "图片记录\t日期\t时间\t" + get_export_data(camera, true, true));
                    fileoperate.save_testing_data(FilePath, FileName, RunData + "\t" + RunTime + "\t" + get_export_data(camera, false, true));

                    //保存NG数据**********
                    FileName = "export_ng_data.txt";

                    if (!fileoperate.FileExist(FilePath, FileName))  //写入文件表头
                        fileoperate.save_testing_data(FilePath, FileName, "图片记录\t日期\t时间\t" + get_export_data(camera, true, false));
                    fileoperate.save_testing_data(FilePath, FileName, RunData + "\t" + RunTime + "\t" + get_export_data(camera, false, false));

                }
            }
            catch (System.Exception ex)
            {

            }

        }

        private string get_export_data(int camera, bool b_header_mode, bool save_condition)
        {
            string out_data = "";

            try
            {
                //写入测量数据

                out_data = out_data.Substring(0, out_data.Length - 1);

            }
            catch (System.Exception ex)
            {

            }

            return out_data;
        }

        private void UpdataInterface(bool State)
        {
            //button_program.Enabled = State;
            //button_really.Enabled = State;
            //button_trigger.Enabled = State;
            button_set.Enabled = State;
        }

        private void set_auto()
        {
            try
            {
                Task t1 = Task.Factory.StartNew(() => { CameraOperate.GetInstance.updata_camera_parameter(true); });
                Thread.Sleep(500);

                UpdataInterface(false);

                button_auto.BackColor = Color.FromArgb(0, 255, 0);
                label_state.Text = "自动生产中......";

                //start 
                StartThread();

            }
            catch (Exception ex)
            {

            }
        }
        private void set_manual()
        {
            try
            {
                StopThread();
                UpdataInterface(true);

                button_auto.BackColor = Color.MintCream;
                label_state.Text = "断开连接中......";

                Task t1 = Task.Factory.StartNew(() => { CameraOperate.GetInstance.updata_camera_parameter(false); });

                Thread.Sleep(500);

            }
            catch (Exception)
            {

            }
        }

        private void button_auto_Click(object sender, EventArgs e)
        {
            try
            {
                if (CameraOperate.GetInstance._draw_img)
                {
                    MessageBox.Show("请先鼠标右键释放当前窗口区域");
                    return;
                }

                if (!GlobalVariables.global_input_varible.program_exist)
                {
                    MessageBox.Show("系统检测到还未创建程序，无法自动联机");
                    return;
                }

                if (CameraOperate.GetInstance.b_grabing)
                {
                    UIMessageBox.ShowError("请先关闭相机实时采集!");
                    return;
                }

                if (Memery_Operate.GetInstance.tool_select != Memery_Operate.TOOL_NAME.run)
                {
                    auto_run.GetInstance.b_auto_view = true;
                    panel_main_form.Controls.Clear();

                    switch (SystemConfigure.GetInstance.SysConfigurePara.view_layout)
                    {
                        case 0:
                            {
                                panel_main_form.Controls.Add(sub_one_view);//将子窗体载入panel
                                sub_one_view.Show();
                                break;
                            }
                        case 1:
                            {
                                panel_main_form.Controls.Add(sub_two_view);//将子窗体载入panel
                                sub_two_view.Show();
                                break;
                            }
                        case 2:
                            {
                                panel_main_form.Controls.Add(sub_three_view);//将子窗体载入panel
                                sub_three_view.Show();
                                break;
                            }
                        case 3:
                            {
                                panel_main_form.Controls.Add(sub_four_view);//将子窗体载入panel
                                sub_four_view.Show();
                                break;
                            }
                        case 4:
                            {
                                panel_main_form.Controls.Add(sub_four_view);//将子窗体载入panel
                                sub_four_view.Show();
                                break;
                            }
                        case 5:
                            {
                                panel_main_form.Controls.Add(sub_six_view);//将子窗体载入panel
                                sub_six_view.Show();
                                break;
                            }
                        case 7:
                            {
                                panel_main_form.Controls.Add(sub_eight_view);//将子窗体载入panel
                                sub_eight_view.Show();
                                break;
                            }
                        case 8:
                            {
                                panel_main_form.Controls.Add(sub_nine_view);//将子窗体载入panel
                                sub_nine_view.Show();
                                break;
                            }
                    }

                    Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.run;
                    button_set.BackColor = Color.Transparent;

                    common_memory.GetInstance.b_auto_run = true;
                }
                else
                {

                    common_memory.GetInstance.b_auto_run = true;

                    Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.run;
                    button_set.BackColor = Color.Transparent;

                    //if (auto_run.GetInstance.ThreadRunning) set_manual();
                    //else set_auto();

                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show("无法启动线程，请重新启动软件");

            }
        }

        private void button_set_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }
            if(auto_run.GetInstance.b_grab)
            {
                MessageBox.Show("请先关闭实时采集模式");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select != Memery_Operate.TOOL_NAME.run) return;

            panel_main_form.Controls.Clear();
            panel_main_form.Controls.Add(sub_form_set);//将子窗体载入panel
            sub_form_set.Show();

            sub_form_set.display_camera_view();

        }

        private void button_trigger_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalVariables.b_debug_mode)
                {
                    GlobalVariables.b_debug_mode = false;
                    button_trigger.BackColor = Color.White;

                }
                else
                {
                    GlobalVariables.b_debug_mode = true;
                    button_trigger.BackColor = Color.FromArgb(0, 255, 0);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            try
            {
                if (auto_run.GetInstance.b_grab)
                {
                    auto_run.GetInstance.b_grab = false;
                    button_really.BackColor = Color.White;
                }
                else
                {
                    auto_run.GetInstance.b_grab = true;
                    button_really.BackColor = Color.FromArgb(0, 255, 0);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_program_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CameraOperate.GetInstance._draw_img)
                {
                    //弹出系统配置界面
                    Form_pro_select form = new Form_pro_select();
                    form.ShowDialog();

                    if (!form.CancleOperate)
                    {
                        sub_form_set.excute_switch_pro();

                    }
                    else
                    {
                        label_current_pro.Text = GlobalVariables.global_input_varible.program_name + " " + fileoperate.ReadProgramName(GlobalVariables.global_input_varible.program_name);
                    }
                }
                else MessageBox.Show("请先鼠标右键释放当前窗口区域");
            }
            catch (Exception)
            {

            }
        }


        private void toolStripStatus_log_name_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                mouse_current_time = DateTime.Now;

                TimeSpan ts = mouse_current_time - mouse_lase_time;

                if (ts.TotalMilliseconds < 200) mouse_click_count++;
                if (mouse_click_count >= 1)
                {
                    Form_level form = new Form_level();
                    form.ShowDialog();

                    if (GlobalVariables.user_accout == 2) toolStripStatus_log_name.Text = "管理员登录中...";
                    else toolStripStatus_log_name.Text = "操作员登录中...";

                    user_level();

                    mouse_click_count = 0;
                }
                mouse_lase_time = mouse_current_time;
            }
            catch (Exception)
            {

            }
        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("        是否退出?", "小提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                communication.GetInstance.delete_io(0);
                auto_run.GetInstance.DeleteThread();
                CameraOperate.GetInstance.CloseCamera();

                Environment.Exit(0);

            }
            else e.Cancel = true;
        }
        private void timer_dog_Tick(object sender, EventArgs e)
        {
            try
            {
                // 显示时间信息
                toolStripStatusLabel_data.Text = DateTime.Now.ToString() + "   ";

                refresh_communcation();
                refresh_time();

                if (auto_run.GetInstance.b_switch_program)
                {
                    sub_form_set.excute_switch_pro();

                    auto_run.GetInstance.b_switch_program = false;
                }

                //显示报警内容
                if (auto_run.GetInstance.b_updata_alarm_item)
                {
                    show_alarm_form("");

                    auto_run.GetInstance.b_updata_alarm_item = false;
                }
                if (auto_run.GetInstance.b_updata_close_alarm_item)
                {
                    close_ng_list_alarm();

                    auto_run.GetInstance.b_updata_close_alarm_item = false;
                }

                if (sub_form_set.b_updata_program_data)
                {
                    label_current_pro.Text = sub_form_set.s_program_data;
                    sub_form_set.b_updata_program_data = false;
                }

                if (GlobalVariables.b_camera_grab_mode)
                {
                    set_manual();
                    GlobalVariables.b_camera_grab_mode = false;

                    if (!GlobalVariables.b_debug_mode)
                    {
                        Thread.Sleep(500);
                        auto_run.GetInstance.b_grab = true;

                        button_really.BackColor = Color.FromArgb(0, 255, 0);
                    }

                }

                if (GlobalVariables.b_camera_run_mode)
                {
                    auto_run.GetInstance.b_grab = false;
                    Thread.Sleep(500);

                    set_auto();
                    GlobalVariables.b_camera_run_mode = false;

                    button_really.BackColor = Color.White;
                }

            }
            catch (System.Exception ex)
            {

            }

        }

        private int queue_pro_cursel(List<string> prolist, string current_pro)
        {
            int out_cursel = -1;

            try
            {
                int count = prolist.Count;

                if (count > 0)
                {
                    for (int i = 0; i < count; i++)   //加载程序
                    {
                        if (current_pro == prolist[i])
                        {
                            out_cursel = i;
                            break;
                        }
                    }
                }

            }
            catch (System.Exception ex)
            {

            }

            return out_cursel;
        }

        private void LoadProgram()
        {
            try
            {
                int start_pro;
                int pro_cursel;

                List<string> ProgramName = new List<string>();

                int count = 0;

                string ProgramPath = Environment.CurrentDirectory + "\\ProgramData\\";
                string ProgramTxt, FileTemp;

                GlobalVariables.global_input_varible.camera_name = "Cam1";
                GlobalVariables.global_input_varible.regedit_name = "Regedit1";

                if (fileoperate.FolderExist(ProgramPath))  //文件参数存在
                {
                    fileoperate.GetProgramName(ProgramPath, ref ProgramName, ref count);

                    for (int i = 0; i < count; i++)   //加载程序
                    {
                        FileTemp = ProgramPath + ProgramName[i] + "\\";
                        ProgramTxt = fileoperate.ReadTxt(FileTemp, "ProgramSel.txt");

                    }
                    if (count > 0)
                    {
                        //首先读取启动程序
                        start_pro = fileoperate.read_current_pro();
                        if (start_pro == -1) GlobalVariables.global_input_varible.program_name = ProgramName[0];
                        else
                        {
                            //启动文件是数字，但是还需要检查启动程序是否在程序列表范围内
                            GlobalVariables.global_input_varible.program_name = "PM" + start_pro.ToString();
                            if (!ProgramName.Contains(GlobalVariables.global_input_varible.program_name)) GlobalVariables.global_input_varible.program_name = ProgramName[0];

                        }

                        //根据程序号查找当前程序索引
                        pro_cursel = queue_pro_cursel(ProgramName, "PM" + start_pro);


                        GlobalVariables.global_input_varible.program_no = Convert.ToInt16(GlobalVariables.global_input_varible.program_name.Substring(2, GlobalVariables.global_input_varible.program_name.Length - 2));

                        GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\Cam1\\Regedit1\\";

                        label_current_pro.Text = GlobalVariables.global_input_varible.program_name + " " + fileoperate.ReadProgramName(GlobalVariables.global_input_varible.program_name);

                        GlobalVariables.global_input_varible.program_exist = true;

                    }
                    else
                    {
                        GlobalVariables.global_input_varible.program_exist = false;
                        GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\PM0\\Cam1\\Regedit1\\";
                        label_current_pro.Text = "请先新建程序";
                    }


                }
                else  //程序文件参数不存在
                {
                    GlobalVariables.global_input_varible.program_exist = false;
                    GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\PM0\\Cam1\\Regedit1\\";
                    label_current_pro.Text = "请先新建程序";
                }

                //读取计数信息
                CapacityData.GetInstance.read_capacity_statistical_data();

            }
            catch (System.Exception ex)
            {

            }

        }

        private void find_program(int pro_no)
        {
            try
            {
                int count = 0;
                List<string> ProgramName = new List<string>();

                string ProgramPath = Environment.CurrentDirectory + "\\ProgramData\\";

                if (fileoperate.FolderExist(ProgramPath))  //机台2文件参数存在
                {
                    fileoperate.GetProgramName(ProgramPath, ref ProgramName, ref count);

                    //根据程序号查找当前程序索引
                    int pro_cursel = queue_pro_cursel(ProgramName, "PM" + pro_no);
                }

            }
            catch (Exception)
            {

            }
        }

        private void init_time()
        {

            delegateDisplay_alarm = new FuncDelegate(display_ng_list_alarm);

            toolStripStatusLabel_time1.Text = "--";
            toolStripStatusLabel_time2.Text = "--";
            toolStripStatusLabel_time3.Text = "--";
            toolStripStatusLabel_time4.Text = "--";
            toolStripStatusLabel_time5.Text = "--";
            toolStripStatusLabel_time6.Text = "--";

            switch (SystemConfigure.GetInstance.SysConfigurePara.view_layout)
            {
                case 0:  //单相机画面
                    {
                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = false;
                        toolStripStatusLabel_time3.Visible = false;
                        toolStripStatusLabel_time4.Visible = false;
                        toolStripStatusLabel_time5.Visible = false;
                        toolStripStatusLabel_time6.Visible = false;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_one_view);//将子窗体载入panel
                        sub_one_view.Show();


                        break;
                    }
                case 1:   //双相机画面
                    {
                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = false;
                        toolStripStatusLabel_time4.Visible = false;
                        toolStripStatusLabel_time5.Visible = false;
                        toolStripStatusLabel_time6.Visible = false;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_two_view);//将子窗体载入panel
                        sub_two_view.Show();

                        break;
                    }
                case 2:   //三相机画面
                    {
                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = true;
                        toolStripStatusLabel_time4.Visible = false;
                        toolStripStatusLabel_time5.Visible = false;
                        toolStripStatusLabel_time6.Visible = false;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_three_view);//将子窗体载入panel
                        sub_three_view.Show();

                        break;
                    }
                case 3:   //四相机画面
                    {

                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = true;
                        toolStripStatusLabel_time4.Visible = true;
                        toolStripStatusLabel_time5.Visible = false;
                        toolStripStatusLabel_time6.Visible = false;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_four_view);//将子窗体载入panel
                        sub_four_view.Show();

                        break;
                    }
                case 4:   //五相机画面
                    {
                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = true;
                        toolStripStatusLabel_time4.Visible = true;
                        toolStripStatusLabel_time5.Visible = true;
                        toolStripStatusLabel_time6.Visible = false;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_four_view);//将子窗体载入panel
                        sub_four_view.Show();

                        break;
                    }
                case 5:   //六相机画面
                    {

                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = true;
                        toolStripStatusLabel_time4.Visible = true;
                        toolStripStatusLabel_time5.Visible = true;
                        toolStripStatusLabel_time6.Visible = true;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_six_view);//将子窗体载入panel
                        sub_six_view.Show();

                        break;
                    }
                case 6:   //六相机画面
                    {

                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = true;
                        toolStripStatusLabel_time4.Visible = true;
                        toolStripStatusLabel_time5.Visible = true;
                        toolStripStatusLabel_time6.Visible = true;

                        break;
                    }
                case 7:   //六相机画面
                    {

                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = true;
                        toolStripStatusLabel_time4.Visible = true;
                        toolStripStatusLabel_time5.Visible = true;
                        toolStripStatusLabel_time6.Visible = true;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_eight_view);//将子窗体载入panel
                        sub_eight_view.Show();

                        break;
                    }
                case 8:   //六相机画面
                    {

                        toolStripStatusLabel_time1.Visible = true;
                        toolStripStatusLabel_time2.Visible = true;
                        toolStripStatusLabel_time3.Visible = true;
                        toolStripStatusLabel_time4.Visible = true;
                        toolStripStatusLabel_time5.Visible = true;
                        toolStripStatusLabel_time6.Visible = true;

                        panel_main_form.Controls.Clear();
                        panel_main_form.Controls.Add(sub_nine_view);//将子窗体载入panel
                        sub_nine_view.Show();

                        break;
                    }
            }


        }



        private void user_level()
        {
            if (GlobalVariables.user_accout == 2)  //管理员
            {
                if (!auto_run.GetInstance.ThreadRunning)
                {
                    button_set.Enabled = true;
                }
            }
            else
            {

                button_set.Enabled = false;
            }
        }

        //显示报警界面
        public bool show_alarm_form(string alarm_note)
        {
            try
            {
                //GlobalVariables.global_display_alarm_item = alarm_note;

                this.Invoke(delegateDisplay_alarm);

                return true;

            }
            catch (Exception)
            {
                return false;

            }
        }

        public void display_ng_list_alarm()
        {
            try
            {
                bool opened = false;

                foreach (Form form in Application.OpenForms)
                {
                    if (form.GetType() == typeof(Form_alarm) && form.Text == "报警窗口")
                    {
                        this.Invoke(Form_alarm.delegateDisplay);  //更新NG画面对话框

                        //更新数据
                        form.Activate();
                        opened = true;
                        return;
                    }
                    else
                    {
                        opened = false;
                    }
                }
                if (!opened)
                {

                    Form_alarm form = new Form_alarm();
                    form.Show();
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        public void close_ng_list_alarm()
        {
            try
            {
                foreach (Form form in Application.OpenForms)
                {
                    if (form.GetType() == typeof(Form_alarm) && form.Text == "报警窗口")
                    {

                        form.Close();
                        return;
                    }

                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                min_count++;

                GlobalVariables.s_speed = ((double)auto_run.GetInstance.process_count / min_count * 60).ToString("0") + "颗/分钟";

                min_count = 0;
                auto_run.GetInstance.process_count = 0;

            }
            catch (Exception)
            {

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 3; i++)
                send_manual_trigger_event(true, i, 0, false);
        }

        private void timer_software_Tick(object sender, EventArgs e)
        {
            try
            {
                fileoperate.software_user_count++;
                fileoperate.save_user_count(fileoperate.software_user_count);

                if (fileoperate.software_user_count >= fileoperate.software_set_day * 24 * 3600)  //使用多少天
                {
                    set_manual();

                    if (!b_user_licence)
                    {
                        b_user_licence = true;

                        Form_licence form = new Form_licence();
                        form.ShowDialog();

                        Environment.Exit(0);
                    }

                }
            }
            catch (Exception)
            {

            }
        }


    }
}
