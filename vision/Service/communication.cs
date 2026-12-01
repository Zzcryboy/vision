using Bp.LogHelper;
using csENC7480;
using Microsoft.Office.Interop.Excel;
using RoboDk.API.Model;
using Sunny.UI;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using vision.Utils;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace vision.Service
{
    class communication
    {
        private static communication _instance = null;
        public static communication GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new communication();
                }
                return _instance;
            }
        }

        // 1. 定义一个事件——放在类级，方便外部触发
        readonly ManualResetEventSlim _stepEvent = new ManualResetEventSlim(false);
        public void WakeImmediately() => _stepEvent.Set();

        FileOperate fileoperate = new FileOperate();

        //创建两个TCP通讯
        Ethernet_TCP_IP[] ethernet_tcp = new Ethernet_TCP_IP[Memery_Operate.io_configure_no];

        private int io_is_connect, ethernet_is_connect, rs232_is_connect;
        public int Is_io_connect { get => io_is_connect; }
        public int Is_ethernet_connect { get => ethernet_is_connect; }
        public int Is_rs232_connect { get => rs232_is_connect; }

        public bool b_updata_interface { get; set; } = false;
        public bool b_display_item { get; set; } = false;

        public bool b_write_plc_heart { get; set; } = false;    //写入PLC地址开关

        public bool b_write_plc_operate2 { get; set; } = false;    //写入PLC地址开关

        bool prestart;
        public bool[,] b_write_plc_operate = new bool[2, 4];

        public bool[] io_in_232 = new bool[8];
        public bool[] in_out_232 = new bool[8];
        public bool[] io_in = new bool[32];
        public bool[] in_out_state = new bool[32];

        //运动控制卡
        public double[] axis_position = new double[8];
        public bool[,] axis_status = new bool[8, 16];

        public bool IsStartRun = false;
        public long excute_time;
        bool b_axis_enable = false;

        Stopwatch sw_time = new Stopwatch();

        ManualResetEvent delegatedStopEvent;

        public void start()
        {
            if (IsStartRun)
            {
                LogHelper.Error("核心模块已经启动，不可以重复启动.");
                UIMessageBox.ShowError("核心模块已经启动，不可以重复启动");

                return;
            }
            IsStartRun = true;

            delegatedStopEvent = new ManualResetEvent(false);

            //开始运行通讯模块 
            io_is_connect = ethernet_is_connect = rs232_is_connect = -1;

            if (IOperate.GetInstance.io_parameter[0].io_apply == 1)
            {
                if (!GlobalVariables.analog_mode)
                {
                    if (IOperate.GetInstance.InitIO(0)) { io_start(0); io_is_connect = 1; }
                    else io_is_connect = 0;
                }

            }

            task_motion_control();
            task_motion_control3();

            b_updata_interface = true;
        }

        public async void task_motion_control()
        {
            int curent, last;
            curent = last = 0;

            await Task.Run(() =>
            {
                while (true)
                {
                    if (!GlobalVariables.analog_mode)
                    {
                        //运动控制卡
                        IOperate.GetInstance.get_axis_encoder(ref axis_position);
                        IOperate.GetInstance.get_axis_status(ref axis_status);

                        //IO模块
                        IOperate.GetInstance.get_axis_io_in(ref io_in);
                        IOperate.GetInstance.set_axis_io_out(in_out_state);

                        b_axis_enable = in_out_state[1];

                        curent = Convert.ToInt16(auto_run.GetInstance.b_points_work);
                        if (curent > 0)
                        {
                            if (curent > last)
                            {
                                WakeImmediately();
                            }
                        }
                        last = curent;
                    }

                    if (delegatedStopEvent.WaitOne(0, true)) break;
                    IOperate.GetInstance.QueryPerformance_delay_time(1);

                }
            });
        }


        public async void task_motion_control2()
        {
            await Task.Run(() =>
            {
                while (true)
                {
                    if (!GlobalVariables.analog_mode)
                    {
                        //检测到传感器信号,运动停止
                        if (io_in[0] || auto_run.GetInstance.b_points_work) motion_control.GetInstance.axis_stop(1);
                        else
                        {
                            if (GlobalVariables.b_debug_mode)   //持续运动
                            {
                                motion_control.GetInstance.run_move(1, -1);
                            }
                            else
                            {
                                //继续运动
                                if (prestart && auto_run.GetInstance.ThreadRunning && !auto_run.GetInstance.b_points_work && b_axis_enable)
                                {
                                    Thread.Sleep(1000);
                                    motion_control.GetInstance.run_move(1, -1);
                                }
                            }
                        }

                        if (GlobalVariables.b_alarm_stop)
                        {
                            //连续报警后关闭作业
                            prestart = false;
                            GlobalVariables.b_debug_mode = false;

                            GlobalVariables.b_camera_grab_mode = true;  //打开相机实时模式

                            motion_control.GetInstance.axis_stop(1);

                            GlobalVariables.b_alarm_stop = false;

                            CapacityData.GetInstance.write_log_information("报警了");
                        }
                    }

                    if (delegatedStopEvent.WaitOne(0, true)) break;
                    IOperate.GetInstance.QueryPerformance_delay_time(1);

                }
            });
        }


        public async void task_motion_control3()
        {
            await Task.Run(() =>
            {
                while (true)
                {
                    sw_time.Reset();
                    sw_time.Start();   //开始计算

                    if (!GlobalVariables.analog_mode)
                    {
                        // 1) 需要立刻停？
                        if (io_in[0] || auto_run.GetInstance.b_points_work)
                        {
                            if (axis_status[0, 3]) motion_control.GetInstance.axis_stop(1);

                            // 清掉事件，准备下一轮
                            /* 2. 强制等待 3 s —— 期间任何唤醒都无效 */
                            _stepEvent.Reset();
                            _stepEvent.Wait(3000);                     // 阻塞 3000 ms
                            _stepEvent.Reset();                        // 准备下一轮
                            /* 3. 3 s 过后自动继续，下面不再走 else 分支 */
                        }
                        else
                        {
                            // 2) 允许走，发一次脉冲
                            if (GlobalVariables.b_debug_mode || (prestart && auto_run.GetInstance.ThreadRunning && !auto_run.GetInstance.b_points_work && b_axis_enable))
                            {
                                if (!axis_status[0, 3]) motion_control.GetInstance.run_move(1, -1);
                            }
                        }

                        // 4) 报警急停
                        if (GlobalVariables.b_alarm_stop)
                        {
                            prestart = false;
                            GlobalVariables.b_debug_mode = false;
                            GlobalVariables.b_camera_grab_mode = true;
                            motion_control.GetInstance.axis_stop(1);
                            GlobalVariables.b_alarm_stop = false;
                            CapacityData.GetInstance.write_log_information("报警了");
                        }
                    }

                    sw_time.Stop();
                    excute_time = sw_time.ElapsedMilliseconds;

                    if (delegatedStopEvent.WaitOne(0)) break;
                    IOperate.GetInstance.QueryPerformance_delay_time(1);
                }
            });
        }


        //IO循环
        public async void io_start(int io_port)
        {
            await Task.Run(() =>
            {
                int encoder = 0;

                int current, last, current2, last2;
                current = last = current2 = last2 = 0;
                prestart = false;

                while (true)
                {
                    //按钮启动
                    current = Convert.ToInt16(io_in[1]);
                    if (current > 0)
                    {
                        if (current > last)
                        {
                            if (!prestart)
                            {
                                if (!auto_run.GetInstance.b_points_busy)
                                {
                                    GlobalVariables.b_camera_run_mode = true;

                                    //打开使能
                                    in_out_state[1] = true;

                                    Thread.Sleep(500);

                                    prestart = true;

                                }
                            }

                        }
                    }
                    last = current;

                    //按钮停止  相机需要实时拍摄
                    current2 = Convert.ToInt16(io_in[2]);
                    if (current2 > 0)
                    {
                        if (current2 > last2)
                        {
                            if (prestart)
                            {
                                prestart = false;
                                GlobalVariables.b_camera_grab_mode = true;  //打开相机实时模式

                            }
                            else
                            {
                                //实时图像被关闭了，则继续打开
                                if (!auto_run.GetInstance.b_grab) GlobalVariables.b_camera_grab_mode = true;
                            }

                            if (!GlobalVariables.b_debug_mode)
                            {
                                motion_control.GetInstance.axis_stop(1);
                                Thread.Sleep(100);
                                in_out_state[1] = false;
                            }
                        }
                    }
                    last2 = current2;


                    if (delegatedStopEvent.WaitOne(0, true)) break;
                    Thread.Sleep(1);

                }
            });
        }


        public void delete_io(int io_port)
        {
            delegatedStopEvent.Set();

            Thread.Sleep(200);

            if (IOperate.GetInstance.io_parameter[io_port].io_apply == 1)
            {
                if (io_is_connect == 1)
                {
                    IOperate.GetInstance.WriteByte(io_port, 0, 0);
                    IOperate.GetInstance.CloseDevice(IOperate.GetInstance.io_parameter[io_port]);
                }
            }

        }

    }
}
