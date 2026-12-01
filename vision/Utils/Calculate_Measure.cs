using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using vision.Service;

namespace vision
{
    class Calculate_Measure
    {
        private static Calculate_Measure _instance = null;
        public static Calculate_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Calculate_Measure();
                }
                return _instance;
            }
        }

        public struct Get_Tool_Data
        {
            public int out_type;

            public double point_x;
            public double point_y;

            public string s_out_data;

            public double line_x1;
            public double line_y1;
            public double line_x2;
            public double line_y2;

            public double out_data;

            public double circle_radius;
            public double circle_start_phi;
            public double circle_end_phi;

        };

        FileOperate FileOP = new FileOperate();
        public bool b_init { get; set; } = false;
        public int current_win { get; set; } = 0;   //当前计算窗口的序号
        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];

        //public bool b_material_exist { get; set; } = true;
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        public CalaulateMeasureParameter[] local_calculate_parameter = new CalaulateMeasureParameter[Memery_Operate.define_camera_no];

        public void _init(int program)
        {
            b_init = true;

            try
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {

                    local_calculate_parameter[i] = new CalaulateMeasureParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.calculate_parameter[i, j, k] = new Memery_Operate.CalaulateMeasureParameter();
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


                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            read_roi(ref _object, null, program, i, j, k, false);
                            ReadPara(program, i, j, k);
                        }
                    }
                }


                /*for (int i = 0; i < cam_list.Count; i++)  //for camera
                {
                    cam_no = Convert.ToInt16(cam_list[i].Substring(3, cam_list[i].Length - 3)) - 1;
                    CameraName = cam_list[i];

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\";
                    FileOP.GetFolderName(FilePath, ref regedit_list);
                    for (int j = 0; j < regedit_list.Count; j++)  //for regedit
                    {
                        regedit_no = Convert.ToInt16(regedit_list[j].Substring(7, regedit_list[j].Length - 7)) - 1;
                        RegeditName = regedit_list[j];

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\calculate_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\calculate_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                read_roi(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                ReadPara(program, cam_no, regedit_no, win_no);
                            }

                        }
                    }
                }*/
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\";

                FileOP.GetWindowName(FilePath, ref win_list);
                NewWindowName = FileOP.OutWinName(ref win_list);

                FilePath += Convert.ToString(NewWindowName);
                FileOP.CreateFolder(FilePath);

                ComboBoxHandle.Items.Add(Convert.ToString(NewWindowName));
                ComboBoxHandle.Text = Convert.ToString(NewWindowName);

                //赋值当前窗口序号
                current_win = NewWindowName;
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\";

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


        public void modify_roi(CalaulateMeasureParameter parameter, HTuple WindowHandle, int camera, int regedit_id, int WinNO)
        {
            try
            {

                if (parameter.calculate_mode == 0 || parameter.calculate_mode == 1)
                {
                    HObject ROI;
                    HOperatorSet.GenEmptyObj(out ROI);

                    ROI.Dispose();
                    if (parameter.calculate_mode == 0)  //点
                    {
                        //生成ROI
                        HOperatorSet.GenRegionPoints(out ROI, CameraOperate.GetInstance.PointRow, CameraOperate.GetInstance.PointColumn);
                    }
                    if (parameter.calculate_mode == 1)  //直线
                    {
                        HOperatorSet.GenRegionLine(out ROI, CameraOperate.GetInstance.line_row1, CameraOperate.GetInstance.line_column1, CameraOperate.GetInstance.line_row2, CameraOperate.GetInstance.line_column2);

                    }

                    save_roi(ROI, camera, regedit_id, WinNO);


                    HOperatorSet.SetColor(WindowHandle, "blue");
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(ROI, WindowHandle);

                }


            }
            catch (Exception)
            {


            }
        }

        public void save_roi(HObject ROI, int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);
                HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].ROI, 1, -1);


            }
            catch (Exception)
            {

            }
        }



        public bool read_roi(ref HObject ROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, bool display)
        {
            bool flag = true;

            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinNO.ToString() + "\\";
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
                            if (Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].ROI);
                            Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].ROI, out ROI, 1, -1);
                    }


                    if (display)
                    {
                        HOperatorSet.SetWindowParam(WindowHandle, "flush", "true");
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.DispObj(ROI, WindowHandle);
                    }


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

        public void write_roi_xlm(int camera, int regedit_id, int WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinName.ToString() + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].io_select);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement calculate_mode = new XElement("calculate_mode", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].calculate_mode);
                XElement calculate_operation = new XElement("calculate_operation", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].calculate_operation);
                XElement s_calculate_mode = new XElement("s_calculate_mode", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_calculate_mode);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].coordinate);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].win_describe);
                XElement angle_calculate_mode = new XElement("angle_calculate_mode", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_calculate_mode);
                XElement variable_calculation_mode = new XElement("variable_calculation_mode", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].variable_calculation_mode);
                XElement check_point_x = new XElement("check_point_x", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_point_x);
                XElement point_x_offset = new XElement("point_x_offset", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_offset);
                XElement point_x_lower = new XElement("point_x_lower", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_lower);
                XElement point_x_upper = new XElement("point_x_upper", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_upper);
                XElement check_point_y = new XElement("check_point_y", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_point_y);
                XElement point_y_offset = new XElement("point_y_offset", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_offset);
                XElement point_y_lower = new XElement("point_y_lower", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_lower);
                XElement point_y_upper = new XElement("point_y_upper", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_upper);
                XElement check_dist = new XElement("check_dist", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_dist);
                XElement dist_offset = new XElement("dist_offset", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_offset);
                XElement dist_lower = new XElement("dist_lower", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_lower);
                XElement dist_upper = new XElement("dist_upper", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_upper);
                XElement check_angle = new XElement("check_angle", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_angle);
                XElement angle_offset = new XElement("angle_offset", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_offset);
                XElement angle_lower = new XElement("angle_lower", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_lower);
                XElement angle_upper = new XElement("angle_upper", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_upper);
                XElement data_out_point_xy_apply = new XElement("data_out_point_xy_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_xy_apply);
                XElement data_out_point_a_apply = new XElement("data_out_point_a_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_a_apply);
                XElement data_out_point_deviation_apply = new XElement("data_out_point_deviation_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_deviation_apply);
                XElement data_out_angle_deviation_apply = new XElement("data_out_angle_deviation_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_angle_deviation_apply);
                XElement data_out_dist_apply = new XElement("data_out_dist_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_dist_apply);
                XElement data_out_dist_deviation_apply = new XElement("data_out_dist_deviation_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_dist_deviation_apply);
                XElement data_out_memery = new XElement("data_out_memery", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_memery);
                XElement cam_select1 = new XElement("cam_select1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select1);
                XElement regedit_select1 = new XElement("regedit_select1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select1);
                XElement parent_node1 = new XElement("parent_node1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].parent_node1);
                XElement data_mode1 = new XElement("data_mode1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_mode1);
                XElement node_win_no1 = new XElement("node_win_no1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_win_no1);
                XElement node_serial_number1 = new XElement("node_serial_number1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_serial_number1);
                XElement s_ocr_data1 = new XElement("s_ocr_data1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_ocr_data1);
                XElement cam_select2 = new XElement("cam_select2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select2);
                XElement regedit_select2 = new XElement("regedit_select2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select2);
                XElement parent_node2 = new XElement("parent_node2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].parent_node2);
                XElement data_mode2 = new XElement("data_mode2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_mode2);
                XElement node_win_no2 = new XElement("node_win_no2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_win_no2);
                XElement node_serial_number2 = new XElement("node_serial_number2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_serial_number2);
                XElement s_ocr_data2 = new XElement("s_ocr_data2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_ocr_data2);
                XElement accurate_apply = new XElement("accurate_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].accurate_apply);
                XElement accurate_stand = new XElement("accurate_stand", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].accurate_stand);
                XElement check_constant_v1 = new XElement("check_constant_v1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_constant_v1);
                XElement check_constant_v2 = new XElement("check_constant_v2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_constant_v2);
                XElement constant_v1 = new XElement("constant_v1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].constant_v1);
                XElement constant_v2 = new XElement("constant_v2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].constant_v2);

                XElement root_roi_data = new XElement("roi_data");
                XElement edit_px = new XElement("edit_px", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_point_x);
                XElement edit_py = new XElement("edit_py", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_point_y);
                XElement edit_line_x1 = new XElement("edit_line_x1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_x1);
                XElement edit_line_y1 = new XElement("edit_line_y1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_y1);
                XElement edit_line_x2 = new XElement("edit_line_x2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_x2);
                XElement edit_line_y2 = new XElement("edit_line_y2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_y2);
                root_roi_data.Add(edit_px);
                root_roi_data.Add(edit_py);
                root_roi_data.Add(edit_line_x1);
                root_roi_data.Add(edit_line_y1);
                root_roi_data.Add(edit_line_x2);
                root_roi_data.Add(edit_line_y2);

                XElement root_out = new XElement("out_put");
                XElement out_apply = new XElement("out_apply", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_apply);
                XElement out_type = new XElement("out_type", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_type);
                XElement detect_point_x = new XElement("detect_point_x", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_point_x);
                XElement detect_point_y = new XElement("detect_point_y", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_point_y);
                XElement detect_angle = new XElement("detect_angle", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_angle);
                XElement detect_dist = new XElement("detect_dist", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_dist);
                XElement out_point_x = new XElement("out_point_x", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_x);
                XElement out_point_y = new XElement("out_point_y", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_y);
                XElement out_angle = new XElement("out_angle", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_angle);
                XElement out_dist = new XElement("out_dist", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_dist);
                XElement out_data = new XElement("out_data", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_data);
                XElement out_line_x1 = new XElement("out_line_x1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x1);
                XElement out_line_y1 = new XElement("out_line_y1", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y1);
                XElement out_line_x2 = new XElement("out_line_x2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x2);
                XElement out_line_y2 = new XElement("out_line_y2", Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y2);

                root_out.Add(out_apply);
                root_out.Add(out_type);
                root_out.Add(detect_point_x);
                root_out.Add(detect_point_y);
                root_out.Add(detect_angle);
                root_out.Add(detect_dist);
                root_out.Add(out_point_x);
                root_out.Add(out_point_y);
                root_out.Add(out_angle);
                root_out.Add(out_dist);
                root_out.Add(out_data);
                root_out.Add(out_line_x1);
                root_out.Add(out_line_y1);
                root_out.Add(out_line_x2);
                root_out.Add(out_line_y2);

                //开始叠加数据
                root_xel.Add(io_select);
                root_xel.Add(color_img_memery);
                root_xel.Add(calculate_mode);
                root_xel.Add(calculate_operation);
                root_xel.Add(s_calculate_mode);
                root_xel.Add(coordinate);
                root_xel.Add(win_describe);
                root_xel.Add(angle_calculate_mode);
                root_xel.Add(variable_calculation_mode);

                root_xel.Add(check_point_x);
                root_xel.Add(point_x_offset);
                root_xel.Add(point_x_lower);
                root_xel.Add(point_x_upper);

                root_xel.Add(check_point_y);
                root_xel.Add(point_y_offset);
                root_xel.Add(point_y_lower);
                root_xel.Add(point_y_upper);

                root_xel.Add(check_dist);
                root_xel.Add(dist_offset);
                root_xel.Add(dist_lower);
                root_xel.Add(dist_upper);

                root_xel.Add(check_angle);
                root_xel.Add(angle_offset);
                root_xel.Add(angle_lower);
                root_xel.Add(angle_upper);

                root_xel.Add(data_out_point_xy_apply);
                root_xel.Add(data_out_point_a_apply);
                root_xel.Add(data_out_point_deviation_apply);
                root_xel.Add(data_out_angle_deviation_apply);
                root_xel.Add(data_out_dist_apply);
                root_xel.Add(data_out_dist_deviation_apply);
                root_xel.Add(data_out_memery);

                root_xel.Add(cam_select1);
                root_xel.Add(regedit_select1);
                root_xel.Add(parent_node1);
                root_xel.Add(data_mode1);
                root_xel.Add(node_win_no1);
                root_xel.Add(node_serial_number1);
                root_xel.Add(s_ocr_data1);
                root_xel.Add(cam_select2);
                root_xel.Add(regedit_select2);
                root_xel.Add(parent_node2);
                root_xel.Add(data_mode2);
                root_xel.Add(node_win_no2);
                root_xel.Add(node_serial_number2);
                root_xel.Add(s_ocr_data2);
                root_xel.Add(accurate_apply);
                root_xel.Add(accurate_stand);
                root_xel.Add(check_constant_v1);
                root_xel.Add(check_constant_v2);
                root_xel.Add(constant_v1);
                root_xel.Add(constant_v2);

                root_xel.Add(root_roi_data);
                root_xel.Add(root_out);

                XDoc.Add(root_xel);


                string FileName = "CalculatePara.xml";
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
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "CalculatePara.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("calculate_mode") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].calculate_mode = Convert.ToInt16(root_xele.Element("calculate_mode").Value);
                        if (root_xele.Element("calculate_operation") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].calculate_operation = Convert.ToInt16(root_xele.Element("calculate_operation").Value);
                        if (root_xele.Element("s_calculate_mode") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_calculate_mode = Convert.ToString(root_xele.Element("s_calculate_mode").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("angle_calculate_mode") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_calculate_mode = Convert.ToInt16(root_xele.Element("angle_calculate_mode").Value);
                        if (root_xele.Element("variable_calculation_mode") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].variable_calculation_mode = Convert.ToInt16(root_xele.Element("variable_calculation_mode").Value);
                        if (root_xele.Element("check_point_x") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_point_x = Convert.ToInt16(root_xele.Element("check_point_x").Value);
                        if (root_xele.Element("point_x_offset") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_offset = Convert.ToDouble(root_xele.Element("point_x_offset").Value);
                        if (root_xele.Element("point_x_lower") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_lower = Convert.ToDouble(root_xele.Element("point_x_lower").Value);
                        if (root_xele.Element("point_x_upper") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_upper = Convert.ToDouble(root_xele.Element("point_x_upper").Value);
                        if (root_xele.Element("check_point_y") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_point_y = Convert.ToInt16(root_xele.Element("check_point_y").Value);
                        if (root_xele.Element("point_y_offset") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_offset = Convert.ToDouble(root_xele.Element("point_y_offset").Value);
                        if (root_xele.Element("point_y_lower") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_lower = Convert.ToDouble(root_xele.Element("point_y_lower").Value);
                        if (root_xele.Element("point_y_upper") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_upper = Convert.ToDouble(root_xele.Element("point_y_upper").Value);
                        if (root_xele.Element("check_dist") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_dist = Convert.ToInt16(root_xele.Element("check_dist").Value);
                        if (root_xele.Element("dist_offset") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_offset = Convert.ToDouble(root_xele.Element("dist_offset").Value);
                        if (root_xele.Element("dist_lower") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_lower = Convert.ToDouble(root_xele.Element("dist_lower").Value);
                        if (root_xele.Element("dist_upper") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_upper = Convert.ToDouble(root_xele.Element("dist_upper").Value);
                        if (root_xele.Element("check_angle") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_angle = Convert.ToInt16(root_xele.Element("check_angle").Value);
                        if (root_xele.Element("angle_offset") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_offset = Convert.ToDouble(root_xele.Element("angle_offset").Value);
                        if (root_xele.Element("angle_lower") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_lower = Convert.ToDouble(root_xele.Element("angle_lower").Value);
                        if (root_xele.Element("angle_upper") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_upper = Convert.ToDouble(root_xele.Element("angle_upper").Value);
                        if (root_xele.Element("data_out_point_xy_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_xy_apply = Convert.ToInt16(root_xele.Element("data_out_point_xy_apply").Value);
                        if (root_xele.Element("data_out_point_a_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_a_apply = Convert.ToInt16(root_xele.Element("data_out_point_a_apply").Value);
                        if (root_xele.Element("data_out_point_deviation_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_deviation_apply = Convert.ToInt16(root_xele.Element("data_out_point_deviation_apply").Value);
                        if (root_xele.Element("data_out_angle_deviation_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_angle_deviation_apply = Convert.ToInt16(root_xele.Element("data_out_angle_deviation_apply").Value);
                        if (root_xele.Element("data_out_dist_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_dist_apply = Convert.ToInt16(root_xele.Element("data_out_dist_apply").Value);
                        if (root_xele.Element("data_out_dist_deviation_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_dist_deviation_apply = Convert.ToInt16(root_xele.Element("data_out_dist_deviation_apply").Value);
                        if (root_xele.Element("data_out_memery") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_memery = Convert.ToInt16(root_xele.Element("data_out_memery").Value);

                        if (root_xele.Element("cam_select1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select1 = Convert.ToInt16(root_xele.Element("cam_select1").Value);
                        if (root_xele.Element("regedit_select1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select1 = Convert.ToInt16(root_xele.Element("regedit_select1").Value);
                        if (root_xele.Element("parent_node1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].parent_node1 = Convert.ToString(root_xele.Element("parent_node1").Value);
                        if (root_xele.Element("data_mode1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_mode1 = Convert.ToInt16(root_xele.Element("data_mode1").Value);
                        if (root_xele.Element("node_win_no1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_win_no1 = Convert.ToInt16(root_xele.Element("node_win_no1").Value);
                        if (root_xele.Element("node_serial_number1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_serial_number1 = Convert.ToInt16(root_xele.Element("node_serial_number1").Value);
                        if (root_xele.Element("s_ocr_data1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_ocr_data1 = Convert.ToString(root_xele.Element("s_ocr_data1").Value);

                        if (root_xele.Element("cam_select2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select2 = Convert.ToInt16(root_xele.Element("cam_select2").Value);
                        if (root_xele.Element("regedit_select2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select2 = Convert.ToInt16(root_xele.Element("regedit_select2").Value);
                        if (root_xele.Element("parent_node2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].parent_node2 = Convert.ToString(root_xele.Element("parent_node2").Value);
                        if (root_xele.Element("data_mode2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_mode2 = Convert.ToInt16(root_xele.Element("data_mode2").Value);
                        if (root_xele.Element("node_win_no2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_win_no2 = Convert.ToInt16(root_xele.Element("node_win_no2").Value);
                        if (root_xele.Element("node_serial_number2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_serial_number2 = Convert.ToInt16(root_xele.Element("node_serial_number2").Value);
                        if (root_xele.Element("s_ocr_data2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_ocr_data2 = Convert.ToString(root_xele.Element("s_ocr_data2").Value);
                        if (root_xele.Element("accurate_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].accurate_apply = Convert.ToInt16(root_xele.Element("accurate_apply").Value);
                        if (root_xele.Element("accurate_stand") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].accurate_stand = Convert.ToDouble(root_xele.Element("accurate_stand").Value);
                        if (root_xele.Element("check_constant_v1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_constant_v1 = Convert.ToInt16(root_xele.Element("check_constant_v1").Value);
                        if (root_xele.Element("check_constant_v2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_constant_v2 = Convert.ToInt16(root_xele.Element("check_constant_v2").Value);
                        if (root_xele.Element("constant_v1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].constant_v1 = Convert.ToDouble(root_xele.Element("constant_v1").Value);
                        if (root_xele.Element("constant_v2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].constant_v2 = Convert.ToDouble(root_xele.Element("constant_v2").Value);

                        if (root_xele.Element("roi_data").Element("edit_px") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_point_x = Convert.ToDouble(root_xele.Element("roi_data").Element("edit_px").Value);
                        if (root_xele.Element("roi_data").Element("edit_py") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_point_y = Convert.ToDouble(root_xele.Element("roi_data").Element("edit_py").Value);
                        if (root_xele.Element("roi_data").Element("edit_line_x1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_x1 = Convert.ToDouble(root_xele.Element("roi_data").Element("edit_line_x1").Value);
                        if (root_xele.Element("roi_data").Element("edit_line_y1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_y1 = Convert.ToDouble(root_xele.Element("roi_data").Element("edit_line_y1").Value);
                        if (root_xele.Element("roi_data").Element("edit_line_x2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_x2 = Convert.ToDouble(root_xele.Element("roi_data").Element("edit_line_x2").Value);
                        if (root_xele.Element("roi_data").Element("edit_line_y2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_y2 = Convert.ToDouble(root_xele.Element("roi_data").Element("edit_line_y2").Value);

                        if (root_xele.Element("out_put").Element("out_apply") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_apply = Convert.ToInt16(root_xele.Element("out_put").Element("out_apply").Value);
                        if (root_xele.Element("out_put").Element("out_type") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_type = Convert.ToInt16(root_xele.Element("out_put").Element("out_type").Value);
                        if (root_xele.Element("out_put").Element("detect_point_x") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_point_x = Convert.ToDouble(root_xele.Element("out_put").Element("detect_point_x").Value);
                        if (root_xele.Element("out_put").Element("detect_point_y") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_point_y = Convert.ToDouble(root_xele.Element("out_put").Element("detect_point_y").Value);
                        if (root_xele.Element("out_put").Element("detect_angle") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_angle = Convert.ToDouble(root_xele.Element("out_put").Element("detect_angle").Value);
                        if (root_xele.Element("out_put").Element("detect_dist") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_dist = Convert.ToDouble(root_xele.Element("out_put").Element("detect_dist").Value);
                        if (root_xele.Element("out_put").Element("out_point_x") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_x = Convert.ToDouble(root_xele.Element("out_put").Element("out_point_x").Value);
                        if (root_xele.Element("out_put").Element("out_point_y") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_y = Convert.ToDouble(root_xele.Element("out_put").Element("out_point_y").Value);
                        if (root_xele.Element("out_put").Element("out_angle") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_angle = Convert.ToDouble(root_xele.Element("out_put").Element("out_angle").Value);
                        if (root_xele.Element("out_put").Element("out_dist") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_dist = Convert.ToDouble(root_xele.Element("out_put").Element("out_dist").Value);
                        if (root_xele.Element("out_put").Element("out_data") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_data = Convert.ToDouble(root_xele.Element("out_put").Element("out_data").Value);
                        if (root_xele.Element("out_put").Element("out_line_x1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x1 = Convert.ToDouble(root_xele.Element("out_put").Element("out_line_x1").Value);
                        if (root_xele.Element("out_put").Element("out_line_y1") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y1 = Convert.ToDouble(root_xele.Element("out_put").Element("out_line_y1").Value);
                        if (root_xele.Element("out_put").Element("out_line_x2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x2 = Convert.ToDouble(root_xele.Element("out_put").Element("out_line_x2").Value);
                        if (root_xele.Element("out_put").Element("out_line_y2") != null) Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y2 = Convert.ToDouble(root_xele.Element("out_put").Element("out_line_y2").Value);
                    }
                    else
                    {
                        //默认变量选择为当前相机
                        Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select1 = camera;
                        Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select2 = camera;
                        Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select1 = regedit_id;
                        Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select2 = regedit_id;
                    }
                }

                local_calculate_parameter[camera].io_select = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].io_select;
                local_calculate_parameter[camera].color_img_memery = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_calculate_parameter[camera].calculate_mode = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].calculate_mode;
                local_calculate_parameter[camera].calculate_operation = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].calculate_operation;
                local_calculate_parameter[camera].s_calculate_mode = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_calculate_mode;
                local_calculate_parameter[camera].coordinate = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].coordinate;
                local_calculate_parameter[camera].win_describe = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].win_describe;
                local_calculate_parameter[camera].angle_calculate_mode = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_calculate_mode;
                local_calculate_parameter[camera].variable_calculation_mode = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].variable_calculation_mode;
                local_calculate_parameter[camera].check_point_x = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_point_x;
                local_calculate_parameter[camera].point_x_offset = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_offset;
                local_calculate_parameter[camera].point_x_lower = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_lower;
                local_calculate_parameter[camera].point_x_upper = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_x_upper;
                local_calculate_parameter[camera].check_point_y = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_point_y;
                local_calculate_parameter[camera].point_y_offset = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_offset;
                local_calculate_parameter[camera].point_y_lower = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_lower;
                local_calculate_parameter[camera].point_y_upper = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].point_y_upper;
                local_calculate_parameter[camera].check_dist = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_dist;
                local_calculate_parameter[camera].dist_offset = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_offset;
                local_calculate_parameter[camera].dist_lower = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_lower;
                local_calculate_parameter[camera].dist_upper = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].dist_upper;
                local_calculate_parameter[camera].check_angle = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_angle;
                local_calculate_parameter[camera].angle_offset = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_offset;
                local_calculate_parameter[camera].angle_lower = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_lower;
                local_calculate_parameter[camera].angle_upper = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].angle_upper;
                local_calculate_parameter[camera].data_out_point_xy_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_xy_apply;
                local_calculate_parameter[camera].data_out_point_a_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_a_apply;
                local_calculate_parameter[camera].data_out_point_deviation_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_point_deviation_apply;
                local_calculate_parameter[camera].data_out_angle_deviation_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_angle_deviation_apply;
                local_calculate_parameter[camera].data_out_dist_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_dist_apply;
                local_calculate_parameter[camera].data_out_dist_deviation_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_dist_deviation_apply;
                local_calculate_parameter[camera].data_out_memery = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_out_memery;
                local_calculate_parameter[camera].cam_select1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select1;
                local_calculate_parameter[camera].regedit_select1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select1;
                local_calculate_parameter[camera].parent_node1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].parent_node1;
                local_calculate_parameter[camera].data_mode1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_mode1;
                local_calculate_parameter[camera].node_win_no1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_win_no1;
                local_calculate_parameter[camera].node_serial_number1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_serial_number1;
                local_calculate_parameter[camera].s_ocr_data1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_ocr_data1;
                local_calculate_parameter[camera].cam_select2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].cam_select2;
                local_calculate_parameter[camera].regedit_select2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].regedit_select2;
                local_calculate_parameter[camera].parent_node2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].parent_node2;
                local_calculate_parameter[camera].data_mode2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].data_mode2;
                local_calculate_parameter[camera].node_win_no2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_win_no2;
                local_calculate_parameter[camera].node_serial_number2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].node_serial_number2;
                local_calculate_parameter[camera].s_ocr_data2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].s_ocr_data2;
                local_calculate_parameter[camera].accurate_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].accurate_apply;
                local_calculate_parameter[camera].accurate_stand = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].accurate_stand;
                local_calculate_parameter[camera].check_constant_v1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_constant_v1;
                local_calculate_parameter[camera].check_constant_v2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].check_constant_v2;
                local_calculate_parameter[camera].constant_v1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].constant_v1;
                local_calculate_parameter[camera].constant_v2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].constant_v2;

                local_calculate_parameter[camera].roi_data.point_x = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_point_x;
                local_calculate_parameter[camera].roi_data.point_y = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_point_y;
                local_calculate_parameter[camera].roi_data.line_x1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_x1;
                local_calculate_parameter[camera].roi_data.line_y1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_y1;
                local_calculate_parameter[camera].roi_data.line_x2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_x2;
                local_calculate_parameter[camera].roi_data.line_y2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].roi_line_y2;

                local_calculate_parameter[camera].out_apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_apply;
                local_calculate_parameter[camera].out_type = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_type;
                local_calculate_parameter[camera].detect_point_x = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_point_x;
                local_calculate_parameter[camera].detect_point_y = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_point_y;
                local_calculate_parameter[camera].detect_angle = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_angle;
                local_calculate_parameter[camera].detect_dist = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].detect_dist;
                local_calculate_parameter[camera].out_point_x = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_x;
                local_calculate_parameter[camera].out_point_y = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_y;
                local_calculate_parameter[camera].out_line_x1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x1;
                local_calculate_parameter[camera].out_line_y1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y1;
                local_calculate_parameter[camera].out_line_x2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x2;
                local_calculate_parameter[camera].out_line_y2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y2;
                local_calculate_parameter[camera].out_angle = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_angle;
                local_calculate_parameter[camera].out_dist = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_dist;
                local_calculate_parameter[camera].out_data = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_data;
            }
            catch (System.Exception ex)
            {

            }

        }

        public void load_calculate_data(int camera, int regedit_id, TreeView tree)
        {
            try
            {
                tree.Nodes.Clear();

                load_template_data_all(camera, regedit_id, tree);
                load_edge_data_all(camera, regedit_id, tree);
                load_fitcircle_data_all(camera, regedit_id, tree);
                load_area_data_all(camera, regedit_id, tree);
                load_ocr_data_all(camera, regedit_id, tree);
                load_calculate_data_win(camera, regedit_id, current_win, tree);

                tree.ExpandAll();
            }
            catch (System.Exception ex)
            {

            }
        }

        private void load_template_data_all(int camera, int regedit_id, TreeView tree)
        {
            try
            {
                string FilePath;
                List<string> Winlist = new List<string>();
                int WinNO, count;
                double px, py;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\template\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                WinNO = count = 0;
                px = py = 0;

                if (Winlist.Count == 0) return;

                tree.Nodes.Add("跟踪定位");
                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    //读取跟踪定位坐标信息
                    count = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_match_count;

                    TreeNode note = new TreeNode("POINT:窗口" + Winlist[i]);
                    tree.Nodes[0].Nodes.Add(note);

                    for (int j = 0; j < count; j++)
                    {
                        px = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_x[j];
                        py = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_y[j];

                        note.Nodes.Add("POINT:窗口" + Winlist[i] + " 坐标点" + (j + 1).ToString() + " X=" + px.ToString("0.000") + ",Y=" + py.ToString("0.000"));
                    }

                }


            }
            catch (System.Exception ex)
            {

            }
        }

        private void load_edge_data_all(int camera, int regedit_id, TreeView tree)
        {
            try
            {
                string FilePath;
                List<string> Winlist = new List<string>();
                int WinNO, count, edge_mode;
                double px, py, line_px1, line_px2, line_py1, line_py2;

                edge_mode = WinNO = count = 0;
                px = py = line_px1 = line_px2 = line_py1 = line_py2 = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                WinNO = count = 0;

                if (Winlist.Count == 0) return;

                tree.Nodes.Add("边缘工具");

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);
                    edge_mode = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_mode;

                    switch (edge_mode)
                    {
                        case 0: //边缘检测
                            {
                                TreeNode note = new TreeNode("POINT:窗口" + Winlist[i]);
                                tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);

                                count = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_x.Count;
                                for (int j = 0; j < count; j++)
                                {
                                    px = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_x[j];
                                    py = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_y[j];

                                    note.Nodes.Add("POINT:窗口" + Winlist[i] + " 坐标点" + (j + 1).ToString() + " X=" + px.ToString("0.000") + ",Y=" + py.ToString("0.000"));
                                }
                                break;
                            }
                        case 1: //拟合直线
                            {
                                TreeNode note = new TreeNode("LINE:窗口" + Winlist[i]);
                                tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);

                                line_px1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x1;
                                line_py1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y1;
                                line_px2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x2;
                                line_py2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y2;

                                note.Nodes.Add("LINE:窗口" + Winlist[i] + "   " + "X1=" + line_px1.ToString("0.000") + ",Y1=" + line_py1.ToString("0.000") + ",X2=" + line_px2.ToString("0.000") + ",Y2=" + line_py2.ToString("0.000"));

                                break;
                            }
                    }

                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void load_fitcircle_data_all(int camera, int regedit_id, TreeView tree)
        {
            try
            {
                int WinNO, count;

                double px, py;
                px = py = 0;
                WinNO = count = 0;

                List<string> Winlist = new List<string>();

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\fitcircle_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                if (Winlist.Count == 0) return;

                tree.Nodes.Add("拟合圆心");

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    TreeNode note = new TreeNode("POINT:窗口" + Winlist[i]);
                    tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);

                    px = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_x;
                    py = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_y;

                    note.Nodes.Add("POINT:窗口" + Winlist[i] + " 坐标点" + " X = " + px.ToString("0.000") + ", Y = " + py.ToString("0.000"));


                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void load_area_data_all(int camera, int regedit_id, TreeView tree)
        {
            try
            {
                int WinNO, count;
                double px, py;
                List<string> Winlist = new List<string>();

                WinNO = count = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\area_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                if (Winlist.Count == 0) return;

                tree.Nodes.Add("面积检测");

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    TreeNode note = new TreeNode("POINT:窗口" + Winlist[i]);
                    tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);

                    count = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_x.Count;

                    for (int j = 0; j < count; j++)
                    {
                        px = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_x[j];
                        py = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_y[j];

                        note.Nodes.Add("POINT:窗口" + Winlist[i] + " 坐标点" + (j + 1).ToString() + " X=" + px.ToString("0.000") + ",Y=" + py.ToString("0.000"));
                    }
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void load_ocr_data_all(int camera, int regedit_id, TreeView tree)
        {
            try
            {
                int WinNO;
                double px, py;
                List<string> Winlist = new List<string>();

                px = py = 0;
                WinNO = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                if (Winlist.Count == 0) return;

                tree.Nodes.Add("字符识别");

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    TreeNode note = new TreeNode("POINT:窗口" + Winlist[i]);
                    tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);

                    px = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_px;
                    py = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_py;

                    note.Nodes.Add("POINT:窗口" + Winlist[i] + " 坐标点" + " X=" + px.ToString("0.000") + ",Y=" + py.ToString("0.000"));

                }


            }
            catch (System.Exception ex)
            {

            }
        }

        private void load_calculate_data_win(int camera, int regedit_id, int current_win, TreeView tree)
        {
            try
            {
                int type, WinNO, apply;
                double px, py, line_x1, line_x2, line_y1, line_y2;
                List<string> Winlist = new List<string>();

                type = WinNO = 0;
                px = py = line_x1 = line_x2 = line_y1 = line_y2 = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                if (Winlist.Count == 0) return;

                tree.Nodes.Add("计算");

                for (int i = 0; i < current_win; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    apply = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_apply;
                    type = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_type;

                    if (apply == 1)
                    {
                        if (type == 0)  //POINT
                        {
                            TreeNode note = new TreeNode("POINT:窗口" + Winlist[i]);
                            tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);

                            px = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_x;
                            py = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_y;

                            note.Nodes.Add("POINT:窗口" + Winlist[i] + "   " + "X=" + px.ToString("0.000") + ",Y=" + py.ToString("0.000"));


                        }
                        else if (type == 1)  //LINE
                        {
                            TreeNode note = new TreeNode("LINE:窗口" + Winlist[i]);
                            tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);

                            line_x1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x1;
                            line_y1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y1;
                            line_x2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x2;
                            line_y2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y2;

                            note.Nodes.Add("LINE:窗口" + Winlist[i] + "   " + "X1=" + line_x1.ToString("0.000") + ",Y1=" + line_y1.ToString("0.000") + ",X2=" + line_x2.ToString("0.000") + ",Y2=" + line_y2.ToString("0.000"));
                        }
                        else
                        {
                            TreeNode note = new TreeNode("数值:窗口" + Winlist[i]);
                            tree.Nodes[tree.Nodes.Count - 1].Nodes.Add(note);


                            double data = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_data;

                            note.Nodes.Add("数值:窗口" + Winlist[i] + "   " + "变量=" + data.ToString("0.000"));
                        }
                    }


                }
            }
            catch (System.Exception ex)
            {

            }
        }

        //获取point/line匹配结果信息
        public bool get_calculate_match_infom(CalaulateMeasureParameter parameter, int variable_no)
        {
            try
            {
                bool falg = true;


                /*comboBox_calculate_mode.Items.Add("生成坐标点");
                comboBox_calculate_mode.Items.Add("生成直线");
                comboBox_calculate_mode.Items.Add("选择坐标点输出");
                comboBox_calculate_mode.Items.Add("计算中点");
                comboBox_calculate_mode.Items.Add("点到点距离,与X轴夹角");
                comboBox_calculate_mode.Items.Add("点到直线距离");
                comboBox_calculate_mode.Items.Add("直线与直线距离");
                comboBox_calculate_mode.Items.Add("直线与直线交点");
                comboBox_calculate_mode.Items.Add("直线与直线夹角");
                comboBox_calculate_mode.Items.Add("直线与X轴夹角");
                comboBox_calculate_mode.Items.Add("直线与Y轴夹角");
                comboBox_calculate_mode.Items.Add("点到点X距离");
                comboBox_calculate_mode.Items.Add("点到点Y距离");
                comboBox_calculate_mode.Items.Add("两点生成直线");
                comboBox_calculate_mode.Items.Add("直线与圆交点");
                comboBox_calculate_mode.Items.Add("变量比较");*/


                switch (parameter.s_calculate_mode)
                {
                    case "计算中点":  //中点
                    case "点到点距离,与X轴夹角":  //点到点距离
                    case "点到点X距离":  //点到点X距离
                    case "点到点Y距离":  //点到点Y距离
                    case "两点生成直线": //两点生成直线
                        {
                            if (variable_no == 0)
                            {
                                if (parameter.data_mode1 != 0 || parameter.parent_node1 == "") falg = false;
                            }
                            else
                            {
                                if (parameter.data_mode2 != 0 || parameter.parent_node2 == "") falg = false;
                            }
                            break;
                        }
                    case "点到直线距离":  //点到直线距离
                        {
                            if (variable_no == 0)
                            {
                                if (parameter.data_mode1 != 0 || parameter.parent_node1 == "") falg = false;
                            }
                            else
                            {
                                if (parameter.data_mode2 != 1 || parameter.parent_node2 == "") falg = false;
                            }
                            break;
                        }
                    case "直线与直线距离":  //直线到直线距离
                    case "直线与直线交点":   //直线与直线交点
                    case "直线与直线夹角": //直线与直线夹角
                    case "计算中线": //计算中线
                        {
                            if (variable_no == 0)
                            {
                                if (parameter.data_mode1 != 1 || parameter.parent_node1 == "") falg = false;
                            }
                            else
                            {
                                if (parameter.data_mode2 != 1 || parameter.parent_node2 == "") falg = false;
                            }

                            break;
                        }
                    case "直线与X轴夹角":  //直线与X轴夹角
                    case "直线与Y轴夹角":  //直线与Y轴夹角
                        {
                            if (variable_no == 0)
                            {
                                if (parameter.data_mode1 != 1 || parameter.parent_node1 == "") falg = false;
                            }
                            break;
                        }
                    case "直线与圆交点": //直线与圆交点
                        {
                            if (variable_no == 0)
                            {
                                if (parameter.data_mode1 != 1 || parameter.parent_node1 == "") falg = false;
                            }
                            else
                            {
                                if (parameter.data_mode2 != 0 || parameter.parent_node2 == "") falg = false;
                            }
                            break;
                        }
                }

                return falg;
            }
            catch (System.Exception ex)
            {
                return false;
            }
        }

        public void display_tool_information(HObject origin_img, HTuple WindowHandle, string tool_name, int note_serial_number, int camera, int regedit_id, int WinNO)
        {
            try
            {
                int type;
                double px, py, line_px1, line_py1, line_px2, line_py2;
                px = py = line_px1 = line_py1 = line_px2 = line_py2 = 0;
                type = 0;

                HOperatorSet.SetWindowParam(WindowHandle, "flush", "true");

                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.DispObj(origin_img, WindowHandle);

                switch (tool_name)
                {
                    case "跟踪定位":
                        {
                            px = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_x[note_serial_number];
                            py = Memery_Operate.GetInstance.template_parameter[camera, regedit_id, WinNO].detect_point_y[note_serial_number];

                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.SetTposition(WindowHandle, py - 50, px - 100);
                            HOperatorSet.WriteString(WindowHandle, tool_name);
                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispCross(WindowHandle, py, px, 20, 0);

                            break;
                        }
                    case "边缘工具":
                        {

                            type = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_mode;

                            if (type == 0)
                            {
                                px = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_x[note_serial_number];
                                py = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_y[note_serial_number];

                                HOperatorSet.SetColor(WindowHandle, "green");
                                HOperatorSet.SetTposition(WindowHandle, py - 50, px - 100);
                                HOperatorSet.WriteString(WindowHandle, tool_name);
                                HOperatorSet.SetColor(WindowHandle, "red");
                                HOperatorSet.DispCross(WindowHandle, py, px, 20, 0);
                            }
                            else
                            {
                                line_px1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x1;
                                line_py1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y1;
                                line_px2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x2;
                                line_py2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y2;

                                HOperatorSet.SetColor(WindowHandle, "green");
                                HOperatorSet.SetTposition(WindowHandle, line_py1 - 50, line_px1);
                                HOperatorSet.WriteString(WindowHandle, tool_name);
                                HOperatorSet.SetColor(WindowHandle, "red");
                                HOperatorSet.DispLine(WindowHandle, line_py1, line_px1, line_py2, line_px2);
                            }
                            break;
                        }
                    case "拟合圆心":
                        {
                            px = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_x;
                            py = Memery_Operate.GetInstance.fitcircle_parameter[camera, regedit_id, WinNO].out_point_y;

                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.SetTposition(WindowHandle, py - 50, px - 100);
                            HOperatorSet.WriteString(WindowHandle, tool_name);
                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispCross(WindowHandle, py, px, 20, 0);

                            break;
                        }
                    case "面积检测":
                        {
                            px = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_x[note_serial_number];
                            py = Memery_Operate.GetInstance.area_parameter[camera, regedit_id, WinNO].array_point_y[note_serial_number];

                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.SetTposition(WindowHandle, py - 50, px - 100);
                            HOperatorSet.WriteString(WindowHandle, tool_name);
                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispCross(WindowHandle, py, px, 20, 0);
                            break;
                        }
                    case "字符识别":
                        {
                            px = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_px;
                            py = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_py;

                            HOperatorSet.SetColor(WindowHandle, "green");
                            HOperatorSet.SetTposition(WindowHandle, py - 50, px - 100);
                            HOperatorSet.WriteString(WindowHandle, tool_name);
                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispCross(WindowHandle, py, px, 20, 0);

                            break;
                        }
                    case "计算":
                        {
                            type = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_type;

                            if (type == 0)
                            {
                                px = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_x;
                                py = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_point_y;

                                HOperatorSet.SetColor(WindowHandle, "green");
                                HOperatorSet.SetTposition(WindowHandle, py - 50, px - 100);
                                HOperatorSet.WriteString(WindowHandle, tool_name);
                                HOperatorSet.SetColor(WindowHandle, "red");
                                HOperatorSet.DispCross(WindowHandle, py, px, 20, 0);
                            }
                            else if (type == 1)
                            {
                                line_px1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x1;
                                line_py1 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y1;
                                line_px2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_x2;
                                line_py2 = Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_line_y2;

                                HOperatorSet.SetColor(WindowHandle, "green");
                                HOperatorSet.SetTposition(WindowHandle, line_py1 - 50, line_px1);
                                HOperatorSet.WriteString(WindowHandle, tool_name);
                                HOperatorSet.SetColor(WindowHandle, "red");
                                HOperatorSet.DispLine(WindowHandle, line_py1, line_px1, line_py2, line_px2);
                            }
                            else
                            {
                                HOperatorSet.SetColor(WindowHandle, "green");
                                HOperatorSet.SetTposition(WindowHandle, 0, 0);
                                HOperatorSet.WriteString(WindowHandle, tool_name + ":" + Memery_Operate.GetInstance.calculate_parameter[camera, regedit_id, WinNO].out_data.ToString("0.000"));
                            }

                            break;
                        }
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        public bool get_tool_exist(CalaulateMeasureParameter parameter, int CameraNO, int RegeNO, int variable_no, bool RunMode, ref Get_Tool_Data tool_data)
        {
            try
            {
                bool flag = false;

                flag = get_calculate_match_infom(parameter, variable_no);

                if (flag)
                {
                    int WinNO = 0;
                    int node_serial_number = 0;
                    string variable_win_name, tool_name;
                    string CamName = "Cam" + (CameraNO + 1).ToString();
                    string RegeditImageName = "Regedit" + (RegeNO + 1).ToString();

                    if (variable_no == 0)
                    {
                        if (parameter.check_constant_v1 == 1)
                        {
                            tool_name = "计算";
                        }
                        else
                        {
                            variable_win_name = parameter.node_win_no1.ToString();
                            tool_name = parameter.parent_node1.ToString();

                            WinNO = parameter.node_win_no1;
                            node_serial_number = parameter.node_serial_number1;
                        }

                    }
                    else
                    {
                        if (parameter.check_constant_v2 == 1)
                        {
                            tool_name = "计算";
                        }
                        else
                        {
                            variable_win_name = parameter.node_win_no2.ToString();
                            tool_name = parameter.parent_node2.ToString();

                            WinNO = parameter.node_win_no2;
                            node_serial_number = parameter.node_serial_number2;
                        }

                    }

                    int type = 0;
                    double px, py, line_x1, line_y1, line_x2, line_y2;
                    px = py = line_x1 = line_y1 = line_x2 = line_y2 = 0;

                    switch (tool_name)
                    {
                        case "跟踪定位":
                            {
                                if (RunMode)
                                {
                                    tool_data.point_x = TemplateMatch.GetInstance.local_template_parameter[CameraNO].auto_run_detect_data.out_point_x[WinNO][node_serial_number];
                                    tool_data.point_y = TemplateMatch.GetInstance.local_template_parameter[CameraNO].auto_run_detect_data.out_point_y[WinNO][node_serial_number];
                                }
                                else
                                {
                                    //读取参数信息
                                    tool_data.point_x = Memery_Operate.GetInstance.template_parameter[CameraNO, RegeNO, WinNO].detect_point_x[node_serial_number];
                                    tool_data.point_y = Memery_Operate.GetInstance.template_parameter[CameraNO, RegeNO, WinNO].detect_point_y[node_serial_number];

                                }

                                flag = true;

                                break;
                            }
                        case "边缘工具":
                            {
                                type = Memery_Operate.GetInstance.edge_parameter[CameraNO, RegeNO, WinNO].edge_mode;

                                if (type == 0)  //坐标点
                                {
                                    if (RunMode)
                                    {
                                        tool_data.point_x = Edge_Measure.GetInstance.local_edge_parameter[CameraNO].auto_run_edge_out_data.out_point_x[WinNO][node_serial_number];
                                        tool_data.point_y = Edge_Measure.GetInstance.local_edge_parameter[CameraNO].auto_run_edge_out_data.out_point_y[WinNO][node_serial_number];
                                    }
                                    else
                                    {
                                        tool_data.point_x = Memery_Operate.GetInstance.edge_parameter[CameraNO, RegeNO, WinNO].detect_point_x[node_serial_number];
                                        tool_data.point_y = Memery_Operate.GetInstance.edge_parameter[CameraNO, RegeNO, WinNO].detect_point_y[node_serial_number];
                                    }

                                }
                                else   //直线
                                {
                                    if (RunMode)
                                    {
                                        tool_data.line_x1 = Edge_Measure.GetInstance.local_edge_parameter[CameraNO].auto_run_edge_out_data.out_line_x1[WinNO];
                                        tool_data.line_y1 = Edge_Measure.GetInstance.local_edge_parameter[CameraNO].auto_run_edge_out_data.out_line_y1[WinNO];
                                        tool_data.line_x2 = Edge_Measure.GetInstance.local_edge_parameter[CameraNO].auto_run_edge_out_data.out_line_x2[WinNO];
                                        tool_data.line_y2 = Edge_Measure.GetInstance.local_edge_parameter[CameraNO].auto_run_edge_out_data.out_line_y2[WinNO];

                                    }
                                    else
                                    {
                                        tool_data.line_x1 = Memery_Operate.GetInstance.edge_parameter[CameraNO, RegeNO, WinNO].detect_line_x1;
                                        tool_data.line_y1 = Memery_Operate.GetInstance.edge_parameter[CameraNO, RegeNO, WinNO].detect_line_y1;
                                        tool_data.line_x2 = Memery_Operate.GetInstance.edge_parameter[CameraNO, RegeNO, WinNO].detect_line_x2;
                                        tool_data.line_y2 = Memery_Operate.GetInstance.edge_parameter[CameraNO, RegeNO, WinNO].detect_line_y2;
                                    }

                                }
                                flag = true;

                                break;
                            }
                        case "拟合圆心":
                            {

                                if (RunMode)
                                {
                                    tool_data.point_x = FitCircle_Measure.GetInstance.local_fitcircle_parameter[CameraNO].auto_run_detect_data_out.out_point_x[WinNO];
                                    tool_data.point_y = FitCircle_Measure.GetInstance.local_fitcircle_parameter[CameraNO].auto_run_detect_data_out.out_point_y[WinNO];
                                }
                                else
                                {
                                    //读取参数信息
                                    tool_data.point_x = Memery_Operate.GetInstance.fitcircle_parameter[CameraNO, RegeNO, WinNO].out_point_x;
                                    tool_data.point_y = Memery_Operate.GetInstance.fitcircle_parameter[CameraNO, RegeNO, WinNO].out_point_y;

                                }

                                flag = true;

                                break;
                            }
                        case "面积检测":
                            {

                                if (RunMode)
                                {
                                    if (Area_Measure.GetInstance.local_area_parameter[CameraNO].auto_run_detect_data_out.array_point_x[WinNO] == null) tool_data.point_x = 0;
                                    else
                                    {
                                        if (node_serial_number > Area_Measure.GetInstance.local_area_parameter[CameraNO].auto_run_detect_data_out.array_point_x[WinNO].Count)
                                            tool_data.point_x = 0;
                                        else
                                            tool_data.point_x = Area_Measure.GetInstance.local_area_parameter[CameraNO].auto_run_detect_data_out.array_point_x[WinNO][node_serial_number];
                                    }

                                    if (Area_Measure.GetInstance.local_area_parameter[CameraNO].auto_run_detect_data_out.array_point_y[WinNO] == null) tool_data.point_y = 0;
                                    else
                                    {

                                        if (node_serial_number > Area_Measure.GetInstance.local_area_parameter[CameraNO].auto_run_detect_data_out.array_point_y[WinNO].Count)
                                            tool_data.point_y = 0;
                                        else
                                            tool_data.point_y = Area_Measure.GetInstance.local_area_parameter[CameraNO].auto_run_detect_data_out.array_point_y[WinNO][node_serial_number];

                                    }


                                }
                                else
                                {
                                    tool_data.point_x = Memery_Operate.GetInstance.area_parameter[CameraNO, RegeNO, WinNO].array_point_x[node_serial_number];
                                    tool_data.point_y = Memery_Operate.GetInstance.area_parameter[CameraNO, RegeNO, WinNO].array_point_y[node_serial_number];
                                }

                                flag = true;

                                break;
                            }
                        case "字符识别":
                            {
                                if (RunMode)
                                {
                                    tool_data.point_x = OCR_Measure.GetInstance.local_ocr_global_parameter[CameraNO].auto_run_detect_data_out.out_center_px[WinNO];
                                    tool_data.point_y = OCR_Measure.GetInstance.local_ocr_global_parameter[CameraNO].auto_run_detect_data_out.out_center_py[WinNO];
                                }
                                else
                                {
                                    tool_data.point_x = Memery_Operate.GetInstance.ocr_global_parameter[CameraNO, RegeNO, WinNO].out_center_px;
                                    tool_data.point_y = Memery_Operate.GetInstance.ocr_global_parameter[CameraNO, RegeNO, WinNO].out_center_py;
                                }

                                flag = true;

                                break;
                            }
                        case "计算":
                            {
                                bool b_constant = false;

                                if (variable_no == 0)
                                {
                                    if (parameter.check_constant_v1 == 1)
                                    {
                                        b_constant = true;
                                        tool_data.out_data = parameter.constant_v1;
                                    }
                                }
                                else
                                {
                                    if (parameter.check_constant_v2 == 1)
                                    {
                                        b_constant = true;
                                        tool_data.out_data = parameter.constant_v2;
                                    }
                                }

                                if (!b_constant)
                                {
                                    if (RunMode)
                                    {
                                        tool_data.point_x = local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_x[WinNO];
                                        tool_data.point_y = local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_y[WinNO];
                                        tool_data.line_x1 = local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x1[WinNO];
                                        tool_data.line_y1 = local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y1[WinNO];
                                        tool_data.line_x2 = local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x2[WinNO];
                                        tool_data.line_y2 = local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y2[WinNO];
                                        tool_data.out_data = local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO];
                                    }
                                    else   //设置画面
                                    {
                                        type = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_type;

                                        if (type == 0)
                                        {
                                            tool_data.point_x = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_point_x;
                                            tool_data.point_y = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_point_y;
                                        }
                                        else if (type == 1)
                                        {
                                            tool_data.line_x1 = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_line_x1;
                                            tool_data.line_y1 = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_line_y1;
                                            tool_data.line_x2 = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_line_x2;
                                            tool_data.line_y2 = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_line_y2;
                                        }
                                        else
                                        {
                                            tool_data.out_data = Memery_Operate.GetInstance.calculate_parameter[CameraNO, RegeNO, WinNO].out_data;
                                        }
                                    }
                                }

                                flag = true;

                                break;
                            }

                    }
                }


                return flag;
            }
            catch (System.Exception ex)
            {
                return false;
            }
        }

        private void display_win_imformation(HTuple WindowHandle, HTuple disp_x, HTuple disp_y, int camera, string win_data, bool win_flag)
        {
            try
            {
                if (win_data != "")
                {

                    if (win_flag) HOperatorSet.SetColor(WindowHandle, "green");
                    else HOperatorSet.SetColor(WindowHandle, "red");

                    //HOperatorSet.SetTposition(WindowHandle, disp_y, disp_x);
                    HOperatorSet.WriteString(WindowHandle, win_data);

                    HOperatorSet.NewLine(WindowHandle);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private double get_convert_angle(double input_angle, int angle_mode)
        {
            if (angle_mode == 0) return input_angle;

            if (angle_mode == 1)
            {
                //±180度数以内
                if (input_angle > 180) return input_angle - 360;
                if (input_angle < -180) return input_angle + 360;
            }

            return input_angle;

        }

        private void calculate_points(ref double input_ref_x, ref double input_ref_y, ref double input_x, ref double input_y, ref double deviation_x, ref double deviation_y, ref double deviation_dist, ref string p_deviation, ref string s_deviation, ref CalaulateMeasureParameter parameter, int CameraNO)
        {
            try
            {
                HTuple dist = null;

                double ref_robot_x, ref_robot_y, robot_x, robot_y;

                ref_robot_x = ref_robot_y = robot_x = robot_y = 0;


                p_deviation = s_deviation = "";

                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[CameraNO].scale_algorithm;
                double x_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].y_scale_data;


                //输出到坐标中去
                GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_pixel_x = input_x;
                GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_pixel_y = input_y;

                if (scale_algorithm == 1)  //是9点标定
                {
                    FileOP.coor_convert_scale(input_ref_x, input_ref_y, ref ref_robot_x, ref ref_robot_y, CameraNO);
                    FileOP.coor_convert_scale(input_x, input_y, ref robot_x, ref robot_y, CameraNO);

                    //计算位移距离 原始点与新的点之间的间距
                    HOperatorSet.DistancePp(ref_robot_y, ref_robot_x, robot_y, robot_x, out dist);
                    if (dist.Length == 0) dist = 0;
                    deviation_dist = dist.ToDArr()[0];

                }
                else
                {
                    ref_robot_x = input_ref_x * x_scale_data;
                    ref_robot_y = input_ref_y * y_scale_data;

                    robot_x = input_x * x_scale_data;
                    robot_y = input_y * y_scale_data;

                    //计算位移距离 原始点与新的点之间的间距
                    HOperatorSet.DistancePp(input_ref_y, input_ref_x, input_y, input_x, out dist);
                    if (dist.Length == 0) dist = 0;
                    deviation_dist = dist.ToDArr()[0] * x_scale_data;

                }

                //计算偏差量
                deviation_x = robot_x - ref_robot_x + parameter.point_x_offset;
                deviation_y = robot_y - ref_robot_y + parameter.point_y_offset;

                //赋值输出变量
                input_ref_x = ref_robot_x;
                input_ref_y = ref_robot_y;
                input_x = robot_x;
                input_y = robot_y;

                //XY坐标输出
                if (parameter.data_out_point_xy_apply == 1)
                {
                    //标定后坐标
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_x = robot_x + parameter.point_x_offset;
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_y = robot_y + parameter.point_y_offset;

                    //基准坐标
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_ref_actual_x = ref_robot_x;
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_ref_actual_y = ref_robot_y;
                }

                //X,Y偏差输出
                if (parameter.data_out_point_deviation_apply == 1)
                {
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_x = deviation_x;
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_y = deviation_y;

                    p_deviation = ",X偏差:" + deviation_x.ToString("0.000") + ",Y偏差:" + deviation_y.ToString("0.000");
                }

                //距离偏移量输出
                if (parameter.data_out_dist_deviation_apply == 1)
                {
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_dist = deviation_dist;

                    s_deviation = "偏差量:" + deviation_dist.ToString("0.000");
                }
            }
            catch (Exception)
            {


            }
        }


        private void calculate_angle(double input_ref_angle, ref double input_angle, ref double deviation_angle, ref string s_deviation, ref CalaulateMeasureParameter parameter, int CameraNO)
        {
            try
            {
                s_deviation = "";

                input_angle = get_convert_angle(input_angle, parameter.angle_calculate_mode) + parameter.angle_offset;
                deviation_angle = Convert.ToDouble(input_angle.ToString("0.000")) - input_ref_angle;

                //输出角度
                if (parameter.data_out_point_a_apply == 1)
                {
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = input_angle;
                }

                //输出角度偏差
                if (parameter.data_out_angle_deviation_apply == 1)
                {
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = deviation_angle;

                    s_deviation = ",偏差角度:" + deviation_angle.ToString("0.000");
                }

            }
            catch (Exception)
            {

            }
        }

        //读取补偿信息
        private void read_offset()
        {

        }

        private void calculate_dist(double input_ref_dist, ref double input_dist, ref double deviation_dist, ref string s_deviation, ref CalaulateMeasureParameter parameter, int CameraNO)
        {
            try
            {
                s_deviation = "";

                input_dist = input_dist + parameter.dist_offset + parameter.dist_global_offset;


                //判断区间补偿范围
                if (parameter.accurate_apply == 1)
                {
                    double diff_dist = parameter.accurate_stand - input_dist;

                    //判断区间补偿范围
                    for (int i = 0; i < SystemConfigure.GetInstance.system_accurate_offset[CameraNO].Count; i++)
                    {
                        if (diff_dist >= SystemConfigure.GetInstance.system_accurate_offset[CameraNO][i].lower && diff_dist <= SystemConfigure.GetInstance.system_accurate_offset[CameraNO][i].upper)
                        {
                            //满足区间范围
                            input_dist = input_dist + SystemConfigure.GetInstance.system_accurate_offset[CameraNO][i].offset;
                            break;
                        }
                    }
                }

                deviation_dist = Convert.ToDouble(input_dist.ToString("0.000")) - input_ref_dist;

                //输出距离
                if (parameter.data_out_dist_apply == 1)
                {
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_dist = input_dist;
                }

                //输出距离偏差
                if (parameter.data_out_dist_deviation_apply == 1)
                {
                    GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_dist = deviation_dist;

                    s_deviation = ",偏差距离:" + deviation_dist.ToString("0.000");
                }


            }
            catch (Exception)
            {

            }
        }

        private bool judgment_calculation(CalaulateMeasureParameter parameter, HTuple WindowHandle, HTuple dump_w_handle, bool b_save_identification)
        {
            bool results = true;

            try
            {
                if (parameter.check_point_x == 1)
                {
                    if (parameter.out_point_x > parameter.point_x_upper || parameter.out_point_x < parameter.point_x_lower)
                    {
                        //NG
                        results = false;
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                    }
                }
                if (parameter.check_point_y == 1)
                {
                    if (parameter.out_point_y > parameter.point_y_upper || parameter.out_point_y < parameter.point_y_lower)
                    {
                        //NG
                        results = false;
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                    }
                }

                if (parameter.check_angle == 1)
                {
                    if (parameter.detect_angle > parameter.angle_upper || parameter.detect_angle < parameter.angle_lower)
                    {
                        //NG
                        results = false;
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                    }
                }

                if (parameter.check_dist == 1)
                {
                    if (parameter.detect_dist > parameter.dist_upper || parameter.detect_dist < parameter.dist_lower)
                    {
                        //NG
                        results = false;
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                    }
                }

            }
            catch (Exception)
            {
                results = false;
            }

            return results;
        }
        public bool CalculateDeetctMeasure(HTuple WindowHandle, HTuple dump_w_handle, ref CalaulateMeasureParameter parameter, ListViewNF ListViewHandle, bool load_data, bool run_mode, int b_export_data, int CameraNO, int RegeNO, int WinNO)
        {
            bool tool_flag = true;

            try
            {
                HObject line, line1, line2, region_circle, region_circle1, ROI, affine_roi;
                bool win_exist = true;
                HTuple dist, dist1, angle, px, py, para, row_porj, column_porj, row, column, hom2d;
                double actual_x, actual_y, mid_pixel_x, mid_pixel_y, ref_x, ref_y, ref_dist, ref_angle, ref_robot_x, ref_robot_y, detect_angle, detect_dist, deviation_x, deviation_y, deviation_dist, deviation_angle;
                string dispflag, p_deviation, s_deviation;

                Get_Tool_Data variable_data1 = new Get_Tool_Data();
                Get_Tool_Data variable_data2 = new Get_Tool_Data();

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out line);
                HOperatorSet.GenEmptyObj(out line1);
                HOperatorSet.GenEmptyObj(out line2);
                HOperatorSet.GenEmptyObj(out region_circle);
                HOperatorSet.GenEmptyObj(out region_circle1);

                dist = angle = px = py = para = actual_x = actual_y = ref_robot_x = ref_robot_y = detect_dist = ref_dist = deviation_x = deviation_y = deviation_dist = detect_angle = deviation_angle = 0;
                ref_x = ref_y = 0;
                row_porj = column_porj = 0;
                s_deviation = p_deviation = "";

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_w_handle != null);

                string CamName = "Cam" + (CameraNO + 1).ToString();
                string RegeName = "Regedit" + (RegeNO + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\" + WinNO.ToString() + "\\";

                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[CameraNO].scale_algorithm;
                double x_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].y_scale_data;

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetLineWidth(WindowHandle, 1);
                if (b_save_identification)
                {
                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                    HOperatorSet.SetColor(dump_w_handle, "green");
                }

                if (parameter.coordinate > 0) hom2d = TemplateMatch.GetInstance.get_match_hom2d(CameraNO, parameter.coordinate - 1);
                else hom2d = null;


                //首先将模版坐标复制到变量中去
                GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_ref_pixel_x = parameter.detect_point_x;
                GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_ref_pixel_y = parameter.detect_point_y;

                //首先将输出参数信息清零
                parameter.out_apply = parameter.out_type = 0;
                parameter.out_point_x = parameter.out_point_y = parameter.out_dist = parameter.out_angle = 0;
                parameter.out_line_x1 = parameter.out_line_y1 = parameter.out_line_x2 = parameter.out_line_y2 = 0;

                switch (parameter.s_calculate_mode)
                {
                    case "生成坐标点":  //生成坐标点
                        {
                            if (read_roi(ref ROI, WindowHandle, 0, parameter.cam_select1, parameter.regedit_select1, WinNO, false))
                            {
                                //模板坐标
                                ref_robot_x = ref_x = parameter.detect_point_x;
                                ref_robot_y = ref_y = parameter.detect_point_y;

                                if (run_mode && parameter.coordinate != 0)
                                {
                                    if (hom2d != null) HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                                    else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                                }
                                else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);

                                HOperatorSet.GetRegionPoints(affine_roi, out row, out column);

                                region_circle.Dispose();
                                HOperatorSet.DilationCircle(affine_roi, out region_circle, 30);

                                //diaplay
                                HOperatorSet.SetDraw(WindowHandle, "margin");
                                HOperatorSet.SetColor(WindowHandle, "green");
                                HOperatorSet.DispObj(region_circle, WindowHandle);
                                HOperatorSet.DispCross(WindowHandle, row, column, 30, 0);
                                if (b_save_identification)
                                {
                                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                                    HOperatorSet.SetColor(dump_w_handle, "green");
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                    HOperatorSet.DispCross(dump_w_handle, row, column, 30, 0);
                                }

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 0;
                                parameter.detect_point_x = parameter.out_point_x = column.TupleSelect(0).ToDArr()[0];
                                parameter.detect_point_y = parameter.out_point_y = row.TupleSelect(0).ToDArr()[0];
                                parameter.detect_angle = parameter.out_angle = 0;
                                parameter.detect_dist = parameter.out_dist = 0;

                                //计算坐标数据
                                actual_x = parameter.out_point_x;
                                actual_y = parameter.out_point_y;
                                calculate_points(ref ref_x, ref ref_y, ref actual_x, ref actual_y, ref deviation_x, ref deviation_y, ref deviation_dist, ref p_deviation, ref s_deviation, ref parameter, CameraNO);

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_x[WinNO] = parameter.out_point_x;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_y[WinNO] = parameter.out_point_y;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "生成坐标 " + parameter.win_describe;
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("X=" + parameter.out_point_x.ToString("#0.000") + ",Y=" + parameter.out_point_y.ToString("#0.000") + p_deviation + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }
                            }
                            break;
                        }
                    case "生成直线":  //生成直线
                        {
                            if (read_roi(ref ROI, WindowHandle, 0, parameter.cam_select1, parameter.regedit_select1, WinNO, false))
                            {
                                HTuple new_line_x1, new_line_y1, new_line_x2, new_line_y2;
                                new_line_x1 = new_line_y1 = new_line_x2 = new_line_y2 = null;

                                new_line_x1 = parameter.roi_data.line_x1;
                                new_line_y1 = parameter.roi_data.line_y1;
                                new_line_x2 = parameter.roi_data.line_x2;
                                new_line_y2 = parameter.roi_data.line_y2;

                                if (run_mode && parameter.coordinate != 0)
                                {
                                    if (hom2d != null)
                                    {
                                        HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                                        HOperatorSet.AffineTransPixel(hom2d, new_line_y1, new_line_x1, out new_line_y1, out new_line_x1);
                                        HOperatorSet.AffineTransPixel(hom2d, new_line_y2, new_line_x2, out new_line_y2, out new_line_x2);

                                    }
                                    else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                                }
                                else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);

                                //显示直线
                                HOperatorSet.SetDraw(WindowHandle, "margin");
                                HOperatorSet.SetColor(WindowHandle, "blue");
                                HOperatorSet.DispObj(affine_roi, WindowHandle);
                                if (b_save_identification)
                                {
                                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                                    HOperatorSet.SetColor(dump_w_handle, "blue");
                                    HOperatorSet.DispObj(affine_roi, dump_w_handle);
                                }

                                //输出生成信息
                                parameter.out_apply = 1;
                                parameter.out_type = 1;
                                parameter.out_line_x1 = new_line_x1;
                                parameter.out_line_y1 = new_line_y1;
                                parameter.out_line_x2 = new_line_x2;
                                parameter.out_line_y2 = new_line_y2;

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x1[WinNO] = parameter.out_line_x1;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y1[WinNO] = parameter.out_line_y1;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x2[WinNO] = parameter.out_line_x2;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y2[WinNO] = parameter.out_line_y2;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "生成直线 " + parameter.win_describe;
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO);
                                    DATA.SubItems.Add("X1=" + parameter.out_line_x1.ToString("#0.000") + ",Y1=" + parameter.out_line_y1.ToString("#0.000") + "X1=" + parameter.out_line_x2.ToString("#0.000") + ",Y1=" + parameter.out_line_y2.ToString("#0.000"));
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }


                            }
                            break;
                        }
                    case "选择坐标点输出":  //选择坐标点输出
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1))
                            {
                                //模板坐标
                                ref_robot_x = ref_x = parameter.detect_point_x;
                                ref_robot_y = ref_y = parameter.detect_point_y;

                                HOperatorSet.SetDraw(WindowHandle, "margin");
                                HOperatorSet.SetColor(WindowHandle, "green");
                                HOperatorSet.DispCross(WindowHandle, variable_data1.point_y, variable_data1.point_x, 30, 0);
                                HOperatorSet.DispCircle(WindowHandle, variable_data1.point_y, variable_data1.point_x, 30);
                                if (b_save_identification)
                                {
                                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                                    HOperatorSet.SetColor(dump_w_handle, "green");
                                    HOperatorSet.DispCross(dump_w_handle, variable_data1.point_y, variable_data1.point_x, 30, 0);
                                    HOperatorSet.DispCircle(dump_w_handle, variable_data1.point_y, variable_data1.point_x, 30);
                                }

                                //输出生成信息
                                parameter.out_apply = 1;
                                parameter.out_type = 0;
                                actual_x = parameter.detect_point_x = parameter.out_point_x = variable_data1.point_x;
                                actual_y = parameter.detect_point_y = parameter.out_point_y = variable_data1.point_y;

                                //计算坐标数据
                                calculate_points(ref ref_x, ref ref_y, ref variable_data1.point_x, ref variable_data1.point_y, ref deviation_x, ref deviation_y, ref deviation_dist, ref p_deviation, ref s_deviation, ref parameter, CameraNO);

                                //输出到变量中去
                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_x[WinNO] = parameter.out_point_x;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_y[WinNO] = parameter.out_point_y;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "坐标输出 " + parameter.win_describe;
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("X:" + parameter.out_point_x.ToString("#0.000") + ",Y:" + parameter.out_point_y.ToString("#0.000") + p_deviation + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }
                            }
                            break;
                        }
                    case "计算中点":  //中点
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                //模板坐标
                                ref_robot_x = ref_x = parameter.detect_point_x;
                                ref_robot_y = ref_y = parameter.detect_point_y;

                                parameter.out_apply = 1;
                                parameter.out_type = 0;

                                //首先判断有没有数据为0，则直接NG
                                if ((variable_data1.point_x == 0 && variable_data1.point_y == 0) || (variable_data2.point_x == 0 && variable_data2.point_y == 0))
                                {
                                    tool_flag = false;
                                    HOperatorSet.SetColor(WindowHandle, "red");
                                    if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");

                                    parameter.out_apply = 1;
                                    parameter.out_type = 0;
                                    actual_x = parameter.detect_point_x = parameter.out_point_x = parameter.out_point_x = 0;
                                    actual_y = parameter.detect_point_y = parameter.out_point_y = parameter.out_point_y = 0;
                                }
                                else
                                {
                                    mid_pixel_x = (variable_data1.point_x + variable_data2.point_x) / 2;
                                    mid_pixel_y = (variable_data1.point_y + variable_data2.point_y) / 2;

                                    parameter.out_apply = 1;
                                    parameter.out_type = 0;
                                    actual_x = parameter.detect_point_x = parameter.out_point_x = parameter.out_point_x = mid_pixel_x;
                                    actual_y = parameter.detect_point_y = parameter.out_point_y = parameter.out_point_y = mid_pixel_y;

                                    calculate_points(ref ref_x, ref ref_y, ref actual_x, ref actual_y, ref deviation_x, ref deviation_y, ref deviation_dist, ref p_deviation, ref s_deviation, ref parameter, CameraNO);

                                    //公差判定
                                    if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                    HOperatorSet.DispCross(WindowHandle, mid_pixel_y, mid_pixel_x, 10, 0);
                                    HOperatorSet.DispCircle(WindowHandle, mid_pixel_y, mid_pixel_x, 30);
                                    HOperatorSet.DispLine(WindowHandle, variable_data1.point_y, variable_data1.point_x, variable_data2.point_y, variable_data2.point_x);
                                    if (b_save_identification)
                                    {
                                        HOperatorSet.DispCross(dump_w_handle, mid_pixel_y, mid_pixel_x, 10, 0);
                                        HOperatorSet.DispCircle(dump_w_handle, mid_pixel_y, mid_pixel_x, 30);
                                        HOperatorSet.DispLine(dump_w_handle, variable_data1.point_y, variable_data1.point_x, variable_data2.point_y, variable_data2.point_x);

                                    }

                                    if (run_mode)
                                    {
                                        local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_x[WinNO] = parameter.out_point_x;
                                        local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_y[WinNO] = parameter.out_point_y;
                                    }
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算-中点";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("X:" + parameter.out_point_x.ToString("#0.000") + ",Y:" + parameter.out_point_y.ToString("#0.000") + p_deviation + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                                }
                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }
                            break;
                        }
                    case "计算中线":    //计算中线
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                variable_data1.point_y = (variable_data1.line_y1 + variable_data1.line_y2) / 2;
                                variable_data1.point_x = (variable_data1.line_x1 + variable_data1.line_x2) / 2;

                                HTuple new_line_x1 = (variable_data1.line_x1 + variable_data2.line_x1) / 2;
                                HTuple new_line_y1 = (variable_data1.line_y1 + variable_data2.line_y1) / 2;
                                HTuple new_line_x2 = (variable_data1.line_x2 + variable_data2.line_x2) / 2;
                                HTuple new_line_y2 = (variable_data1.line_y2 + variable_data2.line_y2) / 2;

                                parameter.out_apply = 1;
                                parameter.out_type = 1;
                                parameter.out_line_x1 = new_line_x1;
                                parameter.out_line_y1 = new_line_y1;
                                parameter.out_line_x2 = new_line_x2;
                                parameter.out_line_y2 = new_line_y2;

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x1[WinNO] = parameter.out_line_x1;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y1[WinNO] = parameter.out_line_y1;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x2[WinNO] = parameter.out_line_x2;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y2[WinNO] = parameter.out_line_y2;
                                }

                                line.Dispose();
                                line1.Dispose();
                                line2.Dispose();
                                region_circle.Dispose();
                                HOperatorSet.GenRegionLine(out line, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2);
                                HOperatorSet.GenRegionLine(out line2, variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2);
                                HOperatorSet.GenRegionLine(out line1, new_line_y1, new_line_x1, new_line_y2, new_line_x2);

                                HOperatorSet.DispObj(line, WindowHandle);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                HOperatorSet.DispObj(line2, WindowHandle);


                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(line, dump_w_handle);
                                    HOperatorSet.DispObj(line1, dump_w_handle);
                                    HOperatorSet.DispObj(line2, dump_w_handle);

                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算-中线 " + parameter.win_describe;
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("X1=" + parameter.out_line_x1.ToString("#0.000") + ",Y1=" + parameter.out_line_y1.ToString("#0.000") + "X1=" + parameter.out_line_x2.ToString("#0.000") + ",Y1=" + parameter.out_line_y2.ToString("#0.000"));
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }
                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }
                            break;
                        }
                    case "点到点距离,与X轴夹角":  //点到点距离，与X轴夹角
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                ref_angle = parameter.detect_angle;
                                ref_dist = parameter.detect_dist;

                                //计算距离与角度
                                HOperatorSet.DistancePp(variable_data1.point_y, variable_data1.point_x, variable_data2.point_y, variable_data2.point_x, out dist);
                                HOperatorSet.AngleLl(variable_data1.point_y, variable_data1.point_x, variable_data2.point_y, variable_data2.point_x, 0, 0, 0, 100, out angle);

                                if (angle.Length == 0) angle = 0;
                                if (dist.Length == 0) dist = 0;
                                detect_angle = angle.ToDArr()[0] * 180 / Math.PI;      //角度
                                detect_dist = dist.ToDArr()[0] * x_scale_data;        //距离

                                calculate_angle(ref_angle, ref detect_angle, ref deviation_angle, ref s_deviation, ref parameter, CameraNO);
                                calculate_dist(ref_dist, ref detect_dist, ref deviation_dist, ref p_deviation, ref parameter, CameraNO);

                                parameter.detect_angle = parameter.out_angle = detect_angle;
                                parameter.detect_dist = parameter.out_dist = detect_dist;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_dist;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                line.Dispose();
                                HOperatorSet.GenRegionLine(out line, variable_data1.point_y, variable_data1.point_x, variable_data2.point_y, variable_data2.point_x);
                                HOperatorSet.DispObj(line, WindowHandle);
                                if (b_save_identification) HOperatorSet.DispObj(line, dump_w_handle);

                                region_circle.Dispose();
                                region_circle1.Dispose();
                                HOperatorSet.GenCircle(out region_circle, variable_data1.point_y, variable_data1.point_x, 10);
                                HOperatorSet.GenCircle(out region_circle1, variable_data2.point_y, variable_data2.point_x, 10);

                                HOperatorSet.DispObj(region_circle, WindowHandle);
                                HOperatorSet.DispObj(region_circle1, WindowHandle);
                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                    HOperatorSet.DispObj(region_circle1, dump_w_handle);
                                }

                                double disp_x = (variable_data1.point_x + variable_data2.point_x) / 2;
                                double disp_y = (variable_data1.point_y + variable_data2.point_y) / 2;
                                display_win_imformation(WindowHandle, disp_x, disp_y, CameraNO, parameter.win_describe + parameter.out_dist.ToString("#0.000"), tool_flag);

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }
                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算 " + parameter.win_describe;
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("距离:" + parameter.out_dist.ToString("#0.000") + ",角度:" + parameter.out_angle.ToString("0.000") + s_deviation + p_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }

                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }

                            break;
                        }
                    case "点到直线距离":  //点到直线距离
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                ref_dist = parameter.detect_dist;

                                //计算距离
                                HOperatorSet.DistancePl(variable_data1.point_y, variable_data1.point_x, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2, out dist);
                                HOperatorSet.ProjectionPl(variable_data1.point_y, variable_data1.point_x, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2, out row_porj, out column_porj);
                                if (dist.Length == 0) dist = 0;
                                detect_dist = dist.ToDArr()[0] * x_scale_data;

                                calculate_dist(ref_dist, ref detect_dist, ref deviation_dist, ref p_deviation, ref parameter, CameraNO);
                                parameter.out_dist = parameter.detect_dist = detect_dist;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_dist;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                line.Dispose();
                                line1.Dispose();
                                region_circle.Dispose();
                                HOperatorSet.GenRegionLine(out line, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2);
                                HOperatorSet.GenRegionLine(out line1, variable_data1.point_y, variable_data1.point_x, row_porj, column_porj);
                                HOperatorSet.GenCircle(out region_circle, variable_data1.point_y, variable_data1.point_x, 10);

                                HOperatorSet.DispObj(line, WindowHandle);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                HOperatorSet.DispObj(region_circle, WindowHandle);
                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(line, dump_w_handle);
                                    HOperatorSet.DispObj(line1, dump_w_handle);
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                }

                                HOperatorSet.GenRegionLine(out line1, variable_data2.line_y1, variable_data2.line_x1, row_porj, column_porj);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                if (b_save_identification) HOperatorSet.DispObj(line1, dump_w_handle);

                                HOperatorSet.GenRegionLine(out line1, variable_data2.line_y2, variable_data2.line_x2, row_porj, column_porj);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                if (b_save_identification) HOperatorSet.DispObj(line1, dump_w_handle);

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }

                                display_win_imformation(WindowHandle, column_porj, row_porj - 50, CameraNO, "距离:" + parameter.out_dist.ToString("#0.000"), tool_flag);

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("距离=" + parameter.out_dist.ToString("#0.000") + p_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }

                                if (run_mode)
                                {

                                }
                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }

                            break;
                        }
                    case "直线与直线距离":  //直线到直线距离
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {

                                variable_data1.point_y = (variable_data1.line_y1 + variable_data1.line_y2) / 2;
                                variable_data1.point_x = (variable_data1.line_x1 + variable_data1.line_x2) / 2;

                                HOperatorSet.DistancePl(variable_data1.point_y, variable_data1.point_x, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2, out dist);
                                HOperatorSet.ProjectionPl(variable_data1.point_y, variable_data1.point_x, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2, out row_porj, out column_porj);
                                if (dist.Length == 0) dist = 0;

                                if (WinNO == 0) detect_dist = dist.ToDArr()[0] * x_scale_data;
                                else detect_dist = dist.ToDArr()[0] * y_scale_data;

                                calculate_dist(ref_dist, ref detect_dist, ref deviation_dist, ref p_deviation, ref parameter, CameraNO);
                                parameter.out_dist = parameter.detect_dist = detect_dist;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_dist;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                line.Dispose();
                                line1.Dispose();
                                line2.Dispose();
                                region_circle.Dispose();
                                HOperatorSet.GenRegionLine(out line, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2);
                                HOperatorSet.GenRegionLine(out line2, variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2);
                                HOperatorSet.GenRegionLine(out line1, variable_data1.point_y, variable_data1.point_x, row_porj, column_porj);
                                HOperatorSet.GenCircle(out region_circle, variable_data1.point_y, variable_data1.point_x, 10);
                                HOperatorSet.DispObj(line, WindowHandle);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                HOperatorSet.DispObj(line2, WindowHandle);

                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(line, dump_w_handle);
                                    HOperatorSet.DispObj(line1, dump_w_handle);
                                    HOperatorSet.DispObj(line2, dump_w_handle);
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                }

                                HOperatorSet.GenRegionLine(out line1, variable_data2.line_y1, variable_data2.line_x1, row_porj, column_porj);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                if (b_save_identification) HOperatorSet.DispObj(line, dump_w_handle);

                                HOperatorSet.GenRegionLine(out line1, variable_data2.line_y2, variable_data2.line_x2, row_porj, column_porj);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                if (b_save_identification) HOperatorSet.DispObj(line, dump_w_handle);

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }


                                double disp_x = column_porj + 100;
                                double disp_y = row_porj;
                                display_win_imformation(WindowHandle, disp_x, disp_y, CameraNO, parameter.win_describe + parameter.out_dist.ToString("#0.000"), tool_flag);

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算 " + parameter.win_describe;
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("距离=" + parameter.detect_dist.ToString("#0.000") + p_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }

                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }

                            break;
                        }
                    case "直线与直线交点":  //直线与直线交点
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                //模板坐标
                                ref_robot_x = ref_x = parameter.detect_point_x;
                                ref_robot_y = ref_y = parameter.detect_point_y;

                                HOperatorSet.IntersectionLl(variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2, out py, out px, out para);
                                if (px.Length == 0 || py.Length == 0) px = py = 0;

                                //输出坐标点
                                parameter.out_apply = 1;
                                parameter.out_type = 0;
                                parameter.detect_point_x = parameter.out_point_x = px.ToDArr()[0];
                                parameter.detect_point_y = parameter.out_point_y = py.ToDArr()[0];

                                actual_x = parameter.out_point_x;
                                actual_y = parameter.out_point_y;
                                calculate_points(ref ref_x, ref ref_y, ref actual_x, ref actual_y, ref deviation_x, ref deviation_y, ref deviation_dist, ref p_deviation, ref s_deviation, ref parameter, CameraNO);

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                HOperatorSet.GenRegionLine(out line, variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2);
                                HOperatorSet.GenRegionLine(out line1, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2);

                                HOperatorSet.DispObj(line, WindowHandle);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(line, dump_w_handle);
                                    HOperatorSet.DispObj(line1, dump_w_handle);
                                }

                                region_circle.Dispose();
                                HOperatorSet.GenCircle(out region_circle, py, px, 10);
                                HOperatorSet.DispCross(WindowHandle, py, px, 50, 0);
                                HOperatorSet.DispObj(region_circle, WindowHandle);

                                if (b_save_identification)
                                {
                                    HOperatorSet.DispCross(dump_w_handle, py, px, 50, 0);
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                }

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_x[WinNO] = parameter.out_point_x;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_y[WinNO] = parameter.out_point_y;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算-交点";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("交点:X=" + parameter.out_point_x.ToString("#0.000") + ",Y=" + parameter.out_point_y.ToString("#0.000") + p_deviation + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                                }



                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }
                            break;
                        }
                    case "直线与直线夹角":  //直线与直线夹角
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {

                                ref_angle = parameter.detect_angle;

                                HOperatorSet.AngleLl(variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2, out angle);
                                if (angle.Length == 0) angle = 0;
                                detect_angle = angle.ToDArr()[0] * 180 / Math.PI;

                                calculate_angle(ref_angle, ref detect_angle, ref deviation_angle, ref s_deviation, ref parameter, CameraNO);
                                parameter.out_angle = parameter.detect_angle = detect_angle;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_angle;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                HOperatorSet.GenRegionLine(out line, variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2);
                                HOperatorSet.GenRegionLine(out line1, variable_data2.line_y1, variable_data2.line_x1, variable_data2.line_y2, variable_data2.line_x2);

                                HOperatorSet.DispObj(line, WindowHandle);
                                HOperatorSet.DispObj(line1, WindowHandle);
                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(line, dump_w_handle);
                                    HOperatorSet.DispObj(line1, dump_w_handle);
                                }

                                //输出到坐标中去
                                if (parameter.data_out_point_a_apply == 1) GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = parameter.out_angle;
                                if (parameter.data_out_angle_deviation_apply == 1) GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = deviation_angle;

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }
                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("角度=" + parameter.detect_angle.ToString("#0.000") + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                                }

                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }

                            break;
                        }
                    case "直线与X轴夹角":  //直线与X轴夹角
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1))
                            {
                                ref_angle = parameter.detect_angle;

                                HOperatorSet.AngleLl(variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2, 0, 0, 0, 100, out angle);

                                if (angle.Length == 0) angle = 0;
                                detect_angle = angle.ToDArr()[0] * 180 / Math.PI;

                                calculate_angle(ref_angle, ref detect_angle, ref deviation_angle, ref s_deviation, ref parameter, CameraNO);
                                parameter.out_angle = parameter.detect_angle = detect_angle;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_angle;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                HOperatorSet.GenRegionLine(out line, variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2);
                                HOperatorSet.DispObj(line, WindowHandle);
                                if (b_save_identification) HOperatorSet.DispObj(line, dump_w_handle);

                                //输出到坐标中去
                                if (parameter.data_out_point_a_apply == 1) GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = parameter.out_angle;
                                if (parameter.data_out_angle_deviation_apply == 1) GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = deviation_angle;

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("角度:" + parameter.out_angle.ToString("#0.000") + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                                }
                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }

                            break;
                        }
                    case "直线与Y轴夹角":  //直线与Y轴夹角
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1))
                            {
                                ref_angle = parameter.detect_angle;

                                HOperatorSet.AngleLl(variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2, 0, 0, 100, 0, out angle);

                                if (angle.Length == 0) angle = 0;
                                detect_angle = angle.ToDArr()[0] * 180 / Math.PI;

                                calculate_angle(ref_angle, ref detect_angle, ref deviation_angle, ref s_deviation, ref parameter, CameraNO);
                                parameter.out_angle = parameter.detect_angle = detect_angle;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_angle;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                HOperatorSet.GenRegionLine(out line, variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2);
                                HOperatorSet.DispObj(line, WindowHandle);
                                if (b_save_identification) HOperatorSet.DispObj(line, dump_w_handle);

                                //输出到坐标中去
                                if (parameter.data_out_point_a_apply == 1) GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = parameter.out_angle;
                                if (parameter.data_out_angle_deviation_apply == 1) GlobalVariables.tools_points_out[CameraNO, parameter.data_out_memery].data_out_actual_angle = parameter.out_angle - ref_angle;

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("角度:" + parameter.out_angle.ToString("#0.000") + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                                }

                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }
                            break;
                        }
                    case "点到点X距离":  //点到点X距离
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                ref_dist = parameter.detect_dist;

                                //计算垂线坐标
                                //HOperatorSet.ProjectionPl(variable_data2.out_point_y, variable_data2.out_point_x, variable_data1.out_point_y, variable_data1.out_point_x, variable_data1.out_point_y + 100 * Math.Sin(GlobalVariables.global_angle), variable_data1.out_point_x + 100 * Math.Cos(GlobalVariables.global_angle), out row_porj, out column_porj);
                                //HOperatorSet.DistancePp(variable_data1.point_y, variable_data1.point_x, row_porj, column_porj, out dist);

                                dist = Math.Abs(variable_data1.point_x - variable_data2.point_x);
                                if (dist.Length == 0) dist = 0;
                                detect_dist = dist.ToDArr()[0] * x_scale_data;

                                calculate_dist(ref_dist, ref detect_dist, ref deviation_dist, ref p_deviation, ref parameter, CameraNO);
                                parameter.out_dist = parameter.detect_dist = detect_dist;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_dist;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;


                                line.Dispose();
                                HOperatorSet.GenRegionLine(out line, variable_data1.point_y, variable_data1.point_x, variable_data1.point_y, variable_data2.point_x);
                                HOperatorSet.DispObj(line, WindowHandle);

                                region_circle.Dispose();
                                region_circle1.Dispose();
                                HOperatorSet.GenCircle(out region_circle, variable_data1.point_y, variable_data1.point_x, 10);
                                HOperatorSet.GenCircle(out region_circle1, variable_data2.point_y, variable_data2.point_x, 10);

                                HOperatorSet.DispObj(region_circle, WindowHandle);
                                HOperatorSet.DispObj(region_circle1, WindowHandle);
                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                    HOperatorSet.DispObj(region_circle1, dump_w_handle);
                                }

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("距离=" + parameter.out_dist.ToString("#0.000") + p_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }

                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }

                            break;
                        }
                    case "点到点Y距离":  //点到点Y距离
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                ref_dist = parameter.detect_dist;

                                //计算垂线坐标
                                // HOperatorSet.ProjectionPl(variable_data1.out_point_y, variable_data1.out_point_x, variable_data2.out_point_y, variable_data2.out_point_x, variable_data2.out_point_y + 100 * Math.Sin(GlobalVariables.global_angle), variable_data2.out_point_x + 100 * Math.Cos(GlobalVariables.global_angle), out row_porj, out column_porj);
                                //HOperatorSet.DistancePp(variable_data1.point_y, variable_data1.point_x, row_porj, column_porj, out dist);

                                dist = Math.Abs(variable_data1.point_y - variable_data2.point_y);
                                if (dist.Length == 0) dist = 0;
                                detect_dist = dist.ToDArr()[0] * y_scale_data;

                                calculate_dist(ref_dist, ref detect_dist, ref deviation_dist, ref p_deviation, ref parameter, CameraNO);
                                parameter.out_dist = parameter.detect_dist = detect_dist;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2; parameter.out_data = parameter.out_dist;

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                line.Dispose();
                                HOperatorSet.GenRegionLine(out line, variable_data1.point_y, variable_data1.point_x, variable_data2.point_y, variable_data1.point_x);
                                HOperatorSet.DispObj(line, WindowHandle);

                                region_circle.Dispose();
                                region_circle1.Dispose();
                                HOperatorSet.GenCircle(out region_circle, variable_data1.point_y, variable_data1.point_x, 10);
                                HOperatorSet.GenCircle(out region_circle1, variable_data2.point_y, variable_data2.point_x, 10);

                                HOperatorSet.DispObj(region_circle, WindowHandle);
                                HOperatorSet.DispObj(region_circle1, WindowHandle);
                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                    HOperatorSet.DispObj(region_circle1, dump_w_handle);
                                }

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("距离=" + parameter.detect_dist.ToString("#0.000"));
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;

                                }
                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }

                            break;
                        }
                    case "两点生成直线": //两点生成直线
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                //输出直线模式
                                parameter.out_apply = 1;
                                parameter.out_type = 1;

                                //首先判断有没有数据为0，则直接NG
                                if ((variable_data1.point_x == 0 && variable_data1.point_y == 0) || (variable_data2.point_x == 0 && variable_data2.point_y == 0))
                                {
                                    parameter.out_line_x1 = 0;
                                    parameter.out_line_y1 = 0;
                                    parameter.out_line_x2 = 0;
                                    parameter.out_line_y2 = 0;
                                }
                                else
                                {
                                    parameter.out_line_x1 = variable_data1.point_x;
                                    parameter.out_line_y1 = variable_data1.point_y;
                                    parameter.out_line_x2 = variable_data2.point_x;
                                    parameter.out_line_y2 = variable_data2.point_y;


                                    HOperatorSet.DispLine(WindowHandle, parameter.out_line_y1, parameter.out_line_x1, parameter.out_line_y2, parameter.out_line_x2);
                                    if (b_save_identification) HOperatorSet.DispLine(dump_w_handle, parameter.out_line_y1, parameter.out_line_x1, parameter.out_line_y2, parameter.out_line_x2);

                                    region_circle.Dispose();
                                    line.Dispose();
                                }

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x1[WinNO] = parameter.out_line_x1;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y1[WinNO] = parameter.out_line_y1;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_x2[WinNO] = parameter.out_line_x2;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_line_y2[WinNO] = parameter.out_line_y2;
                                }


                                //运行模式
                                if (run_mode && load_data)
                                {

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("两点生成直线 X1=" + parameter.out_line_x1.ToString("#0.000") + ",Y1=" + parameter.out_line_y1.ToString("#0.000") + ",X2=" + parameter.out_line_x2.ToString("#0.000") + ",Y2=" + parameter.out_line_y2.ToString("#0.000"));
                                    DATA.SubItems.Add("OK");
                                    ListViewHandle.Items.Add(DATA);
                                }


                            }
                            else
                            {
                                tool_flag = win_exist = false;
                            }
                            break;
                        }
                    case "直线与圆交点": //直线与圆的交点
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                //模板坐标
                                ref_robot_x = ref_x = parameter.detect_point_x;
                                ref_robot_y = ref_y = parameter.detect_point_y;

                                HOperatorSet.IntersectionLineCircle(variable_data1.point_y, variable_data1.point_x, variable_data1.line_y1, variable_data1.line_x1, variable_data2.line_y2, variable_data2.line_x2, variable_data2.circle_radius, 0, 6.28318, "positive", out py, out px);
                                if (px.Length == 0 || py.Length == 0) px = py = 0;

                                //取最近的点的那个坐标
                                if (px.Length > 1)
                                {
                                    HOperatorSet.DistancePp(py.TupleSelect(0), px.TupleSelect(0), variable_data1.line_y1, variable_data1.line_x1, out dist);
                                    HOperatorSet.DistancePp(py.TupleSelect(1), px.TupleSelect(1), variable_data1.line_y1, variable_data1.line_x1, out dist1);

                                    if (dist < dist1)
                                    {
                                        px = px.TupleSelect(0);
                                        py = py.TupleSelect(0);
                                    }
                                    else
                                    {
                                        px = px.TupleSelect(1);
                                        py = py.TupleSelect(1);
                                    }
                                }

                                //输出坐标点
                                parameter.out_apply = 1;
                                parameter.out_type = 0;
                                parameter.detect_point_x = parameter.out_point_x = px.ToDArr()[0];
                                parameter.detect_point_y = parameter.out_point_y = py.ToDArr()[0];


                                actual_x = parameter.out_point_x;
                                actual_y = parameter.out_point_y;
                                calculate_points(ref ref_x, ref ref_y, ref actual_x, ref actual_y, ref deviation_x, ref deviation_y, ref deviation_dist, ref p_deviation, ref s_deviation, ref parameter, CameraNO);

                                //公差判定
                                if (!judgment_calculation(parameter, WindowHandle, dump_w_handle, b_save_identification)) tool_flag = false;

                                line.Dispose();
                                region_circle.Dispose();
                                HOperatorSet.GenRegionLine(out line, variable_data1.line_y1, variable_data1.line_x1, variable_data1.line_y2, variable_data1.line_x2);
                                HOperatorSet.GenCircle(out region_circle, variable_data2.line_y1, variable_data2.line_x1, variable_data2.circle_radius);

                                HOperatorSet.DispObj(line, WindowHandle);
                                HOperatorSet.DispObj(region_circle, WindowHandle);
                                HOperatorSet.DispCross(WindowHandle, py, px, 100, 0);
                                HOperatorSet.DispObj(region_circle1, WindowHandle);

                                if (b_save_identification)
                                {
                                    HOperatorSet.DispObj(line, dump_w_handle);
                                    HOperatorSet.DispObj(region_circle, dump_w_handle);
                                    HOperatorSet.DispCross(dump_w_handle, py, px, 100, 0);
                                    HOperatorSet.DispObj(region_circle1, dump_w_handle);
                                }


                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_x[WinNO] = parameter.out_point_x;
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_point_y[WinNO] = parameter.out_point_y;
                                }


                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("交点:X=" + parameter.out_point_x.ToString("#0.000") + ",Y=" + parameter.out_point_y.ToString("#0.000") + p_deviation + s_deviation);
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                                }


                            }
                            break;
                        }
                    case "变量比较":
                        {
                            if (get_tool_exist(parameter, parameter.cam_select1, parameter.regedit_select1, 0, run_mode, ref variable_data1) && get_tool_exist(parameter, parameter.cam_select2, parameter.regedit_select2, 1, run_mode, ref variable_data2))
                            {
                                ref_angle = parameter.detect_angle;
                                ref_dist = parameter.detect_dist;

                                switch (parameter.calculate_operation)
                                {
                                    case 0:
                                        {
                                            if (parameter.variable_calculation_mode == 0) detect_angle = parameter.out_angle = variable_data1.out_data + variable_data2.out_data;
                                            else detect_dist = parameter.out_dist = variable_data1.out_data + variable_data2.out_data;
                                            break;
                                        }
                                    case 1:
                                        {
                                            if (parameter.variable_calculation_mode == 0) detect_angle = parameter.out_angle = variable_data1.out_data - variable_data2.out_data;
                                            else detect_dist = parameter.out_dist = variable_data1.out_data - variable_data2.out_data;

                                            break;
                                        }
                                    case 2:
                                        {
                                            if (parameter.variable_calculation_mode == 0) detect_angle = parameter.out_angle = variable_data1.out_data * variable_data2.out_data;
                                            else detect_dist = parameter.out_dist = variable_data1.out_data * variable_data2.out_data;

                                            break;
                                        }
                                    case 3:
                                        {
                                            if (parameter.variable_calculation_mode == 0) detect_angle = parameter.out_angle = variable_data1.out_data / variable_data2.out_data;
                                            else detect_dist = parameter.out_dist = variable_data1.out_data / variable_data2.out_data;

                                            break;
                                        }
                                    case 4:
                                        {
                                            if (parameter.variable_calculation_mode == 0) detect_angle = parameter.out_angle = Math.Abs(variable_data1.out_data + variable_data2.out_data);
                                            else detect_dist = parameter.out_dist = Math.Abs(variable_data1.out_data + variable_data2.out_data);

                                            break;
                                        }
                                    case 5:
                                        {
                                            if (parameter.variable_calculation_mode == 0) detect_angle = parameter.out_angle = Math.Abs(variable_data1.out_data - variable_data2.out_data);
                                            else detect_dist = parameter.out_dist = Math.Abs(variable_data1.out_data - variable_data2.out_data);

                                            break;
                                        }
                                    default: break;
                                }

                                if (parameter.variable_calculation_mode == 0)
                                {
                                    calculate_angle(ref_angle, ref detect_angle, ref deviation_angle, ref s_deviation, ref parameter, CameraNO);

                                    parameter.out_data = parameter.out_angle = parameter.detect_angle = detect_angle;

                                    //公差判定
                                    if (parameter.check_angle == 1)
                                    {
                                        if (parameter.detect_angle > parameter.angle_upper || parameter.detect_angle < parameter.angle_lower)
                                        {
                                            //NG
                                            tool_flag = false;
                                            HOperatorSet.SetColor(WindowHandle, "red");
                                            if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                                        }
                                    }


                                }
                                else
                                {
                                    calculate_dist(ref_dist, ref detect_dist, ref deviation_dist, ref p_deviation, ref parameter, CameraNO);
                                    parameter.out_data = parameter.out_dist = parameter.detect_dist = detect_dist;

                                    //公差判定
                                    if (parameter.check_dist == 1)
                                    {
                                        if (parameter.detect_dist > parameter.dist_upper || parameter.detect_dist < parameter.dist_lower)
                                        {
                                            //NG
                                            tool_flag = false;
                                            HOperatorSet.SetColor(WindowHandle, "red");
                                            if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                                        }
                                    }
                                }

                                parameter.detect_point_x = parameter.detect_point_y = parameter.out_point_x = parameter.out_point_y = 0;

                                //输出信息
                                parameter.out_apply = 1; parameter.out_type = 2;

                                if (run_mode)
                                {
                                    local_calculate_parameter[CameraNO].auto_run_detect_data_out.out_data[WinNO] = parameter.out_data;
                                }

                                //运行模式
                                if (run_mode && load_data)
                                {
                                    if (tool_flag) dispflag = "OK";
                                    else dispflag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "计算";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                                    DATA.SubItems.Add("变量比较:结果=" + parameter.out_data.ToString("0.000"));
                                    DATA.SubItems.Add(dispflag);
                                    ListViewHandle.Items.Add(DATA);

                                    if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                                }



                            }
                            break;
                        }
                }
                if (!win_exist)   //窗口不存在
                {
                    if (run_mode && load_data)
                    {
                        dispflag = "NG";
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "计算";
                        DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                        DATA.SubItems.Add("窗口" + WinNO.ToString());
                        DATA.SubItems.Add("窗口不存在,请重新配置计算窗口");
                        DATA.SubItems.Add(dispflag);
                        ListViewHandle.Items.Add(DATA);

                        if (!tool_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }
                }

            }
            catch (System.Exception ex)
            {
                tool_flag = false;
            }

            return tool_flag;
        }


        public bool run_calculate_detect(HTuple WindowHandle, HTuple dump_w_handle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            bool CalculateFlag = true;

            try
            {
                int WinNO = 0;
                string FilePath, CamName, RegeName;
                List<string> Winlist = new List<string>();

                CalaulateMeasureParameter parameter = new CalaulateMeasureParameter();

                tool_results[camera] = true;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\calculate_measure\\";
                FileOP.GetFolderName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    ReadPara(0, camera, regedit_id, WinNO);

                    parameter = local_calculate_parameter[camera];

                    if (!CalculateDeetctMeasure(WindowHandle, dump_w_handle, ref parameter, ListViewHandle, load_data, true, b_export_data, camera, regedit_id, WinNO))
                    {
                        CalculateFlag = tool_results[camera] = false;

                        //如果是单独输出IO的，则需要配置端口NG状态
                        if (parameter.io_select != 0) b_io_ng_out[camera, parameter.io_select - 1] = true;

                    }

                }//for
            }
            catch (System.Exception ex)
            {
                CalculateFlag = tool_results[camera] = false;
            }

            if (CalculateFlag) return true;
            else return false;
        }
    }

    public class CalaulateMeasureParameter
    {
        public ROI_DATA roi_data = new ROI_DATA();

        public int accurate_apply { get; set; } = 0;
        public double accurate_stand { get; set; } = 0;
        public int io_select { get; set; } = 0;
        public string win_describe { get; set; } = "";
        public int coordinate { get; set; } = 0;
        public int color_img_memery { get; set; } = 0;    //彩色图片内存
        public int calculate_mode { get; set; } = 0;
        public int calculate_operation { get; set; } = 0;
        public string s_calculate_mode { get; set; } = "";

        public int angle_calculate_mode { get; set; } = 0;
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
        public double dist_global_offset { get; set; } = 0;
        public double dist_lower { get; set; } = 0;
        public double dist_upper { get; set; } = 1000;

        public double angle_offset { get; set; } = 0;
        public double angle_lower { get; set; } = 0;
        public double angle_upper { get; set; } = 1000;


        //坐标信息
        public int cam_select1 { get; set; } = 0;
        public int regedit_select1 { get; set; } = 0;
        public string parent_node1 { get; set; } = "";       //工具名称1
        public int data_mode1 { get; set; } = 0;           //变量类型1  0:POINT  1:LINE
        public int node_win_no1 { get; set; } = 0;          //工具窗口号1
        public int node_serial_number1 { get; set; } = 0;   //坐标索引1
        public string s_ocr_data1 { get; set; } = "";

        public int cam_select2 { get; set; } = 0;
        public int regedit_select2 { get; set; } = 0;
        public string parent_node2 { get; set; } = "";      //工具名称2
        public int data_mode2 { get; set; } = 0;           //变量类型2  0:POINT  1:LINE
        public int node_win_no2 { get; set; } = 0;         //工具窗口号2
        public int node_serial_number2 { get; set; } = 0;  //坐标索引2
        public string s_ocr_data2 { get; set; } = "";

        public int data_out_point_xy_apply { get; set; } = 0;     //X坐标输出
        public int data_out_point_a_apply { get; set; } = 0;     //角度输出
        public int data_out_point_deviation_apply { get; set; } = 0;
        public int data_out_angle_deviation_apply { get; set; } = 0;
        public int data_out_dist_apply { get; set; } = 0;
        public int data_out_dist_deviation_apply { get; set; } = 0;

        public int data_out_memery { get; set; } = 0;
        public int check_constant_v1 { get; set; } = 0;
        public int check_constant_v2 { get; set; } = 0;
        public double constant_v1 { get; set; } = 0;
        public double constant_v2 { get; set; } = 0;

        //测量数据
        public double detect_point_x { get; set; } = 0;
        public double detect_point_y { get; set; } = 0;
        public double detect_angle { get; set; } = 0;
        public double detect_dist { get; set; } = 0;

        public int out_apply { get; set; } = 0;      //是否输出数据了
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

        public CalaulateMeasureParameter_Run_Out auto_run_detect_data_out = new CalaulateMeasureParameter_Run_Out();

    };

    public class ROI_DATA
    {
        public HObject ROI;

        public double point_x { get; set; } = 0;
        public double point_y { get; set; } = 0;
        public double line_x1 { get; set; } = 0;
        public double line_y1 { get; set; } = 0;
        public double line_x2 { get; set; } = 0;
        public double line_y2 { get; set; } = 0;
    };

    public class CalaulateMeasureParameter_Run_Out
    {
        //输出数据
        public int[] out_apply = new int[Memery_Operate.define_win_no];
        public int[] out_type = new int[Memery_Operate.define_win_no];

        public double[] out_point_x = new double[Memery_Operate.define_win_no];
        public double[] out_point_y = new double[Memery_Operate.define_win_no];
        public double[] out_angle = new double[Memery_Operate.define_win_no];
        public double[] out_dist = new double[Memery_Operate.define_win_no];
        public double[] out_data = new double[Memery_Operate.define_win_no];

        public double[] out_line_x1 = new double[Memery_Operate.define_win_no];
        public double[] out_line_y1 = new double[Memery_Operate.define_win_no];
        public double[] out_line_x2 = new double[Memery_Operate.define_win_no];
        public double[] out_line_y2 = new double[Memery_Operate.define_win_no];

        public double[] out_circle_radius = new double[Memery_Operate.define_win_no];
        public string[] out_s_out_data = new string[Memery_Operate.define_win_no];
    };
}
