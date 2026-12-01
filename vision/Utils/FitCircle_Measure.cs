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
    class FitCircle_Measure
    {
        private static FitCircle_Measure _instance = null;
        public static FitCircle_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new FitCircle_Measure();
                }
                return _instance;
            }
        }
        public bool b_init { get; set; } = false;

        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];          //存放跟踪定位结果
        public bool[,,,] excute_results = new bool[Memery_Operate.define_camera_no, Memery_Operate.define_regedit_no, Memery_Operate.define_win_no, Memery_Operate.multiple_match_no]; //存放每一个检测流程结果
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        public FitCircleMeasureParameter[] local_fitcircle_parameter = new FitCircleMeasureParameter[Memery_Operate.define_camera_no];

        FileOperate FileOP = new FileOperate();

        public void _init(int program)
        {
            try
            {
                b_init = true;

                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {

                    local_fitcircle_parameter[i] = new FitCircleMeasureParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.fitcircle_parameter[i, j, k] = new Memery_Operate.FitCircleMeasureParameter();
                        }
                    }

                }

                List<string> cam_list = new List<string>();
                List<string> regedit_list = new List<string>();
                List<string> win_list = new List<string>();
                int cam_no, regedit_no, win_no;
                HObject _object;

                HOperatorSet.GenEmptyObj(out _object);

                string ProgramName, CameraName, RegeditName;
                string FilePath;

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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\fitcircle_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\fitcircle_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                read_parameter(program, cam_no, regedit_no, win_no);
                            }

                        }
                    }
                }
                b_init = false;

            }
            catch (Exception)
            {


            }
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\";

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
        public void preview_scale_img(HObject origin, HTuple WindowHandle, FitCircleMeasureParameter parameter, HWindow_Final viewController)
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

        public void SaveROI(HObject Detect_ROI, int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "FitCircleROI.reg";
                HOperatorSet.WriteRegion(Detect_ROI, FilePath + FileName);

                HOperatorSet.CopyObj(Detect_ROI, out Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].ROI, 1, -1);

            }
            catch (System.Exception ex)
            {

            }

        }

        public bool ReadROI(ref HObject Detect_ROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, bool b_open_display)
        {
            bool roi_exist = true;

            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WinNO.ToString() + "\\";
                string FileName = "FitCircleROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out Detect_ROI);
                    Detect_ROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out Detect_ROI, FilePath + FileName);

                        if (b_init)
                        {
                            if (Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].ROI);

                            Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(Detect_ROI, out Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].ROI, 1, -1);

                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].ROI, out Detect_ROI, 1, -1);
                    }

                    if (b_open_display)
                    {
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetLineWidth(WindowHandle, 1);
                        HOperatorSet.DispObj(Detect_ROI, WindowHandle);
                    }
                }
                else roi_exist = false;
            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
                roi_exist = false;
            }

            return roi_exist;

        }


        public void write_roi_xlm(int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WinName + "\\";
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

        public void create_arc_roi(HObject roi_in, HTuple WindowHandle, int camera, int regedit, int WinNo)
        {
            try
            {
                if (roi_in != null)
                {

                    HObject ARC_ROI;
                    HTuple roi_row, roi_column, roi_radius;

                    int arc_width = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit, WinNo].arc_width;

                    HOperatorSet.GenEmptyObj(out ARC_ROI);

                    HOperatorSet.SmallestCircle(roi_in, out roi_row, out roi_column, out roi_radius);

                    ARC_ROI.Dispose();
                    HOperatorSet.GenCircle(out ARC_ROI, roi_row, roi_column, roi_radius + arc_width);
                    HOperatorSet.Difference(ARC_ROI, roi_in, out ARC_ROI);

                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetLineWidth(WindowHandle, 1);
                    HOperatorSet.DispObj(ARC_ROI, WindowHandle);

                }

            }
            catch (System.Exception ex)
            {
            }

        }

        public void SavePara(int camera, int regedit_id, int WinNo)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WinNo.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].color_img_memery);
                XElement out_center_apply = new XElement("out_center_apply", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_center_apply);
                XElement out_deviation_center_apply = new XElement("out_deviation_center_apply", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_deviation_center_apply);
                XElement out_radius_apply = new XElement("out_radius_apply", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_radius_apply);
                XElement display_cross = new XElement("display_cross", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].display_cross);
                XElement display_roi = new XElement("display_roi", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].display_roi);
                XElement data_out_memery = new XElement("data_out_memery", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].data_out_memery);
                XElement edge_threshold = new XElement("edge_threshold", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].edge_threshold);
                XElement arc_width = new XElement("arc_width", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].arc_width);
                XElement roi_width = new XElement("roi_width", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].roi_width);
                XElement roi_count = new XElement("roi_count", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].roi_count);
                XElement edge_direction = new XElement("edge_direction", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].edge_direction);
                XElement transition = new XElement("transition", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].transition);
                XElement edge_sigma = new XElement("edge_sigma", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].edge_sigma);
                XElement fitcircle_radius_lower = new XElement("fitcircle_radius_lower", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].fitcircle_radius_lower);
                XElement fitcircle_radius_upper = new XElement("fitcircle_radius_upper", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].fitcircle_radius_upper);
                XElement fitcircle_radius_offset = new XElement("fitcircle_radius_offset", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].fitcircle_radius_offset);

                XElement fit_mode = new XElement("fit_mode", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].fit_mode);
                XElement xld_alpha = new XElement("xld_alpha", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].xld_alpha);
                XElement xld_low = new XElement("xld_low", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].xld_low);
                XElement xld_high = new XElement("xld_high", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].xld_high);
                XElement accurate_apply = new XElement("accurate_apply", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].accurate_apply);
                XElement accurate_stand = new XElement("accurate_stand", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].accurate_stand);

                XElement root_out = new XElement("out_put");
                XElement out_point_x = new XElement("out_point_x", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_point_x);
                XElement out_point_y = new XElement("out_point_y", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_point_y);
                XElement out_radius = new XElement("out_radius", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_radius);
                XElement out_start_phi = new XElement("out_start_phi", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_start_phi);
                XElement out_end_phi = new XElement("out_end_phi", Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNo].out_end_phi);

                root_out.Add(out_point_x);
                root_out.Add(out_point_y);
                root_out.Add(out_radius);
                root_out.Add(out_start_phi);
                root_out.Add(out_end_phi);

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(out_center_apply);
                root_xel.Add(out_deviation_center_apply);
                root_xel.Add(out_radius_apply);
                root_xel.Add(display_cross); 
                root_xel.Add(display_roi);
                root_xel.Add(data_out_memery);
                root_xel.Add(edge_threshold);
                root_xel.Add(arc_width);
                root_xel.Add(roi_width);
                root_xel.Add(roi_count);
                root_xel.Add(edge_direction);
                root_xel.Add(transition);
                root_xel.Add(edge_sigma);
                root_xel.Add(fitcircle_radius_lower);
                root_xel.Add(fitcircle_radius_upper);
                root_xel.Add(fitcircle_radius_offset);

                root_xel.Add(fit_mode);
                root_xel.Add(xld_alpha);
                root_xel.Add(xld_low);
                root_xel.Add(xld_high);
                root_xel.Add(accurate_apply);
                root_xel.Add(accurate_stand);

                root_xel.Add(root_out);

                XDoc.Add(root_xel);

                string FileName = "FitCirclePara.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {
            }
        }

        public void read_parameter(int program, int camera, int regedit_id, int WinNO)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {
                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "FitCirclePara.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("out_center_apply") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_center_apply = Convert.ToInt16(root_xele.Element("out_center_apply").Value);
                        if (root_xele.Element("out_deviation_center_apply") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_deviation_center_apply = Convert.ToInt16(root_xele.Element("out_deviation_center_apply").Value);
                        if (root_xele.Element("out_radius_apply") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_radius_apply = Convert.ToInt16(root_xele.Element("out_radius_apply").Value);
                        if (root_xele.Element("display_cross") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].display_cross = Convert.ToInt16(root_xele.Element("display_cross").Value);
                        if (root_xele.Element("display_roi") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].display_roi = Convert.ToInt16(root_xele.Element("display_roi").Value);
                        if (root_xele.Element("data_out_memery") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].data_out_memery = Convert.ToInt16(root_xele.Element("data_out_memery").Value);
                        if (root_xele.Element("edge_threshold") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].edge_threshold = Convert.ToInt16(root_xele.Element("edge_threshold").Value);
                        if (root_xele.Element("arc_width") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].arc_width = Convert.ToInt16(root_xele.Element("arc_width").Value);
                        if (root_xele.Element("roi_width") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].roi_width = Convert.ToInt16(root_xele.Element("roi_width").Value);
                        if (root_xele.Element("roi_count") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].roi_count = Convert.ToInt16(root_xele.Element("roi_count").Value);
                        if (root_xele.Element("edge_direction") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].edge_direction = Convert.ToInt16(root_xele.Element("edge_direction").Value);
                        if (root_xele.Element("transition") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].transition = Convert.ToInt16(root_xele.Element("transition").Value);
                        if (root_xele.Element("edge_sigma") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].edge_sigma = Convert.ToInt16(root_xele.Element("edge_sigma").Value);
                        if (root_xele.Element("fitcircle_radius_lower") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fitcircle_radius_lower = Convert.ToDouble(root_xele.Element("fitcircle_radius_lower").Value);
                        if (root_xele.Element("fitcircle_radius_upper") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fitcircle_radius_upper = Convert.ToDouble(root_xele.Element("fitcircle_radius_upper").Value);
                        if (root_xele.Element("fitcircle_radius_offset") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fitcircle_radius_offset = Convert.ToDouble(root_xele.Element("fitcircle_radius_offset").Value);

                        if (root_xele.Element("fit_mode") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fit_mode = Convert.ToInt32(root_xele.Element("fit_mode").Value);
                        if (root_xele.Element("xld_alpha") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].xld_alpha = Convert.ToDouble(root_xele.Element("xld_alpha").Value);
                        if (root_xele.Element("xld_low") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].xld_low = Convert.ToDouble(root_xele.Element("xld_low").Value);
                        if (root_xele.Element("xld_high") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].xld_high = Convert.ToDouble(root_xele.Element("xld_high").Value);
                        if (root_xele.Element("accurate_apply") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].accurate_apply = Convert.ToInt16(root_xele.Element("accurate_apply").Value);
                        if (root_xele.Element("accurate_stand") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].accurate_stand = Convert.ToDouble(root_xele.Element("accurate_stand").Value);

                        if (root_xele.Element("out_put").Element("out_point_x") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_x = Convert.ToDouble(root_xele.Element("out_put").Element("out_point_x").Value);
                        if (root_xele.Element("out_put").Element("out_point_y") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_y = Convert.ToDouble(root_xele.Element("out_put").Element("out_point_y").Value);
                        if (root_xele.Element("out_put").Element("out_radius") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_radius = Convert.ToDouble(root_xele.Element("out_put").Element("out_radius").Value);
                        if (root_xele.Element("out_put").Element("out_start_phi") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_start_phi = Convert.ToDouble(root_xele.Element("out_put").Element("out_start_phi").Value);
                        if (root_xele.Element("out_put").Element("out_end_phi") != null) Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_end_phi = Convert.ToDouble(root_xele.Element("out_put").Element("out_end_phi").Value);

                    }
                }


                local_fitcircle_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_fitcircle_parameter[camera].Mult = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].Mult;
                local_fitcircle_parameter[camera].Add = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].Add;
                local_fitcircle_parameter[camera].coordinate = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].coordinate;
                local_fitcircle_parameter[camera].io_select = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].io_select;
                local_fitcircle_parameter[camera].win_describe = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].win_describe;
                local_fitcircle_parameter[camera].color_img_memery = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_fitcircle_parameter[camera].out_center_apply = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_center_apply;
                local_fitcircle_parameter[camera].out_deviation_center_apply = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_deviation_center_apply;
                local_fitcircle_parameter[camera].out_radius_apply = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_radius_apply;
                local_fitcircle_parameter[camera].display_cross = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].display_cross;
                local_fitcircle_parameter[camera].display_roi = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].display_roi;
                local_fitcircle_parameter[camera].data_out_memery = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].data_out_memery;
                local_fitcircle_parameter[camera].edge_threshold = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].edge_threshold;
                local_fitcircle_parameter[camera].arc_width = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].arc_width;
                local_fitcircle_parameter[camera].roi_width = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].roi_width;
                local_fitcircle_parameter[camera].roi_count = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].roi_count;
                local_fitcircle_parameter[camera].edge_direction = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].edge_direction;
                local_fitcircle_parameter[camera].transition = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].transition;
                local_fitcircle_parameter[camera].edge_sigma = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].edge_sigma;
                local_fitcircle_parameter[camera].fitcircle_radius_lower = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fitcircle_radius_lower;
                local_fitcircle_parameter[camera].fitcircle_radius_upper = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fitcircle_radius_upper;
                local_fitcircle_parameter[camera].fitcircle_radius_offset = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fitcircle_radius_offset;

                local_fitcircle_parameter[camera].fit_mode = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].fit_mode;
                local_fitcircle_parameter[camera].xld_alpha = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].xld_alpha;
                local_fitcircle_parameter[camera].xld_low = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].xld_low;
                local_fitcircle_parameter[camera].xld_high = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].xld_high;
                local_fitcircle_parameter[camera].accurate_apply = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].accurate_apply;
                local_fitcircle_parameter[camera].accurate_stand = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].accurate_stand;

                local_fitcircle_parameter[camera].out_point_x = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_x;
                local_fitcircle_parameter[camera].out_point_y = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_y;
                local_fitcircle_parameter[camera].out_radius = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_radius;
                local_fitcircle_parameter[camera].out_start_phi = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_start_phi;
                local_fitcircle_parameter[camera].out_end_phi = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_end_phi;
            }
            catch (System.Exception ex)
            {

            }
        }

        public bool excute_fitcircle_detect(HObject[] OriginImage, HObject afine_roi, HTuple WindowHandle, HTuple dump_windowhandle, ref FitCircleMeasureParameter FitCirclePara, ListViewNF ListViewHandle, int b_export_data, int camera, int regedit_id, int WinNO, bool RunMode)
        {
            bool results = true;
            HObject ARC_ROI, RECT_ROI, Reduce_img, scale_img, fit_circle_region, contours;
            HTuple Trend_PointX, Trend_PointY;
            HTuple roi_row, roi_column, roi_radius1, roi_radius2, SearchLineX, SearchLineY;
            HTuple EdgeMeasureHandle, originwidth, originheight;
            HTuple EdgeRow, EdgeColumn, EdgeAmplitude, EdgeDistance, xld_area;
            double SearchAngle, SearchCircleR, SearchLineWidth, ref_x, ref_y;
            double actual_x, actual_y, ref_robot_x, ref_robot_y, deviation_x, deviation_y;
            HTuple circle_row, circle_column, circle_radius, circle_startphi, circle_endphi, circle_point;
            string s_deviation_data = "";
            int Count;

            //变量初始化
            HOperatorSet.TupleGenConst(100, 0, out Trend_PointX);
            HOperatorSet.TupleGenConst(100, 0, out Trend_PointY);

            HOperatorSet.GenEmptyObj(out contours);
            HOperatorSet.GenEmptyObj(out Reduce_img);
            HOperatorSet.GenEmptyObj(out scale_img);
            HOperatorSet.GenEmptyObj(out ARC_ROI);
            HOperatorSet.GenEmptyObj(out RECT_ROI);
            HOperatorSet.GenEmptyObj(out fit_circle_region);

            ref_robot_x = ref_robot_y = actual_x = actual_y = deviation_x = deviation_y = 0;
            circle_row = circle_column = circle_startphi = circle_endphi = circle_radius = ref_x = ref_y = 0;
            Count = 0;

            bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_windowhandle != null);

            try
            {
                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[camera].scale_algorithm;
                double x_scale_data = CameraOperate.GetInstance.camera_attributes[camera].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[camera].y_scale_data;

                ref_x = FitCirclePara.out_point_x;
                ref_y = FitCirclePara.out_point_y;

                //初始化
                FitCirclePara.out_point_x = FitCirclePara.out_point_y = FitCirclePara.out_radius = 0;
                FitCirclePara.out_end_phi = FitCirclePara.out_start_phi = 0;

                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetLineWidth(WindowHandle, 1);

                if (b_save_identification)
                {
                    HOperatorSet.SetColor(dump_windowhandle, "green");
                    HOperatorSet.SetDraw(dump_windowhandle, "margin");
                }


                string edge_transition = "";
                switch (FitCirclePara.transition)
                {
                    case 0:
                        {
                            edge_transition = "all";
                            break;
                        }
                    case 1:
                        {
                            edge_transition = "positive";
                            break;
                        }
                    case 2:
                        {
                            edge_transition = "negative";
                            break;
                        }
                    default:
                        {
                            edge_transition = "all";
                            break;
                        }

                }

                scale_img.Dispose();
                if (FitCirclePara.CheckImageProcess == 1) HOperatorSet.ScaleImage(OriginImage[FitCirclePara.color_img_memery], out scale_img, FitCirclePara.Mult, FitCirclePara.Add);
                else HOperatorSet.CopyObj(OriginImage[FitCirclePara.color_img_memery], out scale_img, 1, -1);

                Reduce_img.Dispose();
                HOperatorSet.ReduceDomain(scale_img, afine_roi, out Reduce_img);
                scale_img.Dispose();

               
                //轮廓匹配
                if (FitCirclePara.fit_mode == 1)
                {
                   
                    contours.Dispose();
                    HOperatorSet.EdgesSubPix(Reduce_img, out contours, "canny", FitCirclePara.xld_alpha, FitCirclePara.xld_low, FitCirclePara.xld_high);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.UnionAdjacentContoursXld(contours, out ExpTmpOutVar_0, 10, 5, "attr_keep");
                        contours.Dispose();
                        contours = ExpTmpOutVar_0;
                    }

                    HOperatorSet.LengthXld(contours, out xld_area);

                    if (xld_area.Length == 0) xld_area = 0;
                    if (xld_area > 0)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShapeXld(contours, out ExpTmpOutVar_0, "contlength", "and", xld_area.TupleMax() - 1, 99999999);
                        contours.Dispose();
                        contours = ExpTmpOutVar_0;
                    }

                    //显示轮廓
                    HOperatorSet.DispObj(contours, WindowHandle);

                    HOperatorSet.FitCircleContourXld(contours, "geotukey", -1, 2, 0, 10, 1, out circle_row, out circle_column, out circle_radius, out circle_startphi, out circle_endphi, out circle_point);

                    circle_row = circle_row.TupleSelect(0);
                    circle_column = circle_column.TupleSelect(0);
                    circle_radius = circle_radius.TupleSelect(0);

                    //需要校准
                    FitCirclePara.out_point_x = Convert.ToDouble((circle_column.ToDArr()[0]).ToString("0.000"));
                    FitCirclePara.out_point_y = Convert.ToDouble((circle_row.ToDArr()[0]).ToString("0.000"));
                    FitCirclePara.out_radius = Convert.ToDouble((circle_radius.ToDArr()[0]).ToString("0.000"));
                    FitCirclePara.out_start_phi = Convert.ToDouble((circle_startphi.ToDArr()[0]).ToString("0.000"));
                    FitCirclePara.out_end_phi = Convert.ToDouble((circle_endphi.ToDArr()[0]).ToString("0.000"));

                    FitCirclePara.out_radius = FitCirclePara.out_radius * x_scale_data * 2 + FitCirclePara.fitcircle_radius_offset;

                    //显示拟合直线
                    HOperatorSet.SetColor(WindowHandle, "blue");
                    HOperatorSet.SetLineWidth(WindowHandle, 3);
                    HOperatorSet.DispCircle(WindowHandle, circle_row, circle_column, circle_radius);
                    if (b_save_identification)
                    {
                        HOperatorSet.SetColor(dump_windowhandle, "blue");
                        HOperatorSet.DispCircle(dump_windowhandle, circle_row, circle_column, circle_radius);
                    }
                }
                else
                {
                    HOperatorSet.GetImageSize(Reduce_img, out originwidth, out originheight);

                    HOperatorSet.SmallestCircle(afine_roi, out roi_row, out roi_column, out roi_radius1);
                    roi_radius2 = roi_radius1 + FitCirclePara.arc_width;
                    SearchCircleR = roi_radius1 + (roi_radius2 - roi_radius1) / 2;
                    SearchLineWidth = (roi_radius2 - roi_radius1) / 2;

                    ARC_ROI.Dispose();
                    HOperatorSet.GenCircle(out ARC_ROI, roi_row, roi_column, roi_radius2);
                    HOperatorSet.Difference(ARC_ROI, afine_roi, out afine_roi);
                    ARC_ROI.Dispose();

                    for (int i = 0; i <= (360 / FitCirclePara.roi_count - 1); i++)
                    {
                        SearchAngle = FitCirclePara.roi_count * i;
                        SearchLineX = roi_column + SearchCircleR * Math.Cos(SearchAngle * Math.PI / 180);
                        SearchLineY = roi_row + SearchCircleR * Math.Sin(SearchAngle * Math.PI / 180);

                        RECT_ROI.Dispose();
                        HOperatorSet.GenRectangle2ContourXld(out RECT_ROI, SearchLineY, SearchLineX, (FitCirclePara.edge_direction * 180 - SearchAngle) * Math.PI / 180, SearchLineWidth, FitCirclePara.roi_width);
                        HOperatorSet.GenMeasureRectangle2(SearchLineY, SearchLineX, (FitCirclePara.edge_direction * 180 - SearchAngle) * Math.PI / 180, SearchLineWidth, FitCirclePara.roi_width, originwidth, originheight, "bilinear", out EdgeMeasureHandle);

                        HOperatorSet.MeasurePos(Reduce_img, EdgeMeasureHandle, FitCirclePara.edge_sigma, FitCirclePara.edge_threshold, edge_transition, "first", out EdgeRow, out EdgeColumn, out EdgeAmplitude, out EdgeDistance);
                        HOperatorSet.CloseMeasure(EdgeMeasureHandle);

                        if (FitCirclePara.display_cross == 1 || !RunMode)
                        {
                            //显示每一段的ROI
                            HOperatorSet.SetColor(WindowHandle, "yellow");
                            HOperatorSet.SetDraw(WindowHandle, "margin");
                            HOperatorSet.DispObj(RECT_ROI, WindowHandle);

                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.DispCross(WindowHandle, EdgeRow, EdgeColumn, 5, 0);
                        }

                        if (b_save_identification)
                        {
                            HOperatorSet.SetColor(dump_windowhandle, "yellow");
                            HOperatorSet.SetDraw(dump_windowhandle, "margin");
                            HOperatorSet.DispObj(RECT_ROI, dump_windowhandle);
                            HOperatorSet.SetColor(dump_windowhandle, "green");
                            HOperatorSet.DispCross(dump_windowhandle, EdgeRow, EdgeColumn, 5, 0);
                        }

                        if (EdgeRow.Length > 0 && EdgeColumn.Length > 0)  //edge detect
                        {
                            Trend_PointY[Count] = EdgeRow[0];
                            Trend_PointX[Count] = EdgeColumn[0];
                            Count = Count + 1;
                        }
                    }

                    if (Count > 3)
                    {
                        HOperatorSet.TupleFirstN(Trend_PointX, Count - 1, out Trend_PointX);
                        HOperatorSet.TupleFirstN(Trend_PointY, Count - 1, out Trend_PointY);

                        fit_circle_region.Dispose();
                        HOperatorSet.GenContourPolygonXld(out fit_circle_region, Trend_PointY, Trend_PointX);
                        HOperatorSet.FitCircleContourXld(fit_circle_region, "ahuber", -1, 0, 0, 3, 2, out circle_row, out circle_column, out circle_radius, out circle_startphi, out circle_endphi, out circle_point);
                        fit_circle_region.Dispose();

                        FitCirclePara.out_point_x = Convert.ToDouble((circle_column.ToDArr()[0]).ToString("0.000"));
                        FitCirclePara.out_point_y = Convert.ToDouble((circle_row.ToDArr()[0]).ToString("0.000"));
                        FitCirclePara.out_radius = Convert.ToDouble((circle_radius.ToDArr()[0]).ToString("0.000"));
                        FitCirclePara.out_start_phi = Convert.ToDouble((circle_startphi.ToDArr()[0]).ToString("0.000"));
                        FitCirclePara.out_end_phi = Convert.ToDouble((circle_endphi.ToDArr()[0]).ToString("0.000"));

                        //显示拟合直线
                        HOperatorSet.SetColor(WindowHandle, "blue");
                        HOperatorSet.SetLineWidth(WindowHandle, 3);
                        HOperatorSet.DispCircle(WindowHandle, circle_row, circle_column, circle_radius);
                        if (b_save_identification)
                        {
                            HOperatorSet.SetColor(dump_windowhandle, "blue");
                            HOperatorSet.DispCircle(dump_windowhandle, circle_row, circle_column, circle_radius);
                        }

                        //需要校准
                        FitCirclePara.out_radius = FitCirclePara.out_radius * x_scale_data * 2 + FitCirclePara.fitcircle_radius_offset;

                    }
                }

                RECT_ROI.Dispose();
                Reduce_img.Dispose();

                //公差判定
                if (FitCirclePara.out_radius > FitCirclePara.fitcircle_radius_upper || FitCirclePara.out_radius < FitCirclePara.fitcircle_radius_lower || (circle_row.ToDArr()[0] == 0 && circle_column.ToDArr()[0] == 0))
                {
                    //NG
                    HOperatorSet.SetColor(WindowHandle, "red");
                    if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");
                    results = false;
                }

                //显示坐标点
                HOperatorSet.DispCross(WindowHandle, circle_row, circle_column, 50, 0);
                HOperatorSet.DispCircle(WindowHandle, circle_row, circle_column, circle_radius);

                HOperatorSet.SetLineWidth(WindowHandle, 1);
                if (results) HOperatorSet.SetColor(WindowHandle, "green");

                if (FitCirclePara.display_roi==1)
                {
                    HOperatorSet.DispObj(afine_roi, WindowHandle);
                    if (b_save_identification)
                    {
                        if (results) HOperatorSet.SetColor(dump_windowhandle, "green");
                        HOperatorSet.DispObj(afine_roi, dump_windowhandle);

                    }
                }


                display_win_imformation(afine_roi, WindowHandle, camera, FitCirclePara.win_describe+ FitCirclePara.out_radius.ToString("0.000"), results);

                //运行模式
                if (RunMode)
                {
                    local_fitcircle_parameter[camera].auto_run_detect_data_out.out_point_x[WinNO] = FitCirclePara.out_point_x;
                    local_fitcircle_parameter[camera].auto_run_detect_data_out.out_point_y[WinNO] = FitCirclePara.out_point_y;

                    display_win_imformation(afine_roi, WindowHandle, camera, FitCirclePara.win_describe, results);

                    //需要输出
                    if (FitCirclePara.out_center_apply == 1 || FitCirclePara.out_deviation_center_apply == 1)
                    {
                        if (scale_algorithm == 1)   //是9点标定
                        {
                            FileOP.coor_convert_scale(ref_x, ref_y, ref ref_robot_x, ref ref_robot_y, camera);
                            FileOP.coor_convert_scale(FitCirclePara.out_point_x, FitCirclePara.out_point_y, ref actual_x, ref actual_y, camera);

                            deviation_x = actual_x - ref_robot_x;
                            deviation_y = actual_y - ref_robot_y;
                        }
                        else
                        {
                            actual_x = FitCirclePara.out_point_x;
                            actual_y = FitCirclePara.out_point_y;

                            ref_robot_x = ref_x;
                            ref_robot_y = ref_y;

                            deviation_x = (actual_x - ref_robot_x) * x_scale_data;
                            deviation_y = (actual_y - ref_robot_y) * y_scale_data;
                        }

                        //输出坐标信息
                        if (FitCirclePara.out_center_apply == 1)
                        {
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_pixel_x = FitCirclePara.out_point_x * x_scale_data;
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_pixel_y = FitCirclePara.out_point_y * y_scale_data;
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_ref_pixel_x = ref_x * x_scale_data;
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_ref_pixel_y = ref_y * y_scale_data;

                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_actual_x = actual_x;
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_actual_y = actual_y;

                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_ref_actual_x = ref_robot_x;
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_ref_actual_y = ref_robot_y;
                        }
                        if (FitCirclePara.out_deviation_center_apply == 1)
                        {
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_actual_x = deviation_x;
                            GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_actual_y = deviation_y;

                            s_deviation_data = ",D_X:" + deviation_x.ToString("0.000") + ",D_Y:" + deviation_y.ToString("0.000");
                        }
                    }

                    if (FitCirclePara.out_radius_apply == 1)
                    {
                        GlobalVariables.tools_points_out[camera, FitCirclePara.data_out_memery].data_out_actual_dist = FitCirclePara.out_radius;
                    }

                    if (ListViewHandle != null)
                    {
                        string dispflag = "OK";
                        if (!results) dispflag = "NG";

                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "拟合圆心";
                        DATA.SubItems.Add("相机" + (camera + 1).ToString());
                        DATA.SubItems.Add("窗口" + WinNO.ToString());
                        DATA.SubItems.Add("X:" + FitCirclePara.out_point_x.ToString("#0.000") + ",Y:" + FitCirclePara.out_point_y.ToString("#0.000") + ",直径:" + (FitCirclePara.out_radius).ToString("#0.000") + s_deviation_data);
                        DATA.SubItems.Add(dispflag);
                        ListViewHandle.Items.Add(DATA);

                        if (!results) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }

                }

            }
            catch (System.Exception ex)
            {
                results = false;

                if (ListViewHandle != null)
                {
                    ListViewItem DATA = new ListViewItem();
                    DATA.Text = "拟合圆心";
                    DATA.SubItems.Add("相机" + (camera + 1).ToString());
                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                    DATA.SubItems.Add("未检测到数据!");
                    DATA.SubItems.Add("NG");
                    ListViewHandle.Items.Add(DATA);

                    ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                }

            }

            return results;
        }

        private int get_multiple_match(int camera, int regedit, int coordinate_select)
        {
            if (TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.match_count[coordinate_select] == 0) return 0;
            return TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.match_count[coordinate_select];

        }

        private void get_multiple_hom2d(ref HTuple hom2d, ref HTuple hom2d_nagation, int camera, int regedit, int coordinate_select, int hom2d_select)
        {
            hom2d = TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D[coordinate_select];
            hom2d_nagation = TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D_Nagation[coordinate_select];

        }

        public bool fit_circle_detect(HObject[] OriginImage, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, int b_export_data, int camera, int regedit_id, string WindowName, bool RunMode, bool multiple_mode)
        {
            bool FitCircleflag = true;

            try
            {

                FitCircleMeasureParameter parameter = new FitCircleMeasureParameter();

                HObject ROI, affine_roi;
                HTuple hom2d, hom2d_nagation, run_px, run_py;
                bool b_affine_roi;
                int excute_count, match_count;

                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out ROI);
                hom2d = hom2d_nagation = run_px = run_py = null;

                try
                {
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    int WinNO = Convert.ToInt16(WindowName);

                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\" + WindowName + "\\";
                    string FileName = "FitCircleROI.reg";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        if (RunMode) read_parameter(0, camera, regedit_id, WinNO);

                        //首先读取ROI
                        ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, false);

                        parameter = local_fitcircle_parameter[camera];

                        //初始化
                        excute_count = 1;
                        b_affine_roi = false;

                        if (RunMode && parameter.coordinate > 0)
                        {
                            if (!multiple_mode)  //多模板匹配方式，则只需要执行一次
                            {
                                b_affine_roi = true;
                            }
                            else
                            {
                                //根据找到的跟踪数量执行对应的检测流程
                                match_count = get_multiple_match(camera, regedit_id, parameter.coordinate - 1);
                                if (match_count > 0)
                                {
                                    excute_count = match_count;
                                    b_affine_roi = true;
                                }
                            }

                        }

                        for (int i = 0; i < excute_count; i++)
                        {
                            affine_roi.Dispose();
                            if (b_affine_roi)
                            {
                                if (multiple_mode)  //常规方法
                                {
                                    hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);

                                    if (hom2d != null) HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                                    else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                                }
                                else
                                {
                                    get_multiple_hom2d(ref hom2d, ref hom2d_nagation, camera, regedit_id, parameter.coordinate - 1, i);
                                    HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                                }
                            }
                            else
                            {
                                HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                            }

                            if (!excute_fitcircle_detect(OriginImage, affine_roi, WindowHandle, dump_windowhandle, ref parameter, ListViewHandle, b_export_data, camera, regedit_id, WinNO, RunMode))
                            {
                                FitCircleflag = false;
                                excute_results[camera, regedit_id, WinNO, i] = false;
                            }


                        }

                    }

                }
                catch (System.Exception ex)
                {
                    FitCircleflag = false;

                }
            }
            catch (System.Exception ex)
            {
                FitCircleflag = false;
            }

            return FitCircleflag;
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

        public bool run_fitcircle_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, int b_export_data, int camera, int RegeditNO, bool multiple_mode)
        {
            bool results = true;

            try
            {

                List<string> Winlist = new List<string>();
                int WinNO = 0;


                tool_results[camera] = true;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeditName = "Regedit" + (RegeditNO + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeditName + "\\fitcircle_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    if (!fit_circle_detect(run_image, WindowHandle, dump_windowhandle, ListViewHandle, b_export_data, camera, RegeditNO, Winlist[i], true, multiple_mode))
                    {
                        results = tool_results[camera] = false;

                        //如果是单独输出IO的，则需要配置端口NG状态
                        if (local_fitcircle_parameter[camera].io_select != 0) b_io_ng_out[camera, local_fitcircle_parameter[camera].io_select - 1] = true;
                    }

                }
            }
            catch (System.Exception ex)
            {
                results = false;
            }
            if (results) return true;
            else return false;
        }
    }

    public class FitCircleMeasureParameter
    {
        public HObject ROI;

        public int CheckImageProcess { get; set; } = 0;
        public double Mult { get; set; } = 1;
        public double Add { get; set; } = 0;

        public int fit_mode { get; set; } = 0;
        public double xld_alpha { get; set; } = 0;
        public double xld_low { get; set; } = 0;
        public double xld_high { get; set; } = 0;

        public int coordinate { get; set; } = 0;
        public int io_select { get; set; } = 0;
        public string win_describe { get; set; } = "";
        public int color_img_memery { get; set; } = 0;     //彩色图片内存

        public int out_center_apply { get; set; } = 0;
        public int out_deviation_center_apply { get; set; } = 0;
        public int out_radius_apply { get; set; } = 0;

        public int display_cross { get; set; } = 0;
        public int display_roi { get; set; } = 0;
        public int data_out_memery { get; set; } = 0;
        public int arc_width { get; set; } = 10;
        public int roi_width { get; set; } = 10;
        public int roi_count { get; set; } = 10;

        public int edge_sigma { get; set; } = 1;
        public int edge_threshold { get; set; } = 30;
        public int transition { get; set; } = 0;
        public int edge_direction { get; set; } = 0;

        public double fitcircle_radius_lower { get; set; } = 0;
        public double fitcircle_radius_upper { get; set; } = 1000;

        public double fitcircle_radius_offset { get; set; } = 0;

        public int accurate_apply { get; set; } = 0;
        public double accurate_stand { get; set; } = 0;
        public double out_point_x { get; set; } = 0;
        public double out_point_y { get; set; } = 0;
        public double out_radius { get; set; } = 0;
        public double out_start_phi { get; set; } = 0;
        public double out_end_phi { get; set; } = 0;

        public FitCircleMeasureParameter_Run_Out auto_run_detect_data_out = new FitCircleMeasureParameter_Run_Out();

    };
    public class FitCircleMeasureParameter_Run_Out
    {
        public double[] out_point_x = new double[Memery_Operate.define_win_no];
        public double[] out_point_y = new double[Memery_Operate.define_win_no];
        public double[] out_radius = new double[Memery_Operate.define_win_no];
        public double[] out_start_phi = new double[Memery_Operate.define_win_no];
        public double[] out_end_phi = new double[Memery_Operate.define_win_no];
    };
}
