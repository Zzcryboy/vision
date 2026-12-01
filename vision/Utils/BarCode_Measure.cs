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
    class BarCode_Measure
    {
        private static BarCode_Measure _instance = null;
        public static BarCode_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new BarCode_Measure();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;
        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        public BarCodeParameter[] local_barcode_parameter = new BarCodeParameter[Memery_Operate.define_camera_no];

        FileOperate FileOP = new FileOperate();

        public void _init(int program)
        {
            b_init = true;

            try
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_barcode_parameter[i] = new BarCodeParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.barcode_parameter[i, j, k] = new Memery_Operate.BarCodeParameter();
                        }
                    }

                }

                List<string> cam_list = new List<string>();
                List<string> regedit_list = new List<string>();
                List<string> win_list = new List<string>();
                int cam_no, regedit_no, win_no;
                HObject _object;
                HTuple id;

                string ProgramName, CameraName, RegeditName;
                string FilePath;

                id = null;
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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\barcode_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\barcode_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                ReadPara(program, cam_no, regedit_no, win_no);
                                read_code_data_model(ref id, program, cam_no, regedit_no, win_no);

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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\";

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
        public void preview_scale_img(HObject origin, HTuple WindowHandle, BarCodeParameter parameter, HWindow_Final viewController)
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);

                HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].ROI, 1, -1);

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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinNO.ToString() + "\\";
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
                            if (Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].ROI);
                            Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].ROI, out ROI, 1, -1);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinNO.ToString() + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement cut_img_apply = new XElement("cut_img_apply", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].cut_img_apply);
                XElement code_select = new XElement("code_select", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].code_select);
                XElement barcode_type = new XElement("barcode_type", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].barcode_type);
                XElement element_size_min = new XElement("element_size_min", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].element_size_min);
                XElement element_size_max = new XElement("element_size_max", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].element_size_max);
                XElement datamatrix_type = new XElement("datamatrix_type", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].datamatrix_type);
                XElement polarity = new XElement("polarity", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].polarity);
                XElement module_size_min = new XElement("module_size_min", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].module_size_min);
                XElement module_size_max = new XElement("module_size_max", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].module_size_max);
                XElement contrast_min = new XElement("contrast_min", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].contrast_min);
                XElement set_code_key = new XElement("set_code_key", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].set_code_key);
                XElement judge_apply = new XElement("judge_apply", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].judge_apply);
                XElement judge_key_apply = new XElement("judge_key_apply", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].judge_key_apply);

                XElement root_out = new XElement("out_put");
                XElement out_data = new XElement("out_data", Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].read_code_key);
                root_out.Add(out_data);

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(cut_img_apply);
                root_xel.Add(code_select);
                root_xel.Add(barcode_type);
                root_xel.Add(element_size_min);
                root_xel.Add(element_size_max);
                root_xel.Add(datamatrix_type);
                root_xel.Add(polarity);
                root_xel.Add(module_size_min);
                root_xel.Add(module_size_max);
                root_xel.Add(contrast_min);
                root_xel.Add(set_code_key);
                root_xel.Add(judge_apply);
                root_xel.Add(judge_key_apply);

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
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("cut_img_apply") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].cut_img_apply = Convert.ToInt16(root_xele.Element("cut_img_apply").Value);
                        if (root_xele.Element("code_select") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].code_select = Convert.ToInt16(root_xele.Element("code_select").Value);
                        if (root_xele.Element("barcode_type") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].barcode_type = Convert.ToInt16(root_xele.Element("barcode_type").Value);
                        if (root_xele.Element("element_size_min") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].element_size_min = Convert.ToDouble(root_xele.Element("element_size_min").Value);
                        if (root_xele.Element("element_size_max") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].element_size_max = Convert.ToDouble(root_xele.Element("element_size_max").Value);
                        if (root_xele.Element("datamatrix_type") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].datamatrix_type = Convert.ToInt16(root_xele.Element("datamatrix_type").Value);
                        if (root_xele.Element("polarity") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].polarity = Convert.ToInt16(root_xele.Element("polarity").Value);
                        if (root_xele.Element("module_size_min") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].module_size_min = Convert.ToInt16(root_xele.Element("module_size_min").Value);
                        if (root_xele.Element("module_size_max") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].module_size_max = Convert.ToInt16(root_xele.Element("module_size_max").Value);
                        if (root_xele.Element("contrast_min") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].contrast_min = Convert.ToInt16(root_xele.Element("contrast_min").Value);
                        if (root_xele.Element("set_code_key") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].set_code_key = Convert.ToString(root_xele.Element("set_code_key").Value);
                        if (root_xele.Element("judge_apply") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].judge_apply = Convert.ToInt16(root_xele.Element("judge_apply").Value);
                        if (root_xele.Element("judge_key_apply") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].judge_key_apply = Convert.ToInt16(root_xele.Element("judge_key_apply").Value);

                        if (root_xele.Element("out_put").Element("out_data") != null) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].read_code_key = Convert.ToString(root_xele.Element("out_put").Element("out_data").Value);
                    }
                }

                local_barcode_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_barcode_parameter[camera].Mult = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].Mult;
                local_barcode_parameter[camera].Add = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].Add;
                local_barcode_parameter[camera].coordinate = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].coordinate;
                local_barcode_parameter[camera].io_select = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].io_select;
                local_barcode_parameter[camera].win_describe = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].win_describe;
                local_barcode_parameter[camera].color_img_memery = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_barcode_parameter[camera].cut_img_apply = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].cut_img_apply;
                local_barcode_parameter[camera].code_select = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].code_select;
                local_barcode_parameter[camera].barcode_type = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].barcode_type;
                local_barcode_parameter[camera].element_size_min = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].element_size_min;
                local_barcode_parameter[camera].element_size_max = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].element_size_max;
                local_barcode_parameter[camera].datamatrix_type = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].datamatrix_type;
                local_barcode_parameter[camera].polarity = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].polarity;
                local_barcode_parameter[camera].module_size_min = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].module_size_min;
                local_barcode_parameter[camera].module_size_max = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].module_size_max;
                local_barcode_parameter[camera].contrast_min = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].contrast_min;
                local_barcode_parameter[camera].set_code_key = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].set_code_key;
                local_barcode_parameter[camera].read_code_key = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].read_code_key;
                local_barcode_parameter[camera].judge_apply = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].judge_apply;
                local_barcode_parameter[camera].judge_key_apply = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, WinNO].judge_key_apply;
            }
            catch (System.Exception ex)
            {

            }
        }

        public bool BarCodeDeetctMeasure(HObject OriginImage, HTuple WindowHandle, HTuple dump_w_handle, ref BarCodeParameter parameter, ListViewNF ListViewHandle, bool load_data, bool run_mode, int b_export_data, int camera, int regedit_id, int WinNO)
        {
            bool BarCodeflag = true;

            try
            {

                HObject ROI, affine_roi, ReduceImage, CodeRegion, scale_img, img_part;
                HTuple BarCodeHandle, read_code, hv_ResultHandles, rect_row1, rect_column1, rect_row2, rect_column2;
                HTuple hom2d;
                string list_state, CodeType, data_polarity, FilePath, FileName, SymbolType;

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out ReduceImage);
                HOperatorSet.GenEmptyObj(out CodeRegion);
                HOperatorSet.GenEmptyObj(out scale_img);
                HOperatorSet.GenEmptyObj(out img_part);
                SymbolType = "";
                list_state = "OK";
                read_code = BarCodeHandle = null;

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
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + WinNO.ToString() + "\\";
                FileName = "ROI.reg";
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

                    CodeType = data_polarity = "";

                    switch (parameter.code_select)
                    {
                        case 0:   //一维码读取
                            {
                                switch (parameter.barcode_type)
                                {
                                    case 0:
                                        {
                                            CodeType = "2/5 Industrial";
                                            break;
                                        }
                                    case 1:
                                        {
                                            CodeType = "2/5 Interleaved";
                                            break;
                                        }
                                    case 2:
                                        {
                                            CodeType = "Codabar";
                                            break;
                                        }
                                    case 3:
                                        {
                                            CodeType = "Code 39";
                                            break;
                                        }
                                    case 4:
                                        {
                                            CodeType = "Code 93";
                                            break;
                                        }
                                    case 5:
                                        {
                                            CodeType = "Code 128";
                                            break;
                                        }
                                    case 6:
                                        {
                                            CodeType = "EAN-13";
                                            break;
                                        }
                                    case 7:
                                        {
                                            CodeType = "EAN-13 Add-On 2";
                                            break;
                                        }
                                    case 8:
                                        {
                                            CodeType = "EAN-13 Add-On 5";
                                            break;
                                        }
                                    case 9:
                                        {
                                            CodeType = "EAN-8";
                                            break;
                                        }
                                    case 10:
                                        {
                                            CodeType = "EAN-8 Add-On 2";
                                            break;
                                        }
                                    case 11:
                                        {
                                            CodeType = "EAN-8 Add-On 5";
                                            break;
                                        }
                                    case 12:
                                        {
                                            CodeType = "UPC-A";
                                            break;
                                        }
                                    case 13:
                                        {
                                            CodeType = "UPC-A Add-On 2";
                                            break;
                                        }
                                    case 14:
                                        {
                                            CodeType = "UPC-A Add-On 5";
                                            break;
                                        }
                                    case 15:
                                        {
                                            CodeType = "UPC-E";
                                            break;
                                        }
                                    case 16:
                                        {
                                            CodeType = "UPC-E Add-On 2";
                                            break;
                                        }
                                    case 17:
                                        {
                                            CodeType = "UPC-E Add-On 5";
                                            break;
                                        }
                                    case 18:
                                        {
                                            CodeType = "MSI";
                                            break;
                                        }
                                    case 19:
                                        {
                                            CodeType = "PharmaCode";
                                            break;
                                        }
                                    case 20:
                                        {
                                            CodeType = "RSS-14";
                                            break;
                                        }
                                    case 21:
                                        {
                                            CodeType = "RSS-14 Truncated";
                                            break;
                                        }
                                    case 22:
                                        {
                                            CodeType = "RSS-14 Stacked";
                                            break;
                                        }
                                    case 23:
                                        {
                                            CodeType = "RSS-14 Stacked Omnidir";
                                            break;
                                        }
                                    case 24:
                                        {
                                            CodeType = "RSS Limited";
                                            break;
                                        }
                                    case 25:
                                        {
                                            CodeType = "RSS Expanded";
                                            break;
                                        }
                                    case 26:
                                        {
                                            CodeType = "RSS Expanded Stacked";
                                            break;
                                        }
                                    case 27:
                                        {
                                            CodeType = "auto";
                                            break;
                                        }
                                    default: break;
                                }

                                HOperatorSet.CreateBarCodeModel(new HTuple(), new HTuple(), out BarCodeHandle);

                                HOperatorSet.SetBarCodeParam(BarCodeHandle, "element_size_min", parameter.element_size_min);
                                HOperatorSet.SetBarCodeParam(BarCodeHandle, "element_size_max", parameter.element_size_max);

                                HOperatorSet.FindBarCode(ReduceImage, out CodeRegion, BarCodeHandle, CodeType, out read_code);
                                HOperatorSet.ClearBarCodeModel(BarCodeHandle);

                                ReduceImage.Dispose();

                                break;
                            }
                        case 1:  //二维码读取
                            {
                                img_part.Dispose();
                                if (parameter.cut_img_apply == 1) HOperatorSet.CropDomain(ReduceImage, out img_part);
                                else HOperatorSet.CopyObj(ReduceImage, out img_part, 1, -1);

                                ReduceImage.Dispose();

                                switch (parameter.datamatrix_type)
                                {
                                    case 0:
                                        {
                                            SymbolType = "Data Matrix ECC 200";
                                            break;
                                        }
                                    case 1:
                                        {
                                            SymbolType = "QR Code";
                                            break;
                                        }
                                    case 2:
                                        {
                                            SymbolType = "Micro QR Code";
                                            break;
                                        }
                                    case 3:
                                        {
                                            SymbolType = "PDF417";
                                            break;
                                        }
                                    case 4:
                                        {
                                            SymbolType = "Aztec Code";
                                            break;
                                        }
                                    case 5:
                                        {
                                            SymbolType = "DotCode";
                                            break;
                                        }
                                    case 6:
                                        {
                                            SymbolType = "GS1 DataMatrix";
                                            break;
                                        }
                                    default: break;
                                }
                                switch (parameter.polarity)
                                {
                                    case 0:
                                        {
                                            data_polarity = "dark_on_light";
                                            break;
                                        }
                                    case 1:
                                        {
                                            data_polarity = "light_on_dark";
                                            break;
                                        }
                                    case 2:
                                        {
                                            data_polarity = "any";
                                            break;
                                        }
                                    default: break;
                                }

                                if (run_mode)
                                {
                                    read_code_data_model(ref BarCodeHandle, 0, camera, regedit_id, WinNO);

                                    CodeRegion.Dispose();
                                    HOperatorSet.FindDataCode2d(img_part, out CodeRegion, BarCodeHandle, "train", "all", out hv_ResultHandles, out read_code);

                                    if (!GlobalVariables.High_SpeedMode) HOperatorSet.ClearDataCode2dModel(BarCodeHandle);
                                }
                                else
                                {

                                    HOperatorSet.CreateDataCode2dModel(SymbolType, new HTuple(), new HTuple(), out BarCodeHandle);

                                    HOperatorSet.SetDataCode2dParam(BarCodeHandle, "default_parameters", "maximum_recognition");  //识别能力最强
                                    HOperatorSet.SetDataCode2dParam(BarCodeHandle, "module_size_min", parameter.module_size_min);
                                    HOperatorSet.SetDataCode2dParam(BarCodeHandle, "module_size_max", parameter.module_size_max);
                                    HOperatorSet.SetDataCode2dParam(BarCodeHandle, "polarity", data_polarity);
                                    //HOperatorSet.SetDataCode2dParam(BarCodeHandle, "contrast_min", parameter.contrast_min);

                                    CodeRegion.Dispose();
                                    HOperatorSet.FindDataCode2d(img_part, out CodeRegion, BarCodeHandle, "train", "all", out hv_ResultHandles, out read_code);

                                    if (!run_mode) write_code_data_model(BarCodeHandle, camera, regedit_id, WinNO);
                                    HOperatorSet.ClearDataCode2dModel(BarCodeHandle);

                                    if (GlobalVariables.High_SpeedMode) updata_barcode_data_model(camera, regedit_id, WinNO);


                                }

                                break;
                            }
                        default: break;
                    }

                    if (read_code.TupleLength() > 0)
                    {
                        if (parameter.cut_img_apply == 1)
                        {
                            HOperatorSet.SmallestRectangle1(affine_roi, out rect_row1, out rect_column1, out rect_row2, out rect_column2);

                            HOperatorSet.GenRegionContourXld(CodeRegion, out CodeRegion, "margin");
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.MoveRegion(CodeRegion, out ExpTmpOutVar_0, rect_row1, rect_column1);
                                CodeRegion.Dispose();
                                CodeRegion = ExpTmpOutVar_0;
                            }
                        }

                        parameter.read_code_key = read_code.ToSArr()[0].Replace("\r", "").Replace("\n", "");

                        //输出二维码信息
                        if (run_mode) GlobalVariables.tools_points_out[camera, 0].data_out_barcode = parameter.read_code_key;

                        bool flag = true;
                        if (parameter.judge_key_apply == 1)
                        {
                            //是关键字比对
                            if (!parameter.read_code_key.Contains(parameter.set_code_key)) flag = false;
                        }
                        if(parameter.judge_apply==1)
                        {
                            if(parameter.read_code_key!= parameter.set_code_key) flag = false;
                        }

                        if(!flag)
                        {
                            BarCodeflag = false;
                            list_state = "NG";
                            HOperatorSet.SetColor(WindowHandle, "red");
                            if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                        }

                    }
                    else
                    {
                        BarCodeflag = false;
                        list_state = "NG";
                        parameter.read_code_key = "----";
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);
                    HOperatorSet.DispObj(CodeRegion, WindowHandle);
                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.DispObj(affine_roi, dump_w_handle);
                        HOperatorSet.DispObj(CodeRegion, dump_w_handle);
                    }

                    if (run_mode)
                    {
                        //display_win_imformation(affine_roi, WindowHandle, camera, parameter.win_describe, BarCodeflag);

                        if (load_data)
                        {
                            ListViewItem DATA = new ListViewItem();
                            DATA.Text = "条码识别";
                            DATA.SubItems.Add("相机" + (camera + 1).ToString());
                            DATA.SubItems.Add("窗口" + WinNO.ToString());
                            DATA.SubItems.Add("条码:" + parameter.read_code_key);
                            DATA.SubItems.Add(list_state);
                            ListViewHandle.Items.Add(DATA);

                            if (!BarCodeflag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                        }

                    }
                }
            }
            catch (HOperatorException exception)
            {
                BarCodeflag = false;
            }
            if (BarCodeflag) return true;
            else return false;
        }

        private void updata_barcode_data_model(int camera, int regedit, int win_no)
        {
            try
            {
                HTuple tuple;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + win_no.ToString() + "\\";
                string FileName = "code_model.dcm";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (Memery_Operate.GetInstance.barcode_parameter[camera, regedit, win_no].code_model_id != null) HOperatorSet.ClearDataCode2dModel(Memery_Operate.GetInstance.barcode_parameter[camera, regedit, win_no].code_model_id);
                    HOperatorSet.ReadDataCode2dModel(FilePath + FileName, out tuple);
                    Memery_Operate.GetInstance.barcode_parameter[camera, regedit, win_no].code_model_id = tuple;

                }
                else
                {
                    if (Memery_Operate.GetInstance.barcode_parameter[camera, regedit, win_no].code_model_id != null) HOperatorSet.ClearDataCode2dModel(Memery_Operate.GetInstance.barcode_parameter[camera, regedit, win_no].code_model_id);
                    Memery_Operate.GetInstance.barcode_parameter[camera, regedit, win_no].code_model_id = null;
                }
            }
            catch (Exception ex)
            {

            }
        }


        private void write_code_data_model(HTuple code_data_model, int camera, int regedit_id, int winno)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + winno.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "code_model.dcm";
                HOperatorSet.WriteDataCode2dModel(code_data_model, FilePath + FileName);
            }
            catch (Exception)
            {

            }
        }

        private void read_code_data_model(ref HTuple code_data_model, int program, int camera, int regedit_id, int winno)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\" + winno.ToString() + "\\";
                string FileName = "code_model.dcm";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadDataCode2dModel(FilePath + FileName, out code_data_model);

                        if (b_init) Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, winno].code_model_id = code_data_model;
                    }
                    else
                    {
                        code_data_model = Memery_Operate.GetInstance.barcode_parameter[camera, regedit_id, winno].code_model_id;
                    }
                }
            }
            catch (Exception)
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

                    HOperatorSet.SetTposition(WindowHandle, display_row1 - 50, display_column1);
                    HOperatorSet.WriteString(WindowHandle, win_data);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool run_barcode_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_w_handle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            bool flag = true;

            try
            {
                int WinNO = 0;
                string FilePath, CamName, RegeName;
                List<string> Winlist = new List<string>();
                BarCodeParameter parameter = new BarCodeParameter();

                tool_results[camera] = true;

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\barcode_measure\\";
                FileOP.GetFolderName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    ReadPara(0, camera, regedit_id, WinNO);

                    parameter = local_barcode_parameter[camera];

                    if (!BarCodeDeetctMeasure(run_image[parameter.color_img_memery], WindowHandle, dump_w_handle, ref parameter, ListViewHandle, load_data, true, b_export_data, camera, regedit_id, WinNO))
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

    public class BarCodeParameter
    {
        public HObject ROI;
        public HTuple code_model_id;

        //图像处理
        public int CheckImageProcess { get; set; } = 0;
        public double Mult { get; set; } = 1;
        public double Add { get; set; } = 0;

        public int coordinate { get; set; } = 0;
        public int io_select { get; set; } = 0;
        public string win_describe { get; set; } = "";
        public int code_select { get; set; } = 0;
        public int color_img_memery { get; set; } = 0;     //彩色图片内存
        public int cut_img_apply { get; set; } = 0;

        //一维码参数
        public int barcode_type { get; set; } = 0;
        public double element_size_min { get; set; } = 5;
        public double element_size_max { get; set; } = 5;

        //二维码参数
        public int datamatrix_type { get; set; } = 0;
        public int polarity { get; set; } = 0;
        public double module_size_min { get; set; } = 10;
        public double module_size_max { get; set; } = 10;
        public double contrast_min { get; set; } = 20;

        public int judge_apply { get; set; } = 0;

        public int judge_key_apply { get; set; } = 0;
        public string read_code_key { get; set; } = "";
        public string set_code_key { get; set; } = "";


        public BarCodeParameter_Run_Out run_detect_data_out = new BarCodeParameter_Run_Out();


    };

    public class BarCodeParameter_Run_Out
    {
        public string[] read_code = new string[Memery_Operate.define_win_no];
    }
}
