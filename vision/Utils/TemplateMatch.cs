using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using System.Xml.Linq;
using ViewWindow.Model;
using vision.Data;
using vision.Service;

namespace vision
{
    class TemplateMatch
    {
        private static TemplateMatch _instance = null;
        public static TemplateMatch GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new TemplateMatch();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;

        FileOperate FileOP = new FileOperate();
        public HTuple templateWindow { get; set; } = null;

        public double[] global_match_angle_out = new double[Memery_Operate.define_camera_no];  //保存当前模板匹配的角度信息
        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];                //存放跟踪定位结果

        //public bool b_material_exist { get; set; } = true;
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        //创建局部变量参数信息
        public TemplateMatchParameter[] local_template_parameter = new TemplateMatchParameter[Memery_Operate.define_camera_no];

        public TemplateMatch()
        {

        }

        public void _init(int program)
        {
            b_init = true;

            for (int i = 0; i < Memery_Operate.define_camera_no; i++)
            {
                local_template_parameter[i] = new TemplateMatchParameter();
                local_template_parameter[i].auto_run_detect_data = new TemplateMatch_Run_Data();
                local_template_parameter[i].auto_run_detect_data.match_count = new int[Memery_Operate.define_win_no];
                local_template_parameter[i].auto_run_detect_data.ShapeMatchHommat2D = new HTuple[Memery_Operate.define_win_no];
                local_template_parameter[i].auto_run_detect_data.ShapeMatchHommat2D_Nagation = new HTuple[Memery_Operate.define_win_no];
                local_template_parameter[i].auto_run_detect_data.out_point_x = new List<double>[Memery_Operate.define_win_no];
                local_template_parameter[i].auto_run_detect_data.out_point_y = new List<double>[Memery_Operate.define_win_no];
                local_template_parameter[i].auto_run_detect_data.out_point_a = new List<double>[Memery_Operate.define_win_no];

                local_template_parameter[i].auto_run_detect_data.out_multiple_data = new List<TemplateMatch_multiple_data>();

                for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                {
                    for (int k = 0; k < Memery_Operate.define_win_no; k++)
                    {
                        Memery_Operate.GetInstance.template_parameter[i, j, k] = new Memery_Operate.TemplateMatchParameter();

                        for (int m = 0; m < Memery_Operate.define_match_model; m++)
                        {
                            Memery_Operate.GetInstance.template_model_parameter[i, j, k, m] = new Memery_Operate.TemplateMatchModelParameter();
                        }
                    }
                }

            }

            List<string> cam_list = new List<string>();
            List<string> regedit_list = new List<string>();
            List<string> win_list = new List<string>();
            List<string> model_list = new List<string>();
            HTuple model_id;
            HObject _object;
            double ref_x, ref_y;
            int cam_no, regedit_no, win_no, model_no;

            string ProgramName, CameraName, RegeditName;
            string FilePath;
            model_id = null;
            ref_x = ref_y = 0.0;
            HOperatorSet.GenEmptyObj(out _object);

            ProgramName = "PM" + program.ToString();
            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\";
            FileOP.GetFolderName(FilePath, ref cam_list);

            for (int i = 0; i < cam_list.Count; i++)  //for camera
            {
                cam_no = Convert.ToInt16(cam_list[i].Substring(3, cam_list[i].Length - 3)) - 1;
                CameraName = cam_list[i];

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\";
                FileOP.GetFolderName(FilePath, ref regedit_list);
                for (int j = 0; j < regedit_list.Count; j++)  //for regedit
                {
                    regedit_no = Convert.ToInt16(regedit_list[j].Substring(7, regedit_list[j].Length - 7)) - 1;
                    RegeditName = regedit_list[j];

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\template\\";
                    FileOP.GetFolderName(FilePath, ref win_list);
                    for (int k = 0; k < win_list.Count; k++)  //for win
                    {
                        win_no = Convert.ToInt16(win_list[k]);

                        if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                        {
                            //读取全局参数
                            read_global_parameter(ref _object, ref _object, ref _object, null, program, cam_no, regedit_no, win_no.ToString(), false, false);
                            read_match_parameter(program, cam_no, regedit_no, win_no.ToString(), false);
                            read_templete_ref_points(ref ref_x, ref ref_y, program, cam_no, regedit_no, win_no);

                        }

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\template\\" + win_list[k] + "\\";
                        FileOP.GetWindowName_Keyword(FilePath, ref model_list, "Model"); //Get All Window
                        for (int m = 0; m < model_list.Count; m++)  //for model
                        {
                            model_no = Convert.ToInt16(model_list[m].Substring(5, model_list[m].Length - 5)) - 1;

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no && model_no < Memery_Operate.define_match_model)
                            {
                                //读取模板参数
                                read_model_information(ref model_id, Memery_Operate.GetInstance.template_parameter[cam_no, regedit_no, win_no].MatchMode, program, cam_no, regedit_no, win_no.ToString(), model_no, false, true);
                                read_model_img(program, cam_no, regedit_no, win_no.ToString(), model_no);
                            }


                        }
                    }
                }
            }

