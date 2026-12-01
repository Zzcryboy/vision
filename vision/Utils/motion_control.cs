using Bp.LogHelper;
using csLTDMC;
using HslCommunication.BasicFramework;
using Microsoft.Office.Interop.Excel;
using MultiCardCS;
using NPOI.SS.Formula.Functions;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;

namespace vision.Utils
{
    class motion_control
    {
        private static motion_control _instance = null;

        public static motion_control GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new motion_control();
                }
                return _instance;
            }
        }

        //声明卡对象，如果有多个卡，可以声明多个对象
        MultiCardCS.MultiCardCS MultiCardCS_1 = new MultiCardCS.MultiCardCS();

        private const int define_axis_count = 4;
        public int motion_type = 0;
        public bool b_hmove;
        public bool emergency_stop;
        bool axis_stop_status;

        private ushort usCardId = 0;
        FileOperate FileOP = new FileOperate();
        public bool b_init { get; set; } = false;

        public AXIS_PARAMETER[] local_motion_parameter = new AXIS_PARAMETER[define_axis_count];

        public void _init()
        {
            b_init = true;

            for (int i = 0; i < define_axis_count; i++)
            {
                local_motion_parameter[i] = new AXIS_PARAMETER();

                Memery_Operate.GetInstance.motion_parameter[i] = new Memery_Operate.AXIS_PARAMETER();
                read_parameter(i);
            }

            read_motion_position();

            b_init = false;
        }


        public bool control_init(int type)
        {
            motion_type = type;

            try
            {
                if (motion_type == 0)
                {
                    //MPC08
                    int Rtn;
                    string str;

                    //初始化板卡
                    Rtn = MPC08DDLL.auto_set();     //自动设置
                    if (Rtn <= 0)
                    {
                        if (Rtn == -1)
                            MessageBox.Show("检测不到卡!");
                        if (Rtn == -10)
                            MessageBox.Show("使用多卡搭配不当!");
                    }
                    else
                    {
                        //str.Format("轴数=%d", Rtn);
                        //MessageBox.Show(str);
                    }
                    //glTotalAxes = Rtn;

                    Rtn = MPC08DDLL.init_board();       //初始化

                    if (Rtn <= 0)
                    {
                        if (Rtn == -5)
                        {
                            MessageBox.Show("动态链接库或驱动程序的版本错误");
                        }
                        else if (Rtn == -6)
                        {
                            MessageBox.Show("硬件版本错误");
                        }
                        else
                        {
                            MessageBox.Show("初始化错误!");
                        }
                    }
                    else
                    {
                        //str.Format("卡数=%d", Rtn);
                        //MessageBox.Show(str);
                    }

                    return true;
                }
                else
                {

                    int iRes = 0;

                    //GA_Open的4个参数依次是卡号、PC端IP地址、PC端端口号、板卡端IP地址、板卡端端口号
                    //如注释部分，同时打开3个板卡代码如下
                    iRes = MultiCardCS_1.GA_Open(1, "192.168.0.200", 60000, "192.168.0.1", 60000);

                    if (iRes == 0)
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("打开板卡失败！");
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return false;
            }
        }

        public bool reset_control()
        {
            int iRes = 0;

            iRes = MultiCardCS_1.GA_Reset();
            if (iRes == 0)
            {
                return true;
            }
            else
            {
                MessageBox.Show("复位板卡失败！");

                return false;
            }
        }

        //伺服使能
        public void enable_axis(UInt16 axis, UInt16 on_off)
        {
            LTDMC.dmc_write_sevon_pin(usCardId, axis, on_off);
        }

        public void control_close()
        {
            int iRes = 0;

            iRes = MultiCardCS_1.GA_Close();
            if (iRes == 0)
            {
                //MessageBox.Show("关闭板卡成功！");
            }
            else
            {
                MessageBox.Show("关闭板卡失败！");
            }
        }

        public double get_position(ushort usAxis)
        {
            double pos = LTDMC.dmc_get_position(usCardId, usAxis);           //读取指定轴指令位置值

            double scale = Memery_Operate.GetInstance.motion_parameter[usAxis].axis_scale;

            pos = pos / scale;

            return pos;

        }

        public int axis_stop(ushort usAxis)
        {
            if (motion_type == 0)
            {
                return MPC08DDLL.sudden_stop(usAxis);
            }
            else
            {
                //return MPC2860DLL.sudden_stop(usAxis);
                MultiCardCS_1.GA_SetStopDec((short)usAxis, 2, 50);
                MultiCardCS_1.GA_Stop(0XFFFFF, 0XFFFFF);
                axis_stop_status=true;

                return 0;
  
            }

        }
        public int axis_pause(ushort usAxis)
        {
            return MPC2860DLL.move_pause(usAxis);

        }
        public int axis_resume(ushort usAxis)
        {
            return MPC2860DLL.move_resume(usAxis);

        }


        public int axis_stop2(int usAxis)
        {
            if (motion_type == 0)
            {
                return MPC08DDLL.sudden_stop(usAxis);
            }
            else
            {
                return MPC2860DLL.decel_stop(usAxis);

            }

        }

        public int comparison_stop(int usAxis)
        {
            if (motion_type == 0)
            {
                return -1;
            }
            else
            {
                return MPC2860DLL.compare_stop(usAxis);

            }

        }

        public int set_comparison(int usAxis, int start_pos, int set_pluse)
        {
            try
            {
                if (motion_type == 0)
                {
                    return -1;
                }
                else
                {
                    //start_pos：当前编码器位置  set_pluse：触发脉冲
                    int ret = MPC2860DLL.start_compareLinear(usAxis, 1, start_pos, 2147483647, set_pluse, 1000);

                    //写入日志
                    string ss = "ch=" + usAxis.ToString() + "\r\n";
                    ss += "source=1" + "\r\n";
                    ss += "start_pos=" + start_pos.ToString() + "\r\n";
                    ss += "repeatTimes=2147483647" + "\r\n";
                    ss += "interval=" + set_pluse.ToString() + "\r\n";
                    ss += "time=1000" + "\r\n";
                    ss += "返回值:" + ret.ToString() + "\r\n";

                    CapacityData.GetInstance.write_log_information(ss);

                    return ret;

                }
            }
            catch (Exception)
            {
                return -1;

            }
        }

        public void run_move(ushort usAxis, int dir)
        {
            try
            {
                
                //MPC2860DLL.set_maxspeed(usAxis, 100000);
                //MPC2860DLL.set_profile(usAxis, local_motion_parameter[usAxis - 1].init_speed, local_motion_parameter[usAxis - 1].run_speed, local_motion_parameter[usAxis - 1].acc, local_motion_parameter[usAxis - 1].acc);

                //int ret = MPC2860DLL.fast_vmove(usAxis, dir);

                short nAxisNum = (short)usAxis;
                int iRes = 0;

                MultiCardCS.MultiCardCS.TJogPrm m_JogPrm;

                //加速度，单位：脉冲/毫秒/毫秒
                m_JogPrm.dAcc = 1;
                //减速度，单位：脉冲/毫秒/毫秒
                m_JogPrm.dDec = 1;
                //平滑时间(需要设置为0)
                m_JogPrm.dSmooth = 0;

                //使能轴（通常设置一次即可，不是每次必须）
                iRes = MultiCardCS_1.GA_AxisOn(nAxisNum);

                //设置为速度模式（通常设置一次即可，不是每次必须）
                iRes = MultiCardCS_1.GA_PrfJog(nAxisNum);

                //设置运动参数
                iRes = MultiCardCS_1.GA_SetJogPrm(nAxisNum, ref m_JogPrm);

                //设置速度
                iRes = MultiCardCS_1.GA_SetVel(nAxisNum, local_motion_parameter[usAxis - 1].run_speed);

                //启动运动
                iRes = MultiCardCS_1.GA_Update(0X0001 << (nAxisNum - 1));


            }
            catch (Exception)
            {

            }

        }
        public void run_jog(ushort usAxis, AXIS_PARAMETER parameter, int dir)
        {
            //MPC2860DLL.set_maxspeed(usAxis, 100000);
            //MPC2860DLL.set_profile(usAxis, parameter.init_speed, parameter.run_speed, parameter.acc, parameter.dec);
            //MPC2860DLL.fast_vmove(usAxis, dir);


            run_move(usAxis, dir);


        }

        public void Svon(ushort usAxis, int ststus)
        {
            //MPC2860DLL.outport_bit_SEVERON(usAxis, ststus);

        }
        public void reset_encoder(int usAxis)
        {
            MPC2860DLL.set_encoder(usAxis, 0);
        }
        public void get_encoder(int usAxis, ref double dAxisPos)
        {
            int lClock = 0;
            MultiCardCS_1.GA_GetPrfPos(1, ref dAxisPos, 1, ref lClock);

        }


        public void get_io_input(ref bool[] status)
        {
            byte data = 0;

            if (motion_type == 0)
            {
                int unN = MPC08DDLL.checkin_byte(0);

                for (int i = 0; i < 8; i++)
                {
                    if ((unN & 1) == 1) status[i] = false;
                    else status[i] = true;

                    unN = unN >> 1;//unN变成unN向右移一位的那个数
                }
            }
            else
            {
                int signal = 0;

                int err = MultiCardCS_1.GA_GetExtDiValue(0, ref signal, 1);   // 只读主卡

                status[0] = 0 == (signal & 0X0001) ? false : true;
                status[1] = 0 == (signal & 0X0002) ? false : true;
                status[2] = 0 == (signal & 0X0004) ? false : true;
                status[3] = 0 == (signal & 0X0008) ? false : true;
                status[4] = 0 == (signal & 0X0010) ? false : true;
                status[5] = 0 == (signal & 0X0020) ? false : true;
                status[6] = 0 == (signal & 0X0040) ? false : true;
                status[7] = 0 == (signal & 0X0080) ? false : true;
                status[8] = 0 == (signal & 0X0100) ? false : true;
                status[9] = 0 == (signal & 0X0200) ? false : true;
                status[10] = 0 == (signal & 0X0400) ? false : true;
            }

        }
        public void get_io_output(ref bool[] status, int motion_type)
        {
            if (motion_type == 0)
            {

            }
            else
            {

            }

        }
        public void set_io_output(bool[] status)
        {

            if (motion_type == 0)
            {
                int ico_data = 0;
                if (!status[0]) ico_data += 1;
                if (!status[1]) ico_data += 2;
                if (!status[2]) ico_data += 4;
                if (!status[3]) ico_data += 8;
                if (!status[4]) ico_data += 16;
                if (!status[5]) ico_data += 32;
                if (!status[6]) ico_data += 64;
                if (!status[7]) ico_data += 128;

                MPC08DDLL.outport_byte(0, ico_data);
            }
            else
            {
                int ico_data = 0;
                if (!status[0]) ico_data += 1;
                if (!status[1]) ico_data += 2;
                if (!status[2]) ico_data += 4;
                if (!status[3]) ico_data += 8;
                if (!status[4]) ico_data += 16;
                if (!status[5]) ico_data += 32;
                if (!status[6]) ico_data += 64;
                if (!status[7]) ico_data += 128;
                if (!status[8]) ico_data += 256;
                if (!status[9]) ico_data += 512;
                if (!status[10]) ico_data += 1024;
                if (!status[11]) ico_data += 2048;
                if (!status[12]) ico_data += 4096;
                if (!status[13]) ico_data += 8192;
                if (!status[14]) ico_data += 16384;
                if (!status[15]) ico_data += 32768;

                MultiCardCS_1.GA_SetExtDoValue(0,ref ico_data, 1);   // 只写主卡

            }

        }

        public void get_status(ref bool[,] status)
        {
            int iAxisStatus = 0;
            int iClock = 0;
            MultiCardCS_1.GA_GetSts(1,ref iAxisStatus,1,ref iClock);

            status[0, 1] = 0 == (iAxisStatus & MultiCardCS.MultiCardCS.AXIS_STATUS_NEG_HARD_LIMIT) ? false : true; //负限位
            status[0, 2] = 0 == (iAxisStatus & MultiCardCS.MultiCardCS.AXIS_STATUS_POS_HARD_LIMIT) ? false : true; //正限位
            status[0, 3] = 0 == (iAxisStatus & MultiCardCS.MultiCardCS.AXIS_STATUS_RUNNING) ? false : true;        //运行中
            status[0, 4] = 0 == (iAxisStatus & MultiCardCS.MultiCardCS.AXIS_STATUS_SV_ALARM) ? false : true;       //轴报警
        }

        public void save_parameter(int axis)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\motion\\" + "axis" + axis.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement axis_scale = new XElement("axis_scale", Memery_Operate.GetInstance.motion_parameter[axis].axis_scale);
                XElement init_speed = new XElement("init_speed", Memery_Operate.GetInstance.motion_parameter[axis].init_speed);
                XElement run_speed = new XElement("run_speed", Memery_Operate.GetInstance.motion_parameter[axis].run_speed);
                XElement acc = new XElement("acc", Memery_Operate.GetInstance.motion_parameter[axis].acc);
                XElement dec = new XElement("dec", Memery_Operate.GetInstance.motion_parameter[axis].dec);
                XElement snap_dist = new XElement("snap_dist", Memery_Operate.GetInstance.motion_parameter[axis].snap_dist);
                XElement standby = new XElement("standby", Memery_Operate.GetInstance.motion_parameter[axis].standby);

                root_xel.Add(axis_scale);
                root_xel.Add(init_speed);
                root_xel.Add(run_speed);
                root_xel.Add(acc);
                root_xel.Add(dec);
                root_xel.Add(snap_dist);
                root_xel.Add(standby);

                XDoc.Add(root_xel);

                string FileName = "motion.xml";
                XDoc.Save(FilePath + FileName);

                local_motion_parameter[axis].axis_scale = Memery_Operate.GetInstance.motion_parameter[axis].axis_scale;
                local_motion_parameter[axis].init_speed = Memery_Operate.GetInstance.motion_parameter[axis].init_speed;
                local_motion_parameter[axis].run_speed = Memery_Operate.GetInstance.motion_parameter[axis].run_speed;
                local_motion_parameter[axis].acc = Memery_Operate.GetInstance.motion_parameter[axis].acc;
                local_motion_parameter[axis].dec = Memery_Operate.GetInstance.motion_parameter[axis].dec;
                local_motion_parameter[axis].snap_dist = Memery_Operate.GetInstance.motion_parameter[axis].snap_dist;
                local_motion_parameter[axis].standby = Memery_Operate.GetInstance.motion_parameter[axis].standby;

            }
            catch (Exception)
            {

            }
        }

        public void read_parameter(int axis)
        {
            if (b_init || !GlobalVariables.High_SpeedMode)
            {
                string FilePath = Environment.CurrentDirectory + "\\motion\\" + "axis" + axis.ToString() + "\\";
                string FileName = "motion.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    if (root_xele.Element("axis_scale") != null) Memery_Operate.GetInstance.motion_parameter[axis].axis_scale = Convert.ToDouble(root_xele.Element("axis_scale").Value);
                    if (root_xele.Element("init_speed") != null) Memery_Operate.GetInstance.motion_parameter[axis].init_speed = Convert.ToDouble(root_xele.Element("init_speed").Value);
                    if (root_xele.Element("run_speed") != null) Memery_Operate.GetInstance.motion_parameter[axis].run_speed = Convert.ToDouble(root_xele.Element("run_speed").Value);
                    if (root_xele.Element("acc") != null) Memery_Operate.GetInstance.motion_parameter[axis].acc = Convert.ToDouble(root_xele.Element("acc").Value);
                    if (root_xele.Element("dec") != null) Memery_Operate.GetInstance.motion_parameter[axis].dec = Convert.ToDouble(root_xele.Element("dec").Value);
                    if (root_xele.Element("snap_dist") != null) Memery_Operate.GetInstance.motion_parameter[axis].snap_dist = Convert.ToDouble(root_xele.Element("snap_dist").Value);
                    if (root_xele.Element("standby") != null) Memery_Operate.GetInstance.motion_parameter[axis].standby = Convert.ToDouble(root_xele.Element("standby").Value);

                }
                else
                {
                    Memery_Operate.GetInstance.motion_parameter[axis].axis_scale = 1;
                    Memery_Operate.GetInstance.motion_parameter[axis].init_speed = 1000;
                    Memery_Operate.GetInstance.motion_parameter[axis].run_speed = 1000;
                    Memery_Operate.GetInstance.motion_parameter[axis].acc = 0.008;
                    Memery_Operate.GetInstance.motion_parameter[axis].dec = 0.008;
                    Memery_Operate.GetInstance.motion_parameter[axis].snap_dist = 100;
                    Memery_Operate.GetInstance.motion_parameter[axis].standby = 10;
                }
            }

            local_motion_parameter[axis].axis_scale = Memery_Operate.GetInstance.motion_parameter[axis].axis_scale;
            local_motion_parameter[axis].init_speed = Memery_Operate.GetInstance.motion_parameter[axis].init_speed;
            local_motion_parameter[axis].run_speed = Memery_Operate.GetInstance.motion_parameter[axis].run_speed;
            local_motion_parameter[axis].acc = Memery_Operate.GetInstance.motion_parameter[axis].acc;
            local_motion_parameter[axis].dec = Memery_Operate.GetInstance.motion_parameter[axis].dec;
            local_motion_parameter[axis].snap_dist = Memery_Operate.GetInstance.motion_parameter[axis].snap_dist;
            local_motion_parameter[axis].standby = Memery_Operate.GetInstance.motion_parameter[axis].standby;
        }

        public void save_motion_position()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\motion\\position\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement fiber_position = new XElement("fiber_position", Memery_Operate.GetInstance.motion_position.fiber_position);
                XElement camera_position = new XElement("camera_position", Memery_Operate.GetInstance.motion_position.camera_position);
                XElement ok_position = new XElement("ok_position", Memery_Operate.GetInstance.motion_position.ok_position);
                XElement ng_position1 = new XElement("ng_position1", Memery_Operate.GetInstance.motion_position.ng_position1);
                XElement ng_position2 = new XElement("ng_position2", Memery_Operate.GetInstance.motion_position.ng_position2);
                XElement ng_position3 = new XElement("ng_position3", Memery_Operate.GetInstance.motion_position.ng_position3);
                XElement ng_position4 = new XElement("ng_position4", Memery_Operate.GetInstance.motion_position.ng_position4);

                root_xel.Add(fiber_position);
                root_xel.Add(camera_position);
                root_xel.Add(ok_position);
                root_xel.Add(ng_position1);
                root_xel.Add(ng_position2);
                root_xel.Add(ng_position3);
                root_xel.Add(ng_position4);

                XDoc.Add(root_xel);

                string FileName = "position.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception)
            {

            }
        }

        public void read_motion_position()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\motion\\position\\";
                string FileName = "position.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    if (root_xele.Element("fiber_position") != null) Memery_Operate.GetInstance.motion_position.fiber_position = Convert.ToDouble(root_xele.Element("fiber_position").Value);
                    if (root_xele.Element("camera_position") != null) Memery_Operate.GetInstance.motion_position.camera_position = Convert.ToDouble(root_xele.Element("camera_position").Value);
                    if (root_xele.Element("ok_position") != null) Memery_Operate.GetInstance.motion_position.ok_position = Convert.ToDouble(root_xele.Element("ok_position").Value);
                    if (root_xele.Element("ng_position1") != null) Memery_Operate.GetInstance.motion_position.ng_position1 = Convert.ToDouble(root_xele.Element("ng_position1").Value);
                    if (root_xele.Element("ng_position2") != null) Memery_Operate.GetInstance.motion_position.ng_position2 = Convert.ToDouble(root_xele.Element("ng_position2").Value);
                    if (root_xele.Element("ng_position3") != null) Memery_Operate.GetInstance.motion_position.ng_position3 = Convert.ToDouble(root_xele.Element("ng_position3").Value);
                    if (root_xele.Element("ng_position4") != null) Memery_Operate.GetInstance.motion_position.ng_position4 = Convert.ToDouble(root_xele.Element("ng_position4").Value);
                }
                else
                {
                    Memery_Operate.GetInstance.motion_position.fiber_position = 0;
                    Memery_Operate.GetInstance.motion_position.camera_position = 0;
                    Memery_Operate.GetInstance.motion_position.ok_position = 0;
                    Memery_Operate.GetInstance.motion_position.ng_position1 = 0;
                    Memery_Operate.GetInstance.motion_position.ng_position2 = 0;
                    Memery_Operate.GetInstance.motion_position.ng_position3 = 0;
                    Memery_Operate.GetInstance.motion_position.ng_position4 = 0;
                }

            }
            catch (Exception)
            {

            }
        }

    }

    public class AXIS_PARAMETER
    {
        public ushort axis { get; set; } = 0;
        public double axis_scale { get; set; } = 1;
        public double init_speed { get; set; } = 1000;
        public double run_speed { get; set; } = 1000;
        public double acc { get; set; } = 0.008;
        public double dec { get; set; } = 0.008;
        public double snap_dist { get; set; } = 100;
        public double standby { get; set; } = 10;
    }


}
