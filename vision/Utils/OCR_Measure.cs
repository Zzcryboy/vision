using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using System.Xml.Linq;
using vision.Service;

namespace vision
{
    class OCR_Measure
    {

        private static OCR_Measure _instance = null;
        public static OCR_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new OCR_Measure();
                }
                return _instance;
            }
        }

        //深度OCR 句柄
        public HTuple[] hv_DeepOcrHandle = new HTuple[Memery_Operate.define_camera_no];

        public bool b_init { get; set; } = false;
        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        public OCR_PARAMETER_GLOBAL[] local_ocr_global_parameter = new OCR_PARAMETER_GLOBAL[Memery_Operate.define_camera_no];
        public OCR_PARAMETER[,] local_ocr_parameter = new OCR_PARAMETER[Memery_Operate.define_camera_no, 5];

        HObject train_ocr_region, global_roi_union;
        HTuple ocr_Class, ocr_Confidence;
        FileOperate FileOP = new FileOperate();

        public void _init(int program)
        {
            b_init = true;

            try
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_ocr_global_parameter[i] = new OCR_PARAMETER_GLOBAL();

                    for (int k = 0; k < 5; k++) local_ocr_parameter[i, k] = new OCR_PARAMETER();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.ocr_global_parameter[i, j, k] = new Memery_Operate.OCR_PARAMETER_GLOBAL();

                            for (int m = 0; m < 5; m++)
                            {
                                Memery_Operate.GetInstance.ocr_parameter[i, j, k, m] = new Memery_Operate.OCR_PARAMETER();
                            }
                        }
                    }

                }

                List<string> cam_list = new List<string>();
                List<string> regedit_list = new List<string>();
                List<string> win_list = new List<string>();
                bool[] b_init_deep_ocr = new bool[Memery_Operate.define_camera_no];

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

                    b_init_deep_ocr[cam_no] = false;
                    CameraName = cam_list[i];


                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\";
                    FileOP.GetFolderName(FilePath, ref regedit_list);
                    for (int j = 0; j < regedit_list.Count; j++)  //for regedit
                    {
                        regedit_no = Convert.ToInt16(regedit_list[j].Substring(7, regedit_list[j].Length - 7)) - 1;
                        RegeditName = regedit_list[j];

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\ocr_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\ocr_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                read_global_parameter(program, cam_no, regedit_no, win_no);

                                if (local_ocr_global_parameter[cam_no].ocr_mode == 1) b_init_deep_ocr[cam_no] = true;
                            }

                            //读取OCR全局参数
                            for (int m = 0; m < 5; m++)  //5个OCR分段组合
                            {
                                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\ocr_measure\\" + win_list[k] + "\\" + m.ToString() + "\\";

                                if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                                {
                                    ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, m, false);
                                    read_parameter(program, cam_no, regedit_no, win_no, m);
                                }


                            }


                        }
                    }
                }

                //init deep ocr
                for (int i = 0; i < cam_list.Count; i++)  //for camera
                {
                    if (b_init_deep_ocr[i]) init_deep_ocr(i);  //深度OCR句柄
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\";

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

        public void load_ocr_model_files(ref ComboBox combox_handle)
        {
            try
            {
                int origin_index = combox_handle.SelectedIndex;

                List<string> ocr_files = new List<string>();

                string FilePath = Environment.CurrentDirectory + "\\ocr_custom\\";
                FileOP.SearchFile(FilePath, ref ocr_files, "*.omc");

                combox_handle.Items.Clear();
                combox_handle.Items.Add("Document_0-9_NoRej.omc");
                combox_handle.Items.Add("Document_0-9_Rej.omc");
                combox_handle.Items.Add("Document_0-9A-Z_NoRej.omc");
                combox_handle.Items.Add("Document_0-9A-Z_Rej.omc");
                combox_handle.Items.Add("Document_A-Z+_NoRej.omc");
                combox_handle.Items.Add("Document_A-Z+_Rej.omc");
                combox_handle.Items.Add("Document_NoRej.omc");
                combox_handle.Items.Add("Document_Rej.omc");
                combox_handle.Items.Add("DotPrint_0-9_NoRej.omc");
                combox_handle.Items.Add("DotPrint_0-9_Rej.omc");
                combox_handle.Items.Add("DotPrint_0-9+_NoRej.omc");
                combox_handle.Items.Add("DotPrint_0-9+_Rej.omc");
                combox_handle.Items.Add("DotPrint_0-9A-Z_NoRej.omc");
                combox_handle.Items.Add("DotPrint_0-9A-Z_Rej.omc");
                combox_handle.Items.Add("DotPrint_A-Z+_NoRej.omc");
                combox_handle.Items.Add("DotPrint_A-Z+_Rej.omc");
                combox_handle.Items.Add("DotPrint_NoRej.omc");
                combox_handle.Items.Add("DotPrint_Rej.omc");
                combox_handle.Items.Add("find_text_support.omc");
                combox_handle.Items.Add("HandWritten_0-9_NoRej.omc");
                combox_handle.Items.Add("HandWritten_0-9_Rej.omc");
                combox_handle.Items.Add("Industrial_0-9_NoRej.omc");
                combox_handle.Items.Add("Industrial_0-9_Rej.omc");
                combox_handle.Items.Add("Industrial_0-9+_NoRej.omc");
                combox_handle.Items.Add("Industrial_0-9+_Rej.omc");
                combox_handle.Items.Add("Industrial_0-9A-Z_NoRej.omc");
                combox_handle.Items.Add("Industrial_0-9A-Z_Rej.omc");
                combox_handle.Items.Add("Industrial_A-Z+_NoRej.omc");
                combox_handle.Items.Add("Industrial_A-Z+_Rej.omc");
                combox_handle.Items.Add("Industrial_NoRej.omc");
                combox_handle.Items.Add("Industrial_Rej.omc");
                combox_handle.Items.Add("OCRA_0-9_NoRej.omc");
                combox_handle.Items.Add("OCRA_0-9_Rej.omc");
                combox_handle.Items.Add("OCRA_0-9A-Z_NoRej.omc");
                combox_handle.Items.Add("OCRA_0-9A-Z_Rej.omc");
                combox_handle.Items.Add("OCRA_A-Z+_NoRej.omc");
                combox_handle.Items.Add("OCRA_A-Z+_Rej.omc");
                combox_handle.Items.Add("OCRA_NoRej.omc");
                combox_handle.Items.Add("OCRA_Rej.omc");
                combox_handle.Items.Add("OCRB_0-9_NoRej.omc");
                combox_handle.Items.Add("OCRB_0-9_Rej.omc");
                combox_handle.Items.Add("OCRB_0-9A-Z_NoRej.omc");
                combox_handle.Items.Add("OCRB_0-9A-Z_Rej.omc");
                combox_handle.Items.Add("OCRB_A-Z+_NoRej.omc");
                combox_handle.Items.Add("OCRB_A-Z+_Rej.omc");
                combox_handle.Items.Add("OCRB_NoRej.omc");
                combox_handle.Items.Add("OCRB_passport_NoRej.omc");
                combox_handle.Items.Add("OCRB_passport_Rej.omc");
                combox_handle.Items.Add("OCRB_Rej.omc");
                combox_handle.Items.Add("Pharma_0-9_NoRej.omc");
                combox_handle.Items.Add("Pharma_0-9_Rej.omc");
                combox_handle.Items.Add("Pharma_0-9+_NoRej.omc");
                combox_handle.Items.Add("Pharma_0-9+_Rej.omc");
                combox_handle.Items.Add("Pharma_0-9A-Z_NoRej.omc");
                combox_handle.Items.Add("Pharma_0-9A-Z_Rej.omc");
                combox_handle.Items.Add("Pharma_NoRej.omc");
                combox_handle.Items.Add("Pharma_Rej.omc");
                combox_handle.Items.Add("SEMI_NoRej.omc");
                combox_handle.Items.Add("SEMI_Rej.omc");
                combox_handle.Items.Add("Universal_0-9_NoRej.omc");
                combox_handle.Items.Add("Universal_0-9_Rej.omc");
                combox_handle.Items.Add("Universal_0-9+_NoRej.omc");
                combox_handle.Items.Add("Universal_0-9+_Rej.omc");
                combox_handle.Items.Add("Universal_0-9A-Z_NoRej.omc");
                combox_handle.Items.Add("Universal_0-9A-Z_Rej.omc");
                combox_handle.Items.Add("Universal_0-9A-Z+_NoRej.omc");
                combox_handle.Items.Add("Universal_0-9A-Z+_Rejj.omc");
                combox_handle.Items.Add("Universal_A-Z+_NoRej.omc");
                combox_handle.Items.Add("Universal_A-Z+_Rej.omc");
                combox_handle.Items.Add("Universal_NoRej.omc");
                combox_handle.Items.Add("Universal_Rej.omc");

                if (ocr_files.Count > 0)
                {
                    for (int i = 0; i < ocr_files.Count; i++) combox_handle.Items.Add(ocr_files[i]);

                }

                if (origin_index == -1 || origin_index >= combox_handle.Items.Count) combox_handle.SelectedIndex = 0;
                else combox_handle.SelectedIndex = origin_index;
            }
            catch (Exception)
            {

            }
        }

        public string read_trains_ocr(string in_FileName)
        {
            try
            {
                HObject Characters;
                HTuple Characters_Names;

                HOperatorSet.GenEmptyObj(out Characters);

                string FilePath = Environment.CurrentDirectory + "\\ocr_custom\\";
                string FileName = in_FileName + ".trf";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    //首先打开文件
                    HOperatorSet.ReadOcrTrainf(out Characters, FilePath + FileName, out Characters_Names);

                    if (Characters_Names.Length == 0) return "";

                    string s_add = "";
                    for (int i = 0; i < Characters_Names.Length; i++)
                    {
                        if (i != Characters_Names.Length - 1) s_add += Characters_Names.TupleSelect(i).ToSArr()[0] + ",";
                        else s_add += Characters_Names.TupleSelect(i).ToSArr()[0];
                    }

                    return s_add;
                }

                return "";
            }
            catch (Exception ex)
            {

                return "";
            }
        }

        //图像处理，预览图像窗口
        public void preview_scale_img(HObject origin, HTuple WindowHandle, OCR_PARAMETER parameter)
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

                    scale_img.Dispose();
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        public void SaveROI(HObject ROI, int camera, int regedit_id, int WinNO, int ocr_part)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\" + ocr_part.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);

                if (GlobalVariables.High_SpeedMode)
                {
                    HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].ROI, 1, -1);

                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        public void ReadROI(ref HObject ROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, int ocr_part, bool OpenDisplay)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\" + ocr_part.ToString() + "\\";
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
                            if (Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].ROI);
                            Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].ROI.Dispose();
                            HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].ROI, out ROI, 1, -1);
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

        public void write_roi_xlm(int camera, int regedit_id, string WinName, int ocr_part)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinName + "\\" + ocr_part.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI_data.xlm";
                ROI_Control.GetInstance.save_roi(FilePath + FileName);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void read_roi_xlm(int camera, int regedit_id, string WinName, int ocr_part)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinName + "\\" + ocr_part.ToString() + "\\";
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
        public void save_parameter(int camera, int regedit_id, int WinNO, int ocr_part)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\" + ocr_part.ToString() + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].Add);
                XElement invert_apply = new XElement("invert_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].invert_apply);
                XElement rorato_apply = new XElement("rorato_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].rorato_apply);
                XElement rorato_phi = new XElement("rorato_phi", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].rorato_phi);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].coordinate);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].color_img_memery);
                XElement threshold_lower = new XElement("threshold_lower", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].threshold_lower);
                XElement threshold_upper = new XElement("threshold_upper", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].threshold_upper);
                XElement char_model = new XElement("char_model", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].char_model);
                XElement char_model_name = new XElement("char_model_name", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].char_model_name);
                XElement char_width = new XElement("char_width", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].char_width);
                XElement char_height = new XElement("char_height", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].char_height);
                XElement close_area_apply = new XElement("close_area_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].close_area_apply);
                XElement close_area_width = new XElement("close_area_width", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].close_area_width);
                XElement close_area_height = new XElement("close_area_height", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].close_area_height);
                XElement open_area_apply = new XElement("open_area_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].open_area_apply);
                XElement open_area_width = new XElement("open_area_width", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].open_area_width);
                XElement open_area_height = new XElement("open_area_height", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].open_area_height);
                XElement select_area_apply = new XElement("select_area_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].select_area_apply);
                XElement select_area_min = new XElement("select_area_min", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].select_area_min);
                XElement select_area_max = new XElement("select_area_max", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].select_area_max);
                XElement dilation_apply = new XElement("dilation_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].dilation_apply);
                XElement dilation_width = new XElement("dilation_width", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].dilation_width);
                XElement fill_up_apply = new XElement("fill_up_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].fill_up_apply);
                XElement single_apply = new XElement("single_apply", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].single_apply);
                XElement read_ocr_code = new XElement("read_ocr_code", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].read_ocr_code);
                XElement set_ocr_score = new XElement("set_ocr_score", Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNO, ocr_part].set_ocr_score);

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(Add);
                root_xel.Add(invert_apply);
                root_xel.Add(rorato_phi);
                root_xel.Add(coordinate);
                root_xel.Add(color_img_memery);
                root_xel.Add(threshold_lower);
                root_xel.Add(threshold_upper);
                root_xel.Add(char_model);
                root_xel.Add(char_model_name);
                root_xel.Add(char_width);
                root_xel.Add(char_height);
                root_xel.Add(close_area_apply);
                root_xel.Add(close_area_width);
                root_xel.Add(close_area_height);
                root_xel.Add(open_area_apply);
                root_xel.Add(open_area_width);
                root_xel.Add(open_area_height);
                root_xel.Add(select_area_apply);
                root_xel.Add(select_area_min);
                root_xel.Add(select_area_max);
                root_xel.Add(dilation_apply);
                root_xel.Add(dilation_width);
                root_xel.Add(fill_up_apply);
                root_xel.Add(single_apply);
                root_xel.Add(read_ocr_code);
                root_xel.Add(set_ocr_score);

                XDoc.Add(root_xel);

                string FileName = "parameter.xml";
                XDoc.Save(FilePath + FileName);


            }
            catch (System.Exception ex)
            {

            }
        }

        public void save_global_parameter(int camera, int regedit_id, int WinNO)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement ocr_mode = new XElement("ocr_mode", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].ocr_mode);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].win_describe);
                XElement remove1 = new XElement("remove1", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].remove1);
                XElement remove2 = new XElement("remove2", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].remove2);
                XElement define_char1 = new XElement("define_char1", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char1);
                XElement define_char2 = new XElement("define_char2", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char2);
                XElement define_char3 = new XElement("define_char3", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char3);
                XElement define_char4 = new XElement("define_char4", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char4);
                XElement define_char5 = new XElement("define_char5", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char5);
                XElement set_code = new XElement("set_code", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].set_code);
                XElement read_code = new XElement("read_code", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].read_code);
                XElement train_name = new XElement("train_name", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].train_name);

                XElement root_out = new XElement("out_put");
                XElement out_center_px = new XElement("out_center_px", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_px);
                XElement out_center_py = new XElement("out_center_py", Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_py);

                root_out.Add(out_center_px);
                root_out.Add(out_center_py);

                root_xel.Add(ocr_mode);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(remove1);
                root_xel.Add(remove2);
                root_xel.Add(define_char1);
                root_xel.Add(define_char2);
                root_xel.Add(define_char3);
                root_xel.Add(define_char4);
                root_xel.Add(define_char5);
                root_xel.Add(set_code);
                root_xel.Add(read_code);
                root_xel.Add(train_name);

                root_xel.Add(root_out);

                XDoc.Add(root_xel);

                string FileName = "parameter_global.xml";
                XDoc.Save(FilePath + FileName);



            }
            catch (System.Exception ex)
            {

            }
        }

        public void read_global_parameter(int program, int camera, int regedit_id, int WinNO)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {

                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "parameter_global.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("ocr_mode") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].ocr_mode = Convert.ToInt16(root_xele.Element("ocr_mode").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("remove1") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].remove1 = Convert.ToInt16(root_xele.Element("remove1").Value);
                        if (root_xele.Element("remove2") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].remove2 = Convert.ToInt16(root_xele.Element("remove2").Value);
                        if (root_xele.Element("define_char1") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char1 = Convert.ToString(root_xele.Element("define_char1").Value);
                        if (root_xele.Element("define_char2") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char2 = Convert.ToString(root_xele.Element("define_char2").Value);
                        if (root_xele.Element("define_char3") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char3 = Convert.ToString(root_xele.Element("define_char3").Value);
                        if (root_xele.Element("define_char4") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char4 = Convert.ToString(root_xele.Element("define_char4").Value);
                        if (root_xele.Element("define_char5") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char5 = Convert.ToString(root_xele.Element("define_char5").Value);
                        if (root_xele.Element("set_code") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].set_code = Convert.ToString(root_xele.Element("set_code").Value);
                        if (root_xele.Element("read_code") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].read_code = Convert.ToString(root_xele.Element("read_code").Value);
                        if (root_xele.Element("train_name") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].train_name = Convert.ToString(root_xele.Element("train_name").Value);

                        if (root_xele.Element("out_put").Element("out_center_px") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_px = Convert.ToDouble(root_xele.Element("out_put").Element("out_center_px").Value);
                        if (root_xele.Element("out_put").Element("out_center_py") != null) Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_py = Convert.ToDouble(root_xele.Element("out_put").Element("out_center_py").Value);

                    }
                }

                local_ocr_global_parameter[camera].ocr_mode = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].ocr_mode;
                local_ocr_global_parameter[camera].io_select = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].io_select;
                local_ocr_global_parameter[camera].win_describe = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].win_describe;
                local_ocr_global_parameter[camera].remove1 = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].remove1;
                local_ocr_global_parameter[camera].remove2 = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].remove2;
                local_ocr_global_parameter[camera].define_char1 = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char1;
                local_ocr_global_parameter[camera].define_char2 = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char2;
                local_ocr_global_parameter[camera].define_char3 = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char3;
                local_ocr_global_parameter[camera].define_char4 = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char4;
                local_ocr_global_parameter[camera].define_char5 = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].define_char5;
                local_ocr_global_parameter[camera].read_code = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].read_code;
                local_ocr_global_parameter[camera].set_code = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].set_code;
                local_ocr_global_parameter[camera].out_center_px = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_px;
                local_ocr_global_parameter[camera].out_center_py = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].out_center_py;
                local_ocr_global_parameter[camera].train_name = Memery_Operate.GetInstance.ocr_global_parameter[camera, regedit_id, WinNO].train_name;
            }
            catch (System.Exception ex)
            {

            }
        }


        public void read_parameter(int program, int camera, int regedit_id, int WinNo, int ocr_no)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {

                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNo.ToString() + "\\" + ocr_no.ToString() + "\\";
                    string FileName = "parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("invert_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].invert_apply = Convert.ToInt16(root_xele.Element("invert_apply").Value);
                        if (root_xele.Element("rorato_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].rorato_apply = Convert.ToInt16(root_xele.Element("rorato_apply").Value);
                        if (root_xele.Element("rorato_phi") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].rorato_phi = Convert.ToDouble(root_xele.Element("rorato_phi").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("threshold_lower") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].threshold_lower = Convert.ToDouble(root_xele.Element("threshold_lower").Value);
                        if (root_xele.Element("threshold_upper") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].threshold_upper = Convert.ToDouble(root_xele.Element("threshold_upper").Value);
                        if (root_xele.Element("char_model") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_model = Convert.ToInt16(root_xele.Element("char_model").Value);
                        if (root_xele.Element("char_model_name") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_model_name = Convert.ToString(root_xele.Element("char_model_name").Value);
                        if (root_xele.Element("char_width") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_width = Convert.ToDouble(root_xele.Element("char_width").Value);
                        if (root_xele.Element("char_height") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_height = Convert.ToDouble(root_xele.Element("char_height").Value);
                        if (root_xele.Element("close_area_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].close_area_apply = Convert.ToInt16(root_xele.Element("close_area_apply").Value);
                        if (root_xele.Element("close_area_width") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].close_area_width = Convert.ToDouble(root_xele.Element("close_area_width").Value);
                        if (root_xele.Element("close_area_height") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].close_area_height = Convert.ToDouble(root_xele.Element("close_area_height").Value);
                        if (root_xele.Element("open_area_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].open_area_apply = Convert.ToInt16(root_xele.Element("open_area_apply").Value);
                        if (root_xele.Element("open_area_width") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].open_area_width = Convert.ToDouble(root_xele.Element("open_area_width").Value);
                        if (root_xele.Element("open_area_height") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].open_area_height = Convert.ToDouble(root_xele.Element("open_area_height").Value);
                        if (root_xele.Element("select_area_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].select_area_apply = Convert.ToInt16(root_xele.Element("select_area_apply").Value);
                        if (root_xele.Element("select_area_min") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].select_area_min = Convert.ToDouble(root_xele.Element("select_area_min").Value);
                        if (root_xele.Element("select_area_max") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].select_area_max = Convert.ToDouble(root_xele.Element("select_area_max").Value);
                        if (root_xele.Element("dilation_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].dilation_apply = Convert.ToInt16(root_xele.Element("dilation_apply").Value);
                        if (root_xele.Element("dilation_width") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].dilation_width = Convert.ToDouble(root_xele.Element("dilation_width").Value);
                        if (root_xele.Element("fill_up_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].fill_up_apply = Convert.ToInt16(root_xele.Element("fill_up_apply").Value);
                        if (root_xele.Element("single_apply") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].single_apply = Convert.ToInt16(root_xele.Element("single_apply").Value);
                        if (root_xele.Element("read_ocr_code") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].read_ocr_code = Convert.ToString(root_xele.Element("read_ocr_code").Value);
                        if (root_xele.Element("set_ocr_score") != null) Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].set_ocr_score = Convert.ToDouble(root_xele.Element("set_ocr_score").Value);
                    }
                }


                local_ocr_parameter[camera, ocr_no].CheckImageProcess = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].CheckImageProcess;
                local_ocr_parameter[camera, ocr_no].Mult = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].Mult;
                local_ocr_parameter[camera, ocr_no].Add = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].Add;
                local_ocr_parameter[camera, ocr_no].invert_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].invert_apply;
                local_ocr_parameter[camera, ocr_no].rorato_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].rorato_apply;
                local_ocr_parameter[camera, ocr_no].rorato_phi = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].rorato_phi;
                local_ocr_parameter[camera, ocr_no].coordinate = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].coordinate;
                local_ocr_parameter[camera, ocr_no].color_img_memery = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].color_img_memery;
                local_ocr_parameter[camera, ocr_no].threshold_lower = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].threshold_lower;
                local_ocr_parameter[camera, ocr_no].threshold_upper = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].threshold_upper;
                local_ocr_parameter[camera, ocr_no].char_model = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_model;
                local_ocr_parameter[camera, ocr_no].char_model_name = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_model_name;
                local_ocr_parameter[camera, ocr_no].char_width = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_width;
                local_ocr_parameter[camera, ocr_no].char_height = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].char_height;
                local_ocr_parameter[camera, ocr_no].close_area_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].close_area_apply;
                local_ocr_parameter[camera, ocr_no].close_area_width = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].close_area_width;
                local_ocr_parameter[camera, ocr_no].close_area_height = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].close_area_height;
                local_ocr_parameter[camera, ocr_no].open_area_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].open_area_apply;
                local_ocr_parameter[camera, ocr_no].open_area_width = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].open_area_width;
                local_ocr_parameter[camera, ocr_no].open_area_height = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].open_area_height;
                local_ocr_parameter[camera, ocr_no].select_area_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].select_area_apply;
                local_ocr_parameter[camera, ocr_no].select_area_min = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].select_area_min;
                local_ocr_parameter[camera, ocr_no].select_area_max = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].select_area_max;
                local_ocr_parameter[camera, ocr_no].dilation_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].dilation_apply;
                local_ocr_parameter[camera, ocr_no].dilation_width = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].dilation_width;
                local_ocr_parameter[camera, ocr_no].fill_up_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].fill_up_apply;
                local_ocr_parameter[camera, ocr_no].single_apply = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].single_apply;
                local_ocr_parameter[camera, ocr_no].read_ocr_code = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].read_ocr_code;
                local_ocr_parameter[camera, ocr_no].set_ocr_score = Memery_Operate.GetInstance.ocr_parameter[camera, regedit_id, WinNo, ocr_no].set_ocr_score;
            }
            catch (System.Exception ex)
            {

            }
        }

        public bool create_ocr_files(HObject image, string ocr_character, string in_FileName)
        {
            try
            {
                bool flag = true;

                HObject Characters;
                HTuple Characters_Names, OCRHandle, Error, ErrorLog;
                string[] s_array = new string[2];
                int s_count = 0;

                OCRHandle = Error = ErrorLog = null;
                HOperatorSet.GenEmptyObj(out Characters);

                string FilePath = Environment.CurrentDirectory + "\\ocr_custom\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                s_array = ocr_character.Split(',');
                s_count = s_array.Length;

                int h_count = train_ocr_region.CountObj();

                if (train_ocr_region == null) return false;

                if (h_count != s_count)
                {
                    MessageBox.Show("需要训练的字符集和实际区域不符!");
                    return false;
                }

                string FileName = in_FileName + ".trf";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    //首先打开文件
                    HOperatorSet.ReadOcrTrainf(out Characters, FilePath + FileName, out Characters_Names);

                    //判断当前训练的字符是否已经被训练过了
                    for (int i = 0; i < s_count; i++)
                    {
                        if (Characters_Names.TupleFind(s_array[i]) != -1)
                        {
                            MessageBox.Show("需要训练的字符集已存在!");
                            return false;
                        }
                        else HOperatorSet.TupleConcat(Characters_Names, s_array[i], out Characters_Names);
                    }
                    HOperatorSet.CreateOcrClassMlp(8, 10, "constant", "default", Characters_Names, 80, "none", 10, 42, out OCRHandle);
                    for (int i = 0; i < h_count; i++) HOperatorSet.AppendOcrTrainf(train_ocr_region.SelectObj(i + 1), image, s_array[i], FilePath + FileName);
                }
                else
                {
                    HOperatorSet.CreateOcrClassMlp(8, 10, "constant", "default", ocr_character, 80, "none", 10, 42, out OCRHandle);
                    HOperatorSet.WriteOcrTrainf(train_ocr_region, image, ocr_character, FilePath + FileName);
                }

                if (flag)
                {
                    HOperatorSet.TrainfOcrClassMlp(OCRHandle, FilePath + FileName, 200, 1, 0.01, out Error, out ErrorLog);
                    HOperatorSet.WriteOcrClassMlp(OCRHandle, FilePath + in_FileName + ".omc");
                }

                HOperatorSet.ClearOcrClassMlp(OCRHandle);


                if (flag) return true;
                else return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;

            }
        }

        public bool delete_trains_ocr(string in_FileName)
        {
            bool flag = true;
            try
            {
                bool exist1 = false;
                bool exist2 = false;

                string FilePath = Environment.CurrentDirectory + "\\ocr_custom\\";
                string FileName = in_FileName + ".trf";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    FileOP.DeleteFile(FilePath, FileName);
                    exist1 = true;
                }

                FileName = in_FileName + ".omc";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    FileOP.DeleteFile(FilePath, FileName);
                    exist2 = true;
                }

                if (!exist1 && !exist2)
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

        public void load_ocr_data(ref DataGridView DataGridView_handle)
        {
            try
            {
                DataGridView_handle.Rows.Clear();

                if (ocr_Class.Length == 0) return;

                for (int i = 0; i < ocr_Class.Length; i++)
                {
                    DataGridView_handle.Rows.Add(ocr_Class.TupleSelect(i).ToSArr()[0], ocr_Confidence.TupleSelect(i).ToDArr()[0].ToString("0.000"));
                }


            }
            catch (Exception)
            {

            }
        }

        public bool OCRDeetctMeasure(HObject OriginImage, HTuple WindowHandle, HTuple dump_w_handle, ref OCR_PARAMETER parameter, bool run_mode, bool set_mode, int camera, int regedit_id, int WinNO, int ocr_part)
        {
            bool OCRflag = true;
            try
            {
                HObject ROI, affine_roi, AffineImage, ReduceImage, OCRRegion, affine_OCRRegion, OCRRegion_rect, large_region, affine_OCRRegion_rect, rect, bin_img;
                HTuple width, height, TextModel, OCRHandle, Number, Confidence, Class, phi, match_hom2d, match_hom2d_nagation;
                HTuple area, row, column, hom2d, hom2d_reverse, rect_row1, rect_column1, rect_row2, rect_column2;
                string OCRModel;

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out rect);
                HOperatorSet.GenEmptyObj(out AffineImage);
                HOperatorSet.GenEmptyObj(out affine_OCRRegion);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out OCRRegion_rect);
                HOperatorSet.GenEmptyObj(out affine_OCRRegion_rect);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out OCRRegion);
                HOperatorSet.GenEmptyObj(out large_region);
                HOperatorSet.GenEmptyObj(out bin_img);
                HOperatorSet.GenEmptyObj(out train_ocr_region);

                OCRModel = "";

                hom2d_reverse = hom2d = match_hom2d = match_hom2d_nagation = 0;

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_w_handle != null);

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetLineWidth(WindowHandle, 1);
                if (b_save_identification)
                {
                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                    HOperatorSet.SetColor(dump_w_handle, "green");
                }

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\";
                if (FileOP.FolderExist(FilePath))
                {

                    //读取ROI
                    ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, ocr_part, false);

                    //跟踪
                    if (run_mode && parameter.coordinate != 0)
                    {
                        match_hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);
                        match_hom2d_nagation = TemplateMatch.GetInstance.get_match_hom2d_nagation(camera, parameter.coordinate - 1);

                        if (match_hom2d_nagation != null) HOperatorSet.AffineTransImage(OriginImage, out AffineImage, match_hom2d_nagation, "weighted", "false");
                        else HOperatorSet.CopyObj(OriginImage, out AffineImage, 1, -1);
                    }
                    else HOperatorSet.CopyObj(OriginImage, out AffineImage, 1, -1);

                    ReduceImage.Dispose();
                    HOperatorSet.ReduceDomain(AffineImage, ROI, out ReduceImage);

                    AffineImage.Dispose();

                    if (parameter.CheckImageProcess == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ScaleImage(ReduceImage, out ExpTmpOutVar_0, parameter.Mult, parameter.Add);
                        ReduceImage.Dispose();
                        ReduceImage = ExpTmpOutVar_0;
                    }

                    if (parameter.invert_apply == 1)
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.InvertImage(ReduceImage, out ExpTmpOutVar_0);
                        ReduceImage.Dispose();
                        ReduceImage = ExpTmpOutVar_0;
                    }

                    if (!run_mode) HOperatorSet.DispObj(ReduceImage, WindowHandle);

                    HOperatorSet.GetImageSize(ReduceImage, out width, out height);

                    //是自定义字库了
                    if (parameter.char_model > 70) OCRModel = Environment.CurrentDirectory + "\\ocr_custom\\" + parameter.char_model_name;
                    else OCRModel = parameter.char_model_name;

                    HOperatorSet.CreateTextModelReader("manual", new HTuple(), out TextModel);
                    HOperatorSet.SetTextModelParam(TextModel, "manual_char_width", parameter.char_width);
                    HOperatorSet.SetTextModelParam(TextModel, "manual_char_height", parameter.char_height);

                    HOperatorSet.ReadOcrClassMlp(OCRModel, out OCRHandle);

                    OCRRegion.Dispose();
                    HOperatorSet.Threshold(ReduceImage, out OCRRegion, parameter.threshold_lower, parameter.threshold_upper);
                    //HOperatorSet.VarThreshold(ReduceImage, out OCRRegion, 100, 100, 0.2, parameter.threshold_lower, "light");

                    //判断文字方向
                    if (parameter.rorato_apply == 1)
                    {
                        HOperatorSet.AreaCenter(OCRRegion, out area, out row, out column);
                        HOperatorSet.VectorAngleToRigid(row, column, 0, row, column, AngleToRad(parameter.rorato_phi), out hom2d);
                        HOperatorSet.VectorAngleToRigid(row, column, AngleToRad(parameter.rorato_phi), row, column, 0, out hom2d_reverse);

                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.AffineTransRegion(OCRRegion, out ExpTmpOutVar_0, hom2d, "nearest_neighbor");
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;
                        }

                        HTuple hv_img_width, hv_img_height = null;
                        HOperatorSet.GetImageSize(ReduceImage, out hv_img_width, out hv_img_height);

                        bin_img.Dispose();
                        HOperatorSet.RegionToBin(OCRRegion, out bin_img, 0, 255, hv_img_width, hv_img_height);

                        //重新生成ReduceImage
                        rect.Dispose();
                        HOperatorSet.SmallestRectangle1(OCRRegion, out rect_row1, out rect_column1, out rect_row2, out rect_column2);
                        HOperatorSet.GenRectangle1(out rect, rect_row1, rect_column1, rect_row2, rect_column2);

                        ReduceImage.Dispose();
                        HOperatorSet.ReduceDomain(bin_img, rect, out ReduceImage);

                        rect.Dispose();
                    }

                    if (parameter.single_apply == 1)
                    {
                        if (parameter.close_area_apply == 1)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ClosingRectangle1(OCRRegion, out ExpTmpOutVar_0, parameter.close_area_width, parameter.close_area_height);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;

                        }

                        if (parameter.open_area_apply == 1)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.OpeningRectangle1(OCRRegion, out ExpTmpOutVar_0, parameter.open_area_width, parameter.open_area_height);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;

                        }

                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.Connection(OCRRegion, out ExpTmpOutVar_0);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;
                        }

                        if (parameter.select_area_apply == 1 && parameter.select_area_min != 0)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.SelectShape(OCRRegion, out ExpTmpOutVar_0, "area", "and", parameter.select_area_min, 99999999);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;

                        }
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.Union1(OCRRegion, out ExpTmpOutVar_0);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;
                        }
                        if (parameter.fill_up_apply == 1)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.FillUp(OCRRegion, out ExpTmpOutVar_0);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;
                        }

                        OCRRegion_rect.Dispose();
                        HOperatorSet.ShapeTrans(OCRRegion, out OCRRegion_rect, "rectangle1");

                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.SortRegion(OCRRegion_rect, out ExpTmpOutVar_0, "first_point", "true", "column");
                            OCRRegion_rect.Dispose();
                            OCRRegion_rect = ExpTmpOutVar_0;
                        }

                    }
                    else
                    {
                        large_region.Dispose();
                        if (parameter.dilation_apply == 1) HOperatorSet.DilationCircle(OCRRegion, out large_region, parameter.dilation_width);
                        else HOperatorSet.CopyObj(OCRRegion, out large_region, 1, -1);

                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.Connection(large_region, out ExpTmpOutVar_0);
                            large_region.Dispose();
                            large_region = ExpTmpOutVar_0;
                        }

                        HOperatorSet.Intersection(large_region, OCRRegion, out OCRRegion);
                        large_region.Dispose();
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.SortRegion(OCRRegion, out ExpTmpOutVar_0, "first_point", "true", "column");
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;

                        }

                        if (parameter.select_area_apply == 1 && parameter.select_area_min != 0)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.SelectShape(OCRRegion, out ExpTmpOutVar_0, "area", "and", parameter.select_area_min, 99999999);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;

                        }

                        if (parameter.close_area_apply == 1)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ClosingRectangle1(OCRRegion, out ExpTmpOutVar_0, parameter.close_area_width, parameter.close_area_height);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;

                        }

                        if (parameter.open_area_apply == 1)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.OpeningRectangle1(OCRRegion, out ExpTmpOutVar_0, parameter.open_area_width, parameter.open_area_height);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;

                        }
                        /*{
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.Union1(OCRRegion, out ExpTmpOutVar_0);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;
                        }*/
                        if (parameter.fill_up_apply == 1)
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.FillUp(OCRRegion, out ExpTmpOutVar_0);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;
                        }

                        /*{
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.Connection(OCRRegion, out ExpTmpOutVar_0);
                            OCRRegion.Dispose();
                            OCRRegion = ExpTmpOutVar_0;
                        }*/

                        OCRRegion_rect.Dispose();
                        HOperatorSet.ShapeTrans(OCRRegion, out OCRRegion_rect, "rectangle1");

                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.SortRegion(OCRRegion_rect, out ExpTmpOutVar_0, "first_point", "true", "column");
                            OCRRegion_rect.Dispose();
                            OCRRegion_rect = ExpTmpOutVar_0;
                        }
                    }

                    //将差异的部分转换回来
                    affine_roi.Dispose();
                    affine_OCRRegion_rect.Dispose();
                    affine_OCRRegion.Dispose();

                    HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                    HOperatorSet.CopyObj(OCRRegion_rect, out affine_OCRRegion_rect, 1, -1);
                    HOperatorSet.CopyObj(OCRRegion, out affine_OCRRegion, 1, -1);

                    if (set_mode)
                    {
                        train_ocr_region.Dispose();
                        HOperatorSet.CopyObj(OCRRegion, out train_ocr_region, 1, -1);
                    }

                    if (run_mode && parameter.coordinate > 0)
                    {
                        if (match_hom2d != null)
                        {
                            HOperatorSet.AffineTransRegion(ROI, out affine_roi, match_hom2d, "false");
                            HOperatorSet.AffineTransRegion(OCRRegion_rect, out affine_OCRRegion_rect, match_hom2d, "false");
                            HOperatorSet.AffineTransRegion(OCRRegion, out affine_OCRRegion, match_hom2d, "false");
                        }

                    }

                    if (parameter.rorato_apply == 1)
                    {
                        //将旋转的ROI转换回来
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.AffineTransRegion(affine_OCRRegion_rect, out ExpTmpOutVar_0, hom2d_reverse, "nearest_neighbor");
                        affine_OCRRegion_rect.Dispose();
                        affine_OCRRegion_rect = ExpTmpOutVar_0;

                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetColor(WindowHandle, "blue");
                    HOperatorSet.DispObj(affine_OCRRegion_rect, WindowHandle);
                    HOperatorSet.SetColor(WindowHandle, "green");

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.SetColor(dump_w_handle, "blue");
                        HOperatorSet.DispObj(affine_OCRRegion_rect, dump_w_handle);
                        HOperatorSet.SetColor(dump_w_handle, "green");

                    }

                    HOperatorSet.CountObj(OCRRegion_rect, out Number);
                    if (Number.Length == 0) Number = 0;

                    parameter.read_ocr_code = "";

                    if (Number.Length > 0)
                    {
                        HOperatorSet.DoOcrMultiClassMlp(OCRRegion_rect, ReduceImage, OCRHandle, out Class, out Confidence);
                        HOperatorSet.AreaCenter(OCRRegion_rect, out area, out row, out column);

                        ocr_Class = Class; ocr_Confidence = Confidence;

                        if (Confidence.Length > 0)
                        {
                            for (int j = 0; j < Confidence.Length; j++)
                            {
                                if (Confidence.TupleSelect(j).ToDArr()[0] > parameter.set_ocr_score)
                                {
                                    parameter.read_ocr_code += Class.TupleSelect(j).ToSArr()[0];

                                    //显示字符位置
                                    //HOperatorSet.SetColor(WindowHandle, "green");
                                    //HOperatorSet.SetTposition(WindowHandle, row.TupleSelect(j)+80, column.TupleSelect(j));
                                    //HOperatorSet.WriteString(WindowHandle, Class.TupleSelect(j).ToSArr()[0]);

                                }
                            }
                        }
                    }
                    else
                    {
                        //没有读取到OCR NG处理
                        OCRflag = false;
                    }

                    if (parameter.rorato_apply == 1)
                    {
                        //将旋转的ROI转换回来
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.AffineTransRegion(affine_OCRRegion, out ExpTmpOutVar_0, hom2d_reverse, "nearest_neighbor");
                        affine_OCRRegion.Dispose();
                        affine_OCRRegion = ExpTmpOutVar_0;

                    }

                    //释放内存
                    HOperatorSet.ClearOcrClassMlp(OCRHandle);

                    HOperatorSet.SetDraw(WindowHandle, "fill");
                    HOperatorSet.DispObj(affine_OCRRegion, WindowHandle);
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "fill");
                        HOperatorSet.DispObj(affine_OCRRegion, dump_w_handle);
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.DispObj(affine_roi, dump_w_handle);
                    }

                    if (!set_mode) HOperatorSet.Union2(global_roi_union, affine_roi, out global_roi_union);

                    HOperatorSet.AreaCenter(affine_roi, out area, out row, out column);
                    if (row.Length == 0) row = column = 0;
                    parameter.ocr_points_x = column.TupleSelect(0).ToDArr()[0];
                    parameter.ocr_points_y = row.TupleSelect(0).ToDArr()[0];

                    //释放内存
                    //affine_roi.Dispose();
                    affine_OCRRegion_rect.Dispose();
                    affine_OCRRegion.Dispose();
                    ReduceImage.Dispose();
                    OCRRegion.Dispose();
                }

            }  //try
            catch (HOperatorException exception)
            {
                OCRflag = false;
            }
            if (OCRflag) return true;
            else return false;
        }


        public double AngleToRad(double Angle)
        {
            return Angle * Math.PI / 180;
        }
        public double RadToAngle(double Rad)
        {
            return Rad * 180 / Math.PI;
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

        public bool run_ocr_win(HObject[] run_image, HTuple WindowHandle, ref OCR_PARAMETER_GLOBAL global_parameter, int program, int camera, int regedit_id, int WinNO)
        {
            bool flag = true;

            try
            {
                string FilePath, CamName, RegeName, s_ocr_header, s_ocr;

                OCR_PARAMETER parameter = new OCR_PARAMETER();
                List<string> Ocr_part_list = new List<string>();
                int ocr_part = 0;

                HOperatorSet.GenEmptyObj(out global_roi_union);
                s_ocr = s_ocr_header = "";

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\";
                FileOP.GetFolderName(FilePath, ref Ocr_part_list);

                s_ocr_header = global_parameter.win_describe;

                for (int j = 0; j < Ocr_part_list.Count; j++)
                {
                    ocr_part = Convert.ToInt16(Ocr_part_list[j]);

                    read_parameter(0, camera, regedit_id, WinNO, ocr_part);

                    parameter = local_ocr_parameter[camera, ocr_part];
                    parameter.read_ocr_code = "";

                    if (global_parameter.ocr_mode == 0)
                    {
                        OCRDeetctMeasure(run_image[parameter.color_img_memery], WindowHandle, null, ref parameter, false, false, camera, regedit_id, WinNO, ocr_part);
                    }
                    else
                    {
                        deep_ocr_measure(run_image[parameter.color_img_memery], WindowHandle, null, ref parameter, false, false, camera, regedit_id, WinNO, ocr_part);
                    }

                    //开始组合字段信息和读取到的字符
                    s_ocr += parameter.read_ocr_code;
                }

                if (global_parameter.remove1 > 0 && s_ocr.Length > global_parameter.remove1) s_ocr = s_ocr.Remove(0, global_parameter.remove1);
                if (global_parameter.remove2 > 0 && s_ocr.Length > global_parameter.remove2) s_ocr = s_ocr.Remove(s_ocr.Length - global_parameter.remove2, global_parameter.remove2);

                //在指定位置插入字符
                if (global_parameter.define_char1 != "")
                    if (s_ocr.Length >= global_parameter.insert1) s_ocr = s_ocr.Insert(global_parameter.insert1, global_parameter.define_char1);
                if (global_parameter.define_char2 != "")
                    if (s_ocr.Length >= global_parameter.insert2) s_ocr = s_ocr.Insert(global_parameter.insert2, global_parameter.define_char2);
                if (global_parameter.define_char3 != "")
                    if (s_ocr.Length >= global_parameter.insert3) s_ocr = s_ocr.Insert(global_parameter.insert3, global_parameter.define_char3);
                if (global_parameter.define_char4 != "")
                    if (s_ocr.Length >= global_parameter.insert4) s_ocr = s_ocr.Insert(global_parameter.insert4, global_parameter.define_char4);
                if (global_parameter.define_char5 != "")
                    if (s_ocr.Length >= global_parameter.insert5) s_ocr = s_ocr.Insert(global_parameter.insert5, global_parameter.define_char5);

                global_parameter.read_code = s_ocr;

                //公差判断  判断关键字
                if (global_parameter.read_code != global_parameter.set_code)
                {
                    flag = false;
                    HOperatorSet.SetColor(WindowHandle, "red");

                    //显示红色的ROI
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(global_roi_union, WindowHandle);
                }

            }
            catch (System.Exception ex)
            {
                flag = false;
            }

            return flag;

        }

        public bool run_ocr_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_w_handle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            bool flag = true;

            try
            {
                OCR_PARAMETER parameter;
                OCR_PARAMETER_GLOBAL parameter_global;
                string FilePath, CamName, RegeName, s_ocr_header, s_ocr, list_state;
                List<string> Winlist = new List<string>();
                List<string> Ocr_part_list = new List<string>();

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_w_handle != null);

                bool ocr_results = true;
                bool win_flag = true;
                int WinNO = 0;
                int ocr_partNO = 0;

                tool_results[camera] = true;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\";
                FileOP.GetFolderName(FilePath, ref Winlist);

                if (Winlist.Count > 0)
                {
                    parameter = new OCR_PARAMETER();
                    parameter_global = new OCR_PARAMETER_GLOBAL();
                }

                for (int i = 0; i < Winlist.Count; i++)
                {
                    s_ocr = s_ocr_header = "";
                    list_state = "OK";
                    win_flag = true;
                    HOperatorSet.GenEmptyObj(out global_roi_union);

                    WinNO = Convert.ToInt16(Winlist[i]);
                    read_global_parameter(0, camera, regedit_id, WinNO);

                    parameter_global = local_ocr_global_parameter[camera];

                    s_ocr_header = parameter_global.win_describe;

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + Winlist[i] + "\\";
                    FileOP.GetFolderName(FilePath, ref Ocr_part_list);

                    for (int j = 0; j < Ocr_part_list.Count; j++)
                    {
                        ocr_partNO = Convert.ToInt16(Ocr_part_list[j]);
                        read_parameter(0, camera, regedit_id, WinNO, ocr_partNO);

                        parameter = local_ocr_parameter[camera, ocr_partNO];

                        parameter.read_ocr_code = "";  //清空之前的信息

                        if (parameter_global.ocr_mode == 0)
                        {
                            ocr_results = OCRDeetctMeasure(run_image[parameter.color_img_memery], WindowHandle, dump_w_handle, ref parameter, true, false, camera, regedit_id, WinNO, ocr_partNO);
                        }
                        else
                        {
                            ocr_results = deep_ocr_measure(run_image[parameter.color_img_memery], WindowHandle, dump_w_handle, ref parameter, true, false, camera, regedit_id, WinNO, ocr_partNO);
                        }

                        if (!ocr_results)
                        {
                            flag = win_flag = tool_results[camera] = false;
                            list_state = "NG";

                        }

                        //开始组合字段信息和读取到的字符
                        s_ocr += parameter.read_ocr_code;
                    }

                    //组合OCR所有字段
                    if (parameter_global.remove1 > 0 && s_ocr.Length > parameter_global.remove1) s_ocr = s_ocr.Remove(0, parameter_global.remove1);
                    if (parameter_global.remove2 > 0 && s_ocr.Length > parameter_global.remove2) s_ocr = s_ocr.Remove(s_ocr.Length - parameter_global.remove2, parameter_global.remove2);

                    //在指定位置插入字符
                    if (parameter_global.define_char1 != "")
                        if (s_ocr.Length >= parameter_global.insert1) s_ocr = s_ocr.Insert(parameter_global.insert1, parameter_global.define_char1);
                    if (parameter_global.define_char2 != "")
                        if (s_ocr.Length >= parameter_global.insert2) s_ocr = s_ocr.Insert(parameter_global.insert2, parameter_global.define_char2);
                    if (parameter_global.define_char3 != "")
                        if (s_ocr.Length >= parameter_global.insert3) s_ocr = s_ocr.Insert(parameter_global.insert3, parameter_global.define_char3);
                    if (parameter_global.define_char4 != "")
                        if (s_ocr.Length >= parameter_global.insert4) s_ocr = s_ocr.Insert(parameter_global.insert4, parameter_global.define_char4);
                    if (parameter_global.define_char5 != "")
                        if (s_ocr.Length >= parameter_global.insert5) s_ocr = s_ocr.Insert(parameter_global.insert5, parameter_global.define_char5);

                    parameter_global.read_code = s_ocr;

                    //判断公差
                    if (parameter_global.read_code != parameter_global.set_code)
                    {
                        flag = win_flag = tool_results[camera] = false;
                        list_state = "NG";

                        //显示ROI区域
                        HOperatorSet.SetColor(WindowHandle, "red");
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.DispObj(global_roi_union, WindowHandle);

                        if (b_save_identification)
                        {
                            HOperatorSet.SetColor(dump_w_handle, "red");
                            HOperatorSet.SetDraw(dump_w_handle, "margin");
                            HOperatorSet.DispObj(global_roi_union, dump_w_handle);
                        }
                    }

                    if (load_data)   //需要加载数据
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "字符识别";
                        DATA.SubItems.Add("相机" + (camera + 1).ToString());
                        DATA.SubItems.Add("窗口" + Winlist[i]);
                        DATA.SubItems.Add("字符:" + parameter_global.read_code);
                        DATA.SubItems.Add(list_state);
                        ListViewHandle.Items.Add(DATA);

                        if (!win_flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }

                    if (!win_flag)
                    {
                        //如果是单独输出IO的，则需要配置端口NG状态
                        if (parameter_global.io_select != 0) b_io_ng_out[camera, parameter_global.io_select - 1] = true;
                    }

                }

            }
            catch (System.Exception ex)
            {
                flag = tool_results[camera] = false;
            }

            return flag;

        }

        /************************************************************深度OCR************************************************************************************************/
        public bool deep_ocr_measure(HObject OriginImage, HTuple WindowHandle, HTuple dump_w_handle, ref OCR_PARAMETER parameter, bool run_mode, bool set_mode, int camera, int regedit_id, int WinNO, int ocr_part)
        {
            bool OCRflag = true;
            try
            {
                HObject ROI, affine_roi, ReduceImage, img_part, ocr_rect2;
                HTuple match_hom2d, ohv_cr_rect2, area, row, column, hom2d, hom2d_reverse;
                string s_read_data;
                HTuple hv_DeepOcrResult = new HTuple();

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out img_part);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out train_ocr_region);
                HOperatorSet.GenEmptyObj(out ocr_rect2);

                hom2d_reverse = hom2d = ohv_cr_rect2 = 0;
                s_read_data = "";

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_w_handle != null);

                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetLineWidth(WindowHandle, 1);

                if (b_save_identification)
                {
                    HOperatorSet.SetDraw(dump_w_handle, "margin");
                    HOperatorSet.SetColor(dump_w_handle, "green");
                }
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\ocr_measure\\" + WinNO.ToString() + "\\";
                if (FileOP.FolderExist(FilePath))
                {
                    //读取ROI
                    ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, ocr_part, false);

                    affine_roi.Dispose();

                    //跟踪
                    if (run_mode && parameter.coordinate != 0)
                    {
                        match_hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);

                        HOperatorSet.AffineTransRegion(ROI, out affine_roi, match_hom2d, "false");
                    }
                    else
                    {
                        HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                    }

                    ReduceImage.Dispose();
                    HOperatorSet.ReduceDomain(OriginImage, affine_roi, out ReduceImage);

                    img_part.Dispose();
                    HOperatorSet.CropDomain(ReduceImage, out img_part);

                    //开始检测
                    HOperatorSet.ApplyDeepOcr(img_part, hv_DeepOcrHandle[camera], "auto", out hv_DeepOcrResult);

                    OCRflag = display_results(img_part, WindowHandle, affine_roi, hv_DeepOcrResult, ref s_read_data);

                    if (!OCRflag)
                    {
                        HOperatorSet.SetColor(WindowHandle, "red");

                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                    }
                    else
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");

                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "green");

                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);
                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.DispObj(affine_roi, dump_w_handle);
                    }

                    HOperatorSet.AreaCenter(affine_roi, out area, out row, out column);

                    if (row.Length == 0) row = column = 0;
                    parameter.ocr_points_x = column.TupleSelect(0).ToDArr()[0];
                    parameter.ocr_points_y = row.TupleSelect(0).ToDArr()[0];

                    parameter.read_ocr_code = s_read_data;

                    //释放内存
                    affine_roi.Dispose();
                    ReduceImage.Dispose();
                }

            }  //try
            catch (HOperatorException exception)
            {
                OCRflag = false;
            }

            return OCRflag;
        }

        public bool display_results(HObject image, HTuple WindowHandle, HObject affine_roi, HTuple hv_DeepOcrResult, ref string ocd_read_data)
        {
            try
            {
                HTuple rect_row1, rect_column1, rect_row2, rect_column2, hom2d;
                HObject ocr_rect2;
                HTuple hv_RecognizedWord = new HTuple();
                HTuple hv_row = new HTuple(); HTuple hv_column = new HTuple(); HTuple hv_word = new HTuple();
                HTuple hv_phi = new HTuple(); HTuple hv_length1 = new HTuple(); HTuple hv_length2 = new HTuple();

                HOperatorSet.GenEmptyObj(out ocr_rect2);

                ocd_read_data = "";

                hv_RecognizedWord.Dispose();
                HOperatorSet.GetDictTuple(hv_DeepOcrResult, "words", out hv_RecognizedWord);

                hv_word.Dispose();
                HOperatorSet.GetDictTuple(hv_RecognizedWord, "word", out hv_word);

                //获取检测到的字符区域坐标
                hv_row.Dispose(); hv_column.Dispose(); hv_phi.Dispose(); hv_length1.Dispose(); hv_length2.Dispose();
                HOperatorSet.GetDictTuple(hv_RecognizedWord, "row", out hv_row);
                HOperatorSet.GetDictTuple(hv_RecognizedWord, "col", out hv_column);
                HOperatorSet.GetDictTuple(hv_RecognizedWord, "phi", out hv_phi);
                HOperatorSet.GetDictTuple(hv_RecognizedWord, "length1", out hv_length1);
                HOperatorSet.GetDictTuple(hv_RecognizedWord, "length2", out hv_length2);

                HOperatorSet.SmallestRectangle1(affine_roi, out rect_row1, out rect_column1, out rect_row2, out rect_column2);

                ocd_read_data = "";

                int count = hv_word.Length;

                for (int i = 0; i < count; i++)
                {
                    ocr_rect2.Dispose();
                    HOperatorSet.GenRectangle2(out ocr_rect2, hv_row.TupleSelect(i), hv_column.TupleSelect(i), hv_phi.TupleSelect(i), hv_length1.TupleSelect(i), hv_length2.TupleSelect(i));

                    HOperatorSet.MoveRegion(ocr_rect2, out ocr_rect2, rect_row1, rect_column1);
                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.DispObj(ocr_rect2, WindowHandle);

                    if (hv_word.TupleSelect(i).Length > 0)
                    {
                        ocd_read_data += hv_word.TupleSelect(i).ToSArr()[0];
                    }

                }

                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public void init_deep_ocr(int camera)
        {
            try
            {
                HTuple hv_DLDevice = new HTuple();
                HTuple hv_RecognitionAlphabet = new HTuple();
                HTuple hv_DLDeviceOpen = new HTuple();

                hv_DeepOcrHandle[camera] = new HTuple();

                hv_DeepOcrHandle[camera].Dispose();
                HOperatorSet.CreateDeepOcr(new HTuple(), new HTuple(), out hv_DeepOcrHandle[camera]);

                hv_RecognitionAlphabet.Dispose();
                HOperatorSet.GetDeepOcrParam(hv_DeepOcrHandle[camera], "recognition_alphabet", out hv_RecognitionAlphabet);

                //set device
                HOperatorSet.SetSystem("cudnn_deterministic", "true");

                HOperatorSet.QueryAvailableDlDevices((new HTuple("runtime")).TupleConcat("runtime"), (new HTuple("gpu")).TupleConcat("cpu"), out hv_DLDevice);
                if ((int)(new HTuple((new HTuple(hv_DLDevice.TupleLength())).TupleEqual(0))) != 0)
                {
                    MessageBox.Show("No supported device found to continue this example.");
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_DLDeviceOpen = hv_DLDevice.TupleSelect(0);
                    HOperatorSet.SetDeepOcrParam(hv_DeepOcrHandle[camera], "device", hv_DLDeviceOpen);
                }
            }
            catch (Exception)
            {


            }
        }


    }

    public class OCR_PARAMETER_GLOBAL
    {
        public int ocr_mode { get; set; } = 0;
        public int io_select { get; set; } = 0;
        public string win_describe { get; set; } = "";

        public int remove1 { get; set; } = 0;
        public int remove2 { get; set; } = 0;

        public int insert1 { get; set; } = 0;
        public int insert2 { get; set; } = 0;
        public int insert3 { get; set; } = 0;
        public int insert4 { get; set; } = 0;
        public int insert5 { get; set; } = 0;

        public string define_char1 { get; set; } = "";
        public string define_char2 { get; set; } = "";
        public string define_char3 { get; set; } = "";
        public string define_char4 { get; set; } = "";
        public string define_char5 { get; set; } = "";

        public string read_code { get; set; } = "";
        public string set_code { get; set; } = "";

        public string train_name { get; set; } = "";



        public double out_center_px { get; set; } = 0;
        public double out_center_py { get; set; } = 0;

        public OCR_PARAMETER_GLOBAL_Run_Out auto_run_detect_data_out = new OCR_PARAMETER_GLOBAL_Run_Out();

    };

    public class OCR_PARAMETER_GLOBAL_Run_Out
    {
        public double[] out_center_px = new double[Memery_Operate.define_win_no];
        public double[] out_center_py = new double[Memery_Operate.define_win_no];
    }

    public class OCR_PARAMETER
    {
        public HObject ROI;

        public int coordinate { get; set; } = 0;
        public int color_img_memery { get; set; } = 0;     //彩色图片内存

        //图像处理
        public int CheckImageProcess { get; set; } = 0;
        public double Mult { get; set; } = 1;
        public double Add { get; set; } = 0;
        public int invert_apply { get; set; } = 0;
        public int rorato_apply { get; set; } = 0;
        public double rorato_phi { get; set; } = 0;
        public int fill_up_apply { get; set; } = 0;
        public int single_apply { get; set; } = 0;

        //二值化参数
        public double threshold_lower { get; set; } = 128;
        public double threshold_upper { get; set; } = 255;

        //字库参数
        public int char_model { get; set; } = 0;
        public string char_model_name { get; set; } = "";

        public double char_width { get; set; } = 5;
        public double char_height { get; set; } = 5;

        //过滤处理
        public int dilation_apply { get; set; } = 0;
        public double dilation_width { get; set; } = 5;   //关闭处理宽度

        public int close_area_apply { get; set; } = 0;
        public double close_area_width { get; set; } = 5;   //关闭处理宽度
        public double close_area_height { get; set; } = 5;   //关闭处理高度

        public int open_area_apply { get; set; } = 0;
        public double open_area_width { get; set; } = 5;
        public double open_area_height { get; set; } = 5;

        //面积挑选参数
        public int select_area_apply { get; set; } = 0;    //面积挑选启用
        public double select_area_min { get; set; } = 1;   //面积挑选最小值
        public double select_area_max { get; set; } = 9999; //面积挑选最大值

        public string read_ocr_code { get; set; } = "";

        public double set_ocr_score { get; set; } = 0.9;

        public double ocr_points_x { get; set; } = 0;
        public double ocr_points_y { get; set; } = 0;
    };
}
