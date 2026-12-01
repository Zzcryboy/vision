using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace vision
{
    class Pretreatment_Measure
    {

        private static Pretreatment_Measure _instance = null;
        public static Pretreatment_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Pretreatment_Measure();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;

        FileOperate FileOP = new FileOperate();

        public PretreatmentMeasureParameter[,,] pretreatment_measure_parameter = new PretreatmentMeasureParameter[Memery_Operate.define_camera_no, Memery_Operate.define_regedit_no, Memery_Operate.define_win_no];

        public void _init(int program)
        {
            //开始初始化读取参数信息
            b_init = true;

            for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        pretreatment_measure_parameter[i, j, k] = new PretreatmentMeasureParameter();


            List<string> cam_list = new List<string>();
            List<string> regedit_list = new List<string>();
            List<string> win_list = new List<string>();
            int cam_no, regedit_no, win_no;
            string CameraName, RegeditName;

            string ProgramName = "PM" + program.ToString();
            string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\";
            FileOP.GetFolderName(FilePath, ref cam_list);

            //读取相机参数信息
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

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\pretreatment_measure\\";
                    FileOP.GetFolderName(FilePath, ref win_list);
                    for (int k = 0; k < win_list.Count; k++)  //for win
                    {
                        win_no = Convert.ToInt16(win_list[k]);

                        if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            read_all_pretreatment_parameter(program, cam_no, regedit_no, win_no);
                    }
                }

            }

            b_init = false;

        }

        private void read_all_pretreatment_parameter(int program, int camera, int regedit, int winno)
        {
            try
            {
                read_roi(ref pretreatment_measure_parameter[camera, regedit, winno].ROI, null, program, camera, regedit, winno.ToString(), false);
                read_roi_points(program, camera, regedit, winno.ToString());
                read_lut(program, camera, regedit, winno.ToString(), false);
                read_parameter(program, camera, regedit, winno.ToString());

            }
            catch (Exception ex)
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\";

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

        public void load_memery_select_input(ref ComboBox ComboBoxHandle, ComboBox win_list)
        {
            try
            {
                ComboBoxHandle.Items.Clear();
                ComboBoxHandle.Items.Add("原始图像");
                ComboBoxHandle.Items.Add("灰度图像");
                ComboBoxHandle.Items.Add("R通道");
                ComboBoxHandle.Items.Add("G通道");
                ComboBoxHandle.Items.Add("B通道");
                ComboBoxHandle.Items.Add("H通道");
                ComboBoxHandle.Items.Add("S通道");
                ComboBoxHandle.Items.Add("V通道");

                if (win_list.Items.Count > 1)
                {
                    for (int i = 0; i < win_list.Items.Count - 1; i++)
                    {
                        if (i < win_list.SelectedIndex) ComboBoxHandle.Items.Add("预处理" + i.ToString());

                    }
                }

                ComboBoxHandle.SelectedIndex = 0;
            }
            catch (Exception)
            {

            }
        }

        public void SaveROI(HObject ROI, int camera, int regedit_id, string WinListName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNo = Convert.ToInt32(WinListName);
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinListName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);
                pretreatment_measure_parameter[camera, regedit_id, WinNo].ROI = ROI;

                double px = CameraOperate.GetInstance.PointColumn.ToDArr()[0];
                double py = CameraOperate.GetInstance.PointRow.ToDArr()[0];

                //保存ROI坐标
                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");
                XElement roi_row = new XElement("roi_row", py);
                XElement roi_column = new XElement("roi_column", px);
                root_xel.Add(roi_row);
                root_xel.Add(roi_column);
                XDoc.Add(root_xel);
                FileName = "ROI.xml";
                XDoc.Save(FilePath + FileName);

                pretreatment_measure_parameter[camera, regedit_id, WinNo].roi_py = py;
                pretreatment_measure_parameter[camera, regedit_id, WinNo].roi_px = px;

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        public void read_roi(ref HObject ROI, HTuple WindowHandle, int program, int camera, int regedit_id, string WinListName, bool display)
        {
            try
            {
                string pro_name;

                if (b_init) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                int WinNo = Convert.ToInt32(WinListName);
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinListName + "\\";
                string FileName = "ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out ROI);
                    ROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out ROI, FilePath + FileName);

                        if (b_init) pretreatment_measure_parameter[camera, regedit_id, WinNo].ROI = ROI;

                    }
                    else
                    {
                        HOperatorSet.CopyObj(pretreatment_measure_parameter[camera, regedit_id, WinNo].ROI, out ROI, 1, -1);
                    }

                    if (display)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.DispObj(ROI, WindowHandle);
                    }
                }
                else ROI = null;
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinName + "\\";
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

        public void read_roi_points(int program, int camera, int regedit_id, string WinListName)
        {
            try
            {
                if (!b_init && GlobalVariables.High_SpeedMode) return;

                int WinNo = 0;
                string FilePath, FileName, pro_name;

                if (b_init) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                if (WinListName != "") WinNo = Convert.ToInt32(WinListName);

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinListName + "\\";
                FileName = "ROI.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {

                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    if (root_xele.Element("roi_row") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].roi_py = Convert.ToDouble(root_xele.Element("roi_row").Value);
                    if (root_xele.Element("roi_column") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].roi_px = Convert.ToDouble(root_xele.Element("roi_column").Value);
                }
            }
            catch (System.Exception ex)
            {
            }


        }

        public void SavePara(int camera, int regedit_id, string WinListName)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNO = Convert.ToInt16(WinListName);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinListName + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement color_img_memery = new XElement("color_img_memery", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement pretreatment_type = new XElement("pretreatment_type", pretreatment_measure_parameter[camera, regedit_id, WinNO].pretreatment_type);
                XElement pretreatment_name = new XElement("pretreatment_name", pretreatment_measure_parameter[camera, regedit_id, WinNO].pretreatment_name);
                XElement color_sen = new XElement("color_sen", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_sen);
                XElement color_area = new XElement("color_area", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_area);
                XElement color_h_lower = new XElement("color_h_lower", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_h_lower);
                XElement color_h_upper = new XElement("color_h_upper", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_h_upper);
                XElement color_s_lower = new XElement("color_s_lower", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_s_lower);
                XElement color_s_upper = new XElement("color_s_upper", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_s_upper);
                XElement color_v_lower = new XElement("color_v_lower", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_v_lower);
                XElement color_v_upper = new XElement("color_v_upper", pretreatment_measure_parameter[camera, regedit_id, WinNO].color_v_upper);
                XElement pretreatment_parameter1 = new XElement("pretreatment_parameter1", pretreatment_measure_parameter[camera, regedit_id, WinNO].pretreatment_parameter1);
                XElement pretreatment_parameter2 = new XElement("pretreatment_parameter2", pretreatment_measure_parameter[camera, regedit_id, WinNO].pretreatment_parameter2);
                XElement pretreatment_parameter3 = new XElement("pretreatment_parameter3", pretreatment_measure_parameter[camera, regedit_id, WinNO].pretreatment_parameter3);

                root_xel.Add(color_img_memery);
                root_xel.Add(pretreatment_type);
                root_xel.Add(pretreatment_name);
                root_xel.Add(color_sen);
                root_xel.Add(color_area);
                root_xel.Add(color_h_lower);
                root_xel.Add(color_h_upper);
                root_xel.Add(color_s_lower);
                root_xel.Add(color_s_upper);
                root_xel.Add(color_v_lower);
                root_xel.Add(color_v_upper);
                root_xel.Add(pretreatment_parameter1);
                root_xel.Add(pretreatment_parameter2);
                root_xel.Add(pretreatment_parameter3);

                XDoc.Add(root_xel);

                string FileName = "parameter.xml";
                XDoc.Save(FilePath + FileName);


            }
            catch (System.Exception ex)
            {

            }
        }

        public void read_parameter(int program, int camera, int regedit_id, string WinListName)
        {
            try
            {
                if (!b_init && GlobalVariables.High_SpeedMode) return;

                string pro_name;

                if (b_init) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                int WinNo = Convert.ToInt16(WinListName);

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinListName + "\\";
                string FileName = "parameter.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    if (root_xele.Element("color_img_memery") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                    if (root_xele.Element("pretreatment_type") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].pretreatment_type = Convert.ToInt16(root_xele.Element("pretreatment_type").Value);
                    if (root_xele.Element("pretreatment_name") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].pretreatment_name = Convert.ToString(root_xele.Element("pretreatment_name").Value);
                    if (root_xele.Element("color_sen") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_sen = Convert.ToInt16(root_xele.Element("color_sen").Value);
                    if (root_xele.Element("color_area") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_area = Convert.ToInt16(root_xele.Element("color_area").Value);
                    if (root_xele.Element("color_h_lower") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_h_lower = Convert.ToInt16(root_xele.Element("color_h_lower").Value);
                    if (root_xele.Element("color_h_upper") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_h_upper = Convert.ToInt16(root_xele.Element("color_h_upper").Value);
                    if (root_xele.Element("color_s_lower") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_s_lower = Convert.ToInt16(root_xele.Element("color_s_lower").Value);
                    if (root_xele.Element("color_s_upper") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_s_upper = Convert.ToInt16(root_xele.Element("color_s_upper").Value);
                    if (root_xele.Element("color_v_lower") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_v_lower = Convert.ToInt16(root_xele.Element("color_v_lower").Value);
                    if (root_xele.Element("color_v_upper") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].color_v_upper = Convert.ToInt16(root_xele.Element("color_v_upper").Value);
                    if (root_xele.Element("pretreatment_parameter1") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].pretreatment_parameter1 = Convert.ToDouble(root_xele.Element("pretreatment_parameter1").Value);
                    if (root_xele.Element("pretreatment_parameter2") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].pretreatment_parameter2 = Convert.ToDouble(root_xele.Element("pretreatment_parameter2").Value);
                    if (root_xele.Element("pretreatment_parameter3") != null) pretreatment_measure_parameter[camera, regedit_id, WinNo].pretreatment_parameter3 = Convert.ToDouble(root_xele.Element("pretreatment_parameter3").Value);

                }

            }
            catch (System.Exception ex)
            {

            }
        }

        public void save_lut(PretreatmentMeasureParameter parameter, int camera, int regedit_id, string WinListName)
        {

            int WinNO = 0;
            if (WinListName != "") WinNO = Convert.ToInt16(WinListName);

            string CamName = "Cam" + (camera + 1).ToString();
            string RegeName = "Regedit" + (regedit_id + 1).ToString();
            string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinListName + "\\";
            if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

            string FileName = "LutH.tup";
            HOperatorSet.WriteTuple(parameter.lut_h, FilePath + FileName);
            FileName = "LutS.tup";
            HOperatorSet.WriteTuple(parameter.lut_s, FilePath + FileName);
            FileName = "LutV.tup";
            HOperatorSet.WriteTuple(parameter.lut_v, FilePath + FileName);

            pretreatment_measure_parameter[camera, regedit_id, WinNO].lut_h = parameter.lut_h;
            pretreatment_measure_parameter[camera, regedit_id, WinNO].lut_s = parameter.lut_s;
            pretreatment_measure_parameter[camera, regedit_id, WinNO].lut_v = parameter.lut_v;
        }

        public void read_lut(int program, int camera, int regedit_id, string WinListName, bool mix_pro_mode)
        {
            if (!b_init && GlobalVariables.High_SpeedMode && !mix_pro_mode) return;

            string pro_name = "";

            HTuple lut_h, lut_s, lut_v;
            lut_h = lut_s = lut_v = null;

            string CamName = "Cam" + (camera + 1).ToString();
            string RegeName = "Regedit" + (regedit_id + 1).ToString();
            int WinNO = Convert.ToInt16(WinListName);

            if (mix_pro_mode || b_init) pro_name = "PM" + program.ToString();
            else pro_name = GlobalVariables.global_input_varible.program_name;

            string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + WinListName + "\\";
            string FileName = "LutH.tup";
            if (FileOP.FileExist(FilePath, FileName))
            {
                HOperatorSet.ReadTuple(FilePath + FileName, out lut_h);
                pretreatment_measure_parameter[camera, regedit_id, WinNO].lut_h = lut_h;

            }

            FileName = "LutS.tup";
            if (FileOP.FileExist(FilePath, FileName))
            {
                HOperatorSet.ReadTuple(FilePath + FileName, out lut_s);
                pretreatment_measure_parameter[camera, regedit_id, WinNO].lut_s = lut_s;
            }

            FileName = "LutV.tup";
            if (FileOP.FileExist(FilePath, FileName))
            {
                HOperatorSet.ReadTuple(FilePath + FileName, out lut_v);
                pretreatment_measure_parameter[camera, regedit_id, WinNO].lut_v = lut_v;
            }

        }

        public void load_memery_list(ref ComboBox comboBox_handle, int camera, int regedit_id)
        {
            try
            {
                List<string> Winlist = new List<string>();

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist);

                comboBox_handle.Items.Clear();
                comboBox_handle.Items.Add("原始图");
                comboBox_handle.Items.Add("灰度图");
                comboBox_handle.Items.Add("R通道");
                comboBox_handle.Items.Add("G通道");
                comboBox_handle.Items.Add("B通道");
                comboBox_handle.Items.Add("H通道");
                comboBox_handle.Items.Add("S通道");
                comboBox_handle.Items.Add("V通道");

                for (int i = 0; i < Winlist.Count; i++) comboBox_handle.Items.Add("预处理" + Winlist[i]);

                if (comboBox_handle.Items.Count > 0) comboBox_handle.SelectedIndex = 0;
            }
            catch (Exception)
            {

            }
        }

        public void load_memery_list(ref List<string> memery_list, int camera, int regedit_id)
        {
            try
            {
                List<string> Winlist = new List<string>();

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist);

                memery_list.Clear();
                memery_list.Add("原始图");
                memery_list.Add("灰度图");
                memery_list.Add("R通道");
                memery_list.Add("G通道");
                memery_list.Add("B通道");
                memery_list.Add("H通道");
                memery_list.Add("S通道");
                memery_list.Add("V通道");

                for (int i = 0; i < Winlist.Count; i++) memery_list.Add("预处理" + Winlist[i]);

            }
            catch (Exception)
            {

            }
        }

        public bool colordetect_measure(HObject[] OriginImage, HTuple WindowHandle, PretreatmentMeasureParameter parameter, int camera, int regedit_id, string WinName, bool auto_mode)
        {
            bool tool_flag = true;

            try
            {
                //PretreatmentMeasureParameter parameter = new PretreatmentMeasureParameter();

                int WinNO = 0;
                // Local iconic variables 
                HObject rect;
                HObject ho_ImageInverseH, ho_ImageScaled;
                HObject ho_ImageInverseS, ho_ImageInverseV, ho_ImageResult1;
                HObject ho_ImageResult2;

                // Local control variables 
                HTuple range, min_h, max_h, min_s, max_s, min_v, max_v;
                HTuple hv_minH, hv_maxH, hv_slopeHmin;
                HTuple hv_GrayValueH, hv_GrayValueS, hv_GrayValueV;
                HTuple hv_slopeHmax, hv_minS, hv_maxS, hv_slopeSmin, hv_slopeSmax;
                HTuple hv_minV, hv_maxV, hv_slopeVmin, hv_slopeVmax, hv_lutH;
                HTuple hv_lutS, hv_lutV, hv_i, hv_distHmin1 = new HTuple();
                HTuple hv_distHmin2 = new HTuple(), hv_distHmin = new HTuple();
                HTuple hv_X = new HTuple(), hv_grayHmin = new HTuple(), hv_distHmax1 = new HTuple();
                HTuple hv_distHmax2 = new HTuple(), hv_distHmax = new HTuple();
                HTuple hv_grayHmax = new HTuple(), hv_grayH = new HTuple();
                HTuple hv_distSmin = new HTuple(), hv_graySmin = new HTuple();
                HTuple hv_distSmax = new HTuple(), hv_graySmax = new HTuple();
                HTuple hv_grayS = new HTuple(), hv_distVmin = new HTuple();
                HTuple hv_grayVmin = new HTuple(), hv_distVmax = new HTuple();
                HTuple hv_grayVmax = new HTuple(), hv_grayV = new HTuple();

                hv_GrayValueH = new HTuple();
                hv_GrayValueS = new HTuple();
                hv_GrayValueV = new HTuple();

                // Initialize local and output iconic variables 
                HOperatorSet.GenEmptyObj(out rect);
                HOperatorSet.GenEmptyObj(out ho_ImageInverseH);
                HOperatorSet.GenEmptyObj(out ho_ImageInverseS);
                HOperatorSet.GenEmptyObj(out ho_ImageInverseV);
                HOperatorSet.GenEmptyObj(out ho_ImageResult1);
                HOperatorSet.GenEmptyObj(out ho_ImageResult2);

                WinNO = Convert.ToInt32(WinName);

                if (auto_mode)
                {
                    //读取ROI点坐标
                    read_roi_points(0, camera, regedit_id, WinName);

                    double Start_Row = pretreatment_measure_parameter[camera, regedit_id, WinNO].roi_py;
                    double Start_Column = pretreatment_measure_parameter[camera, regedit_id, WinNO].roi_px;

                    rect.Dispose();
                    HOperatorSet.GenRectangle1(out rect, Start_Row - parameter.color_area, Start_Column - parameter.color_area, Start_Row + parameter.color_area, Start_Column + parameter.color_area);

                    hv_minH = hv_maxH = null;

                    HOperatorSet.MinMaxGray(rect, OriginImage[5], 0, out min_h, out max_h, out range);
                    HOperatorSet.MinMaxGray(rect, OriginImage[6], 0, out min_s, out max_s, out range);
                    HOperatorSet.MinMaxGray(rect, OriginImage[7], 0, out min_v, out max_v, out range);

                    int Limit = parameter.color_sen * 2;

                    if (((max_h - min_h).TupleInt().TupleAbs()) < ((max_h - min_h + 255).TupleInt().TupleAbs()))  //不需要取反
                    {
                        hv_minH = (min_h).TupleInt() - Limit;
                        hv_maxH = (max_h).TupleInt() + Limit;

                        //min max
                        if (hv_minH < 0) parameter.color_h_lower = hv_minH = hv_minH + 255;
                        if (hv_minH > 255) parameter.color_h_lower = hv_minH = hv_minH - 255;
                        else parameter.color_h_lower = hv_minH;

                        if (hv_maxH < 0) parameter.color_h_upper = hv_maxH = hv_maxH + 255;
                        if (hv_maxH > 255) parameter.color_h_upper = hv_maxH = hv_maxH - 255;
                        else parameter.color_h_upper = hv_maxH;

                    }
                    else //需要取反
                    {
                        hv_minH = (max_h).TupleInt() - Limit;
                        hv_maxH = (min_h).TupleInt() + Limit;

                        //min max
                        if (hv_minH < 0) parameter.color_h_lower = hv_minH = hv_minH + 255;
                        if (hv_minH > 255) parameter.color_h_lower = hv_minH = hv_minH - 255;
                        else parameter.color_h_lower = hv_minH;

                        if (hv_maxH < 0) parameter.color_h_upper = hv_maxH = hv_maxH + 255;
                        if (hv_maxH > 255) parameter.color_h_upper = hv_maxH = hv_maxH - 255;
                        else parameter.color_h_upper = hv_maxH;

                    }
                    hv_slopeHmin = (75 * 6.28) / 360;
                    hv_slopeHmax = (75 * 6.28) / 360;

                    //S的颜色挑选参数
                    parameter.color_s_lower = hv_minS = min_s.TupleInt() - Limit;
                    parameter.color_s_upper = hv_maxS = max_s.TupleInt() + Limit;

                    if (hv_minS < 0) parameter.color_s_lower = hv_minS = 0;
                    if (hv_maxS > 255) parameter.color_s_upper = hv_maxS = 255;
                    hv_slopeSmin = (75 * 6.28) / 360;
                    hv_slopeSmax = (75 * 6.28) / 360;

                    //V 的颜色挑选参数
                    parameter.color_v_lower = hv_minV = min_v.TupleInt() - Limit;
                    parameter.color_v_upper = hv_maxV = max_v.TupleInt() + Limit;
                    if (hv_minV < 0) parameter.color_v_lower = hv_minV = 0;
                    if (hv_maxV > 255) parameter.color_v_upper = hv_maxV = 255;
                    hv_slopeVmin = (75 * 6.28) / 360;
                    hv_slopeVmax = (75 * 6.28) / 360;
                }
                else
                {
                    //H的颜色参数
                    hv_minH = parameter.color_h_lower;
                    hv_maxH = parameter.color_h_upper;
                    hv_slopeHmin = (75 * 6.28) / 360;
                    hv_slopeHmax = (75 * 6.28) / 360;
                    //S的颜色挑选参数
                    hv_minS = parameter.color_s_lower;
                    hv_maxS = parameter.color_s_upper;
                    hv_slopeSmin = (75 * 6.28) / 360;
                    hv_slopeSmax = (75 * 6.28) / 360;
                    //V 的颜色挑选参数
                    hv_minV = parameter.color_v_lower;
                    hv_maxV = parameter.color_v_upper;
                    hv_slopeVmin = (75 * 6.28) / 360;
                    hv_slopeVmax = (75 * 6.28) / 360;
                }


                hv_lutH = new HTuple();
                hv_lutS = new HTuple();
                hv_lutV = new HTuple();

                //首先获取H的LutH图
                for (hv_i = 0; (int)hv_i <= 255; hv_i = (int)hv_i + 1)
                {
                    //如果minH 比maxH小，
                    if ((int)(new HTuple(hv_minH.TupleLess(hv_maxH))) != 0)
                    {
                        if ((int)((new HTuple(hv_i.TupleGreaterEqual(hv_minH))).TupleAnd(new HTuple(hv_i.TupleLessEqual(
                            hv_maxH)))) != 0)
                        {
                            //该区域，亮度 为255
                            hv_lutH = hv_lutH.TupleConcat(255);
                        }
                        else
                        {
                            //其他区域需要计算距离minH 和maxH的颜色空间距离
                            //先判断和MinH的空间距离
                            hv_distHmin1 = ((((hv_i - hv_minH)).TupleAbs())).TupleInt();
                            hv_distHmin2 = (((((hv_i - 255) - hv_minH)).TupleAbs())).TupleInt();
                            if ((int)(new HTuple(hv_distHmin1.TupleLess(hv_distHmin2))) != 0)
                            {
                                hv_distHmin = hv_distHmin1.Clone();
                            }
                            else
                            {
                                hv_distHmin = hv_distHmin2.Clone();
                            }
                            hv_X = hv_slopeHmax.TupleTan();

                            hv_grayHmin = ((255 - (hv_distHmin * hv_X))).TupleInt();

                            //添加的语句
                            if ((int)(new HTuple(hv_grayHmin.TupleLess(0))) != 0)
                            {
                                hv_grayHmin = 0;
                            }
                            //再判断和MaxH的空间距离
                            hv_distHmax1 = ((((hv_i - hv_maxH)).TupleAbs())).TupleInt();
                            hv_distHmax2 = (((((hv_i + 255) - hv_maxH)).TupleAbs())).TupleInt();
                            if ((int)(new HTuple(hv_distHmax1.TupleLess(hv_distHmax2))) != 0)
                            {
                                hv_distHmax = hv_distHmax1.Clone();
                            }
                            else
                            {
                                hv_distHmax = hv_distHmax2.Clone();
                            }
                            hv_X = hv_slopeHmax.TupleTan();
                            hv_grayHmax = ((255 - (hv_distHmax * hv_X))).TupleInt();
                            //添加的语句
                            if ((int)(new HTuple(hv_grayHmax.TupleLess(0))) != 0)
                            {
                                hv_grayHmax = 0;
                            }
                            //再判断亮度的 最大值，取最大值
                            if ((int)(new HTuple(hv_grayHmin.TupleLessEqual(hv_grayHmax))) != 0)
                            {
                                hv_grayH = hv_grayHmax.Clone();
                            }
                            else
                            {
                                hv_grayH = hv_grayHmin.Clone();
                            }
                            if ((int)(new HTuple(hv_grayH.TupleLess(0))) != 0)
                            {
                                hv_grayH = 0;
                            }
                            if ((int)(new HTuple(hv_grayH.TupleGreater(255))) != 0)
                            {
                                hv_grayH = 255;
                            }
                            hv_lutH = hv_lutH.TupleConcat(hv_grayH);
                        }

                        //如果minH 比maxH大，
                    }
                    else
                    {
                        if ((int)((new HTuple(hv_i.TupleGreaterEqual(hv_minH))).TupleOr(new HTuple(hv_i.TupleLessEqual(hv_maxH)))) != 0)
                        {
                            //该区域，亮度 为255
                            hv_lutH = hv_lutH.TupleConcat(255);
                        }
                        else
                        {
                            //其他区域需要计算距离minH 和maxH的颜色空间距离
                            //先判断和MinH的空间距离
                            hv_distHmin1 = ((((hv_i - hv_minH)).TupleAbs())).TupleInt();
                            hv_distHmin2 = (((((hv_i + 255) - hv_minH)).TupleAbs())).TupleInt();
                            if ((int)(new HTuple(hv_distHmin1.TupleLess(hv_distHmin2))) != 0)
                            {
                                hv_distHmin = hv_distHmin1.Clone();
                            }
                            else
                            {
                                hv_distHmin = hv_distHmin2.Clone();
                            }
                            hv_X = hv_slopeHmax.TupleTan();
                            hv_grayHmin = ((255 - (hv_distHmin * hv_X))).TupleInt();
                            //再判断和MaxH的空间距离
                            hv_distHmax1 = ((((hv_i - hv_maxH)).TupleAbs())).TupleInt();
                            hv_distHmax2 = (((((hv_i - 255) - hv_maxH)).TupleAbs())).TupleInt();
                            if ((int)(new HTuple(hv_distHmax1.TupleLess(hv_distHmax2))) != 0)
                            {
                                hv_distHmax = hv_distHmax1.Clone();
                            }
                            else
                            {
                                hv_distHmax = hv_distHmax2.Clone();
                            }
                            hv_X = hv_slopeHmax.TupleTan();
                            hv_grayHmax = ((255 - (hv_distHmax * hv_X))).TupleInt();

                            //再判断亮度的 最大值，取最大值
                            if ((int)(new HTuple(hv_grayHmin.TupleLessEqual(hv_grayHmax))) != 0)
                            {
                                hv_grayH = hv_grayHmax.Clone();
                            }
                            else
                            {
                                hv_grayH = hv_grayHmin.Clone();
                            }
                            if ((int)(new HTuple(hv_grayH.TupleLess(0))) != 0)
                            {
                                hv_grayH = 0;
                            }
                            if ((int)(new HTuple(hv_grayH.TupleGreater(255))) != 0)
                            {
                                hv_grayH = 255;
                            }
                            hv_lutH = hv_lutH.TupleConcat(hv_grayH);
                        }
                    }
                }
                //获取 LutS
                for (hv_i = 0; (int)hv_i <= 255; hv_i = (int)hv_i + 1)
                {
                    if ((int)((new HTuple(hv_i.TupleGreaterEqual(hv_minS))).TupleAnd(new HTuple(hv_i.TupleLessEqual(hv_maxS)))) != 0)
                    {
                        //该区域，亮度 为255
                        hv_lutS = hv_lutS.TupleConcat(255);
                    }
                    else
                    {
                        hv_distSmin = ((((hv_i - hv_minS)).TupleAbs())).TupleInt();

                        hv_X = hv_slopeSmax.TupleTan();

                        hv_graySmin = ((255 - (hv_distSmin * hv_X))).TupleInt();

                        //S需要添加的
                        if ((int)(new HTuple(hv_graySmin.TupleLess(0))) != 0)
                        {
                            hv_graySmin = 0;
                        }

                        //再判断和MaxH的空间距离
                        hv_distSmax = ((((hv_i - hv_maxS)).TupleAbs())).TupleInt();

                        hv_X = hv_slopeSmax.TupleTan();
                        hv_graySmax = ((255 - (hv_distSmax * hv_X))).TupleInt();

                        if ((int)(new HTuple(hv_graySmax.TupleLess(0))) != 0)
                        {
                            hv_graySmax = 0;
                        }

                        //再判断亮度的 最大值，取最大值
                        if ((int)(new HTuple(hv_graySmin.TupleLessEqual(hv_graySmax))) != 0)
                        {
                            hv_grayS = hv_graySmax.Clone();
                        }
                        else
                        {
                            hv_grayS = hv_graySmin.Clone();
                        }

                        if ((int)(new HTuple(hv_grayS.TupleLess(0))) != 0)
                        {
                            hv_grayS = 0;
                        }
                        if ((int)(new HTuple(hv_grayS.TupleGreater(255))) != 0)
                        {
                            hv_grayS = 255;
                        }
                        hv_lutS = hv_lutS.TupleConcat(hv_grayS);
                    }
                }
                //获取lutV
                for (hv_i = 0; (int)hv_i <= 255; hv_i = (int)hv_i + 1)
                {
                    if ((int)((new HTuple(hv_i.TupleGreaterEqual(hv_minV))).TupleAnd(new HTuple(hv_i.TupleLessEqual(
                        hv_maxV)))) != 0)
                    {
                        //该区域，亮度 为255
                        hv_lutV = hv_lutV.TupleConcat(255);
                    }
                    else
                    {
                        hv_distVmin = ((((hv_i - hv_minV)).TupleAbs())).TupleInt();

                        hv_X = hv_slopeVmax.TupleTan();

                        hv_grayVmin = ((255 - (hv_distVmin * hv_X))).TupleInt();

                        if ((int)(new HTuple(hv_grayVmin.TupleLess(0))) != 0)
                        {
                            hv_grayVmin = 0;
                        }
                        //再判断和MaxH的空间距离

                        hv_distVmax = ((((hv_i - hv_maxV)).TupleAbs())).TupleInt();

                        hv_X = hv_slopeVmax.TupleTan();
                        hv_grayVmax = ((255 - (hv_distVmax * hv_X))).TupleInt();

                        if ((int)(new HTuple(hv_grayVmax.TupleLess(0))) != 0)
                        {
                            hv_grayVmax = 0;
                        }
                        //再判断亮度的 最大值，取最大值
                        if ((int)(new HTuple(hv_grayVmin.TupleLessEqual(hv_grayVmax))) != 0)
                        {
                            hv_grayV = hv_grayVmax.Clone();
                        }
                        else
                        {
                            hv_grayV = hv_grayVmin.Clone();
                        }

                        if ((int)(new HTuple(hv_grayV.TupleLess(0))) != 0)
                        {
                            hv_grayV = 0;
                        }
                        if ((int)(new HTuple(hv_grayV.TupleGreater(255))) != 0)
                        {
                            hv_grayV = 255;
                        }
                        hv_lutV = hv_lutV.TupleConcat(hv_grayV);
                    }
                }

                //保存LUT配方
                parameter.lut_h = hv_lutH;
                parameter.lut_s = hv_lutS;
                parameter.lut_v = hv_lutV;
                save_lut(parameter, camera, regedit_id, WinName);

                ho_ImageInverseH.Dispose();
                HOperatorSet.LutTrans(OriginImage[5], out ho_ImageInverseH, hv_lutH);
                ho_ImageInverseS.Dispose();
                HOperatorSet.LutTrans(OriginImage[6], out ho_ImageInverseS, hv_lutS);
                ho_ImageInverseV.Dispose();
                HOperatorSet.LutTrans(OriginImage[7], out ho_ImageInverseV, hv_lutV);

                ho_ImageResult1.Dispose();
                HOperatorSet.MultImage(ho_ImageInverseH, ho_ImageInverseS, out ho_ImageResult1, 0.0039, 0);
                ho_ImageResult2.Dispose();
                HOperatorSet.MultImage(ho_ImageResult1, ho_ImageInverseV, out ho_ImageResult2, 0.0039, 0);

                ho_ImageInverseH.Dispose();
                ho_ImageInverseS.Dispose();
                ho_ImageInverseV.Dispose();
                ho_ImageResult1.Dispose();

                OriginImage[8 + WinNO].Dispose();
                HOperatorSet.CopyObj(ho_ImageResult2, out OriginImage[8 + WinNO], 1, -1);

                HOperatorSet.DispObj(OriginImage[8 + WinNO], WindowHandle);

                tool_flag = true;

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
                tool_flag = false;
            }

            return tool_flag;
        }

        public bool pretreatment_measure(ref HObject[] OriginImage, HTuple WindowHandle, ref PretreatmentMeasureParameter parameter, int program, int camera, int regedit_id, string WinName, bool auto_mode)
        {
            bool tool_flag = true;

            try
            {
                int WinNO = 0;

                HObject scale_img;
                HOperatorSet.GenEmptyObj(out scale_img);

                if (WinName != "") WinNO = Convert.ToInt32(WinName);

                switch (parameter.pretreatment_type)
                {
                    case 0: //颜色萃取
                        {
                            tool_flag = colordetect_measure(OriginImage, WindowHandle, parameter, camera, regedit_id, WinName, auto_mode);
                            break;
                        }
                    case 1: //图像增强
                        {
                            scale_img.Dispose();
                            HOperatorSet.ScaleImage(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2);

                            OriginImage[8 + WinNO].Dispose();
                            HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                            HOperatorSet.DispObj(OriginImage[8 + WinNO], WindowHandle);

                            scale_img.Dispose();

                            break;
                        }
                    case 2: //图像对比度
                        {
                            scale_img.Dispose();
                            HOperatorSet.Emphasize(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2, parameter.pretreatment_parameter3);

                            OriginImage[8 + WinNO].Dispose();
                            HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                            HOperatorSet.DispObj(OriginImage[8 + WinNO], WindowHandle);

                            scale_img.Dispose();

                            break;
                        }
                    case 3: //图像膨胀
                        {
                            scale_img.Dispose();
                            HOperatorSet.GrayErosionRect(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2);

                            OriginImage[8 + WinNO].Dispose();
                            HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                            HOperatorSet.DispObj(OriginImage[8 + WinNO], WindowHandle);

                            scale_img.Dispose();

                            break;
                        }
                    case 4: //图像收缩
                        {
                            scale_img.Dispose();
                            HOperatorSet.GrayDilationRect(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2);

                            OriginImage[8 + WinNO].Dispose();
                            HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                            HOperatorSet.DispObj(OriginImage[8 + WinNO], WindowHandle);

                            scale_img.Dispose();

                            break;
                        }
                    case 5: //中值滤波
                        {
                            scale_img.Dispose();
                            HOperatorSet.MedianImage(OriginImage[parameter.color_img_memery], out scale_img, "square", parameter.pretreatment_parameter1, "mirrored");

                            OriginImage[8 + WinNO].Dispose();
                            HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                            HOperatorSet.DispObj(OriginImage[8 + WinNO], WindowHandle);

                            scale_img.Dispose();

                            break;
                        }
                    default: break;
                }
            }
            catch (Exception)
            {

                tool_flag = false;
            }

            return tool_flag;
        }

        public bool run_pretreatment_measure(ref HObject[] OriginImage, int program, int camera, int regedit_id, bool mix_mode)
        {
            bool tool_flag = true;
            try
            {
                HObject scale_img, ho_ImageInverseH, ho_ImageInverseS, ho_ImageInverseV, ho_ImageResult1, ho_ImageResult2;
                string FileName, pro_name;
                List<string> Winlist = new List<string>();
                int WinNO = 0;

                HOperatorSet.GenEmptyObj(out scale_img);
                HOperatorSet.GenEmptyObj(out ho_ImageInverseH);
                HOperatorSet.GenEmptyObj(out ho_ImageInverseS);
                HOperatorSet.GenEmptyObj(out ho_ImageInverseV);
                HOperatorSet.GenEmptyObj(out ho_ImageResult1);
                HOperatorSet.GenEmptyObj(out ho_ImageResult2);

                PretreatmentMeasureParameter parameter = new PretreatmentMeasureParameter();

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                if (mix_mode) pro_name = "PM" + program.ToString();
                else pro_name = GlobalVariables.global_input_varible.program_name;

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt32(Winlist[i]);

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\pretreatment_measure\\" + Winlist[i] + "\\";
                    FileName = "parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        read_parameter(0, camera, regedit_id, Winlist[i]);
                        parameter = pretreatment_measure_parameter[camera, regedit_id, WinNO];

                        switch (parameter.pretreatment_type)
                        {
                            case 0: //颜色萃取
                                {
                                    read_lut(program, camera, regedit_id, Winlist[i], mix_mode);

                                    ho_ImageInverseH.Dispose();
                                    ho_ImageInverseS.Dispose();
                                    ho_ImageInverseV.Dispose();
                                    ho_ImageResult1.Dispose();
                                    ho_ImageResult2.Dispose();

                                    HOperatorSet.LutTrans(OriginImage[5], out ho_ImageInverseH, parameter.lut_h);
                                    HOperatorSet.LutTrans(OriginImage[6], out ho_ImageInverseS, parameter.lut_s);
                                    HOperatorSet.LutTrans(OriginImage[7], out ho_ImageInverseV, parameter.lut_v);
                                    HOperatorSet.MultImage(ho_ImageInverseH, ho_ImageInverseS, out ho_ImageResult1, 0.0039, 0);
                                    HOperatorSet.MultImage(ho_ImageResult1, ho_ImageInverseV, out ho_ImageResult2, 0.0039, 0);

                                    OriginImage[8 + WinNO].Dispose();
                                    HOperatorSet.CopyObj(ho_ImageResult2, out OriginImage[8 + WinNO], 1, -1);

                                    ho_ImageInverseH.Dispose();
                                    ho_ImageInverseS.Dispose();
                                    ho_ImageInverseV.Dispose();
                                    ho_ImageResult1.Dispose();
                                    ho_ImageResult2.Dispose();

                                    break;
                                }
                            case 1: //图像增强
                                {
                                    scale_img.Dispose();
                                    HOperatorSet.ScaleImage(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2);

                                    OriginImage[8 + WinNO].Dispose();
                                    HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                                    scale_img.Dispose();

                                    break;
                                }
                            case 2: //图像对比度
                                {
                                    scale_img.Dispose();
                                    HOperatorSet.Emphasize(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2, parameter.pretreatment_parameter3);

                                    OriginImage[8 + WinNO].Dispose();
                                    HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                                    scale_img.Dispose();

                                    break;
                                }
                            case 3: //图像膨胀
                                {
                                    scale_img.Dispose();
                                    HOperatorSet.GrayErosionRect(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2);

                                    OriginImage[8 + WinNO].Dispose();
                                    HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                                    scale_img.Dispose();

                                    break;
                                }
                            case 4: //图像收缩
                                {
                                    scale_img.Dispose();
                                    HOperatorSet.GrayDilationRect(OriginImage[parameter.color_img_memery], out scale_img, parameter.pretreatment_parameter1, parameter.pretreatment_parameter2);

                                    OriginImage[8 + WinNO].Dispose();
                                    HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                                    scale_img.Dispose();

                                    break;
                                }
                            case 5: //中值滤波
                                {
                                    scale_img.Dispose();
                                    HOperatorSet.MedianImage(OriginImage[parameter.color_img_memery], out scale_img, "square", parameter.pretreatment_parameter1, "mirrored");

                                    OriginImage[8 + WinNO].Dispose();
                                    HOperatorSet.CopyObj(scale_img, out OriginImage[8 + WinNO], 1, -1);

                                    scale_img.Dispose();

                                    break;
                                }
                            default: break;
                        }

                    }
                }


                ho_ImageInverseH.Dispose();
                ho_ImageInverseS.Dispose();
                ho_ImageInverseV.Dispose();
                ho_ImageResult1.Dispose();
                ho_ImageResult2.Dispose();
                scale_img.Dispose();

            }
            catch (Exception)
            {

                tool_flag = false;
            }

            return tool_flag;
        }
    }

    public class PretreatmentMeasureParameter
    {

        public HObject ROI;
        public double roi_px { get; set; } = 0.0;
        public double roi_py { get; set; } = 0.0;
        public HTuple lut_h { get; set; } = null;
        public HTuple lut_s { get; set; } = null;
        public HTuple lut_v { get; set; } = null;

        public int color_img_memery { get; set; } = 0;   //彩色图片内存
        public int pretreatment_type { get; set; } = 0;
        public string pretreatment_name { get; set; } = "";

        //颜色萃取参数
        public int color_sen { get; set; } = 1;
        public int color_area { get; set; } = 1;

        public int color_h_lower { get; set; } = 0;
        public int color_h_upper { get; set; } = 255;
        public int color_s_lower { get; set; } = 0;
        public int color_s_upper { get; set; } = 255;
        public int color_v_lower { get; set; } = 0;
        public int color_v_upper { get; set; } = 255;

        //图像处理参数
        public double pretreatment_parameter1 { get; set; } = 1;
        public double pretreatment_parameter2 { get; set; } = 0;
        public double pretreatment_parameter3 { get; set; } = 0;
    }
}
