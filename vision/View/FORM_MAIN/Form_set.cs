using Bp.LogHelper;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using vision.Data;
using vision.FORM_SET;
using vision.Service;
using vision.Utils;
using vision.View.FORM_SET;

namespace vision
{
    //定义全局事件
    public delegate void SendEvenHandle_draw_roi(int tool_code, int shape, bool is_mask);
    public delegate void SendEvenHandle_updata_parameter(int tool_code);
    public delegate void SendEvenHandle_updata_image_memery(int tool_code);

    public partial class Form_set : Form
    {

        public static Form_set P_Set_Form = null;
        FileOperate fileoperate = new FileOperate();

        public bool b_updata_program_data { get; set; } = false;
        public string s_program_data { get; set; } = "";

        Form_set_win sub_form_set_win;
        Form_camera sub_form_camera;
        Form_pretreatment sub_form_pretreatment;
        Form_template sub_form_template;
        Form_edge sub_form_edge;
        Form_area sub_form_area;
        Form_fitcircle sub_form_fitcircle;
        Form_intensity sub_form_intensity;
        Form_color sub_form_color;
        Form_scratch sub_form_scratch;
        Form_defect sub_form_defect;
        Form_barcode sub_form_barcode;
        Form_ocr sub_form_ocr;
        Form_character sub_form_character;
        Form_calculate sub_form_calculate;
        Form_AI sub_form_ai;
        Form_io sub_form_io;
        Form_motion sub_form_motion;
        Form_configure sub_form_configure;

        public event SendEvenHandle_updata_image_memery send_updata_img_memery_event;
        public event SendEvenHandle_draw_roi send_draw_roi_event;
        public event SendEvenHandle_updata_parameter send_updata_parameter_event;

        int form_init_position = 896;

