using HalconDotNet;
using System;
using System.Windows.Forms;
using vision.Utils;

namespace vision
{
    class MOP08
    {

        private static MOP08 _instance = null;
        public static MOP08 GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new MOP08();
                }
                return _instance;
            }
        }

        string FilePath, FileName;
        FileOperate FileOP = new FileOperate();

        int origin_speed = 5;

        //运动到指定位置
        public void move_to_position(int ch, double position, bool emergency_stop)
        {
            try
            {
                if (!emergency_stop)
                {
                    AXIS_PARAMETER parameter = motion_control.GetInstance.local_motion_parameter[ch - 1];

                    MPC08DDLL.set_s_curve(ch, 0);
                    MPC08DDLL.set_maxspeed(ch, parameter.run_speed);  //设定最高速度

                    MPC08DDLL.set_profile(ch, parameter.init_speed, parameter.run_speed, parameter.acc, parameter.dec);

                    double move_p = parameter.axis_scale * position;

                    MPC08DDLL.fast_pmove_to(ch, move_p);  //相机移动到初始位置
                }

            }
            catch (System.Exception ex)
            {

            }

        }

        //运动一段距离
        public void move_step(int ch, double step)
        {
            try
            {
                AXIS_PARAMETER parameter = motion_control.GetInstance.local_motion_parameter[ch - 1];

                MPC08DDLL.set_s_curve(ch, 0);
                MPC08DDLL.set_maxspeed(ch, parameter.run_speed);    //设定最高速度

                MPC08DDLL.set_profile(ch, parameter.init_speed, parameter.run_speed, parameter.acc, parameter.dec);

               double move_p = parameter.axis_scale * step;

                MPC08DDLL.fast_pmove(ch, move_p);
            }
            catch (System.Exception ex)
            {

            }

        }


        //运动一段距离
        public void move_step_origin(int ch, double step)
        {
            try
            {

                AXIS_PARAMETER parameter = motion_control.GetInstance.local_motion_parameter[ch - 1];

                MPC08DDLL.set_maxspeed(ch, parameter.run_speed / origin_speed);  //设定最高速度
                MPC08DDLL.set_conspeed(ch, parameter.init_speed / origin_speed);   //设定低速速度
                MPC08DDLL.set_profile(ch, parameter.init_speed / origin_speed, parameter.run_speed / origin_speed, parameter.acc / origin_speed, parameter.dec / origin_speed);

                double move_p = parameter.axis_scale;

                MPC08DDLL.fast_pmove(ch, move_p);

            }
            catch (System.Exception ex)
            {

            }

        }
        //回原点MPC08函数
        public void move_origin(int ch, int direction)
        {
            try
            {
                AXIS_PARAMETER parameter = motion_control.GetInstance.local_motion_parameter[ch - 1];

                MPC08DDLL.set_maxspeed(ch, parameter.run_speed / origin_speed);  //设定最高速度
                MPC08DDLL.set_conspeed(ch, parameter.init_speed / origin_speed);   //设定低速速度
                MPC08DDLL.set_profile(ch, parameter.init_speed / origin_speed, parameter.run_speed / origin_speed, parameter.acc / origin_speed, parameter.dec / origin_speed);

                if (direction == 0) MPC08DDLL.fast_hmove(ch, 1);
                else MPC08DDLL.fast_hmove(ch, -1);

            }
            catch (System.Exception ex)
            {

            }
        }

        public void wait_move_done(int ch, bool emergency_stop)
        {
            if (!emergency_stop)   //不是急停状态下
            {
                while (MPC08DDLL.check_done(ch) == 1) ;  //检测运行过程中
            }

        }

        //急停
        public void move_emergency_stop(int ch)
        {
            try
            {
                 MPC08DDLL.sudden_stop(ch);

            }
            catch (System.Exception ex)
            {

            }
        }

    }
}
