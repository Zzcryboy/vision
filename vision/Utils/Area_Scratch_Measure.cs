using ChoiceTech.Halcon.Control;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using vision.Service;
using vision.Utils;

namespace vision
{
    class Area_Scratch_Measure    //划痕检测
    {

        private static Area_Scratch_Measure _instance = null;
        public static Area_Scratch_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Area_Scratch_Measure();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;


        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        FileOperate FileOP = new FileOperate();

        public AreaScratchMeasureParameter[] local_area_scratch_parameter = new AreaScratchMeasureParameter[Memery_Operate.define_camera_no];

        public void _init(int program)
        {
            b_init = true;

            try
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_area_scratch_parameter[i] = new AreaScratchMeasureParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.area_scratch_parameter[i, j, k] = new Memery_Operate.AreaScratchMeasureParameter();
                        }
                    }

                }

                List<string> cam_list = new List<string>();
                List<string> regedit_list = new List<string>();
                List<string> win_list = new List<string>();
                int cam_no, regedit_no, win_no;
                HObject _object;

                string ProgramName, CameraName, RegeditName;
                string FilePath;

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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\area_scratch_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\area_scratch_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\";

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
        public void preview_scale_img(HObject origin, HTuple WindowHandle, AreaScratchMeasureParameter parameter, HWindow_Final viewController)
        {
            try
            {
                HObject scale_img;
                HOperatorSet.GenEmptyObj(out scale_img);

                if (parameter.CheckImageProcess == 1)
                {
                    scale_img.Dispose();
                    HOperatorSet.ScaleImage(origin, out scale_img, parameter.Mult, parameter.Add);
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

        public void SaveROI(HObject ROI, int camera, int regedit_id, int WinNo)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinNo.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);

                HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNo].ROI, 1, -1);

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }


        }
        public void ReadROI(ref HObject ROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNo, bool OpenDisplay)
        {
            try
            {


                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();


                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinNo.ToString() + "\\";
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
                            if (Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNo].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNo].ROI);
                            Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNo].ROI.Dispose();
                            HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNo].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNo].ROI, out ROI, 1, -1);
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
                MessageBox.Show(exception.Message, "HALCON Error #" + exception.GetErrorNumber());
            }
        }

        public void write_roi_xlm(int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");
                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement mean_x = new XElement("mean_x", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].mean_x);
                XElement mean_y = new XElement("mean_y", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].mean_y);
                XElement dyn_mode = new XElement("dyn_mode", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].dyn_mode);
                XElement dyn_threshold_value = new XElement("dyn_threshold_value", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].dyn_threshold_value);
                XElement open_area_apply = new XElement("open_area_apply", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_apply);
                XElement open_area_width = new XElement("open_area_width", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_width);
                XElement open_area_height = new XElement("open_area_height", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_height);
                XElement close_area_apply = new XElement("close_area_apply", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_apply);
                XElement close_area_width = new XElement("close_area_width", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_width);
                XElement close_area_height = new XElement("close_area_height", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_height);
                XElement select_area_apply = new XElement("select_area_apply", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_apply);
                XElement select_area_min = new XElement("select_area_min", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_min);
                XElement select_area_max = new XElement("select_area_max", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_max);
                XElement select_length_apply = new XElement("select_length_apply", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_apply);
                XElement select_length_min = new XElement("select_length_min", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_min);
                XElement select_length_max = new XElement("select_length_max", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_max);
                XElement area_judge_apply = new XElement("area_judge_apply", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_judge_apply);
                XElement area_detect_lower = new XElement("area_detect_lower", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_detect_lower);
                XElement area_detect_upper = new XElement("area_detect_upper", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_detect_upper);

                XElement root_out = new XElement("out_put");
                XElement out_area = new XElement("out_area", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].out_area);
                XElement out_count = new XElement("out_count", Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].out_count);
                root_out.Add(out_area);
                root_out.Add(out_count);

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(mean_x);
                root_xel.Add(mean_y);
                root_xel.Add(dyn_mode);
                root_xel.Add(dyn_threshold_value);
                root_xel.Add(open_area_apply);
                root_xel.Add(open_area_width);
                root_xel.Add(open_area_height);
                root_xel.Add(close_area_apply);
                root_xel.Add(close_area_width);
                root_xel.Add(close_area_height);
                root_xel.Add(select_area_apply);
                root_xel.Add(select_area_min);
                root_xel.Add(select_area_max);
                root_xel.Add(select_length_apply);
                root_xel.Add(select_length_min);
                root_xel.Add(select_length_max);
                root_xel.Add(area_judge_apply);
                root_xel.Add(area_detect_lower);
                root_xel.Add(area_detect_upper);
                root_xel.Add(root_out);

                XDoc.Add(root_xel);

                string FileName = "parameter.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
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
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("mean_x") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].mean_x = Convert.ToDouble(root_xele.Element("mean_x").Value);
                        if (root_xele.Element("mean_y") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].mean_y = Convert.ToDouble(root_xele.Element("mean_y").Value);
                        if (root_xele.Element("dyn_mode") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].dyn_mode = Convert.ToInt16(root_xele.Element("dyn_mode").Value);
                        if (root_xele.Element("dyn_threshold_value") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].dyn_threshold_value = Convert.ToDouble(root_xele.Element("dyn_threshold_value").Value);
                        if (root_xele.Element("open_area_apply") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_apply = Convert.ToInt16(root_xele.Element("open_area_apply").Value);
                        if (root_xele.Element("open_area_width") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_width = Convert.ToDouble(root_xele.Element("open_area_width").Value);
                        if (root_xele.Element("open_area_height") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_height = Convert.ToDouble(root_xele.Element("open_area_height").Value);
                        if (root_xele.Element("close_area_apply") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_apply = Convert.ToInt16(root_xele.Element("close_area_apply").Value);
                        if (root_xele.Element("close_area_width") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_width = Convert.ToDouble(root_xele.Element("close_area_width").Value);
                        if (root_xele.Element("close_area_height") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_height = Convert.ToDouble(root_xele.Element("close_area_height").Value);
                        if (root_xele.Element("select_area_apply") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_apply = Convert.ToInt16(root_xele.Element("select_area_apply").Value);
                        if (root_xele.Element("select_area_min") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_min = Convert.ToDouble(root_xele.Element("select_area_min").Value);
                        if (root_xele.Element("select_area_max") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_max = Convert.ToDouble(root_xele.Element("select_area_max").Value);
                        if (root_xele.Element("select_length_apply") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_apply = Convert.ToInt16(root_xele.Element("select_length_apply").Value);
                        if (root_xele.Element("select_length_min") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_min = Convert.ToDouble(root_xele.Element("select_length_min").Value);
                        if (root_xele.Element("select_length_max") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_max = Convert.ToDouble(root_xele.Element("select_length_max").Value);
                        if (root_xele.Element("area_judge_apply") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_judge_apply = Convert.ToInt16(root_xele.Element("area_judge_apply").Value);
                        if (root_xele.Element("area_detect_lower") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_detect_lower = Convert.ToDouble(root_xele.Element("area_detect_lower").Value);
                        if (root_xele.Element("area_detect_upper") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_detect_upper = Convert.ToDouble(root_xele.Element("area_detect_upper").Value);

                        if (root_xele.Element("out_put").Element("out_area") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].out_area = Convert.ToDouble(root_xele.Element("out_put").Element("out_area").Value);
                        if (root_xele.Element("out_put").Element("out_count") != null) Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].out_count = Convert.ToInt32(root_xele.Element("out_put").Element("out_count").Value);
                    }

                }

                local_area_scratch_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_area_scratch_parameter[camera].Mult = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].Mult;
                local_area_scratch_parameter[camera].Add = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].Add;

                local_area_scratch_parameter[camera].coordinate = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].coordinate;
                local_area_scratch_parameter[camera].io_select = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].io_select;
                local_area_scratch_parameter[camera].win_describe = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].win_describe;
                local_area_scratch_parameter[camera].color_img_memery = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_area_scratch_parameter[camera].mean_x = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].mean_x;
                local_area_scratch_parameter[camera].mean_y = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].mean_y;
                local_area_scratch_parameter[camera].dyn_mode = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].dyn_mode;
                local_area_scratch_parameter[camera].dyn_threshold_value = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].dyn_threshold_value;
                local_area_scratch_parameter[camera].open_area_apply = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_apply;
                local_area_scratch_parameter[camera].open_area_width = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_width;
                local_area_scratch_parameter[camera].open_area_height = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].open_area_height;
                local_area_scratch_parameter[camera].close_area_apply = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_apply;
                local_area_scratch_parameter[camera].close_area_width = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_width;
                local_area_scratch_parameter[camera].close_area_height = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].close_area_height;
                local_area_scratch_parameter[camera].select_area_apply = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_apply;
                local_area_scratch_parameter[camera].select_area_min = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_min;
                local_area_scratch_parameter[camera].select_area_max = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_area_max;
                local_area_scratch_parameter[camera].select_length_apply = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_apply;
                local_area_scratch_parameter[camera].select_length_min = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_min;
                local_area_scratch_parameter[camera].select_length_max = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].select_length_max;
                local_area_scratch_parameter[camera].area_judge_apply = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_judge_apply;
                local_area_scratch_parameter[camera].area_detect_lower = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_detect_lower;
                local_area_scratch_parameter[camera].area_detect_upper = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].area_detect_upper;
                local_area_scratch_parameter[camera].out_area = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].out_area;
                local_area_scratch_parameter[camera].out_count = Memery_Operate.GetInstance.area_scratch_parameter[camera, regedit_id, WinNO].out_count;
            }
            catch (System.Exception ex)
            {

            }
        }


        private void display_win_imformation(HTuple WindowHandle, HTuple disp_y, HTuple disp_x, int camera, string win_data, bool win_flag)
        {
            try
            {
                if (win_data != "")
                {

                    if (win_flag) HOperatorSet.SetColor(WindowHandle, "green");
                    else HOperatorSet.SetColor(WindowHandle, "red");

                    HOperatorSet.SetTposition(WindowHandle, disp_y, disp_x);
                    HOperatorSet.WriteString(WindowHandle, win_data);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool AreaScratchDeetctMeasure(HObject OriginImage, HTuple WindowHandle, HTuple dump_w_handle, ref AreaScratchMeasureParameter parameter, ListViewNF ListViewHandle, bool load_data, bool run_mode, int b_export_data, int camera, int regedit_id, int WinNO)
        {

            bool tool_flag = true;
            try
            {
                HObject ROI, affine_roi, ReduceImage, ReduceImage_mean, AreaRegion, scale_img;
                HTuple Area, Row, Column, dyn_mode, hom2d;
                string list_state;

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_w_handle != null);


                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out ReduceImage_mean);
                HOperatorSet.GenEmptyObj(out AreaRegion);
                HOperatorSet.GenEmptyObj(out scale_img);

                list_state = "OK";
                dyn_mode = "dark";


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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\" + WinNO.ToString() + "\\";
                string FileName = "ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    //读取ROI
                    ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, false);

                    //跟踪
                    if (run_mode && parameter.coordinate != 0)
                    {
                        hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);

                        if (hom2d != null) HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                        else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                    }
                    else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);

                    scale_img.Dispose();
                    if (parameter.CheckImageProcess == 1) HOperatorSet.ScaleImage(OriginImage, out scale_img, parameter.Mult, parameter.Add);
                    else HOperatorSet.CopyObj(OriginImage, out scale_img, 1, -1);

                    ReduceImage.Dispose();
                    HOperatorSet.ReduceDomain(scale_img, affine_roi, out ReduceImage);
                    scale_img.Dispose();

                    if (!run_mode) HOperatorSet.DispObj(ReduceImage, WindowHandle);

                    switch (parameter.dyn_mode)
                    {
                        case 0:
                            {
                                dyn_mode = "dark";
                                break;
                            }
                        case 1:
                            {
                                dyn_mode = "light";
                                break;
                            }
                        case 2:
                            {
                                dyn_mode = "equal";
                                break;
                            }
                        case 3:
                            {
                                dyn_mode = "not_equal";
                                break;
                            }
                    }

                    ReduceImage_mean.Dispose();
                    AreaRegion.Dispose();
                    HOperatorSet.MeanImage(ReduceImage, out ReduceImage_mean, parameter.mean_x, parameter.mean_y);
                    HOperatorSet.DynThreshold(ReduceImage, ReduceImage_mean, out AreaRegion, parameter.dyn_threshold_value, dyn_mode);

                    //需要将字码区域屏蔽
                    //if (camera == 1) HOperatorSet.Difference(AreaRegion, Character_Measure.GetInstance.global_mk_region, out AreaRegion);

                    if (parameter.open_area_apply == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.OpeningRectangle1(AreaRegion, out ExpTmpOutVar_0, parameter.open_area_width, parameter.open_area_height);
                        AreaRegion.Dispose();
                        AreaRegion = ExpTmpOutVar_0;

                    }
                    if (parameter.close_area_apply == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ClosingRectangle1(AreaRegion, out ExpTmpOutVar_0, parameter.close_area_width, parameter.close_area_height);
                        AreaRegion.Dispose();
                        AreaRegion = ExpTmpOutVar_0;
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Connection(AreaRegion, out ExpTmpOutVar_0);
                        AreaRegion.Dispose();
                        AreaRegion = ExpTmpOutVar_0;
                    }

                    //面积挑选处理
                    if (parameter.select_area_apply == 1 && parameter.select_area_min != 0)
                    {

                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(AreaRegion, out ExpTmpOutVar_0, "area", "and", parameter.select_area_min, parameter.select_area_max);
                        AreaRegion.Dispose();
                        AreaRegion = ExpTmpOutVar_0;

                    }

                    //长度挑选处理
                    if (parameter.select_length_apply == 1 && parameter.select_length_min != 0)
                    {

                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(AreaRegion, out ExpTmpOutVar_0, "contlength", "and", parameter.select_length_min, parameter.select_length_max);
                        //HOperatorSet.SelectShape(AreaRegion, out ExpTmpOutVar_0, "circularity", "and", parameter.select_length_min, parameter.select_length_max);
                        AreaRegion.Dispose();
                        AreaRegion = ExpTmpOutVar_0;
                    }

                    //HTuple circle_row, circle_column, circle_radius;
                    //HOperatorSet.SmallestCircle(AreaRegion, out circle_row, out circle_column, out circle_radius);
                    //HOperatorSet.DispCircle(WindowHandle, circle_row, circle_column, circle_radius);

                    //HOperatorSet.SetColor(WindowHandle, "blue");
                    //HOperatorSet.DispCircle(WindowHandle, circle_row, circle_column, circle_radius + 2);

                    //for (int i = 0; i < circle_row.Length; i++)
                    //{
                        //display_win_imformation(WindowHandle, circle_row.TupleSelect(i), circle_column.TupleSelect(i), camera, "外径:" + (circle_radius + 2).ToDArr()[0].ToString("0.000"), true);
                        //display_win_imformation(WindowHandle, circle_row.TupleSelect(i) + 3, circle_column.TupleSelect(i), camera, "内径:" + circle_radius.ToDArr()[0].ToString("0.000"), true);
                        //display_win_imformation(WindowHandle, circle_row.TupleSelect(i) + 6, circle_column.TupleSelect(i), camera, "壁厚:" + circle_radius.ToDArr()[0].ToString("0.000"), true);
                    //}

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union1(AreaRegion, out ExpTmpOutVar_0);
                        AreaRegion.Dispose();
                        AreaRegion = ExpTmpOutVar_0;

                    }

                    HOperatorSet.AreaCenter(AreaRegion, out Area, out Row, out Column);
                    if (Area.Length == 0) Area = 0;
                    parameter.out_area = Area.ToDArr()[0];

                    if (parameter.area_judge_apply == 1)
                    {
                        if (parameter.out_area < parameter.area_detect_lower || parameter.out_area > parameter.area_detect_upper)  //ng
                        {
                            HOperatorSet.SetColor(WindowHandle, "red");
                            if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                            tool_flag = false;
                        }
                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);
                    HOperatorSet.SetDraw(WindowHandle, "fill");
                    HOperatorSet.DispObj(AreaRegion, WindowHandle);

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.DispObj(affine_roi, dump_w_handle);
                        HOperatorSet.SetDraw(dump_w_handle, "fill");
                        HOperatorSet.DispObj(AreaRegion, dump_w_handle);
                    }

                    if (run_mode && load_data)   //需要加载数据
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "划伤检测";
                        DATA.SubItems.Add("相机" + (camera + 1).ToString());
                        DATA.SubItems.Add("窗口" + WinNO.ToString());
                        DATA.SubItems.Add("划伤面积:" + parameter.out_area.ToString());
                        DATA.SubItems.Add(list_state);
                        ListViewHandle.Items.Add(DATA);

                        if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }


                }
            }
            catch (HOperatorException exception)
            {
                tool_flag = false;
            }
            if (tool_flag) return true;
            else return false;
        }

        public bool run_area_scratch_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_w_handle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            bool flag = true;

            try
            {
                int WinNO = 0;
                string FilePath, CamName, RegeName;
                List<string> Winlist = new List<string>();
                AreaScratchMeasureParameter parameter = new AreaScratchMeasureParameter();

                tool_results[camera] = true;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_scratch_measure\\";
                FileOP.GetFolderName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    ReadPara(0, camera, regedit_id, WinNO);

                    parameter = local_area_scratch_parameter[camera];


                    if (!AreaScratchDeetctMeasure(run_image[parameter.color_img_memery], WindowHandle, dump_w_handle, ref parameter, ListViewHandle, load_data, true, b_export_data, camera, regedit_id, WinNO))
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

        public AreaScratchMeasureParameter_Run_Out run_detect_data_out = new AreaScratchMeasureParameter_Run_Out();
    };

    public class AreaScratchMeasureParameter_Run_Out
    {
        public double[] out_area = new double[Memery_Operate.define_win_no];
        public int[] out_count = new int[Memery_Operate.define_win_no];
    }
}
