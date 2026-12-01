using Bp.LogHelper;
using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using vision.Data;
using vision.Utils;
using static vision.AI_Measure;

namespace vision.Service
{
    class auto_run
    {
        private static auto_run _instance = null;
        public static auto_run GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new auto_run();
                }
                return _instance;
            }
        }

        private readonly ConcurrentQueue<HImageWrapper> _queue = new ConcurrentQueue<HImageWrapper>();
        private readonly ConcurrentQueue<HImageWrapper> _queue2 = new ConcurrentQueue<HImageWrapper>();
        private readonly ConcurrentQueue<HImageWrapper> _queue3 = new ConcurrentQueue<HImageWrapper>();

        public void Enqueue(HImageWrapper img) => _queue.Enqueue(img);
        public void Enqueue2(HImageWrapper img) => _queue2.Enqueue(img);
        public void Enqueue3(HImageWrapper img) => _queue3.Enqueue(img);

        //定义全局事件
        public delegate void SendEvenHandle_updata_interface(int view_layout, bool excute_results, ListViewNF list_view, int camera, int regedit);

        //声明任务
        static CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

        const int MAX_BUFFERS = 50;


        private bool isInit = false;
        public bool IsInit { get { return isInit; } }
        public bool ThreadRunning { get; set; }
        public bool b_updata_excute_time { get; set; }
        public bool b_switch_program { get; set; }
        public short pro_feed_back { get; set; } = 0;   //更新数据
        public bool b_updata_alarm_item { get; set; }
        public bool b_updata_close_alarm_item { get; set; }
        public bool b_save_identification_apply { get; set; }   //是否截图保存

        public bool b_updata_data { get; set; }   //更新数据

        FileOperate fileoperate = new FileOperate();

        public bool b_auto_view;

        //发送事件
        public event SendEvenHandle_updata_interface send_updata_interface_event;

        //相机号下面的触发号
        public bool[] img_busy = new bool[Memery_Operate.define_camera_no];
        public int[] run_trigger_no = new int[Memery_Operate.define_camera_no];
        public int[] img_memery_display = new int[10];
        public bool[] cam_state = new bool[Memery_Operate.define_camera_no];
        public bool mes_success;
        public double[,] auto_display_data = new double[Memery_Operate.define_camera_no, 5];
        long[] ccd_signal = new long[3];
        public int process_count;

        //多线程创建
        AutoResetEvent[] newImgEventCCD = new AutoResetEvent[Memery_Operate.define_camera_no];
        AutoResetEvent[] newResultsEventCCD = new AutoResetEvent[Memery_Operate.define_camera_no];
        ManualResetEvent[] containerIsFreeEventCCD = new ManualResetEvent[Memery_Operate.define_camera_no];
        ManualResetEvent delegatedStopEvent;

        Thread[] threadAcqCCD = new Thread[Memery_Operate.define_camera_no];
        Thread[] threadProcessCCD = new Thread[Memery_Operate.define_camera_no];
        Thread[] threadout_results = new Thread[Memery_Operate.define_camera_no];
        Mutex[] newImgMutex = new Mutex[Memery_Operate.define_camera_no];
        Mutex[] newImgMutex_data = new Mutex[Memery_Operate.define_camera_no];

        public ListViewNF[] listView_run = new ListViewNF[Memery_Operate.define_camera_no];

        //保存图片变量
        Queue<HObject>[] img_data_ok = new Queue<HObject>[Memery_Operate.define_camera_no];
        Queue<HObject>[] img_data_ng = new Queue<HObject>[Memery_Operate.define_camera_no];
        Queue<HObject>[] img_data_ok_identifying = new Queue<HObject>[Memery_Operate.define_camera_no];
        Queue<HObject>[] img_data_ng_identifying = new Queue<HObject>[Memery_Operate.define_camera_no];

        HObject[] save_img_ok = new HObject[Memery_Operate.define_camera_no];
        HObject[] save_img_ng = new HObject[Memery_Operate.define_camera_no];
        HObject[] save_img_ok_identifying = new HObject[Memery_Operate.define_camera_no];
        HObject[] save_img_ng_identifying = new HObject[Memery_Operate.define_camera_no];

        //窗体变量
        public HTuple[,] run_window = new HTuple[Memery_Operate.define_camera_no, Memery_Operate.define_regedit_no];
        public HTuple[,] run_window_dump = new HTuple[Memery_Operate.define_camera_no, Memery_Operate.define_regedit_no];
        public HWindow_Final[,] hwindow_handle = new HWindow_Final[Memery_Operate.define_camera_no, Memery_Operate.define_regedit_no];

        public long[] excute_time = new long[Memery_Operate.define_camera_no];
        public string[] s_move_data = new string[4];
        public bool b_points_busy, b_points_work, b_grab;
        public int step = 0;
        public int[] work_count = new int[3];
        public bool[] b_work_done = new bool[3];
        public bool[] b_saveimg = new bool[3];
        int[] ng_count = new int[3];
        Mutex ok_saveImgMutex = new Mutex();
        Mutex ng_saveImgMutex = new Mutex();
        private const int Camera3Index = 2;

        //时间统计
        Stopwatch[] sw_ccd = new Stopwatch[Memery_Operate.define_camera_no];

        public void Init()
        {
            CameraOperate.GetInstance.opencamera();      //连接相机

            init_listview();
            init_thread();

            communication.GetInstance.start();           //启动通讯模块

            isInit = true;
        }

        public void init_ai_model()
        {
            if (common_memory.GetInstance.tool_apply[10] == 1)
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    AI_Measure.GetInstance.init_ai_data(i);

                    for (int j = 0; j < 10; j++)
                    {
                        AI_Measure.GetInstance.get_area_table(i, 0, j);
                    }

                }

            }
        }
        private void init_listview()
        {
            for (int i = 0; i < Memery_Operate.define_camera_no; i++)
            {
                listView_run[i] = new ListViewNF();
                listView_run[i].FullRowSelect = true;
                listView_run[i].View = System.Windows.Forms.View.Details;
                listView_run[i].HeaderStyle = ColumnHeaderStyle.Nonclickable;
                listView_run[i].Columns.Add("检测模式", 70, HorizontalAlignment.Left);
                listView_run[i].Columns.Add("相机号", 50, HorizontalAlignment.Left);
                listView_run[i].Columns.Add("窗口号", 60, HorizontalAlignment.Left);
                listView_run[i].Columns.Add("测量数据", 250, HorizontalAlignment.Left);
                listView_run[i].Columns.Add("状态", 50, HorizontalAlignment.Left);
            }

            read_img_memery_display();
        }

        private void init_thread()
        {
            b_auto_view = true;

            int count = Memery_Operate.define_camera_no;

            delegatedStopEvent = new ManualResetEvent(false);

            for (int i = 0; i < count; i++)
            {
                ccd_signal[i] = 0;
                b_work_done[i] = true;
                s_move_data[i] = "";
                img_data_ok[i] = new Queue<HObject>();
                img_data_ng[i] = new Queue<HObject>();

                img_data_ok_identifying[i] = new Queue<HObject>();
                img_data_ng_identifying[i] = new Queue<HObject>();

                HOperatorSet.GenEmptyObj(out save_img_ok[i]);
                HOperatorSet.GenEmptyObj(out save_img_ng[i]);
                HOperatorSet.GenEmptyObj(out save_img_ok_identifying[i]);
                HOperatorSet.GenEmptyObj(out save_img_ng_identifying[i]);

                sw_ccd[i] = new Stopwatch();
                newImgMutex[i] = new Mutex();
                newImgMutex_data[i] = new Mutex();
                newImgEventCCD[i] = new AutoResetEvent(false);
                newResultsEventCCD[i] = new AutoResetEvent(false);
                containerIsFreeEventCCD[i] = new ManualResetEvent(false);

                containerIsFreeEventCCD[i].Set();

            }

            //根据系统设置画面数量创建对应的线程
            if (Memery_Operate.define_camera_no > SystemConfigure.GetInstance.SysConfigurePara.view_layout + 1) count = SystemConfigure.GetInstance.SysConfigurePara.view_layout;
            else count = Memery_Operate.define_camera_no - 1;

            switch (count)
            {
                case 0:
                    {
                        threadAcqCCD[0] = new Thread(new ThreadStart(ImgAcqRunCCD1));
                        threadProcessCCD[0] = new Thread(new ThreadStart(ImgProcessCCD1));
                        threadout_results[0] = new Thread(new ThreadStart(out_results1));
                        threadAcqCCD[0].IsBackground = true;
                        threadProcessCCD[0].IsBackground = true;
                        threadout_results[0].IsBackground = true;
                        threadAcqCCD[0].Start();
                        threadProcessCCD[0].Start();
                        threadout_results[0].Start();
                        break;
                    }
                case 1:
                    {
                        threadAcqCCD[0] = new Thread(new ThreadStart(ImgAcqRunCCD1));
                        threadAcqCCD[1] = new Thread(new ThreadStart(ImgAcqRunCCD2));
                        threadProcessCCD[0] = new Thread(new ThreadStart(ImgProcessCCD1));
                        threadProcessCCD[1] = new Thread(new ThreadStart(ImgProcessCCD2));
                        threadAcqCCD[0].IsBackground = true;
                        threadAcqCCD[1].IsBackground = true;
                        threadProcessCCD[0].IsBackground = true;
                        threadProcessCCD[1].IsBackground = true;
                        threadAcqCCD[0].Start();
                        threadAcqCCD[1].Start();
                        threadProcessCCD[0].Start();
                        threadProcessCCD[1].Start();
                        break;
                    }
                case 2:
                    {
                        threadAcqCCD[0] = new Thread(new ThreadStart(ImgAcqRunCCD1));
                        threadAcqCCD[1] = new Thread(new ThreadStart(ImgAcqRunCCD2));
                        threadAcqCCD[2] = new Thread(new ThreadStart(ImgAcqRunCCD3));
                        threadProcessCCD[0] = new Thread(new ThreadStart(ImgProcessCCD1));
                        threadProcessCCD[1] = new Thread(new ThreadStart(ImgProcessCCD2));
                        threadProcessCCD[2] = new Thread(new ThreadStart(ImgProcessCCD3));
                        //threadout_results[0] = new Thread(new ThreadStart(out_results1));
                        //threadout_results[1] = new Thread(new ThreadStart(out_results2));
                        //threadout_results[2] = new Thread(new ThreadStart(out_results3));
                        threadAcqCCD[0].IsBackground = true;
                        threadAcqCCD[1].IsBackground = true;
                        threadAcqCCD[2].IsBackground = true;
                        threadProcessCCD[0].IsBackground = true;
                        threadProcessCCD[1].IsBackground = true;
                        threadProcessCCD[2].IsBackground = true;
                        //threadout_results[0].IsBackground = true;
                        //threadout_results[1].IsBackground = true;
                        //threadout_results[2].IsBackground = true;

                        if (!GlobalVariables.analog_mode)
                        {
                            threadAcqCCD[0].Start();
                            threadAcqCCD[1].Start();
                            threadAcqCCD[2].Start();
                        }


                        threadProcessCCD[0].Start();
                        threadProcessCCD[1].Start();
                        threadProcessCCD[2].Start();

                        //threadout_results[0].Start();
                        //threadout_results[1].Start();
                        //threadout_results[2].Start();
                        break;
                    }
                case 3:
                    {
                        threadAcqCCD[0] = new Thread(new ThreadStart(ImgAcqRunCCD1));
                        threadAcqCCD[1] = new Thread(new ThreadStart(ImgAcqRunCCD2));
                        threadAcqCCD[2] = new Thread(new ThreadStart(ImgAcqRunCCD3));
                        threadAcqCCD[3] = new Thread(new ThreadStart(ImgAcqRunCCD4));
                        threadProcessCCD[0] = new Thread(new ThreadStart(ImgProcessCCD1));
                        threadProcessCCD[1] = new Thread(new ThreadStart(ImgProcessCCD2));
                        threadProcessCCD[2] = new Thread(new ThreadStart(ImgProcessCCD3));
                        threadProcessCCD[3] = new Thread(new ThreadStart(ImgProcessCCD4));
                        threadAcqCCD[0].IsBackground = true;
                        threadAcqCCD[1].IsBackground = true;
                        threadAcqCCD[2].IsBackground = true;
                        threadAcqCCD[3].IsBackground = true;
                        threadProcessCCD[0].IsBackground = true;
                        threadProcessCCD[1].IsBackground = true;
                        threadProcessCCD[2].IsBackground = true;
                        threadProcessCCD[3].IsBackground = true;
                        threadAcqCCD[0].Start();
                        threadAcqCCD[1].Start();
                        threadAcqCCD[2].Start();
                        threadAcqCCD[3].Start();
                        threadProcessCCD[0].Start();
                        threadProcessCCD[1].Start();
                        threadProcessCCD[2].Start();
                        threadProcessCCD[3].Start();
                        break;
                    }
                case 4:
                    {
                        threadAcqCCD[0] = new Thread(new ThreadStart(ImgAcqRunCCD1));
                        threadAcqCCD[1] = new Thread(new ThreadStart(ImgAcqRunCCD2));
                        threadAcqCCD[2] = new Thread(new ThreadStart(ImgAcqRunCCD3));
                        threadAcqCCD[3] = new Thread(new ThreadStart(ImgAcqRunCCD4));
                        threadAcqCCD[4] = new Thread(new ThreadStart(ImgAcqRunCCD5));
                        threadProcessCCD[0] = new Thread(new ThreadStart(ImgProcessCCD1));
                        threadProcessCCD[1] = new Thread(new ThreadStart(ImgProcessCCD2));
                        threadProcessCCD[2] = new Thread(new ThreadStart(ImgProcessCCD3));
                        threadProcessCCD[3] = new Thread(new ThreadStart(ImgProcessCCD4));
                        threadProcessCCD[4] = new Thread(new ThreadStart(ImgProcessCCD5));
                        threadAcqCCD[0].IsBackground = true;
                        threadAcqCCD[1].IsBackground = true;
                        threadAcqCCD[2].IsBackground = true;
                        threadAcqCCD[3].IsBackground = true;
                        threadAcqCCD[4].IsBackground = true;
                        threadProcessCCD[0].IsBackground = true;
                        threadProcessCCD[1].IsBackground = true;
                        threadProcessCCD[2].IsBackground = true;
                        threadProcessCCD[3].IsBackground = true;
                        threadProcessCCD[4].IsBackground = true;
                        threadAcqCCD[0].Start();
                        threadAcqCCD[1].Start();
                        threadAcqCCD[2].Start();
                        threadAcqCCD[3].Start();
                        threadAcqCCD[4].Start();
                        threadProcessCCD[0].Start();
                        threadProcessCCD[1].Start();
                        threadProcessCCD[2].Start();
                        threadProcessCCD[3].Start();
                        threadProcessCCD[4].Start();
                        break;
                    }
                case 5:
                    {
                        threadAcqCCD[0] = new Thread(new ThreadStart(ImgAcqRunCCD1));
                        threadAcqCCD[1] = new Thread(new ThreadStart(ImgAcqRunCCD2));
                        threadAcqCCD[2] = new Thread(new ThreadStart(ImgAcqRunCCD3));
                        threadAcqCCD[3] = new Thread(new ThreadStart(ImgAcqRunCCD4));
                        threadAcqCCD[4] = new Thread(new ThreadStart(ImgAcqRunCCD5));
                        threadAcqCCD[5] = new Thread(new ThreadStart(ImgAcqRunCCD6));
                        threadProcessCCD[0] = new Thread(new ThreadStart(ImgProcessCCD1));
                        threadProcessCCD[1] = new Thread(new ThreadStart(ImgProcessCCD2));
                        threadProcessCCD[2] = new Thread(new ThreadStart(ImgProcessCCD3));
                        threadProcessCCD[3] = new Thread(new ThreadStart(ImgProcessCCD4));
                        threadProcessCCD[4] = new Thread(new ThreadStart(ImgProcessCCD5));
                        threadProcessCCD[5] = new Thread(new ThreadStart(ImgProcessCCD6));
                        threadAcqCCD[0].IsBackground = true;
                        threadAcqCCD[1].IsBackground = true;
                        threadAcqCCD[2].IsBackground = true;
                        threadAcqCCD[3].IsBackground = true;
                        threadAcqCCD[4].IsBackground = true;
                        threadAcqCCD[5].IsBackground = true;
                        threadProcessCCD[0].IsBackground = true;
                        threadProcessCCD[1].IsBackground = true;
                        threadProcessCCD[2].IsBackground = true;
                        threadProcessCCD[3].IsBackground = true;
                        threadProcessCCD[4].IsBackground = true;
                        threadProcessCCD[5].IsBackground = true;
                        threadAcqCCD[0].Start();
                        threadAcqCCD[1].Start();
                        threadAcqCCD[2].Start();
                        threadAcqCCD[3].Start();
                        threadAcqCCD[4].Start();
                        threadAcqCCD[5].Start();
                        threadProcessCCD[0].Start();
                        threadProcessCCD[1].Start();
                        threadProcessCCD[2].Start();
                        threadProcessCCD[3].Start();
                        threadProcessCCD[4].Start();
                        threadProcessCCD[5].Start();
                        break;
                    }
                default: break;
            }

            img_save_img_task();
            task_excute_points2();
            set_camera_mode();

            ThreadRunning = false;
        }

        private bool IsCamera3PointIgnored(int camera)
        {
            return camera == Camera3Index;
        }

        private bool IsAllActiveCamerasNg()
        {
            if (cam_state[0] || cam_state[1]) return false;

            return IsCamera3PointIgnored(Camera3Index) || !cam_state[Camera3Index];
        }

        public void ResetPointRuntimeState()
        {
            step = 0;
            b_points_work = false;
            b_points_busy = false;

            for (int i = 0; i < s_move_data.Length; i++)
            {
                s_move_data[i] = string.Empty;
            }

            for (int i = 0; i < ccd_signal.Length; i++)
            {
                ccd_signal[i] = 0;
            }
        }

        public void ResetRunRuntimeState()
        {
            for (int i = 0; i < work_count.Length; i++)
            {
                work_count[i] = 0;
                b_work_done[i] = true;
                b_saveimg[i] = false;
                ng_count[i] = 0;
            }

            ResetPointRuntimeState();
        }

        public void set_font(HTuple WindowHandle)
        {

        }

        //执行数据移位操作
        private void data_displacement(ref string sourse_data, int move_no)
        {
            //DiagnosticLogger.WriteLog($"[移位寄存器] NG PUSH '1' | 前长度={sourse_data.Length} | 目标={move_no}");

            if (string.IsNullOrEmpty(sourse_data))
            {
                sourse_data = new string('0', move_no) + "1";
            }
            else
            {
                sourse_data = sourse_data + "1";                // 最低位补1（因为右移是最低位先出）
                if (sourse_data.Length > move_no + 1)
                    sourse_data = sourse_data.Substring(1);     // 去最高位，保持长度
            }

           // DiagnosticLogger.WriteLog($"[移位寄存器] PUSH后 = '{sourse_data}' (长度={sourse_data.Length})");
        }

        // 输出移位（每来一颗新料调用一次，检查是否该打点）
        private bool data_displacement_out(ref string sourse_data, int move_no)
        {
            if (string.IsNullOrEmpty(sourse_data)) return false;

           // DiagnosticLogger.WriteLog($"[移位寄存器] SHIFT前 = '{sourse_data}' (长度={sourse_data.Length})");

            bool bit_flag = false;
            if (sourse_data.Length > move_no)
            {
                string lastBit = sourse_data.Substring(sourse_data.Length - 1, 1);
                if (lastBit == "1")
                {
                    bit_flag = true;
                    //DiagnosticLogger.WriteLog("[移位寄存器] 最低位为1 → 触发打点！");
                }

                // 右移：去最低位，在最高位补0
                sourse_data = "0" + sourse_data.Substring(0, sourse_data.Length - 1);
            }
            else
            {
                // 长度不够 → 补0
                sourse_data = "0" + sourse_data;
            }

            // 强制限制长度不超过 move_no + 1
            if (sourse_data.Length > move_no + 1)
                sourse_data = sourse_data.Substring(0, move_no + 1);

            //DiagnosticLogger.WriteLog($"[移位寄存器] SHIFT后 = '{sourse_data}' | 是否触发 = {bit_flag}");

            return bit_flag;
        }

        //保存图片
        public async void img_save_img_task()
        {
            int day_limit, root_path;
            HObject[] img_ok = new HObject[10];
            HObject[] img_ng = new HObject[10];

            for (int i = 0; i < 9; i++)
            {
                HOperatorSet.GenEmptyObj(out img_ok[i]);
                HOperatorSet.GenEmptyObj(out img_ng[i]);
            }
            await Task.Run(() =>
            {
                while (!cancelTokenSource.IsCancellationRequested)
                {
                    day_limit = SystemConfigure.GetInstance.SysConfigurePara.img_save_day;
                    root_path = SystemConfigure.GetInstance.SysConfigurePara.save_path;

                    for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                    {
                        if (img_data_ok[i].Count > 0)
                        {
                            ok_saveImgMutex.WaitOne();

                            img_ok[i] = img_data_ok[i].Dequeue();   //从队列中取出 
                            CameraOperate.GetInstance.SaveImage(img_ok[i], i, true, day_limit, root_path);

                            if (img_data_ok_identifying[i].Count > 0)
                            {

                                img_ok[i] = img_data_ok_identifying[i].Dequeue();   //从队列中取出 
                                CameraOperate.GetInstance.SaveImage(img_ok[i], i, true, day_limit, root_path);
                            }

                            ok_saveImgMutex.ReleaseMutex();

                        }

                        if (img_data_ng[i].Count > 0)
                        {
                            ng_saveImgMutex.WaitOne();

                            img_ng[i] = img_data_ng[i].Dequeue();   //从队列中取出 
                            CameraOperate.GetInstance.SaveImage(img_ng[i], i, false, day_limit, root_path);

                            if (img_data_ng_identifying[i].Count > 0)
                            {
                                img_ng[i] = img_data_ng_identifying[i].Dequeue();   //从队列中取出 
                                CameraOperate.GetInstance.SaveImage(img_ng[i], i, false, day_limit, root_path);
                            }

                            ng_saveImgMutex.ReleaseMutex();
                        }
                    }


                    CameraOperate.GetInstance.check_save_folder(root_path, day_limit);

                    if (delegatedStopEvent.WaitOne(0, true)) break;
                    Thread.Sleep(50);

                }
            });
        }

        //打点流程
        public async void task_excute_points()
        {
            await Task.Run(() =>
            {
                while (!cancelTokenSource.IsCancellationRequested)
                {
                    if (GlobalVariables.ingore_point)
                    {
                        if (b_points_work)
                        {
                            DiagnosticLogger.WriteLog("[打点诊断] 已勾选忽略打点，强制跳过本次任务");
                            b_points_work = false;
                            b_points_busy = false;
                        }
                        Thread.Sleep(10);
                        continue;
                    }

                    if (b_points_work)
                    {
                        DiagnosticLogger.WriteLog(
                            $"[打点诊断] ★ 收到打点信号 ★ 当前step={step} | busy={b_points_busy}");

                        if (step == 0)
                        {
                            b_points_busy = true;
                            DiagnosticLogger.WriteLog("[打点诊断] Step 0: 开始停机 axis_stop(1)");
                            motion_control.GetInstance.axis_stop(1);
                            Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time);
                            step = 1;
                        }
                        else if (step == 1)
                        {
                            if (!communication.GetInstance.axis_status[0, 3])
                            {
                                communication.GetInstance.in_out_state[0] = true;
                                DiagnosticLogger.WriteLog("[打点诊断] Step 1: 气缸伸出信号已发出！");
                                Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time2);
                                step = 2;
                                DiagnosticLogger.WriteLog("[打点诊断] Step 1: 开始打点");
                            }
                        }
                        else if (step == 2)
                        {
                            communication.GetInstance.in_out_state[0] = false;
                            DiagnosticLogger.WriteLog("[打点诊断] Step 2: 气缸收回信号已发出");
                            Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time3);
                            step = 3;
                        }
                        else if (step == 3)
                        {
                            step = 0;
                            DiagnosticLogger.WriteLog("[打点诊断] Step 3: 打点完成！（一次打点结束）");
                            b_points_busy = false;
                            b_points_work = false;
                        }
                    }

                    if (delegatedStopEvent.WaitOne(0, true)) break;
                    Thread.Sleep(1);
                }
            });
        }
        public async void task_excute_points1()
        {
            await Task.Run(() =>
            {
                while (!cancelTokenSource.IsCancellationRequested)
                {
                    if (GlobalVariables.ingore_point)
                    {
                        if (b_points_work)
                        {
                            DiagnosticLogger.WriteLog("[打点诊断] 已勾选忽略打点，强制跳过本次打点任务");
                            b_points_work = false;
                            b_points_busy = false;
                        }
                        Thread.Sleep(10);
                        continue;
                    }

                    if (b_points_work)
                    {
                        DiagnosticLogger.WriteLog(
                            $"[打点诊断] ★ 收到打点信号 ★ 当前step={step} | busy={b_points_busy}");

                        if (step == 0)
                        {
                            b_points_busy = true;
                            DiagnosticLogger.WriteLog("[打点诊断] Step 0: 开始停机 axis_stop(1)");
                            motion_control.GetInstance.axis_stop(1);
                            Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time);
                            step = 1;
                        }
                        else if (step == 1)
                        {
                            if (!communication.GetInstance.axis_status[0, 3])
                            {
                                communication.GetInstance.in_out_state[0] = true;
                                DiagnosticLogger.WriteLog("[打点诊断] Step 1: 气缸伸出信号已发出！（in_out_state[0]=true）");
                                Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time2);
                                step = 2;
                                DiagnosticLogger.WriteLog("[打点诊断] Step 1: 开始打点");
                            }
                        }
                        else if (step == 2)
                        {
                            communication.GetInstance.in_out_state[0] = false;
                            DiagnosticLogger.WriteLog("[打点诊断] Step 2: 气缸收回信号已发出");
                            Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time3);
                            step = 3;
                        }
                        else if (step == 3)
                        {
                            step = 0;
                            DiagnosticLogger.WriteLog("[打点诊断] Step 3: 打点完成！（一次打点结束）");
                            b_points_busy = false;
                            b_points_work = false;
                        }
                    }

                    if (delegatedStopEvent.WaitOne(0, true)) break;
                    Thread.Sleep(1);
                }
            });
        }

        public async void task_excute_points2()
        {
            await Task.Run(() =>
            {
                while (!cancelTokenSource.IsCancellationRequested)
                {
                    if (GlobalVariables.ingore_point)
                    {
                        if (b_points_work)
                        {
                            //DiagnosticLogger.WriteLog("[打点诊断] 已勾选忽略打点，强制跳过本次任务");
                            b_points_work = false;
                            b_points_busy = false;
                        }
                        Thread.Sleep(10);
                        continue;
                    }

                    if (b_points_work)
                    {
                       // DiagnosticLogger.WriteLog($"[打点诊断] ★ 收到打点信号 ★ 当前step={step} | busy={b_points_busy}");

                        b_points_busy = true;

                        motion_control.GetInstance.axis_stop(1);
                        //DiagnosticLogger.WriteLog("[打点诊断] Step 0: 开始停机 axis_stop(1)");

                        Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time);

                        while (true)
                        {
                            if (!communication.GetInstance.axis_status[0, 3])
                            {
                                communication.GetInstance.in_out_state[0] = true;
                                //DiagnosticLogger.WriteLog("[打点诊断] Step 1: 气缸伸出信号已发出！");

                                Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time2);

                               // DiagnosticLogger.WriteLog("[打点诊断] Step 1: 开始打点");

                                communication.GetInstance.in_out_state[0] = false;
                               // DiagnosticLogger.WriteLog("[打点诊断] Step 2: 气缸收回信号已发出");

                                break;
                            }
                        }
                        ;


                        Thread.Sleep(SystemConfigure.GetInstance.system_configure.delay_time3);

                        communication.GetInstance.WakeImmediately();

                       // DiagnosticLogger.WriteLog("[打点诊断] Step 3: 打点完成！（一次打点结束）");
                        b_points_busy = false;
                        b_points_work = false;

                    }
                    else
                    {
                        IOperate.GetInstance.QueryPerformance_delay_time(1);
                    }

                    if (delegatedStopEvent.WaitOne(0, true)) break;

                }
            });
        }

        private void reset_encoder()
        {
            motion_control.GetInstance.axis_stop(1);
            motion_control.GetInstance.reset_encoder(1);
            motion_control.GetInstance.comparison_stop(1);
            motion_control.GetInstance.set_comparison(1, 0, SystemConfigure.GetInstance.SysConfigurePara.set_pluse);
        }

        public async void set_camera_mode()
        {
            await Task.Run(() =>
            {
                while (!cancelTokenSource.IsCancellationRequested)
                {
                    if (b_grab && Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.run)
                    {
                        CameraOperate.GetInstance.set_trigger(0);
                        CameraOperate.GetInstance.set_trigger(1);
                        CameraOperate.GetInstance.set_trigger(2);
                    }

                    if (delegatedStopEvent.WaitOne(0, true)) break;
                    Thread.Sleep(100);

                }
            });
        }

        private void display_set_img(HObject image)
        {
            try
            {
                common_memory.GetInstance.template_img[0].Dispose();
                HOperatorSet.CopyObj(image, out common_memory.GetInstance.template_img[0], 1, -1);

                HOperatorSet.SetWindowParam(common_memory.GetInstance.SettingWindow, "flush", "true");  //close display
                common_memory.GetInstance.HWindow_port.var_add_image(common_memory.GetInstance.template_img[0]);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], common_memory.GetInstance.SettingWindow);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clear_data(int camera)
        {
            b_saveimg[camera] = false;
            work_count[camera] = 0;
            b_work_done[camera] = true;

            CapacityData.GetInstance.capacity_statistical_data[camera].total_count = 0;
            CapacityData.GetInstance.capacity_statistical_data[camera].ok_count = 0;
            CapacityData.GetInstance.capacity_statistical_data[camera].ng_count = 0;
        }

        private bool should_skip_save_and_count_for_empty_material(int camera)
        {
            return AI_Measure.GetInstance.is_empty_material_detected(camera);
        }

        private void logical_judgment(int camera)
        {
            bool skip_save_and_count = should_skip_save_and_count_for_empty_material(camera);

            // 第一颗料进来时重置“已完成”标志
            if (b_work_done[camera] && cam_state[camera])
                b_work_done[camera] = false;

            b_saveimg[camera] = false;
            if (!b_work_done[camera] && !skip_save_and_count)
            {
                b_saveimg[camera] = true;
                work_count[camera]++;
            }

            if (!skip_save_and_count && work_count[camera] == 1)
                init_statistical_data(camera);

            if (work_count[camera] >= SystemConfigure.GetInstance.system_configure.packag_count - 10)
                b_work_done[camera] = true;

            if (!cam_state[camera])
            {
                ng_count[camera]++;

                // 报警逻辑（保持原样）
                if (b_work_done[camera])
                {
                    if (ng_count[camera] >= 5) clear_data(camera);
                    if (ng_count[camera] >= 300)
                    {
                        GlobalVariables.b_alarm_stop = true;
                        ng_count[camera] = 0;
                    }
                }
                else
                {
                    if (camera == 0 && ng_count[camera] >= 20)
                    {
                        ng_count[camera] = 0;
                        GlobalVariables.b_alarm_stop = true;

                        if (IsAllActiveCamerasNg())
                        {
                            CapacityData.GetInstance.clear_capacity_statistical_data();
                            ResetRunRuntimeState();
                            GlobalVariables.b_updata_clear_data = true;
                            GlobalVariables.b_clear = true;
                        }
                    }
                }
            }
            else
            {
                ng_count[camera] = 0;
            }

            // 更新统计数据
            if (!b_work_done[camera] && !skip_save_and_count)
                set_statistical_data(cam_state[camera], camera);
        }

        private void ImgAcqRunCCD1()
        {
            HObject image;

            CAMERA_PARAMETER parameter = new CAMERA_PARAMETER();
            HOperatorSet.GenEmptyObj(out image);

            while (true)
            {

                //硬件触发
                if (CameraOperate.GetInstance.GrabImage(ref image, 1, 0, CameraOperate.GetInstance.camera_parameter[0, run_trigger_no[0]].ImageRotate))
                {

                    if (b_auto_view)
                    {

                      

                        if (ThreadRunning)
                        {

                            if (SystemConfigure.GetInstance.system_configure.move1 != 0) ccd_signal[0] = ccd_signal[0] >> 1;
                            if ((ccd_signal[0] & 1) == 1)
                            {
                                bool ng_alarm = true;
                                if (GlobalVariables.ingore_point) ng_alarm = false;
                                if (ng_alarm) enter_point();
                            }

                            //bool ng_alarm = data_displacement_out(ref s_move_data[0], SystemConfigure.GetInstance.system_configure.move1);
                            //if (GlobalVariables.ingore_point) ng_alarm = false;
                            //if (ng_alarm) enter_point();

                            process_count++;
                        }

                        Enqueue(new HImageWrapper(image));
                    }
                    else
                    {
                        if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.camera || Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.motion)
                        {
                            display_set_img(image);
                        }
                    }

                }

                if (delegatedStopEvent.WaitOne(0, true)) break;
                IOperate.GetInstance.QueryPerformance_delay_time(1);

            }//end while

            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[0].Reset();
            return;
        }

        private void ImgAcqRunCCD2()
        {
            HObject image;
            HOperatorSet.GenEmptyObj(out image);

            while (true)
            {
                if (CameraOperate.GetInstance.GrabImage(ref image, 1, 1, CameraOperate.GetInstance.camera_parameter[1, run_trigger_no[1]].ImageRotate))
                {
                    if (b_auto_view)
                    {
                        if (ThreadRunning)
                        {
                            if (SystemConfigure.GetInstance.system_configure.move2 != 0) ccd_signal[1] = ccd_signal[1] >> 1;
                            if ((ccd_signal[1] & 1) == 1)
                            {
                                bool ng_alarm = true;
                                if (GlobalVariables.ingore_point) ng_alarm = false;
                                if (ng_alarm) enter_point();
                            }

                            //bool ng_alarm = data_displacement_out(ref s_move_data[1], SystemConfigure.GetInstance.system_configure.move2);
                            //if (GlobalVariables.ingore_point) ng_alarm = false;
                            //if (ng_alarm) enter_point();

                        }

                        Enqueue2(new HImageWrapper(image));

                    }
                    else
                    {
                        if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.camera || Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.motion)
                        {
                            display_set_img(image);
                        }
                    }


                }

                if (delegatedStopEvent.WaitOne(0, true)) break;
                IOperate.GetInstance.QueryPerformance_delay_time(1);

            }//end while

            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[0].Reset();
            return;
        }

        private void ImgAcqRunCCD3()
        {
            HObject image;
            HOperatorSet.GenEmptyObj(out image);

            while (true)
            {
                if (CameraOperate.GetInstance.GrabImage(ref image, 1, 2, CameraOperate.GetInstance.camera_parameter[2, run_trigger_no[2]].ImageRotate))
                {
                    if (b_auto_view)
                    {

                        Enqueue3(new HImageWrapper(image));

                        if (ThreadRunning)
                        {
                            //bool ng_alarm = data_displacement_out(ref s_move_data[2], SystemConfigure.GetInstance.system_configure.move3);
                            //if (GlobalVariables.ingore_point) ng_alarm = false;
                            //if (ng_alarm) enter_point();

                        }
                    }
                    else
                    {
                        if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.camera || Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.motion)
                        {
                            display_set_img(image);
                        }
                    }


                }
                if (delegatedStopEvent.WaitOne(0, true)) break;
                IOperate.GetInstance.QueryPerformance_delay_time(1);

            }//end while

            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[0].Reset();
            return;
        }

        private void ImgAcqRunCCD4()
        {
            HObject image;

            int current1, last1;
            current1 = last1 = 0;

            HOperatorSet.GenEmptyObj(out image);

            while (true)
            {
                try
                {
                    if (ThreadRunning)  //线程正在运行
                    {
                        containerIsFreeEventCCD[3].WaitOne();

                        if (SystemConfigure.GetInstance.SysConfigurePara.trigger_mode == 0)   //软件触发
                        {

                        }
                        else    //硬件触发
                        {
                            if (CameraOperate.GetInstance.GrabImage(ref image, 1, 3, CameraOperate.GetInstance.camera_parameter[3, run_trigger_no[3]].ImageRotate))
                            {
                                reset_io_state(0, 3);

                                newImgMutex[3].WaitOne();

                                common_memory.GetInstance.run_img[3][run_trigger_no[3]][0].Dispose();
                                HOperatorSet.CopyObj(image, out common_memory.GetInstance.run_img[3][run_trigger_no[3]][0], 1, -1);

                                newImgMutex[3].ReleaseMutex();

                                newImgEventCCD[3].Set();

                                if (SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time != 0)
                                    IOperate.GetInstance.QueryPerformance_delay_time(SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time);
                            }
                        }

                    }//if (ThreadRunning)  //线程正在运行

                }//try
                catch (System.Exception ex)
                {
                    LogHelper.Error("相机4采集失败:" + ex.Message);
                }

                if (delegatedStopEvent.WaitOne(0, true)) break;

                Thread.Sleep(1);

            }//end while

            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[0].Reset();
            return;
        }

        private void ImgAcqRunCCD5()
        {
            HObject image;

            int current1, last1;
            current1 = last1 = 0;

            HOperatorSet.GenEmptyObj(out image);

            while (true)
            {
                try
                {
                    if (ThreadRunning)  //线程正在运行
                    {
                        containerIsFreeEventCCD[4].WaitOne();

                        if (SystemConfigure.GetInstance.SysConfigurePara.trigger_mode == 0)   //软件触发
                        {
                            current1 = Convert.ToInt16(communication.GetInstance.io_in[4]);
                            if (current1 > 0)
                            {
                                if (current1 > last1)
                                {
                                    reset_io_state(0, 4);

                                    run_trigger_no[4] = 0;

                                    //检测该注册图片下内存的选择是否正确
                                    check_img_display_memery(4, run_trigger_no[4]);

                                    CAMERA_PARAMETER parameter = CameraOperate.GetInstance.camera_parameter[4, run_trigger_no[4]];
                                    CameraOperate.GetInstance.Set_CamShutter(parameter, 4);

                                    if (parameter.DelayTime != 0) Thread.Sleep(parameter.DelayTime);

                                    if (CameraOperate.GetInstance.GrabImage(ref common_memory.GetInstance.run_img[4][run_trigger_no[4]][0], 0, 4, parameter.ImageRotate))
                                    {

                                        newImgEventCCD[4].Set();
                                    }
                                }
                            }
                            last1 = current1;


                        }
                        else    //硬件触发
                        {
                            if (CameraOperate.GetInstance.GrabImage(ref image, 1, 4, CameraOperate.GetInstance.camera_parameter[4, run_trigger_no[4]].ImageRotate))
                            {
                                reset_io_state(0, 4);

                                newImgMutex[4].WaitOne();

                                common_memory.GetInstance.run_img[4][run_trigger_no[4]][0].Dispose();
                                HOperatorSet.CopyObj(image, out common_memory.GetInstance.run_img[4][run_trigger_no[4]][0], 1, -1);

                                newImgMutex[4].ReleaseMutex();

                                newImgEventCCD[4].Set();

                                if (SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time != 0)
                                    IOperate.GetInstance.QueryPerformance_delay_time(SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time);
                            }
                        }

                    }//if (ThreadRunning)  //线程正在运行

                }//try
                catch (System.Exception ex)
                {
                    LogHelper.Error("相机5采集失败:" + ex.Message);

                }

                if (delegatedStopEvent.WaitOne(0, true)) break;

                Thread.Sleep(1);

            }//end while

            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[0].Reset();
            return;
        }

        private void ImgAcqRunCCD6()
        {
            HObject image;

            int current1, last1;
            current1 = last1 = 0;

            HOperatorSet.GenEmptyObj(out image);

            while (true)
            {
                try
                {
                    if (ThreadRunning)  //线程正在运行
                    {
                        containerIsFreeEventCCD[5].WaitOne();

                        if (SystemConfigure.GetInstance.SysConfigurePara.trigger_mode == 0)   //软件触发
                        {
                            current1 = Convert.ToInt16(communication.GetInstance.io_in[5]);
                            if (current1 > 0)
                            {
                                if (current1 > last1)
                                {
                                    reset_io_state(0, 5);

                                    run_trigger_no[5] = 0;
                                    //检测该注册图片下内存的选择是否正确
                                    check_img_display_memery(5, run_trigger_no[5]);

                                    CAMERA_PARAMETER parameter = CameraOperate.GetInstance.camera_parameter[5, run_trigger_no[5]];
                                    CameraOperate.GetInstance.Set_CamShutter(parameter, 5);

                                    if (parameter.DelayTime != 0) Thread.Sleep(parameter.DelayTime);

                                    if (CameraOperate.GetInstance.GrabImage(ref common_memory.GetInstance.run_img[5][run_trigger_no[5]][0], 0, 5, parameter.ImageRotate))
                                    {

                                        newImgEventCCD[5].Set();
                                    }
                                }
                            }
                            last1 = current1;


                        }
                        else    //硬件触发
                        {
                            if (CameraOperate.GetInstance.GrabImage(ref image, 1, 5, CameraOperate.GetInstance.camera_parameter[5, run_trigger_no[5]].ImageRotate))
                            {
                                reset_io_state(0, 5);

                                newImgMutex[5].WaitOne();

                                common_memory.GetInstance.run_img[5][run_trigger_no[5]][0].Dispose();
                                HOperatorSet.CopyObj(image, out common_memory.GetInstance.run_img[5][run_trigger_no[5]][0], 1, -1);

                                newImgMutex[5].ReleaseMutex();

                                newImgEventCCD[5].Set();

                                if (SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time != 0)
                                    IOperate.GetInstance.QueryPerformance_delay_time(SystemConfigure.GetInstance.SysConfigurePara.trigger_interval_time);
                            }
                        }

                    }//if (ThreadRunning)  //线程正在运行

                }//try
                catch (System.Exception ex)
                {
                    LogHelper.Error("相机6采集失败:" + ex.Message);
                }

                if (delegatedStopEvent.WaitOne(0, true)) break;

                Thread.Sleep(1);

            }//end while

            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[0].Reset();
            return;
        }

        private void ImgProcessCCD1()
        {

            HObject s_img;
            HObject[] img = new HObject[20];
            string[] local_tool_results = new string[5];

            HOperatorSet.GenEmptyObj(out s_img);
            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out img[i]);

            while (true)   //相机1已拍照
            {

                if (_queue.TryDequeue(out HImageWrapper wrap))
                {
                    img[0] = wrap.Image;   // 直接拿

                    if (run_window[0, run_trigger_no[0]] != null)
                    {
                        excute_trigger(img, run_window[0, run_trigger_no[0]], false, 0, run_trigger_no[0], img_memery_display[0], ref listView_run[0], true);

                        containerIsFreeEventCCD[0].Set();  //处理完成
                        img_busy[0] = false;

                        if (ThreadRunning)
                        {
                            //判断第一颗料进来了
                            logical_judgment(0);

                            if (!cam_state[0] && !b_work_done[0])
                            {
                                //DiagnosticLogger.WriteLog("[移位诊断] 相机0 NG → 执行移位（寄存器置1）");
                                data_displacement(ref s_move_data[0], SystemConfigure.GetInstance.system_configure.move1);

                                if (SystemConfigure.GetInstance.system_configure.move1 == 0) ccd_signal[0] = 1;
                                else ccd_signal[0] = ((long)1 << SystemConfigure.GetInstance.system_configure.move1) | ccd_signal[0];
                            }

                            if (b_saveimg[0]) excute_add_save_img(img[0], cam_state[0], 0, run_trigger_no[0]);
                            newResultsEventCCD[0].Set();
                        }

                        //界面更新数据
                        send_updata_interface_event(SystemConfigure.GetInstance.SysConfigurePara.view_layout, cam_state[0], listView_run[0], 0, run_trigger_no[0]);
                    }

                    wrap.Dispose();
                }
                else
                {
                    Thread.Sleep(1);
                }
                if (delegatedStopEvent.WaitOne(0, true)) break;
            }
            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[0].Reset();
            return;
        }


        private void ImgProcessCCD2()
        {

            HObject s_img;
            HObject[] img = new HObject[20];
            string[] local_tool_results = new string[5];

            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out img[i]);
            HOperatorSet.GenEmptyObj(out s_img);

            while (true)   //相机1已拍照
            {
                if (_queue2.TryDequeue(out HImageWrapper wrap))
                {

                    img[0] = wrap.Image;   // 直接拿

                    //containerIsFreeEventCCD[1].Reset();

                    //newImgMutex[1].WaitOne();
                    //img[0].Dispose();
                    //HOperatorSet.CopyObj(common_memory.GetInstance.run_img[1][run_trigger_no[1]][0], out img[0], 1, -1);
                    //newImgMutex[1].ReleaseMutex();

                    //加载图像内存
                    //common_memory.GetInstance.auto_load_img_memery(ref img, 0, 1, run_trigger_no[1]);

                    if (run_window[1, run_trigger_no[1]] != null)
                    {
                        excute_trigger(img, run_window[1, run_trigger_no[1]], false, 1, run_trigger_no[1], img_memery_display[1], ref listView_run[1], true);

                        containerIsFreeEventCCD[1].Set();  //处理完成

                        if (ThreadRunning)
                        {
                            //判断第一颗料进来了
                            logical_judgment(1);

                            //拍摄到NG了，则需要移位
                            if (!cam_state[1] && !b_work_done[1])
                            {
                                //data_displacement(ref s_move_data[1], SystemConfigure.GetInstance.system_configure.move2);

                                if (SystemConfigure.GetInstance.system_configure.move2 == 0) ccd_signal[1] = 1;
                                else ccd_signal[1] = ((long)1 << SystemConfigure.GetInstance.system_configure.move2) | ccd_signal[1];
                            }

                            if (b_saveimg[1])
                                excute_add_save_img(img[0], cam_state[1], 1, run_trigger_no[1]);

                            newResultsEventCCD[1].Set();

                        }

                        //界面更新数据
                        send_updata_interface_event(SystemConfigure.GetInstance.SysConfigurePara.view_layout, cam_state[1], listView_run[1], 1, run_trigger_no[1]);
                    }


                    wrap.Dispose();
                }
                else
                {
                    Thread.Sleep(1);
                }

                if (delegatedStopEvent.WaitOne(0, true)) break;

            }
            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[1].Reset();
            return;
        }

        private void ImgProcessCCD3()
        {
            HObject[] img = new HObject[20];
            string[] local_tool_results = new string[5];

            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out img[i]);

            while (true)   //相机1已拍照
            {
                if (_queue3.TryDequeue(out HImageWrapper wrap))
                {
                    img[0] = wrap.Image;   // 直接拿

                    if (run_window[2, run_trigger_no[2]] != null)
                    {
                        excute_trigger(img, run_window[2, run_trigger_no[2]], false, 2, run_trigger_no[2], img_memery_display[2], ref listView_run[2], true);

                        containerIsFreeEventCCD[2].Set();  //处理完成

                        if (ThreadRunning)
                        {
                            logical_judgment(2);

                            if (!IsCamera3PointIgnored(2) && !cam_state[2] && !b_work_done[2])
                            {
                                data_displacement(ref s_move_data[2], SystemConfigure.GetInstance.system_configure.move3);
                            }

                            if (b_saveimg[2]) excute_add_save_img(img[0], cam_state[2], 2, run_trigger_no[2]);

                            if (!IsCamera3PointIgnored(2))
                            {
                                newResultsEventCCD[2].Set();
                            }
                        }

                        //界面更新数据
                        send_updata_interface_event(SystemConfigure.GetInstance.SysConfigurePara.view_layout, cam_state[2], listView_run[2], 2, run_trigger_no[2]);
                    }

                    wrap.Dispose();
                }
                else
                {
                    Thread.Sleep(1);
                }
                if (delegatedStopEvent.WaitOne(0, true)) break;

            }
            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[2].Reset();
            return;
        }

        private void ImgProcessCCD4()
        {
            HObject[] img = new HObject[20];
            string[] local_tool_results = new string[5];

            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out img[i]);

            while (newImgEventCCD[3].WaitOne())   //相机1已拍照
            {
                try
                {
                    containerIsFreeEventCCD[3].Reset();

                    newImgMutex[3].WaitOne();
                    img[0].Dispose();
                    HOperatorSet.CopyObj(common_memory.GetInstance.run_img[3][run_trigger_no[3]][0], out img[0], 1, -1);
                    newImgMutex[3].ReleaseMutex();

                    //加载图像内存
                    common_memory.GetInstance.auto_load_img_memery(ref img, 0, 3, run_trigger_no[3]);

                    excute_trigger(img, run_window[3, run_trigger_no[3]], false, 3, run_trigger_no[3], img_memery_display[3], ref listView_run[3], true);

                    containerIsFreeEventCCD[3].Set();  //处理完成

                    //统计信息
                    set_statistical_data(cam_state[3], 3);

                    //输出IO信号
                    set_out_io_state(0, cam_state[3], 3, false);

                    //界面更新数据
                    send_updata_interface_event(SystemConfigure.GetInstance.SysConfigurePara.view_layout, cam_state[3], listView_run[3], 3, run_trigger_no[3]);

                    excute_add_save_img(img[0], cam_state[3], 3, run_trigger_no[3]);

                    newResultsEventCCD[3].Set();
                }
                catch (HOperatorException exception)
                {
                    LogHelper.Error("相机4处理失败:" + exception.Message);
                }

                if (delegatedStopEvent.WaitOne(0, true)) break;

                Thread.Sleep(5);
            }
            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[3].Reset();
            return;
        }

        private void ImgProcessCCD5()
        {
            HObject[] img = new HObject[20];
            string[] local_tool_results = new string[5];

            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out img[i]);

            while (newImgEventCCD[4].WaitOne())   //相机1已拍照
            {
                try
                {
                    containerIsFreeEventCCD[4].Reset();

                    newImgMutex[4].WaitOne();
                    img[0].Dispose();
                    HOperatorSet.CopyObj(common_memory.GetInstance.run_img[4][run_trigger_no[4]][0], out img[0], 1, -1);
                    newImgMutex[4].ReleaseMutex();

                    //加载图像内存
                    common_memory.GetInstance.auto_load_img_memery(ref img, 0, 4, run_trigger_no[4]);

                    excute_trigger(img, run_window[4, run_trigger_no[4]], false, 4, run_trigger_no[4], img_memery_display[4], ref listView_run[4], true);

                    containerIsFreeEventCCD[4].Set();  //处理完成

                    newResultsEventCCD[4].Set();

                    //统计信息
                    set_statistical_data(cam_state[4], 4);

                    //输出IO信号
                    set_out_io_state(0, cam_state[4], 4, false);

                    //界面更新数据
                    send_updata_interface_event(SystemConfigure.GetInstance.SysConfigurePara.view_layout, cam_state[4], listView_run[4], 4, run_trigger_no[4]);

                    excute_add_save_img(img[0], cam_state[4], 4, run_trigger_no[4]);
                }
                catch (HOperatorException exception)
                {
                    LogHelper.Error("相机5处理失败:" + exception.Message);
                }

                if (delegatedStopEvent.WaitOne(0, true)) break;

                Thread.Sleep(5);
            }
            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[4].Reset();
            return;
        }

        private void ImgProcessCCD6()
        {
            HObject[] img = new HObject[20];
            string[] local_tool_results = new string[5];

            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out img[i]);

            while (newImgEventCCD[5].WaitOne())   //相机1已拍照
            {
                try
                {
                    containerIsFreeEventCCD[5].Reset();

                    newImgMutex[5].WaitOne();
                    img[0].Dispose();
                    HOperatorSet.CopyObj(common_memory.GetInstance.run_img[5][run_trigger_no[5]][0], out img[0], 1, -1);
                    newImgMutex[5].ReleaseMutex();

                    //加载图像内存
                    common_memory.GetInstance.auto_load_img_memery(ref img, 0, 5, run_trigger_no[5]);

                    excute_trigger(img, run_window[5, run_trigger_no[5]], false, 5, run_trigger_no[5], img_memery_display[5], ref listView_run[5], true);

                    containerIsFreeEventCCD[5].Set();  //处理完成
                    newResultsEventCCD[5].Set();

                    //统计信息
                    set_statistical_data(cam_state[5], 5);

                    //输出IO信号
                    set_out_io_state(0, cam_state[5], 5, false);

                    //界面更新数据
                    send_updata_interface_event(SystemConfigure.GetInstance.SysConfigurePara.view_layout, cam_state[5], listView_run[5], 5, run_trigger_no[5]);

                    excute_add_save_img(img[0], cam_state[5], 5, run_trigger_no[5]);
                }
                catch (HOperatorException exception)
                {
                    LogHelper.Error("相机6处理失败:" + exception.Message);
                }

                if (delegatedStopEvent.WaitOne(0, true)) break;

                Thread.Sleep(5);
            }
            // --------  RESET/CLOSE ALL HANDLES  --------- 
            newImgEventCCD[5].Reset();
            return;
        }

        private void out_results1()  //结果输出
        {
            bool ng_alarm;

            while (newResultsEventCCD[0].WaitOne())
            {

                ng_alarm = data_displacement_out(ref s_move_data[0], SystemConfigure.GetInstance.system_configure.move1);

                if (GlobalVariables.ingore_point) ng_alarm = false;

                if (ng_alarm) enter_point();

                if (delegatedStopEvent.WaitOne(0, true)) break;
                IOperate.GetInstance.QueryPerformance_delay_time(1);
            }
            return;
        }

        private void out_results2()  //结果输出
        {
            bool ng_alarm;
            while (newResultsEventCCD[1].WaitOne())
            {
                try
                {
                    ng_alarm = data_displacement_out(ref s_move_data[1], SystemConfigure.GetInstance.system_configure.move2);

                    if (GlobalVariables.ingore_point) ng_alarm = false;

                    if (ng_alarm) enter_point();
                }
                catch (System.Exception ex)
                {

                }

                if (delegatedStopEvent.WaitOne(0, true)) break;
                IOperate.GetInstance.QueryPerformance_delay_time(1);


            }
            return;
        }

        private void out_results3()  //结果输出
        {
            bool ng_alarm;
            while (newResultsEventCCD[2].WaitOne())
            {
                try
                {
                    if (IsCamera3PointIgnored(2))
                    {
                        if (delegatedStopEvent.WaitOne(0, true)) break;
                        IOperate.GetInstance.QueryPerformance_delay_time(1);
                        continue;
                    }

                    ng_alarm = data_displacement_out(ref s_move_data[2], SystemConfigure.GetInstance.system_configure.move3);

                    if (GlobalVariables.ingore_point) ng_alarm = false;

                    if (ng_alarm) enter_point();

                }
                catch (System.Exception ex)
                {

                }

                if (delegatedStopEvent.WaitOne(0, true)) break;
                IOperate.GetInstance.QueryPerformance_delay_time(1);

            }
            return;
        }

        private void enter_point()
        {
            //进入打点流程
            if (!b_points_busy)
            {
                communication.GetInstance.WakeImmediately();
                motion_control.GetInstance.axis_stop(1);
                step = 0; b_points_work = true;
            }
        }

        private void check_img_display_memery(int camera, int regedit)
        {
            List<string> list = new List<string>();

            Pretreatment_Measure.GetInstance.load_memery_list(ref list, camera, regedit);

            if (img_memery_display[camera] > list.Count - 1)
            {
                img_memery_display[camera] = 0;
            }

        }

        public void check_img_display_memery(ref ComboBox combox_handle, int camera)
        {

            if (img_memery_display[camera] > combox_handle.Items.Count - 1)
            {
                img_memery_display[camera] = 0;
            }

            combox_handle.SelectedIndex = img_memery_display[camera];

        }

        private bool ProgramExist(int pro_no)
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

        private void init_multiple_data(int camera)
        {
            TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.out_multiple_data.Clear();
        }

        public void excute_trigger(HObject[] run_image, HTuple WindowHandle, bool is_new_img, int camera, int regedit, int img_memery, ref ListViewNF listView_data, bool auto_run_mode)
        {
            try
            {
                sw_ccd[camera].Reset();
                sw_ccd[camera].Start();   //开始计算

                bool[] detect_flag = new bool[15];

                for (int i = 0; i < 15; i++) detect_flag[i] = true;

                cam_state[camera] = true;

                clear_variable(camera, WindowHandle);
                set_data_position(WindowHandle, camera);

                //listView_data.BeginUpdate();
                //listView_data.Items.Clear();

                if (is_new_img)
                {
                    //需要重新拍摄
                    CAMERA_PARAMETER parameter = new CAMERA_PARAMETER();
                    CameraOperate.GetInstance.get_parameter(ref parameter, camera, regedit);
                    CameraOperate.GetInstance.Set_CamShutter(parameter, camera);
                    CameraOperate.GetInstance.GrabImage(ref run_image[0], 0, camera, parameter.ImageRotate);
                }

                HOperatorSet.SetWindowParam(WindowHandle, "flush", "false");  //open display
                //if (!auto_run_mode) common_memory.GetInstance.auto_load_img_memery(ref run_image, 0, camera, regedit);

                hwindow_handle[camera, regedit].var_add_image(run_image[img_memery]);
                HOperatorSet.DispObj(run_image[img_memery], WindowHandle);

                //图像处理
                detect_flag[0] = TemplateMatch.GetInstance.run_template_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, false, 0, camera, regedit, 0);
                if (detect_flag[0])
                {
                    //if (common_memory.GetInstance.tool_apply[12] == 1) detect_flag[12] = Character_Measure.GetInstance.run_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, 0, camera, regedit);
                    //if (common_memory.GetInstance.tool_apply[0] == 1) detect_flag[1] = Edge_Measure.GetInstance.run_edge_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit, 0);
                    if (common_memory.GetInstance.tool_apply[1] == 1) detect_flag[2] = Area_Measure.GetInstance.run_area_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, 0, camera, regedit, false, 1);
                    //if (common_memory.GetInstance.tool_apply[2] == 1) detect_flag[3] = FitCircle_Measure.GetInstance.run_fitcircle_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, 0, camera, regedit, false);
                    //if (common_memory.GetInstance.tool_apply[3] == 1) detect_flag[4] = Intensity_Measure.GetInstance.run_intenity_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit);
                    //if (common_memory.GetInstance.tool_apply[4] == 1) detect_flag[5] = ColorArea_Measure.GetInstance.run_colorarea_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit);
                    //if (common_memory.GetInstance.tool_apply[5] == 1) detect_flag[6] = AreaDefect_Measure.GetInstance.run_areadefect_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit);
                    //if (common_memory.GetInstance.tool_apply[6] == 1) detect_flag[7] = Area_Scratch_Measure.GetInstance.run_area_scratch_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit);
                    //if (common_memory.GetInstance.tool_apply[7] == 1) detect_flag[8] = BarCode_Measure.GetInstance.run_barcode_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit);
                    //if (common_memory.GetInstance.tool_apply[8] == 1) detect_flag[9] = OCR_Measure.GetInstance.run_ocr_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit);
                    //if (common_memory.GetInstance.tool_apply[9] == 1) detect_flag[10] = Calculate_Measure.GetInstance.run_calculate_detect(WindowHandle, run_window_dump[camera, regedit], listView_data, true, 0, camera, regedit);
                    if (common_memory.GetInstance.tool_apply[10] == 1) detect_flag[11] = AI_Measure.GetInstance.run_ai_detect(run_image, WindowHandle, run_window_dump[camera, regedit], listView_data, camera, regedit, true, auto_run.GetInstance.ThreadRunning);

                }

                //综合判断过程
                if (detect_flag[0] && detect_flag[1] && detect_flag[2] && detect_flag[3] && detect_flag[4] && detect_flag[5] && detect_flag[6] && detect_flag[7] && detect_flag[8] && detect_flag[9] && detect_flag[10] && detect_flag[11] && detect_flag[12])
                {
                    cam_state[camera] = true;

                }
                else
                {
                    cam_state[camera] = false;

                }
                // listView_data.EndUpdate();

                sw_ccd[camera].Stop();
                excute_time[camera] = sw_ccd[camera].ElapsedMilliseconds;
                b_updata_excute_time = true;

                HOperatorSet.FlushBuffer(WindowHandle);
                HOperatorSet.SetWindowParam(WindowHandle, "flush", "true");  //open display

            }
            catch (Exception ex)
            {
                UIMessageBox.ShowMessageDialog2("默认", ex.Message, UINotifierType.ERROR, false, UIMessageDialogButtons.Ok, 0);
            }
        }

        private void Barcode_comparison(int camera)
        {
            try
            {
                string current_code = GlobalVariables.tools_points_out[camera, 0].data_out_barcode;
            }
            catch (Exception)
            {

            }
        }

        private void display_results(HObject image, HTuple WindowHandle, bool b_results, string data)
        {
            try
            {
                string s_results = "";
                string s_color = "";
                HTuple hv_width, hv_height;
                hv_width = hv_height = 0;

                if (b_results)
                {
                    s_results = "OK";
                    s_color = "green";
                }
                else
                {
                    s_results = "NG";
                    s_color = "red";
                }

                //首先设置显示的位置
                HOperatorSet.GetImageSize(image, out hv_width, out hv_height);

                common_memory.GetInstance.disp_message(WindowHandle, data, "image", 5, 5, s_color, "true");

            }
            catch (Exception)
            {

            }
        }

        private void set_data_position(HTuple WindowHandle, int camera)
        {
            try
            {
                string ss1 = "Arial-" + SystemConfigure.GetInstance.SysConfigurePara.img_font_size.ToString();
                HOperatorSet.SetFont(WindowHandle, ss1);

                HOperatorSet.SetTposition(WindowHandle, 0, 0);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void clear_variable(int camera, HTuple WindowHandle)
        {
            try
            {

                for (int i = 0; i < 10; i++) ColorArea_Measure.GetInstance.win_results[i] = false;  //初始化 

                //初始化IO输出
                for (int i = 0; i < 10; i++)
                {
                    TemplateMatch.GetInstance.b_io_ng_out[camera, i] = false;
                    Area_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    Area_Scratch_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    AreaDefect_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    BarCode_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    Calculate_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    ColorArea_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    Edge_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    FitCircle_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    Intensity_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                    OCR_Measure.GetInstance.b_io_ng_out[camera, i] = false;
                }

                //set_data_position(WindowHandle, camera);
            }
            catch (Exception)
            {

            }
        }

        private void set_statistical_data(bool cam_state, int camera)
        {
            if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 0) return;
            if (should_skip_save_and_count_for_empty_material(camera)) return;

            CapacityData.GetInstance.capacity_statistical_data[camera].total_count++;
            if (cam_state)
            {
                CapacityData.GetInstance.capacity_statistical_data[camera].ok_count++;
            }
            else
            {
                CapacityData.GetInstance.capacity_statistical_data[camera].ng_count++;
            }

            CapacityData.GetInstance.capacity_statistical_data[camera].ok_yield = (double)CapacityData.GetInstance.capacity_statistical_data[camera].ok_count / CapacityData.GetInstance.capacity_statistical_data[camera].total_count * 100;

        }

        private void init_statistical_data(int camera)
        {
            if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 0) return;
            if (should_skip_save_and_count_for_empty_material(camera)) return;

            CapacityData.GetInstance.capacity_statistical_data[camera].total_count = 1;
            CapacityData.GetInstance.capacity_statistical_data[camera].ok_count = 1;
            CapacityData.GetInstance.capacity_statistical_data[camera].ng_count = 0;
        }

        private void set_out_io_state(int io_port, bool cam_state, int camera, bool merge_output)
        {
            try
            {
                if (IOperate.GetInstance.io_parameter[io_port].io_apply == 0) return;

                int ok_souce = IOperate.GetInstance.io_parameter[io_port].ok_source[camera];
                int ng_souce = IOperate.GetInstance.io_parameter[io_port].ng_source[camera];
                int eoc_souce = IOperate.GetInstance.io_parameter[io_port].eoc_source[camera];

                if (GlobalVariables.ingore_alarm == 1)
                {
                    communication.GetInstance.in_out_state[ok_souce] = true;
                    communication.GetInstance.in_out_state[ng_souce] = false;
                }
                else
                {
                    if (cam_state)
                    {
                        communication.GetInstance.in_out_state[ok_souce] = true;
                        communication.GetInstance.in_out_state[ng_souce] = false;
                    }
                    else
                    {
                        communication.GetInstance.in_out_state[ok_souce] = false;
                        communication.GetInstance.in_out_state[ng_souce] = true;
                    }
                }


                //输出延时时间
                Thread.Sleep(10);

                communication.GetInstance.in_out_state[eoc_souce] = true;
                IOperate.GetInstance.QueryPerformance_delay_time(IOperate.GetInstance.io_parameter[io_port].pulse_width);
                communication.GetInstance.in_out_state[eoc_souce] = false;
                communication.GetInstance.in_out_state[ok_souce] = false;
                communication.GetInstance.in_out_state[ng_souce] = false;

            }
            catch (Exception)
            {
            }
        }

        //复位IO信号
        private void reset_io_state(int io_port, int camera)
        {
            if (IOperate.GetInstance.io_parameter[io_port].io_apply == 0) return;

            if (IOperate.GetInstance.io_parameter[io_port].io_control_mode == 0)
            {
                //合并输出
                int ok_souce = IOperate.GetInstance.io_parameter[io_port].ok_source[camera];
                int ng_souce = IOperate.GetInstance.io_parameter[io_port].ng_source[camera];
                int eoc_souce = IOperate.GetInstance.io_parameter[io_port].eoc_source[camera];

                communication.GetInstance.in_out_state[ok_souce] = false;
                communication.GetInstance.in_out_state[ng_souce] = false;
                communication.GetInstance.in_out_state[eoc_souce] = false;
            }
            else if (IOperate.GetInstance.io_parameter[io_port].io_control_mode == 1)
            {
                //各相机输出
                int eoc_souce = IOperate.GetInstance.io_parameter[io_port].eoc_source[camera];
                communication.GetInstance.in_out_state[eoc_souce] = false;
            }
            else
            {
                //各窗口输出
            }

        }

        private void excute_add_save_img(HObject image, bool cam_state, int camera, int regedit)
        {
            try
            {
                if (should_skip_save_and_count_for_empty_material(camera)) return;

                int save_identification_apply = SystemConfigure.GetInstance.SysConfigurePara.img_save_identification;
                if (cam_state)
                {
                    if (SystemConfigure.GetInstance.SysConfigurePara.img_save_ok == 1)
                    {
                        //保存图片需要加锁
                        ok_saveImgMutex.WaitOne();

                        //保存原始图片
                        if (img_data_ok[camera].Count < 500)
                        {
                            //save_img_ok[camera].Dispose();
                            HOperatorSet.CopyObj(image, out save_img_ok[camera], 1, -1);
                            img_data_ok[camera].Enqueue(save_img_ok[camera]);
                        }

                        //保存带标识图片
                        if (save_identification_apply == 1)
                        {
                            save_img_ok_identifying[camera].Dispose();
                            HOperatorSet.DumpWindowImage(out save_img_ok_identifying[camera], run_window_dump[camera, regedit]);
                            img_data_ok_identifying[camera].Enqueue(save_img_ok_identifying[camera]);
                        }
                        ok_saveImgMutex.ReleaseMutex();

                    }
                }
                else
                {
                    if (SystemConfigure.GetInstance.SysConfigurePara.img_save_ng == 1)
                    {
                        //保存图片需要加锁
                        ng_saveImgMutex.WaitOne();

                        if (img_data_ng[camera].Count < 500)
                        {
                            save_img_ng[camera].Dispose();
                            HOperatorSet.CopyObj(image, out save_img_ng[camera], 1, -1);
                            img_data_ng[camera].Enqueue(save_img_ng[camera]);
                        }

                        //保存带标识图片
                        if (save_identification_apply == 1)
                        {
                            save_img_ng_identifying[camera].Dispose();
                            HOperatorSet.DumpWindowImage(out save_img_ng_identifying[camera], run_window_dump[camera, regedit]);
                            img_data_ng_identifying[camera].Enqueue(save_img_ng_identifying[camera]);
                        }

                        ng_saveImgMutex.ReleaseMutex();

                    }

                }

            }
            catch (Exception ex)
            {

            }
        }

        public void DeleteThread()
        {
            //close task
            cancelTokenSource.Cancel();

            delegatedStopEvent.Set();

            Thread.Sleep(100);
        }

        public void save_img_memery_display()
        {
            fileoperate.save_img_display(img_memery_display);
        }
        public void read_img_memery_display()
        {
            fileoperate.read_img_display(ref img_memery_display);
        }


    }
}
