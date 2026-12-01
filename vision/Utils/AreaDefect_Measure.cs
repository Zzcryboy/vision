using ChoiceTech.Halcon.Control;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using vision.Service;

namespace vision
{
    class AreaDefect_Measure
    {
        private static AreaDefect_Measure _instance = null;
        public static AreaDefect_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AreaDefect_Measure();
                }
                return _instance;
            }
        }
        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];
        public bool b_init { get; set; } = false;
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        FileOperate FileOP = new FileOperate();

        public AreaDefectMeasureParameter[] local_area_defect_parameter = new AreaDefectMeasureParameter[Memery_Operate.define_camera_no];

        public void _init(int program)
        {
            b_init = true;

            try
            {

                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_area_defect_parameter[i] = new AreaDefectMeasureParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.area_defect_parameter[i, j, k] = new Memery_Operate.AreaDefectMeasureParameter();
                        }
                    }

                }

                List<string> cam_list = new List<string>();
                List<string> regedit_list = new List<string>();
                List<string> win_list = new List<string>();
                int cam_no, regedit_no, win_no;
                HObject _object;
                HTuple var_id;

                string ProgramName, CameraName, RegeditName;
                string FilePath;

                var_id = null;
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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\area_defect_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\area_defect_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                read_model_id(ref var_id, program, cam_no, regedit_no, win_no);
                                ReadPara(program, cam_no, regedit_no, win_no);

                            }
                      
                        }
                    }
                }
            }
            catch (Exception)
            {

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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinName + "\\";
                if (FileOP.FolderExist(FilePath)) FileOP.DeleteFolder(FilePath);

                //将当前这一项删除
                ComboBoxHandle.Items.Remove(WinName);

                if (ComboBoxHandle.Items.Count >= 1) ComboBoxHandle.SelectedIndex = 0;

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\";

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

        //图像处理，预览图像窗口
        public void preview_scale_img(HObject origin, HTuple WindowHandle, AreaDefectMeasureParameter parameter, HWindow_Final viewController)
        {
            try
            {
                HObject scale_img;
                HOperatorSet.GenEmptyObj(out scale_img);

                if (parameter.CheckImageProcess == 1)
                {
                    scale_img.Dispose();
                    HOperatorSet.ScaleImage(origin, out scale_img, parameter.Mult, parameter.Add);

                    HOperatorSet.SetWindowParam(WindowHandle, "flush", "true");
                    HOperatorSet.DispObj(scale_img, WindowHandle);
                    viewController.var_add_image(scale_img);

                    scale_img.Dispose();
                }
                else
                {
                    HOperatorSet.DispObj(origin, WindowHandle);
                    viewController.var_add_image(origin);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        public void SaveROI(HObject ROI, int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);

                HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].ROI, 1, -1);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        public void ReadROI(ref HObject ROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, bool OpenDisplay)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinNO.ToString() + "\\";
                string FileName = "ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out ROI);
                    ROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out ROI, FilePath + FileName);

                        if (b_init)
                        {
                            if (Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].ROI);
                            Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].ROI, out ROI, 1, -1);
                    }

                    if (OpenDisplay)
                    {
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetLineWidth(WindowHandle, 1);
                        HOperatorSet.DispObj(ROI, WindowHandle);
                    }
                }

            }
            catch (HOperatorException exception)
            {

            }
        }

        public void write_roi_xlm(int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinName + "\\";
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
        public void SavePara(int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinNO.ToString() + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement threshold_sobel = new XElement("threshold_sobel", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_sobel);
                XElement area_threshold = new XElement("area_threshold", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_threshold);
                XElement threshold_light_lower = new XElement("threshold_light_lower", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_light_lower);
                XElement threshold_light_upper = new XElement("threshold_light_upper", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_light_upper);
                XElement dilation_area = new XElement("dilation_area", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area);
                XElement dilation_area_width = new XElement("dilation_area_width", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area_width);
                XElement dilation_area_height = new XElement("dilation_area_height", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area_height);
                XElement open_area_apply = new XElement("open_area_apply", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_apply);
                XElement open_area_width = new XElement("open_area_width", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_width);
                XElement open_area_height = new XElement("open_area_height", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_height);
                XElement close_area_apply = new XElement("close_area_apply", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_apply);
                XElement close_area_width = new XElement("close_area_width", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_width);
                XElement close_area_height = new XElement("close_area_height", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_height);
                XElement select_area_apply = new XElement("select_area_apply", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_apply);
                XElement select_area_min = new XElement("select_area_min", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_min);
                XElement select_area_max = new XElement("select_area_max", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_max);
                XElement area_judge_apply = new XElement("area_judge_apply", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_judge_apply);
                XElement mark_center = new XElement("mark_center", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].mark_center);
                XElement area_detect_lower = new XElement("area_detect_lower", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_detect_lower);
                XElement area_detect_upper = new XElement("area_detect_upper", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_detect_upper);

                XElement root_out = new XElement("out_put");
                XElement out_area = new XElement("out_area", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_area);
                XElement out_point_x = new XElement("out_area", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_point_x);
                XElement out_point_y = new XElement("out_area", Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_point_y);

                root_out.Add(out_area);
                root_out.Add(out_point_x);
                root_out.Add(out_point_y);

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(threshold_sobel);
                root_xel.Add(area_threshold);
                root_xel.Add(threshold_light_lower);
                root_xel.Add(threshold_light_upper);
                root_xel.Add(dilation_area);
                root_xel.Add(dilation_area_width);
                root_xel.Add(dilation_area_height);
                root_xel.Add(open_area_apply);
                root_xel.Add(open_area_width);
                root_xel.Add(open_area_height);
                root_xel.Add(close_area_apply);
                root_xel.Add(close_area_width);
                root_xel.Add(close_area_height);
                root_xel.Add(select_area_apply);
                root_xel.Add(select_area_min);
                root_xel.Add(select_area_max);
                root_xel.Add(area_judge_apply);
                root_xel.Add(mark_center);
                root_xel.Add(area_detect_lower);
                root_xel.Add(area_detect_upper);

                root_xel.Add(root_out);
                XDoc.Add(root_xel);

                string FileName = "AreaPara.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {

            }
        }

        public void read_model_id(ref HTuple model_id, int program, int camera, int regedit_id, int WinNO)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinNO.ToString() + "\\";
                string FileName = "AreaTrans.var";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadVariationModel(FilePath + FileName, out model_id);

                        if (b_init) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].VarID = model_id;
                    }
                    else
                    {
                        model_id = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].VarID;
                    }

                }
                else
                {
                    model_id = null;
                }
            }
            catch (HOperatorException exception)
            {

            }
        }

        public void ReadPara(int program, int camera, int regedit_id, int WinNO)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {
                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();

                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "AreaPara.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("threshold_sobel") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_sobel = Convert.ToDouble(root_xele.Element("threshold_sobel").Value);
                        if (root_xele.Element("area_threshold") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_threshold = Convert.ToDouble(root_xele.Element("area_threshold").Value);
                        if (root_xele.Element("threshold_light_lower") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_light_lower = Convert.ToDouble(root_xele.Element("threshold_light_lower").Value);
                        if (root_xele.Element("threshold_light_upper") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_light_upper = Convert.ToInt16(root_xele.Element("threshold_light_upper").Value);
                        if (root_xele.Element("dilation_area") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area = Convert.ToInt16(root_xele.Element("dilation_area").Value);
                        if (root_xele.Element("dilation_area_width") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area_width = Convert.ToDouble(root_xele.Element("dilation_area_width").Value);
                        if (root_xele.Element("dilation_area_height") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area_height = Convert.ToDouble(root_xele.Element("dilation_area_height").Value);
                        if (root_xele.Element("open_area_apply") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_apply = Convert.ToInt16(root_xele.Element("open_area_apply").Value);
                        if (root_xele.Element("open_area_width") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_width = Convert.ToDouble(root_xele.Element("open_area_width").Value);
                        if (root_xele.Element("open_area_height") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_height = Convert.ToDouble(root_xele.Element("open_area_height").Value);
                        if (root_xele.Element("close_area_apply") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_apply = Convert.ToInt16(root_xele.Element("close_area_apply").Value);
                        if (root_xele.Element("close_area_width") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_width = Convert.ToDouble(root_xele.Element("close_area_width").Value);
                        if (root_xele.Element("close_area_height") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_height = Convert.ToDouble(root_xele.Element("close_area_height").Value);
                        if (root_xele.Element("select_area_apply") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_apply = Convert.ToInt16(root_xele.Element("select_area_apply").Value);
                        if (root_xele.Element("select_area_min") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_min = Convert.ToDouble(root_xele.Element("select_area_min").Value);
                        if (root_xele.Element("select_area_max") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_max = Convert.ToDouble(root_xele.Element("select_area_max").Value);
                        if (root_xele.Element("area_judge_apply") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_judge_apply = Convert.ToInt16(root_xele.Element("area_judge_apply").Value);
                        if (root_xele.Element("mark_center") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].mark_center = Convert.ToInt16(root_xele.Element("mark_center").Value);
                        if (root_xele.Element("area_detect_lower") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_detect_lower = Convert.ToDouble(root_xele.Element("area_detect_lower").Value);
                        if (root_xele.Element("area_detect_upper") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_detect_upper = Convert.ToDouble(root_xele.Element("area_detect_upper").Value);

                        if (root_xele.Element("out_put").Element("out_area") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_area = Convert.ToDouble(root_xele.Element("out_put").Element("out_area").Value);
                        if (root_xele.Element("out_put").Element("out_point_x") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_point_x = Convert.ToDouble(root_xele.Element("out_put").Element("out_point_x").Value);
                        if (root_xele.Element("out_put").Element("out_point_y") != null) Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_point_y = Convert.ToDouble(root_xele.Element("out_put").Element("out_point_y").Value);
                    }
                }

                local_area_defect_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_area_defect_parameter[camera].Mult = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].Mult;
                local_area_defect_parameter[camera].Add = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].Add;
                local_area_defect_parameter[camera].coordinate = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].coordinate;
                local_area_defect_parameter[camera].io_select = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].io_select;
                local_area_defect_parameter[camera].win_describe = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].win_describe;
                local_area_defect_parameter[camera].color_img_memery = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_area_defect_parameter[camera].threshold_sobel = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_sobel;
                local_area_defect_parameter[camera].area_threshold = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_threshold;
                local_area_defect_parameter[camera].threshold_light_lower = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_light_lower;
                local_area_defect_parameter[camera].threshold_light_upper = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].threshold_light_upper;
                local_area_defect_parameter[camera].dilation_area = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area;
                local_area_defect_parameter[camera].dilation_area_width = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area_width;
                local_area_defect_parameter[camera].dilation_area_height = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].dilation_area_height;
                local_area_defect_parameter[camera].open_area_apply = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_apply;
                local_area_defect_parameter[camera].open_area_width = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_width;
                local_area_defect_parameter[camera].open_area_height = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].open_area_height;
                local_area_defect_parameter[camera].close_area_apply = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_apply;
                local_area_defect_parameter[camera].close_area_width = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_width;
                local_area_defect_parameter[camera].close_area_height = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].close_area_height;
                local_area_defect_parameter[camera].select_area_apply = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_apply;
                local_area_defect_parameter[camera].select_area_min = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_min;
                local_area_defect_parameter[camera].select_area_max = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].select_area_max;
                local_area_defect_parameter[camera].area_judge_apply = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_judge_apply;
                local_area_defect_parameter[camera].mark_center = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].mark_center;
                local_area_defect_parameter[camera].area_detect_lower = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_detect_lower;
                local_area_defect_parameter[camera].area_detect_upper = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].area_detect_upper;

                local_area_defect_parameter[camera].out_area = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_area;
                local_area_defect_parameter[camera].out_point_x = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_point_x;
                local_area_defect_parameter[camera].out_point_y = Memery_Operate.GetInstance.area_defect_parameter[camera, regedit_id, WinNO].out_point_y;
            }
            catch (HOperatorException exception)
            {
                MessageBox.Show(exception.Message, "HALCON Error #" + exception.GetErrorNumber());
            }
        }

        public bool AreaDeetctTrans(HObject OriginImage, ref AreaDefectMeasureParameter AreaPara, int camera, int regedit_id, int WinNO)
        {
            bool Areaflag = true;

            try
            {
                HObject ROI, ReduceImage, scale_img, VarImage;
                HTuple varid;
                HTuple width, height;

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out VarImage);
                HOperatorSet.GenEmptyObj(out scale_img);

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                string FileName = "ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {

                    ReadROI(ref ROI, null, 0, camera, regedit_id, WinNO, false);

                    scale_img.Dispose();
                    if (AreaPara.CheckImageProcess == 1) HOperatorSet.ScaleImage(OriginImage, out scale_img, AreaPara.Mult, AreaPara.Add);
                    else HOperatorSet.CopyObj(OriginImage, out scale_img, 1, -1);

                    ReduceImage.Dispose();
                    HOperatorSet.ReduceDomain(scale_img, ROI, out ReduceImage);
                    scale_img.Dispose();
                    HOperatorSet.GetImageSize(ReduceImage, out width, out height);

                    //创建ID句柄
                    HOperatorSet.CreateVariationModel(width, height, "byte", "direct", out varid);

                    VarImage.Dispose();
                    HOperatorSet.SobelAmp(ReduceImage, out VarImage, "sum_abs", AreaPara.threshold_sobel);

                    if (AreaPara.dilation_area == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.GrayDilationRect(VarImage, out ExpTmpOutVar_0, AreaPara.dilation_area_width, AreaPara.dilation_area_height);
                        VarImage.Dispose();
                        VarImage = ExpTmpOutVar_0;
                    }

                    HOperatorSet.ReduceDomain(VarImage, ROI, out VarImage);
                    HOperatorSet.PrepareDirectVariationModel(ReduceImage, VarImage, varid, AreaPara.threshold_light_lower, AreaPara.area_threshold);

                    FileName = "AreaTrans.var";
                    HOperatorSet.WriteVariationModel(varid, FilePath + FileName);
                    HOperatorSet.ClearVariationModel(varid);

                    //更新ID
                    updata_areadefect_var_id(camera, regedit_id, WinNO);

                    VarImage.Dispose();
                    ReduceImage.Dispose();

                    GC.Collect();
                }
            }
            catch (HOperatorException exception)
            {
                MessageBox.Show(exception.Message, "HALCON Error # " + exception.GetErrorNumber());
            }
            if (Areaflag) return true;
            else return false;
        }

        public void updata_areadefect_var_id(int camera, int regedit, int winno)
        {
            try
            {
                HTuple var_id;
                string CameraName = "Cam" + (camera + 1).ToString();
                string RegeditName = "Regedit" + (regedit + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CameraName + "\\" + RegeditName + "\\area_defect_measure\\" + winno.ToString() + "\\";
                string FileName = "AreaTrans.var";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (Memery_Operate.GetInstance. area_defect_parameter[camera, regedit, winno].VarID != null) HOperatorSet.ClearVariationModel(Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, winno].VarID);
                    HOperatorSet.ReadVariationModel(FilePath + FileName, out var_id);

                    Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, winno].VarID = var_id;
                }
                else
                {

                    if (Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, winno].VarID != null) HOperatorSet.ClearVariationModel(Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, winno].VarID);
                    Memery_Operate.GetInstance.area_defect_parameter[camera, regedit, winno].VarID = null;
                }


            }
            catch (System.Exception ex)
            {

            }
        }


        public bool AreaDeetctMeasure(HObject[] OriginImage, HTuple WindowHandle, HTuple dump_w_handle, ref AreaDefectMeasureParameter AreaPara, ListViewNF ListViewHandle, bool load_data, bool run_mode, int b_export_data, int camera, int regedit_id, int WinNO)
        {
            bool Areaflag = true;
            try
            {
                HObject ROI, AffineImage, ReduceImage, AreaRegion, CircleRegion, FinalRegion, light_region, dark_region, scale_img;
                HTuple Area, Row, Column, VariationID, hom2d, hom2d_nege;
                string FilePath, FileName, list_state;

                VariationID = 0;
                list_state = "OK";

                HOperatorSet.GenEmptyObj(out AreaRegion);
                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out CircleRegion);
                HOperatorSet.GenEmptyObj(out FinalRegion);
                HOperatorSet.GenEmptyObj(out light_region);
                HOperatorSet.GenEmptyObj(out dark_region);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out scale_img);
                HOperatorSet.GenEmptyObj(out AffineImage);

                hom2d = hom2d_nege = null;

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_w_handle != null);

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetLineWidth(WindowHandle, 1);
                if (b_save_identification)
                {
                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                    HOperatorSet.SetColor(dump_w_handle, "green");
                    HOperatorSet.SetLineWidth(dump_w_handle, 1);

                }

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\" + WinNO.ToString() + "\\";
                FileName = "ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    //读取模板ID
                    read_model_id(ref VariationID, 0, camera, regedit_id, WinNO);
                    ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, false);

                    //跟踪定位
                    AffineImage.Dispose();
                    if (run_mode && AreaPara.coordinate != 0)
                    {
                        hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, AreaPara.coordinate - 1);
                        hom2d_nege = TemplateMatch.GetInstance.get_match_hom2d_nagation(camera, AreaPara.coordinate - 1);

                        if (hom2d_nege != null) HOperatorSet.AffineTransImage(OriginImage[AreaPara.color_img_memery], out AffineImage, hom2d_nege, "weighted", "false");
                        else HOperatorSet.CopyObj(OriginImage[AreaPara.color_img_memery], out AffineImage, 1, -1);
                    }
                    else HOperatorSet.CopyObj(OriginImage[AreaPara.color_img_memery], out AffineImage, 1, -1);

                    scale_img.Dispose();
                    if (AreaPara.CheckImageProcess == 1) HOperatorSet.ScaleImage(AffineImage, out scale_img, AreaPara.Mult, AreaPara.Add);
                    else HOperatorSet.CopyObj(AffineImage, out scale_img, 1, -1);

                    AffineImage.Dispose();
                    ReduceImage.Dispose();
                    HOperatorSet.ReduceDomain(scale_img, ROI, out ReduceImage);
                    if (!run_mode) HOperatorSet.DispObj(ReduceImage, WindowHandle);
                    scale_img.Dispose();

                    AreaRegion.Dispose();

                    try
                    {
                        HOperatorSet.CompareExtVariationModel(ReduceImage, out AreaRegion, VariationID, "light_dark");

                        if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearVariationModel(VariationID);

                    }
                    catch (System.Exception ex)
                    {

                    }

                    ReduceImage.Dispose();
                    FinalRegion.Dispose();
                    if (AreaRegion.CountObj() == 2)
                    {
                        light_region.Dispose();
                        dark_region.Dispose();
                        HOperatorSet.SelectObj(AreaRegion, out light_region, 1);
                        HOperatorSet.SelectObj(AreaRegion, out dark_region, 2);

                        HOperatorSet.Union2(light_region, dark_region, out FinalRegion);

                        light_region.Dispose();
                        dark_region.Dispose();
                        AreaRegion.Dispose();
                    }
                    else
                    {

                        FinalRegion.Dispose();
                        HOperatorSet.Union1(AreaRegion, out FinalRegion);
                        AreaRegion.Dispose();
                    }

                    //过滤器处理
                    if (AreaPara.open_area_apply == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.OpeningRectangle1(FinalRegion, out ExpTmpOutVar_0, AreaPara.open_area_width, AreaPara.open_area_height);
                        FinalRegion.Dispose();
                        FinalRegion = ExpTmpOutVar_0;
                    }
                    if (AreaPara.close_area_apply == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ClosingRectangle1(FinalRegion, out ExpTmpOutVar_0, AreaPara.close_area_width, AreaPara.close_area_height);
                        FinalRegion.Dispose();
                        FinalRegion = ExpTmpOutVar_0;

                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Connection(FinalRegion, out ExpTmpOutVar_0);
                        FinalRegion.Dispose();
                        FinalRegion = ExpTmpOutVar_0;
                    }

                    if (AreaPara.select_area_apply == 1)
                    {

                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(FinalRegion, out ExpTmpOutVar_0, "area", "and", AreaPara.select_area_min, AreaPara.select_area_max);
                        FinalRegion.Dispose();
                        FinalRegion = ExpTmpOutVar_0;

                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union1(FinalRegion, out ExpTmpOutVar_0);
                        FinalRegion.Dispose();
                        FinalRegion = ExpTmpOutVar_0;
                    }

                    HOperatorSet.AreaCenter(FinalRegion, out Area, out Row, out Column);

                    //将差异的部分转换回来
                    if (run_mode)
                    {
                        if (hom2d != null)
                        {
                            HOperatorSet.AffineTransRegion(ROI, out ROI, hom2d, "false");
                            HOperatorSet.AffineTransRegion(FinalRegion, out FinalRegion, hom2d, "false");
                        }
                    }

                    if (Area.Length == 0) Area = 0;
                    AreaPara.out_area = Area.ToDArr()[0];

                    if (AreaPara.area_judge_apply == 1)
                    {
                        if (AreaPara.out_area < AreaPara.area_detect_lower || AreaPara.out_area > AreaPara.area_detect_upper)  //ng
                        {
                            HOperatorSet.SetColor(WindowHandle, "red");
                            if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                            Areaflag = false;
                            list_state = "NG";

                            //标记中心坐标
                            if (AreaPara.mark_center == 1)
                            {
                                CircleRegion.Dispose();
                                HOperatorSet.Connection(FinalRegion, out CircleRegion);

                                {
                                    HObject ExpTmpOutVar_0;
                                    HOperatorSet.DilationCircle(CircleRegion, out ExpTmpOutVar_0, 15);
                                    CircleRegion.Dispose();
                                    CircleRegion = ExpTmpOutVar_0;
                                }

                                HOperatorSet.SetDraw(WindowHandle, "margin");
                                HOperatorSet.DispObj(CircleRegion, WindowHandle);

                                if (b_save_identification)
                                {
                                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                                    HOperatorSet.DispObj(CircleRegion, dump_w_handle);

                                }
                            }


                        }
                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(ROI, WindowHandle);
                    //HOperatorSet.SetDraw(WindowHandle, "fill");
                    HOperatorSet.DispObj(FinalRegion, WindowHandle);

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.DispObj(ROI, dump_w_handle);
                        HOperatorSet.SetDraw(dump_w_handle, "fill");
                        HOperatorSet.DispObj(FinalRegion, dump_w_handle);
                    }

                    if (run_mode)
                    {
                        display_win_imformation(ROI, WindowHandle, camera, AreaPara.win_describe, Areaflag);
                    }

                    if (run_mode && load_data)   //需要加载数据
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "缺陷检测";
                        DATA.SubItems.Add("相机" + (camera + 1).ToString());
                        DATA.SubItems.Add("窗口" + WinNO.ToString());
                        DATA.SubItems.Add("面积:" + AreaPara.out_area.ToString());
                        DATA.SubItems.Add(list_state);
                        ListViewHandle.Items.Add(DATA);

                        if (!Areaflag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }

                    FinalRegion.Dispose();

                }
            }
            catch (HOperatorException exception)
            {
                Areaflag = false;

            }

            if (Areaflag) return true;
            else return false;
        }

        private void display_win_imformation(HObject ROI, HTuple WindowHandle, int camera, string win_data, bool win_flag)
        {
            try
            {
                if (win_data != "")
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

        public bool run_areadefect_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_w_handle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            bool flag = true;

            try
            {
                int WinNO = 0;
                string FilePath, CamName, RegeName;
                List<string> Winlist = new List<string>();
                AreaDefectMeasureParameter parameter = new AreaDefectMeasureParameter();

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_defect_measure\\";
                FileOP.GetFolderName(FilePath, ref Winlist);

                tool_results[camera] = true;

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    ReadPara(0, camera, regedit_id, WinNO);
                    parameter = local_area_defect_parameter[camera];


                    if (!AreaDeetctMeasure(run_image, WindowHandle, dump_w_handle, ref parameter, ListViewHandle, load_data, true, b_export_data, camera, regedit_id, WinNO))
                    {
                        flag = tool_results[camera] = false;

                        //如果是单独输出IO的，则需要配置端口NG状态
                        if (parameter.io_select != 0) b_io_ng_out[camera, parameter.io_select - 1] = true;
                    }
                }


            }
            catch (System.Exception ex)
            {
                flag = tool_results[camera] = false;
            }

            return flag;

        }
    }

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


        public AreaDefectMeasureParameter_Run_Out run_detect_data_out = new AreaDefectMeasureParameter_Run_Out();
    }

    public class AreaDefectMeasureParameter_Run_Out
    {
        public double[] out_point_x = new double[Memery_Operate.define_win_no];
        public double[] out_point_y = new double[Memery_Operate.define_win_no];
        public double[] out_area = new double[Memery_Operate.define_win_no];
    }
}