            b_init = false;
        }

        //窗口操作函数
        public void NewWindow(ref ComboBox ComboBoxHandle, int camera, int regedit_id)
        {
            try
            {
                List<string> win_list = new List<string>();

                int NewWindowName = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\";

                FileOP.GetWindowName(FilePath, ref win_list);
                NewWindowName = FileOP.OutWinName(ref win_list);

                FilePath += Convert.ToString(NewWindowName);
                FileOP.CreateFolder(FilePath);

                ComboBoxHandle.Items.Add(Convert.ToString(NewWindowName));
                ComboBoxHandle.Text = Convert.ToString(NewWindowName);
            }
            catch (Exception)
            {

            }

        }

        public bool DeleteWindow(ref ComboBox ComboBoxHandle, int camera, int regedit_id)
        {

            if (MessageBox.Show("        是否删除?", "小提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string WinName = ComboBoxHandle.Text;

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                if (FileOP.FolderExist(FilePath)) FileOP.DeleteFolder(FilePath);

                //将当前这一项删除
                ComboBoxHandle.Items.Remove(WinName);

                if (ComboBoxHandle.Items.Count >= 1) ComboBoxHandle.SelectedIndex = 0;

                return true;
            }
            else return false;
        }


        public bool TemplateDeleteModel(int match_mode, int MatchNO, int camera, int regedit_id, string CurrentWindow)
        {

            if (MessageBox.Show("        是否删除?", "小提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                string MatchName = "Model" + (MatchNO + 1).ToString();
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + CurrentWindow + "\\" + MatchName + "\\";
                if (FileOP.FolderExist(FilePath))
                {
                    FileOP.DeleteFolder(FilePath);

                    HOperatorSet.ClearWindow(templateWindow);
                    MessageBox.Show("删除模板成功!");
                }

                return true;
            }
            else return false;
        }

        public void Load_Window(ref ComboBox ComboBoxHandle, int camera, int regedit_id)
        {
            try
            {
                List<string> winname = new List<string>();

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\";

                FileOP.GetWindowName(FilePath, ref winname);

                ComboBoxHandle.Items.Clear();
                for (int i = 0; i < winname.Count; i++) ComboBoxHandle.Items.Add(winname[i]);
                if (ComboBoxHandle.Items.Count > 0) ComboBoxHandle.SelectedIndex = 0;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public double AngleToRad(double Angle)
        {
            return Angle * Math.PI / 180;
        }
        public double RadToAngle(double Rad)
        {
            return Rad * 180 / Math.PI;
        }

        public void save_model_new_img(HObject image, int camera, int regedit_id, string WinName, int MatchNO)
        {
            try
            {
                string MatchName, CamName, RegeName;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                MatchName = "Model" + (MatchNO + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\" + MatchName + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "origin_img.bmp";
                HOperatorSet.WriteImage(image, "bmp", 0, FilePath + FileName);


            }
            catch (Exception)
            {


            }
        }

        public bool read_model_new_img(HTuple WinHandle, int camera, int regedit_id, int img_memery, string WinName, int MatchNO, HWindow_Final view_port)
        {
            bool flag = true;

            try
            {
                string MatchName, CamName, RegeName;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                MatchName = "Model" + (MatchNO + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\" + MatchName + "\\";
                string FileName = "origin_img.bmp";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (img_memery == 0)
                    {
                        common_memory.GetInstance.template_img[0].Dispose();
                        HOperatorSet.ReadImage(out common_memory.GetInstance.template_img[0], FilePath + FileName);
                    }

                    HOperatorSet.SetWindowParam(WinHandle, "flush", "true");  //open display
                    HOperatorSet.ClearWindow(WinHandle);
                    view_port.var_add_image(common_memory.GetInstance.template_img[img_memery]);
                    HOperatorSet.DispObj(common_memory.GetInstance.template_img[img_memery], WinHandle);

                }
                else
                {
                    flag = false;
                }

            }
            catch (Exception)
            {
                flag = false;

            }

            return flag;
        }


        private HTuple get_match_angle_step(int angle_step)
        {
            HTuple step = 0;
            try
            {
                switch (angle_step)
                {
                    case 0:
                        {
                            step = "auto";
                            break;
                        }
                    case 1:
                        {
                            step = Math.PI / 180;
                            break;
                        }
                    case 2:
                        {
                            step = Math.PI / 90;
                            break;
                        }
                    case 3:
                        {
                            step = Math.PI / 60;
                            break;
                        }
                    case 4:
                        {
                            step = Math.PI / 45;
                            break;
                        }
                    case 5:
                        {
                            step = Math.PI / 35;
                            break;
                        }
                    case 6:
                        {
                            step = Math.PI / 30;
                            break;
                        }
                    case 7:
                        {
                            step = Math.PI / 25;
                            break;
                        }
                    case 8:
                        {
                            step = Math.PI / 22;
                            break;
                        }
                    case 9:
                        {
                            step = Math.PI / 18;
                            break;
                        }
                    case 10:
                        {
                            step = Math.PI / 16;
                            break;
                        }
                }
            }
            catch (System.Exception ex)
            {

            }

            return step;
        }

        private HTuple get_match_level(int level, bool set_mode)
        {
            HTuple step = 0;
            try
            {
                if (set_mode)
                {
                    if (level == 0) step = 0;
                    else step = level - 1;
                }
                else
                {
                    if (level == 0) step = "auto";
                    else step = level - 1;
                }

            }
            catch (System.Exception ex)
            {

            }

            return step;
        }

        private HTuple get_match_metric(int match_mode, int match_metric)
        {
            HTuple metric = 0;
            try
            {
                if (match_mode == 0)
                {
                    switch (match_metric)
                    {
                        case 0:
                            {
                                metric = "ignore_color_polarity";
                                break;
                            }
                        case 1:
                            {
                                metric = "ignore_global_polarity";
                                break;
                            }
                        case 2:
                            {
                                metric = "ignore_local_polarity";
                                break;
                            }
                        case 3:
                            {
                                metric = "use_polarity";
                                break;
                            }
                    }
                }
                else
                {
                    switch (match_metric)
                    {
                        case 0:
                            {
                                metric = "ignore_global_polarity";
                                break;
                            }
                        case 1:
                            {
                                metric = "ignore_global_polarity";
                                break;
                            }
                        case 2:
                            {
                                metric = "ignore_global_polarity";
                                break;
                            }
                        case 3:
                            {
                                metric = "use_polarity";
                                break;
                            }
                    }
                }



            }
            catch (System.Exception ex)
            {

            }

            return metric;
        }

        public void save_templete_ref_points(int camera, int regedit, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement model_ref_x = new XElement("model_ref_x", Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].model_ref_px);
                XElement model_ref_y = new XElement("model_ref_y", Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].model_ref_py);

                root_xel.Add(model_ref_x);
                root_xel.Add(model_ref_y);
                XDoc.Add(root_xel);

                string FileName = "templete_ref_point.xml";//写入模板参数
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {

            }

        }

        public void read_templete_ref_points(ref double px, ref double py, int program, int camera, int regedit, int WinNO)
        {
            try
            {
                string pro_name;

                if (b_init) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinNO.ToString() + "\\";
                string FileName = "templete_ref_point.xml";//写入模板参数
                if (FileOP.FileExist(FilePath, FileName))
                {

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("model_ref_x") != null) px = Convert.ToDouble(root_xele.Element("model_ref_x").Value);
                        if (root_xele.Element("model_ref_y") != null) py = Convert.ToDouble(root_xele.Element("model_ref_y").Value);

                        if (b_init)
                        {
                            Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].model_ref_px = px;
                            Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].model_ref_py = py;
                        }
                    }
                    else
                    {
                        px = Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].model_ref_px;
                        py = Memery_Operate.GetInstance.template_parameter[camera, regedit, WinNO].model_ref_py;
                    }
                }

            }
            catch (System.Exception ex)
            {

            }

        }

        public void updata_model_id(int camera, int regedit, int win_no, int modelno, int match_mode)
        {
            try
            {
                HTuple tuple;

                string CameraName = "Cam" + (camera + 1).ToString();
                string RegeditName = "Regedit" + (regedit + 1).ToString();
                string ModelName = "Model" + (modelno + 1).ToString();
                string FileName;

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CameraName + "\\" + RegeditName + "\\template\\" + win_no.ToString() + "\\" + ModelName + "\\";

                if (match_mode == 0)
                {
                    FileName = "shapeModel.shm";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        if (Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].shape_model_id != null) HOperatorSet.ClearShapeModel(Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].shape_model_id);
                        HOperatorSet.ReadShapeModel(FilePath + FileName, out tuple);
                        Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].shape_model_id = tuple;
                    }
                    else
                    {
                        if (Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].shape_model_id != null) HOperatorSet.ClearShapeModel(Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].shape_model_id);
                        Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].shape_model_id = null;

                    }
                }
                else
                {
                    FileName = "NCCModel.ncm";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        if (Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].ncc_model_id != null) HOperatorSet.ClearNccModel(Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].ncc_model_id);
                        HOperatorSet.ReadNccModel(FilePath + FileName, out tuple);
                        Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].ncc_model_id = tuple;
                    }
                    else
                    {
                        if (Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].ncc_model_id != null) HOperatorSet.ClearNccModel(Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].ncc_model_id);
                        Memery_Operate.GetInstance.template_model_parameter[camera, regedit, win_no, modelno].ncc_model_id = null;
                    }

                }


            }
            catch (System.Exception ex)
            {

            }

        }

        public void match_threshold(HObject SettingImage, HObject shape_roi, ref HObject bin_img, HTuple WindowHandle, int camera, bool display)
        {
            try
            {
                HObject reduce_img, area_region;
                HTuple hv_width, hv_height;

                HOperatorSet.GenEmptyObj(out reduce_img);
                HOperatorSet.GenEmptyObj(out area_region);
                HOperatorSet.GenEmptyObj(out bin_img);

                reduce_img.Dispose(); area_region.Dispose();
                HOperatorSet.ReduceDomain(SettingImage, shape_roi, out reduce_img);
                HOperatorSet.Threshold(reduce_img, out area_region, local_template_parameter[camera].threshold_lower, local_template_parameter[camera].threshold_upper);

                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.FillUp(area_region, out ExpTmpOutVar_0);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningRectangle1(area_region, out ExpTmpOutVar_0, 30, 30);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ClosingRectangle1(area_region, out ExpTmpOutVar_0, 30, 30);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.FillUp(area_region, out ExpTmpOutVar_0);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }


                HOperatorSet.GetImageSize(SettingImage, out hv_width, out hv_height);

                bin_img.Dispose();
                HOperatorSet.RegionToBin(area_region, out bin_img, 255, 0, hv_width, hv_height);


                if (display)
                {
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetLineWidth(WindowHandle, 1);
                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.DispObj(area_region, WindowHandle);

                }


            }
            catch (Exception)
            {

            }
        }

        public void match_threshold_display(HObject SettingImage, HTuple WindowHandle, int camera, int regedit_id, string WinName)
        {
            try
            {
                HObject area_region, model_roi, reduce_img;

                HOperatorSet.GenEmptyObj(out area_region);
                HOperatorSet.GenEmptyObj(out reduce_img);
                HOperatorSet.GenEmptyObj(out model_roi);

                read_model_roi(ref model_roi, WindowHandle, camera, regedit_id, WinName, false);

                reduce_img.Dispose();
                HOperatorSet.ReduceDomain(SettingImage, model_roi, out reduce_img);

                area_region.Dispose();
                HOperatorSet.Threshold(reduce_img, out area_region, local_template_parameter[camera].threshold_lower, local_template_parameter[camera].threshold_upper);

                reduce_img.Dispose();

                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.FillUp(area_region, out ExpTmpOutVar_0);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningRectangle1(area_region, out ExpTmpOutVar_0, 30, 30);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ClosingRectangle1(area_region, out ExpTmpOutVar_0, 30, 30);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.FillUp(area_region, out ExpTmpOutVar_0);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }

                HOperatorSet.SetWindowParam(WindowHandle, "flush", "true");
                HOperatorSet.DispObj(SettingImage, WindowHandle);

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetLineWidth(WindowHandle, 1);
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.DispObj(area_region, WindowHandle);

                area_region.Dispose();


            }
            catch (Exception)
            {

            }
        }

        public void ShapeMatchCreateModel(HObject[] SettingImage, HObject ROI, HTuple WindowHandle, int camera, int regedit_id, string WinName, int MatchNO)
        {
            HObject ImageModel, ModelRegion, CropDomainImage, reduce_img, scale_img, bin_img, gray_img;
            double angle_start, angle_extent;
            HTuple match_min_contrast, match_level, match_angle_step, WindowWidth, WindowHeight, area, RefPointY, RefPointX, ShapeModelID, match_metric;
            HTuple channels = null;

            //变量初始化   
            HOperatorSet.GenEmptyObj(out ImageModel);
            HOperatorSet.GenEmptyObj(out reduce_img);
            HOperatorSet.GenEmptyObj(out ModelRegion);
            HOperatorSet.GenEmptyObj(out CropDomainImage);
            HOperatorSet.GenEmptyObj(out scale_img);
            HOperatorSet.GenEmptyObj(out bin_img);
            HOperatorSet.GenEmptyObj(out gray_img);

            try
            {
                string ShapeFileName = "";
                string MatchName = "Model" + (MatchNO + 1).ToString();
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNo = Convert.ToInt16(WinName);

                //create folder
                string ShapeFilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\" + MatchName + "\\";
                if (!FileOP.FolderExist(ShapeFilePath)) FileOP.CreateFolder(ShapeFilePath);

                //首先判断图片通道
                HOperatorSet.CountChannels(SettingImage[0], out channels); //获取图片是黑白的还是彩色的
                if (channels.Length == 0) return;
                if (channels == 3)
                {
                    gray_img.Dispose();
                    HOperatorSet.Rgb1ToGray(SettingImage[0], out gray_img);
                }
                else
                {
                    gray_img.Dispose();
                    HOperatorSet.CopyObj(SettingImage[0], out gray_img, 1, -1);
                }

                angle_start = 0 - AngleToRad(local_template_parameter[camera].match_angle);
                angle_extent = 2 * AngleToRad(local_template_parameter[camera].match_angle);

                match_level = get_match_level(local_template_parameter[camera].level, false);
                match_angle_step = get_match_angle_step(local_template_parameter[camera].angle_step);
                match_metric = get_match_metric(local_template_parameter[camera].MatchMode, local_template_parameter[camera].metric);

                HOperatorSet.TupleConcat(local_template_parameter[camera].Contrast, local_template_parameter[camera].Contrast_Filter, out match_min_contrast);

                //全局图像增强
                scale_img.Dispose();
                if (local_template_parameter[camera].CheckImageProcess == 1) HOperatorSet.ScaleImage(gray_img, out scale_img, local_template_parameter[camera].Mult, local_template_parameter[camera].Add);
                else HOperatorSet.CopyObj(gray_img, out scale_img, 1, -1);

                gray_img.Dispose();
                reduce_img.Dispose();
                CropDomainImage.Dispose();
                HOperatorSet.ReduceDomain(scale_img, ROI, out reduce_img);

                if (local_template_parameter[camera].threshold_apply == 1)
                {
                    match_threshold(scale_img, ROI, ref bin_img, WindowHandle, camera, false);
                    HOperatorSet.ReduceDomain(bin_img, ROI, out reduce_img);
                }


                HOperatorSet.CropDomain(reduce_img, out CropDomainImage);
                HOperatorSet.GetImageSize(CropDomainImage, out WindowWidth, out WindowHeight);

                //显示模板图片
                HOperatorSet.ClearWindow(templateWindow);
                HOperatorSet.SetPart(templateWindow, 0, 0, WindowHeight - 1, WindowWidth - 1);
                HOperatorSet.DispObj(CropDomainImage, templateWindow);

                //写入模板图片
                ShapeFileName = "model_image.bmp";
                HOperatorSet.WriteImage(CropDomainImage, "bmp", 0, ShapeFilePath + ShapeFileName);
                if (GlobalVariables.High_SpeedMode) Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNo, MatchNO].model_img = CropDomainImage;

                //get ref points
                HOperatorSet.AreaCenter(ROI, out area, out RefPointY, out RefPointX);
                if (RefPointX.Length == 0) RefPointX = 0; if (RefPointY.Length == 0) RefPointY = 0;

                if (MatchNO == 0)
                {
                    Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].model_ref_px = RefPointX.ToDArr()[0];
                    Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].model_ref_py = RefPointY.ToDArr()[0];
                }

                //display object
                HOperatorSet.DispObj(scale_img, WindowHandle);
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.DispObj(ROI, WindowHandle);

                scale_img.Dispose();

                switch (local_template_parameter[camera].MatchMode)
                {
                    case 0:  //shapematch
                        {
                            HOperatorSet.SetCheck("~give_error");
                            ImageModel.Dispose();
                            ModelRegion.Dispose();
                            HOperatorSet.InspectShapeModel(reduce_img, out ImageModel, out ModelRegion, 1, match_min_contrast);  //获取模板Region
                            HOperatorSet.CreateShapeModel(ImageModel, match_level, angle_start, angle_extent, match_angle_step, "auto", match_metric, match_min_contrast, "auto", out ShapeModelID);
                            HOperatorSet.SetCheck("give_error");

                            reduce_img.Dispose();

                            //显示模板Region
                            HOperatorSet.DispObj(ModelRegion, WindowHandle);

                            ShapeFileName = "shapeModel.shm";//写入模板文件
                            HOperatorSet.WriteShapeModel(ShapeModelID, ShapeFilePath + ShapeFileName);
                            HOperatorSet.ClearShapeModel(ShapeModelID);
                            if (GlobalVariables.High_SpeedMode) updata_model_id(camera, regedit_id, WinNo, MatchNO, 0);       //更新Model_ID内存

                            break;

                        }
                    case 1:  //nccmatch
                        {

                            HOperatorSet.SetCheck("~give_error");
                            HOperatorSet.CreateNccModel(reduce_img, match_level, angle_start, angle_extent, match_angle_step, match_metric, out ShapeModelID);
                            HOperatorSet.SetCheck("give_error");
                            reduce_img.Dispose();


                            ShapeFileName = "NCCModel.ncm";
                            HOperatorSet.WriteNccModel(ShapeModelID, ShapeFilePath + ShapeFileName);
                            HOperatorSet.ClearNccModel(ShapeModelID);
                            if (GlobalVariables.High_SpeedMode) updata_model_id(camera, regedit_id, WinNo, MatchNO, 1);       //更新Model_ID内存

                            break;
                        }
                }

                //只有模板0需要更新坐标信息
                if (MatchNO == 0)
                {
                    ShapeFilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                    if (!FileOP.FolderExist(ShapeFilePath)) FileOP.CreateFolder(ShapeFilePath);

                    ShapeFileName = "model_region.reg";//写入模板Region
                    HOperatorSet.WriteRegion(ModelRegion, ShapeFilePath + ShapeFileName);
                    if (GlobalVariables.High_SpeedMode)
                    {
                        Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].model_region.Dispose();
                        HOperatorSet.CopyObj(ModelRegion, out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].model_region, 1, -1);

                    }

                    ShapeFileName = "model_roi.reg";//写入模板Region
                    HOperatorSet.WriteRegion(ROI, ShapeFilePath + ShapeFileName);
                    if (GlobalVariables.High_SpeedMode)
                    {
                        Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].model_roi.Dispose();
                        HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].model_roi, 1, -1);
                    }

                    //写入模板基准坐标
                    save_templete_ref_points(camera, regedit_id, WinNo);

                }



            }
            catch (HOperatorException exception)  //halcon err handle
            {
                MessageBox.Show(exception.Message, "HALCON Error # " + exception.GetErrorNumber());
            }
        }
        public void save_template_use(int match_mode, int camera, int regedit_id, string WinName)
        {
            try
            {
                HTuple tuple;
                string CamName, RegeName;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\global\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);


                HOperatorSet.TupleGenConst(1, match_mode, out tuple);

                string FileName = "use_match.tup";
                HOperatorSet.WriteTuple(tuple, FilePath + FileName);

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool read_out_data(int camera, int regedit_id, string WinName)
        {
            bool flag = true;

            try
            {

                HTuple tuple = null;
                int WinNO = 0;



                //out_data.out_point_x = out_data.out_point_y = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                if (WinName != "") WinNO = Convert.ToInt16(WinName);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\global\\";
                string FileName = "out_data_x.tup";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadTuple(FilePath + FileName, out tuple);
                    //  out_data.out_point_x = tuple;

                    //out_data.out_point_x = Memery_Operate.template_global_parameter[program, camera, regedit_id, WinNO].out_point_x;
                    //out_data.out_point_y = Memery_Operate.template_global_parameter[program, camera, regedit_id, WinNO].out_point_y;
                }

                FileName = "out_data_y.tup";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadTuple(FilePath + FileName, out tuple);

                    //   out_data.out_point_y = tuple;
                    //out_data.out_point_x = Memery_Operate.template_global_parameter[program, camera, regedit_id, WinNO].out_point_x;
                    //out_data.out_point_y = Memery_Operate.template_global_parameter[program, camera, regedit_id, WinNO].out_point_y;

                }

                FileName = "out_data_a.tup";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadTuple(FilePath + FileName, out tuple);

                    // out_data.out_point_a = tuple;
                    //out_data.out_point_x = Memery_Operate.template_global_parameter[program, camera, regedit_id, WinNO].out_point_x;
                    //out_data.out_point_y = Memery_Operate.template_global_parameter[program, camera, regedit_id, WinNO].out_point_y;

                }

                // if (out_data.out_point_x.ToDArr()[0] == 0 && out_data.out_point_y.ToDArr()[0] == 0) flag = false;
            }
            catch (System.Exception ex)
            {
                flag = false;
            }

            return flag;
        }

        public void read_template_use(ref int match_mode, int camera, int regedit_id, string WinName)
        {
            try
            {
                HTuple tuple;
                string CamName, RegeName;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\global\\";
                string FileName = "use_match.tup";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadTuple(FilePath + FileName, out tuple);

                    match_mode = tuple.TupleSelect(0).ToIArr()[0];
                }
                else match_mode = 0;

            }
            catch (System.Exception ex)
            {

            }
        }

        public void SaveParameter(int camera, int regedit_id, string WinName, int MatchNO)
        {
            try
            {
                int i_count = 0;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string MatchName = "Model" + (MatchNO + 1).ToString();
                int WinNo = Convert.ToInt32(WinName);
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].Add);
                XElement MatchMode = new XElement("MatchMode", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].MatchMode);
                XElement match_angle = new XElement("match_angle", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].match_angle);
                XElement Contrast = new XElement("Contrast", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].Contrast);
                XElement Contrast_Filter = new XElement("Contrast_Filter", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].Contrast_Filter);
                XElement MinScore = new XElement("MinScore", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].MinScore);
                XElement MatchNum = new XElement("MatchNum", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].MatchNum);
                XElement level = new XElement("level", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].level);
                XElement angle_step = new XElement("angle_step", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].angle_step);
                XElement metric = new XElement("metric", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].metric);
                XElement overlap = new XElement("overlap", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].overlap);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].io_select);
                XElement identification_apply = new XElement("identification_apply", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].identification_apply);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].color_img_memery);
                XElement match_count_apply = new XElement("match_count_apply", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].match_count_apply);
                XElement center_points_out_apply = new XElement("center_points_out_apply", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].center_points_out_apply);
                XElement center_points_deviation_out_apply = new XElement("center_points_deviation_out_apply", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].center_points_deviation_out_apply);
                XElement angle_out_apply = new XElement("angle_out_apply", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].angle_out_apply);
                XElement data_out_memery = new XElement("data_out_memery", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].data_out_memery);
                XElement detect_match_count = new XElement("detect_match_count", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].detect_match_count);
                XElement threshold_apply = new XElement("threshold_apply", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].threshold_apply);
                XElement threshold_lower = new XElement("threshold_lower", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].threshold_lower);
                XElement threshold_upper = new XElement("threshold_upper", Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].threshold_upper);

                //保存数组数据
                XElement root_px = new XElement("px_array");
                i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].detect_point_x)
                {
                    i_count++;
                    XElement column_data = new XElement("px" + i_count.ToString(), item);
                    root_px.Add(column_data);
                }

                XElement root_py = new XElement("py_array");
                i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].detect_point_y)
                {
                    i_count++;
                    XElement column_data = new XElement("py" + i_count.ToString(), item);
                    root_py.Add(column_data);
                }

                XElement root_pa = new XElement("pa_array");
                i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].detect_point_a)
                {
                    i_count++;
                    XElement column_data = new XElement("pa" + i_count.ToString(), item);
                    root_pa.Add(column_data);
                }

                XElement root_ps = new XElement("ps_array");
                i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNo].detect_point_s)
                {
                    i_count++;
                    XElement column_data = new XElement("ps" + i_count.ToString(), item);
                    root_ps.Add(column_data);
                }

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(MatchMode);
                root_xel.Add(match_angle);
                root_xel.Add(Contrast);
                root_xel.Add(Contrast_Filter);
                root_xel.Add(MinScore);
                root_xel.Add(MatchNum);
                root_xel.Add(level);
                root_xel.Add(angle_step);
                root_xel.Add(metric);
                root_xel.Add(overlap);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(identification_apply);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(match_count_apply);
                root_xel.Add(center_points_out_apply);
                root_xel.Add(center_points_deviation_out_apply);
                root_xel.Add(angle_out_apply);
                root_xel.Add(data_out_memery);
                root_xel.Add(detect_match_count);
                root_xel.Add(threshold_apply);
                root_xel.Add(threshold_lower);
                root_xel.Add(threshold_upper);
                root_xel.Add(root_px);
                root_xel.Add(root_py);
                root_xel.Add(root_pa);
                root_xel.Add(root_ps);

                XDoc.Add(root_xel);

                string FileName = "MatchGlobalPara.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void read_match_parameter(int program, int camera, int regedit_id, string WinName, bool mix_pro_mode)
        {
            try
            {

                int WinNO = Convert.ToInt16(WinName);

                if (b_init || !GlobalVariables.High_SpeedMode)
                {
                    string pro_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();

                    if (mix_pro_mode || b_init) pro_name = "PM" + program.ToString();
                    else pro_name = GlobalVariables.global_input_varible.program_name;


                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                    string FileName = "MatchGlobalPara.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("MatchMode") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].MatchMode = Convert.ToInt16(root_xele.Element("MatchMode").Value);
                        if (root_xele.Element("match_angle") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].match_angle = Convert.ToDouble(root_xele.Element("match_angle").Value);
                        if (root_xele.Element("Contrast") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Contrast = Convert.ToDouble(root_xele.Element("Contrast").Value);
                        if (root_xele.Element("Contrast_Filter") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Contrast_Filter = Convert.ToDouble(root_xele.Element("Contrast_Filter").Value);
                        if (root_xele.Element("MinScore") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].MinScore = Convert.ToDouble(root_xele.Element("MinScore").Value);
                        if (root_xele.Element("MatchNum") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].MatchNum = Convert.ToInt16(root_xele.Element("MatchNum").Value);
                        if (root_xele.Element("level") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].level = Convert.ToInt16(root_xele.Element("level").Value);
                        if (root_xele.Element("angle_step") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].angle_step = Convert.ToInt16(root_xele.Element("angle_step").Value);
                        if (root_xele.Element("metric") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].metric = Convert.ToInt16(root_xele.Element("metric").Value);
                        if (root_xele.Element("overlap") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].overlap = Convert.ToDouble(root_xele.Element("overlap").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("identification_apply") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].identification_apply = Convert.ToInt16(root_xele.Element("identification_apply").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("match_count_apply") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].match_count_apply = Convert.ToInt16(root_xele.Element("match_count_apply").Value);
                        if (root_xele.Element("center_points_out_apply") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].center_points_out_apply = Convert.ToInt16(root_xele.Element("center_points_out_apply").Value);
                        if (root_xele.Element("center_points_deviation_out_apply") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].center_points_deviation_out_apply = Convert.ToInt16(root_xele.Element("center_points_deviation_out_apply").Value);
                        if (root_xele.Element("angle_out_apply") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].angle_out_apply = Convert.ToInt16(root_xele.Element("angle_out_apply").Value);
                        if (root_xele.Element("data_out_memery") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].data_out_memery = Convert.ToInt16(root_xele.Element("data_out_memery").Value);
                        if (root_xele.Element("detect_match_count") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_match_count = Convert.ToInt16(root_xele.Element("detect_match_count").Value);
                        if (root_xele.Element("threshold_apply") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].threshold_apply = Convert.ToInt16(root_xele.Element("threshold_apply").Value);
                        if (root_xele.Element("threshold_lower") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].threshold_lower = Convert.ToInt16(root_xele.Element("threshold_lower").Value);
                        if (root_xele.Element("threshold_upper") != null) Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].threshold_upper = Convert.ToInt16(root_xele.Element("threshold_upper").Value);

                        var px_array = (from n in xDoc.Root.Descendants("px_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in px_array) { Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_x.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }

                        var py_array = (from n in xDoc.Root.Descendants("py_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in py_array) { Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_y.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }

                        var pa_array = (from n in xDoc.Root.Descendants("pa_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in pa_array) { Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_a.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }

                        var ps_array = (from n in xDoc.Root.Descendants("ps_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in ps_array) { Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_s.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }

                    }

                }

                //将参数读取到本地
                local_template_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_template_parameter[camera].Mult = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Mult;
                local_template_parameter[camera].Add = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Add;
                local_template_parameter[camera].MatchMode = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].MatchMode;
                local_template_parameter[camera].match_angle = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].match_angle;
                local_template_parameter[camera].Contrast = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Contrast;
                local_template_parameter[camera].Contrast_Filter = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].Contrast_Filter;
                local_template_parameter[camera].MinScore = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].MinScore;
                local_template_parameter[camera].MatchNum = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].MatchNum;
                local_template_parameter[camera].level = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].level;
                local_template_parameter[camera].angle_step = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].angle_step;
                local_template_parameter[camera].metric = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].metric;
                local_template_parameter[camera].overlap = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].overlap;

                local_template_parameter[camera].coordinate = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].coordinate;
                local_template_parameter[camera].io_select = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].io_select;
                local_template_parameter[camera].identification_apply = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].identification_apply;
                local_template_parameter[camera].win_describe = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].win_describe;
                local_template_parameter[camera].color_img_memery = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_template_parameter[camera].match_count_apply = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].match_count_apply;

                local_template_parameter[camera].center_points_out_apply = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].center_points_out_apply;
                local_template_parameter[camera].center_points_deviation_out_apply = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].center_points_deviation_out_apply;
                local_template_parameter[camera].angle_out_apply = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].angle_out_apply;
                local_template_parameter[camera].data_out_memery = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].data_out_memery;
                local_template_parameter[camera].detect_match_count = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_match_count;

                local_template_parameter[camera].threshold_apply = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].threshold_apply;
                local_template_parameter[camera].threshold_lower = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].threshold_lower;
                local_template_parameter[camera].threshold_upper = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].threshold_upper;

                local_template_parameter[camera].detect_point_x = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_x;
                local_template_parameter[camera].detect_point_y = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_y;
                local_template_parameter[camera].detect_point_a = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_a;
                local_template_parameter[camera].detect_point_s = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_s;
            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }


        }


        public void read_global_parameter(ref HObject Search_ROI, ref HObject model_region, ref HObject model_roi, HTuple WindowHandle, int program, int camera, int regedit_id, string WinName, bool _display, bool mix_pro_mode)
        {
            try
            {
                int WinNO = 0;
                string pro_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                if (WinName != "") WinNO = Convert.ToInt16(WinName);

                if (mix_pro_mode || b_init) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                HOperatorSet.GenEmptyObj(out model_roi);
                HOperatorSet.GenEmptyObj(out model_region);
                HOperatorSet.GenEmptyObj(out Search_ROI);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                string FileName = "model_roi.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out model_roi);
                    model_roi.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out model_roi, FilePath + FileName);

                        if (b_init)
                        {
                            HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_roi);
                            Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_roi.Dispose();
                            HOperatorSet.CopyObj(model_roi, out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_roi, 1, -1);

                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_roi, out model_roi, 1, -1);
                    }

                    if (_display)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.DispObj(model_roi, WindowHandle);
                    }

                }
                FileName = "model_region.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out model_region);
                    model_region.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out model_region, FilePath + FileName);

                        if (b_init)
                        {
                            HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_region);
                            Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_region.Dispose();
                            HOperatorSet.CopyObj(model_region, out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_region, 1, -1);

                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_region, out model_region, 1, -1);
                    }


                }

                FileName = "ROISearch.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out Search_ROI);
                    Search_ROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out Search_ROI, FilePath + FileName);
                        if (b_init)
                        {
                            Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].search_roi.Dispose();
                            HOperatorSet.CopyObj(Search_ROI, out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].search_roi, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].search_roi, out Search_ROI, 1, -1);
                    }

                    if (_display)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.DispObj(Search_ROI, WindowHandle);
                    }

                }

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

        }

        public void read_model_roi(ref HObject Search_ROI, HTuple WindowHandle, int camera, int regedit_id, string WinName, bool _display)
        {
            try
            {
                int WinNO = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                if (WinName != "") WinNO = Convert.ToInt16(WinName);

                HOperatorSet.GenEmptyObj(out Search_ROI);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                string FileName = "model_roi.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out Search_ROI);
                    Search_ROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out Search_ROI, FilePath + FileName);
                        if (b_init)
                        {
                            Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_roi.Dispose();
                            HOperatorSet.CopyObj(Search_ROI, out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_roi, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].model_roi, out Search_ROI, 1, -1);
                    }

                    if (_display)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.DispObj(Search_ROI, WindowHandle);
                    }

                }

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

        }

        public void read_model_img(int program, int camera, int regedit_id, string WinName, int MatchNO)
        {
            try
            {
                HObject model_img;
                HTuple img_width, img_height;

                HOperatorSet.GenEmptyObj(out model_img);

                int WinNO = 0;
                string pro_name;
                string ModelName = "Model" + (MatchNO + 1).ToString();
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                if (WinName != "") WinNO = Convert.ToInt16(WinName);

                if (b_init) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\" + ModelName + "\\";
                string FileName = "model_image.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out model_img);
                    model_img.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadImage(out model_img, FilePath + FileName);

                        if (b_init) Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].model_img = model_img;

                    }
                    else
                    {
                        model_img = Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].model_img;

                    }

                    if (!b_init)
                    {
                        HOperatorSet.GetImageSize(model_img, out img_width, out img_height);
                        HOperatorSet.ClearWindow(templateWindow);
                        HOperatorSet.SetPart(templateWindow, 0, 0, img_height - 1, img_width - 1);
                        HOperatorSet.DispObj(model_img, templateWindow);
                    }

                }
                else
                {
                    HOperatorSet.ClearWindow(templateWindow);
                }


            }
            catch (System.Exception ex)
            {
            }
        }

        public bool read_model_information(ref HTuple ShapeModelID, int match_mode, int program, int camera, int regedit_id, string WinName, int MatchNO, bool mix_pro_mode, bool init_mode)
        {
            bool flag = false;

            try
            {
                string pro_name, FileName;
                ShapeModelID = null;

                string ModelName = "Model" + (MatchNO + 1).ToString();
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNO = Convert.ToInt16(WinName);

                if (mix_pro_mode || b_init) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\" + ModelName + "\\";


                if (init_mode)
                {
                    FileName = "shapeModel.shm";//模板文件
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        flag = true;

                        if (b_init || !GlobalVariables.High_SpeedMode)
                        {
                            HOperatorSet.ReadShapeModel(FilePath + FileName, out ShapeModelID);
                            if (b_init) Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].shape_model_id = ShapeModelID;

                        }
                        else
                        {
                            ShapeModelID = Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].shape_model_id;
                        }
                    }

                    FileName = "NCCModel.ncm";//模板文件
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        flag = true;
                        if (b_init || !GlobalVariables.High_SpeedMode)
                        {
                            HOperatorSet.ReadNccModel(FilePath + FileName, out ShapeModelID);

                            if (b_init) Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].ncc_model_id = ShapeModelID;
                        }
                        else
                        {
                            ShapeModelID = Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].ncc_model_id;
                        }
                    }
                }
                else
                {
                    if (match_mode == 0)
                    {

                        FileName = "shapeModel.shm";//模板文件
                        if (FileOP.FileExist(FilePath, FileName))
                        {
                            flag = true;
                            if (b_init || !GlobalVariables.High_SpeedMode)
                            {
                                HOperatorSet.ReadShapeModel(FilePath + FileName, out ShapeModelID);
                                if (b_init) Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].shape_model_id = ShapeModelID;

                            }
                            else
                            {
                                ShapeModelID = Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].shape_model_id;
                            }
                        }

                    }
                    else
                    {

                        FileName = "NCCModel.ncm";//模板文件
                        if (FileOP.FileExist(FilePath, FileName))
                        {
                            flag = true;
                            if (b_init || !GlobalVariables.High_SpeedMode)
                            {
                                HOperatorSet.ReadNccModel(FilePath + FileName, out ShapeModelID);

                                if (b_init) Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].ncc_model_id = ShapeModelID;
                            }
                            else
                            {
                                ShapeModelID = Memery_Operate.GetInstance.template_model_parameter[camera, regedit_id, WinNO, MatchNO].ncc_model_id;
                            }
                        }
                    }
                }



            }
            catch (System.Exception ex)
            {
            }

            return flag;
        }

        public void CreateSearchArea(HObject SearchROI, int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROISearch.reg";
                HOperatorSet.WriteRegion(SearchROI, FilePath + FileName);

                int WinNO = Convert.ToInt16(WinName);
                HOperatorSet.CopyObj(SearchROI, out Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].search_roi, 1, -1);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void write_roi_xlm(int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI_data.xlm";
                ROI_Control.GetInstance.save_roi(FilePath + FileName);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void read_roi_xlm(int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                string FileName = "ROI_data.xlm";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    ROI_Control.GetInstance.read_roi(FilePath, FileName);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public void create_multiple_match_hom2D(int camera, int regedit, int cursel, int win_no)
        {
            try
            {
                HTuple new_x, new_y, new_angle;
                double ref_px, ref_py;
                new_x = new_y = new_angle = null;
                ref_px = ref_py = 0;

                read_templete_ref_points(ref ref_px, ref ref_py, 0, camera, regedit, win_no);

                new_x = local_template_parameter[camera].auto_run_detect_data.out_point_x[win_no][cursel];
                new_y = local_template_parameter[camera].auto_run_detect_data.out_point_y[win_no][cursel];
                new_angle = local_template_parameter[camera].auto_run_detect_data.out_point_a[win_no][cursel];

                //目前只支持一个窗口多个匹配结果，后续有别的需求再更新
                HOperatorSet.VectorAngleToRigid(ref_py, ref_px, 0, new_y, new_x, new_angle, out local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D[win_no]);
                HOperatorSet.VectorAngleToRigid(new_y, new_x, new_angle, ref_py, ref_px, 0, out local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D_Nagation[win_no]);

            }
            catch (Exception)
            {
            }
        }


        public bool template_detect(HObject[] SettingImage, HTuple WindowHandle, ref TemplateMatchParameter parameter, int camera, int regedit_id, string WinName, int MatchNO)
        {
            HObject ShapeROI, model_roi, SearchROI, model_region, ImageReduced, affine_shape_roi, scale_img, gray_img, bin_img;
            HTuple row, column, angle, score, match_level, model_id, hom2d, channels;
            double angle_start, angle_extent, local_min_score, model_ref_px, model_ref_py;
            int match_count = 0;
            bool ShapeFlag = true;
            try
            {
                string MatchName, CamName, RegeName, FilePath, FileName;

                HOperatorSet.GenEmptyObj(out model_roi);
                HOperatorSet.GenEmptyObj(out model_region);
                HOperatorSet.GenEmptyObj(out SearchROI);
                HOperatorSet.GenEmptyObj(out affine_shape_roi);
                HOperatorSet.GenEmptyObj(out ImageReduced);
                HOperatorSet.GenEmptyObj(out scale_img);
                HOperatorSet.GenEmptyObj(out ShapeROI);
                HOperatorSet.GenEmptyObj(out gray_img);
                HOperatorSet.GenEmptyObj(out bin_img);

                model_ref_px = model_ref_py = 0.0;
                row = column = angle = score = 0;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                MatchName = "Model" + (MatchNO + 1).ToString();

                int WinNo = Convert.ToInt16(WinName);

                parameter.detect_point_x.Clear();
                parameter.detect_point_y.Clear();
                parameter.detect_point_a.Clear();
                parameter.detect_point_s.Clear();

                model_id = 0;

                angle_start = 0 - AngleToRad(parameter.match_angle);
                angle_extent = 2 * AngleToRad(parameter.match_angle);
                match_level = get_match_level(parameter.level, true);

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + WinName + "\\";
                FileName = "ROISearch.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    //读取搜索区域
                    read_global_parameter(ref SearchROI, ref model_region, ref model_roi, WindowHandle, 0, camera, regedit_id, WinName, false, false);
                    read_model_information(ref model_id, parameter.MatchMode, 0, camera, regedit_id, WinName, MatchNO, false, false);
                    read_templete_ref_points(ref model_ref_px, ref model_ref_py, 0, camera, regedit_id, WinNo);

                    //判断图像通道
                    gray_img.Dispose();
                    HOperatorSet.CountChannels(SettingImage[parameter.color_img_memery], out channels); //获取图片是黑白的还是彩色的
                    if (channels == 3) HOperatorSet.Rgb1ToGray(SettingImage[parameter.color_img_memery], out gray_img);
                    else HOperatorSet.CopyObj(SettingImage[parameter.color_img_memery], out gray_img, 1, -1);

                    scale_img.Dispose();
                    if (parameter.CheckImageProcess == 1) HOperatorSet.ScaleImage(gray_img, out scale_img, parameter.Mult, parameter.Add);
                    else HOperatorSet.CopyObj(gray_img, out scale_img, 1, -1);

                    ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(scale_img, SearchROI, out ImageReduced);

                    if (local_template_parameter[camera].threshold_apply == 1)
                    {
                        match_threshold(scale_img, SearchROI, ref bin_img, WindowHandle, camera, false);
                        HOperatorSet.ReduceDomain(ImageReduced, SearchROI, out ImageReduced);
                    }

                    HOperatorSet.DispObj(scale_img, WindowHandle);

                    scale_img.Dispose();

                    switch (parameter.MatchMode)
                    {
                        case 0:  //Shape
                            {
                                ShapeROI.Dispose();
                                HOperatorSet.CopyObj(model_region, out ShapeROI, 1, -1);

                                if (parameter.MinScore >= 0.5) local_min_score = parameter.MinScore - 0.3;
                                else local_min_score = parameter.MinScore;

                                HOperatorSet.FindShapeModel(ImageReduced, model_id, angle_start, angle_extent, local_min_score, parameter.MatchNum, parameter.overlap, "least_squares", match_level, 0.9, out row, out column, out angle, out score);
                                if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearShapeModel(model_id);

                                ImageReduced.Dispose();

                                if (score.Length == 0) row = column = angle = score = 0;
                                break;
                            }
                        case 1:  //NCC
                            {
                                ShapeROI.Dispose();
                                HOperatorSet.CopyObj(model_roi, out ShapeROI, 1, -1);

                                if (parameter.MinScore >= 0.5) local_min_score = parameter.MinScore - 0.3;
                                else local_min_score = parameter.MinScore;

                                HOperatorSet.FindNccModel(ImageReduced, model_id, angle_start, angle_extent, local_min_score, parameter.MatchNum, parameter.overlap, "true", match_level, out row, out column, out angle, out score);
                                if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearNccModel(model_id);

                                ImageReduced.Dispose();
                                if (score.Length == 0) row = column = angle = score = 0;

                                break;

                            }
                    }

                    if (score >= parameter.MinScore)
                    {
                        //输出匹配信息
                        parameter.detect_match_count = match_count = score.Length;

                        HOperatorSet.DispCross(WindowHandle, row, column, 50, 0);

                        //多匹配，显示每一个合适的匹配对象
                        for (int i = 0; i < row.Length; i++)
                        {
                            parameter.detect_point_x.Add(column.TupleSelect(i).ToDArr()[0]);
                            parameter.detect_point_y.Add(row.TupleSelect(i).ToDArr()[0]);
                            parameter.detect_point_a.Add(angle.TupleSelect(i).ToDArr()[0]);
                            parameter.detect_point_s.Add(score.TupleSelect(i).ToDArr()[0]);

                            affine_shape_roi.Dispose();
                            HOperatorSet.VectorAngleToRigid(model_ref_py, model_ref_px, 0, row.TupleSelect(i), column.TupleSelect(i), angle.TupleSelect(i), out hom2d);
                            HOperatorSet.AffineTransRegion(ShapeROI, out affine_shape_roi, hom2d, "false");

                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.DispObj(affine_shape_roi, WindowHandle);

                        }

                        if (parameter.match_count_apply == 1)
                        {
                            if (row.Length != parameter.MatchNum)
                            {
                                ShapeFlag = false;
                                HOperatorSet.SetColor(WindowHandle, "red");
                            }
                        }
                    }
                    else
                    {
                        HOperatorSet.SetColor(WindowHandle, "red");
                        ShapeFlag = false;

                        parameter.detect_match_count = 0;
                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetLineWidth(WindowHandle, 1);
                    HOperatorSet.DispObj(SearchROI, WindowHandle);

                }

            }
            catch (HOperatorException exception)
            {
                parameter.detect_match_count = 0;
                ShapeFlag = false;
            }

            if (ShapeFlag) return true;
            else return false;
        }

        private void display_win_imformation(HObject ROI, HTuple WindowHandle, int camera, string win_data, bool win_flag)
        {
            try
            {
                if (win_data != "" && win_data != null)
                {
                    HTuple display_row1, display_column1, display_row2, display_column2;

                    HOperatorSet.SmallestRectangle1(ROI, out display_row1, out display_column1, out display_row2, out display_column2);

                    if (win_flag) HOperatorSet.SetColor(WindowHandle, "green");
                    else HOperatorSet.SetColor(WindowHandle, "red");

                    HOperatorSet.SetTposition(WindowHandle, display_row1 - 50, display_column1);
                    HOperatorSet.WriteString(WindowHandle, win_data);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool get_match_points(int camera, int coordinate, int m_select, ref double px, ref double py)
        {
            try
            {
                if (local_template_parameter[camera].auto_run_detect_data.match_count[coordinate] == 0)
                {
                    px = py = 0;

                    return false;
                }
                else
                {
                    px = local_template_parameter[camera].auto_run_detect_data.out_point_x[coordinate][m_select];
                    py = local_template_parameter[camera].auto_run_detect_data.out_point_y[coordinate][m_select];

                    return true;
                }
            }
            catch (Exception)
            {
                return false;

            }



        }

        public HTuple get_match_hom2d(int camera, int coordinate)
        {
            if (local_template_parameter[camera].auto_run_detect_data.match_count[coordinate] == 0) return null;
            if (local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D[coordinate] == null) return null;

            return local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D[coordinate];

        }

        public HTuple get_match_hom2d_nagation(int camera, int coordinate)
        {
            if (local_template_parameter[camera].auto_run_detect_data.match_count[coordinate] == 0) return null;
            if (local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D_Nagation[coordinate] == null) return null;

            return local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D_Nagation[coordinate];

        }


        public bool run_template_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id, int detect_mode)
        {
            bool ShapeFlag = true;
            List<string> Winlist = new List<string>();
  
            try
            {
                string CamName, RegeName, FilePath, FileName, disp_flag;
                int model_no, win_no, match_level, match_count;
                bool win_flag, b_excute, b_save_identification;
                HObject ShapeROI, SearchROI, model_roi, model_region, affine_search_roi, ImageReduced, affine_shape_roi, gray_img;
                HTuple row, column, angle, score, ModelID, hom2d, channels;
                double angle_start, angle_extent, local_min_score, ref_robot_x, ref_robot_y, actual_x, actual_y, deviation_x, deviation_y, ref_x, ref_y;
                double match_output_x, match_output_y, match_output_a, match_output_s;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();

                HOperatorSet.GenEmptyObj(out ShapeROI);
                HOperatorSet.GenEmptyObj(out affine_shape_roi);
                HOperatorSet.GenEmptyObj(out affine_search_roi);
                HOperatorSet.GenEmptyObj(out SearchROI);
                HOperatorSet.GenEmptyObj(out ImageReduced);
                HOperatorSet.GenEmptyObj(out model_roi);
                HOperatorSet.GenEmptyObj(out model_region);
                HOperatorSet.GenEmptyObj(out gray_img);

                ModelID = hom2d = null;
                row = column = angle = score = 0;
                ref_x = ref_y = match_output_x = match_output_y = match_output_a = match_output_s = 0;
                win_no = model_no = 0;
                ref_robot_x = ref_robot_y = actual_x = actual_y = deviation_x = deviation_y = 0;
                disp_flag = "OK";

                b_save_identification = auto_run.GetInstance.b_save_identification_apply;

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "blue");
                HOperatorSet.SetLineWidth(WindowHandle, 1);

                tool_results[camera] = true;
                b_excute = false;

                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[camera].scale_algorithm;
                double x_scale_data = CameraOperate.GetInstance.camera_attributes[camera].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[camera].y_scale_data;

                //加载窗口
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                gray_img.Dispose();
                HOperatorSet.Rgb1ToGray(run_image[0], out gray_img);

                //循环执行所有窗口
                for (int i = 0; i < Winlist.Count; i++)
                {
                    win_flag = true;
                    win_no = Convert.ToInt16(Winlist[i]);

                    //if (local_template_parameter[camera].auto_run_detect_data.out_point_x[win_no] == null) local_template_parameter[camera].auto_run_detect_data.out_point_x[win_no] = new List<double>();
                    //if (local_template_parameter[camera].auto_run_detect_data.out_point_y[win_no] == null) local_template_parameter[camera].auto_run_detect_data.out_point_y[win_no] = new List<double>();
                    //if (local_template_parameter[camera].auto_run_detect_data.out_point_a[win_no] == null) local_template_parameter[camera].auto_run_detect_data.out_point_a[win_no] = new List<double>();
                    //local_template_parameter[camera].auto_run_detect_data.out_point_x[win_no].Clear();
                    //local_template_parameter[camera].auto_run_detect_data.out_point_y[win_no].Clear();
                    //local_template_parameter[camera].auto_run_detect_data.out_point_a[win_no].Clear();

                    //首先判断全局搜索区域是否存在
                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\" + Winlist[i] + "\\";
                    FileName = "ROISearch.reg";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        //读取参数，开始需要判定是否执行窗口
                        read_match_parameter(0, camera, regedit_id, Winlist[i], false);   //读取跟踪定位参数信息
                        read_templete_ref_points(ref ref_x, ref ref_y, 0, camera, regedit_id, win_no);  //读取跟踪定位基准坐标点

                        if (local_template_parameter[camera].identification_apply != 1)  //如果这个是混料识别，则不用执行
                        {
                            b_excute = false;

                            switch (detect_mode)
                            {
                                case 0:   //正常模式，没有任何条件，按照窗口顺序依次执行
                                    {
                                        b_excute = true;
                                        break;
                                    }
                                case 1:   //多模板匹配方式，窗口0必须执行，后续的窗口如果跟踪坐标为无，则需要执行
                                    {
                                        if (win_no == 0 || local_template_parameter[camera].coordinate == 0) b_excute = true;
                                        break;
                                    }
                                case 2:   //多模板匹配方式，窗口0不执行，后续的窗口如果跟踪坐标为无，则不需要需要
                                    {
                                        if (win_no != 0 && local_template_parameter[camera].coordinate != 0) b_excute = true;
                                        break;
                                    }
                                default: break;

                            }
                        }

                        if (b_excute)
                        {
                            //读取搜索区域,模板参数
                            read_global_parameter(ref SearchROI, ref model_region, ref model_roi, WindowHandle, 0, camera, regedit_id, Winlist[i], false, false);

                            affine_search_roi.Dispose();
                            if (local_template_parameter[camera].coordinate != 0)
                            {
                                //则需要执行跟踪ROI
                                hom2d = get_match_hom2d(camera, local_template_parameter[camera].coordinate - 1);
                                if (hom2d != null) HOperatorSet.AffineTransRegion(SearchROI, out affine_search_roi, hom2d, "false");
                                else HOperatorSet.CopyObj(SearchROI, out affine_search_roi, 1, -1);
                            }
                            else HOperatorSet.CopyObj(SearchROI, out affine_search_roi, 1, -1);

                            //存在，则继续执行下一过程
                            angle_start = 0 - AngleToRad(local_template_parameter[camera].match_angle);
                            angle_extent = 2 * AngleToRad(local_template_parameter[camera].match_angle);
                            match_level = get_match_level(local_template_parameter[camera].level, true);

                            ImageReduced.Dispose();
                            HOperatorSet.ReduceDomain(gray_img, affine_search_roi, out ImageReduced);

                            //for (int j = 0; j < Modellist.Count; j++)  //循环执行所有模板窗口
                            //{
                            model_no = 0;
                           
                            //读取模板参数
                            if (read_model_information(ref ModelID, local_template_parameter[camera].MatchMode, 0, camera, regedit_id, Winlist[i], model_no, false, false))
                            {
                                //开始匹配
                                if (local_template_parameter[camera].MatchMode == 0)
                                {
                                    ShapeROI.Dispose();
                                    HOperatorSet.CopyObj(model_region, out ShapeROI, 1, -1);

                                    if (local_template_parameter[camera].MinScore >= 0.5) local_min_score = local_template_parameter[camera].MinScore - 0.3;
                                    else local_min_score = local_template_parameter[camera].MinScore;

                                    HOperatorSet.FindShapeModel(ImageReduced, ModelID, angle_start, angle_extent, local_min_score, local_template_parameter[camera].MatchNum, local_template_parameter[camera].overlap, "least_squares", match_level, 0.9, out row, out column, out angle, out score);
                                    if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearShapeModel(ModelID);

                                    if (score.Length == 0) row = column = angle = score = 0;

                                }
                                else
                                {
                                    ShapeROI.Dispose();
                                    HOperatorSet.CopyObj(model_roi, out ShapeROI, 1, -1);

                                    if (local_template_parameter[camera].MinScore >= 0.5) local_min_score = local_template_parameter[camera].MinScore - 0.3;
                                    else local_min_score = local_template_parameter[camera].MinScore;

                                    HOperatorSet.FindNccModel(ImageReduced, ModelID, angle_start, angle_extent, local_min_score, local_template_parameter[camera].MatchNum, local_template_parameter[camera].overlap, "true", match_level, out row, out column, out angle, out score);
                                    if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearNccModel(ModelID);

                                    if (score.Length == 0) row = column = angle = score = 0;

                                }

                                //找到模板了，则退出当前匹配过程
                                //if (score >= local_template_parameter[camera].MinScore) break;
                            }



                            //}//for

                            //释放内存
                            ImageReduced.Dispose();
                          

                            //显示所有匹配到的坐标
                            if (score >= local_template_parameter[camera].MinScore)
                            {
                                //get count
                                local_template_parameter[camera].auto_run_detect_data.match_count[win_no] = match_count = row.Length;

                                //显示当前匹配坐标
                                HOperatorSet.SetColor(WindowHandle, "blue");
                                HOperatorSet.DispCross(WindowHandle, row, column, 50, 0);

                                for (int m = 0; m < row.Length; m++)
                                {
                                    //加载匹配数据
                                    //local_template_parameter[camera].auto_run_detect_data.out_point_x[win_no].Add(column.TupleSelect(m).ToDArr()[0]);
                                   // local_template_parameter[camera].auto_run_detect_data.out_point_y[win_no].Add(row.TupleSelect(m).ToDArr()[0]);
                                   // local_template_parameter[camera].auto_run_detect_data.out_point_a[win_no].Add(angle.TupleSelect(m).ToDArr()[0]);

                                    //显示匹配到的所有结果区域
                                    /*HOperatorSet.VectorAngleToRigid(ref_y, ref_x, 0, row.TupleSelect(m), column.TupleSelect(m), angle.TupleSelect(m), out hom2d);
                                    HOperatorSet.AffineTransRegion(ShapeROI, out affine_shape_roi, hom2d, "false");
                                    HOperatorSet.SetColor(WindowHandle, "blue");
                                    HOperatorSet.SetDraw(WindowHandle, "margin");
                                    HOperatorSet.DispObj(affine_shape_roi, WindowHandle);
                                    if (b_save_identification)
                                    {
                                        HOperatorSet.SetColor(dump_windowhandle, "blue");
                                        HOperatorSet.SetDraw(dump_windowhandle, "margin");
                                        HOperatorSet.DispObj(affine_shape_roi, dump_windowhandle);
                                    }*/

                                }

                                //生成变换矩阵
                                HOperatorSet.VectorAngleToRigid(ref_y, ref_x, 0, row.TupleSelect(0), column.TupleSelect(0), angle.TupleSelect(0), out local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D[win_no]);
                                HOperatorSet.VectorAngleToRigid(row.TupleSelect(0), column.TupleSelect(0), angle.TupleSelect(0), ref_y, ref_x, 0, out local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D_Nagation[win_no]);

                            }
                            else
                            {
                                disp_flag = "NG";
                                ShapeFlag = win_flag = false;
                                row = column = angle = score = 0;

                                //run data
                                local_template_parameter[camera].auto_run_detect_data.match_count[win_no] = match_count = 0;
                                local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D[win_no] = local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D_Nagation[win_no] = null;

                                HOperatorSet.SetColor(WindowHandle, "red");
                                //if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");
                            }

                            //获取第一个匹配坐标信息
                            //match_output_x = column.TupleSelect(0).ToDArr()[0];
                            //match_output_y = row.TupleSelect(0).ToDArr()[0];
                            //match_output_a = Data_Operate.GetInstance.RadToAngle(angle.TupleSelect(0).ToDArr()[0]);
                            //match_output_s = score.TupleSelect(0).ToDArr()[0];

                            //显示搜索区域
                            HOperatorSet.SetDraw(WindowHandle, "margin");
                            HOperatorSet.SetLineWidth(WindowHandle, 1);
                            HOperatorSet.DispObj(affine_search_roi, WindowHandle);

                            /*if (b_save_identification)
                            {
                                HOperatorSet.SetDraw(dump_windowhandle, "margin");
                                HOperatorSet.DispObj(affine_search_roi, dump_windowhandle);
                            }

                            if (load_data)
                            {
                                ListViewItem DATA = new ListViewItem();

                                DATA.Text = "模板匹配";
                                DATA.SubItems.Add("相机" + (camera + 1).ToString());
                                DATA.SubItems.Add("窗口" + Winlist[i]);
                                DATA.SubItems.Add("X=" + match_output_x.ToString("0.000") + ",Y=" + match_output_y.ToString("0.000") + ",角度=" + match_output_a.ToString("0.000") + ",相似度=" + match_output_s.ToString("0.000") + ",数量=" + match_count.ToString());
                                DATA.SubItems.Add(disp_flag);
                                ListViewHandle.Items.Add(DATA);
                                if (!win_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                            }*/

                        }

                        affine_shape_roi.Dispose();
                        affine_search_roi.Dispose();
                        ImageReduced.Dispose();
                    }
                }


                // ========== 循环末尾统一释放 ==========
                gray_img.Dispose();
                ShapeROI.Dispose();
                affine_shape_roi.Dispose();
                affine_search_roi.Dispose();
                SearchROI.Dispose();
                ImageReduced.Dispose();
                model_roi.Dispose();
                model_region.Dispose();
                gray_img.Dispose();
   
                if (hom2d != null) { hom2d = null; }
                if (ModelID != null) { ModelID = null; }
                // HTuple 也要清
                row.Dispose(); column.Dispose(); angle.Dispose(); score.Dispose();


            }//try
            catch (HOperatorException exception)
            {
                ShapeFlag = false;

                /*if (load_data)
                {
                    ListViewItem DATA = new ListViewItem();
                    DATA.Text = "模板匹配";
                    DATA.SubItems.Add("相机" + (camera + 1).ToString());
                    DATA.SubItems.Add("窗口");
                    DATA.SubItems.Add("匹配算法异常,请检查参数");
                    DATA.SubItems.Add("NG");
                    ListViewHandle.Items.Add(DATA);
                    ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                
                }*/
            }

            if (ShapeFlag) return true;
            else
            {
                tool_results[camera] = false;
                return false;
            }
        }

        //执行所有程序的产品特征识别，输出匹配之后的程序序号
        public int run_template_product_mix(HObject[] run_image, HTuple WindowHandle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            int out_pro_no;
            bool ShapeFlag = true;

            List<string> Winlist = new List<string>();
            List<string> Modellist = new List<string>();
            List<string> program_list = new List<string>();

            out_pro_no = GlobalVariables.global_input_varible.program_no;  //如果识别窗口不存在，则直接切换到原来程序

            try
            {
                TemplateMatchParameter parameter = new TemplateMatchParameter();

                string Program_Name, CamName, RegeName, FilePath, FileName, disp_flag;
                int Program_NO, model_no, win_no, match_level, local_prono;
                bool win_flag, b_excute, need_judge, success_match;
                HObject ShapeROI, SearchROI, model_roi, model_region, affine_search_roi, ImageReduced, scale_img, affine_shape_roi;
                HTuple row, column, angle, score, ModelID, ref_x, ref_y, hom2d;
                double angle_start, angle_extent, local_min_score;
                int match_count;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();

                HOperatorSet.GenEmptyObj(out ShapeROI);
                HOperatorSet.GenEmptyObj(out affine_shape_roi);
                HOperatorSet.GenEmptyObj(out affine_search_roi);
                HOperatorSet.GenEmptyObj(out scale_img);
                HOperatorSet.GenEmptyObj(out SearchROI);
                HOperatorSet.GenEmptyObj(out ImageReduced);
                HOperatorSet.GenEmptyObj(out model_roi);
                HOperatorSet.GenEmptyObj(out model_region);

                ModelID = null;
                row = column = angle = score = 0;
                ref_x = ref_y = 0;
                win_no = model_no = local_prono = 0;

                disp_flag = "OK";

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "blue");
                HOperatorSet.SetLineWidth(WindowHandle, 1);

                //加载所有程序
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\";
                FileOP.GetWindowName(FilePath, ref program_list); //Get All Window

                for (int i = 0; i <= program_list.Count; i++)
                {

                    b_excute = true;

                    if (i == 0)  //第一次使用当前程序
                    {
                        Program_Name = GlobalVariables.global_input_varible.program_name;
                        local_prono = Program_NO = GlobalVariables.global_input_varible.program_no;
                    }
                    else
                    {
                        Program_Name = program_list[i - 1];
                        Program_NO = Convert.ToInt32(Program_Name.Substring(2, Program_Name.Length - 2));

                        if (Program_NO == local_prono) b_excute = false;
                    }

                    if (b_excute)
                    {
                        //每次需要重新显示图像
                        HOperatorSet.DispObj(run_image[0], WindowHandle);

                        //加载过滤器处理
                        //restart_load_img_memery(ref run_image, Program_NO, camera, regedit_id, true);

                        need_judge = false;
                        success_match = true;

                        //加载窗口
                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + Program_Name + "\\" + CamName + "\\" + RegeName + "\\template\\";
                        FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                        //循环执行所有窗口
                        for (int j = 0; j < Winlist.Count; j++)
                        {
                            win_flag = true;
                            win_no = Convert.ToInt16(Winlist[j]);

                            //首先判断全局搜索区域是否存在
                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + Program_Name + "\\" + CamName + "\\" + RegeName + "\\template\\" + Winlist[j] + "\\global\\";
                            FileName = "ROISearch.reg";
                            if (FileOP.FileExist(FilePath, FileName))
                            {
                                need_judge = true;

                                //读取搜索区域+全局参数
                                read_match_parameter(Program_NO, camera, regedit_id, Winlist[j], true);
                                read_global_parameter(ref SearchROI, ref model_region, ref model_roi, WindowHandle, Program_NO, camera, regedit_id, Winlist[j], false, true);

                                if (parameter.identification_apply == 1)  //是产品识别窗口
                                {
                                    affine_search_roi.Dispose();
                                    if (parameter.coordinate != 0)
                                    {
                                        //则需要执行跟踪ROI
                                        hom2d = get_match_hom2d(camera, parameter.coordinate - 1);
                                        if (hom2d != null) HOperatorSet.AffineTransRegion(SearchROI, out affine_search_roi, hom2d, "false");
                                        else HOperatorSet.CopyObj(SearchROI, out affine_search_roi, 1, -1);
                                    }
                                    else HOperatorSet.CopyObj(SearchROI, out affine_search_roi, 1, -1);

                                    //存在，则继续执行下一过程
                                    angle_start = 0 - AngleToRad(parameter.match_angle);
                                    angle_extent = 2 * AngleToRad(parameter.match_angle);
                                    match_level = get_match_level(parameter.level, true);

                                    scale_img.Dispose();
                                    if (parameter.CheckImageProcess == 1) HOperatorSet.ScaleImage(run_image[parameter.color_img_memery], out scale_img, parameter.Mult, parameter.Add);
                                    else HOperatorSet.CopyObj(run_image[parameter.color_img_memery], out scale_img, 1, -1);

                                    ImageReduced.Dispose();
                                    HOperatorSet.ReduceDomain(scale_img, affine_search_roi, out ImageReduced);
                                    scale_img.Dispose();

                                    //加载所有模板窗口
                                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + Program_Name + "\\" + CamName + "\\" + RegeName + "\\template\\" + Winlist[j] + "\\";
                                    FileOP.GetWindowName_Keyword(FilePath, ref Modellist, "Model"); //Get All Window

                                    for (int k = 0; k < Modellist.Count; k++)  //循环执行所有模板窗口
                                    {
                                        model_no = Convert.ToInt16(Modellist[k].Substring(5, Modellist[k].Length - 5)) - 1;

                                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + Program_Name + "\\" + CamName + "\\" + RegeName + "\\template\\" + Winlist[j] + "\\" + Modellist[k] + "\\";

                                        //读取模板参数
                                        read_model_information(ref ModelID, parameter.MatchMode, Program_NO, camera, regedit_id, Winlist[j], model_no, true, false);

                                        //开始匹配
                                        if (parameter.MatchMode == 0)
                                        {
                                            if (k == 0)
                                            {
                                                ShapeROI.Dispose();
                                                HOperatorSet.CopyObj(model_region, out ShapeROI, 1, -1);
                                            }


                                            if (parameter.MinScore >= 0.5) local_min_score = parameter.MinScore - 0.3;
                                            else local_min_score = parameter.MinScore;

                                            HOperatorSet.FindShapeModel(ImageReduced, ModelID, angle_start, angle_extent, local_min_score, parameter.MatchNum, 0.5, "least_squares", match_level, 0.9, out row, out column, out angle, out score);
                                            if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearShapeModel(ModelID);

                                            if (score.Length == 0) row = column = angle = score = 0;

                                        }
                                        else
                                        {
                                            if (k == 0)
                                            {
                                                ShapeROI.Dispose();
                                                HOperatorSet.CopyObj(model_roi, out ShapeROI, 1, -1);
                                            }

                                            if (parameter.MinScore >= 0.5) local_min_score = parameter.MinScore - 0.3;
                                            else local_min_score = parameter.MinScore;

                                            HOperatorSet.FindNccModel(ImageReduced, ModelID, angle_start, angle_extent, local_min_score, parameter.MatchNum, 0, "true", match_level, out row, out column, out angle, out score);
                                            if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearNccModel(ModelID);

                                            if (score.Length == 0) row = column = angle = score = 0;

                                        }

                                        //匹配成功，则结束匹配过程
                                        if (score >= parameter.MinScore) break;
                                    }


                                    ImageReduced.Dispose();

                                    //匹配成功
                                    if (score >= parameter.MinScore)
                                    {
                                        HOperatorSet.DispCross(WindowHandle, row, column, 50, 0);

                                        match_count = row.Length;

                                        //多匹配，显示每一个合适的匹配对象
                                        for (int m = 0; m < match_count; m++)
                                        {
                                            //加载匹配数据
                                            parameter.auto_run_detect_data.out_point_x[win_no].Add(column.TupleSelect(m).ToDArr()[0]);
                                            parameter.auto_run_detect_data.out_point_y[win_no].Add(row.TupleSelect(m).ToDArr()[0]);
                                            parameter.auto_run_detect_data.out_point_a[win_no].Add(angle.TupleSelect(m).ToDArr()[0]);

                                            //
                                            HOperatorSet.VectorAngleToRigid(ref_y, ref_x, 0, row.TupleSelect(m), column.TupleSelect(m), angle.TupleSelect(m), out parameter.auto_run_detect_data.ShapeMatchHommat2D[m]);
                                            HOperatorSet.VectorAngleToRigid(row.TupleSelect(m), column.TupleSelect(m), angle.TupleSelect(m), ref_y, ref_x, 0, out parameter.auto_run_detect_data.ShapeMatchHommat2D_Nagation[m]);

                                            //显示匹配到的所有结果区域
                                            HOperatorSet.AffineTransRegion(ShapeROI, out affine_shape_roi, parameter.auto_run_detect_data.ShapeMatchHommat2D[m], "false");
                                            HOperatorSet.SetColor(WindowHandle, "blue");
                                            HOperatorSet.SetDraw(WindowHandle, "margin");
                                            HOperatorSet.DispObj(affine_shape_roi, WindowHandle);

                                        }

                                        if (match_count != parameter.MatchNum)  //匹配数量不对
                                        {
                                            HOperatorSet.SetColor(WindowHandle, "red");
                                            ShapeFlag = win_flag = success_match = false;
                                            disp_flag = "NG";
                                        }
                                    }
                                    else  //匹配失败
                                    {

                                        ShapeFlag = win_flag = success_match = false;
                                        disp_flag = "NG";

                                        row = column = angle = score = 0;
                                        match_count = 0;

                                    }

                                    if (load_data)
                                    {
                                        ListViewItem DATA = new ListViewItem();

                                        DATA.Text = "产品识别";
                                        DATA.SubItems.Add("Cam" + (camera + 1).ToString());
                                        DATA.SubItems.Add("窗口" + Winlist[j]);

                                        if (win_flag) DATA.SubItems.Add(Program_Name + " 识别成功!" + " 匹配度:" + score.ToDArr()[0].ToString("0.000"));
                                        else DATA.SubItems.Add(Program_Name + " 识别失败" + " 匹配度:" + score.ToDArr()[0].ToString("0.000"));

                                        DATA.SubItems.Add(disp_flag);
                                        ListViewHandle.Items.Add(DATA);

                                        if (!win_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Blue;

                                    }
                                }
                            }
                        }

                        //如果窗口都OK，则输出程序号
                        if (success_match && need_judge)
                        {
                            //输出程序号
                            out_pro_no = Convert.ToInt32(Program_Name.Substring(2, Program_Name.Length - 2));

                            //GlobalVariables.auto_swaitch_pro_success = true;
                            return out_pro_no;
                        }
                    }


                }


            }//try
            catch (HOperatorException exception)
            {
                ShapeFlag = false;
            }

            return out_pro_no;
        }

    }

    public class TemplateMatchParameter
    {
        public HObject search_roi = new HObject();
        public HObject model_region = new HObject();
        public HObject model_roi = new HObject();

        public double model_ref_px { get; set; } = 0;
        public double model_ref_py { get; set; } = 0;

        //图像处理参数
        public int CheckImageProcess { get; set; } = 0;     //是否图像处理
        public double Mult { get; set; } = 1;               //增益
        public double Add { get; set; } = 0;                //对比度

        public int threshold_apply { get; set; } = 0;
        public int threshold_lower { get; set; } = 0;
        public int threshold_upper { get; set; } = 128;

        //训练/匹配参数
        public int MatchMode { get; set; } = 0;            //匹配模式定义   0：轮廓  1：NCC  2：
        public int coordinate { get; set; } = 0;           //跟踪坐标系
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

        public int center_points_out_apply { get; set; } = 0;    //角度数量报警
        public int center_points_deviation_out_apply { get; set; } = 0;     //角度数量报警
        public int angle_out_apply { get; set; } = 0;
        public int data_out_memery { get; set; } = 0;     //输出到内存

        //数据参数
        public int detect_match_count;   //匹配输出->count
        public List<double> detect_point_x { get; set; } = new List<double>();         //匹配输出->x
        public List<double> detect_point_y { get; set; } = new List<double>();         //匹配输出->y
        public List<double> detect_point_a { get; set; } = new List<double>();         //匹配输出->angle
        public List<double> detect_point_s { get; set; } = new List<double>();         //匹配输出->score

        //显示匹配坐标信息
        public string match_info_px { get; set; } = "";     //匹配坐标->x
        public string match_info_py { get; set; } = "";     //匹配坐标->y
        public string match_info_pa { get; set; } = "";     //匹配坐标->angle
        public string match_info_Ps { get; set; } = "";     //匹配坐标->score

        public TemplateMatch_Run_Data auto_run_detect_data;

    };

    public class TemplateMatchModelParameter
    {
        public HTuple shape_model_id;
        public HTuple ncc_model_id;
        public HObject model_img;
        public HObject model_roi;
    }

    public class TemplateMatch_multiple_data
    {
        public double multiple_x;
        public double multiple_y;
        public double multiple_a;
    }

    public class TemplateMatch_Run_Data
    {
        public int[] match_count;

        public List<double>[] out_point_x;
        public List<double>[] out_point_y;
        public List<double>[] out_point_a;
        public HTuple[] ShapeMatchHommat2D;
        public HTuple[] ShapeMatchHommat2D_Nagation;

        public List<TemplateMatch_multiple_data> out_multiple_data;
    }
}
