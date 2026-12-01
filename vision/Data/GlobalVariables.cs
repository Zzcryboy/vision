using HalconDotNet;
using System;
using System.Collections.Generic;

namespace vision
{
    class GlobalVariables
    {
        //
        public struct GLOBAL_INPUT_VARIBLE
        {
            public string program_path;
            public  bool program_exist;
            public  int program_no;
            public  string program_name;
            public  int camera;
            public string camera_name;
            public  int regedit;
            public string regedit_name;
            public int img_memery;
            public HObject init_image;
            public HTuple image_width;
            public HTuple image_height;
        }

        //全局输出坐标信息
        public struct GLOBAL_DATA_OUT_POINTS
        {
            public double data_out_ref_pixel_x;
            public double data_out_ref_pixel_y;
            public double data_out_pixel_x;
            public double data_out_pixel_y;

            public double data_out_actual_x;       
            public double data_out_actual_y;
            public double data_out_actual_angle;
            public double data_out_actual_dist;

            public double data_out_ref_actual_x;
            public double data_out_ref_actual_y;

            public string data_out_barcode;

            public double out_line_x1;
            public double out_line_y1;
            public double out_line_x2;
            public double out_line_y2;
        }
        public struct GLOBAL_ROI_DATA
        {
            public bool b_updata;
            public double roi_x;
            public double roi_y;
            public double roi_width;
            public double roi_height;
        }
      
        public static GLOBAL_DATA_OUT_POINTS[,] tools_points_out = new GLOBAL_DATA_OUT_POINTS[Memery_Operate.define_camera_no,Memery_Operate.define_win_no];
        public static GLOBAL_INPUT_VARIBLE global_input_varible;
        public static GLOBAL_ROI_DATA global_roi_data;

        public static bool analog_mode;
        public static bool High_SpeedMode;
        public static int user_accout;
        public static string display_note;
        public static string global_display_alarm_item;
        public static string global_path;

        public static int time_delay;

        public static int ingore_alarm;

        public static bool ingore_point;

        public static bool b_clear;
        public static bool b_camera_grab_mode;
        public static bool b_camera_run_mode;

        public static string s_speed;

        public static bool b_debug_mode;

        public static bool b_alarm_stop;

        public static bool b_updata_clear_data;

        public GlobalVariables()
        {
            
        }

       

    }

}