        public Form_set()
        {
            InitializeComponent();

            P_Set_Form = this;

            load_configure();
            init_sub_form();

        }
        private void init_sub_form()
        {
            try
            {
                sub_form_set_win = new Form_set_win(P_Set_Form);
                sub_form_set_win.TopLevel = false;
                sub_form_set_win.Parent = panel_set;
                sub_form_set_win.Location = new Point(0, 0);
                panel_set.Controls.Add(sub_form_set_win);

                sub_form_camera = new Form_camera(P_Set_Form);
                sub_form_camera.TopLevel = false;
                sub_form_camera.Parent = panel_set;
                sub_form_camera.Location = new Point(form_init_position, 0);
                panel_set.Controls.Add(sub_form_camera);

                sub_form_pretreatment = new Form_pretreatment(P_Set_Form);
                sub_form_pretreatment.send_updata_pretreatment_event += new SendEvenHandle_updata_pretreatment(updata_pretreatment_event);
                sub_form_pretreatment.TopLevel = false;
                sub_form_pretreatment.Parent = panel_set;
                sub_form_pretreatment.Location = new Point(form_init_position, 0);
                panel_set.Controls.Add(sub_form_pretreatment);

                sub_form_template = new Form_template(P_Set_Form);
                sub_form_template.TopLevel = false;
                sub_form_template.Parent = panel_set;
                sub_form_template.Location = new Point(form_init_position, 0);
                panel_set.Controls.Add(sub_form_template);

                sub_form_io = new Form_io(P_Set_Form);
                sub_form_io.TopLevel = false;
                sub_form_io.Parent = panel_set;
                panel_set.Controls.Add(sub_form_io);

                sub_form_configure = new Form_configure(P_Set_Form);
                sub_form_configure.TopLevel = false;
                sub_form_configure.Parent = panel_set;
                panel_set.Controls.Add(sub_form_configure);

                if (common_memory.GetInstance.tool_apply[0] == 1)
                {
                    sub_form_edge = new Form_edge(P_Set_Form);
                    sub_form_edge.TopLevel = false;
                    sub_form_edge.Parent = panel_set;
                    sub_form_edge.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_edge);

                }
                if (common_memory.GetInstance.tool_apply[1] == 1)
                {
                    sub_form_area = new Form_area(P_Set_Form);
                    sub_form_area.TopLevel = false;
                    sub_form_area.Parent = panel_set;
                    sub_form_area.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_area);
                }
                if (common_memory.GetInstance.tool_apply[2] == 1)
                {
                    sub_form_fitcircle = new Form_fitcircle(P_Set_Form);
                    sub_form_fitcircle.TopLevel = false;
                    sub_form_fitcircle.Parent = panel_set;
                    sub_form_fitcircle.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_fitcircle);
                }
                if (common_memory.GetInstance.tool_apply[3] == 1)
                {
                    sub_form_intensity = new Form_intensity(P_Set_Form);
                    sub_form_intensity.TopLevel = false;
                    sub_form_intensity.Parent = panel_set;
                    sub_form_intensity.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_intensity);
                }
                if (common_memory.GetInstance.tool_apply[4] == 1)
                {

                    sub_form_color = new Form_color(P_Set_Form);
                    sub_form_color.TopLevel = false;
                    sub_form_color.Parent = panel_set;
                    sub_form_color.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_color);
                }
                if (common_memory.GetInstance.tool_apply[5] == 1)
                {
                    sub_form_defect = new Form_defect(P_Set_Form);
                    sub_form_defect.TopLevel = false;
                    sub_form_defect.Parent = panel_set;
                    sub_form_defect.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_defect);
                }
                if (common_memory.GetInstance.tool_apply[6] == 1)
                {

                    sub_form_scratch = new Form_scratch(P_Set_Form);
                    sub_form_scratch.TopLevel = false;
                    sub_form_scratch.Parent = panel_set;
                    sub_form_scratch.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_scratch);

                }
                if (common_memory.GetInstance.tool_apply[7] == 1)
                {

                    sub_form_barcode = new Form_barcode(P_Set_Form);
                    sub_form_barcode.TopLevel = false;
                    sub_form_barcode.Parent = panel_set;
                    sub_form_barcode.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_barcode);
                }
                if (common_memory.GetInstance.tool_apply[8] == 1)
                {
                    sub_form_ocr = new Form_ocr(P_Set_Form);
                    sub_form_ocr.TopLevel = false;
                    sub_form_ocr.Parent = panel_set;
                    sub_form_ocr.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_ocr);
                }
                if (common_memory.GetInstance.tool_apply[9] == 1)
                {
                    sub_form_calculate = new Form_calculate(P_Set_Form);
                    sub_form_calculate.TopLevel = false;
                    sub_form_calculate.Parent = panel_set;
                    sub_form_calculate.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_calculate);
                }
                if (common_memory.GetInstance.tool_apply[10] == 1)
                {
                    sub_form_ai = new Form_AI(P_Set_Form);
                    sub_form_ai.TopLevel = false;
                    sub_form_ai.Parent = panel_set;
                    sub_form_ai.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_ai);
                }
                if (common_memory.GetInstance.tool_apply[11] == 1)
                {
                    sub_form_motion = new Form_motion(P_Set_Form);
                    sub_form_motion.TopLevel = false;
                    sub_form_motion.Parent = panel_set;
                    sub_form_motion.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_motion);
                }
                if (common_memory.GetInstance.tool_apply[12] == 1)
                {
                    sub_form_character = new Form_character(P_Set_Form);
                    sub_form_character.TopLevel = false;
                    sub_form_character.Parent = panel_set;
                    sub_form_character.Location = new Point(form_init_position, 0);
                    panel_set.Controls.Add(sub_form_character);
                }
                for (int i = 1; i <= Memery_Operate.define_camera_no; i++) comboBox_cam_select.Items.Add("相机" + i.ToString());
                for (int i = 1; i <= Memery_Operate.define_regedit_no; i++) comboBox_regedit_id.Items.Add("图片" + i.ToString());
                comboBox_cam_select.SelectedIndex = 0;
                comboBox_regedit_id.SelectedIndex = 0;
            }
            catch (Exception ex)
            {

            }
        }

        private void load_configure()
        {
            try
            {

                string root_path = "D:\\";

                //配置文件读写
                if (fileoperate.FileExist(root_path, "Configure.ini"))
                {
                    common_memory.GetInstance.tool_apply[0] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "边缘检测", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[1] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "面积检测", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[2] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "拟合圆心", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[3] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "亮度检测", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[4] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "颜色面积", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[5] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "缺陷检测", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[6] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "划伤检测", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[7] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "条码识别", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[8] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "字符识别", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[9] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "计算", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[10] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "AI", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[11] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "运动控制", root_path + "Configure.ini"));
                    common_memory.GetInstance.tool_apply[12] = Convert.ToInt16(fileoperate.IniReadValue("检测工具", "字符检测", root_path + "Configure.ini"));
                    GlobalVariables.High_SpeedMode = Convert.ToBoolean(Convert.ToInt16(fileoperate.IniReadValue("软件执行模式", "高速模式", root_path + "Configure.ini")));

                }
                else
                {
                    //自定义功能模块
                    common_memory.GetInstance.tool_apply[0] = 1;   //边缘检测
                    common_memory.GetInstance.tool_apply[1] = 1;   //面积检测
                    common_memory.GetInstance.tool_apply[2] = 1;   //拟合圆心
                    common_memory.GetInstance.tool_apply[3] = 0;   //亮度检测
                    common_memory.GetInstance.tool_apply[4] = 0;   //颜色面积
                    common_memory.GetInstance.tool_apply[5] = 0;   //缺陷检测
                    common_memory.GetInstance.tool_apply[6] = 1;   //划伤检测
                    common_memory.GetInstance.tool_apply[7] = 1;   //条码识别
                    common_memory.GetInstance.tool_apply[8] = 1;   //字符识别
                    common_memory.GetInstance.tool_apply[9] = 1;   //计算
                    common_memory.GetInstance.tool_apply[10] = 0;  //AI
                    common_memory.GetInstance.tool_apply[11] = 0;  //运动控制
                    common_memory.GetInstance.tool_apply[12] = 1;  //字符检测
                    GlobalVariables.High_SpeedMode = true;

                    fileoperate.IniWriteValue("检测工具", "边缘检测", common_memory.GetInstance.tool_apply[0].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "面积检测", common_memory.GetInstance.tool_apply[1].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "拟合圆心", common_memory.GetInstance.tool_apply[2].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "亮度检测", common_memory.GetInstance.tool_apply[3].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "颜色面积", common_memory.GetInstance.tool_apply[4].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "缺陷检测", common_memory.GetInstance.tool_apply[5].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "划伤检测", common_memory.GetInstance.tool_apply[6].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "条码识别", common_memory.GetInstance.tool_apply[7].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "字符识别", common_memory.GetInstance.tool_apply[8].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "计算", common_memory.GetInstance.tool_apply[9].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "AI", common_memory.GetInstance.tool_apply[10].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "运动控制", common_memory.GetInstance.tool_apply[11].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("检测工具", "字符检测", common_memory.GetInstance.tool_apply[12].ToString(), root_path + "Configure.ini");
                    fileoperate.IniWriteValue("软件执行模式", "高速模式", "1", root_path + "Configure.ini");
                }

                button_edge.Visible = common_memory.GetInstance.tool_apply[0] == 1 ? true : false;
                button_area.Visible = common_memory.GetInstance.tool_apply[1] == 1 ? true : false;
                button_fit_circle.Visible = common_memory.GetInstance.tool_apply[2] == 1 ? true : false;
                button_Intensity.Visible = common_memory.GetInstance.tool_apply[3] == 1 ? true : false;
                button_color_area.Visible = common_memory.GetInstance.tool_apply[4] == 1 ? true : false;
                button_defect.Visible = common_memory.GetInstance.tool_apply[5] == 1 ? true : false;
                button_scratch.Visible = common_memory.GetInstance.tool_apply[6] == 1 ? true : false;
                button_barcode.Visible = common_memory.GetInstance.tool_apply[7] == 1 ? true : false;
                button_OCR.Visible = common_memory.GetInstance.tool_apply[8] == 1 ? true : false;
                button_calculate.Visible = common_memory.GetInstance.tool_apply[9] == 1 ? true : false;
                button_AI.Visible = common_memory.GetInstance.tool_apply[10] == 1 ? true : false;
                button_motion_control.Visible = common_memory.GetInstance.tool_apply[11] == 1 ? true : false;
                button_mk.Visible = common_memory.GetInstance.tool_apply[12] == 1 ? true : false;
            }
            catch (Exception)
            {


            }
        }

        public void init_save_window()
        {
            if (SystemConfigure.GetInstance.SysConfigurePara.img_save_identification == 0) return;

            HObject img;
            HTuple hv_width, hv_height;
            hv_width = hv_height = 0;
            HOperatorSet.GenEmptyObj(out img);

            for (int i = 0; i < Memery_Operate.define_camera_no; i++)
            {
                for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                {

                    if (CameraOperate.GetInstance.GrabImage(ref img, 0, i, 0))
                    {
                        HOperatorSet.GetImageSize(img, out hv_width, out hv_height);

                        //创建截屏窗体内存
                        common_memory.GetInstance.dev_open_window_fit_image(img, 0, 0, hv_width, hv_height, out auto_run.GetInstance.run_window_dump[i, j]);

                        HOperatorSet.SetPart(auto_run.GetInstance.run_window_dump[i, j], 0, 0, hv_height - 1, hv_width - 1);

                    }
                }


            }

            img.Dispose();

            //是否截图保存
            auto_run.GetInstance.b_save_identification_apply = Convert.ToBoolean(SystemConfigure.GetInstance.SysConfigurePara.img_save_identification);
            if (auto_run.GetInstance.b_save_identification_apply)
            {
                //设置字体
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        auto_run.GetInstance.set_font(auto_run.GetInstance.run_window_dump[i, j]);
                        HOperatorSet.SetLineWidth(auto_run.GetInstance.run_window_dump[i, j], 5);
                    }

                }
            }
        }

        public void InitConfig()
        {
            if (auto_run.GetInstance.IsInit)
            {
                LogHelper.Error("已经初始化完成,不能重复初始化!");
                return;
            }

            //配置信息初始化
            common_memory.GetInstance._init();  //创建图片内存
            IOperate.GetInstance._init();

            load_tools_memery();  //读取通讯参数

            auto_run.GetInstance.Init();   //打开相机

            //初始化窗口参数
            init_save_window();

        }
        public void excute_switch_pro()
        {
            GlobalVariables.display_note = "更新程序数据中......";
            Form_note frmwait = new Form_note();
            frmwait.Show();
            frmwait.Refresh();
            try
            {
                //切换程序
                s_program_data = GlobalVariables.global_input_varible.program_name + " " + fileoperate.ReadProgramName(GlobalVariables.global_input_varible.program_name);
                common_memory.GetInstance._b_updata_memery = false;

                b_updata_program_data = true;

                load_tools_memery();

                //设定画面也需要切换到对应的程序
                find_program(GlobalVariables.global_input_varible.program_no);

                //保存当前程序号
                save_current_pro(GlobalVariables.global_input_varible.program_no);

                reset_cam_parameter();

                auto_run.GetInstance.read_img_memery_display();

                auto_run.GetInstance.init_ai_model();

                if (Memery_Operate.GetInstance.tool_select != Memery_Operate.TOOL_NAME.run)    //在设置画面
                {
                    reload_memery_data();  //需要重新加载
                    send_updata_parameter_event((int)Memery_Operate.GetInstance.tool_select);
                }
                else
                {
                    //在运行界面  更新显示画面内存选择下拉列表
                    common_memory.GetInstance.b_updata_run_list = true;
                }


            }
            catch (Exception ex)
            {

            }

            frmwait.Close();


        }

        private void save_current_pro(int pro)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\";
                string FileName = "pro.txt";
                fileoperate.WriteTxt(FilePath + FileName, pro.ToString());
            }
            catch (Exception)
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

        public void reset_cam_parameter()
        {
            try
            {
                switch (SystemConfigure.GetInstance.SysConfigurePara.view_layout)
                {
                    case 0:
                        {
                            //相机快门
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[0, 0], 0);


                            break;
                        }
                    case 1:
                        {
                            //相机快门
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[0, 0], 0);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[1, 0], 1);


                            break;
                        }
                    case 2:
                        {
                            //相机快门
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[0, 0], 0);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[1, 0], 1);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[2, 0], 2);

                            break;
                        }
                    case 3:
                        {
                            //相机快门
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[0, 0], 0);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[1, 0], 1);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[2, 0], 2);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[3, 0], 3);

                            break;
                        }
                    case 4:
                        {
                            //相机快门
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[0, 0], 0);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[1, 0], 1);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[2, 0], 2);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[3, 0], 3);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[4, 0], 4);

                            break;
                        }
                    case 5:
                        {
                            //相机快门
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[0, 0], 0);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[1, 0], 1);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[2, 0], 2);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[3, 0], 3);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[4, 0], 4);
                            CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[5, 0], 5);


                            break;
                        }
                }


            }
            catch (System.Exception ex)
            {

            }
        }

        public void display_camera_view()
        {
            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.camera;

            button_camera.BackColor = Color.FromArgb(0, 255, 0);
            button_process.BackColor = Color.Gainsboro;
            button_match.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            //初始化显示相机画面
            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_camera);//将子窗体载入panel

            sub_form_camera.Show();
            sub_form_set_win.Show();

            //预先发送更新事件
            GlobalVariables.global_input_varible.img_memery = 0;   //原始图像

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.camera);

            auto_run.GetInstance.b_auto_view = false;
            common_memory.GetInstance._b_updata_memery = false;

            common_memory.GetInstance.load_img_memery(GlobalVariables.global_input_varible.program_no, comboBox_cam_select.SelectedIndex, comboBox_regedit_id.SelectedIndex, true, ref comboBox_color_memery);
        }

        private void updata_pretreatment_event()
        {
            try
            {
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_color_memery, comboBox_cam_select.SelectedIndex, comboBox_regedit_id.SelectedIndex);

                //各个子界面那边也需要更新
                common_memory.GetInstance.b_updata_run_list = true;

            }
            catch (Exception)
            {

            }
        }

        private void reload_memery_data()
        {
            //需要重新加载内存  首先读取原始图片
            common_memory.GetInstance._b_updata_memery = false;
            CameraOperate.GetInstance.ReadRegisterImage(ref common_memory.GetInstance.template_img[0], null, GlobalVariables.global_input_varible.camera, comboBox_regedit_id.SelectedIndex, false);
            common_memory.GetInstance.load_img_memery(0, GlobalVariables.global_input_varible.camera, GlobalVariables.global_input_varible.regedit, true, ref comboBox_color_memery);
        }


        public void load_tools_memery()
        {
            CameraOperate.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            Pretreatment_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            TemplateMatch.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            Edge_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            Area_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            FitCircle_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            Intensity_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            ColorArea_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            Area_Scratch_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            AreaDefect_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            BarCode_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            OCR_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            Calculate_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            Character_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            AI_Measure.GetInstance._init(GlobalVariables.global_input_varible.program_no);
            motion_control.GetInstance._init();
            SystemConfigure.GetInstance._init(GlobalVariables.global_input_varible.program_no, true);

        }
        private void button_pro_Click(object sender, EventArgs e)
        {
            try
            {
                //弹出系统配置界面
                Form_Pro_manage fs = new Form_Pro_manage();
                fs.ShowDialog();

                //读取标定信息
                CameraOperate.GetInstance._init(GlobalVariables.global_input_varible.program_no);
                load_tools_memery();

                s_program_data = GlobalVariables.global_input_varible.program_name + " " + fileoperate.ReadProgramName(GlobalVariables.global_input_varible.program_name);
                b_updata_program_data = true;

                common_memory.GetInstance._b_updata_memery = false;
                common_memory.GetInstance.load_img_memery(GlobalVariables.global_input_varible.program_no, comboBox_cam_select.SelectedIndex, comboBox_regedit_id.SelectedIndex, true, ref comboBox_color_memery);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_camera_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.camera) return;

            button_camera.BackColor = Color.FromArgb(0, 255, 0);
            button_process.BackColor = Color.Gainsboro;
            button_match.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;
            GlobalVariables.global_input_varible.img_memery = comboBox_color_memery.SelectedIndex = 0;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.camera;

            //预先发送更新事件
            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.camera);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_camera);//将子窗体载入panel

            sub_form_set_win.Show();
            sub_form_camera.Show();

        }

        private void button_process_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.pretreatment) return;

            button_process.BackColor = Color.FromArgb(0, 255, 0);
            button_camera.BackColor = Color.Gainsboro;
            button_match.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            GlobalVariables.global_input_varible.img_memery = comboBox_color_memery.SelectedIndex = 0;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.pretreatment;
            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.pretreatment);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_pretreatment);//将子窗体载入panel
            sub_form_pretreatment.Show();
            sub_form_set_win.Show();
        }

        private void button_match_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.template) return;

            button_match.BackColor = Color.FromArgb(0, 255, 0);
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.template;
            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.template);
            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_template);//将子窗体载入panel
            sub_form_template.Show();
            sub_form_set_win.Show();
        }

        private void button_edge_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.edge) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.FromArgb(0, 255, 0);
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.edge;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.edge);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_edge);//将子窗体载入panel
            sub_form_edge.Show();
            sub_form_set_win.Show();
        }

        private void button_area_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.area) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.FromArgb(0, 255, 0);
            button_fit_circle.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.area;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.area);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_area);//将子窗体载入panel
            sub_form_area.Show();
            sub_form_set_win.Show();
        }

        private void button_fit_circle_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.fitclrcle) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.FromArgb(0, 255, 0);
            button_Intensity.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.fitclrcle;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.fitclrcle);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_fitcircle);//将子窗体载入panel
            sub_form_fitcircle.Show();
            sub_form_set_win.Show();
        }

        private void button_Intensity_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.intensity) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.FromArgb(0, 255, 0);
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.intensity;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.intensity);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_intensity);//将子窗体载入panel
            sub_form_intensity.Show();
            sub_form_set_win.Show();
        }

        private void button_color_area_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.color) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.FromArgb(0, 255, 0);
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.color;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.color);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_color);//将子窗体载入panel
            sub_form_color.Show();
            sub_form_set_win.Show();
        }

        private void button_scratch_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.scratch) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.FromArgb(0, 255, 0);
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.scratch;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.scratch);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_scratch);//将子窗体载入panel
            sub_form_scratch.Show();
            sub_form_set_win.Show();
        }

        private void button_defect_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.defect) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.FromArgb(0, 255, 0);
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.defect;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.defect);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_defect);//将子窗体载入panel
            sub_form_defect.Show();
            sub_form_set_win.Show();
        }

        private void button_barcode_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.barcode) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.FromArgb(0, 255, 0);
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.barcode;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.barcode);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_barcode);//将子窗体载入panel
            sub_form_barcode.Show();
            sub_form_set_win.Show();
        }

        private void button_OCR_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.ocr) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.FromArgb(0, 255, 0);
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.ocr;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.ocr);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_ocr);//将子窗体载入panel
            sub_form_ocr.Show();
            sub_form_set_win.Show();
        }

        private void button_calculate_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.calculate) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.FromArgb(0, 255, 0);
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;
            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.calculate;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.calculate);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_calculate);//将子窗体载入panel
            sub_form_calculate.Show();
            sub_form_set_win.Show();
        }

        private void button_Rect1_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 0, false);
        }

        private void button_rect2_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 1, false);
        }

        private void button_circle_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 2, false);
        }

        private void button_ellip_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 4, false);
        }

        private void button_line_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 5, false);
        }

        private void button_polyg_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 7, false);
        }

        private void button_point_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 6, false);
        }

        private void button_maskrect1_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 0, true);
        }

        private void button_maskrect2_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 1, true);
        }

        private void button_maskcircle_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 2, true);
        }

        private void button_maskellip_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 3, true);
        }

        private void button_maskpolyg_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 7, true);
        }

        private void comboBox_color_memery_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                GlobalVariables.global_input_varible.img_memery = comboBox_color_memery.SelectedIndex;

                //切换图片显示
                send_updata_img_memery_event((int)Memery_Operate.GetInstance.tool_select);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_cam_select_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (CameraOperate.GetInstance.b_grabing)
                {
                    comboBox_cam_select.SelectedIndex = GlobalVariables.global_input_varible.camera;
                    //UIMessageDialog.ShowMessageDialog("请先关闭相机实时采集", UILocalize.InfoTitle, false, UIStyle.Red);
                    UIMessageBox.ShowError("请先关闭相机实时采集");
                    return;
                }

                string CamName = "Cam" + (comboBox_cam_select.SelectedIndex + 1).ToString();
                string RegeditName = "Regedit" + (comboBox_regedit_id.SelectedIndex + 1).ToString();

                GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeditName + "\\";

                //发送事件信息
                GlobalVariables.global_input_varible.camera = comboBox_cam_select.SelectedIndex;
                GlobalVariables.global_input_varible.camera_name = "Cam" + (comboBox_cam_select.SelectedIndex + 1).ToString();

                //需要重新加载内存  首先读取原始图片
                reload_memery_data();

                send_updata_parameter_event((int)Memery_Operate.GetInstance.tool_select);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox_regedit_id_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (CameraOperate.GetInstance.b_grabing)
                {
                    comboBox_regedit_id.SelectedIndex = GlobalVariables.global_input_varible.regedit;

                    //UIMessageDialog.ShowMessageDialog("请先关闭相机实时采集", UILocalize.InfoTitle, false, UIStyle.Red);
                    UIMessageBox.ShowError("请先关闭相机实时采集");
                    return;
                }

                string CamName = "Cam" + (comboBox_cam_select.SelectedIndex + 1).ToString();
                string RegeditName = "Regedit" + (comboBox_regedit_id.SelectedIndex + 1).ToString();

                GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeditName + "\\";

                //发送事件信息
                GlobalVariables.global_input_varible.regedit = comboBox_regedit_id.SelectedIndex;
                GlobalVariables.global_input_varible.regedit_name = comboBox_regedit_id.Text;

                //需要重新加载内存
                reload_memery_data();  //需要重新加载

                send_updata_parameter_event((int)Memery_Operate.GetInstance.tool_select);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_io_configure_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.io) return;
            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.FromArgb(0, 255, 0);
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;
            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.io;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.io);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_io);//将子窗体载入panel
            sub_form_io.Show();
        }

        private void button_sys_configure_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.configure) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.FromArgb(0, 255, 0);
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;
            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.configure;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.configure);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_configure);//将子窗体载入panel
            sub_form_configure.Show();
        }

        private void button_motion_control_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.motion) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.FromArgb(0, 255, 0);
            button_mk.BackColor = Color.Gainsboro;
            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.motion;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.motion);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_motion);//将子窗体载入panel
            sub_form_motion.Show();
            sub_form_set_win.Show();
        }

        private void button_AI_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.AI) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.FromArgb(0, 255, 0);
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.Gainsboro;
            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.AI;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.AI);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_ai);//将子窗体载入panel
            sub_form_ai.Show();
            sub_form_set_win.Show();
        }

        private void button_remove_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, -1, true);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            send_draw_roi_event((int)Memery_Operate.GetInstance.tool_select, 4, true);
        }

        private void button_mk_Click(object sender, EventArgs e)
        {
            if (CameraOperate.GetInstance._draw_img)
            {
                MessageBox.Show("请先鼠标右键释放当前窗口区域");
                return;
            }

            if (Memery_Operate.GetInstance.tool_select == Memery_Operate.TOOL_NAME.character) return;

            button_match.BackColor = Color.Gainsboro;
            button_process.BackColor = Color.Gainsboro;
            button_camera.BackColor = Color.Gainsboro;
            button_edge.BackColor = Color.Gainsboro;
            button_area.BackColor = Color.Gainsboro;
            button_fit_circle.BackColor = Color.Gainsboro;
            button_color_area.BackColor = Color.Gainsboro;
            button_Intensity.BackColor = Color.Gainsboro;
            button_scratch.BackColor = Color.Gainsboro;
            button_defect.BackColor = Color.Gainsboro;
            button_barcode.BackColor = Color.Gainsboro;
            button_OCR.BackColor = Color.Gainsboro;
            button_calculate.BackColor = Color.Gainsboro;
            button_AI.BackColor = Color.Gainsboro;
            button_io_configure.BackColor = Color.Gainsboro;
            button_sys_configure.BackColor = Color.Gainsboro;
            button_motion_control.BackColor = Color.Gainsboro;
            button_mk.BackColor = Color.FromArgb(0, 255, 0);

            Memery_Operate.GetInstance.tool_select = Memery_Operate.TOOL_NAME.character;

            send_updata_parameter_event((int)Memery_Operate.TOOL_NAME.character);

            panel_set.Controls.Clear();
            panel_set.Controls.Add(sub_form_set_win);
            panel_set.Controls.Add(sub_form_character);//将子窗体载入panel
            sub_form_character.Show();
            sub_form_set_win.Show();
        }
    }
}
