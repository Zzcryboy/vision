using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using vision.Service;
using vision.Utils;

namespace vision
{
    class Area_Measure
    {
        private static Area_Measure _instance = null;
        public static Area_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Area_Measure();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;
        public bool[] tool_results = new bool[Memery_Operate.define_camera_no]; //存放结果
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        //创建局部变量参数信息
        public AreaMeasureParameter[] local_area_parameter = new AreaMeasureParameter[Memery_Operate.define_camera_no];


        FileOperate FileOP = new FileOperate();

        public void _init(int program)
        {
            try
            {
                b_init = true;

                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_area_parameter[i] = new AreaMeasureParameter();
                    local_area_parameter[i].auto_run_detect_data_out = new AreaMeasure_Run_Out();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.area_parameter[i, j, k] = new Memery_Operate.AreaMeasureParameter();
                        }
                    }

                }

                List<string> cam_list = new List<string>();
                List<string> regedit_list = new List<string>();
                List<string> win_list = new List<string>();
                HObject _object;
                int cam_no, regedit_no, win_no;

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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\area_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\area_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                read_area_region(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                ReadPara(program, cam_no, regedit_no, win_no);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\";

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

        //
        public void load_win_roi(int camera, int regedit_id, string currrent_win, ref ComboBox ComboBoxHandle)
        {
            try
            {
                List<string> winname = new List<string>();
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNO = Convert.ToInt32(currrent_win);
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\";

                FileOP.GetWindowName(FilePath, ref winname);

                ComboBoxHandle.Items.Clear();
                ComboBoxHandle.Items.Add("none");

                for (int i = 0; i < winname.Count; i++)
                {
                    if (Convert.ToInt16(winname[i]) < WinNO) ComboBoxHandle.Items.Add(winname[i]);

                }
                if (ComboBoxHandle.Items.Count > 0) ComboBoxHandle.SelectedIndex = 0;
            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

        }

        public void SaveROI(HObject AreaROI, int camera, int regedit_id, int WinNO)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "AreaROI.reg";
                HOperatorSet.WriteRegion(AreaROI, FilePath + FileName);

                HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
            }
            catch (System.Exception ex)
            {

            }


        }
        public void ReadROI(ref HObject AreaROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNo, bool OpenDisplay)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinNo.ToString() + "\\";
                string FileName = "AreaROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out AreaROI);
                    AreaROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out AreaROI, FilePath + FileName);

                        if (b_init)
                        {
                            if (Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].ROI);
                            Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].ROI.Dispose();
                            HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].ROI, out AreaROI, 1, -1);
                    }
                    if (OpenDisplay)
                    {
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetLineWidth(WindowHandle, 1);
                        HOperatorSet.DispObj(AreaROI, WindowHandle);
                    }
                }

            }
            catch (HOperatorException exception)
            {
                //MessageBox.Show(exception.Message, "HALCON Error #" + exception.GetErrorNumber());
            }
        }

        public void write_roi_xlm(int camera, int regedit_id, int WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinName.ToString() + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinName + "\\";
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

        public void save_area_region(HObject region, int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "region.reg";
                HOperatorSet.WriteRegion(region, FilePath + FileName);

                HOperatorSet.CopyObj(region, out Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].region, 1, -1);
            }
            catch (System.Exception ex)
            {

            }


        }

        public void read_area_region(ref HObject region, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNo, bool OpenDisplay)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinNo.ToString() + "\\";
                string FileName = "region.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out region);
                    region.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out region, FilePath + FileName);

                        if (b_init)
                        {
                            if (Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].region == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].region);
                            Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].region.Dispose();
                            HOperatorSet.CopyObj(region, out Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].region, 1, -1);

                            HOperatorSet.CopyObj(region, out Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].region, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].region, out region, 1, -1);
                    }

                    if (OpenDisplay)
                    {
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetLineWidth(WindowHandle, 1);
                        HOperatorSet.DispObj(region, WindowHandle);
                    }
                }

            }
            catch (HOperatorException exception)
            {
                //MessageBox.Show(exception.Message, "HALCON Error #" + exception.GetErrorNumber());
            }
        }
        public void SavePara(int camera, int regedit_id, int WinNo)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinNo.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].color_img_memery);
                XElement area_input_roi_select = new XElement("area_input_roi_select", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_input_roi_select);
                XElement display_mode = new XElement("display_mode", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].display_mode);
                XElement center_points_out_apply = new XElement("center_points_out_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].center_points_out_apply);
                XElement center_points_deviation_out_apply = new XElement("center_points_deviation_out_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].center_points_deviation_out_apply);
                XElement data_out_memery = new XElement("data_out_memery", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].data_out_memery);
                XElement area_fill_apply = new XElement("area_fill_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_fill_apply);
                XElement area_mode = new XElement("area_mode", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_mode);
                XElement area_mark_apply = new XElement("area_mark_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_mark_apply);
                XElement threshold_lower = new XElement("threshold_lower", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].threshold_lower);
                XElement threshold_upper = new XElement("threshold_upper", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].threshold_upper);
                XElement select_area_apply = new XElement("select_area_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_area_apply);
                XElement select_area_min = new XElement("select_area_min", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_area_min);
                XElement select_area_max = new XElement("select_area_max", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_area_max);
                XElement select_width_apply = new XElement("select_width_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_width_apply);
                XElement select_width_min = new XElement("select_width_min", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_width_min);
                XElement select_width_max = new XElement("select_width_max", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_width_max);
                XElement select_height_apply = new XElement("select_height_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_height_apply);
                XElement select_height_min = new XElement("select_height_min", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_height_min);
                XElement select_height_max = new XElement("select_height_max", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].select_height_max);
                XElement open_area_apply = new XElement("open_area_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_area_apply);
                XElement open_area_width = new XElement("open_area_width", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_area_width);
                XElement open_area_height = new XElement("open_area_height", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_area_height);
                XElement close_area_apply = new XElement("close_area_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_area_apply);
                XElement close_area_width = new XElement("close_area_width", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_area_width);
                XElement close_area_height = new XElement("close_area_height", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_area_height);
                XElement area_judge_apply = new XElement("area_judge_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_judge_apply);
                XElement area_detect_lower = new XElement("area_detect_lower", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_detect_lower);
                XElement area_detect_upper = new XElement("area_detect_upper", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_detect_upper);
                XElement count_judge_apply = new XElement("count_judge_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].count_judge_apply);
                XElement count_detect_lower = new XElement("count_detect_lower", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].count_detect_lower);
                XElement count_detect_upper = new XElement("count_detect_upper", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].count_detect_upper);
                XElement center_calculate_apply = new XElement("center_calculate_apply", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].center_calculate_apply);
                XElement area_dist_min_lower = new XElement("area_dist_min_lower", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_dist_min_lower);
                XElement area_dist_min_upper = new XElement("area_dist_min_upper", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_dist_min_upper);
                XElement area_dist_max_lower = new XElement("area_dist_max_lower", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_dist_max_lower);
                XElement area_dist_max_upper = new XElement("area_dist_max_upper", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_dist_max_upper);

                XElement threshold_lower_scope = new XElement("threshold_lower_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].threshold_lower_scope);
                XElement threshold_upper_scope = new XElement("threshold_upper_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].threshold_upper_scope);
                XElement open_apply_scope = new XElement("open_apply_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_apply_scope);
                XElement open_width_scope = new XElement("open_width_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_width_scope);
                XElement open_height_scope = new XElement("open_height_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_height_scope);
                XElement close_apply_scope = new XElement("close_apply_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_apply_scope);
                XElement close_width_scope = new XElement("close_width_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_width_scope);
                XElement close_height_scope = new XElement("close_height_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_height_scope);
                XElement open_radius_apply_scope = new XElement("open_radius_apply_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_radius_apply_scope);
                XElement open_radius_width_scope = new XElement("open_radius_width_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].open_radius_width_scope);
                XElement close_radius_apply_scope = new XElement("close_radius_apply_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_radius_apply_scope);
                XElement close_radius_width_scope = new XElement("close_radius_width_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].close_radius_width_scope);
                XElement area_select_apply_scope = new XElement("area_select_apply_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_select_apply_scope);
                XElement area_select_min_scope = new XElement("area_select_min_scope", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_select_min_scope);
                XElement area_contract = new XElement("area_contract", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].area_contract);

                //保存输出数据
                XElement root_out = new XElement("out_put");
                XElement root_px = new XElement("px_array");
                int i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].array_point_x)
                {
                    i_count++;
                    XElement column_data = new XElement("px" + i_count.ToString(), item);
                    root_px.Add(column_data);
                }
                root_out.Add(root_px);

                XElement root_py = new XElement("py_array");
                i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].array_point_y)
                {
                    i_count++;
                    XElement column_data = new XElement("py" + i_count.ToString(), item);
                    root_py.Add(column_data);
                }
                root_out.Add(root_py);

                XElement root_area = new XElement("area_array");
                i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].array_area)
                {
                    i_count++;
                    XElement column_data = new XElement("area" + i_count.ToString(), item);
                    root_area.Add(column_data);
                }
                root_out.Add(root_area);

                XElement out_area = new XElement("out_area", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].out_area);
                XElement out_count = new XElement("out_count", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].out_count);
                XElement out_center_x = new XElement("out_center_x", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].out_center_x);
                XElement out_center_y = new XElement("out_center_y", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].out_center_y);
                XElement area_dist_min = new XElement("area_dist_min", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].out_area_dist_min);
                XElement area_dist_max = new XElement("area_dist_max", Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNo].out_area_dist_max);
                root_out.Add(out_area);
                root_out.Add(out_count);
                root_out.Add(out_center_x);
                root_out.Add(out_center_y);
                root_out.Add(area_dist_min);
                root_out.Add(area_dist_max);


                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(area_input_roi_select);
                root_xel.Add(display_mode);
                root_xel.Add(center_points_out_apply);
                root_xel.Add(center_points_deviation_out_apply);
                root_xel.Add(data_out_memery);
                root_xel.Add(area_fill_apply);
                root_xel.Add(area_mode);
                root_xel.Add(area_mark_apply);
                root_xel.Add(threshold_lower);
                root_xel.Add(threshold_upper);
                root_xel.Add(select_area_apply);
                root_xel.Add(select_area_min);
                root_xel.Add(select_area_max);
                root_xel.Add(select_width_apply);
                root_xel.Add(select_width_min);
                root_xel.Add(select_width_max);
                root_xel.Add(select_height_apply);
                root_xel.Add(select_height_min);
                root_xel.Add(select_height_max);
                root_xel.Add(open_area_apply);
                root_xel.Add(open_area_width);
                root_xel.Add(open_area_height);
                root_xel.Add(close_area_apply);
                root_xel.Add(close_area_width);
                root_xel.Add(close_area_height);
                root_xel.Add(area_judge_apply);
                root_xel.Add(area_detect_lower);
                root_xel.Add(area_detect_upper);
                root_xel.Add(count_judge_apply);
                root_xel.Add(count_detect_lower);
                root_xel.Add(count_detect_upper);
                root_xel.Add(center_calculate_apply);
                root_xel.Add(area_dist_min_lower);
                root_xel.Add(area_dist_min_upper);
                root_xel.Add(area_dist_max_lower);
                root_xel.Add(area_dist_max_upper);

                root_xel.Add(threshold_lower_scope);
                root_xel.Add(threshold_upper_scope);
                root_xel.Add(open_apply_scope);
                root_xel.Add(open_width_scope);
                root_xel.Add(open_height_scope);
                root_xel.Add(close_apply_scope);
                root_xel.Add(close_width_scope);
                root_xel.Add(close_height_scope);
                root_xel.Add(open_radius_apply_scope);
                root_xel.Add(open_radius_width_scope);
                root_xel.Add(close_radius_apply_scope);
                root_xel.Add(close_radius_width_scope);
                root_xel.Add(area_select_apply_scope);
                root_xel.Add(area_select_min_scope);
                root_xel.Add(area_contract);

                root_xel.Add(root_out);

                XDoc.Add(root_xel);

                string FileName = "AreaPara.xml";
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
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "AreaPara.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("area_input_roi_select") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_input_roi_select = root_xele.Element("area_input_roi_select").Value.ToString();
                        if (root_xele.Element("display_mode") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].display_mode = Convert.ToInt16(root_xele.Element("display_mode").Value);
                        if (root_xele.Element("center_points_out_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].center_points_out_apply = Convert.ToInt16(root_xele.Element("center_points_out_apply").Value);
                        if (root_xele.Element("center_points_deviation_out_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].center_points_deviation_out_apply = Convert.ToInt16(root_xele.Element("center_points_deviation_out_apply").Value);
                        if (root_xele.Element("data_out_memery") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].data_out_memery = Convert.ToInt16(root_xele.Element("data_out_memery").Value);
                        if (root_xele.Element("area_fill_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_fill_apply = Convert.ToInt16(root_xele.Element("area_fill_apply").Value);
                        if (root_xele.Element("area_mode") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_mode = Convert.ToInt16(root_xele.Element("area_mode").Value);
                        if (root_xele.Element("area_mark_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_mark_apply = Convert.ToInt16(root_xele.Element("area_mark_apply").Value);
                        if (root_xele.Element("threshold_lower") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_lower = Convert.ToInt16(root_xele.Element("threshold_lower").Value);
                        if (root_xele.Element("threshold_upper") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_upper = Convert.ToInt16(root_xele.Element("threshold_upper").Value);
                        if (root_xele.Element("select_area_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_area_apply = Convert.ToInt16(root_xele.Element("select_area_apply").Value);
                        if (root_xele.Element("select_area_min") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_area_min = Convert.ToDouble(root_xele.Element("select_area_min").Value);
                        if (root_xele.Element("select_area_max") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_area_max = Convert.ToDouble(root_xele.Element("select_area_max").Value);
                        if (root_xele.Element("select_width_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_width_apply = Convert.ToInt16(root_xele.Element("select_width_apply").Value);
                        if (root_xele.Element("select_width_min") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_width_min = Convert.ToDouble(root_xele.Element("select_width_min").Value);
                        if (root_xele.Element("select_width_max") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_width_max = Convert.ToDouble(root_xele.Element("select_width_max").Value);
                        if (root_xele.Element("select_height_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_height_apply = Convert.ToInt16(root_xele.Element("select_height_apply").Value);
                        if (root_xele.Element("select_height_min") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_height_min = Convert.ToDouble(root_xele.Element("select_height_min").Value);
                        if (root_xele.Element("select_height_max") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_height_max = Convert.ToDouble(root_xele.Element("select_height_max").Value);
                        if (root_xele.Element("open_area_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_area_apply = Convert.ToInt16(root_xele.Element("open_area_apply").Value);
                        if (root_xele.Element("open_area_width") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_area_width = Convert.ToDouble(root_xele.Element("open_area_width").Value);
                        if (root_xele.Element("open_area_height") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_area_height = Convert.ToDouble(root_xele.Element("open_area_height").Value);
                        if (root_xele.Element("close_area_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_area_apply = Convert.ToInt16(root_xele.Element("close_area_apply").Value);
                        if (root_xele.Element("close_area_width") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_area_width = Convert.ToDouble(root_xele.Element("close_area_width").Value);
                        if (root_xele.Element("close_area_height") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_area_height = Convert.ToDouble(root_xele.Element("close_area_height").Value);
                        if (root_xele.Element("area_judge_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_judge_apply = Convert.ToInt16(root_xele.Element("area_judge_apply").Value);
                        if (root_xele.Element("area_detect_lower") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_detect_lower = Convert.ToDouble(root_xele.Element("area_detect_lower").Value);
                        if (root_xele.Element("area_detect_upper") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_detect_upper = Convert.ToDouble(root_xele.Element("area_detect_upper").Value);
                        if (root_xele.Element("count_judge_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].count_judge_apply = Convert.ToInt16(root_xele.Element("count_judge_apply").Value);
                        if (root_xele.Element("count_detect_lower") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].count_detect_lower = Convert.ToInt32(root_xele.Element("count_detect_lower").Value);
                        if (root_xele.Element("count_detect_upper") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].count_detect_upper = Convert.ToInt32(root_xele.Element("count_detect_upper").Value);
                        if (root_xele.Element("center_calculate_apply") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].center_calculate_apply = Convert.ToInt16(root_xele.Element("center_calculate_apply").Value);
                        if (root_xele.Element("area_dist_min_lower") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_min_lower = Convert.ToDouble(root_xele.Element("area_dist_min_lower").Value);
                        if (root_xele.Element("area_dist_min_upper") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_min_upper = Convert.ToDouble(root_xele.Element("area_dist_min_upper").Value);
                        if (root_xele.Element("area_dist_max_lower") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_max_lower = Convert.ToDouble(root_xele.Element("area_dist_max_lower").Value);
                        if (root_xele.Element("area_dist_max_upper") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_max_upper = Convert.ToDouble(root_xele.Element("area_dist_max_upper").Value);

                        if (root_xele.Element("threshold_lower_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_lower_scope = Convert.ToInt32(root_xele.Element("threshold_lower_scope").Value);
                        if (root_xele.Element("threshold_upper_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_upper_scope = Convert.ToInt32(root_xele.Element("threshold_upper_scope").Value);
                        if (root_xele.Element("open_apply_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_apply_scope = Convert.ToInt32(root_xele.Element("open_apply_scope").Value);
                        if (root_xele.Element("open_width_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_width_scope = Convert.ToInt32(root_xele.Element("open_width_scope").Value);
                        if (root_xele.Element("open_height_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_height_scope = Convert.ToInt32(root_xele.Element("open_height_scope").Value);
                        if (root_xele.Element("close_apply_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_apply_scope = Convert.ToInt32(root_xele.Element("close_apply_scope").Value);
                        if (root_xele.Element("close_width_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_width_scope = Convert.ToInt32(root_xele.Element("close_width_scope").Value);
                        if (root_xele.Element("close_height_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_height_scope = Convert.ToInt32(root_xele.Element("close_height_scope").Value);
                        if (root_xele.Element("open_radius_apply_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_radius_apply_scope = Convert.ToInt32(root_xele.Element("open_radius_apply_scope").Value);
                        if (root_xele.Element("open_radius_width_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_radius_width_scope = Convert.ToInt32(root_xele.Element("open_radius_width_scope").Value);
                        if (root_xele.Element("close_radius_apply_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_radius_apply_scope = Convert.ToInt32(root_xele.Element("close_radius_apply_scope").Value);
                        if (root_xele.Element("close_radius_width_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_radius_width_scope = Convert.ToInt32(root_xele.Element("close_radius_width_scope").Value);
                        if (root_xele.Element("area_select_apply_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_select_apply_scope = Convert.ToInt32(root_xele.Element("area_select_apply_scope").Value);
                        if (root_xele.Element("area_select_min_scope") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_select_min_scope = Convert.ToInt32(root_xele.Element("area_select_min_scope").Value);
                        if (root_xele.Element("area_contract") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_contract = Convert.ToInt32(root_xele.Element("area_contract").Value);
                        var root_out_put = from n in root_xele.Elements("out_put") select n;
                        var px_array = (from n in root_out_put.Elements("px_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in px_array) { Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_x.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }
                        var py_array = (from n in root_out_put.Elements("py_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in py_array) { Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_y.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }
                        var area_array = (from n in root_out_put.Elements("area_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in area_array) { Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_area.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }

                        if (root_xele.Element("out_put").Element("out_area") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_area = Convert.ToDouble(root_xele.Element("out_put").Element("out_area").Value);
                        if (root_xele.Element("out_put").Element("out_count") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_count = Convert.ToInt32(root_xele.Element("out_put").Element("out_count").Value);
                        if (root_xele.Element("out_put").Element("out_center_x") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_center_x = Convert.ToDouble(root_xele.Element("out_put").Element("out_center_x").Value);
                        if (root_xele.Element("out_put").Element("out_center_y") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_center_y = Convert.ToDouble(root_xele.Element("out_put").Element("out_center_y").Value);
                        if (root_xele.Element("out_put").Element("area_dist_min") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_area_dist_min = Convert.ToDouble(root_xele.Element("out_put").Element("area_dist_min").Value);
                        if (root_xele.Element("out_put").Element("area_dist_max") != null) Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_area_dist_max = Convert.ToDouble(root_xele.Element("out_put").Element("area_dist_max").Value);
                    }
                }

                local_area_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_area_parameter[camera].Mult = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].Mult;
                local_area_parameter[camera].Add = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].Add;
                local_area_parameter[camera].coordinate = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].coordinate;
                local_area_parameter[camera].io_select = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].io_select;
                local_area_parameter[camera].win_describe = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].win_describe;
                local_area_parameter[camera].color_img_memery = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_area_parameter[camera].area_input_roi_select = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_input_roi_select;
                local_area_parameter[camera].display_mode = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].display_mode;
                local_area_parameter[camera].center_points_out_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].center_points_out_apply;
                local_area_parameter[camera].center_points_deviation_out_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].center_points_deviation_out_apply;
                local_area_parameter[camera].data_out_memery = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].data_out_memery;
                local_area_parameter[camera].area_fill_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_fill_apply;
                local_area_parameter[camera].area_mode = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_mode;
                local_area_parameter[camera].area_mark_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_mark_apply;
                local_area_parameter[camera].threshold_lower = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_lower;
                local_area_parameter[camera].threshold_upper = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_upper;
                local_area_parameter[camera].select_area_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_area_apply;
                local_area_parameter[camera].select_area_min = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_area_min;
                local_area_parameter[camera].select_area_max = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_area_max;
                local_area_parameter[camera].select_width_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_width_apply;
                local_area_parameter[camera].select_width_min = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_width_min;
                local_area_parameter[camera].select_width_max = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_width_max;
                local_area_parameter[camera].select_height_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_height_apply;
                local_area_parameter[camera].select_height_min = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_height_min;
                local_area_parameter[camera].select_height_max = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].select_height_max;
                local_area_parameter[camera].open_area_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_area_apply;
                local_area_parameter[camera].open_area_width = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_area_width;
                local_area_parameter[camera].open_area_height = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_area_height;
                local_area_parameter[camera].close_area_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_area_apply;
                local_area_parameter[camera].close_area_width = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_area_width;
                local_area_parameter[camera].close_area_height = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_area_height;
                local_area_parameter[camera].area_judge_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_judge_apply;
                local_area_parameter[camera].area_detect_lower = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_detect_lower;
                local_area_parameter[camera].area_detect_upper = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_detect_upper;
                local_area_parameter[camera].count_judge_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].count_judge_apply;
                local_area_parameter[camera].count_detect_lower = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].count_detect_lower;
                local_area_parameter[camera].count_detect_upper = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].count_detect_upper;
                local_area_parameter[camera].center_calculate_apply = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].center_calculate_apply;
                local_area_parameter[camera].area_dist_min_lower = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_min_lower;
                local_area_parameter[camera].area_dist_min_upper = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_min_upper;
                local_area_parameter[camera].area_dist_max_lower = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_max_lower;
                local_area_parameter[camera].area_dist_max_upper = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_dist_max_upper;

                local_area_parameter[camera].threshold_lower_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_lower_scope;
                local_area_parameter[camera].threshold_upper_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].threshold_upper_scope;
                local_area_parameter[camera].open_apply_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_apply_scope;
                local_area_parameter[camera].open_width_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_width_scope;
                local_area_parameter[camera].open_height_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_height_scope;
                local_area_parameter[camera].close_apply_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_apply_scope;
                local_area_parameter[camera].close_width_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_width_scope;
                local_area_parameter[camera].close_height_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_height_scope;
                local_area_parameter[camera].open_radius_apply_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_radius_apply_scope;
                local_area_parameter[camera].open_radius_width_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].open_radius_width_scope;
                local_area_parameter[camera].close_radius_apply_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_radius_apply_scope;
                local_area_parameter[camera].close_radius_width_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].close_radius_width_scope;
                local_area_parameter[camera].area_select_apply_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_select_apply_scope;
                local_area_parameter[camera].area_select_min_scope = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_select_min_scope;
                local_area_parameter[camera].area_contract = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].area_contract;

                local_area_parameter[camera].detect_point_x = Data_Operate.GetInstance.Clone(Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_x);
                local_area_parameter[camera].detect_point_y = Data_Operate.GetInstance.Clone(Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_y);
                local_area_parameter[camera].out_area = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_area;
                local_area_parameter[camera].out_count = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_count;
                local_area_parameter[camera].out_center_x = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_center_x;
                local_area_parameter[camera].out_center_y = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_center_y;
                local_area_parameter[camera].out_area_dist_min = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_area_dist_min;
                local_area_parameter[camera].out_area_dist_max = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].out_area_dist_max;
            }
            catch (HOperatorException exception)
            {

            }
        }

        private bool get_cross_point(HTuple WindowHandle, HObject region, out HTuple modular_px, out HTuple modular_py)
        {
            HOperatorSet.TupleGenConst(4, 0, out modular_px);
            HOperatorSet.TupleGenConst(4, 0, out modular_py);

            try
            {
                HObject rect, cross1, cross2, cross3, cross4;
                HTuple row, column, row1, column1, phi, length1, length2, t_sort;
                HTuple t_sin, t_cos, cross_x, cross_y, point_x, point_y, temp_px, temp_py;


                row = column = row1 = column1 = phi = length1 = length2 = t_sort = null;
                t_sin = t_cos = cross_x = cross_y = point_x = point_y = temp_px = temp_py = null;

                HOperatorSet.GenEmptyObj(out rect);
                HOperatorSet.GenEmptyObj(out cross1);
                HOperatorSet.GenEmptyObj(out cross2);
                HOperatorSet.GenEmptyObj(out cross3);
                HOperatorSet.GenEmptyObj(out cross4);

                HOperatorSet.TupleGenConst(4, 0, out cross_x);
                HOperatorSet.TupleGenConst(4, 0, out cross_y);
                HOperatorSet.TupleGenConst(4, 0, out point_x);
                HOperatorSet.TupleGenConst(4, 0, out point_y);
                HOperatorSet.TupleGenConst(2, 0, out temp_px);
                HOperatorSet.TupleGenConst(2, 0, out temp_py);


                //HOperatorSet.SmallestRectangle2(region, out row, out column, out phi, out length1, out length2);
                HOperatorSet.SmallestRectangle1(region, out row, out column, out row1, out column1);

                if (row.TupleLength() != 0)
                {

                    rect.Dispose();
                    //HOperatorSet.GenRectangle2(out rect, row, column, phi, length1, length2);
                    HOperatorSet.GenRectangle1(out rect, row, column, row1, column1);
                    rect.Dispose();
                    //获取4个顶点坐标
                    /*HOperatorSet.TupleSin(phi, out t_sin);
                    HOperatorSet.TupleCos(phi, out t_cos);

                    double RT_X = -length1 * t_cos - length2 * t_sin;
                    double RT_Y = -length1 * t_sin + length2 * t_cos;
                    cross_x[0] = column + RT_X;
                    cross_y[0] = row - RT_Y;

                    double RB_X = length1 * t_cos - length2 * t_sin;
                    double RB_Y = length1 * t_sin + length2 * t_cos;
                    cross_x[1] = column + RB_X;
                    cross_y[1] = row - RB_Y;

                    double LB_X = length1 * t_cos + length2 * t_sin;
                    double LB_Y = length1 * t_sin - length2 * t_cos;
                    cross_x[2] = column + LB_X;
                    cross_y[2] = row - LB_Y;

                    double LT_X = -length1 * t_cos + length2 * t_sin;
                    double LT_Y = -length1 * t_sin - length2 * t_cos;
                    cross_x[3] = column + LT_X;
                    cross_y[3] = row - LT_Y;

                    //坐标排序Y
                    HOperatorSet.TupleSortIndex(cross_y, out t_sort);
                    HOperatorSet.TupleSelect(cross_x, t_sort, out cross_x);
                    HOperatorSet.TupleSelect(cross_y, t_sort, out cross_y);
                    temp_px[0] = cross_x[0];
                    temp_py[0] = cross_y[0];
                    temp_px[1] = cross_x[1];
                    temp_py[1] = cross_y[1];

                    //坐标排序X
                    HOperatorSet.TupleSortIndex(temp_px, out t_sort);
                    HOperatorSet.TupleSelect(temp_px, t_sort, out temp_px);
                    HOperatorSet.TupleSelect(temp_py, t_sort, out temp_py);

                    modular_px[0] = temp_px[0];
                    modular_py[0] = temp_py[0];
                    modular_px[1] = temp_px[1];
                    modular_py[1] = temp_py[1];

                    temp_px[0] = cross_x[2];
                    temp_py[0] = cross_y[2];
                    temp_px[1] = cross_x[3];
                    temp_py[1] = cross_y[3];

                    //坐标排序X
                    HOperatorSet.TupleSortIndex(temp_px, out t_sort);
                    HOperatorSet.TupleSelect(temp_px, t_sort, out temp_px);
                    HOperatorSet.TupleSelect(temp_py, t_sort, out temp_py);

                    modular_px[2] = temp_px[0];
                    modular_py[2] = temp_py[0];
                    modular_px[3] = temp_px[1];
                    modular_py[3] = temp_py[1];*/

                    //矩形1模式下，回去4个顶点坐标
                    modular_px[0] = column;
                    modular_py[0] = row;
                    modular_px[1] = column1;
                    modular_py[1] = row;
                    modular_px[2] = column;
                    modular_py[2] = row1;
                    modular_px[3] = column1;
                    modular_py[3] = row1;



                    //HOperatorSet.SetLineWidth(WindowHandle, 1);
                    //HOperatorSet.SetColor(WindowHandle, "blue");
                    //HOperatorSet.SetDraw(WindowHandle, "margin");
                    //HOperatorSet.DispObj(rect, WindowHandle);

                    cross1.Dispose();
                    cross2.Dispose();
                    cross3.Dispose();
                    cross4.Dispose();

                    HOperatorSet.GenCrossContourXld(out cross1, modular_py.TupleSelect(0), modular_px.TupleSelect(0), 30, 0);
                    HOperatorSet.GenCrossContourXld(out cross2, modular_py.TupleSelect(1), modular_px.TupleSelect(1), 30, 0);
                    HOperatorSet.GenCrossContourXld(out cross3, modular_py.TupleSelect(2), modular_px.TupleSelect(2), 30, 0);
                    HOperatorSet.GenCrossContourXld(out cross4, modular_py.TupleSelect(3), modular_px.TupleSelect(3), 30, 0);

                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.DispObj(cross1, WindowHandle);
                    HOperatorSet.DispObj(cross2, WindowHandle);
                    HOperatorSet.DispObj(cross3, WindowHandle);
                    HOperatorSet.DispObj(cross4, WindowHandle);

                    cross1.Dispose();
                    cross2.Dispose();
                    cross3.Dispose();
                    cross4.Dispose();


                    return true;
                }
                else
                {
                    cross1.Dispose();
                    cross2.Dispose();
                    cross3.Dispose();
                    cross4.Dispose();

                    return false;
                }



            }
            catch (System.Exception ex)
            {
                return false;
            }

        }

        private void get_scope_region(HObject image, ref HObject in_region, AreaMeasureParameter AreaPara, bool b_thread)
        {
            try
            {
                if (b_thread)
                {
                    in_region.Dispose();
                    HOperatorSet.Threshold(image, out in_region, AreaPara.threshold_lower_scope, AreaPara.threshold_upper_scope);
                }

                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.FillUp(in_region, out ExpTmpOutVar_0);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
                if (AreaPara.close_apply_scope == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ClosingRectangle1(in_region, out ExpTmpOutVar_0, AreaPara.close_width_scope, AreaPara.close_height_scope);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
                if (AreaPara.close_radius_apply_scope == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ClosingCircle(in_region, out ExpTmpOutVar_0, AreaPara.close_radius_width_scope);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
                if (AreaPara.open_apply_scope == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningRectangle1(in_region, out ExpTmpOutVar_0, AreaPara.open_width_scope, AreaPara.open_height_scope);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
                if (AreaPara.open_radius_apply_scope == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningCircle(in_region, out ExpTmpOutVar_0, AreaPara.open_radius_width_scope);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
                if (AreaPara.area_select_apply_scope == 1 && AreaPara.area_select_min_scope > 0)
                {
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Connection(in_region, out ExpTmpOutVar_0);
                        in_region.Dispose();
                        in_region = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(in_region, out ExpTmpOutVar_0, "area", "and", AreaPara.area_select_min_scope, 9999999999);
                        in_region.Dispose();
                        in_region = ExpTmpOutVar_0;
                    }
                }

            }
            catch (Exception)
            {

            }
        }

        public bool excute_area_detect(HObject[] OriginImage, HObject affine_roi, HTuple WindowHandle, HTuple dump_windowhandle, ref AreaMeasureParameter AreaPara, int camera, int regedit_id, string WinName, ListViewNF ListViewHandle, bool runmode, bool set_mode)
        {
            bool Areaflag = true;

            try
            {
                int WinNO = 0;
                HObject ReduceImage, AreaRegion, AreaRegion2, scale_img, origin_region, area_circle;
                HTuple Area, Row, Column, AreaCount;
                double ref_x, ref_y, actual_x, actual_y, ref_robot_x, ref_robot_y, deviation_x, deviation_y;
                string dispflag, s_clculate_center_dist;

                Area = Row = Column = AreaCount = null;
                ref_x = ref_y = ref_robot_x = ref_robot_y = actual_x = actual_y = deviation_x = deviation_y = 0;
                s_clculate_center_dist = "";

                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out AreaRegion);
                HOperatorSet.GenEmptyObj(out AreaRegion2);
                HOperatorSet.GenEmptyObj(out scale_img);
                HOperatorSet.GenEmptyObj(out origin_region);
                HOperatorSet.GenEmptyObj(out area_circle);

                WinNO = Convert.ToInt16(WinName);

                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[camera].scale_algorithm;
                double scale_x = CameraOperate.GetInstance.camera_attributes[camera].x_scale_data;
                double scale_y = CameraOperate.GetInstance.camera_attributes[camera].y_scale_data;

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_windowhandle != null);

                AreaPara.detect_point_x.Clear();
                AreaPara.detect_point_y.Clear();

                ref_x = AreaPara.out_center_x;
                ref_y = AreaPara.out_center_y;

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetLineWidth(WindowHandle, 1);
                if (b_save_identification)
                {
                    HOperatorSet.SetDraw(dump_windowhandle, "margin");
                    HOperatorSet.SetColor(dump_windowhandle, "green");

                }

                if (runmode)
                {
                    if (local_area_parameter[camera].auto_run_detect_data_out.array_point_x[WinNO] == null) local_area_parameter[camera].auto_run_detect_data_out.array_point_x[WinNO] = new List<double>();
                    if (local_area_parameter[camera].auto_run_detect_data_out.array_point_y[WinNO] == null) local_area_parameter[camera].auto_run_detect_data_out.array_point_y[WinNO] = new List<double>();
                    local_area_parameter[camera].auto_run_detect_data_out.array_point_x[WinNO].Clear();
                    local_area_parameter[camera].auto_run_detect_data_out.array_point_y[WinNO].Clear();
                }

                if (!set_mode)
                {
                    if (AreaPara.area_contract != 0 && AreaPara.area_mode != 4)
                    {
                        if (AreaPara.area_contract > 0)
                        {
                            //外扩
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.DilationRectangle1(affine_roi, out ExpTmpOutVar_0, AreaPara.area_contract, AreaPara.area_contract);
                            affine_roi.Dispose();
                            AreaRegion = ExpTmpOutVar_0;
                        }
                        else
                        {
                            //内缩
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ErosionRectangle1(affine_roi, out ExpTmpOutVar_0, 0 - AreaPara.area_contract, 0 - AreaPara.area_contract);
                            affine_roi.Dispose();
                            affine_roi = ExpTmpOutVar_0;
                        }
                    }
                }

                scale_img.Dispose();
                if (AreaPara.CheckImageProcess == 1) HOperatorSet.ScaleImage(OriginImage[AreaPara.color_img_memery], out scale_img, AreaPara.Mult, AreaPara.Add);
                else HOperatorSet.CopyObj(OriginImage[AreaPara.color_img_memery], out scale_img, 1, -1);

                ReduceImage.Dispose();
                HOperatorSet.ReduceDomain(scale_img, affine_roi, out ReduceImage);

                //面积二值化
                AreaRegion.Dispose();

                switch (AreaPara.area_mode)
                {
                    case 0:  //直接二值化 
                        {
                            HOperatorSet.Threshold(ReduceImage, out AreaRegion, AreaPara.threshold_lower, AreaPara.threshold_upper);
                            break;
                        }
                    case 1: //白色范围抓黑色
                        {
                            HOperatorSet.Threshold(ReduceImage, out AreaRegion, AreaPara.threshold_lower, 255);

                            get_scope_region(ReduceImage, ref AreaRegion, AreaPara, false);

                            //显示检测范围
                            HOperatorSet.SetLineWidth(WindowHandle, 3);
                            HOperatorSet.SetColor(WindowHandle, "yellow");
                            HOperatorSet.SetDraw(WindowHandle, "margin");
                            HOperatorSet.DispObj(AreaRegion, WindowHandle);

                            ReduceImage.Dispose();
                            HOperatorSet.ReduceDomain(scale_img, AreaRegion, out ReduceImage);

                            HOperatorSet.Threshold(ReduceImage, out AreaRegion, 0, AreaPara.threshold_upper);


                            break;
                        }
                    case 2: //黑色范围抓白色
                        {
                            //HOperatorSet.Threshold(ReduceImage, out AreaRegion, 0, AreaPara.threshold_lower);

                            get_scope_region(ReduceImage, ref AreaRegion, AreaPara, true);

                            //显示检测范围
                            HOperatorSet.SetLineWidth(WindowHandle, 3);
                            HOperatorSet.SetColor(WindowHandle, "yellow");
                            HOperatorSet.SetDraw(WindowHandle, "margin");
                            HOperatorSet.DispObj(AreaRegion, WindowHandle);

                            ReduceImage.Dispose();
                            HOperatorSet.ReduceDomain(scale_img, AreaRegion, out ReduceImage);

                            HOperatorSet.Threshold(ReduceImage, out AreaRegion, AreaPara.threshold_upper, 255);
                            break;
                        }
                    case 3: //自动ROI
                        {
                            if (set_mode)
                            {
                                get_scope_region(ReduceImage, ref AreaRegion, AreaPara, true);

                                //保存标准ROI
                                save_area_region(AreaRegion, camera, regedit_id, WinNO);

                                if (AreaPara.area_contract != 0)
                                {
                                    if (AreaPara.area_contract > 0)
                                    {
                                        //外扩
                                        HObject ExpTmpOutVar_0;
                                        HOperatorSet.DilationRectangle1(AreaRegion, out ExpTmpOutVar_0, AreaPara.area_contract, AreaPara.area_contract);
                                        AreaRegion.Dispose();
                                        AreaRegion = ExpTmpOutVar_0;
                                    }
                                    else
                                    {
                                        //内缩
                                        HObject ExpTmpOutVar_0;
                                        HOperatorSet.ErosionRectangle1(AreaRegion, out ExpTmpOutVar_0, 0 - AreaPara.area_contract, 0 - AreaPara.area_contract);
                                        AreaRegion.Dispose();
                                        AreaRegion = ExpTmpOutVar_0;
                                    }
                                }

                                HOperatorSet.SetLineWidth(WindowHandle, 3);
                                HOperatorSet.SetColor(WindowHandle, "yellow");
                                HOperatorSet.SetDraw(WindowHandle, "margin");
                                HOperatorSet.DispObj(AreaRegion, WindowHandle);

                                ReduceImage.Dispose();
                                HOperatorSet.ReduceDomain(scale_img, AreaRegion, out ReduceImage);

                                HOperatorSet.Threshold(ReduceImage, out AreaRegion, AreaPara.threshold_lower, AreaPara.threshold_upper);
                            }
                            else
                            {
                                HOperatorSet.Threshold(ReduceImage, out AreaRegion, AreaPara.threshold_lower, AreaPara.threshold_upper);
                            }

                            break;
                        }
                    case 4: //黑色向外延伸
                        {
                            get_scope_region(ReduceImage, ref AreaRegion, AreaPara, true);

                            //显示检测范围
                            HOperatorSet.SetLineWidth(WindowHandle, 3);
                            HOperatorSet.SetColor(WindowHandle, "yellow");
                            HOperatorSet.SetDraw(WindowHandle, "margin");
                            HOperatorSet.DispObj(AreaRegion, WindowHandle);

                            AreaRegion2.Dispose();
                            HOperatorSet.DilationCircle(AreaRegion, out AreaRegion2, AreaPara.area_contract);

                            HOperatorSet.Difference(AreaRegion2, AreaRegion, out AreaRegion);

                            ReduceImage.Dispose();
                            HOperatorSet.ReduceDomain(scale_img, AreaRegion, out ReduceImage);
                            HOperatorSet.Threshold(ReduceImage, out AreaRegion, AreaPara.threshold_lower, AreaPara.threshold_upper);

                            break;
                        }
                    default: break;
                }

                ReduceImage.Dispose();
                scale_img.Dispose();

                HOperatorSet.SetLineWidth(WindowHandle, 1);

                //需要将字码区域屏蔽
                //if(camera==1) HOperatorSet.Difference(AreaRegion, Character_Measure.GetInstance.global_mk_region, out AreaRegion);
  
                //过滤器处理
                if (AreaPara.open_area_apply == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningRectangle1(AreaRegion, out ExpTmpOutVar_0, AreaPara.open_area_width, AreaPara.open_area_height);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }


                if (AreaPara.close_area_apply == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ClosingRectangle1(AreaRegion, out ExpTmpOutVar_0, AreaPara.close_area_width, AreaPara.close_area_height);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }

                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Connection(AreaRegion, out ExpTmpOutVar_0);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }

                if (AreaPara.area_fill_apply == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.FillUp(AreaRegion, out ExpTmpOutVar_0);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }

                //面积挑选
                if (AreaPara.select_area_apply == 1 && AreaPara.select_area_min != 0)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.SelectShape(AreaRegion, out ExpTmpOutVar_0, "area", "and", AreaPara.select_area_min, AreaPara.select_area_max);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }
                if (AreaPara.select_width_apply == 1 && AreaPara.select_width_min != 0)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.SelectShape(AreaRegion, out ExpTmpOutVar_0, "width", "and", AreaPara.select_width_min, AreaPara.select_width_max);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }
                if (AreaPara.select_height_apply == 1 && AreaPara.select_height_min != 0)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.SelectShape(AreaRegion, out ExpTmpOutVar_0, "height", "and", AreaPara.select_height_min, AreaPara.select_height_max);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }

                //Count计数
                HOperatorSet.CountObj(AreaRegion, out AreaCount);
                if (AreaCount.TupleLength() == 0) AreaCount = 0;
      
                //获取多个面积中心坐标
                HOperatorSet.AreaCenter(AreaRegion, out Area, out Row, out Column);
                if (Area.Length > 0)
                {
                    for (int i = 0; i < Area.Length; i++)
                    {
                        AreaPara.detect_point_x.Add(Column.TupleSelect(i).ToDArr()[0]);
                        AreaPara.detect_point_y.Add(Row.TupleSelect(i).ToDArr()[0]);

                        if (runmode)
                        {
                            local_area_parameter[camera].auto_run_detect_data_out.array_point_x[WinNO].Add(Column.TupleSelect(i).ToDArr()[0]);
                            local_area_parameter[camera].auto_run_detect_data_out.array_point_y[WinNO].Add(Row.TupleSelect(i).ToDArr()[0]);
                        }
                    }
                }

                AreaPara.out_count = AreaCount.ToIArr()[0];
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Union1(AreaRegion, out ExpTmpOutVar_0);
                    AreaRegion.Dispose();
                    AreaRegion = ExpTmpOutVar_0;
                }

                HOperatorSet.AreaCenter(AreaRegion, out Area, out Row, out Column);
                if (Area.TupleLength() == 0) Area = Row = Column = 0;
                AreaPara.out_area = Area.ToDArr()[0];

                /*if (AreaPara.out_area > 0)
                {
                    area_circle.Dispose();
                    HOperatorSet.DilationCircle(AreaRegion, out area_circle, 30);

                    HOperatorSet.SetColor(WindowHandle, "red");
                    HOperatorSet.DispObj(area_circle, WindowHandle);
                    area_circle.Dispose();

                }*/

                AreaPara.out_center_x = Column.ToDArr()[0];
                AreaPara.out_center_y = Row.ToDArr()[0];

                HOperatorSet.SetColor(WindowHandle, "blue");
                //HOperatorSet.DispCross(WindowHandle, Row, Column, 200, 0);
                HOperatorSet.SetColor(WindowHandle, "green");
                if (b_save_identification)
                {
                    HOperatorSet.SetColor(dump_windowhandle, "blue");
                    HOperatorSet.DispCross(dump_windowhandle, Row, Column, 50, 0);
                    HOperatorSet.SetColor(dump_windowhandle, "green");
                }

                if (AreaPara.area_judge_apply == 1)
                {
                    if (AreaPara.out_area < AreaPara.area_detect_lower || AreaPara.out_area > AreaPara.area_detect_upper)  //ng
                    {
                        HOperatorSet.SetColor(WindowHandle, "red");
                        HOperatorSet.SetLineWidth(WindowHandle, 2);
                        if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");
                        Areaflag = false;

                    }
                }
                if (AreaPara.count_judge_apply == 1)
                {
                    if (AreaPara.out_count < AreaPara.count_detect_lower || AreaPara.out_count > AreaPara.count_detect_upper)  //NG
                    {
                        HOperatorSet.SetColor(WindowHandle, "red");
                        HOperatorSet.SetLineWidth(WindowHandle, 2);
                        if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");
                        Areaflag = false;
                    }
                }

                HOperatorSet.SetDraw(WindowHandle, "margin");
                //HOperatorSet.DispObj(affine_roi, WindowHandle);
                if (AreaPara.display_mode == 1) HOperatorSet.SetDraw(WindowHandle, "fill");
                HOperatorSet.DispObj(AreaRegion, WindowHandle);

                if (b_save_identification)
                {
                    HOperatorSet.SetDraw(dump_windowhandle, "margin");
                    HOperatorSet.DispObj(affine_roi, dump_windowhandle);
                    if (AreaPara.display_mode == 1) HOperatorSet.SetDraw(dump_windowhandle, "fill");
                    HOperatorSet.DispObj(AreaRegion, dump_windowhandle);

                }

                //保存面积结果区域
                if (set_mode && AreaPara.area_mode != 3) save_area_region(AreaRegion, camera, regedit_id, WinNO);

                //计算轮廓到中心的距离
                if (AreaPara.center_calculate_apply == 1)  //计算中心到四周的距离
                {
                    HObject FitLine, FitLine2, contour;
                    HTuple region_rows, region_columns, length, rows, columns, dist, min, max;
                    HTuple Indice_min, Indice_max, circle_row, circle_column, circle_radius, circle_startphi, circle_endphi, circle_point;
                    region_rows = region_columns = length = rows = columns = dist = min = max = null;
                    Indice_min = Indice_max = null;

                    HOperatorSet.GenEmptyObj(out FitLine);
                    HOperatorSet.GenEmptyObj(out FitLine2);
                    HOperatorSet.GenEmptyObj(out contour);

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Boundary(AreaRegion, out ExpTmpOutVar_0, "inner_filled");
                        AreaRegion.Dispose();
                        AreaRegion = ExpTmpOutVar_0;
                    }

                    contour.Dispose();
                    HOperatorSet.GenContourRegionXld(AreaRegion, out contour, "border");
                    HOperatorSet.FitCircleContourXld(contour, "ahuber", -1, 0, 0, 3, 2, out circle_row, out circle_column, out circle_radius, out circle_startphi, out circle_endphi, out circle_point);
                    contour.Dispose();

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetColor(WindowHandle, "yellow");
                    HOperatorSet.DispCircle(WindowHandle, circle_row, circle_column, circle_radius);

                    //开始计算中心点到轮廓的最大最小距离
                    HOperatorSet.AreaCenter(AreaRegion, out Area, out Row, out Column);
                    if (Area.Length == 0) Area = 0;
                    Row = circle_row;
                    Column = circle_column;

                    if (Area > 0)
                    {
                        //显示中心点坐标
                        HOperatorSet.SetColor(WindowHandle, "blue");
                        HOperatorSet.DispCross(WindowHandle, Row, Column, 50, 0);

                        //开始计算
                        HOperatorSet.GetRegionPoints(AreaRegion, out region_rows, out region_columns);

                        HOperatorSet.TupleLength(region_rows, out length);
                        HOperatorSet.TupleGenConst(length, Row, out rows);
                        HOperatorSet.TupleGenConst(length, Column, out columns);

                        HOperatorSet.DistancePp(rows, columns, region_rows, region_columns, out dist);

                        HOperatorSet.TupleMin(dist, out min);
                        HOperatorSet.TupleMax(dist, out max);

                        HOperatorSet.TupleFind(dist, min, out Indice_min);
                        HOperatorSet.TupleFind(dist, max, out Indice_max);

                        AreaPara.out_area_dist_min = min.ToDArr()[0] * scale_x;
                        AreaPara.out_area_dist_max = max.ToDArr()[0] * scale_y;

                        s_clculate_center_dist = ",距离最小:" + AreaPara.out_area_dist_min.ToString("0.000") + "," + ",距离最大:" + AreaPara.out_area_dist_max.ToString("0.000");

                        FitLine.Dispose();
                        FitLine2.Dispose();
                        HOperatorSet.GenRegionLine(out FitLine, Row, Column, region_rows.TupleSelect(Indice_min), region_columns.TupleSelect(Indice_min));
                        HOperatorSet.GenRegionLine(out FitLine2, Row, Column, region_rows.TupleSelect(Indice_max), region_columns.TupleSelect(Indice_max));

                        if (AreaPara.out_area_dist_min > AreaPara.area_dist_min_upper || AreaPara.out_area_dist_min < AreaPara.area_dist_min_lower)
                        {
                            Areaflag = false;
                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispObj(FitLine, WindowHandle);
                        }
                        else
                        {
                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.DispObj(FitLine, WindowHandle);
                        }

                        if (AreaPara.out_area_dist_max > AreaPara.area_dist_max_upper || AreaPara.out_area_dist_max < AreaPara.area_dist_max_lower)
                        {
                            Areaflag = false;
                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispObj(FitLine2, WindowHandle);
                        }
                        else
                        {
                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.DispObj(FitLine2, WindowHandle);
                        }

                    }
                    else
                    {
                        HOperatorSet.SetColor(WindowHandle, "red");
                    }

                }

                if (runmode)
                {
                    HOperatorSet.CopyObj(AreaRegion, out local_area_parameter[camera].auto_run_detect_data_out.out_region[WinNO], 1, -1);

                    //输出坐标信息
                    if (AreaPara.center_points_out_apply == 1 || AreaPara.center_points_deviation_out_apply == 1)
                    {
                        if (scale_algorithm == 1)   //是9点标定
                        {
                            FileOP.coor_convert_scale(ref_x, ref_y, ref ref_robot_x, ref ref_robot_y, camera);
                            FileOP.coor_convert_scale(Column, Row, ref actual_x, ref actual_y, camera);

                            deviation_x = actual_x - ref_robot_x;
                            deviation_y = actual_y - ref_robot_y;
                        }
                        else
                        {
                            actual_x = Column.TupleSelect(0);
                            actual_y = Row.TupleSelect(0);

                            ref_robot_x = ref_x;
                            ref_robot_y = ref_y;

                            deviation_x = (actual_x - ref_robot_x) * scale_x;
                            deviation_y = (actual_y - ref_robot_y) * scale_y;
                        }

                        if (AreaPara.center_points_out_apply == 1)
                        {
                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_pixel_x = Column.TupleSelect(0);
                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_pixel_y = Row.TupleSelect(0);
                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_actual_x = actual_x;
                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_actual_y = actual_y;

                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_ref_actual_x = ref_robot_x;
                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_ref_actual_y = ref_robot_y;
                        }
                        if (AreaPara.center_points_deviation_out_apply == 1)
                        {
                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_actual_x = deviation_x;
                            GlobalVariables.tools_points_out[camera, AreaPara.data_out_memery].data_out_actual_y = deviation_y;
                        }

                    }

                    string s_deviation_data = ",D_X:" + deviation_x.ToString("0.000") + ",D_Y:" + deviation_y.ToString("0.000");

                    if (ListViewHandle != null)
                    {
                        if (Areaflag) dispflag = "OK";
                        else dispflag = "NG";

                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "面积检测";
                        DATA.SubItems.Add("相机" + (camera + 1).ToString());
                        DATA.SubItems.Add("窗口" + WinName);
                        DATA.SubItems.Add("面积:" + AreaPara.out_area.ToString() + ",数量:" + AreaPara.out_count.ToString() + ",X=" + AreaPara.out_center_x.ToString("#0.000") + ",Y:" + AreaPara.out_center_y.ToString("#0.000") + s_deviation_data + s_clculate_center_dist);
                        DATA.SubItems.Add(dispflag);
                        ListViewHandle.Items.Add(DATA);

                        if (!Areaflag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }

                }


            }
            catch (Exception)
            {

                Areaflag = false;
            }

            return Areaflag;
        }
        private int get_multiple_match(int camera, int coordinate_select)
        {
            return TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.match_count[coordinate_select];

        }

        private void get_multiple_hom2d(ref HTuple hom2d, ref HTuple hom2d_nagation, int camera, int coordinate_select)
        {
            hom2d = TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D[coordinate_select];
            hom2d_nagation = TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.ShapeMatchHommat2D_Nagation[coordinate_select];

        }

        //excute_mode: 0：只执行跟踪无的窗口   1:默认全部执行  2:在设定画面
        public bool AreaDeetctMeasure(HObject[] OriginImage, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, int camera, int regedit_id, string WinName, bool run_mode, bool set_mode, bool multiple_mode, int run_excute_mode)
        {
            bool Areaflag = true;

            try
            {
                AreaMeasureParameter parameter = new AreaMeasureParameter();

                HObject affine_roi, ROI;
                HTuple hom2d, hom2d_nagation;
                bool b_affine_roi, b_run_excute;
                int match_count, excute_count;

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out affine_roi);

                hom2d = hom2d_nagation = null;

                b_run_excute = true;  //默认需要执行

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNO = Convert.ToInt16(WinName);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\" + WinName + "\\";
                string FileName = "AreaROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (run_mode) ReadPara(0, camera, regedit_id, WinNO);

                    parameter = local_area_parameter[camera];

                    //排除不执行条件
                    if (run_excute_mode == 0 && parameter.coordinate > 0) b_run_excute = false;
                    if (run_excute_mode == 1 && multiple_mode && parameter.coordinate == 0) b_run_excute = false;
                    if (run_excute_mode == 1 && parameter.coordinate > 0)
                    {
                        //如果跟踪定位为空，则不执行检测了
                        hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);
                        if (hom2d == null) b_run_excute = false;
                    }

                    if (b_run_excute)
                    {
                        //首先读取ROI区域
                        if (set_mode || parameter.area_mode != 3) ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, false);
                        else read_area_region(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, false);

                        //初始化
                        excute_count = 1;
                        b_affine_roi = false;

                        if (run_mode && parameter.coordinate > 0)
                        {
                            if (multiple_mode)  //多模板匹配方式，则只需要执行一次
                            {
                                b_affine_roi = true;
                            }
                            else
                            {
                                //根据找到的跟踪数量执行对应的检测流程
                                match_count = get_multiple_match(camera, parameter.coordinate - 1);
                                if (match_count > 0)
                                {
                                    excute_count = match_count;
                                    b_affine_roi = true;
                                }
                            }

                        }

                        //开始根据坐标系检测流程
                        for (int i = 0; i < excute_count; i++)
                        {
                            affine_roi.Dispose();

                            if (b_affine_roi)
                            {
                                if (multiple_mode)   //常规方法
                                {
                                    hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);

                                    if (hom2d != null) HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                                    else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                                }
                                else
                                {
                                    hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);
                                    HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                                }
                            }
                            else
                            {
                                HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                            }

                            if (set_mode)
                            {
                                //判断是否使用上一个区域
                                if (parameter.area_input_roi_select != "none")
                                {
                                    int last_roi_win = Convert.ToInt16(parameter.area_input_roi_select);
                                    if (last_roi_win >= 0)
                                    {
                                        read_area_region(ref affine_roi, WindowHandle, 0, camera, regedit_id, last_roi_win, false);
                                    }

                                }

                            }
                            else
                            {
                                //判断是否使用上一个区域
                                if (parameter.area_input_roi_select != "none")
                                {
                                    int last_roi_win = Convert.ToInt16(parameter.area_input_roi_select);
                                    if (last_roi_win >= 0)
                                    {

                                        HOperatorSet.CopyObj(local_area_parameter[camera].auto_run_detect_data_out.out_region[last_roi_win], out affine_roi, 1, -1);
                                    }

                                }
                            }

                            if (!excute_area_detect(OriginImage, affine_roi, WindowHandle, dump_windowhandle, ref parameter, camera, regedit_id, WinName, ListViewHandle, run_mode, set_mode))
                            {
                                Areaflag = false;
                            }
                        }
                    }

                }
                affine_roi.Dispose();

            }
            catch (HOperatorException ex)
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

        public bool run_area_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, int b_export_data, int camera, int RegeNO, bool multiple_mode, int run_excute_mode)
        {
            bool Areaflag = true;
            try
            {

                List<string> Winlist = new List<string>();

                tool_results[camera] = true;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (RegeNO + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {
                    if (!AreaDeetctMeasure(run_image, WindowHandle, dump_windowhandle, ListViewHandle, camera, RegeNO, Winlist[i], true, false, multiple_mode, run_excute_mode))
                    {
                        Areaflag = false;

                        if (local_area_parameter[camera].io_select != 0)
                        {
                            b_io_ng_out[camera, local_area_parameter[camera].io_select - 1] = true;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Areaflag = false;
            }

            if (Areaflag) return true;
            else
            {
                tool_results[camera] = false;
                return false;
            }
        }
    }

    public class AreaMeasureParameter
    {
        public HObject ROI;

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
        public int open_radius_apply_scope { get; set; } = 0;
        public int open_radius_width_scope { get; set; } = 0;
        public int close_radius_apply_scope { get; set; } = 0;
        public int close_radius_width_scope { get; set; } = 0;
        public int area_select_apply_scope { get; set; } = 0;
        public int area_select_min_scope { get; set; } = 0;
        public int area_contract { get; set; } = 0;

        //检测信息
        public List<double> detect_point_x = new List<double>();
        public List<double> detect_point_y = new List<double>();

        public double out_area { get; set; } = 0;
        public int out_count { get; set; } = 0;
        public double out_center_x { get; set; } = 0;
        public double out_center_y { get; set; } = 0;
        public double out_area_dist_min { get; set; } = 0;
        public double out_area_dist_max { get; set; } = 0;


        public AreaMeasure_Run_Out auto_run_detect_data_out = new AreaMeasure_Run_Out();

    };

    public class AreaMeasure_Run_Out
    {
        public List<double>[] array_point_x = new List<double>[Memery_Operate.define_win_no];
        public List<double>[] array_point_y = new List<double>[Memery_Operate.define_win_no];

        public HObject[] out_region = new HObject[Memery_Operate.define_win_no];
        public int[] count = new int[Memery_Operate.define_win_no];
        public double[] area = new double[Memery_Operate.define_win_no];
        public double[] area_dist_min = new double[Memery_Operate.define_win_no];
        public double[] area_dist_max = new double[Memery_Operate.define_win_no];
        public double[] center_x = new double[Memery_Operate.define_win_no];
        public double[] center_y = new double[Memery_Operate.define_win_no];


    }
}
