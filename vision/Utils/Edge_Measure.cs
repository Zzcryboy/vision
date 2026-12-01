using ChoiceTech.Halcon.Control;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using vision.Service;

namespace vision
{
    class Edge_Measure
    {

        private static Edge_Measure _instance = null;
        public static Edge_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Edge_Measure();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;

        //创建局部变量参数信息
        public EdgeMeasureParameter[] local_edge_parameter = new EdgeMeasureParameter[Memery_Operate.define_camera_no];

        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];          //存放跟踪定位结果

        FileOperate FileOP = new FileOperate();
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        public Edge_Measure()
        {

        }

        public void _init(int program)
        {
            b_init = true;

            for (int i = 0; i < Memery_Operate.define_camera_no; i++)
            {
                local_edge_parameter[i] = new EdgeMeasureParameter();
                local_edge_parameter[i].auto_run_edge_out_data = new EdgeMeasureOutData();

                for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                {
                    for (int k = 0; k < Memery_Operate.define_win_no; k++)
                    {
                        Memery_Operate.GetInstance.edge_parameter[i, j, k] = new Memery_Operate.EdgeMeasureParameter();

                    }
                }

            }

            HObject _object;
            HTuple _tuple;
            List<string> cam_list = new List<string>();
            List<string> regedit_list = new List<string>();
            List<string> win_list = new List<string>();
            int cam_no, regedit_no, win_no;

            HOperatorSet.GenEmptyObj(out _object);
            _tuple = null;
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

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\edge_measure\\";
                    FileOP.GetFolderName(FilePath, ref win_list);
                    for (int k = 0; k < win_list.Count; k++)  //for win
                    {
                        win_no = Convert.ToInt16(win_list[k]);

                        if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                        {
                            //读取全局参数
                            read_roi(ref _object, null, program, cam_no, regedit_no, win_no, false);
                            read_roi_parameter(program, cam_no, regedit_no, win_no, false);
                            read_edge_parameter(program, cam_no, regedit_no, win_no);
                            read_edge_metrologyhandle(ref _tuple, program, cam_no, regedit_no, win_no);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\";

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
        public void preview_scale_img(HObject origin, HTuple WindowHandle, EdgeMeasureParameter edgepara, HWindow_Final viewController)
        {
            try
            {
                HObject scale_img;

                HOperatorSet.GenEmptyObj(out scale_img);

                if (edgepara.CheckImageProcess == 1)
                {
                    scale_img.Dispose();
                    HOperatorSet.ScaleImage(origin, out scale_img, edgepara.Mult, edgepara.Add);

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

        public void save_roi_parameter(HObject EdgePosROI, int camera, int regedit_id, string WinListName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNO = Convert.ToInt16(WinListName);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinListName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                //保存ROI
                string FileName = "EdgePosROI.reg";
                HOperatorSet.WriteRegion(EdgePosROI, FilePath + FileName);

                HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ROI);
                Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                HOperatorSet.CopyObj(EdgePosROI, out Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ROI, 1, -1);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement roi_parameter_offset = new XElement("roi_parameter_offset", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Offset);
                XElement roi_parameter_Shift = new XElement("roi_parameter_Shift", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Shift);
                XElement roi_parameter_ElementWidth = new XElement("roi_parameter_ElementWidth", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ElementWidth);
                XElement roi_parameter_Rectangle2_Row = new XElement("roi_parameter_Rectangle2_Row", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Row);
                XElement roi_parameter_Rectangle2_Column = new XElement("roi_parameter_Rectangle2_Column", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Column);
                XElement roi_parameter_Rectangle2_Phi = new XElement("roi_parameter_Rectangle2_Phi", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Phi);
                XElement roi_parameter_Rectangle2_Length1 = new XElement("roi_parameter_Rectangle2_Length1", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length1);
                XElement roi_parameter_Rectangle2_Length2 = new XElement("roi_parameter_Rectangle2_Length2", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length2);
                XElement roi_parameter_line_row1 = new XElement("roi_parameter_line_row1", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row1);
                XElement roi_parameter_line_column1 = new XElement("roi_parameter_line_column1", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column1);
                XElement roi_parameter_line_row2 = new XElement("roi_parameter_line_row2", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row2);
                XElement roi_parameter_line_column2 = new XElement("roi_parameter_line_column2", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column2);

                root_xel.Add(roi_parameter_offset);
                root_xel.Add(roi_parameter_Shift);
                root_xel.Add(roi_parameter_ElementWidth);
                root_xel.Add(roi_parameter_Rectangle2_Row);
                root_xel.Add(roi_parameter_Rectangle2_Column);
                root_xel.Add(roi_parameter_Rectangle2_Phi);
                root_xel.Add(roi_parameter_Rectangle2_Length1);
                root_xel.Add(roi_parameter_Rectangle2_Length2);
                root_xel.Add(roi_parameter_line_row1);
                root_xel.Add(roi_parameter_line_column1);
                root_xel.Add(roi_parameter_line_row2);
                root_xel.Add(roi_parameter_line_column2);

                XDoc.Add(root_xel);

                FileName = "EdgeROIPara.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }

        }

        public void read_roi(ref HObject EdgePosROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, bool display)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinNO.ToString() + "\\";
                string FileName = "EdgePosROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out EdgePosROI);
                    EdgePosROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out EdgePosROI, FilePath + FileName);

                        if (b_init)
                        {
                            HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ROI);
                            Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(EdgePosROI, out Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ROI, out EdgePosROI, 1, -1);
                    }

                    if (display)  //是设定模式
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.DispObj(EdgePosROI, WindowHandle);
                    }
                }
                else
                {
                    EdgePosROI = null;
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void read_roi_parameter(int program, int camera, int regedit_id, int WinNO, bool set_mode)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)  //如果是初始模式或者低速模式
                {
                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();

                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "EdgeROIPara.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("roi_parameter_offset") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Offset = Convert.ToInt16(root_xele.Element("roi_parameter_offset").Value);
                        if (root_xele.Element("roi_parameter_Shift") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Shift = Convert.ToInt16(root_xele.Element("roi_parameter_Shift").Value);
                        if (root_xele.Element("roi_parameter_ElementWidth") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ElementWidth = Convert.ToInt16(root_xele.Element("roi_parameter_ElementWidth").Value);
                        if (root_xele.Element("roi_parameter_Rectangle2_Row") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Row = Convert.ToDouble(root_xele.Element("roi_parameter_Rectangle2_Row").Value);
                        if (root_xele.Element("roi_parameter_Rectangle2_Column") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Column = Convert.ToDouble(root_xele.Element("roi_parameter_Rectangle2_Column").Value);
                        if (root_xele.Element("roi_parameter_Rectangle2_Phi") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Phi = Convert.ToDouble(root_xele.Element("roi_parameter_Rectangle2_Phi").Value);
                        if (root_xele.Element("roi_parameter_Rectangle2_Length1") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length1 = Convert.ToDouble(root_xele.Element("roi_parameter_Rectangle2_Length1").Value);
                        if (root_xele.Element("roi_parameter_Rectangle2_Length2") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length2 = Convert.ToDouble(root_xele.Element("roi_parameter_Rectangle2_Length2").Value);
                        if (root_xele.Element("roi_parameter_line_row1") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row1 = Convert.ToDouble(root_xele.Element("roi_parameter_line_row1").Value);
                        if (root_xele.Element("roi_parameter_line_column1") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column1 = Convert.ToDouble(root_xele.Element("roi_parameter_line_column1").Value);
                        if (root_xele.Element("roi_parameter_line_row2") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row2 = Convert.ToDouble(root_xele.Element("roi_parameter_line_row2").Value);
                        if (root_xele.Element("roi_parameter_line_column2") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column2 = Convert.ToDouble(root_xele.Element("roi_parameter_line_column2").Value);
                    }
                }

                local_edge_parameter[camera].roi_parameter.Offset = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Offset;
                local_edge_parameter[camera].roi_parameter.Shift = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Shift;
                local_edge_parameter[camera].roi_parameter.ElementWidth = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].ElementWidth;

                local_edge_parameter[camera].roi_parameter.Rectangle2_Row = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Row;
                local_edge_parameter[camera].roi_parameter.Rectangle2_Column = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Column;
                local_edge_parameter[camera].roi_parameter.Rectangle2_Phi = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Phi;
                local_edge_parameter[camera].roi_parameter.Rectangle2_Length1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length1;
                local_edge_parameter[camera].roi_parameter.Rectangle2_Length2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length2;

                local_edge_parameter[camera].roi_parameter.line_row1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row1;
                local_edge_parameter[camera].roi_parameter.line_column1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column1;
                local_edge_parameter[camera].roi_parameter.line_row2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row2;
                local_edge_parameter[camera].roi_parameter.line_column2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column2;

                if (set_mode)
                {
                    CameraOperate.GetInstance.rect2_Row = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Row;
                    CameraOperate.GetInstance.rect2_Column = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Column;
                    CameraOperate.GetInstance.rect2_Phi = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Phi;
                    CameraOperate.GetInstance.rect2_Length1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length1;
                    CameraOperate.GetInstance.rect2_Length2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Rectangle2_Length2;
                    CameraOperate.GetInstance.line_row1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row1;
                    CameraOperate.GetInstance.line_column1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column1;
                    CameraOperate.GetInstance.line_row2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_row2;
                    CameraOperate.GetInstance.line_column2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].line_column2;
                }



            }
            catch (System.Exception ex)
            {

            }

        }


        public void write_roi_xlm(int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinName + "\\";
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


        public void read_edge_metrologyhandle(ref HTuple MetrologyHandle, int program, int camera, int regedit_id, int WinNO)
        {
            try
            {


                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinNO.ToString() + "\\";
                string FileName = "edge.mtr";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadMetrologyModel(FilePath + FileName, out MetrologyHandle);

                        if (b_init) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].MetrologyHandle = MetrologyHandle;
                    }
                    else
                    {
                        MetrologyHandle = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].MetrologyHandle;
                    }

                }

            }
            catch (System.Exception ex)
            {
            }

        }

        public void save_edge_parameter(int camera, int regedit_id, string WinListName)
        {
            try
            {

                string CamName, RegeName;
                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNO = Convert.ToInt16(WinListName);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinListName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement edge_mode = new XElement("edge_mode", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_mode);
                XElement edge_sigma = new XElement("edge_sigma", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_sigma);
                XElement edge_threshold = new XElement("edge_threshold", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_threshold);
                XElement edge_transition = new XElement("edge_transition", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_transition);
                XElement edge_select = new XElement("edge_select", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_select);
                XElement edge_width_mode = new XElement("edge_width_mode", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_width_mode);
                XElement x_point_judge = new XElement("x_point_judge", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_judge);
                XElement y_point_judge = new XElement("y_point_judge", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_judge);
                XElement x_point_lower = new XElement("x_point_lower", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_lower);
                XElement x_point_upper = new XElement("x_point_upper", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_upper);
                XElement y_point_lower = new XElement("y_point_lower", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_lower);
                XElement y_point_upper = new XElement("y_point_upper", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_upper);
                XElement edge_count_judge = new XElement("edge_count_judge", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_judge);
                XElement edge_count_detect = new XElement("edge_count_detect", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_detect);
                XElement edge_count_lower = new XElement("edge_count_lower", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_lower);
                XElement edge_count_upper = new XElement("edge_count_upper", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_upper);
                XElement dist_judge = new XElement("dist_judge", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_judge);
                XElement dist_offset = new XElement("dist_offset", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_offset);
                XElement dist_detect_min = new XElement("dist_detect_min", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_detect_min);
                XElement dist_detect_max = new XElement("dist_detect_max", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_detect_max);
                XElement dist_lower = new XElement("dist_lower", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_lower);
                XElement dist_upper = new XElement("dist_upper", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_upper);
                XElement fitline_judge = new XElement("fitline_judge", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_judge);
                XElement fitline_detect_min = new XElement("fitline_detect_min", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_detect_min);
                XElement fitline_detect_max = new XElement("fitline_detect_max", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_detect_max);
                XElement fitline_lower = new XElement("fitline_lower", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_lower);
                XElement fitline_upper = new XElement("fitline_upper", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_upper);
                XElement out_edge_peak = new XElement("out_edge_peak", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_edge_peak);
                XElement display_cross = new XElement("display_cross", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].display_cross);
                XElement out_center_apply = new XElement("out_center_apply", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_center_apply);
                XElement out_deviation_center_apply = new XElement("out_deviation_center_apply", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_deviation_center_apply);
                XElement out_line_apply = new XElement("out_line_apply", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_line_apply);
                XElement data_out_memery = new XElement("data_out_memery", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].data_out_memery);
                XElement accurate_apply = new XElement("accurate_apply", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].accurate_apply);
                XElement accurate_stand = new XElement("accurate_stand", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].accurate_stand);

                //保存边缘检测的参数
                XElement root_out = new XElement("out_put");
                XElement root_px = new XElement("px_array");
                int i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_x)
                {
                    i_count++;
                    XElement column_data = new XElement("px" + i_count.ToString(), item);
                    root_px.Add(column_data);
                }
                root_out.Add(root_px);

                XElement root_py = new XElement("py_array");
                i_count = 0;
                foreach (var item in Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_y)
                {
                    i_count++;
                    XElement column_data = new XElement("py" + i_count.ToString(), item);
                    root_py.Add(column_data);
                }
                root_out.Add(root_py);
                //添加拟合直线数据
                XElement root_line = new XElement("Line");
                XElement line_x1 = new XElement("linx_x1", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x1);
                XElement line_y1 = new XElement("linx_y1", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y1);
                XElement line_x2 = new XElement("linx_x2", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x2);
                XElement line_y2 = new XElement("linx_y2", Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y2);
                root_line.Add(line_x1);
                root_line.Add(line_y1);
                root_line.Add(line_x2);
                root_line.Add(line_y2);
                root_out.Add(root_line);



                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(edge_mode);
                root_xel.Add(edge_sigma);
                root_xel.Add(edge_threshold);
                root_xel.Add(edge_transition);
                root_xel.Add(edge_select);
                root_xel.Add(edge_width_mode);
                root_xel.Add(x_point_judge);
                root_xel.Add(y_point_judge);
                root_xel.Add(x_point_lower);
                root_xel.Add(x_point_upper);
                root_xel.Add(y_point_lower);
                root_xel.Add(y_point_upper);
                root_xel.Add(edge_count_judge);
                root_xel.Add(edge_count_detect);
                root_xel.Add(edge_count_lower);
                root_xel.Add(edge_count_upper);
                root_xel.Add(dist_judge);
                root_xel.Add(dist_offset);
                root_xel.Add(dist_detect_min);
                root_xel.Add(dist_detect_max);
                root_xel.Add(dist_lower);
                root_xel.Add(dist_upper);
                root_xel.Add(fitline_judge);
                root_xel.Add(fitline_detect_min);
                root_xel.Add(fitline_detect_max);
                root_xel.Add(fitline_lower);
                root_xel.Add(fitline_upper);
                root_xel.Add(out_edge_peak);
                root_xel.Add(display_cross);
                root_xel.Add(out_center_apply);
                root_xel.Add(out_deviation_center_apply);
                root_xel.Add(out_line_apply);
                root_xel.Add(data_out_memery);
                root_xel.Add(accurate_apply);
                root_xel.Add(accurate_stand);

                root_xel.Add(root_out);

                XDoc.Add(root_xel);

                string FileName = "EdgePosPara.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {

            }

        }

        public void read_edge_parameter(int program, int camera, int regedit_id, int WinNO)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {

                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "EdgePosPara.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("edge_mode") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_mode = Convert.ToInt16(root_xele.Element("edge_mode").Value);
                        if (root_xele.Element("edge_sigma") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_sigma = Convert.ToDouble(root_xele.Element("edge_sigma").Value);
                        if (root_xele.Element("edge_threshold") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_threshold = Convert.ToDouble(root_xele.Element("edge_threshold").Value);
                        if (root_xele.Element("edge_transition") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_transition = Convert.ToInt16(root_xele.Element("edge_transition").Value);
                        if (root_xele.Element("edge_select") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_select = Convert.ToInt16(root_xele.Element("edge_select").Value);
                        if (root_xele.Element("edge_width_mode") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_width_mode = Convert.ToInt16(root_xele.Element("edge_width_mode").Value);
                        if (root_xele.Element("x_point_judge") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_judge = Convert.ToInt16(root_xele.Element("x_point_judge").Value);
                        if (root_xele.Element("y_point_judge") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_judge = Convert.ToInt16(root_xele.Element("y_point_judge").Value);
                        if (root_xele.Element("x_point_lower") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_lower = Convert.ToDouble(root_xele.Element("x_point_lower").Value);
                        if (root_xele.Element("x_point_upper") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_upper = Convert.ToDouble(root_xele.Element("x_point_upper").Value);
                        if (root_xele.Element("y_point_lower") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_lower = Convert.ToDouble(root_xele.Element("y_point_lower").Value);
                        if (root_xele.Element("y_point_upper") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_upper = Convert.ToDouble(root_xele.Element("y_point_upper").Value);
                        if (root_xele.Element("edge_count_judge") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_judge = Convert.ToInt16(root_xele.Element("edge_count_judge").Value);
                        if (root_xele.Element("edge_count_detect") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_detect = Convert.ToInt16(root_xele.Element("edge_count_detect").Value);
                        if (root_xele.Element("edge_count_lower") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_lower = Convert.ToInt16(root_xele.Element("edge_count_lower").Value);
                        if (root_xele.Element("edge_count_upper") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_upper = Convert.ToInt16(root_xele.Element("edge_count_upper").Value);
                        if (root_xele.Element("dist_judge") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_judge = Convert.ToInt16(root_xele.Element("dist_judge").Value);
                        if (root_xele.Element("dist_offset") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_offset = Convert.ToDouble(root_xele.Element("dist_offset").Value);
                        if (root_xele.Element("dist_detect_min") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_detect_min = Convert.ToDouble(root_xele.Element("dist_detect_min").Value);
                        if (root_xele.Element("dist_detect_max") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_detect_max = Convert.ToDouble(root_xele.Element("dist_detect_max").Value);
                        if (root_xele.Element("dist_lower") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_lower = Convert.ToDouble(root_xele.Element("dist_lower").Value);
                        if (root_xele.Element("dist_upper") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_upper = Convert.ToDouble(root_xele.Element("dist_upper").Value);
                        if (root_xele.Element("fitline_judge") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_judge = Convert.ToInt16(root_xele.Element("fitline_judge").Value);
                        if (root_xele.Element("fitline_detect_min") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_detect_min = Convert.ToDouble(root_xele.Element("fitline_detect_min").Value);
                        if (root_xele.Element("fitline_detect_max") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_detect_max = Convert.ToDouble(root_xele.Element("fitline_detect_max").Value);
                        if (root_xele.Element("fitline_lower") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_lower = Convert.ToDouble(root_xele.Element("fitline_lower").Value);
                        if (root_xele.Element("fitline_upper") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_upper = Convert.ToDouble(root_xele.Element("fitline_upper").Value);
                        if (root_xele.Element("out_edge_peak") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_edge_peak = Convert.ToInt16(root_xele.Element("out_edge_peak").Value);
                        if (root_xele.Element("display_cross") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].display_cross = Convert.ToInt16(root_xele.Element("display_cross").Value);
                        if (root_xele.Element("out_center_apply") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_center_apply = Convert.ToInt16(root_xele.Element("out_center_apply").Value);
                        if (root_xele.Element("out_deviation_center_apply") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_deviation_center_apply = Convert.ToInt16(root_xele.Element("out_deviation_center_apply").Value);
                        if (root_xele.Element("out_line_apply") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_line_apply = Convert.ToInt16(root_xele.Element("out_line_apply").Value);
                        if (root_xele.Element("data_out_memery") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].data_out_memery = Convert.ToInt16(root_xele.Element("data_out_memery").Value);
                        if (root_xele.Element("accurate_apply") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].accurate_apply = Convert.ToInt16(root_xele.Element("accurate_apply").Value);
                        if (root_xele.Element("accurate_stand") != null) Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].accurate_stand = Convert.ToDouble(root_xele.Element("accurate_stand").Value);


                        var root_out_put = from n in root_xele.Elements("out_put") select n;
                        var px_array = (from n in root_out_put.Elements("px_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in px_array) { Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_x.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }
                        var py_array = (from n in root_out_put.Elements("py_array") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in py_array) { Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_y.Add(Convert.ToDouble(nodes.LastOrDefault().Value)); }
                        var line = (from n in root_out_put.Elements("Line") select n).Elements().GroupBy(e => e.Name);
                        foreach (var nodes in line)
                        {
                            switch (nodes.Key.ToString())
                            {
                                case "linx_x1":
                                    {
                                        Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x1 = Convert.ToDouble(nodes.LastOrDefault().Value);
                                        break;
                                    }
                                case "linx_y1":
                                    {
                                        Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y1 = Convert.ToDouble(nodes.LastOrDefault().Value);
                                        break;
                                    }
                                case "linx_x2":
                                    {
                                        Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x2 = Convert.ToDouble(nodes.LastOrDefault().Value);
                                        break;
                                    }
                                case "linx_y2":
                                    {
                                        Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y2 = Convert.ToDouble(nodes.LastOrDefault().Value);
                                        break;
                                    }
                                default: break;
                            }

                        }
                    }
                }

                //本地变量赋值操作
                local_edge_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_edge_parameter[camera].Mult = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Mult;
                local_edge_parameter[camera].Add = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].Add;
                local_edge_parameter[camera].coordinate = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].coordinate;
                local_edge_parameter[camera].io_select = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].io_select;
                local_edge_parameter[camera].win_describe = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].win_describe;
                local_edge_parameter[camera].color_img_memery = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_edge_parameter[camera].edge_mode = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_mode;
                local_edge_parameter[camera].edge_sigma = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_sigma;
                local_edge_parameter[camera].edge_threshold = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_threshold;
                local_edge_parameter[camera].edge_transition = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_transition;
                local_edge_parameter[camera].edge_select = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_select;
                local_edge_parameter[camera].edge_width_mode = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_width_mode;
                local_edge_parameter[camera].x_point_judge = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_judge;
                local_edge_parameter[camera].y_point_judge = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_judge;
                local_edge_parameter[camera].x_point_lower = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_lower;
                local_edge_parameter[camera].x_point_upper = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].x_point_upper;
                local_edge_parameter[camera].y_point_lower = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_lower;
                local_edge_parameter[camera].y_point_upper = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].y_point_upper;
                local_edge_parameter[camera].edge_count_judge = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_judge;
                local_edge_parameter[camera].edge_count_detect = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_detect;
                local_edge_parameter[camera].edge_count_lower = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_lower;
                local_edge_parameter[camera].edge_count_upper = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].edge_count_upper;
                local_edge_parameter[camera].dist_judge = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_judge;
                local_edge_parameter[camera].dist_offset = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_offset;
                local_edge_parameter[camera].dist_detect_min = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_detect_min;
                local_edge_parameter[camera].dist_detect_max = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_detect_max;
                local_edge_parameter[camera].dist_lower = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_lower;
                local_edge_parameter[camera].dist_upper = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].dist_upper;
                local_edge_parameter[camera].fitline_judge = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_judge;
                local_edge_parameter[camera].fitline_detect_min = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_detect_min;
                local_edge_parameter[camera].fitline_detect_max = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_detect_max;
                local_edge_parameter[camera].fitline_lower = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_lower;
                local_edge_parameter[camera].fitline_upper = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].fitline_upper;
                local_edge_parameter[camera].out_edge_peak = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_edge_peak;
                local_edge_parameter[camera].display_cross = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].display_cross;
                local_edge_parameter[camera].out_center_apply = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_center_apply;
                local_edge_parameter[camera].out_deviation_center_apply = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_deviation_center_apply;
                local_edge_parameter[camera].out_line_apply = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].out_line_apply;
                local_edge_parameter[camera].data_out_memery = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].data_out_memery;
                local_edge_parameter[camera].accurate_apply = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].accurate_apply;
                local_edge_parameter[camera].accurate_stand = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].accurate_stand;

                local_edge_parameter[camera].detect_point_x = Data_Operate.GetInstance.Clone(Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_x);
                local_edge_parameter[camera].detect_point_y = Data_Operate.GetInstance.Clone(Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_point_y);
                local_edge_parameter[camera].detect_line_x1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x1;
                local_edge_parameter[camera].detect_line_y1 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y1;
                local_edge_parameter[camera].detect_line_x2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_x2;
                local_edge_parameter[camera].detect_line_y2 = Memery_Operate.GetInstance.edge_parameter[camera, regedit_id, WinNO].detect_line_y2;
            }
            catch (System.Exception ex)
            {

            }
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

                    // HOperatorSet.SetTposition(WindowHandle, display_row1 - 80, display_column1);
                    HOperatorSet.WriteString(WindowHandle, win_data);
                    HOperatorSet.NewLine(WindowHandle);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool EdgePosDeetctMeasure(HObject[] OriginImage, HTuple WindowHandle, ref EdgeMeasureParameter parameter, ListView ListViewHandle, ListView ListViewHandle_view_data, int camera, int regedit_id, string WinName)
        {

            bool EdgePosflag = true;

            try
            {
                HObject ROI, ReduceImage, scale_img;
                string CamName, RegeName, FilePath, FileName;

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out scale_img);

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetLineWidth(WindowHandle, 1);

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNo = Convert.ToInt16(WinName);

                //clear data
                parameter.detect_point_x.Clear(); parameter.detect_point_y.Clear();
                parameter.detect_line_x1 = parameter.detect_line_y1 = parameter.detect_line_x2 = parameter.detect_line_y2 = 0;

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + WinName + "\\";
                FileName = "EdgePosROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {

                    read_roi(ref ROI, WindowHandle, 0, camera, regedit_id, WinNo, false);

                    scale_img.Dispose();
                    if (parameter.CheckImageProcess == 1) HOperatorSet.ScaleImage(OriginImage[parameter.color_img_memery], out scale_img, parameter.Mult, parameter.Add);
                    else HOperatorSet.CopyObj(OriginImage[parameter.color_img_memery], out scale_img, 1, -1);

                    ReduceImage.Dispose();
                    HOperatorSet.ReduceDomain(scale_img, ROI, out ReduceImage);
                    scale_img.Dispose();

                    //显示处理之后的图像内存
                    HOperatorSet.DispObj(ReduceImage, WindowHandle);

                    switch (parameter.edge_mode)
                    {
                        case 0:  //////EdgePos
                            {
                                EdgePosflag = EdgePosDetect(ReduceImage, WindowHandle, ListViewHandle, false, null, false, 0, camera, regedit_id, WinNo);
                                break;
                            }
                        case 1:  //////TrandEdgePos
                            {
                                EdgePosflag = TrandEdgePosDetect(ReduceImage, WindowHandle, null, ref parameter, ListViewHandle, false, null, false, 0, camera, regedit_id, WinNo, 0);
                                break;
                            }
                        case 2: //////Pin宽度检测
                            {
                                EdgePosflag = EdgePitchDetect(ReduceImage, WindowHandle, ref parameter, ListViewHandle, 0, false, true, null, false, 0, camera, regedit_id, WinNo);
                                break;
                            }
                        case 3: /////Pin间距检测
                            {
                                EdgePosflag = EdgePitchDetect(ReduceImage, WindowHandle, ref parameter, ListViewHandle, 1, false, true, null, false, 0, camera, regedit_id, WinNo);
                                break;
                            }
                        case 4: /////PIN 中心距离
                            {
                                EdgePosflag = EdgePitchDetect(ReduceImage, WindowHandle, ref parameter, ListViewHandle, 2, false, true, null, false, 0, camera, regedit_id, WinNo);
                                break;
                            }
                        case 5: /////边缘宽度
                            {
                                EdgePosflag = EdgeWidthDetect(ReduceImage, WindowHandle, ref parameter, ListViewHandle, false, true, null, false, 0, camera, regedit_id, WinNo);
                                break;
                            }
                        case 6: /////TrandEdgeWidth
                            {
                                EdgePosflag = TrandEdgeWidthDetect(ReduceImage, WindowHandle, ref parameter, ListViewHandle, false, null, false, 0, camera, regedit_id, WinNo);
                                break;
                            }
                        default: break;

                    }
                    ReduceImage.Dispose();

                    if (EdgePosflag) HOperatorSet.SetColor(WindowHandle, "green");
                    else HOperatorSet.SetColor(WindowHandle, "red");
                    if (parameter.edge_mode != 1) HOperatorSet.DispObj(ROI, WindowHandle);

                }
            }  //end try
            catch (HOperatorException exception)
            {

            }
            if (EdgePosflag) return true;
            else return false;
        }

        private string get_edge_transition(int edge_transition)
        {
            string Transition = "";

            switch (edge_transition)
            {
                case 0:
                    Transition = "all";
                    break;
                case 1:
                    Transition = "positive";
                    break;
                case 2:
                    Transition = "negative";
                    break;
                default:
                    Transition = "all";
                    break;
            }

            return Transition;
        }

        private string get_edge_select(int edge_select)
        {
            string Select = "";

            switch (edge_select)
            {
                case 0:
                    Select = "all";
                    break;
                case 1:
                    Select = "first";
                    break;
                case 2:
                    Select = "last";
                    break;
                default:
                    Select = "all";
                    break;
            }

            return Select;
        }

        //边缘检测算法
        private bool EdgePosDetect(HObject EdgeImage, HTuple WindowHandle, ListView ListView_set_handle, bool RunMode, ListView ListViewHandleRunMode, bool load_data, int b_export_data, int CameraNO, int RegeNO, int WindowNo)
        {
            bool EdgePosflag = false;

            try
            {
                //变量定义
                HTuple ImgWidht, ImgHeight, EdgeMeasureHandle, Transition, Select;
                HTuple EdgeRow, EdgeColumn, EdgeAmplitude, EdgeDistance;
                double x_point_min, x_point_max, y_point_min, y_point_max;
                int Count;
                string[] edgelist = new string[5];
                string ID, disp_flag;

                //变量初始化
                ID = "0";
                x_point_min = x_point_max = y_point_min = y_point_max = 0;
                EdgePosflag = true;

                HOperatorSet.SetColor(WindowHandle, "green");

                //get scale information
                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[CameraNO].scale_algorithm;
                double x_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].y_scale_data;

                //参数赋值
                EdgeMeasureParameter EdgePosPara = local_edge_parameter[CameraNO];

                ////////边缘检测参数
                Transition = get_edge_transition(EdgePosPara.edge_transition);
                Select = get_edge_select(EdgePosPara.edge_select);

                ////edgepos
                HOperatorSet.GetImageSize(EdgeImage, out ImgWidht, out ImgHeight);
                HOperatorSet.GenMeasureRectangle2(EdgePosPara.roi_parameter.Rectangle2_Row, EdgePosPara.roi_parameter.Rectangle2_Column, EdgePosPara.roi_parameter.Rectangle2_Phi, EdgePosPara.roi_parameter.Rectangle2_Length1, EdgePosPara.roi_parameter.Rectangle2_Length2, ImgWidht, ImgHeight, "nearest_neighbor", out EdgeMeasureHandle);
                HOperatorSet.MeasurePos(EdgeImage, EdgeMeasureHandle, EdgePosPara.edge_sigma, EdgePosPara.edge_threshold, Transition, Select, out EdgeRow, out EdgeColumn, out EdgeAmplitude, out EdgeDistance);
                HOperatorSet.CloseMeasure(EdgeMeasureHandle);

                HOperatorSet.DispCross(WindowHandle, EdgeRow, EdgeColumn, 30, EdgePosPara.roi_parameter.Rectangle2_Phi);

                //获取边缘条数
                EdgePosPara.edge_count_detect = Count = EdgeRow.Length;

                EdgePosPara.detect_point_x.Clear();
                EdgePosPara.detect_point_y.Clear();

                //已经搜寻到边缘了，则执行后面的判断
                if (Count > 0)
                {
                    //加载输出坐标
                    for (int i = 0; i < EdgePosPara.edge_count_detect; i++)
                    {
                        EdgePosPara.detect_point_x.Add(EdgeColumn.TupleSelect(i).ToDArr()[0]);
                        EdgePosPara.detect_point_y.Add(EdgeRow.TupleSelect(i).ToDArr()[0]);
                    }

                    //坐标赋值
                    x_point_min = EdgeColumn.TupleMin().ToDArr()[0];
                    x_point_max = EdgeColumn.TupleMax().ToDArr()[0];
                    y_point_min = EdgeRow.TupleMin().ToDArr()[0];
                    y_point_max = EdgeRow.TupleMax().ToDArr()[0];

                    //边缘数量公差判定
                    if (EdgePosPara.edge_count_judge == 1)
                    {
                        if (Count > EdgePosPara.edge_count_upper || Count < EdgePosPara.edge_count_lower)  //边缘条数MG
                        {
                            HOperatorSet.SetColor(WindowHandle, "red");
                            EdgePosflag = false;
                        }
                    }
                    //需要X判定
                    if (EdgePosPara.x_point_judge == 1)
                    {
                        if (x_point_min < EdgePosPara.x_point_lower || x_point_max > EdgePosPara.x_point_upper)
                        {
                            EdgePosflag = false;
                            HOperatorSet.SetColor(WindowHandle, "red");
                        }
                    }
                    //需要Y判定
                    if (EdgePosPara.y_point_judge == 1)
                    {
                        if (y_point_min < EdgePosPara.y_point_lower || y_point_max > EdgePosPara.y_point_upper)
                        {
                            EdgePosflag = false;
                            HOperatorSet.SetColor(WindowHandle, "red");
                        }
                    }
                }
                else   //寻边失败，直接报警
                {
                    EdgePosflag = false;
                    HOperatorSet.SetColor(WindowHandle, "red");
                }

                disp_flag = EdgePosflag ? "OK" : "NG";

                //加载坐标参数
                if (RunMode)  //只有运行模式
                {
                    for (int i = 0; i < Count; i++)
                    {
                        local_edge_parameter[CameraNO].auto_run_edge_out_data.out_point_x[WindowNo].Add(EdgeColumn.TupleSelect(i).ToDArr()[0]);
                        local_edge_parameter[CameraNO].auto_run_edge_out_data.out_point_y[WindowNo].Add(EdgeRow.TupleSelect(i).ToDArr()[0]);
                    }

                    if (load_data)  //需要显示数据
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "边缘检测";
                        DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                        DATA.SubItems.Add("窗口" + WindowNo.ToString());
                        DATA.SubItems.Add("边缘个数:" + Count + ",X_min:" + x_point_min.ToString("0.000") + ",X_max:" + x_point_max.ToString("0.000") + ",Y_min:" + y_point_min.ToString("0.000") + ",Y_max:" + y_point_max.ToString("0.000"));
                        DATA.SubItems.Add(disp_flag);
                        ListViewHandleRunMode.Items.Add(DATA);

                        if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;
                    }

                }
                else   //在设定模式，需要加载列表
                {

                    bool Flag = true;
                    ListView_set_handle.Items.Clear();//clear listview

                    //需要X判定
                    for (int i = 0; i < Count; i++)
                    {
                        ID = i.ToString();
                        if (EdgePosPara.x_point_judge == 1)
                        {
                            if (EdgeColumn[i] < EdgePosPara.x_point_lower || EdgeColumn[i] > EdgePosPara.x_point_upper)
                                Flag = false;
                        }
                        //需要Y判定
                        if (EdgePosPara.y_point_judge == 1)
                        {
                            if (EdgeRow[i] < EdgePosPara.y_point_lower || EdgeRow[i] > EdgePosPara.y_point_upper)
                                Flag = false;
                        }

                        if (Flag) edgelist[0] = "true";
                        else edgelist[0] = "false";

                        //加载到列表中去
                        edgelist[1] = EdgeColumn[i].D.ToString("#0.000");
                        edgelist[2] = EdgeRow[i].D.ToString("#0.000");
                        ListView_set_handle.Items.Add(ID).SubItems.AddRange(edgelist);
                        if (!Flag) ListView_set_handle.Items[i].ForeColor = Color.Red;

                    }

                }
            }
            catch (System.Exception ex)
            {
                EdgePosflag = false;
            }

            return EdgePosflag;

        }

        private void get_template_data(ref double px, ref double py, ref double pa, int camera, int regedit, int coordinate, int coordinate_cursel, bool runmode)
        {
            px = py = pa = 0;

            if (coordinate == 0) return;

            int match_win_no = coordinate - 1;

            if (runmode)
            {
                if (TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.out_point_x[match_win_no] == null) return;

                px = TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.out_point_x[match_win_no][coordinate_cursel];
                py = TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.out_point_y[match_win_no][coordinate_cursel];
                pa = TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.out_point_a[match_win_no][coordinate_cursel];
            }
            else
            {
                //读取模板
                px = Memery_Operate.GetInstance.template_parameter[camera, regedit, match_win_no].model_ref_px;
                py = Memery_Operate.GetInstance.template_parameter[camera, regedit, match_win_no].model_ref_py;
            }
        }

        //趋势边缘检测算法
        public bool TrandEdgePosDetect(HObject EdgeImage, HTuple WindowHandle, HTuple dump_windowhandle, ref EdgeMeasureParameter EdgePosPara, ListView ListView_set_handle, bool RunMode, ListView ListViewHandleRunMode, bool load_data, int b_export_data, int CameraNO, int RegeditNO, int WindowNo, int coordinate_cursel)
        {
            HObject ROI, FitLine;
            HTuple ImgWidht, ImgHeight, Transition, Select, ref_coordinate;
            HTuple hv_Index, MetrologyHandle, Metrology_Parameter_Name, Metrology_Parameter_Data, edge_row, edge_column;
            HTuple RowBegin, ColBegin, RowEnd, ColEnd, nr, nc, dist;
            double match_x, match_y, match_angle;
            string[] edgelist = new string[5];
            bool EdgePosflag;
            string s_fitline = "";
            string disp_flag = "OK";


            //变量初始化
            ImgWidht = ImgHeight = Transition = Select = ref_coordinate = null;
            hv_Index = MetrologyHandle = Metrology_Parameter_Name = Metrology_Parameter_Data = edge_row = edge_column = null;
            match_x = match_y = match_angle = 0.0;
            EdgePosflag = true;
            HOperatorSet.GenEmptyObj(out ROI);
            HOperatorSet.GenEmptyObj(out FitLine);

            int scale_algorithm = CameraOperate.GetInstance.camera_attributes[CameraNO].scale_algorithm;
            double x_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].x_scale_data;
            double y_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].y_scale_data;


            HOperatorSet.SetColor(WindowHandle, "green");

            try
            {
                //边缘检测参数
                Transition = get_edge_transition(EdgePosPara.edge_transition);
                Select = get_edge_select(EdgePosPara.edge_select);

                if (RunMode)
                {
                    //运行模式下，读取handle
                    read_edge_metrologyhandle(ref MetrologyHandle, 0, CameraNO, RegeditNO, WindowNo);

                    //根据跟踪偏转ROI
                    get_template_data(ref match_x, ref match_y, ref match_angle, CameraNO, RegeditNO, EdgePosPara.coordinate, coordinate_cursel, true);

                    if (EdgePosPara.coordinate != 0) HOperatorSet.AlignMetrologyModel(MetrologyHandle, match_y, match_x, match_angle);

                }
                else
                {
                    EdgePosPara.detect_line_x1 = 0;
                    EdgePosPara.detect_line_y1 = 0;
                    EdgePosPara.detect_line_x2 = 0;
                    EdgePosPara.detect_line_y2 = 0;

                    //设定模式下，创建handle
                    HOperatorSet.GetImageSize(EdgeImage, out ImgWidht, out ImgHeight);
                    HOperatorSet.CreateMetrologyModel(out MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(MetrologyHandle, ImgWidht, ImgHeight);

                    //读取跟踪坐标系
                    get_template_data(ref match_x, ref match_y, ref match_angle, CameraNO, RegeditNO, EdgePosPara.coordinate, coordinate_cursel, false);

                    ref_coordinate = match_y;
                    ref_coordinate = ref_coordinate.TupleConcat(match_x);
                    ref_coordinate = ref_coordinate.TupleConcat(0);

                    Metrology_Parameter_Name = "measure_distance";   //每个ROI之间的间距
                    Metrology_Parameter_Name = Metrology_Parameter_Name.TupleConcat("measure_transition");
                    Metrology_Parameter_Name = Metrology_Parameter_Name.TupleConcat("measure_select");

                    Metrology_Parameter_Data = EdgePosPara.roi_parameter.Shift;
                    Metrology_Parameter_Data = Metrology_Parameter_Data.TupleConcat(Transition);
                    Metrology_Parameter_Data = Metrology_Parameter_Data.TupleConcat(Select);

                    HOperatorSet.AddMetrologyObjectLineMeasure(MetrologyHandle, EdgePosPara.roi_parameter.line_row1, EdgePosPara.roi_parameter.line_column1, EdgePosPara.roi_parameter.line_row2, EdgePosPara.roi_parameter.line_column2, EdgePosPara.roi_parameter.Offset, EdgePosPara.roi_parameter.ElementWidth, EdgePosPara.edge_sigma, EdgePosPara.edge_threshold, Metrology_Parameter_Name, Metrology_Parameter_Data, out hv_Index);
                    HOperatorSet.SetMetrologyModelParam(MetrologyHandle, "reference_system", ref_coordinate);
                    HOperatorSet.AlignMetrologyModel(MetrologyHandle, match_y, match_x, 0);
                }

                HOperatorSet.ApplyMetrologyModel(EdgeImage, MetrologyHandle);

                //显示测量线段/显示边缘坐标
                ROI.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ROI, MetrologyHandle, "all", "all", out edge_row, out edge_column);


                EdgePosPara.edge_count_detect = edge_row.TupleLength();

                if (EdgePosPara.edge_count_detect > 1)   //至少有两个点才行
                {
                    FitLine.Dispose();
                    HOperatorSet.GenContourPolygonXld(out FitLine, edge_row, edge_column);
                    HOperatorSet.FitLineContourXld(FitLine, "tukey", -1, 0, 5, 2.0, out RowBegin, out ColBegin, out RowEnd, out ColEnd, out nr, out nc, out dist);
                    //HOperatorSet.FitLineContourXld(FitLine, "drop", -1, 0, 0, 3, out RowBegin, out ColBegin, out RowEnd, out ColEnd, out nr, out nc, out dist);

                    //写入line数据
                    if (RunMode)
                    {
                        if (EdgePosPara.out_line_apply == 1)
                        {
                            GlobalVariables.tools_points_out[CameraNO, EdgePosPara.data_out_memery].out_line_x1 = ColBegin.ToDArr()[0];
                            GlobalVariables.tools_points_out[CameraNO, EdgePosPara.data_out_memery].out_line_y1 = RowBegin.ToDArr()[0];
                            GlobalVariables.tools_points_out[CameraNO, EdgePosPara.data_out_memery].out_line_x2 = ColEnd.ToDArr()[0];
                            GlobalVariables.tools_points_out[CameraNO, EdgePosPara.data_out_memery].out_line_y2 = RowEnd.ToDArr()[0];
                        }

                        EdgePosPara.detect_line_x1 = EdgePosPara.auto_run_edge_out_data.out_line_x1[WindowNo] = ColBegin.ToDArr()[0];
                        EdgePosPara.detect_line_y1 = EdgePosPara.auto_run_edge_out_data.out_line_y1[WindowNo] = RowBegin.ToDArr()[0];
                        EdgePosPara.detect_line_x2 = EdgePosPara.auto_run_edge_out_data.out_line_x2[WindowNo] = ColEnd.ToDArr()[0];
                        EdgePosPara.detect_line_y2 = EdgePosPara.auto_run_edge_out_data.out_line_y2[WindowNo] = RowEnd.ToDArr()[0];

                    }
                    else
                    {

                        EdgePosPara.detect_line_x1 = ColBegin.ToDArr()[0];
                        EdgePosPara.detect_line_y1 = RowBegin.ToDArr()[0];
                        EdgePosPara.detect_line_x2 = ColEnd.ToDArr()[0];
                        EdgePosPara.detect_line_y2 = RowEnd.ToDArr()[0];
                    }

                    //计算拟合直线距离
                    if (EdgePosPara.fitline_judge == 1)
                    {
                        HOperatorSet.DistancePl(edge_row, edge_column, RowBegin, ColBegin, RowEnd, ColEnd, out dist);
                        if (dist.Length == 0) dist = 0;
                        dist = dist * x_scale_data;

                        EdgePosPara.fitline_detect_min = dist.TupleMin().ToDArr()[0];
                        EdgePosPara.fitline_detect_max = dist.TupleMax().ToDArr()[0];

                        if (EdgePosPara.fitline_detect_min < EdgePosPara.fitline_lower || EdgePosPara.fitline_detect_max > EdgePosPara.fitline_upper)
                        {
                            EdgePosflag = false;
                            disp_flag = "NG";
                            HOperatorSet.SetColor(WindowHandle, "red");
                        }

                        s_fitline = "," + "最大:" + EdgePosPara.fitline_detect_max.ToString("0.000") + ",最小:" + EdgePosPara.fitline_detect_min.ToString("0.000");
                    }

                    if (EdgePosPara.display_cross == 1)
                    {
                        //显示坐标点
                        if (EdgePosflag) HOperatorSet.SetColor(WindowHandle, "yellow");
                        HOperatorSet.DispCross(WindowHandle, edge_row, edge_column, 10, 0);
                        if (EdgePosflag) HOperatorSet.SetColor(WindowHandle, "green");
                    }

                    //显示直线坐标
                    if (EdgePosflag) HOperatorSet.SetColor(WindowHandle, "blue");
                    HOperatorSet.SetLineWidth(WindowHandle, 2);
                    HOperatorSet.DispLine(WindowHandle, RowBegin, ColBegin, RowEnd, ColEnd);
                    HOperatorSet.SetLineWidth(WindowHandle, 1);
                    if (EdgePosflag) HOperatorSet.SetColor(WindowHandle, "green");

                    if (dump_windowhandle != null)
                    {
                        HOperatorSet.SetColor(dump_windowhandle, "blue");
                        HOperatorSet.DispLine(dump_windowhandle, RowBegin, ColBegin, RowEnd, ColEnd);
                    }

                    //公差判断
                    if (EdgePosPara.edge_count_judge == 1)  //需要边缘数量判断
                    {
                        if (EdgePosPara.edge_count_detect > EdgePosPara.edge_count_upper || EdgePosPara.edge_count_detect < EdgePosPara.edge_count_lower)
                        {
                            EdgePosflag = false;
                            disp_flag = "NG";
                            HOperatorSet.SetColor(WindowHandle, "red");
                        }
                    }

                    //输出最高点坐标
                    /*HTuple index;
                    HTuple max = edge_row.TupleMin();
                    HOperatorSet.TupleFind(dist, max, out index);
                    if (index != -1)
                    {
                        edge_out_data.out_point_x = edge_column.TupleSelect(index);
                        edge_out_data.out_point_y = edge_row.TupleSelect(index);

                        HOperatorSet.SetColor(WindowHandle, "yellow");
                        HOperatorSet.DispCross(WindowHandle, edge_out_data.out_point_y, edge_out_data.out_point_x, 30, 0);

                        HOperatorSet.SetColor(WindowHandle, "green");
                    }*/

                }
                else
                {
                    EdgePosflag = false;
                    disp_flag = "NG";
                    HOperatorSet.SetColor(WindowHandle, "red");
                }

                //写入二维测量句柄
                if (!RunMode)
                {
                    HOperatorSet.DispObj(ROI, WindowHandle);

                    write_edge_metrologyhandle(MetrologyHandle, CameraNO, RegeditNO, WindowNo);

                    //加载边缘坐标到列表中
                    ListView_set_handle.Items.Clear();
                    for (int i = 0; i < EdgePosPara.edge_count_detect; i++)
                    {
                        edgelist[0] = "true";
                        edgelist[1] = edge_column.TupleSelect(i).TupleString(".3f");
                        edgelist[2] = edge_row.TupleSelect(i).TupleString(".3f");
                        ListView_set_handle.Items.Add(i.ToString()).SubItems.AddRange(edgelist);
                    }

                }

                //不是高速模式，需要清掉
                if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearMetrologyModel(MetrologyHandle);

                if (load_data)  //需要显示数据
                {
                    ListViewItem DATA = new ListViewItem();
                    DATA.Text = "拟合直线";
                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                    DATA.SubItems.Add("窗口" + WindowNo.ToString());
                    DATA.SubItems.Add("X1:" + EdgePosPara.detect_line_x1.ToString("0.000") + ",Y1:" + EdgePosPara.detect_line_y1.ToString("0.000") + ",X1:" + EdgePosPara.detect_line_x2.ToString("0.000") + ",Y2:" + EdgePosPara.detect_line_y2.ToString("0.000"));
                    DATA.SubItems.Add(disp_flag);
                    ListViewHandleRunMode.Items.Add(DATA);

                    if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;
                }

                FitLine.Dispose();
                ROI.Dispose();

            }
            catch (System.Exception ex)
            {
                EdgePosflag = false;

                if (load_data)  //需要显示数据
                {
                    ListViewItem DATA = new ListViewItem();
                    DATA.Text = "拟合直线";
                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                    DATA.SubItems.Add("窗口" + WindowNo.ToString());
                    DATA.SubItems.Add("拟合直线算法异常");
                    DATA.SubItems.Add("NG");
                    ListViewHandleRunMode.Items.Add(DATA);

                    if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;
                }

            }

            return EdgePosflag;
        }

        public void write_edge_metrologyhandle(HTuple MetrologyHandle, int camera, int regedit, int win_no)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + win_no.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                string FileName = "edge.mtr";

                HOperatorSet.WriteMetrologyModel(MetrologyHandle, FilePath + FileName);
                HOperatorSet.ClearMetrologyModel(MetrologyHandle);

                if (GlobalVariables.High_SpeedMode) updata_edge_metrologyhandle(camera, regedit, win_no);
            }
            catch (Exception ex)
            {

            }
        }
        public void updata_edge_metrologyhandle(int camera, int regedit, int win_no)
        {
            try
            {
                HTuple tuple;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\edge_measure\\" + win_no.ToString() + "\\";
                string FileName = "edge.mtr";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (Memery_Operate.GetInstance.edge_parameter[camera, regedit, win_no].MetrologyHandle != null) HOperatorSet.ClearMetrologyModel(Memery_Operate.GetInstance.edge_parameter[camera, regedit, win_no].MetrologyHandle);
                    HOperatorSet.ReadMetrologyModel(FilePath + FileName, out tuple);
                    Memery_Operate.GetInstance.edge_parameter[camera, regedit, win_no].MetrologyHandle = tuple;

                }
                else
                {
                    if (Memery_Operate.GetInstance.edge_parameter[camera, regedit, win_no].MetrologyHandle != null) HOperatorSet.ClearMetrologyModel(Memery_Operate.GetInstance.edge_parameter[camera, regedit, win_no].MetrologyHandle);
                    Memery_Operate.GetInstance.edge_parameter[camera, regedit, win_no].MetrologyHandle = null;

                }
            }
            catch (System.Exception ex)
            {

            }
        }

        //边缘间距检测算法
        public bool EdgePitchDetect(HObject EdgeImage, HTuple WindowHandle, ref EdgeMeasureParameter EdgePosPara, ListView ListView_set_handle, int PitchMode, bool RunMode, bool setmode, ListView ListViewHandleRunMode, bool laod_data, int b_export_data, int CameraNO, int RegeditNO, int WindowNo)
        {

            bool EdgePosflag = false;

            try
            {
                HObject rect2;

                HTuple ImgWidht, ImgHeight, EdgeMeasureHandle;
                HTuple EdgeRowFirst, EdgeColumnFirst, EdgeRowSecond, EdgeColumnSecond, EdgeAmplitude;
                HTuple EdgeRowFirstScale, EdgeColumnFirstScale, EdgeRowSecondScale, EdgeColumnSecondScale;
                HTuple GapPitch, CenterPitch, EdgeFlag, Transition, Select;
                double gap_min, gap_max;
                int Count;
                string[] edgelist = new string[5];
                string ID, disp_flag;

                //变量初始化
                HOperatorSet.SetColor(WindowHandle, "green");

                EdgeRowFirstScale = EdgeRowSecondScale = EdgeColumnFirstScale = EdgeColumnSecondScale = 0;
                ID = "0";
                EdgePosflag = true;
                EdgeFlag = 0;
                rect2 = null;
                gap_min = gap_max = 0;

                int scale_algorithm = CameraOperate.GetInstance.camera_attributes[CameraNO].scale_algorithm;
                double x_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].y_scale_data;

                ////////边缘检测参数
                Transition = get_edge_transition(EdgePosPara.edge_transition);
                Select = get_edge_select(EdgePosPara.edge_select);

                ////EdgePairs
                HOperatorSet.GetImageSize(EdgeImage, out ImgWidht, out ImgHeight);
                HOperatorSet.GenMeasureRectangle2(EdgePosPara.roi_parameter.Rectangle2_Row, EdgePosPara.roi_parameter.Rectangle2_Column, EdgePosPara.roi_parameter.Rectangle2_Phi, EdgePosPara.roi_parameter.Rectangle2_Length1, EdgePosPara.roi_parameter.Rectangle2_Length2, ImgWidht, ImgHeight, "nearest_neighbor", out EdgeMeasureHandle);
                HOperatorSet.MeasurePairs(EdgeImage, EdgeMeasureHandle, EdgePosPara.edge_sigma, EdgePosPara.edge_threshold, Transition, Select, out EdgeRowFirst, out EdgeColumnFirst, out EdgeAmplitude, out EdgeRowSecond, out EdgeColumnSecond, out EdgeAmplitude, out GapPitch, out CenterPitch);
                HOperatorSet.CloseMeasure(EdgeMeasureHandle);

                HOperatorSet.DispCross(WindowHandle, EdgeRowFirst, EdgeColumnFirst, 5, EdgePosPara.roi_parameter.Rectangle2_Phi);
                HOperatorSet.DispCross(WindowHandle, EdgeRowSecond, EdgeColumnSecond, 5, EdgePosPara.roi_parameter.Rectangle2_Phi);

                //获取边缘条数
                EdgePosPara.edge_count_detect = Count = EdgeRowFirst.Length;

                GapPitch = GapPitch * x_scale_data + EdgePosPara.dist_offset;          //转化为校正后的距离
                CenterPitch = CenterPitch * x_scale_data + EdgePosPara.dist_offset;    //转化为校正后的距离

                EdgeRowFirstScale = EdgeRowFirst * y_scale_data;
                EdgeRowSecondScale = EdgeRowSecond * y_scale_data;
                EdgeColumnFirstScale = EdgeColumnFirst * x_scale_data;
                EdgeColumnSecondScale = EdgeColumnSecond * x_scale_data;

                //找到边缘了， 则需要做进一步的判断
                if (Count > 0)
                {
                    if (setmode)
                    {
                        ListView_set_handle.Items.Clear();//clear listview

                        for (int i = 0; i < Count; i++)
                        {
                            //First Edge
                            edgelist[0] = "true";
                            edgelist[1] = EdgeColumnFirstScale[i].D.ToString("#0.000");
                            edgelist[2] = EdgeRowFirstScale[i].D.ToString("#0.000");
                            ListView_set_handle.Items.Add((2 * i).ToString()).SubItems.AddRange(edgelist);

                            //Second Edge
                            edgelist[0] = "true";
                            edgelist[1] = EdgeColumnSecondScale[i].D.ToString("#0.000");
                            edgelist[2] = EdgeRowSecondScale[i].D.ToString("#0.000");
                            ListView_set_handle.Items.Add((2 * i + 1).ToString()).SubItems.AddRange(edgelist);

                        }//end for
                    }


                    //判断不同的模式对应不同的检测算法
                    switch (PitchMode)
                    {
                        case 0:  //PIN宽度
                            {
                                //边缘计算 GapPitch
                                int j = GapPitch.Length;

                                gap_min = GapPitch.TupleMin().ToDArr()[0];
                                gap_max = GapPitch.TupleMax().ToDArr()[0];
                                EdgePosPara.dist_detect_min = gap_min;
                                EdgePosPara.dist_detect_max = gap_max;

                                //找到的边缘条数
                                for (int i = 0; i < j; i++)
                                {
                                    //加载列表中去
                                    if (setmode) ListView_set_handle.Items[2 * i + 1].SubItems.Add(GapPitch[i].D.ToString("#0.000"));

                                    //边缘宽度公差判定
                                    if (EdgePosPara.dist_judge == 1)
                                    {
                                        //judge NG
                                        if (GapPitch[i] > EdgePosPara.dist_upper || GapPitch[i] < EdgePosPara.dist_lower)
                                        {
                                            HOperatorSet.SetColor(WindowHandle, "red");
                                            EdgePosflag = false;
                                            if (setmode) ListView_set_handle.Items[2 * i + 1].ForeColor = Color.Red;
                                        }
                                        else HOperatorSet.SetColor(WindowHandle, "green");
                                    }

                                    if (i != j - 1)
                                    {
                                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRowFirst[i + 1], EdgeColumnFirst[i + 1], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRowFirst[i], EdgeColumnFirst[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRowSecond[i + 1], EdgeColumnSecond[i + 1], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRowSecond[i], EdgeColumnSecond[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);

                                        //添加显示模块
                                        HOperatorSet.GenRectangle2(out rect2, EdgeRowFirst[i + 1], EdgeColumnFirst[i + 1], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispObj(rect2, WindowHandle);
                                        HOperatorSet.GenRectangle2(out rect2, EdgeRowFirst[i], EdgeColumnFirst[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispObj(rect2, WindowHandle);

                                        HOperatorSet.GenRectangle2(out rect2, EdgeRowSecond[i + 1], EdgeColumnSecond[i + 1], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispObj(rect2, WindowHandle);
                                        HOperatorSet.GenRectangle2(out rect2, EdgeRowSecond[i], EdgeColumnSecond[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispObj(rect2, WindowHandle);

                                    }
                                    else
                                    {
                                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRowSecond[i], EdgeColumnSecond[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRowFirst[i], EdgeColumnFirst[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);

                                        //添加显示模块
                                        HOperatorSet.GenRectangle2(out rect2, EdgeRowSecond[i], EdgeColumnSecond[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispObj(rect2, WindowHandle);
                                        HOperatorSet.GenRectangle2(out rect2, EdgeRowFirst[i], EdgeColumnFirst[i], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispObj(rect2, WindowHandle);
                                    }


                                }

                                if (RunMode && laod_data)  //只有运行模式
                                {

                                    if (EdgePosflag) disp_flag = "OK";
                                    else disp_flag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "Pin宽度";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WindowNo.ToString());
                                    DATA.SubItems.Add("边缘个数=" + Count + ",距离MIN=" + gap_min.ToString("0.000") + ",距离MAX=" + gap_max.ToString("#0.000"));
                                    DATA.SubItems.Add(disp_flag);
                                    ListViewHandleRunMode.Items.Add(DATA);

                                    if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;

                                }
                                break;
                            }
                        case 1:  //PIN间距
                            {
                                int i = GapPitch.Length - 1;
                                int j = CenterPitch.Length;

                                gap_min = CenterPitch.TupleMin().ToDArr()[0];
                                gap_max = CenterPitch.TupleMax().ToDArr()[0];
                                EdgePosPara.dist_detect_min = gap_min;
                                EdgePosPara.dist_detect_max = gap_max;

                                //公差判定
                                if (EdgePosPara.dist_judge == 1)
                                {

                                    if (gap_max > EdgePosPara.dist_upper || gap_min < EdgePosPara.dist_lower)
                                    {
                                        //NG
                                        HOperatorSet.SetColor(WindowHandle, "red");
                                        EdgePosflag = false;
                                    }
                                    else HOperatorSet.SetColor(WindowHandle, "green");

                                }


                                //循环检测间距
                                for (int k = 0; k < CenterPitch.Length; k++)
                                {
                                    if (setmode) ListView_set_handle.Items[2 * k + 1].SubItems.Add(CenterPitch[k].D.ToString("#0.000"));

                                    HOperatorSet.DispRectangle2(WindowHandle, EdgeRowSecond[k], EdgeColumnSecond[k], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                    HOperatorSet.DispRectangle2(WindowHandle, EdgeRowFirst[k + 1], EdgeColumnFirst[k + 1], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);

                                    HOperatorSet.GenRectangle2(out rect2, EdgeRowSecond[k], EdgeColumnSecond[k], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                    HOperatorSet.DispObj(rect2, WindowHandle);

                                    HOperatorSet.GenRectangle2(out rect2, EdgeRowFirst[k + 1], EdgeColumnFirst[k + 1], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                    HOperatorSet.DispObj(rect2, WindowHandle);
                                }


                                if (RunMode)
                                {
                                    if (EdgePosflag) disp_flag = "OK";
                                    else disp_flag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "PIN间距";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WindowNo.ToString());
                                    DATA.SubItems.Add("边缘个数=" + Count + ",距离MIN=" + gap_min.ToString("0.000") + ",距离MAX=" + gap_max.ToString("#0.000"));
                                    DATA.SubItems.Add(disp_flag);
                                    ListViewHandleRunMode.Items.Add(DATA);

                                    if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;

                                }

                                break;
                            }
                        case 2:  //PIN中心距
                            {
                                int i = GapPitch.Length - 1;
                                int j = CenterPitch.Length;

                                HTuple GapPitchIntra, _temp, center_row, center_column, dist_array;


                                HOperatorSet.TupleGenConst(j, 0, out dist_array);

                                HOperatorSet.TupleDiv(GapPitch, 2, out GapPitchIntra);

                                HOperatorSet.TupleAdd(EdgeRowFirst, EdgeRowSecond, out center_row);
                                HOperatorSet.TupleDiv(center_row, 2, out center_row);
                                HOperatorSet.TupleAdd(EdgeColumnFirst, EdgeColumnSecond, out center_column);
                                HOperatorSet.TupleDiv(center_column, 2, out center_column);



                                //循环检测间距
                                for (int k = 0; k < CenterPitch.Length; k++)
                                {
                                    _temp = CenterPitch.TupleSelect(k).ToDArr()[0] + GapPitchIntra.TupleSelect(k) + GapPitchIntra.TupleSelect(k + 1);

                                    dist_array[k] = _temp;

                                    if (setmode) ListView_set_handle.Items[2 * k + 1].SubItems.Add(_temp.ToDArr()[0].ToString("#0.000"));

                                    //公差判定
                                    if (EdgePosPara.dist_judge == 1)
                                    {
                                        if (_temp > EdgePosPara.dist_upper || _temp < EdgePosPara.dist_lower)
                                        {
                                            //NG
                                            HOperatorSet.SetColor(WindowHandle, "red");
                                            EdgePosflag = false;
                                            if (setmode) ListView_set_handle.Items[2 * k + 1].ForeColor = Color.Red;
                                        }
                                        else HOperatorSet.SetColor(WindowHandle, "green");

                                    }

                                    HOperatorSet.GenRectangle2(out rect2, center_row[k], center_column[k], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                    HOperatorSet.DispObj(rect2, WindowHandle);

                                    if (k == CenterPitch.Length - 1)
                                    {
                                        HOperatorSet.GenRectangle2(out rect2, center_row[k + 1], center_column[k + 1], EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2 * 0.5);
                                        HOperatorSet.DispObj(rect2, WindowHandle);
                                    }

                                }

                                //赋值
                                gap_min = dist_array.TupleMin().ToDArr()[0];
                                gap_max = dist_array.TupleMax().ToDArr()[0];
                                EdgePosPara.dist_detect_min = gap_min;
                                EdgePosPara.dist_detect_max = gap_max;

                                if (RunMode)
                                {
                                    if (EdgePosflag) disp_flag = "OK";
                                    else disp_flag = "NG";

                                    ListViewItem DATA = new ListViewItem();
                                    DATA.Text = "PIN中心距";
                                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                                    DATA.SubItems.Add("窗口" + WindowNo.ToString());
                                    DATA.SubItems.Add("边缘个数=" + Count + ",距离MIN=" + gap_min.ToString("0.000") + ",距离MAX=" + gap_max.ToString("#0.000"));
                                    DATA.SubItems.Add(disp_flag);
                                    ListViewHandleRunMode.Items.Add(DATA);

                                    if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;

                                }

                                break;
                            }
                    }
                }
                else
                {
                    gap_min = 0;
                    gap_max = 0;
                    EdgePosPara.dist_detect_min = gap_min;
                    EdgePosPara.dist_detect_max = gap_max;

                    EdgePosflag = false;

                    if (RunMode && laod_data)
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "边缘间距";
                        DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                        DATA.SubItems.Add("窗口" + WindowNo.ToString());
                        DATA.SubItems.Add("未检测到边缘!");
                        DATA.SubItems.Add("NG");
                        ListViewHandleRunMode.Items.Add(DATA);
                        if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;


                    }

                }
            }
            catch (System.Exception ex)
            {
                EdgePosflag = false;

                if (RunMode && laod_data)
                {
                    ListViewItem DATA = new ListViewItem();
                    DATA.Text = "边缘间距";
                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                    DATA.SubItems.Add("窗口" + WindowNo.ToString());
                    DATA.SubItems.Add("边缘检测算法异常!");
                    DATA.SubItems.Add("NG");
                    ListViewHandleRunMode.Items.Add(DATA);
                    if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;


                }

            }

            return EdgePosflag;

        }

        //边缘宽度检测算法
        public bool EdgeWidthDetect(HObject EdgeImage, HTuple WindowHandle, ref EdgeMeasureParameter EdgePosPara, ListView ListView_set_handle, bool RunMode, bool setmode, ListView ListViewHandleRunMode, bool load_data, int b_export_data, int CameraNO, int RegeditNO, int WindowNo)
        {

            bool EdgePosflag = false;

            try
            {
                HObject rect2;
                HTuple ImgWidht, ImgHeight, EdgeMeasureHandle, Transition, Select;
                HTuple EdgeRow, EdgeColumn, EdgeAmplitude, EdgeDistance, EdgeFlag, first_row, first_column, second_row, second_column;
                double X_Point, Y_Point, dist;
                bool detect_fail;
                int Count, end_edge_cursel;
                string[] edgelist = new string[5];
                string ID, disp_flag;

                //变量初始化
                HOperatorSet.SetColor(WindowHandle, "green");

                first_row = first_column = second_row = second_column = 0;
                ID = "0";
                X_Point = Y_Point = dist = 0;
                detect_fail = false;
                EdgePosflag = true;
                EdgeFlag = 0;
                end_edge_cursel = 0;

                HOperatorSet.GenEmptyObj(out rect2);


                double x_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].x_scale_data;
                double y_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].y_scale_data;

                ////////边缘检测参数
                Transition = get_edge_transition(EdgePosPara.edge_transition);
                Select = get_edge_select(EdgePosPara.edge_select);

                ////edgepos
                HOperatorSet.GetImageSize(EdgeImage, out ImgWidht, out ImgHeight);
                HOperatorSet.GenMeasureRectangle2(EdgePosPara.roi_parameter.Rectangle2_Row, EdgePosPara.roi_parameter.Rectangle2_Column, EdgePosPara.roi_parameter.Rectangle2_Phi, EdgePosPara.roi_parameter.Rectangle2_Length1, EdgePosPara.roi_parameter.Rectangle2_Length2, ImgWidht, ImgHeight, "nearest_neighbor", out EdgeMeasureHandle);
                HOperatorSet.MeasurePos(EdgeImage, EdgeMeasureHandle, EdgePosPara.edge_sigma, EdgePosPara.edge_threshold, Transition, Select, out EdgeRow, out EdgeColumn, out EdgeAmplitude, out EdgeDistance);
                HOperatorSet.CloseMeasure(EdgeMeasureHandle);



                //获取边缘条数
                Count = EdgeRow.Length;
                EdgePosPara.edge_count_detect = Count;

                if (Count >= 2)
                {
                    //显示坐标点
                    HOperatorSet.SetColor(WindowHandle, "blue");
                    HOperatorSet.DispCross(WindowHandle, EdgeRow, EdgeColumn, 10, 0);

                    HOperatorSet.SetColor(WindowHandle, "green");

                    if (EdgePosPara.edge_width_mode != 2)
                    {
                        if (EdgePosPara.edge_width_mode == 0) end_edge_cursel = 1;   //最近距离
                        else end_edge_cursel = Count - 1;   //最远距离

                        //首先取第一和第二条边缘
                        first_row = EdgeRow[0];
                        first_column = EdgeColumn[0];

                        second_row = EdgeRow[end_edge_cursel];
                        second_column = EdgeColumn[end_edge_cursel];

                    }
                    else
                    {
                        if (Count >= 4)
                        {
                            //首先取第一和第二条边缘
                            first_row = (EdgeRow[0] + EdgeRow[1]) / 2;
                            first_column = (EdgeColumn[0] + EdgeColumn[1]) / 2;

                            second_row = (EdgeRow[Count - 1] + EdgeRow[Count - 2]) / 2;
                            second_column = (EdgeColumn[Count - 1] + EdgeColumn[Count - 2]) / 2;
                        }
                        else
                        {
                            detect_fail = true;
                        }
                    }
                }
                else
                {
                    detect_fail = true;
                }


                if (!detect_fail)
                {
                    //找到的边缘条数
                    HOperatorSet.DistancePp(first_row, first_column, second_row, second_column, out EdgeDistance);
                    if (EdgeDistance.Length == 0) EdgeDistance = 0;
                    dist = EdgeDistance.ToDArr()[0];

                    //需要校准
                    dist = dist * x_scale_data + EdgePosPara.dist_offset;
                    EdgePosPara.dist_detect_min = EdgePosPara.dist_detect_max = dist;

                    if (setmode)  //在设置界面
                    {
                        ListView_set_handle.Items.Clear();//clear listview

                        for (int i = 0; i < 2; i++)
                        {
                            int cursel = 0;
                            ID = i.ToString();

                            switch (i)
                            {
                                case 0:
                                    {
                                        cursel = 0;
                                        break;
                                    }
                                case 1:
                                    {
                                        cursel = Count - 1;
                                        break;
                                    }
                            }

                            edgelist[0] = "true";
                            edgelist[1] = X_Point.ToString("#0.000");
                            edgelist[2] = Y_Point.ToString("#0.000");
                            ListView_set_handle.Items.Add(ID).SubItems.AddRange(edgelist);

                        }//end for
                    }

                    if (EdgePosPara.dist_judge == 1)
                    {
                        if (dist > EdgePosPara.dist_upper || dist < EdgePosPara.dist_lower)  //NG
                        {
                            EdgePosflag = false;
                            HOperatorSet.SetColor(WindowHandle, "red");
                        }
                    }

                    if (setmode)
                    {
                        ListView_set_handle.Items[1].SubItems.Add(dist.ToString("#0.000"));
                        if (!EdgePosflag) ListView_set_handle.Items[1].ForeColor = Color.Red;
                    }
                    else
                    {
                        if (load_data)
                        {
                            if (EdgePosflag) disp_flag = "OK";
                            else disp_flag = "NG";

                            ListViewItem DATA = new ListViewItem();
                            DATA.Text = "边缘宽度 " + EdgePosPara.win_describe;
                            DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                            DATA.SubItems.Add("窗口" + WindowNo.ToString());
                            DATA.SubItems.Add("宽度=" + dist.ToString("#0.000"));
                            DATA.SubItems.Add(disp_flag);
                            ListViewHandleRunMode.Items.Add(DATA);

                            if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;

                        }

                    }

                    ///显示Cross
                    HOperatorSet.DispCross(WindowHandle, first_row, first_column, 3, EdgePosPara.roi_parameter.Rectangle2_Phi);
                    HOperatorSet.DispCross(WindowHandle, second_row, second_column, 3, EdgePosPara.roi_parameter.Rectangle2_Phi);
                    //显示Line
                    HOperatorSet.DispRectangle2(WindowHandle, first_row, first_column, EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2);
                    HOperatorSet.DispRectangle2(WindowHandle, second_row, second_column, EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2);

                    //添加显示模块
                    HOperatorSet.GenRectangle2(out rect2, first_row, first_column, EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2);
                    HOperatorSet.DispObj(rect2, WindowHandle);
                    HOperatorSet.GenRectangle2(out rect2, second_row, second_column, EdgePosPara.roi_parameter.Rectangle2_Phi, 0, EdgePosPara.roi_parameter.Rectangle2_Length2);
                    HOperatorSet.DispObj(rect2, WindowHandle);

                }
                else
                {
                    EdgePosflag = false;
                    EdgeDistance = 0;
                    HOperatorSet.SetColor(WindowHandle, "red");

                    if (RunMode && load_data)  //只有运行模式
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "边缘宽度 " + EdgePosPara.win_describe;
                        DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                        DATA.SubItems.Add("窗口" + WindowNo.ToString());
                        DATA.SubItems.Add("未检测到边缘!");
                        DATA.SubItems.Add("NG");
                        ListViewHandleRunMode.Items.Add(DATA);
                        ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;
                    }
                }
            }
            catch (System.Exception ex)
            {
                EdgePosflag = false;
            }

            return EdgePosflag;

        }

        //边缘趋势宽度算法
        public bool TrandEdgeWidthDetect(HObject EdgeImage, HTuple WindowHandle, ref EdgeMeasureParameter EdgePosPara, ListView ListView_set_handle, bool RunMode, ListView ListViewHandleRunMode, bool load_data, int b_export_data, int CameraNO, int RegeditNO, int WindowNo)
        {
            HObject ROI, FitLine;
            HTuple element_Row, element_Column, Trend_PointX, Trend_PointY, Trend_Dist, MidPointX, MidPointY;
            HTuple ImgWidht, ImgHeight, EdgeMeasureHandle;
            HTuple EdgeRow, EdgeColumn, EdgeAmplitude, EdgeDistance, element_count;
            HTuple RowBegin, ColBegin, RowEnd, ColEnd, nr, nc, dist, pltuple, Select, Transition;
            double DistMax, DistMin, fit_line_min, fit_line_max;

            int Index, Count, trandedgecount;
            string ID, disp_flag;
            string[] edgelist = new string[5];
            bool EdgePosflag, flag;

            //变量初始化
            HOperatorSet.GenEmptyObj(out ROI);
            HOperatorSet.GenEmptyObj(out FitLine);
            HOperatorSet.SetColor(WindowHandle, "green");

            Trend_PointX = Trend_PointY = null;

            pltuple = 0;
            Count = trandedgecount = 0;
            Index = 1;
            DistMax = 0;
            MidPointX = MidPointY = fit_line_min = fit_line_max = 0;
            EdgePosflag = flag = true;
            disp_flag = "OK";

            if (!RunMode) ListView_set_handle.Items.Clear();

            double x_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].x_scale_data;
            double y_scale_data = CameraOperate.GetInstance.camera_attributes[CameraNO].y_scale_data;

            try
            {
                ////////边缘检测参数
                Transition = get_edge_transition(EdgePosPara.edge_transition);
                Select = get_edge_select(EdgePosPara.edge_select);

                /////trandedgepos
                HOperatorSet.GetImageSize(EdgeImage, out ImgWidht, out ImgHeight);

                element_Row = EdgePosPara.roi_parameter.Rectangle2_Row + (EdgePosPara.roi_parameter.Rectangle2_Length1 - EdgePosPara.roi_parameter.Offset - EdgePosPara.roi_parameter.ElementWidth - EdgePosPara.roi_parameter.Shift * (Index - 1)) * Math.Sin(EdgePosPara.roi_parameter.Rectangle2_Phi);
                element_Column = EdgePosPara.roi_parameter.Rectangle2_Column - (EdgePosPara.roi_parameter.Rectangle2_Length1 - EdgePosPara.roi_parameter.Offset - EdgePosPara.roi_parameter.ElementWidth - EdgePosPara.roi_parameter.Shift * (Index - 1)) * Math.Cos(EdgePosPara.roi_parameter.Rectangle2_Phi);
                HOperatorSet.GenMeasureRectangle2(element_Row, element_Column, EdgePosPara.roi_parameter.Rectangle2_Phi + 4.71227, EdgePosPara.roi_parameter.Rectangle2_Length2, EdgePosPara.roi_parameter.ElementWidth, ImgWidht, ImgHeight, "nearest_neighbor", out EdgeMeasureHandle);

                element_count = (2 * EdgePosPara.roi_parameter.Rectangle2_Length1 - EdgePosPara.roi_parameter.Offset - 2 * EdgePosPara.roi_parameter.ElementWidth) / EdgePosPara.roi_parameter.Shift + 1;

                int Count_ROI = Convert.ToInt32(Math.Floor(element_count.ToDArr()[0]));

                EdgePosPara.edge_count_detect = Count_ROI;

                HOperatorSet.TupleGenConst(Count_ROI - 1, 0, out Trend_Dist);
                EdgePosPara.edge_count_detect = 0;

                for (Index = 1; Index < element_count; Index++)
                {
                    flag = true;
                    HOperatorSet.SetColor(WindowHandle, "green");
                    element_Row = EdgePosPara.roi_parameter.Rectangle2_Row + (EdgePosPara.roi_parameter.Rectangle2_Length1 - EdgePosPara.roi_parameter.Offset - EdgePosPara.roi_parameter.ElementWidth - EdgePosPara.roi_parameter.Shift * (Index - 1)) * Math.Sin(EdgePosPara.roi_parameter.Rectangle2_Phi);
                    element_Column = EdgePosPara.roi_parameter.Rectangle2_Column - (EdgePosPara.roi_parameter.Rectangle2_Length1 - EdgePosPara.roi_parameter.Offset - EdgePosPara.roi_parameter.ElementWidth - EdgePosPara.roi_parameter.Shift * (Index - 1)) * Math.Cos(EdgePosPara.roi_parameter.Rectangle2_Phi);

                    HOperatorSet.TranslateMeasure(EdgeMeasureHandle, element_Row, element_Column);
                    HOperatorSet.GenRectangle2(out ROI, element_Row, element_Column, EdgePosPara.roi_parameter.Rectangle2_Phi + 4.71227, EdgePosPara.roi_parameter.Rectangle2_Length2, EdgePosPara.roi_parameter.ElementWidth);

                    HOperatorSet.MeasurePos(EdgeImage, EdgeMeasureHandle, EdgePosPara.edge_sigma, EdgePosPara.edge_threshold, Transition, Select, out EdgeRow, out EdgeColumn, out EdgeAmplitude, out EdgeDistance);

                    //获取边缘条数
                    trandedgecount = EdgeRow.Length;

                    ID = (Index - 1).ToString();

                    if (trandedgecount >= 2)   //找到边缘了   可以计算宽度
                    {
                        EdgePosPara.edge_count_detect++;

                        edgelist[0] = "true";
                        HOperatorSet.SetColor(WindowHandle, "green");

                        HOperatorSet.DistancePp(EdgeRow[0], EdgeColumn[0], EdgeRow[trandedgecount - 1], EdgeColumn[trandedgecount - 1], out EdgeDistance);

                        //计算中点坐标
                        MidPointX = (EdgeColumn[0].D + EdgeColumn[trandedgecount - 1].D) / 2;
                        MidPointY = (EdgeRow[0].D + EdgeRow[trandedgecount - 1].D) / 2;

                        HOperatorSet.TupleConcat(Trend_PointX, MidPointX, out Trend_PointX);
                        HOperatorSet.TupleConcat(Trend_PointY, MidPointY, out Trend_PointY);

                        HOperatorSet.DispCross(WindowHandle, MidPointY, MidPointX, 10, EdgePosPara.roi_parameter.Rectangle2_Phi);

                        //需要校准
                        EdgeDistance = EdgeDistance.ToDArr()[0] * x_scale_data + EdgePosPara.dist_offset;

                        Trend_Dist[Index - 1] = EdgeDistance[0];  //距离存放

                        //显示Line
                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRow[0], EdgeColumn[0], EdgePosPara.roi_parameter.Rectangle2_Phi, EdgePosPara.roi_parameter.ElementWidth, 0);
                        HOperatorSet.DispRectangle2(WindowHandle, EdgeRow[trandedgecount - 1], EdgeColumn[trandedgecount - 1], EdgePosPara.roi_parameter.Rectangle2_Phi, EdgePosPara.roi_parameter.ElementWidth, 0);
                    }
                    else    //Edge Count< 2  没有找到两条边   需要报警
                    {
                        EdgeDistance = 0;
                        Trend_Dist[Index - 1] = 0;
                        edgelist[0] = "false";
                        flag = false;

                    }

                    //HOperatorSet.DispObj(ROI, WindowHandle);

                    if (!RunMode)  //只有运行模式  需要加载列表
                    {
                        edgelist[1] = MidPointX.D.ToString("#0.000");
                        edgelist[2] = MidPointY.D.ToString("#0.000");
                        edgelist[3] = EdgeDistance.D.ToString("#0.000");

                        ListView_set_handle.Items.Add(Index.ToString()).SubItems.AddRange(edgelist);
                        if (!flag) ListView_set_handle.Items[ListView_set_handle.Items.Count - 1].ForeColor = Color.Yellow;
                    }

                } //for

                //获取距离的数据  把里面是0的元素剔除
                Trend_Dist = Trend_Dist.TupleRemove(Trend_Dist.TupleFind(0));
                EdgePosPara.dist_detect_min = DistMin = Trend_Dist.TupleMin().ToDArr()[0];
                EdgePosPara.dist_detect_max = DistMax = Trend_Dist.TupleMax().ToDArr()[0];

                if (EdgePosPara.dist_judge == 1)  //距离判定
                {
                    if (DistMax > EdgePosPara.dist_upper || DistMin < EdgePosPara.dist_lower)
                    {
                        EdgePosflag = flag = false;
                        HOperatorSet.SetColor(WindowHandle, "red");
                    }
                }

                //拟合直线判定
                FitLine.Dispose();
                HOperatorSet.GenContourPolygonXld(out FitLine, Trend_PointY, Trend_PointX);
                HOperatorSet.FitLineContourXld(FitLine, "tukey", -1, 0, 5, 2, out RowBegin, out ColBegin, out RowEnd, out ColEnd, out nr, out nc, out dist);
                HOperatorSet.DistancePl(Trend_PointY, Trend_PointX, RowBegin, ColBegin, RowEnd, ColEnd, out dist);
                if (RowBegin.Length > 0 && RowEnd.Length > 0)  //显示拟合的直线
                {
                    HOperatorSet.SetColor(WindowHandle, "blue");
                    HOperatorSet.DispObj(FitLine, WindowHandle);
                    FitLine.Dispose();

                    EdgePosPara.fitline_detect_min = dist.TupleMin().ToDArr()[0];
                    EdgePosPara.fitline_detect_max = dist.TupleMax().ToDArr()[0];

                    //公差判定NG
                    if (EdgePosPara.fitline_judge == 1)
                    {
                        if (EdgePosPara.fitline_detect_max > EdgePosPara.fitline_upper || EdgePosPara.fitline_detect_min < EdgePosPara.fitline_lower)
                        {
                            HOperatorSet.SetColor(WindowHandle, "red");
                            EdgePosflag = flag = false;
                        }
                    }

                }
                else
                {
                    EdgePosPara.fitline_detect_min = 0;
                    EdgePosPara.fitline_detect_max = 0;
                }

                //运行模式
                if (RunMode && load_data)
                {
                    disp_flag = EdgePosflag ? "OK" : "NG";

                    ListViewItem DATA = new ListViewItem();
                    DATA.Text = "趋势边缘宽度";
                    DATA.SubItems.Add("相机" + (CameraNO + 1).ToString());
                    DATA.SubItems.Add("窗口" + WindowNo.ToString());
                    DATA.SubItems.Add("测量距离Min:" + DistMin.ToString("#0.000") + ",测量距离Max:" + DistMax.ToString("#0.000"));
                    DATA.SubItems.Add(disp_flag);
                    ListViewHandleRunMode.Items.Add(DATA);

                    if (!EdgePosflag) ListViewHandleRunMode.Items[ListViewHandleRunMode.Items.Count - 1].ForeColor = Color.Red;

                }
            }
            catch (System.Exception ex)
            {
                EdgePosflag = false;
                //MessageBox.Show(ex.Message);
            }

            return EdgePosflag;
        }

        //边缘算法自动执行
        public bool run_edge_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id, int coordinate_cursel)
        {
            bool EdgePosflag = true;

            try
            {
                EdgeMeasureParameter EdgePosPara = new EdgeMeasureParameter();

                List<string> Winlist = new List<string>();
                HObject ROI, affine_roi, ReduceImage, scale_img;
                HTuple ImgWidht, ImgHeight, new_px, new_py, match_hom2d;
                string FilePath, FileName, CamName, RegeditName;
                bool Edgeflag;
                int WinNo = 0;

                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out scale_img);

                new_px = new_py = match_hom2d = null;
                tool_results[camera] = true;

                bool b_save_identification = auto_run.GetInstance.b_save_identification_apply;

                CamName = "Cam" + (camera + 1).ToString();
                RegeditName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeditName + "\\edge_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist); //Get All Window

                for (int i = 0; i < Winlist.Count; i++)
                {
                    Edgeflag = true;
                    WinNo = Convert.ToInt32(Winlist[i]);

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.SetLineWidth(WindowHandle, 1);

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_windowhandle, "margin");
                        HOperatorSet.SetColor(dump_windowhandle, "green");
                    }

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeditName + "\\edge_measure\\" + Winlist[i] + "\\";
                    FileName = "EdgePosROI.reg";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        //读取参数信息
                        read_edge_parameter(0, camera, regedit_id, WinNo);
                        read_roi(ref ROI, WindowHandle, 0, camera, regedit_id, WinNo, false);
                        read_roi_parameter(0, camera, regedit_id, WinNo, false);

                        //变量赋值
                        EdgePosPara = local_edge_parameter[camera];
                        EdgePosPara.roi_parameter = local_edge_parameter[camera].roi_parameter;

                        //clear data
                        if (local_edge_parameter[camera].auto_run_edge_out_data.out_point_x[WinNo] == null) local_edge_parameter[camera].auto_run_edge_out_data.out_point_x[WinNo] = new List<double>();
                        if (local_edge_parameter[camera].auto_run_edge_out_data.out_point_y[WinNo] == null) local_edge_parameter[camera].auto_run_edge_out_data.out_point_y[WinNo] = new List<double>();
                        local_edge_parameter[camera].auto_run_edge_out_data.out_point_x[WinNo].Clear(); local_edge_parameter[camera].auto_run_edge_out_data.out_point_y[WinNo].Clear();
                        local_edge_parameter[camera].auto_run_edge_out_data.out_line_x1[WinNo] = 0; local_edge_parameter[camera].auto_run_edge_out_data.out_line_y1[WinNo] = 0;
                        local_edge_parameter[camera].auto_run_edge_out_data.out_line_x1[WinNo] = 0; local_edge_parameter[camera].auto_run_edge_out_data.out_line_y2[WinNo] = 0;

                        affine_roi.Dispose();
                        if (EdgePosPara.coordinate != 0)
                        {
                            match_hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, EdgePosPara.coordinate - 1);

                            //需要执行跟踪
                            if (match_hom2d != null)
                            {
                                HOperatorSet.AffineTransPoint2d(match_hom2d, EdgePosPara.roi_parameter.Rectangle2_Row, EdgePosPara.roi_parameter.Rectangle2_Column, out new_py, out new_px);
                                HOperatorSet.AffineTransRegion(ROI, out affine_roi, match_hom2d, "false");
                                EdgePosPara.roi_parameter.Rectangle2_Phi += TemplateMatch.GetInstance.local_template_parameter[camera].auto_run_detect_data.out_point_a[EdgePosPara.coordinate - 1][0];

                                EdgePosPara.roi_parameter.Rectangle2_Row = new_py.ToDArr()[0];
                                EdgePosPara.roi_parameter.Rectangle2_Column = new_px.ToDArr()[0];

                            }
                            else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                        }
                        else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);

                        scale_img.Dispose();
                        if (EdgePosPara.CheckImageProcess == 1) HOperatorSet.ScaleImage(run_image[EdgePosPara.color_img_memery], out scale_img, EdgePosPara.Mult, EdgePosPara.Add);
                        else HOperatorSet.CopyObj(run_image[EdgePosPara.color_img_memery], out scale_img, 1, -1);

                        ReduceImage.Dispose();
                        HOperatorSet.ReduceDomain(scale_img, affine_roi, out ReduceImage);
                        HOperatorSet.GetImageSize(ReduceImage, out ImgWidht, out ImgHeight);

                        switch (EdgePosPara.edge_mode)
                        {
                            case 0:  //////EdgePos
                                {
                                    Edgeflag = EdgePosDetect(ReduceImage, WindowHandle, null, true, ListViewHandle, load_data, b_export_data, camera, regedit_id, WinNo);
                                    break;
                                }
                            case 1:  //////TrandEdgePos
                                {
                                    Edgeflag = TrandEdgePosDetect(ReduceImage, WindowHandle, dump_windowhandle, ref EdgePosPara, null, true, ListViewHandle, load_data, b_export_data, camera, regedit_id, WinNo, coordinate_cursel);
                                    break;
                                }
                            case 2: //////EdgeGapPitch
                                {
                                    Edgeflag = EdgePitchDetect(ReduceImage, WindowHandle, ref EdgePosPara, null, 0, true, false, ListViewHandle, load_data, b_export_data, camera, regedit_id, WinNo);
                                    break;
                                }
                            case 3: /////EdgeCenterPitch
                                {
                                    Edgeflag = EdgePitchDetect(ReduceImage, WindowHandle, ref EdgePosPara, null, 1, true, false, ListViewHandle, load_data, b_export_data, camera, regedit_id, WinNo);
                                    break;
                                }
                            case 4: /////EdgeCenterPitch
                                {
                                    Edgeflag = EdgePitchDetect(ReduceImage, WindowHandle, ref EdgePosPara, null, 2, true, false, ListViewHandle, load_data, b_export_data, camera, regedit_id, WinNo);
                                    break;
                                }
                            case 5: /////EdgeWidth
                                {
                                    Edgeflag = EdgeWidthDetect(ReduceImage, WindowHandle, ref EdgePosPara, null, true, false, ListViewHandle, load_data, b_export_data, camera, regedit_id, WinNo);
                                    break;
                                }
                            case 6: /////TrandEdgeWidth
                                {
                                    Edgeflag = TrandEdgeWidthDetect(ReduceImage, WindowHandle, ref EdgePosPara, null, true, ListViewHandle, load_data, b_export_data, camera, regedit_id, WinNo);
                                    break;
                                }
                            default: break;

                        }
                        ReduceImage.Dispose();

                        if (!Edgeflag)
                        {
                            HOperatorSet.SetColor(WindowHandle, "red");
                            if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");
                            EdgePosflag = false;

                            //如果是单独输出IO的，则需要配置端口NG状态
                            if (EdgePosPara.io_select != 0) b_io_ng_out[camera, EdgePosPara.io_select - 1] = true;
                        }
                        else
                        {
                            HOperatorSet.SetColor(WindowHandle, "green");
                            if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "green");
                        }

                        if (EdgePosPara.edge_mode != 1)
                        {
                            HOperatorSet.DispObj(affine_roi, WindowHandle);
                            if (b_save_identification) HOperatorSet.DispObj(affine_roi, dump_windowhandle);

                        }

                        //display_win_imformation(affine_roi, WindowHandle, camera, EdgePosPara.win_describe+ EdgePosPara.dist_detect_min.ToString("0.000")+"um", Edgeflag);

                    }//if file exist

                }//for

            }
            catch (System.Exception ex)
            {
                EdgePosflag = false;
            }

            if (EdgePosflag) return true;
            else
            {
                tool_results[camera] = false;
                return false;
            }

        }
    }

    public class EdgeMeasureParameter
    {

        //图像处理参数
        public int CheckImageProcess { get; set; } = 0;   //是否图像处理
        public double Mult { get; set; } = 1;             //增益
        public double Add { get; set; } = 0;            //对比度

        //训练/匹配参数
        public int edge_mode { get; set; } = 0;            //边缘检测模式定义
        public int coordinate { get; set; } = 0;           //跟踪坐标系
        public int io_select { get; set; } = 0;            //输出IO端口信息
        public string win_describe { get; set; } = "";     //窗口描述
        public int color_img_memery { get; set; } = 0;     //彩色图片内存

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

        public int data_out_memery { get; set; } = 0;     //输出到内存
        public int out_center_apply { get; set; } = 0;
        public int out_deviation_center_apply { get; set; } = 0;
        public int out_line_apply { get; set; } = 0;

        //检测数据
        public List<double> detect_point_x = new List<double>();
        public List<double> detect_point_y = new List<double>();
        public double detect_line_x1 { get; set; } = 0;
        public double detect_line_y1 { get; set; } = 0;
        public double detect_line_x2 { get; set; } = 0;
        public double detect_line_y2 { get; set; } = 0;

        public EdgeMeasureROIParameter roi_parameter = new EdgeMeasureROIParameter();   //ROI数据
        public EdgeMeasureOutData auto_run_edge_out_data = new EdgeMeasureOutData();    //自动运行数据
    };

    public class EdgeMeasureROIParameter
    {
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

    public class EdgeMeasureOutData
    {
        //输出数据信息
        public List<double>[] out_point_x = new List<double>[Memery_Operate.define_win_no];
        public List<double>[] out_point_y = new List<double>[Memery_Operate.define_win_no];

        public double[] out_line_x1 = new double[Memery_Operate.define_win_no];
        public double[] out_line_y1 = new double[Memery_Operate.define_win_no];
        public double[] out_line_x2 = new double[Memery_Operate.define_win_no];
        public double[] out_line_y2 = new double[Memery_Operate.define_win_no];

    };
}
