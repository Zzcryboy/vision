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
    class ColorArea_Measure
    {
        private static ColorArea_Measure _instance = null;
        public static ColorArea_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ColorArea_Measure();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;

        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];
        public bool[] win_results = new bool[Memery_Operate.define_win_no];

        public ColorAreaMeasureParameter[] local_color_area_parameter = new ColorAreaMeasureParameter[Memery_Operate.define_camera_no];

        FileOperate FileOP = new FileOperate();
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        public void _init(int program)
        {
            b_init = true;

            try
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_color_area_parameter[i] = new ColorAreaMeasureParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.color_area_parameter[i, j, k] = new Memery_Operate.ColorAreaMeasureParameter();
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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\color_area_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\color_area_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                ReadParameter(program, cam_no, regedit_no, win_no);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\";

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
        public void preview_scale_img(HObject origin, HTuple WindowHandle, ColorAreaMeasureParameter parameter, HWindow_Final viewController)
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

        public void SaveROI(HObject ROI, int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);

                HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ROI, 1, -1);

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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinNO.ToString() + "\\";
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
                            if (Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ROI);
                            Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ROI, out ROI, 1, -1);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinName + "\\";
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
        public void SaveParameter(int camera, int regedit_id, int WinNo)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinNo.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);


                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess",Memery_Operate.GetInstance. color_area_parameter[camera, regedit_id, WinNo].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].win_describe);

                XElement area_fill_apply = new XElement("area_fill_apply", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].area_fill_apply);
                XElement center_points_out_apply = new XElement("center_points_out_apply", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].center_points_out_apply);
                XElement center_points_deviation_out_apply = new XElement("center_points_deviation_out_apply", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].center_points_deviation_out_apply);
                XElement display_mode = new XElement("display_mode", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].display_mode);
                XElement data_out_memery = new XElement("data_out_memery", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].data_out_memery);

                XElement color_mode = new XElement("color_mode", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].color_mode);
                XElement color_back = new XElement("color_back", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].color_back);
                XElement HueLower = new XElement("HueLower", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].HueLower);
                XElement HueUpper = new XElement("HueUpper", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].HueUpper);
                XElement SaturationLower = new XElement("SaturationLower", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].SaturationLower);
                XElement SaturationUpper = new XElement("SaturationUpper", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].SaturationUpper);
                XElement ValueLower = new XElement("ValueLower", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].ValueLower);
                XElement ValueUpper = new XElement("ValueUpper", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].ValueUpper);
                XElement open_area_apply = new XElement("open_area_apply", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].open_area_apply);
                XElement open_area_width = new XElement("open_area_width", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].open_area_width);
                XElement open_area_height = new XElement("open_area_height", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].open_area_height);
                XElement close_area_apply = new XElement("close_area_apply", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].close_area_apply);
                XElement close_area_width = new XElement("close_area_width", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].close_area_width);
                XElement close_area_height = new XElement("close_area_height", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].close_area_height);
                XElement select_area_apply = new XElement("select_area_apply", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].close_area_apply);
                XElement select_area_min = new XElement("select_area_min", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].select_area_min);
                XElement select_area_max = new XElement("select_area_max", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].select_area_max);
                XElement ColorAreaLower = new XElement("ColorAreaLower", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].ColorAreaLower);
                XElement ColorAreaUpper = new XElement("ColorAreaUpper", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].ColorAreaUpper);
                XElement colorarea_count_apply = new XElement("colorarea_count_apply", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].colorarea_count_apply);
                XElement colorarea_count_lower = new XElement("colorarea_count_lower", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].colorarea_count_lower);
                XElement colorarea_count_upper = new XElement("colorarea_count_upper", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].colorarea_count_upper);

                XElement root_out = new XElement("out_put");
                XElement out_area = new XElement("out_area", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].out_area);
                XElement out_count = new XElement("out_count", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].out_count);
                XElement out_rect_width = new XElement("out_rect_width", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].out_rect_width);
                XElement out_rect_height = new XElement("out_rect_height", Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNo].out_rect_height);
                root_out.Add(out_area);
                root_out.Add(out_count);
                root_out.Add(out_rect_width);
                root_out.Add(out_rect_height);

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(area_fill_apply);
                root_xel.Add(center_points_out_apply);
                root_xel.Add(center_points_deviation_out_apply);
                root_xel.Add(display_mode);
                root_xel.Add(data_out_memery);

                root_xel.Add(color_mode);
                root_xel.Add(color_back);
                root_xel.Add(HueLower);
                root_xel.Add(HueUpper);
                root_xel.Add(SaturationLower);
                root_xel.Add(SaturationUpper);
                root_xel.Add(ValueLower);
                root_xel.Add(ValueUpper);
                root_xel.Add(open_area_apply);
                root_xel.Add(open_area_width);
                root_xel.Add(open_area_height);
                root_xel.Add(close_area_apply);
                root_xel.Add(close_area_width);
                root_xel.Add(close_area_height);
                root_xel.Add(select_area_apply);
                root_xel.Add(select_area_min);
                root_xel.Add(select_area_max);
                root_xel.Add(ColorAreaLower);
                root_xel.Add(ColorAreaUpper);
                root_xel.Add(colorarea_count_apply);
                root_xel.Add(colorarea_count_lower);
                root_xel.Add(colorarea_count_upper);
                root_xel.Add(root_out);

                XDoc.Add(root_xel);

                string FileName = "parameter.xml";
                XDoc.Save(FilePath + FileName);


            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

        }

        public void ReadParameter(int program, int camera, int regedit_id, int WinNO)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {
                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);

                        if (root_xele.Element("area_fill_apply") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].area_fill_apply = Convert.ToInt16(root_xele.Element("area_fill_apply").Value);
                        if (root_xele.Element("center_points_out_apply") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].center_points_out_apply = Convert.ToInt16(root_xele.Element("center_points_out_apply").Value);
                        if (root_xele.Element("center_points_deviation_out_apply") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].center_points_deviation_out_apply = Convert.ToInt16(root_xele.Element("center_points_deviation_out_apply").Value);
                        if (root_xele.Element("display_mode") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].display_mode = Convert.ToInt16(root_xele.Element("display_mode").Value);
                        if (root_xele.Element("data_out_memery") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].data_out_memery = Convert.ToInt16(root_xele.Element("data_out_memery").Value);

                        if (root_xele.Element("color_mode") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].color_mode = Convert.ToInt16(root_xele.Element("color_mode").Value);
                        if (root_xele.Element("color_back") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].color_back = Convert.ToInt16(root_xele.Element("color_back").Value);
                        if (root_xele.Element("HueLower") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].HueLower = Convert.ToInt16(root_xele.Element("HueLower").Value);
                        if (root_xele.Element("HueUpper") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].HueUpper = Convert.ToInt16(root_xele.Element("HueUpper").Value);
                        if (root_xele.Element("SaturationLower") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].SaturationLower = Convert.ToInt16(root_xele.Element("SaturationLower").Value);
                        if (root_xele.Element("SaturationUpper") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].SaturationUpper = Convert.ToInt16(root_xele.Element("SaturationUpper").Value);
                        if (root_xele.Element("ValueLower") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ValueLower = Convert.ToInt16(root_xele.Element("ValueLower").Value);
                        if (root_xele.Element("ValueUpper") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ValueUpper = Convert.ToInt16(root_xele.Element("ValueUpper").Value);
                        if (root_xele.Element("open_area_apply") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].open_area_apply = Convert.ToInt16(root_xele.Element("open_area_apply").Value);
                        if (root_xele.Element("open_area_width") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].open_area_width = Convert.ToDouble(root_xele.Element("open_area_width").Value);
                        if (root_xele.Element("open_area_height") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].open_area_height = Convert.ToDouble(root_xele.Element("open_area_height").Value);
                        if (root_xele.Element("close_area_apply") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].close_area_apply = Convert.ToInt16(root_xele.Element("close_area_apply").Value);
                        if (root_xele.Element("close_area_width") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].close_area_width = Convert.ToDouble(root_xele.Element("close_area_width").Value);
                        if (root_xele.Element("close_area_height") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].close_area_height = Convert.ToDouble(root_xele.Element("close_area_height").Value);
                        if (root_xele.Element("select_area_apply") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].select_area_apply = Convert.ToInt16(root_xele.Element("select_area_apply").Value);
                        if (root_xele.Element("select_area_min") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].select_area_min = Convert.ToDouble(root_xele.Element("select_area_min").Value);
                        if (root_xele.Element("select_area_max") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].select_area_max = Convert.ToDouble(root_xele.Element("select_area_max").Value);
                        if (root_xele.Element("ColorAreaLower") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ColorAreaLower = Convert.ToInt32(root_xele.Element("ColorAreaLower").Value);
                        if (root_xele.Element("ColorAreaUpper") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ColorAreaUpper = Convert.ToInt32(root_xele.Element("ColorAreaUpper").Value);
                        if (root_xele.Element("colorarea_count_apply") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].colorarea_count_apply = Convert.ToInt16(root_xele.Element("colorarea_count_apply").Value);
                        if (root_xele.Element("colorarea_count_lower") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].colorarea_count_lower = Convert.ToInt32(root_xele.Element("colorarea_count_lower").Value);
                        if (root_xele.Element("colorarea_count_upper") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].colorarea_count_upper = Convert.ToInt32(root_xele.Element("colorarea_count_upper").Value);
                        if (root_xele.Element("out_put").Element("out_area") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_area = Convert.ToInt32(root_xele.Element("out_put").Element("out_area").Value);
                        if (root_xele.Element("out_put").Element("out_count") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_count = Convert.ToInt32(root_xele.Element("out_put").Element("out_count").Value);
                        if (root_xele.Element("out_put").Element("out_rect_width") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_rect_width = Convert.ToDouble(root_xele.Element("out_put").Element("out_rect_width").Value);
                        if (root_xele.Element("out_put").Element("out_rect_height") != null) Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_rect_height = Convert.ToDouble(root_xele.Element("out_put").Element("out_rect_height").Value);
                    }
                }

                local_color_area_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_color_area_parameter[camera].Mult = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].Mult;
                local_color_area_parameter[camera].Add = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].Add;
                local_color_area_parameter[camera].coordinate = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].coordinate;
                local_color_area_parameter[camera].io_select = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].io_select;
                local_color_area_parameter[camera].win_describe = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].win_describe;
                local_color_area_parameter[camera].area_fill_apply = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].area_fill_apply;
                local_color_area_parameter[camera].center_points_out_apply = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].center_points_out_apply;
                local_color_area_parameter[camera].center_points_deviation_out_apply = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].center_points_deviation_out_apply;
                local_color_area_parameter[camera].display_mode = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].display_mode;
                local_color_area_parameter[camera].data_out_memery = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].data_out_memery;
                local_color_area_parameter[camera].color_mode = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].color_mode;
                local_color_area_parameter[camera].color_back = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].color_back;
                local_color_area_parameter[camera].HueLower = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].HueLower;
                local_color_area_parameter[camera].HueUpper = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].HueUpper;
                local_color_area_parameter[camera].SaturationLower = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].SaturationLower;
                local_color_area_parameter[camera].SaturationUpper = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].SaturationUpper;
                local_color_area_parameter[camera].ValueLower = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ValueLower;
                local_color_area_parameter[camera].ValueUpper = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ValueUpper;
                local_color_area_parameter[camera].open_area_apply = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].open_area_apply;
                local_color_area_parameter[camera].open_area_width = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].open_area_width;
                local_color_area_parameter[camera].open_area_height = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].open_area_height;
                local_color_area_parameter[camera].close_area_apply = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].close_area_apply;
                local_color_area_parameter[camera].close_area_width = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].close_area_width;
                local_color_area_parameter[camera].close_area_height = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].close_area_height;
                local_color_area_parameter[camera].select_area_apply = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].select_area_apply;
                local_color_area_parameter[camera].select_area_min = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].select_area_min;
                local_color_area_parameter[camera].select_area_max = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].select_area_max;
                local_color_area_parameter[camera].ColorAreaLower = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ColorAreaLower;
                local_color_area_parameter[camera].ColorAreaUpper = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].ColorAreaUpper;
                local_color_area_parameter[camera].colorarea_count_apply = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].colorarea_count_apply;
                local_color_area_parameter[camera].colorarea_count_lower = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].colorarea_count_lower;
                local_color_area_parameter[camera].colorarea_count_upper = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].colorarea_count_upper;
                local_color_area_parameter[camera].out_area = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_area;
                local_color_area_parameter[camera].out_count = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_count;
                local_color_area_parameter[camera].out_rect_width = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_rect_width;
                local_color_area_parameter[camera].out_rect_height = Memery_Operate.GetInstance.color_area_parameter[camera, regedit_id, WinNO].out_rect_height;

            }
            catch (System.Exception ex)
            {

            }

        }

        public bool ColorDeetctMeasure(HObject[] run_image, HTuple WindowHandle, HTuple dump_w_handle, ref ColorAreaMeasureParameter ColorPara, ListViewNF ListViewHandle, bool load_data, bool run_mode, int b_export_data, int camera, int regedit_id, int WinNO)
        {
            bool Colorflag = true;
            try
            {
                HObject ROI, affine_roi, rect2;
                HObject[] scale_img = new HObject[8];
                HObject[] ImageReduced = new HObject[8];
                HObject RegionH, RegionS, RegionV, RegionHSV;
                HTuple Area, Row, Column, rect2_row, rect2_column, rect2_phi, rect2_length1, rect2_length2;
                HTuple t1, t2, hom2d;
                string FilePath, FileName, list_state;

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out rect2);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out RegionH);
                HOperatorSet.GenEmptyObj(out RegionS);
                HOperatorSet.GenEmptyObj(out RegionV);
                HOperatorSet.GenEmptyObj(out RegionHSV);

                for (int i = 0; i < 8; i++)
                {
                    HOperatorSet.GenEmptyObj(out scale_img[i]);
                    HOperatorSet.GenEmptyObj(out ImageReduced[i]);
                }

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

                list_state = "OK";

                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[camera].scale_algorithm;
                double x_scale_data = CameraOperate.GetInstance.camera_attributes[camera].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[camera].y_scale_data;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\" + WinNO.ToString() + "\\";
                FileName = "ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    //读取ROI区域
                    ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, false);

                    //跟踪定位
                    if (run_mode && ColorPara.coordinate != 0)
                    {
                        hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, ColorPara.coordinate - 1);

                        if (hom2d != null) HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                        else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                    }
                    else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);


                    //图像增益
                    if (ColorPara.CheckImageProcess == 1)
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            scale_img[i].Dispose();
                            ImageReduced[i].Dispose();

                            HOperatorSet.ScaleImage(run_image[i], out scale_img[i], ColorPara.Mult, ColorPara.Add);
                            HOperatorSet.ReduceDomain(scale_img[i], affine_roi, out ImageReduced[i]);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            ImageReduced[i].Dispose();
                            scale_img[i].Dispose();
                            HOperatorSet.CopyObj(run_image[i], out scale_img[i], 1, -1);
                            HOperatorSet.ReduceDomain(scale_img[i], affine_roi, out ImageReduced[i]);
                        }

                    }

                    if (!run_mode) HOperatorSet.DispObj(ImageReduced[0], WindowHandle);

                    if (ColorPara.color_mode == 0)  //RGB模式
                    {
                        RegionH.Dispose();
                        RegionS.Dispose();
                        RegionV.Dispose();
                        RegionHSV.Dispose();

                        HOperatorSet.Threshold(ImageReduced[2], out RegionH, ColorPara.HueLower, ColorPara.HueUpper);
                        HOperatorSet.Threshold(ImageReduced[3], out RegionS, ColorPara.SaturationLower, ColorPara.SaturationUpper);
                        HOperatorSet.Threshold(ImageReduced[4], out RegionV, ColorPara.ValueLower, ColorPara.ValueUpper);

                        HOperatorSet.Intersection(RegionH, RegionS, out RegionHSV);
                        HOperatorSet.Intersection(RegionHSV, RegionV, out RegionHSV);
                    }
                    else   //HSV模式
                    {
                        RegionH.Dispose();
                        RegionS.Dispose();
                        RegionV.Dispose();
                        RegionHSV.Dispose();

                        if (ColorPara.color_back == 1)
                        {
                            HOperatorSet.TupleGenConst(1, ColorPara.HueLower, out t1);
                            HOperatorSet.TupleGenConst(1, ColorPara.HueUpper, out t2);

                            HOperatorSet.TupleConcat(0, ColorPara.HueUpper, out t1);
                            HOperatorSet.TupleConcat(ColorPara.HueLower, 255, out t2);

                            HOperatorSet.Threshold(ImageReduced[5], out RegionH, t1, t2);

                        }
                        else
                        {
                            HOperatorSet.Threshold(ImageReduced[5], out RegionH, ColorPara.HueLower, ColorPara.HueUpper);
                        }

                        HOperatorSet.Threshold(ImageReduced[6], out RegionS, ColorPara.SaturationLower, ColorPara.SaturationUpper);

                        HOperatorSet.Threshold(ImageReduced[7], out RegionV, ColorPara.ValueLower, ColorPara.ValueUpper);

                        RegionHSV.Dispose();
                        HOperatorSet.Intersection(RegionH, RegionS, out RegionHSV);
                        HOperatorSet.Intersection(RegionHSV, RegionV, out RegionHSV);
                    }

                    for (int i = 0; i < 8; i++)
                    {
                        ImageReduced[i].Dispose();
                        scale_img[i].Dispose();
                    }


                    //过滤处理
                    if (ColorPara.open_area_apply == 1)
                    {

                        HObject ExpTmpOutVar_0;
                        HOperatorSet.OpeningRectangle1(RegionHSV, out ExpTmpOutVar_0, ColorPara.open_area_width, ColorPara.open_area_height);
                        RegionHSV.Dispose();
                        RegionHSV = ExpTmpOutVar_0;

                    }
                    if (ColorPara.close_area_apply == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ClosingRectangle1(RegionHSV, out ExpTmpOutVar_0, ColorPara.close_area_width, ColorPara.close_area_height);
                        RegionHSV.Dispose();
                        RegionHSV = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Connection(RegionHSV, out ExpTmpOutVar_0);
                        RegionHSV.Dispose();
                        RegionHSV = ExpTmpOutVar_0;
                    }

                    //填充
                    if (ColorPara.area_fill_apply == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.FillUp(RegionHSV, out ExpTmpOutVar_0);
                        RegionHSV.Dispose();
                        RegionHSV = ExpTmpOutVar_0;
                    }

                    if (ColorPara.select_area_apply == 1 && ColorPara.select_area_min != 0)   //面积挑选处理
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(RegionHSV, out ExpTmpOutVar_0, "area", "and", ColorPara.select_area_min, ColorPara.select_area_max);
                        RegionHSV.Dispose();
                        RegionHSV = ExpTmpOutVar_0;
                    }


                    //开始数量判定
                    ColorPara.out_count = RegionHSV.CountObj();
                    if (ColorPara.colorarea_count_apply == 1)
                    {
                        if (ColorPara.out_count > ColorPara.colorarea_count_upper || ColorPara.out_count < ColorPara.colorarea_count_lower)
                        {
                            HOperatorSet.SetColor(WindowHandle, "red");
                            if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                            Colorflag = false;
                            list_state = "NG";
                        }
                    }


                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union1(RegionHSV, out ExpTmpOutVar_0);
                        RegionHSV.Dispose();
                        RegionHSV = ExpTmpOutVar_0;
                    }

                    HOperatorSet.AreaCenter(RegionHSV, out Area, out Row, out Column);

                    //开始面积判定
                    if (Area.Length == 0) Area = 0;
                    ColorPara.out_area = Area.ToIArr()[0];

                    if (ColorPara.out_area > ColorPara.ColorAreaUpper || ColorPara.out_area < ColorPara.ColorAreaLower) //NG
                    {
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                        Colorflag = false;
                        list_state = "NG";
                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);
                    if (ColorPara.display_mode == 1) HOperatorSet.SetDraw(WindowHandle, "fill");
                    HOperatorSet.DispObj(RegionHSV, WindowHandle);

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.DispObj(affine_roi, dump_w_handle);
                        if (ColorPara.display_mode == 1) HOperatorSet.SetDraw(dump_w_handle, "fill");
                        HOperatorSet.DispObj(RegionHSV, dump_w_handle);
                    }

                    if (run_mode)
                    {
                        display_win_imformation(affine_roi, WindowHandle, camera, ColorPara.win_describe, Colorflag);
                    }

                    if (run_mode && load_data)   //需要加载数据
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "颜色检测";
                        DATA.SubItems.Add("相机" + (camera + 1).ToString());
                        DATA.SubItems.Add("窗口" + WinNO.ToString());
                        DATA.SubItems.Add("面积:" + ColorPara.out_area.ToString() + ",数量:" + ColorPara.out_count.ToString() + ",长度:" + ColorPara.out_rect_height.ToString("0.000") + ",宽度:" + ColorPara.out_rect_width.ToString("0.000"));
                        DATA.SubItems.Add(list_state);
                        ListViewHandle.Items.Add(DATA);

                        if (!Colorflag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }
                }
            }
            catch (HOperatorException exception)
            {
                Colorflag = false;
                //MessageBox.Show(exception.Message, "HALCON Error # " + exception.GetErrorNumber());

            }
            if (Colorflag) return true;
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

        public bool run_colorarea_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_w_handle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            bool too_flag = true;

            try
            {
                string FilePath, CamName, RegeName;
                List<string> Winlist = new List<string>();
                ColorAreaMeasureParameter parameter = new ColorAreaMeasureParameter();
                int WinNO = 0;

                tool_results[camera] = true;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\color_area_measure\\";
                FileOP.GetFolderName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    ReadParameter(0, camera, regedit_id, WinNO);

                    parameter = local_color_area_parameter[camera];

                 
                    if (!ColorDeetctMeasure(run_image, WindowHandle, dump_w_handle, ref parameter, ListViewHandle, load_data, true, b_export_data, camera, regedit_id, WinNO))
                    {
                        too_flag = tool_results[camera] = false;

                        //如果是单独输出IO的，则需要配置端口NG状态
                        if (parameter.io_select > 0)
                        {
                            win_results[parameter.io_select - 1] = false;
                            b_io_ng_out[camera, parameter.io_select - 1] = true;
                        }
                    }
                }

            }
            catch (System.Exception ex)
            {
                too_flag = tool_results[camera] = false;
            }

            return too_flag;

        }
    }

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

        public ColorAreaMeasureParameter_Run_Out run_detect_data_out = new ColorAreaMeasureParameter_Run_Out();


    };

    public class ColorAreaMeasureParameter_Run_Out
    {
        public int[] out_count = new int[Memery_Operate.define_win_no];
        public int[] out_area = new int[Memery_Operate.define_win_no];

        public double[] out_rect_width = new double[Memery_Operate.define_win_no];
        public double[] out_rect_height = new double[Memery_Operate.define_win_no];
    }
}
