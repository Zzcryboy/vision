
using HalconDotNet;
using System.Collections.Generic;

namespace vision
{
    class Memery_Operate
    {
        private static Memery_Operate _instance = null;
        public static Memery_Operate GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Memery_Operate();
                }
                return _instance;
            }
        }

        const int define_program_no = 50;
        public const int define_camera_no = 3;
        public const int define_regedit_no = 1;
        public const int define_match_model = 10;
        public const int define_win_no = 200;
        public const int multiple_match_no = 10;   //设定模板匹配最多多少个
        public const int io_configure_no = 2;      //设定IO端口
        public const int define_ai_defect_count = 10;

        public enum TOOL_NAME
        {
            run = 1,
            set = 2,
            camera = 3,
            pretreatment = 4,
            template = 5,
            edge = 6,
            area = 7,
            fitclrcle = 8,
            intensity = 9,
            color = 10,
            scratch = 11,
            defect = 12,
            barcode = 13,
            ocr = 14,
            character = 15,
            calculate = 16,
            AI = 17,
            motion = 18,
            io = 19,
            configure = 20,
        }

        public TOOL_NAME tool_select;   //全局变量

        //模板匹配参数
        public class TemplateMatchParameter
        {
            public HObject search_roi = new HObject();
            public HObject model_region = new HObject();
            public HObject model_roi = new HObject();

            public double model_ref_px { get; set; } = 0;
            public double model_ref_py { get; set; } = 0;

            //图像处理参数
            public int CheckImageProcess { get; set; } = 0;     //是否图像处理
            public double Mult { get; set; } = 1;              //增益
            public double Add { get; set; } = 0;            //对比度

            public int threshold_apply { get; set; } = 0;     
            public int threshold_lower { get; set; } = 0;           
            public int threshold_upper { get; set; } = 128;    

            //训练/匹配参数
            public int MatchMode { get; set; } = 0;           //匹配模式定义   0：轮廓  1：NCC  2：
            public int coordinate { get; set; } = 0;          //跟踪坐标系
            public int io_select { get; set; } = 0;            //输出IO端口信息
            public string win_describe { get; set; } = "";       //窗口描述
            public int identification_apply { get; set; } = 0;  //自动产品识别
            public int color_img_memery { get; set; } = 0;    //彩色图片内存

            public double match_angle { get; set; } = 0;      //匹配角度
            public int MatchNum { get; set; } = 1;           //匹配个数
            public double MinScore { get; set; } = 0.6;      //最小匹配度
            public double Contrast { get; set; } = 30;         //最小对比度(只有在轮廓匹配中应用)
            public double Contrast_Filter { get; set; } = 30;   //轮廓过滤
            public int angle_step { get; set; } = 0;           //角度步长信息
            public int level { get; set; } = 0;                //金字塔等级
            public int metric { get; set; } = 3;               //训练模板算法
            public double overlap { get; set; } = 0;           //查找模板允许的重叠度
            public int match_count_apply { get; set; } = 0;     //角度数量报警

            public int center_points_out_apply { get; set; } = 0;
            public int center_points_deviation_out_apply { get; set; } = 0;
            public int angle_out_apply { get; set; } = 0;
            public int data_out_memery { get; set; } = 0;                    //输出到内存

            //显示匹配坐标信息
            public string match_info_px { get; set; } = "";     //匹配坐标->x
            public string match_info_py { get; set; } = "";     //匹配坐标->y
            public string match_info_pa { get; set; } = "";     //匹配坐标->angle
            public string match_info_Ps { get; set; } = "";     //匹配坐标->score

            //数据参数
            public int detect_match_count { get; set; } = 0;                 //匹配输出->count
            public List<double> detect_point_x { get; set; } = new List<double>();         //匹配输出->x
            public List<double> detect_point_y { get; set; } = new List<double>();         //匹配输出->y
            public List<double> detect_point_a { get; set; } = new List<double>();         //匹配输出->angle
            public List<double> detect_point_s { get; set; } = new List<double>();         //匹配输出->score
        };

        public class TemplateMatchModelParameter
        {
            public HTuple shape_model_id;
            public HTuple ncc_model_id;
            public HObject model_img;
        }


        //边缘检测参数
        public class EdgeMeasureParameter
        {
            //图像处理参数
            public int CheckImageProcess { get; set; } = 0;   //是否图像处理
            public double Mult { get; set; } = 1;             //增益
            public double Add { get; set; } = 0;             //对比度

            //训练/匹配参数
            public int edge_mode { get; set; } = 0;            //边缘检测模式定义
            public int coordinate { get; set; } = 0;           //跟踪坐标系
            public int io_select { get; set; } = 0;            //输出IO端口信息
            public string win_describe { get; set; } = "";     //窗口描述
            public int color_img_memery { get; set; } = 0;     //彩色图片内存

            public int data_out_memery { get; set; } = 0;     //输出到内存
            public int out_center_apply { get; set; } = 0;
            public int out_deviation_center_apply { get; set; } = 0;
            public int out_line_apply { get; set; } = 0;

            public double edge_sigma { get; set; } = 1;        //边缘均值
            public double edge_threshold { get; set; } = 30;    //边缘阈值
            public int edge_transition { get; set; } = 0;      //边缘极性
            public int edge_select { get; set; } = 0;          //边缘选择
            public int edge_width_mode { get; set; } = 0;      //

            //公差参数  坐标判定
            public int x_point_judge { get; set; } = 0;         //X坐标判定
            public int y_point_judge { get; set; } = 0;         //Y坐标判定
            public double x_point_lower { get; set; } = 0;      //X坐标下限
            public double x_point_upper { get; set; } = 100;      //X坐标上限
            public double y_point_lower { get; set; } = 0;      //X坐标下限
            public double y_point_upper { get; set; } = 100;      //X坐标上限

            //边缘个数判定
            public int edge_count_judge { get; set; } = 0;      //边缘数量判定
            public int edge_count_detect { get; set; } = 0;     //边缘个数
            public int edge_count_lower { get; set; } = 0;      //边缘数量下限
            public int edge_count_upper { get; set; } = 10;      //边缘数量上限

            //距离判定
            public int dist_judge { get; set; } = 0;            //距离判定
            public double dist_offset { get; set; } = 0;        //距离补偿
            public double dist_detect_min { get; set; } = 0;    //距离测量值最小
            public double dist_detect_max { get; set; } = 10;    //距离测量值最大
            public double dist_lower { get; set; } = 0;         //距离下限
            public double dist_upper { get; set; } = 10;         //距离上限

            public int accurate_apply { get; set; } = 0;
            public double accurate_stand { get; set; } = 0;

            //拟合直线判定
            public int fitline_judge { get; set; } = 0;          //拟合直线判定
            public double fitline_detect_min { get; set; } = 0;  //拟合直线测量值最小
            public double fitline_detect_max { get; set; } = 10;  //拟合直线测量值最大
            public double fitline_lower { get; set; } = 0;       //拟合直线下限
            public double fitline_upper { get; set; } = 10;       //拟合直线上限
            public int out_edge_peak { get; set; } = 0;
            public int display_cross { get; set; } = 1;          //显示坐标点

            //检测数据
            public List<double> detect_point_x = new List<double>();
            public List<double> detect_point_y = new List<double>();
            public double detect_line_x1 { get; set; } = 0;
            public double detect_line_y1 { get; set; } = 0;
            public double detect_line_x2 { get; set; } = 0;
            public double detect_line_y2 { get; set; } = 0;

            //ROI
            public HTuple MetrologyHandle { get; set; } = null;
            public HObject ROI;
            public int Offset { get; set; } = 10;
            public int Shift { get; set; } = 10;
            public int ElementWidth { get; set; } = 10;
            public double Rectangle2_Row { get; set; } = 0;
            public double Rectangle2_Column { get; set; } = 0;
            public double Rectangle2_Phi { get; set; } = 0;
            public double Rectangle2_Length1 { get; set; } = 0;
            public double Rectangle2_Length2 { get; set; } = 0;
            public double line_row1 { get; set; } = 0;
            public double line_column1 { get; set; } = 0;
            public double line_row2 { get; set; } = 0;
            public double line_column2 { get; set; } = 0;
        };

        //面积检测
        public class AreaMeasureParameter
        {
            public HObject ROI;
            public HObject region;

            public string area_input_roi_select { get; set; } = "";

            public int area_fill_apply { get; set; } = 0;      //是否填充区域
            public int center_points_out_apply { get; set; } = 0;
            public int center_points_deviation_out_apply { get; set; } = 0;

            //图像处理参数
            public int CheckImageProcess { get; set; } = 0;    //是否图像处理
            public double Mult { get; set; } = 1;              //增益
            public double Add { get; set; } = 0;               //对比度

            //输入参数
            public int coordinate { get; set; } = 0;          //跟踪坐标系
            public int io_select { get; set; } = 0;         //输出IO端口信息
            public string win_describe { get; set; } = "";     //窗口描述信息
            public int color_img_memery { get; set; } = 0;    //彩色图片内存
            public int data_out_memery { get; set; } = 0;     //输出到内存
            public int area_mode { get; set; } = 0;
            public int area_contract { get; set; } = 0;

            public int area_mark_apply { get; set; } = 0;

            //二值化阀值参数
            public int threshold_lower { get; set; } = 0;     //二值化下限
            public int threshold_upper { get; set; } = 128;   //二值化上限

            //面积挑选参数
            public int select_area_apply { get; set; } = 0;    //面积挑选启用
            public double select_area_min { get; set; } = 0;   //面积挑选最小值
            public double select_area_max { get; set; } = 1000;  //面积挑选最大值

            //宽度挑选参数
            public int select_width_apply { get; set; } = 0;   //宽度挑选启用
            public double select_width_min { get; set; } = 0;   //宽度挑选最小值
            public double select_width_max { get; set; } = 1000;   //宽度挑选最大值
                                                                   //高度挑选参数
            public int select_height_apply { get; set; } = 0;    //高度挑选启用
            public double select_height_min { get; set; } = 0;   //高度挑选最小值
            public double select_height_max { get; set; } = 1000;  //高度挑选最大值

            //面积过滤器参数
            public int open_area_apply { get; set; } = 0;        //打开处理启用
            public double open_area_width { get; set; } = 3;     //打开处理宽度
            public double open_area_height { get; set; } = 3;    //打开处理高度
            public int close_area_apply { get; set; } = 0;       //关闭处理启用
            public double close_area_width { get; set; } = 3;    //关闭处理宽度
            public double close_area_height { get; set; } = 3;   //关闭处理高度

            //公差参数
            public int area_judge_apply { get; set; } = 0;       //面积判断启用
            public double area_detect_upper { get; set; } = 1000;   //面积测量值上限
            public double area_detect_lower { get; set; } = 0;   //面积测量值下限

            public int count_judge_apply { get; set; } = 0;      //个数判断启用
            public int count_detect_upper { get; set; } = 1000;    //个数测量值上限
            public int count_detect_lower { get; set; } = 0;    //个数测量值下限

            public int display_mode { get; set; } = 0;

            public int center_calculate_apply { get; set; } = 0;
            public double area_dist_min_lower { get; set; } = 0;
            public double area_dist_min_upper { get; set; } = 100;
            public double area_dist_max_lower { get; set; } = 0;
            public double area_dist_max_upper { get; set; } = 100;

            //搜索范围参数
            public int threshold_lower_scope { get; set; } = 0;
            public int threshold_upper_scope { get; set; } = 128;
            public int open_apply_scope { get; set; } = 0;
            public int open_width_scope { get; set; } = 3;
            public int open_height_scope { get; set; } = 3;
            public int close_apply_scope { get; set; } = 0;
            public int close_width_scope { get; set; } = 3;
            public int close_height_scope { get; set; } = 3;

            public int close_radius_apply_scope { get; set; } = 0;
            public int close_radius_width_scope { get; set; } = 0;
            public int open_radius_apply_scope { get; set; } = 0;
            public int open_radius_width_scope { get; set; } = 0;
            public int area_select_apply_scope { get; set; } = 0;
            public int area_select_min_scope { get; set; } = 0;

            public List<double> array_point_x { get; set; } = new List<double>();
            public List<double> array_point_y { get; set; } = new List<double>();
            public List<double> array_area { get; set; } = new List<double>();

            public int out_count { get; set; } = 0;
            public double out_area { get; set; } = 0;
            public double out_area_dist_min { get; set; } = 0;
            public double out_area_dist_max { get; set; } = 0;
            public double out_center_x { get; set; } = 0;
            public double out_center_y { get; set; } = 0;
        };

        public class BarCodeParameter
        {
            public HObject ROI;
            public HTuple code_model_id;

            //图像处理
            public int CheckImageProcess { get; set; } = 0;
            public double Mult { get; set; } = 1;
            public double Add { get; set; } = 0;

            public int coordinate { get; set; } = 0;
            public int io_select { get; set; } = 0;
            public string win_describe { get; set; } = "";
            public int code_select { get; set; } = 0;
            public int color_img_memery { get; set; } = 0;     //彩色图片内存
            public int cut_img_apply { get; set; } = 0;

            //一维码参数
            public int barcode_type { get; set; } = 0;
            public double element_size_min { get; set; } = 5;
            public double element_size_max { get; set; } = 5;

            //二维码参数
            public int datamatrix_type { get; set; } = 0;
            public int polarity { get; set; } = 0;
            public double module_size_min { get; set; } = 10;
            public double module_size_max { get; set; } = 10;
            public double contrast_min { get; set; } = 20;

            public int judge_apply { get; set; } = 0;
            public int judge_key_apply { get; set; } = 0;
            public string read_code_key { get; set; } = "";
            public string set_code_key { get; set; } = "";

        };

        //颜色面积
        public class ColorAreaMeasureParameter
        {

            public HObject ROI;

            //显示参数
            public int area_fill_apply { get; set; } = 0;       //是否填充区域
            public int center_points_out_apply { get; set; } = 0;
            public int center_points_deviation_out_apply { get; set; } = 0;
            public int display_mode { get; set; } = 0;         //显示模式
            public int data_out_memery { get; set; } = 0;      //输出到内存

            public int CheckImageProcess { get; set; } = 0;
            public double Mult { get; set; } = 1;
            public double Add { get; set; } = 0;

            //输入参数
            public int coordinate { get; set; } = 0;           //跟踪坐标系
            public int io_select { get; set; } = 0;            //输出IO端口信息
            public string win_describe { get; set; } = "";
            public int color_img_memery { get; set; } = 0;     //彩色图片内存
            public int color_mode { get; set; } = 0;           //颜色处理模式

            //配置参数
            public int color_back { get; set; } = 0;
            public int HueLower { get; set; } = 0;
            public int HueUpper { get; set; } = 255;
            public int SaturationLower { get; set; } = 0;
            public int SaturationUpper { get; set; } = 255;
            public int ValueLower { get; set; } = 0;
            public int ValueUpper { get; set; } = 255;

            //公差参数

            public int ColorAreaLower { get; set; } = 0;
            public int ColorAreaUpper { get; set; } = 1000;

            public int colorarea_count_apply { get; set; } = 0;

            public int colorarea_count_lower { get; set; } = 0;
            public int colorarea_count_upper { get; set; } = 1000;

            //面积过滤器参数
            public int open_area_apply { get; set; } = 0;        //打开处理启用
            public double open_area_width { get; set; } = 3;     //打开处理宽度
            public double open_area_height { get; set; } = 3;    //打开处理高度
            public int close_area_apply { get; set; } = 0;      //关闭处理启用
            public double close_area_width { get; set; } = 3;   //关闭处理宽度
            public double close_area_height { get; set; } = 3;  //关闭处理高度

            //面积挑选参数
            public int select_area_apply { get; set; } = 0;    //面积挑选启用
            public double select_area_min { get; set; } = 1;    //面积挑选最小值
            public double select_area_max { get; set; } = 999999;   //面积挑选最大值

            //输出测量参数
            public int out_count { get; set; } = 0;
            public int out_area { get; set; } = 0;
            public double out_rect_width { get; set; } = 0;  //外接矩形2长度测量值
            public double out_rect_height { get; set; } = 0;  //外接矩形2长度测量值


        };

        //拟合圆心
        public class FitCircleMeasureParameter
        {
            public HObject ROI;

            public int CheckImageProcess { get; set; } = 0;
            public double Mult { get; set; } = 1;
            public double Add { get; set; } = 0;

            public int coordinate { get; set; } = 0;
            public int io_select { get; set; } = 0;
            public string win_describe { get; set; } = "";
            public int color_img_memery { get; set; } = 0;     //彩色图片内存

            public int fit_mode { get; set; } = 0;

            public int display_roi { get; set; } = 0;

            public double xld_alpha { get; set; } = 0;
            public double xld_low { get; set; } = 0;
            public double xld_high { get; set; } = 0;
            public int data_out_memery { get; set; } = 0;     //输出到内存
            public int out_center_apply { get; set; } = 0;
            public int out_deviation_center_apply { get; set; } = 0;
            public int out_radius_apply { get; set; } = 0;
            public int display_cross { get; set; } = 0;
            public int arc_width { get; set; } = 10;
            public int roi_width { get; set; } = 10;
            public int roi_count { get; set; } = 10;

            public int edge_sigma { get; set; } = 1;
            public int edge_threshold { get; set; } = 30;
            public int transition { get; set; } = 0;
            public int edge_direction { get; set; } = 0;

            public double fitcircle_radius_offset { get; set; } = 0;
            public double fitcircle_radius_lower { get; set; } = 0;
            public double fitcircle_radius_upper { get; set; } = 1000;

            public int accurate_apply { get; set; } = 0;
            public double accurate_stand { get; set; } = 0;

            public double out_point_x { get; set; } = 0;
            public double out_point_y { get; set; } = 0;
            public double out_radius { get; set; } = 0;
            public double out_start_phi { get; set; } = 0;
            public double out_end_phi { get; set; } = 0;


        };

        //OCR
        public class OCR_PARAMETER
        {
            public HObject ROI;

            public int coordinate { get; set; } = 0;
            public int color_img_memery { get; set; } = 0;     //彩色图片内存

            //图像处理
            public int CheckImageProcess { get; set; } = 0;
            public double Mult { get; set; } = 1;
            public double Add { get; set; } = 0;
            public int rorato_apply { get; set; } = 0;
            public double rorato_phi { get; set; } = 0;
            public int invert_apply { get; set; } = 0;
            public int fill_up_apply { get; set; } = 0;
            public int single_apply { get; set; } = 0;

            //二值化参数
            public double threshold_lower { get; set; } = 128;
            public double threshold_upper { get; set; } = 255;

            //字库参数
            public int char_model { get; set; } = 0;
            public string char_model_name { get; set; } = "";
            public double char_width { get; set; } = 5;
            public double char_height { get; set; } = 5;

            //过滤处理
            public int dilation_apply { get; set; } = 0;
            public double dilation_width { get; set; } = 5;   //关闭处理宽度

            public int close_area_apply { get; set; } = 0;
            public double close_area_width { get; set; } = 5;   //关闭处理宽度
            public double close_area_height { get; set; } = 5;   //关闭处理高度

            public int open_area_apply { get; set; } = 0;
            public double open_area_width { get; set; } = 5;
            public double open_area_height { get; set; } = 5;

            //面积挑选参数
            public int select_area_apply { get; set; } = 0;    //面积挑选启用
            public double select_area_min { get; set; } = 1;   //面积挑选最小值
            public double select_area_max { get; set; } = 9999; //面积挑选最大值

            public double set_ocr_score { get; set; } = 0.9;
            public string read_ocr_code { get; set; } = "";

            public double ocr_points_x { get; set; } = 0;
            public double ocr_points_y { get; set; } = 0;


        };
        public class OCR_PARAMETER_GLOBAL
        {
            public int ocr_mode { get; set; } = 0;
            public int io_select { get; set; } = 0;
            public string win_describe { get; set; } = "";

            public int remove1 { get; set; } = 0;
            public int remove2 { get; set; } = 0;

            public int insert1 { get; set; } = 0;
            public int insert2 { get; set; } = 0;
            public int insert3 { get; set; } = 0;
            public int insert4 { get; set; } = 0;
            public int insert5 { get; set; } = 0;

            public string define_char1 { get; set; } = "";
            public string define_char2 { get; set; } = "";
            public string define_char3 { get; set; } = "";
            public string define_char4 { get; set; } = "";
            public string define_char5 { get; set; } = "";
            public string read_code { get; set; } = "";
            public string set_code { get; set; } = "";

            public string train_name { get; set; } = "";

            public double out_center_px { get; set; } = 0;
            public double out_center_py { get; set; } = 0;

        };

        public class CalaulateMeasureParameter
        {
            public HObject ROI;

            public double roi_point_x { get; set; } = 0;
            public double roi_point_y { get; set; } = 0;
            public double roi_line_x1 { get; set; } = 0;
            public double roi_line_y1 { get; set; } = 0;
            public double roi_line_x2 { get; set; } = 0;
            public double roi_line_y2 { get; set; } = 0;

            public int io_select { get; set; } = 0;
            public string win_describe { get; set; } = "";
            public int coordinate { get; set; } = 0;
            public int color_img_memery { get; set; } = 0;    //彩色图片内存
            public int calculate_mode { get; set; } = 0;
            public int calculate_operation { get; set; } = 0;
            public int angle_calculate_mode { get; set; } = 0;
            public string s_calculate_mode { get; set; } = "";
            public int variable_calculation_mode { get; set; } = 0;
            public int check_point_x { get; set; } = 0;
            public int check_point_y { get; set; } = 0;
            public int check_dist { get; set; } = 0;
            public int check_angle { get; set; } = 0;

            public double point_x_offset { get; set; } = 0;
            public double point_x_lower { get; set; } = 0;
            public double point_x_upper { get; set; } = 1000;

            public double point_y_offset { get; set; } = 0;
            public double point_y_lower { get; set; } = 0;
            public double point_y_upper { get; set; } = 1000;

            public double dist_offset { get; set; } = 0;
            public double dist_lower { get; set; } = 0;
            public double dist_upper { get; set; } = 1000;

            public double angle_offset { get; set; } = 0;
            public double angle_lower { get; set; } = 0;
            public double angle_upper { get; set; } = 1000;

            //坐标信息
            public int cam_select1 { get; set; } = 0;
            public int regedit_select1 { get; set; } = 0;
            public string parent_node1 { get; set; } = "";     //工具名称1
            public int data_mode1 { get; set; } = 0;           //变量类型1  0:POINT  1:LINE
            public int node_win_no1 { get; set; } = 0;         //工具窗口号1
            public int node_serial_number1 { get; set; } = 0;  //坐标索引1
            public string s_ocr_data1 { get; set; } = "";

            public int cam_select2 { get; set; } = 0;
            public int regedit_select2 { get; set; } = 0;
            public string parent_node2 { get; set; } = "";     //工具名称2
            public int data_mode2 { get; set; } = 0;           //变量类型2  0:POINT  1:LINE
            public int node_win_no2 { get; set; } = 0;         //工具窗口号2
            public int node_serial_number2 { get; set; } = 0;  //坐标索引2
            public string s_ocr_data2 { get; set; } = "";

            public int data_out_point_xy_apply { get; set; } = 0;    //X坐标输出
            public int data_out_point_a_apply { get; set; } = 0;     //角度输出
            public int data_out_point_deviation_apply { get; set; } = 0;
            public int data_out_angle_deviation_apply { get; set; } = 0;
            public int data_out_dist_apply { get; set; } = 0;
            public int data_out_dist_deviation_apply { get; set; } = 0;
            public int data_out_memery { get; set; } = 0;

            //测量数据
            public double detect_point_x { get; set; } = 0;
            public double detect_point_y { get; set; } = 0;
            public double detect_angle { get; set; } = 0;
            public double detect_dist { get; set; } = 0;

            //输出数据
            public int out_apply { get; set; } = 0;
            public int out_type { get; set; } = 0;
            public double out_point_x { get; set; } = 0;
            public double out_point_y { get; set; } = 0;
            public double out_angle { get; set; } = 0;
            public double out_dist { get; set; } = 0;
            public double out_data { get; set; } = 0;


            public double out_line_x1 { get; set; } = 0;
            public double out_line_y1 { get; set; } = 0;
            public double out_line_x2 { get; set; } = 0;
            public double out_line_y2 { get; set; } = 0;

            public int accurate_apply { get; set; } = 0;
            public double accurate_stand { get; set; } = 0;

            public int check_constant_v1 { get; set; } = 0;
            public int check_constant_v2 { get; set; } = 0;

            public double constant_v1 { get; set; } = 0;
            public double constant_v2 { get; set; } = 0;
        };

        public class AreaDefectMeasureParameter
        {
            public HObject ROI;
            public HTuple VarID;

            public int CheckImageProcess { get; set; } = 0;
            public double Mult { get; set; } = 1;
            public double Add { get; set; } = 0;

            public int coordinate { get; set; } = 0;
            public int io_select { get; set; } = 0;
            public string win_describe { get; set; } = "";
            public int color_img_memery { get; set; } = 0;   //彩色图片内存

            //二值化阀值参数1
            public double threshold_sobel { get; set; } = 3;
            public double area_threshold { get; set; } = 1.5;
            public double threshold_light_lower { get; set; } = 40;
            public double threshold_light_upper { get; set; } = 255;

            //边缘膨胀处理
            public int dilation_area { get; set; } = 1;
            public double dilation_area_width { get; set; } = 3;
            public double dilation_area_height { get; set; } = 3;

            public int open_area_apply { get; set; } = 0;
            public double open_area_width { get; set; } = 3;
            public double open_area_height { get; set; } = 3;

            public int close_area_apply { get; set; } = 0;
            public double close_area_width { get; set; } = 3;
            public double close_area_height { get; set; } = 3;

            //面积挑选参数
            public int select_area_apply { get; set; } = 0;
            public double select_area_min { get; set; } = 0;
            public double select_area_max { get; set; } = 99999;

            //公差参数
            public int area_judge_apply { get; set; } = 0;
            public int mark_center { get; set; } = 0;

            public double area_detect_upper { get; set; } = 10000;
            public double area_detect_lower { get; set; } = 0;

            public double out_area { get; set; } = 0;
            public double out_point_x { get; set; } = 0;
            public double out_point_y { get; set; } = 0;

        }

        public class AreaScratchMeasureParameter
        {
            public HObject ROI;

            //图像处理
            public int CheckImageProcess { get; set; } = 0;
            public double Mult { get; set; } = 1;
            public double Add { get; set; } = 0;

            public int coordinate { get; set; } = 0;
            public int io_select { get; set; } = 0;
            public string win_describe { get; set; } = "";
            public int color_img_memery { get; set; } = 0;    //彩色图片内存

            public double mean_x { get; set; } = 3;
            public double mean_y { get; set; } = 3;
            public double dyn_threshold_value { get; set; } = 30;
            public int dyn_mode { get; set; } = 0;                //检测划痕模式   dark light

            //面积过滤器参数
            public int open_area_apply { get; set; } = 0;        //打开处理启用
            public double open_area_width { get; set; } = 3;     //打开处理宽度
            public double open_area_height { get; set; } = 3;    //打开处理高度
            public int close_area_apply { get; set; } = 0;       //关闭处理启用
            public double close_area_width { get; set; } = 3;    //关闭处理宽度
            public double close_area_height { get; set; } = 3;  //关闭处理高度

            //面积挑选参数
            public int select_area_apply { get; set; } = 0;     //面积挑选启用
            public double select_area_min { get; set; } = 3;    //面积挑选最小值
            public double select_area_max { get; set; } = 3;    //面积挑选最大值

            //长度挑选参数
            public int select_length_apply { get; set; } = 0;     //长度挑选启用
            public double select_length_min { get; set; } = 1;    //长度挑选最小值
            public double select_length_max { get; set; } = 999999;    //长度挑选最大值

            //公差参数
            public int area_judge_apply { get; set; } = 0;       //面积判断启用

            public double area_detect_upper { get; set; } = 1000;   //面积测量值上限
            public double area_detect_lower { get; set; } = 0;   //面积测量值下限


            public double out_area { get; set; } = 0;         //面积测量值
            public int out_count { get; set; } = 0;        //面积测量值

        };

        public class IntensityMeasureParameter
        {
            public HObject ROI;

            //图像处理参数
            public int CheckImageProcess { get; set; } = 0;    //是否图像处理
            public double Mult { get; set; } = 1;            //增益
            public double Add { get; set; } = 0;               //对比度

            public int coordinate { get; set; } = 0;
            public int io_select { get; set; } = 0;
            public string win_describe { get; set; } = "";
            public int color_img_memery { get; set; } = 0;     //彩色图片内存

            public int threshold_apply { get; set; } = 0;
            public int ThresholdLower { get; set; } = 0;
            public int ThresholdUpper { get; set; } = 255;

            public double IntensityLower { get; set; } = 0;
            public double IntensityUpper { get; set; } = 255;

            public double IntensityValue { get; set; } = 0;

        };
        public class AIMeasureParameter
        {
            public HObject ROI;

            public int ai_apply { get; set; } = 0;
            public int save_ai_img { get; set; } = 0;
            public int color_img_memery { get; set; } = 0;    //彩色图片内存
            public int coordinate { get; set; } = 0;
            public int io_select { get; set; } = 0;

            public int base_width { get; set; } = 1280;
            public int base_height { get; set; } = 1024;

        };
        public class AIMeasureParameter_NGTYPE
        {
            public HObject ROI;

            public int ROI_apply { get; set; } = 0;    //面积挑选启用
            //面积挑选参数
            public int select_area_apply { get; set; } = 0;    //面积挑选启用
            public double select_area_min { get; set; } = 0;   //面积挑选最小值
            public double select_area_max { get; set; } = 1000;  //面积挑选最大值

            //宽度挑选参数
            public int select_width_apply { get; set; } = 0;   //宽度挑选启用
            public double select_width_min { get; set; } = 0;   //宽度挑选最小值
            public double select_width_max { get; set; } = 1000;   //宽度挑选最大值
                                                                   //高度挑选参数
            public int select_height_apply { get; set; } = 0;    //高度挑选启用
            public double select_height_min { get; set; } = 0;   //高度挑选最小值
            public double select_height_max { get; set; } = 1000;  //高度挑选最大值

            //面积过滤器参数
            public int open_area_apply { get; set; } = 0;        //打开处理启用
            public double open_area_width { get; set; } = 3;     //打开处理宽度
            public double open_area_height { get; set; } = 3;    //打开处理高度
            public int close_area_apply { get; set; } = 0;       //关闭处理启用
            public double close_area_width { get; set; } = 3;    //关闭处理宽度
            public double close_area_height { get; set; } = 3;   //关闭处理高度

            //公差参数
            public int area_judge_apply { get; set; } = 0;       //面积判断启用
            public double area_detect_upper { get; set; } = 1000;   //面积测量值上限
            public double area_detect_lower { get; set; } = 0;   //面积测量值下限

            public int count_judge_apply { get; set; } = 0;      //个数判断启用
            public int count_detect_upper { get; set; } = 1000;    //个数测量值上限
            public int count_detect_lower { get; set; } = 0;    //个数测量值下限
        };

        public class AI_TRAIN_PARAMETER
        {
            public string train_path { get; set; } = "D:\\AI训练";
            public string train_mark_path { get; set; } = "D:\\AI训练";

            public int img_width { get; set; } = 256;
            public int img_height { get; set; } = 256;

            public int img_channel { get; set; } = 3;
            public int batch_size { get; set; } = 1;
            public int NumTrainSteps { get; set; } = 100;
            public double learn_rate { get; set; } = 0.0001;
        };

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

        };
        public class MOTION_POSITION
        {
            public double fiber_position { get; set; } = 0;
            public double camera_position { get; set; } = 0;
            public double ok_position { get; set; } = 0;
            public double ng_position1 { get; set; } = 0;
            public double ng_position2 { get; set; } = 0;
            public double ng_position3 { get; set; } = 0;
            public double ng_position4 { get; set; } = 0;
        };

        public class CharacterMeasureParameter
        {
            public HObject ROI;

            public int color_img_memery;
            public int coordinate;
            public int location;

            public int mk_display_apply;
            public int mk_threshold;
            public double score;
            public double threshold;
            public double threshold2;
            public double area_select;
            public double area_select2;

            public double area_upper_precent;
            public double area_upper;

            public double ref_point_x;
            public double ref_point_y;
        };

        public TemplateMatchParameter[,,] template_parameter = new TemplateMatchParameter[define_camera_no, define_regedit_no, define_win_no];
        public TemplateMatchModelParameter[,,,] template_model_parameter = new TemplateMatchModelParameter[define_camera_no, define_regedit_no, define_win_no, define_match_model];
        public EdgeMeasureParameter[,,] edge_parameter = new EdgeMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public AreaMeasureParameter[,,] area_parameter = new AreaMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public BarCodeParameter[,,] barcode_parameter = new BarCodeParameter[define_camera_no, define_regedit_no, define_win_no];
        public ColorAreaMeasureParameter[,,] color_area_parameter = new ColorAreaMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public FitCircleMeasureParameter[,,] fitcircle_parameter = new FitCircleMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public OCR_PARAMETER_GLOBAL[,,] ocr_global_parameter = new OCR_PARAMETER_GLOBAL[define_camera_no, define_regedit_no, define_win_no];
        public OCR_PARAMETER[,,,] ocr_parameter = new OCR_PARAMETER[define_camera_no, define_regedit_no, define_win_no, 5];
        public CalaulateMeasureParameter[,,] calculate_parameter = new CalaulateMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public AreaDefectMeasureParameter[,,] area_defect_parameter = new AreaDefectMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public AreaScratchMeasureParameter[,,] area_scratch_parameter = new AreaScratchMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public IntensityMeasureParameter[,,] intensity_parameter = new IntensityMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public AIMeasureParameter[,,] ai_parameter = new AIMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public AI_TRAIN_PARAMETER[,] ai_train_parameter = new AI_TRAIN_PARAMETER[define_camera_no, define_regedit_no];
        public AIMeasureParameter_NGTYPE[,,,] ai_ng_type_parameter = new AIMeasureParameter_NGTYPE[define_camera_no, define_regedit_no, define_win_no, define_ai_defect_count];
        public CharacterMeasureParameter[,,] character_parameter = new CharacterMeasureParameter[define_camera_no, define_regedit_no, define_win_no];
        public AXIS_PARAMETER[] motion_parameter = new AXIS_PARAMETER[8];
        public MOTION_POSITION motion_position = new MOTION_POSITION();

    }
}
