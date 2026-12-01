using HalconDotNet;
using Microsoft.Office.Interop.Excel;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.OpenXmlFormats.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using System.Xml.Linq;
using ViewWindow.Model;
using vision.Service;
using static System.Windows.Forms.MonthCalendar;
using static vision.Memery_Operate;

namespace vision
{
    partial class AI_Measure
    {
        private static AI_Measure _instance = null;
        public static AI_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AI_Measure();
                }
                return _instance;
            }
        }

        static CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

        public struct AI_AREA_LIMIT
        {
            public string name;
            public int area_select;

        };

        public struct AI_SAVE_IMAGE
        {
            public HObject image;
            public bool results;

        };

        public bool b_init { get; set; } = false;
        public bool b_train_busy { get; set; } = false;
        public bool b_stop_train { get; set; } = false;

        public bool b_train_reset { get; set; } = false;

        public Queue<AI_SAVE_IMAGE>[] img_data_ai = new Queue<AI_SAVE_IMAGE>[define_camera_no];
        public List<AI_AREA_LIMIT>[,] ai_area_select = new List<AI_AREA_LIMIT>[define_camera_no, 10];
        public bool[] b_empty_material_detect = new bool[define_camera_no];

        //创建局部变量参数信息
        public AI_PARAMETER[] local_ai_parameter = new AI_PARAMETER[Memery_Operate.define_camera_no];
        public AI_PARAMETER_NG_TYPE[] local_ai_parameter_ng_type = new AI_PARAMETER_NG_TYPE[Memery_Operate.define_camera_no];
        public AI_TRAIN[] local_ai_train_parameter = new AI_TRAIN[Memery_Operate.define_camera_no];

        public static HTuple[] DLModelHandle = new HTuple[Memery_Operate.define_camera_no];
        public static HTuple[] DLParameterHandle = new HTuple[Memery_Operate.define_camera_no];

        int new_img_name_count;
        readonly string[] empty_material_keywords = new string[] { "空料", "empty" };

        FileOperate FileOP = new FileOperate();

        private void clear_empty_material_flag(int camera)
        {
            if (camera < 0 || camera >= b_empty_material_detect.Length) return;

            b_empty_material_detect[camera] = false;
        }

        public bool is_empty_material_detected(int camera)
        {
            if (camera < 0 || camera >= b_empty_material_detect.Length) return false;

            return b_empty_material_detect[camera];
        }

        private bool is_empty_material_label(string label_name)
        {
            if (string.IsNullOrWhiteSpace(label_name)) return false;

            string check_name = label_name.Trim();
            for (int i = 0; i < empty_material_keywords.Length; i++)
            {
                if (check_name.IndexOf(empty_material_keywords[i], StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        private void update_empty_material_flag(int camera, string label_name)
        {
            if (!is_empty_material_label(label_name)) return;
            if (camera < 0 || camera >= b_empty_material_detect.Length) return;

            b_empty_material_detect[camera] = true;
        }

        public void _init(int program)
        {
            try
            {
                b_init = true;

                for (int i = 0; i < define_camera_no; i++)
                {
                    local_ai_parameter[i] = new AI_PARAMETER();
                    local_ai_parameter_ng_type[i] = new AI_PARAMETER_NG_TYPE();
                    local_ai_train_parameter[i] = new AI_TRAIN();

                    img_data_ai[i] = new Queue<AI_SAVE_IMAGE>();

                    for (int j = 0; j < define_ai_defect_count; j++) ai_area_select[i, j] = new List<AI_AREA_LIMIT>();

                    for (int j = 0; j < define_regedit_no; j++)
                    {

                        Memery_Operate.GetInstance.ai_train_parameter[i, j] = new AI_TRAIN_PARAMETER();

                        for (int k = 0; k < define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.ai_parameter[i, j, k] = new AIMeasureParameter();

                            for (int m = 0; m < define_ai_defect_count; m++)
                            {
                                Memery_Operate.GetInstance.ai_ng_type_parameter[i, j, k, m] = new AIMeasureParameter_NGTYPE();
                            }
                        }
                    }

                }

                List<string> cam_list = new List<string>();
                List<string> regedit_list = new List<string>();

                HObject _object;
                int cam_no, regedit_no, win_no, ng_winno;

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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\AI\\";

                        if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no)
                        {
                            read_train_parameter(program, cam_no, regedit_no);

                            for (int k = 0; k < Memery_Operate.define_win_no; k++)
                            {
                                win_no = k;

                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
                                read_parameter(program, cam_no, regedit_no, win_no);

                                for (int m = 0; m < 10; m++)
                                {
                                    ng_winno = m;

                                    ReadROI_NG_type(ref _object, null, program, cam_no, regedit_no, win_no, ng_winno, false);
                                    read_parameter_ng_type(program, cam_no, regedit_no, win_no, ng_winno);
                                }

                            }

                        }
                    }
                }

                b_init = false;

                //启动保存图片线程
                img_save_ai_task();

            }
            catch (Exception)
            {


            }
        }

        public void init_ai_data(int camera)
        {
            try
            {
                HTuple hv_DLDeviceHandlesOpenVINO = new HTuple();
                HTuple hv_DLDeviceOpen = new HTuple();


                //读取句柄
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\";
                string FileName = "dl.hdl";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.SetSystem("cudnn_deterministic", "true");

                    HOperatorSet.ReadDlModel(FilePath + FileName, out DLModelHandle[camera]);

                    //使用GPU 测试速度
                    HOperatorSet.QueryAvailableDlDevices((new HTuple("runtime")).TupleConcat("runtime"), (new HTuple("gpu")).TupleConcat("cpu"), out hv_DLDeviceHandlesOpenVINO);
                    if ((int)(new HTuple((new HTuple(hv_DLDeviceHandlesOpenVINO.TupleLength())).TupleEqual(0))) != 0)
                    {
                        MessageBox.Show("No supported device found to continue this example.");
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_DLDeviceOpen = hv_DLDeviceHandlesOpenVINO.TupleSelect(0);
                        HOperatorSet.SetDlModelParam(DLModelHandle[camera], "device", hv_DLDeviceOpen);
                        HOperatorSet.SetDlModelParam(DLModelHandle[camera], "batch_size", 1);
                    }

                }
                FileName = "dl_dl_preprocess_params.hdict";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadDict(FilePath + FileName, new HTuple(), new HTuple(), out DLParameterHandle[camera]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void test()
        {
            try
            {
                HTuple cudaLoaded, cudaVer, devs;
                HOperatorSet.GetSystem("cuda_loaded", out cudaLoaded);
                HOperatorSet.GetSystem("cuda_version", out cudaVer);
                HOperatorSet.GetSystem("cuda_devices", out devs);

                MessageBox.Show($"CUDA loaded={cudaLoaded.ToSArr()[0]}, version={cudaVer.ToSArr()[0]}, devices={devs.ToSArr()[0]}");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\";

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

        public void SaveROI(HObject AreaROI, int camera, int regedit_id, int WinNO)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(AreaROI, FilePath + FileName);

                HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
            }
            catch (System.Exception ex)
            {

            }


        }

        public bool ReadROI(ref HObject AreaROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, bool OpenDisplay)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";
                string FileName = "ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out AreaROI);
                    AreaROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out AreaROI, FilePath + FileName);

                        if (b_init)
                        {
                            if (Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ROI);
                            Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ROI, out AreaROI, 1, -1);
                    }
                    if (OpenDisplay)
                    {
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetLineWidth(WindowHandle, 1);
                        HOperatorSet.DispObj(AreaROI, WindowHandle);
                    }

                    return true;
                }

                return false;

            }
            catch (HOperatorException exception)
            {
                //MessageBox.Show(exception.Message, "HALCON Error #" + exception.GetErrorNumber());
                return false;
            }
        }

        public void SaveROI_NG_type(HObject AreaROI, int camera, int regedit_id, int WinNO, int ng_win_no)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\" + ng_win_no.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI_NG_TYPE.reg";
                HOperatorSet.WriteRegion(AreaROI, FilePath + FileName);

                HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_win_no].ROI, 1, -1);
            }
            catch (System.Exception ex)
            {

            }
        }

        public bool ReadROI_NG_type(ref HObject AreaROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, int ng_win_no, bool OpenDisplay)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\" + ng_win_no.ToString() + "\\";
                string FileName = "ROI_NG_TYPE.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out AreaROI);
                    AreaROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out AreaROI, FilePath + FileName);

                        if (b_init)
                        {
                            if (Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_win_no].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_win_no].ROI);
                            Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_win_no].ROI.Dispose();
                            HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_win_no].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_win_no].ROI, out AreaROI, 1, -1);
                    }
                    if (OpenDisplay)
                    {
                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.SetColor(WindowHandle, "green");
                        HOperatorSet.SetLineWidth(WindowHandle, 1);
                        HOperatorSet.DispObj(AreaROI, WindowHandle);
                    }

                    return true;
                }

                return false;

            }
            catch (HOperatorException exception)
            {
                //MessageBox.Show(exception.Message, "HALCON Error #" + exception.GetErrorNumber());
                return false;
            }
        }

        public void write_roi_xlm(int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI_data.xlm";
                ROI_Control.GetInstance.save_roi(FilePath + FileName);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void read_roi_xlm(int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";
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

        public void write_roi_xlm(int camera, int regedit_id, int WinNO, int ng_win_no)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\" + ng_win_no.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI_data.xlm";
                ROI_Control.GetInstance.save_roi(FilePath + FileName);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public void read_roi_xlm(int camera, int regedit_id, int WinNO, int ng_win_no)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\" + ng_win_no.ToString() + "\\";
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

        public void save_parameter(int camera, int regedit_id, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement ai_apply = new XElement("ai_apply", Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ai_apply);
                XElement save_ai_img = new XElement("save_ai_img", Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].save_ai_img);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].io_select);
                XElement base_width = new XElement("base_width", Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].base_width);
                XElement base_height = new XElement("base_height", Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].base_height);

                root_xel.Add(ai_apply);
                root_xel.Add(save_ai_img);
                root_xel.Add(color_img_memery);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(base_width);
                root_xel.Add(base_height);

                XDoc.Add(root_xel);

                string FileName = "parameter.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception)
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
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";
                    string FileName = "parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("ai_apply") != null) Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ai_apply = Convert.ToInt16(root_xele.Element("ai_apply").Value);
                        if (root_xele.Element("save_ai_img") != null) Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].save_ai_img = Convert.ToInt16(root_xele.Element("save_ai_img").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("base_width") != null) Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].base_width = Convert.ToInt32(root_xele.Element("base_width").Value);
                        if (root_xele.Element("base_height") != null) Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].base_height = Convert.ToInt32(root_xele.Element("base_height").Value);
                    }
                }

                local_ai_parameter[camera].ai_apply = Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].ai_apply;
                local_ai_parameter[camera].save_ai_img = Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].save_ai_img;
                local_ai_parameter[camera].color_img_memery = Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_ai_parameter[camera].coordinate = Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].coordinate;
                local_ai_parameter[camera].io_select = Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].io_select;
                local_ai_parameter[camera].base_width = Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].base_width;
                local_ai_parameter[camera].base_height = Memery_Operate.GetInstance.ai_parameter[camera, regedit_id, WinNO].base_height;

            }
            catch (Exception)
            {

            }
        }


        public void save_parameter_ng_type(int camera, int regedit_id, int WinNO, int ng_winno)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\" + ng_winno.ToString() + "\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement ROI_apply = new XElement("ROI_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].ROI_apply);
                XElement select_area_apply = new XElement("select_area_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_apply);
                XElement select_area_min = new XElement("select_area_min", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_min);
                XElement select_area_max = new XElement("select_area_max", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_max);
                XElement select_width_apply = new XElement("select_width_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_apply);
                XElement select_width_min = new XElement("select_width_min", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_min);
                XElement select_width_max = new XElement("select_width_max", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_max);
                XElement select_height_apply = new XElement("select_height_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_apply);
                XElement select_height_min = new XElement("select_height_min", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_min);
                XElement select_height_max = new XElement("select_height_max", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_max);
                XElement open_area_apply = new XElement("open_area_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_apply);
                XElement open_area_width = new XElement("open_area_width", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_width);
                XElement open_area_height = new XElement("open_area_height", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_height);
                XElement close_area_apply = new XElement("close_area_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_apply);
                XElement close_area_width = new XElement("close_area_width", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_width);
                XElement close_area_height = new XElement("close_area_height", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_height);
                XElement area_judge_apply = new XElement("area_judge_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_judge_apply);
                XElement area_detect_lower = new XElement("area_detect_lower", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_detect_lower);
                XElement area_detect_upper = new XElement("area_detect_upper", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_detect_upper);
                XElement count_judge_apply = new XElement("count_judge_apply", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_judge_apply);
                XElement count_detect_lower = new XElement("count_detect_lower", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_detect_lower);
                XElement count_detect_upper = new XElement("count_detect_upper", Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_detect_upper);

                root_xel.Add(ROI_apply);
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

                XDoc.Add(root_xel);

                string FileName = "parameter_ng_type.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception)
            {

            }
        }

        public void read_parameter_ng_type(int program, int camera, int regedit_id, int WinNO, int ng_winno)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {
                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\" + ng_winno.ToString() + "\\";
                    string FileName = "parameter_ng_type.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("ROI_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].ROI_apply = Convert.ToInt16(root_xele.Element("ROI_apply").Value);
                        if (root_xele.Element("select_area_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_apply = Convert.ToInt32(root_xele.Element("select_area_apply").Value);
                        if (root_xele.Element("select_area_min") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_min = Convert.ToDouble(root_xele.Element("select_area_min").Value);
                        if (root_xele.Element("select_area_max") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_max = Convert.ToDouble(root_xele.Element("select_area_max").Value);
                        if (root_xele.Element("select_width_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_apply = Convert.ToInt16(root_xele.Element("select_width_apply").Value);
                        if (root_xele.Element("select_width_min") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_min = Convert.ToDouble(root_xele.Element("select_width_min").Value);
                        if (root_xele.Element("select_width_max") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_max = Convert.ToDouble(root_xele.Element("select_width_max").Value);
                        if (root_xele.Element("select_height_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_apply = Convert.ToInt16(root_xele.Element("select_height_apply").Value);
                        if (root_xele.Element("select_height_min") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_min = Convert.ToDouble(root_xele.Element("select_height_min").Value);
                        if (root_xele.Element("select_height_max") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_max = Convert.ToDouble(root_xele.Element("select_height_max").Value);
                        if (root_xele.Element("open_area_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_apply = Convert.ToInt16(root_xele.Element("open_area_apply").Value);
                        if (root_xele.Element("open_area_width") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_width = Convert.ToDouble(root_xele.Element("open_area_width").Value);
                        if (root_xele.Element("open_area_height") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_height = Convert.ToDouble(root_xele.Element("open_area_height").Value);
                        if (root_xele.Element("close_area_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_apply = Convert.ToInt16(root_xele.Element("close_area_apply").Value);
                        if (root_xele.Element("close_area_width") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_width = Convert.ToDouble(root_xele.Element("close_area_width").Value);
                        if (root_xele.Element("close_area_height") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_height = Convert.ToDouble(root_xele.Element("close_area_height").Value);
                        if (root_xele.Element("area_judge_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_judge_apply = Convert.ToInt16(root_xele.Element("area_judge_apply").Value);
                        if (root_xele.Element("area_detect_lower") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_detect_lower = Convert.ToDouble(root_xele.Element("area_detect_lower").Value);
                        if (root_xele.Element("area_detect_upper") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_detect_upper = Convert.ToDouble(root_xele.Element("area_detect_upper").Value);
                        if (root_xele.Element("count_judge_apply") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_judge_apply = Convert.ToInt16(root_xele.Element("count_judge_apply").Value);
                        if (root_xele.Element("count_detect_lower") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_detect_lower = Convert.ToInt16(root_xele.Element("count_detect_lower").Value);
                        if (root_xele.Element("count_detect_upper") != null) Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_detect_upper = Convert.ToInt16(root_xele.Element("count_detect_upper").Value);

                    }
                }

                local_ai_parameter_ng_type[camera].ROI_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].ROI_apply;
                local_ai_parameter_ng_type[camera].select_area_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_apply;
                local_ai_parameter_ng_type[camera].select_area_min = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_min;
                local_ai_parameter_ng_type[camera].select_area_max = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_area_max;
                local_ai_parameter_ng_type[camera].select_width_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_apply;
                local_ai_parameter_ng_type[camera].select_width_min = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_min;
                local_ai_parameter_ng_type[camera].select_width_max = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_width_max;
                local_ai_parameter_ng_type[camera].select_height_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_apply;
                local_ai_parameter_ng_type[camera].select_height_min = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_min;
                local_ai_parameter_ng_type[camera].select_height_max = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].select_height_max;
                local_ai_parameter_ng_type[camera].open_area_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_apply;
                local_ai_parameter_ng_type[camera].open_area_width = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_width;
                local_ai_parameter_ng_type[camera].open_area_height = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].open_area_height;
                local_ai_parameter_ng_type[camera].close_area_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_apply;
                local_ai_parameter_ng_type[camera].close_area_width = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_width;
                local_ai_parameter_ng_type[camera].close_area_height = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].close_area_height;
                local_ai_parameter_ng_type[camera].area_judge_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_judge_apply;
                local_ai_parameter_ng_type[camera].area_detect_lower = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_detect_lower;
                local_ai_parameter_ng_type[camera].area_detect_upper = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].area_detect_upper;
                local_ai_parameter_ng_type[camera].count_judge_apply = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_judge_apply;
                local_ai_parameter_ng_type[camera].count_detect_lower = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_detect_lower;
                local_ai_parameter_ng_type[camera].count_detect_upper = Memery_Operate.GetInstance.ai_ng_type_parameter[camera, regedit_id, WinNO, ng_winno].count_detect_upper;
            }
            catch (Exception)
            {

            }
        }

        public void save_train_parameter(int camera, int regedit_id)
        {
            try
            {
                string CamName = "CAM" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement train_path = new XElement("train_path", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].train_path);
                XElement train_mark_path = new XElement("train_mark_path", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].train_mark_path);
                XElement img_width = new XElement("img_width", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_width);
                XElement img_height = new XElement("img_height", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_height);
                XElement img_channel = new XElement("img_channel", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_channel);
                XElement batch_size = new XElement("batch_size", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].batch_size);
                XElement NumTrainSteps = new XElement("NumTrainSteps", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].NumTrainSteps);
                XElement learn_rate = new XElement("learn_rate", Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].learn_rate);

                root_xel.Add(train_path);
                root_xel.Add(train_mark_path);
                root_xel.Add(img_width);
                root_xel.Add(img_height);
                root_xel.Add(img_channel);
                root_xel.Add(batch_size);
                root_xel.Add(NumTrainSteps);
                root_xel.Add(learn_rate);

                XDoc.Add(root_xel);

                string FileName = "train_parameter.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception)
            {

            }
        }

        public void read_train_parameter(int program, int camera, int regedit_id)
        {
            try
            {
                if (b_init || !GlobalVariables.High_SpeedMode)
                {
                    string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "CAM" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\AI\\";
                    string FileName = "train_parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {
                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("train_path") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].train_path = Convert.ToString(root_xele.Element("train_path").Value);
                        if (root_xele.Element("train_mark_path") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].train_mark_path = Convert.ToString(root_xele.Element("train_mark_path").Value);
                        if (root_xele.Element("img_width") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_width = Convert.ToInt32(root_xele.Element("img_width").Value);
                        if (root_xele.Element("img_height") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_height = Convert.ToInt32(root_xele.Element("img_height").Value);
                        if (root_xele.Element("img_channel") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_channel = Convert.ToInt32(root_xele.Element("img_channel").Value);
                        if (root_xele.Element("batch_size") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].batch_size = Convert.ToInt32(root_xele.Element("batch_size").Value);
                        if (root_xele.Element("NumTrainSteps") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].NumTrainSteps = Convert.ToInt32(root_xele.Element("NumTrainSteps").Value);
                        if (root_xele.Element("learn_rate") != null) Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].learn_rate = Convert.ToDouble(root_xele.Element("learn_rate").Value);

                    }
                }

                local_ai_train_parameter[camera].train_path = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].train_path;
                local_ai_train_parameter[camera].train_mark_path = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].train_mark_path;
                local_ai_train_parameter[camera].img_width = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_width;
                local_ai_train_parameter[camera].img_height = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_height;
                local_ai_train_parameter[camera].img_channel = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].img_channel;
                local_ai_train_parameter[camera].batch_size = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].batch_size;
                local_ai_train_parameter[camera].NumTrainSteps = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].NumTrainSteps;
                local_ai_train_parameter[camera].learn_rate = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit_id].learn_rate;
            }
            catch (Exception)
            {

            }
        }

        public void save_ai_area_table(DataGridView DataGrid_handle, int camera, int regedit, int WinNO)
        {
            try
            {
                AI_AREA_LIMIT limit = new AI_AREA_LIMIT();

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";

                ai_area_select[camera, WinNO].Clear();

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                for (int i = 0; i < DataGrid_handle.Rows.Count; i++)
                {

                    XElement root_row = new XElement("row" + i.ToString());

                    for (int j = 0; j < 2; j++)
                    {
                        XElement root_column = new XElement("column" + j.ToString(), DataGrid_handle.Rows[i].Cells[j].Value.ToString());
                        root_row.Add(root_column);

                        if (j == 0) limit.name = DataGrid_handle.Rows[i].Cells[j].Value.ToString();
                        else
                        {
                            if (DataGrid_handle.Rows[i].Cells[j].Value.ToString() != "") limit.area_select = Convert.ToInt32(DataGrid_handle.Rows[i].Cells[j].Value.ToString());
                            else limit.area_select = 0;
                        }

                    }

                    ai_area_select[camera, WinNO].Add(limit);
                    root_xel.Add(root_row);
                }

                XDoc.Add(root_xel);

                string FileName = "ai_limit.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception ex)
            {

            }
        }

        public void read_ai_area_table(ref DataGridView DataGrid_handle, int camera, int regedit, int WinNO)
        {
            try
            {
                DataGrid_handle.Rows.Clear();
                for (int i = 0; i < 50; i++) DataGrid_handle.Rows.Add("", "");

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";
                string FileName = "ai_limit.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    ai_area_select[camera, WinNO].Clear();

                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    int count_row = root_xele.Elements().Count();
                    int count_column = 0;
                    for (int i = 0; i < count_row; i++)
                    {
                        AI_AREA_LIMIT limit = new AI_AREA_LIMIT();
                        var node_rows = root_xele.Element("row" + i.ToString());

                        count_column = node_rows.Elements().Count();

                        for (int j = 0; j < count_column; j++)
                        {
                            var node_columns = node_rows.Element("column" + j.ToString());

                            DataGrid_handle.Rows[i].Cells[j].Value = node_columns.Value.ToString();

                            if (j == 0) limit.name = node_columns.Value.ToString();
                            else
                            {
                                if (node_columns.Value.ToString() == "") limit.area_select = 0;
                                else limit.area_select = Convert.ToInt32(node_columns.Value.ToString());
                            }


                        }

                        ai_area_select[camera, WinNO].Add(limit);

                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public void get_area_table(int camera, int regedit, int WinNO)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\" + WinNO.ToString() + "\\";
                string FileName = "ai_limit.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    ai_area_select[camera, WinNO].Clear();

                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    int count_row = root_xele.Elements().Count();
                    int count_column = 0;
                    for (int i = 0; i < count_row; i++)
                    {
                        AI_AREA_LIMIT limit = new AI_AREA_LIMIT();
                        var node_rows = root_xele.Element("row" + i.ToString());

                        count_column = node_rows.Elements().Count();

                        for (int j = 0; j < count_column; j++)
                        {
                            var node_columns = node_rows.Element("column" + j.ToString());

                            if (j == 0) limit.name = node_columns.Value.ToString();
                            else
                            {
                                if (node_columns.Value.ToString() == "") limit.area_select = 0;
                                else limit.area_select = Convert.ToInt32(node_columns.Value.ToString());
                            }


                        }

                        ai_area_select[camera, WinNO].Add(limit);

                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public bool read_train_mk_img(ref HObject image, string label_name, string img_name, int camera, int regedit)
        {
            bool exist = false;
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\" + label_name + "\\";
                if (FileOP.FileExist(FilePath, img_name))
                {
                    image.Dispose();
                    HOperatorSet.ReadImage(out image, FilePath + img_name);
                    exist = true;
                }
            }
            catch (Exception)
            {


            }

            return exist;
        }

        public int get_area_limit(string ng_name, int camera, int WinNO)
        {
            int area = 200;

            try
            {
                for (int i = 0; i < ai_area_select[camera, WinNO].Count; i++)
                {
                    if (ng_name == ai_area_select[camera, WinNO][i].name)
                    {
                        area = ai_area_select[camera, WinNO][i].area_select;
                        break;
                    }
                }
            }
            catch (Exception)
            {


            }

            return area;
        }
        public List<string> get_ai_image_list(string label_name, int camera, int regedit)
        {
            List<string> label_list = new List<string>();

            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";

                //筛选文件名加载到列表中去
                FileOP.SearchFile(FilePath, ref label_list, "*.png", true);

            }
            catch (Exception)
            {


            }

            return label_list;
        }


        public List<string> get_ai_image_list_bmp(string label_name, int camera, int regedit)
        {
            List<string> label_list = new List<string>();

            HObject image;
            HOperatorSet.GenEmptyObj(out image);

            try
            {
                string FileNameWithoutExtension = "";
                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";

                //筛选文件名加载到列表中去
                FileOP.SearchFile(FilePath, ref label_list, "*.bmp|*.jpeg", true);

                for (int i = 0; i < label_list.Count; i++)
                {
                    FileNameWithoutExtension = label_list[i].Substring(0, label_list[i].IndexOf("."));

                    image.Dispose();
                    HOperatorSet.ReadImage(out image, FilePath + label_list[i]);

                    HOperatorSet.WriteImage(image, "png", 0, FilePath + FileNameWithoutExtension + ".png");

                    FileOP.DeleteFile(FilePath, label_list[i]);

                }

            }
            catch (Exception)
            {


            }

            return label_list;
        }

        public List<string> get_ai_label(int camera, int regedit)
        {
            List<string> label_list = new List<string>();

            try
            {
                HTuple hv_ClassNames;

                HOperatorSet.GetDlModelParam(DLModelHandle[camera], "class_names", out hv_ClassNames);

                hv_ClassNames = hv_ClassNames.TupleRemove(0);

                if (hv_ClassNames.Length > 1)
                {
                    for (int i = 0; i < hv_ClassNames.Length; i++)
                    {
                        label_list.Add(hv_ClassNames[i]);
                    }

                }

            }
            catch (Exception)
            {


            }

            return label_list;
        }

        public bool create_mark_img(HObject img, HObject ROI, int camera, int regedit, string label_name, string img_name, int label_index)
        {
            try
            {
                HObject img_results, img_results2, region, gray_img;
                string FileNameWithoutExtension;

                HOperatorSet.GenEmptyObj(out img_results);
                HOperatorSet.GenEmptyObj(out img_results2);
                HOperatorSet.GenEmptyObj(out region);
                HOperatorSet.GenEmptyObj(out gray_img);

                //FileNameWithoutExtension = img_name.Substring(0, img_name.IndexOf("."));

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\" + label_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                region.Dispose(); img_results.Dispose(); img_results2.Dispose();

                gray_img.Dispose();
                if (local_ai_train_parameter[camera].img_channel == 3)
                {
                    //是彩色图像
                    HOperatorSet.Rgb1ToGray(img, out gray_img);
                }
                else
                {
                    HOperatorSet.CopyObj(img, out gray_img, 1, -1);
                }

                HOperatorSet.Threshold(gray_img, out region, 0, 255);
                HOperatorSet.PaintRegion(region, gray_img, out img_results, 0, "fill");
                HOperatorSet.PaintRegion(ROI, img_results, out img_results2, label_index, "fill");

                HOperatorSet.WriteImage(img_results2, "png best", 0, FilePath + img_name);

                region.Dispose(); img_results.Dispose(); img_results2.Dispose();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool query_label_img_exist(string label_name, string img_name, int camera, int regedit)
        {
            bool exist = false;

            string CamName = "Cam" + (camera + 1).ToString();
            string pro_name = GlobalVariables.global_input_varible.program_name;
            string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\" + label_name + "\\";

            if (FileOP.FileExist(FilePath, img_name)) exist = true;

            return exist;

        }

        public bool create_mark_ok(HObject img, int camera, int regedit, string label_name, string img_name)
        {
            try
            {
                HObject img_results, region, gray_img;

                HOperatorSet.GenEmptyObj(out img_results);
                HOperatorSet.GenEmptyObj(out region);
                HOperatorSet.GenEmptyObj(out gray_img);

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\" + label_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                gray_img.Dispose();
                if (local_ai_train_parameter[camera].img_channel == 3)
                {
                    //是彩色图像
                    HOperatorSet.Rgb1ToGray(img, out gray_img);
                }
                else
                {
                    HOperatorSet.CopyObj(img, out gray_img, 1, -1);
                }

                region.Dispose(); img_results.Dispose();
                HOperatorSet.Threshold(gray_img, out region, 0, 255);
                HOperatorSet.PaintRegion(region, gray_img, out img_results, 0, "fill");

                HOperatorSet.WriteImage(img_results, "png", 0, FilePath + img_name);

                region.Dispose(); img_results.Dispose();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool read_train_img(ref HObject image, string label_name, string img_name, int camera, int regedit)
        {
            bool exist = false;
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";

                if (FileOP.FileExist(FilePath, img_name))
                {
                    image.Dispose();
                    HOperatorSet.ReadImage(out image, FilePath + img_name);

                    exist = true;
                }
            }
            catch (Exception)
            {


            }

            return exist;
        }

        public List<string> rename_ai_image_list(int camera, int regedit)
        {
            List<string> label_list = new List<string>();
            List<string> ng_folder_list = new List<string>();

            try
            {
                new_img_name_count = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\";
                string FilePath_mark = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\";

                FileOP.GetFolderName(FilePath, ref ng_folder_list);
                if (ng_folder_list.IndexOf("OK") != -1) ng_folder_list.Remove("OK");

                //先排序OK文件夹的
                re_name(camera, regedit, "OK");

                for (int i = 0; i < ng_folder_list.Count; i++)
                {
                    re_name(camera, regedit, ng_folder_list[i]);
                }


            }
            catch (Exception ex)
            {

            }

            return label_list;
        }

        private void re_name(int camera, int regedit, string label_name)
        {
            try
            {
                Random random = new Random();
                List<string> label_list = new List<string>();
                string old_name, new_name, latter, latter2, FileNameWithoutExtension;

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";
                string FilePath_mark = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\" + label_name + "\\";

                //筛选文件名加载到列表中去
                FileOP.SearchFile(FilePath, ref label_list, "*.png", true);

                for (int i = 0; i < label_list.Count; i++)
                {
                    new_img_name_count++;

                    FileNameWithoutExtension = label_list[i].Substring(0, label_list[i].IndexOf("."));

                    latter = ((char)random.Next(65, 91)).ToString();
                    latter2 = ((char)random.Next(65, 91)).ToString();

                    old_name = FilePath + label_list[i];
                    new_name = FilePath + new_img_name_count.ToString() + "_" + latter + latter2 + ".png";
                    File.Move(old_name, new_name);

                    //重命名ROI
                    old_name = FilePath + FileNameWithoutExtension + "_roi.reg";
                    new_name = FilePath + new_img_name_count.ToString() + "_" + latter + latter2 + "_roi.reg";
                    if (FileOP.FileExist(FilePath, FileNameWithoutExtension + "_roi.reg"))
                    {
                        File.Move(old_name, new_name);
                    }

                    //重命名标签图
                    old_name = FilePath_mark + label_list[i];
                    new_name = FilePath_mark + new_img_name_count.ToString() + "_" + latter + latter2 + ".png";
                    if (FileOP.FileExist(FilePath_mark, FileNameWithoutExtension + ".png"))
                    {
                        File.Move(old_name, new_name);
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        private void display_win_imformation(HTuple WindowHandle, string win_data)
        {
            try
            {
                if (win_data != "")
                {
                    HOperatorSet.SetColor(WindowHandle, "red");
                    //HOperatorSet.SetTposition(WindowHandle, disp_y, disp_x);
                    HOperatorSet.WriteString(WindowHandle, win_data);
                    HOperatorSet.NewLine(WindowHandle);
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool save_train_roi(HObject ROI, int camera, int regedit, string label_name, string img_name)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = img_name + "_roi.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool read_train_roi(ref HObject ROI, string label_name, string img_name, int camera, int regedit)
        {
            bool exist = false;

            try
            {
                HOperatorSet.GenEmptyObj(out ROI);

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";
                string FileName = img_name + "_roi.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {

                    HOperatorSet.ReadRegion(out ROI, FilePath + FileName);

                    exist = true;
                }
            }
            catch (Exception)
            {

            }
            return exist;
        }

        public void delete_train_img(string label_name, string img_name, int camera, int regedit)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";
                string FileName = img_name;
                if (FileOP.FileExist(FilePath, FileName))
                {
                    FileOP.DeleteFile(FilePath, FileName);

                }

            }
            catch (Exception)
            {

            }
        }
        public void delete_train_mark_img(int camera, string label_name)
        {
            try
            {

                string CamName = "相机" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\" + label_name + "\\";

                if (FileOP.FolderExist(FilePath))
                {
                    FileOP.DeleteFolder(FilePath);

                }

            }
            catch (Exception)
            {

            }
        }
        public void delete_train_roi(string label_name, string img_name, int camera, int regedit)
        {
            try
            {
                bool exist = false;
                string CamName = "相机" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\" + label_name + "\\";
                string FileName = img_name.Substring(0, img_name.IndexOf(".")) + "_roi.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    FileOP.DeleteFile(FilePath, FileName);

                    exist = true;

                }

                if (exist)
                {
                    //同时删除标注文件
                    FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\" + label_name + "\\";
                    FileName = img_name;
                    if (FileOP.FileExist(FilePath, FileName)) FileOP.DeleteFile(FilePath, FileName);
                }

            }
            catch (Exception)
            {

            }
        }

        public void add_log(string log, ref ListView list_view)
        {
            try
            {
                DateTime ts = DateTime.Now;
                string current_data = ts.ToString("yyyy-MM-dd");
                string current_time = ts.ToString("HH:mm:ss");
                list_view.Items.Add(current_data + "," + current_time + ":  " + log);
                list_view.Items[list_view.Items.Count - 1].Selected = true;

                list_view.TopItem = list_view.Items[list_view.Items.Count - 1];
            }
            catch (Exception)
            {

            }
        }

        public bool get_image_sub_dirs(ref HTuple hv_ImageSubDirs, int camera)
        {

            bool flag = true;

            List<string> list = new List<string>();

            string CamName = "Cam" + (camera + 1).ToString();
            string pro_name = GlobalVariables.global_input_varible.program_name;
            string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\";

            FileOP.GetWindowName(FilePath, ref list);
            if (list.Count == 0) return false;

            hv_ImageSubDirs.Dispose();
            hv_ImageSubDirs = new HTuple();
            for (int i = 0; i < list.Count; i++) hv_ImageSubDirs[i] = list[i];

            return flag;

        }

        public bool get_image_label_sub_dirs(ref HTuple hv_LabelImageSubDirs, int camera)
        {

            bool flag = true;

            List<string> list = new List<string>();
            string CamName = "Cam" + (camera + 1).ToString();
            string pro_name = GlobalVariables.global_input_varible.program_name;
            string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\";

            FileOP.GetWindowName(FilePath, ref list);
            if (list.Count == 0) return false;

            hv_LabelImageSubDirs.Dispose();
            hv_LabelImageSubDirs = new HTuple();
            for (int i = 0; i < list.Count; i++) hv_LabelImageSubDirs[i] = list[i];

            return flag;

        }


        public bool get_segmenta_class(ref HTuple hv_ClassNames, ref HTuple hv_ClassIDs, int camera)
        {
            bool flag = true;

            try
            {
                //获取
                List<string> list = new List<string>();

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\";

                FileOP.GetWindowName(FilePath, ref list);
                if (list.Count == 0) return false;

                hv_ClassNames = new HTuple(); hv_ClassIDs = new HTuple();

                //首先赋值OK
                hv_ClassIDs[0] = 0;
                hv_ClassNames[0] = "OK";
                list.RemoveAll(name => name == "OK");
                for (int i = 0; i < list.Count; i++)
                {
                    hv_ClassIDs[i + 1] = i + 1;
                    hv_ClassNames[i + 1] = list[i];
                }
            }
            catch (Exception)
            {
                flag = false;
            }

            return flag;
        }

        public bool get_comparison(int camera)
        {
            bool flag = true;

            try
            {
                //获取
                List<string> list = new List<string>();
                List<string> file_list = new List<string>();

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\";
                string FilePath_mark = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\";

                FileOP.GetWindowName(FilePath, ref list);
                if (list.Count == 0) return false;

                for (int i = 0; i < list.Count; i++)
                {
                    //获取所有文件
                    FileOP.SearchFile(FilePath + list[i] + "\\", ref file_list, "*.png", true);

                    for (int j = 0; j < file_list.Count; j++)
                    {
                        //检索标签图中是否存在
                        if (!FileOP.FileExist(FilePath_mark + list[i] + "\\", file_list[j]))
                        {
                            return false;

                        }

                    }
                }

            }
            catch (Exception)
            {
                flag = false;
            }

            return flag;
        }

        private HTuple read_DLModelHandle(int camera)
        {
            HTuple handle = new HTuple();

            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\";
                string FileName = "dl.hdl";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadDlModel(FilePath + FileName, out handle);

                    return handle;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void create_augmentationparameter(ref HTuple hv_GenParamName, ref HTuple hv_GenParamValue)
        {
            try
            {
                HTuple hv_AugmentationParam = new HTuple();

                hv_GenParamName = new HTuple();
                hv_GenParamValue = new HTuple();

                hv_GenParamName.Dispose();
                hv_GenParamName = new HTuple();
                hv_GenParamValue.Dispose();
                hv_GenParamValue = new HTuple();


                hv_AugmentationParam.Dispose();
                HOperatorSet.CreateDict(out hv_AugmentationParam);

                //The absolute brightness change can vary in the range [-value, +value].
                HOperatorSet.SetDictTuple(hv_AugmentationParam, "brightness_variation", 20);
                //The absolute brightness peak of a randomly positioned spot can vary in the range [-value, +value].
                HOperatorSet.SetDictTuple(hv_AugmentationParam, "brightness_variation_spot", 20);
                //Contrast variation can be enabled by setting a value larger than zero, for example 0.2.
                HOperatorSet.SetDictTuple(hv_AugmentationParam, "contrast_variation", 0.2);
                //Fraction of image length and width that remains after cropping (in %).
                //HOperatorSet.SetDictTuple(hv_AugmentationParam, "crop_percentage", "off");
                //Image length and width that remains after cropping (in pixel).
                //HOperatorSet.SetDictTuple(hv_AugmentationParam, "crop_pixel", "off");
                //Allowed mirroring types are coded by 'r' (row), 'c' (column).
                //HOperatorSet.SetDictTuple(hv_AugmentationParam, "mirror", "off");
                //In case of a ocr_recognition model:
                //Maximum amount of pixels that can be removed from the image borders: [x,y] => x:left,right and y:top,bottom.
                //HOperatorSet.SetDictTuple(hv_AugmentationParam, "remove_pixel", (new HTuple(0)).TupleConcat(0));
                //Step size for possible rotations.
                //This parameter and augmentation method is independent from the 'rotate_range' parameter.
                //HOperatorSet.SetDictTuple(hv_AugmentationParam, "rotate", 10);
                //Step range for rotations with step size 1.
                //This parameter and augmentation method is independent from the 'rotate' parameter.
                //HOperatorSet.SetDictTuple(hv_AugmentationParam, "rotate_range", 10);
                //Saturation variation can be enabled by setting a value larger than zero, for example 0.2.
                HOperatorSet.SetDictTuple(hv_AugmentationParam, "saturation_variation", 0.2);
                //
                //Other settings:
                //
                //The percentage of the images that are to be augmented.
                HOperatorSet.SetDictTuple(hv_AugmentationParam, "augmentation_percentage", 50);
                //In case of a detection model of instance_type 'rectangle2': Use directions of instances within bounding boxes.
                HOperatorSet.SetDictTuple(hv_AugmentationParam, "ignore_direction", 0);
                //In case of a detection model of instance_type 'rectangle2': Class IDs without orientation.
                //These are the IDs of the classes, for whose instances the orientation is not to be considered.
                HOperatorSet.SetDictTuple(hv_AugmentationParam, "class_ids_no_orientation", new HTuple());

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HTuple ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat("augment");
                    hv_GenParamName.Dispose();
                    hv_GenParamName = ExpTmpLocalVar_GenParamName;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HTuple ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(hv_AugmentationParam);
                    hv_GenParamValue.Dispose();
                    hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
                }
            }
            catch (Exception)
            {

            }
        }

        private bool read_preprocess_param(ref HTuple DLParameterHandle, int camera)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\";
                string FileName = "dl_dl_preprocess_params.hdict";
                if (FileOP.FileExist(FilePath, FileName))
                {

                    HOperatorSet.ReadDict(FilePath + FileName, new HTuple(), new HTuple(), out DLParameterHandle);

                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception)
            {
                return false;

            }
        }

        /**************************************训练********************************************************************************************************/
        //获取随机种子
        private int get_seed()
        {
            try
            {
                HTuple hv_second = null;
                HOperatorSet.CountSeconds(out hv_second);

                return Convert.ToInt32((hv_second * 1000).ToDArr()[0]);
            }
            catch (Exception)
            {
                return 42;
            }
        }
        public bool ai_train_segmenta(HTuple WindowHandle, int camera, ref ListView listView_log)
        {
            try
            {
                int learn_ratio = 1;
                b_train_busy = true;
                bool b_reset = true;

                HTuple hv_ImageSubDirs = new HTuple(); HTuple hv_LabelImageSubDirs = new HTuple();

                if (!get_image_sub_dirs(ref hv_ImageSubDirs, camera) || !get_image_label_sub_dirs(ref hv_LabelImageSubDirs, camera))
                {
                    MessageBox.Show("AI图片目录不存在");
                    b_train_busy = false;
                    return false;
                }
                HTuple hv_ClassNames = new HTuple(); HTuple hv_ClassIDs = new HTuple();
                if (!get_segmenta_class(ref hv_ClassNames, ref hv_ClassIDs, camera))
                {
                    MessageBox.Show("AI缺陷分类目录不存在");
                    b_train_busy = false;
                    return false;
                }

                //检查AI原始图片和AI标签图片是否都是一一对应上的
                if (!get_comparison(camera))
                {
                    MessageBox.Show("原始图与训练图对应不上");
                    b_train_busy = false;
                    return false;
                }

                HTuple hv_DLDataset = new HTuple(); HTuple hv_PreprocessSettings = new HTuple();
                HTuple hv_DLPreprocessParam = new HTuple(); HTuple hv_DLDatasetFileName = new HTuple();
                HTuple hv_OutputDir = new HTuple(); HTuple hv_DLModelHandle = new HTuple();
                HTuple hv_DLDeviceHandles = new HTuple(); HTuple hv_DLDevice = new HTuple();
                HTuple hv_DLDeviceType = new HTuple(); HTuple hv_NumThreadsTraining = new HTuple();
                HTuple hv_TrainResults = new HTuple(); HTuple hv_TrainParam = new HTuple();
                HTuple hv_TrainInfos = new HTuple(); HTuple hv_EvaluationInfos = new HTuple();
                HTuple hv_GenParamName = new HTuple(); HTuple hv_GenParamValue = new HTuple();

                string CamName = "Cam" + (camera + 1).ToString();
                string pro_name = GlobalVariables.global_input_varible.program_name;
                string FilePath = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\";
                hv_ImageSubDirs = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\原始图\\";
                hv_LabelImageSubDirs = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\标签图\\";
                hv_OutputDir = local_ai_train_parameter[camera].train_path + "\\" + pro_name + "\\" + CamName + "\\segment_defects_data\\";
                if (!FileOP.FolderExist(hv_OutputDir)) FileOP.CreateFolder(hv_OutputDir);

                //HOperatorSet.SetSystem("seed_rand", get_seed());

                //***   1.) PREPARE   ***
                add_log("准备预处理", ref listView_log);
                hv_DLDataset.Dispose();
                read_dl_dataset_segmentation(hv_ImageSubDirs, hv_LabelImageSubDirs, hv_ClassNames, hv_ClassIDs, new HTuple(), new HTuple(), new HTuple(), out hv_DLDataset);
                add_log("读取数据集合", ref listView_log);
                split_dl_dataset(hv_DLDataset, 70, 14, new HTuple());
                add_log("分割数据集合", ref listView_log);

                //Here, existing preprocessed data will be overwritten if necessary.
                hv_PreprocessSettings.Dispose();
                HOperatorSet.CreateDict(out hv_PreprocessSettings);
                HOperatorSet.SetDictTuple(hv_PreprocessSettings, "overwrite_files", "auto");
                hv_DLPreprocessParam.Dispose();

                add_log("数据预处理", ref listView_log);

                if (AI_Measure.GetInstance.b_train_reset)
                {
                    learn_ratio = 1;
                    create_dl_preprocess_param("segmentation", local_ai_train_parameter[camera].img_width, local_ai_train_parameter[camera].img_height, local_ai_train_parameter[camera].img_channel, -127, 128, "none", "full_domain", new HTuple(), new HTuple(), new HTuple(), new HTuple(), out hv_DLPreprocessParam);
                    hv_DLDatasetFileName.Dispose();
                    preprocess_dl_dataset(hv_DLDataset, hv_OutputDir, hv_DLPreprocessParam, hv_PreprocessSettings, out hv_DLDatasetFileName);
                    HOperatorSet.WriteDict(hv_DLPreprocessParam, FilePath + "dl_dl_preprocess_params.hdict", new HTuple(), new HTuple());
                }
                else
                {
                    if (read_preprocess_param(ref hv_DLPreprocessParam, camera))
                    {
                        preprocess_dl_dataset(hv_DLDataset, hv_OutputDir, hv_DLPreprocessParam, hv_PreprocessSettings, out hv_DLDatasetFileName);
                        HOperatorSet.WriteDict(hv_DLPreprocessParam, FilePath + "dl_dl_preprocess_params.hdict", new HTuple(), new HTuple());

                        learn_ratio = 10;  //后面的追加训练需要降低学习率
                    }
                    else
                    {
                        learn_ratio = 1;
                        create_dl_preprocess_param("segmentation", local_ai_train_parameter[camera].img_width, local_ai_train_parameter[camera].img_height, local_ai_train_parameter[camera].img_channel, -127, 128, "none", "full_domain", new HTuple(), new HTuple(), new HTuple(), new HTuple(), out hv_DLPreprocessParam);
                        hv_DLDatasetFileName.Dispose();
                        preprocess_dl_dataset(hv_DLDataset, hv_OutputDir, hv_DLPreprocessParam, hv_PreprocessSettings, out hv_DLDatasetFileName);
                        HOperatorSet.WriteDict(hv_DLPreprocessParam, FilePath + "dl_dl_preprocess_params.hdict", new HTuple(), new HTuple());
                    }
                }

                add_log("写入预处理结果", ref listView_log);

                //***   2.) TRAIN   ***
                add_log("读取预模型", ref listView_log);

                hv_DLModelHandle.Dispose();
                hv_DLModelHandle = read_DLModelHandle(camera);
                if (hv_DLModelHandle == null)
                    HOperatorSet.ReadDlModel("pretrained_dl_segmentation_compact.hdl"/*"pretrained_dl_segmentation_enhanced.hdl"*/, out hv_DLModelHandle);

                set_dl_model_param_based_on_preprocessing(hv_DLModelHandle, hv_DLPreprocessParam, hv_ClassIDs);
                HOperatorSet.SetDlModelParam(hv_DLModelHandle, "class_names", hv_ClassNames);

                add_log("设置训练参数", ref listView_log);

                hv_DLDeviceHandles.Dispose();
                HOperatorSet.QueryAvailableDlDevices((new HTuple("runtime")).TupleConcat("runtime"), (new HTuple("gpu")).TupleConcat("cpu"), out hv_DLDeviceHandles);
                if ((int)(new HTuple((new HTuple(hv_DLDeviceHandles.TupleLength())).TupleEqual(0))) != 0)
                {
                    throw new HalconException("No supported device found to continue this example.");
                }

                //Due to the filter used in query_available_dl_devices, the first device is a GPU, if available.
                hv_DLDevice.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_DLDevice = hv_DLDeviceHandles.TupleSelect(0);
                }

                hv_DLDeviceType.Dispose();
                HOperatorSet.GetDlDeviceParam(hv_DLDevice, "type", out hv_DLDeviceType);
                if ((int)(new HTuple(hv_DLDeviceType.TupleEqual("cpu"))) != 0)
                {
                    //The number of used threads may have an impact
                    //on the training duration.
                    hv_NumThreadsTraining.Dispose();
                    hv_NumThreadsTraining = 4;
                    HOperatorSet.SetSystem("thread_num", hv_NumThreadsTraining);
                }
                if ((int)(new HTuple(hv_DLDeviceType.TupleEqual("gpu"))) != 0)
                {
                    set_dl_model_param_max_gpu_batch_size(hv_DLModelHandle, local_ai_train_parameter[camera].batch_size);
                }

                HOperatorSet.SetDlModelParam(hv_DLModelHandle, "learning_rate", local_ai_train_parameter[camera].learn_rate / learn_ratio);
                HOperatorSet.SetDlModelParam(hv_DLModelHandle, "device", hv_DLDevice);

                add_log("开始训练", ref listView_log);

                //创建预处理集合
                create_augmentationparameter(ref hv_GenParamName, ref hv_GenParamValue);

                hv_TrainParam.Dispose();
                create_dl_train_param(hv_DLModelHandle, local_ai_train_parameter[camera].NumTrainSteps, 1, "true", 0, new HTuple(), new HTuple(), out hv_TrainParam);

                //The training and thus the call of train_dl_model_batch ()
                hv_TrainResults.Dispose(); hv_TrainInfos.Dispose(); hv_EvaluationInfos.Dispose();

                train_dl_model(WindowHandle, hv_DLDataset, hv_DLModelHandle, hv_TrainParam, 0, out hv_TrainResults, out hv_TrainInfos, out hv_EvaluationInfos, ref listView_log);

                //Read the best model, which is written to file by train_dl_model.
                hv_DLModelHandle.Dispose();
                HOperatorSet.ReadDlModel("model_best.hdl", out hv_DLModelHandle);

                //****3.) EVALUATE***

                HOperatorSet.SetDlModelParam(hv_DLModelHandle, "optimize_for_inference", "true");
                HOperatorSet.SetDlModelParam(hv_DLModelHandle, "batch_size", 1);

                //Save the model in this optimized state.
                HOperatorSet.WriteDlModel(hv_DLModelHandle, FilePath + "dl.hdl");

                //重新更新AI模型  //赋值到变量里面去
                init_ai_data(camera);

                b_train_busy = false;

                add_log("训练结束", ref listView_log);


                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                b_train_busy = false;
                return false;
            }

        }

        public bool run_ai_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, int camera, int regedit, bool runmode, bool thread_running)
        {
            bool Areaflag = true;
            try
            {
                List<string> Winlist = new List<string>();

                AI_PARAMETER parameter = new AI_PARAMETER();
                AI_TRAIN train_parameter = new AI_TRAIN();
                AI_SAVE_IMAGE ai_save_parameter = new AI_SAVE_IMAGE();

                int WinNO = 0;
                HObject ROI, roi_rect, affine_roi, reduce_img, crop_img, affine_img;
                HTuple hom2d, hom2d2, area, row, column;

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_windowhandle != null);

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out roi_rect);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out crop_img);
                HOperatorSet.GenEmptyObj(out reduce_img);
                HOperatorSet.GenEmptyObj(out affine_img);
                HOperatorSet.GenEmptyObj(out ai_save_parameter.image);

                clear_empty_material_flag(camera);

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\AI\\";
                FileOP.GetWindowName(FilePath, ref Winlist);

                if (Winlist.Count > 0)
                {
                    HOperatorSet.SetLineWidth(WindowHandle, 1);
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetColor(WindowHandle, "green");
                    if (b_save_identification)
                    {
                        HOperatorSet.SetLineWidth(dump_windowhandle, 1);
                        HOperatorSet.SetDraw(dump_windowhandle, "margin");
                        HOperatorSet.SetColor(dump_windowhandle, "green");

                    }
                }

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    if (ReadROI(ref ROI, WindowHandle, 0, camera, regedit, WinNO, false))
                    {
                        read_parameter(0, camera, regedit, WinNO);

                        parameter = local_ai_parameter[camera];
                        train_parameter = local_ai_train_parameter[camera];

                        if (parameter.ai_apply == 0)
                        {
                            ROI.Dispose();
                            affine_roi.Dispose();
                            crop_img.Dispose();
                            reduce_img.Dispose();

                            return true;
                        }

                        //跟踪定位
                        affine_roi.Dispose();

                        if (runmode)
                        {
                            if (parameter.coordinate > 0)
                            {
                                hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);
                                //hom2d2 = TemplateMatch.GetInstance.get_match_hom2d_nagation(camera, parameter.coordinate - 1);

                                if (hom2d != null)
                                {
                                    HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");

                                    //HOperatorSet.AffineTransImage(run_image[parameter.color_img_memery], out affine_img, hom2d2, "weighted", "false");

                                }
                                else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                            }
                            else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                        }
                        else
                        {
                            HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                        }

                        HOperatorSet.AreaCenter(affine_roi, out area, out row, out column);
                        if (area.Length == 0)
                        {
                            affine_roi.Dispose();
                            reduce_img.Dispose();

                            return false;
                        }

                        //保存图片
                        reduce_img.Dispose(); crop_img.Dispose();
                        HOperatorSet.ReduceDomain(run_image[parameter.color_img_memery], affine_roi, out reduce_img);  //原来的
                        //HOperatorSet.ReduceDomain(affine_img, ROI, out reduce_img);
                        HOperatorSet.CropDomain(reduce_img, out crop_img);

                        //统一图片尺寸
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ZoomImageSize(crop_img, out ExpTmpOutVar_0, parameter.base_width, parameter.base_height, "constant");
                            crop_img.Dispose();
                            crop_img = ExpTmpOutVar_0;
                        }


                        //继续进行AI检测
                        if (!ai_run(crop_img, WindowHandle, dump_windowhandle, parameter, column.ToDArr()[0], row.ToDArr()[0], camera, regedit, WinNO, thread_running))
                        {
                            Areaflag = false;
                            HOperatorSet.SetColor(WindowHandle, "red");
                            if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");
                        }

                        //保存AI图片
                        if (parameter.save_ai_img == 1)
                        {
                            ai_save_parameter.image.Dispose();
                            HOperatorSet.CopyObj(crop_img, out ai_save_parameter.image, 1, -1);
                            ai_save_parameter.results = Areaflag;

                            img_data_ai[camera].Enqueue(ai_save_parameter);
                        }

                        HOperatorSet.SetDraw(WindowHandle, "margin");
                        HOperatorSet.DispObj(affine_roi, WindowHandle);

                        if (b_save_identification)
                        {
                            HOperatorSet.SetDraw(dump_windowhandle, "margin");
                            HOperatorSet.DispObj(affine_roi, dump_windowhandle);
                        }

                        affine_roi.Dispose();
                        reduce_img.Dispose();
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

                return false;
            }
        }


        public bool excute_ai(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, int camera, int regedit, int WinNO, bool runmode)
        {
            bool Areaflag = true;
            try
            {
                List<string> Winlist = new List<string>();

                AI_PARAMETER parameter = new AI_PARAMETER();
                AI_TRAIN train_parameter = new AI_TRAIN();
                AI_SAVE_IMAGE ai_save_parameter = new AI_SAVE_IMAGE();

                HObject ROI, roi_rect, affine_roi, reduce_img, crop_img;
                HTuple hom2d, area, row, column;

                bool b_save_identification = (auto_run.GetInstance.b_save_identification_apply && dump_windowhandle != null);

                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out roi_rect);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out crop_img);
                HOperatorSet.GenEmptyObj(out reduce_img);
                HOperatorSet.GenEmptyObj(out ai_save_parameter.image);

                clear_empty_material_flag(camera);

                HOperatorSet.SetLineWidth(WindowHandle, 1);
                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetColor(WindowHandle, "green");
                if (b_save_identification)
                {
                    HOperatorSet.SetLineWidth(dump_windowhandle, 1);
                    HOperatorSet.SetDraw(dump_windowhandle, "margin");
                    HOperatorSet.SetColor(dump_windowhandle, "green");

                }

                if (ReadROI(ref ROI, WindowHandle, 0, camera, regedit, WinNO, false))
                {
                    read_parameter(0, camera, regedit, WinNO);

                    parameter = local_ai_parameter[camera];
                    train_parameter = local_ai_train_parameter[camera];

                    if (parameter.ai_apply == 0)
                    {
                        ROI.Dispose();
                        affine_roi.Dispose();
                        crop_img.Dispose();
                        reduce_img.Dispose();

                        return true;
                    }

                    //跟踪定位
                    affine_roi.Dispose();

                    if (runmode)
                    {
                        if (parameter.coordinate > 0)
                        {
                            hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);
                            if (hom2d != null) HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                            else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                        }
                        else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                    }
                    else
                    {
                        HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                    }

                    HOperatorSet.AreaCenter(affine_roi, out area, out row, out column);
                    if (area.Length == 0)
                    {
                        affine_roi.Dispose();
                        reduce_img.Dispose();

                        return false;
                    }

                    //保存图片
                    reduce_img.Dispose(); crop_img.Dispose();
                    HOperatorSet.ReduceDomain(run_image[0], affine_roi, out reduce_img);
                    HOperatorSet.CropDomain(reduce_img, out crop_img);

                    //统一图片尺寸
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ZoomImageSize(crop_img, out ExpTmpOutVar_0, parameter.base_width, parameter.base_height, "constant");
                        crop_img.Dispose();
                        crop_img = ExpTmpOutVar_0;
                    }

                    //继续进行AI检测
                    if (!ai_run(crop_img, WindowHandle, dump_windowhandle, parameter, column.ToDArr()[0], row.ToDArr()[0], camera, regedit, WinNO, runmode))
                    {
                        Areaflag = false;
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");
                    }

                    //保存AI图片
                    if (parameter.save_ai_img == 1 && runmode)
                    {
                        ai_save_parameter.image.Dispose();
                        HOperatorSet.CopyObj(crop_img, out ai_save_parameter.image, 1, -1);
                        ai_save_parameter.results = Areaflag;

                        img_data_ai[camera].Enqueue(ai_save_parameter);
                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_windowhandle, "margin");
                        HOperatorSet.DispObj(affine_roi, dump_windowhandle);
                    }

                    affine_roi.Dispose();
                    reduce_img.Dispose();
                }




            }
            catch (System.Exception ex)
            {
                Areaflag = false;
            }

            if (Areaflag) return true;
            else
            {

                return false;
            }
        }


        //AI保存图片线程
        public async void img_save_ai_task()
        {
            AI_SAVE_IMAGE[] img_ai = new AI_SAVE_IMAGE[Memery_Operate.define_camera_no];

            for (int i = 0; i < Memery_Operate.define_camera_no; i++) HOperatorSet.GenEmptyObj(out img_ai[i].image);

            await Task.Run(() =>
            {
                while (!cancelTokenSource.IsCancellationRequested)
                {
                    for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                    {
                        if (img_data_ai[i].Count > 0)
                        {
                            img_ai[i] = img_data_ai[i].Dequeue();   //从队列中取出 
                            CameraOperate.GetInstance.save_ai_img(img_ai[i].image, img_ai[i].results, i);

                        }
                    }

                    Thread.Sleep(50);

                }
            });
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

        /**************************************推理********************************************************************************************************/

        private void analysis_region(ref HObject input_region, AI_PARAMETER parameter, int camera, int regedit, int WinNO, int ng_winno)
        {
            try
            {
                HObject roi_rect, affine_roi;
                HTuple hom2d;

                AI_PARAMETER_NG_TYPE ng_item_parameter = new AI_PARAMETER_NG_TYPE();

                HOperatorSet.GenEmptyObj(out roi_rect);
                HOperatorSet.GenEmptyObj(out affine_roi);

                read_parameter_ng_type(0, camera, regedit, WinNO, ng_winno);

                ng_item_parameter = local_ai_parameter_ng_type[camera];

                if (ng_item_parameter.ROI_apply == 1)
                {
                    ReadROI_NG_type(ref roi_rect, null, 0, camera, regedit, WinNO, ng_winno, false);

                    if (parameter.coordinate > 0)
                    {
                        hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);
                        if (hom2d != null) HOperatorSet.AffineTransRegion(roi_rect, out affine_roi, hom2d, "false");
                        else HOperatorSet.CopyObj(roi_rect, out affine_roi, 1, -1);
                    }
                    else HOperatorSet.CopyObj(roi_rect, out affine_roi, 1, -1);


                    HOperatorSet.Intersection(affine_roi, input_region, out input_region);

                    affine_roi.Dispose();

                }

                if (ng_item_parameter.open_area_apply == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningRectangle1(input_region, out ExpTmpOutVar_0, ng_item_parameter.open_area_width, ng_item_parameter.open_area_height);
                    input_region.Dispose();
                    input_region = ExpTmpOutVar_0;
                }
                if (ng_item_parameter.close_area_apply == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ClosingRectangle1(input_region, out ExpTmpOutVar_0, ng_item_parameter.close_area_width, ng_item_parameter.close_area_height);
                    input_region.Dispose();
                    input_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Connection(input_region, out ExpTmpOutVar_0);
                    input_region.Dispose();
                    input_region = ExpTmpOutVar_0;
                }
                if (ng_item_parameter.select_area_apply == 1)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.SelectShape(input_region, out ExpTmpOutVar_0, "area", "and", ng_item_parameter.select_area_min, ng_item_parameter.select_area_max);
                    input_region.Dispose();
                    input_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Union1(input_region, out ExpTmpOutVar_0);
                    input_region.Dispose();
                    input_region = ExpTmpOutVar_0;
                }
            }
            catch (Exception)
            {

            }
        }

        public bool ai_run(HObject image, HTuple WindowHandle, HTuple dump_windowhandle, AI_PARAMETER parameter, double center_x, double center_y, int camera, int regedit, int WinNO, bool auto_mode)
        {
            bool results = true;

            try
            {
                HObject region, select_region, ho_SegmentationImageResult;
                HTuple hv_DLSample = new HTuple(); HTuple hv_DLResult = new HTuple();
                HTuple hv_ClassIds = new HTuple(); HTuple hv_ClassNames = new HTuple();
                HTuple hv_DLResult_select = new HTuple(); HTuple hv_Areas = new HTuple();
                HTuple hv_parameter, hom2d, hv_area_select, hv_Area, hv_Row, hv_Column;
                HTuple model_width, model_height, new_width, new_height, Defect_Name, Defect_Area;

                bool b_save_identification = auto_run.GetInstance.b_save_identification_apply;

                HOperatorSet.GenEmptyObj(out region);
                HOperatorSet.GenEmptyObj(out ho_SegmentationImageResult);

                model_width = model_height = new_width = new_height = hom2d = 0;

                HTuple affine_hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);

                //获取AI不良分类信息
                hv_ClassIds.Dispose(); hv_ClassNames.Dispose();
                HOperatorSet.GetDlModelParam(DLModelHandle[camera], "class_ids", out hv_ClassIds);
                HOperatorSet.GetDlModelParam(DLModelHandle[camera], "class_names", out hv_ClassNames);

                hv_DLSample.Dispose();
                gen_dl_samples_from_images(image, out hv_DLSample);
                preprocess_dl_samples(hv_DLSample, DLParameterHandle[camera]);

                hv_DLResult.Dispose();
                HOperatorSet.ApplyDlModel(DLModelHandle[camera], hv_DLSample, (new HTuple("segmentation_image")).TupleConcat("segmentation_confidence"), out hv_DLResult);

                //获取模型中的参数信息
                HOperatorSet.GetDlModelParam(DLModelHandle[camera], "image_dimensions", out hv_parameter);
                if (hv_parameter.Length > 2)
                {
                    model_width = hv_parameter.TupleSelect(0);
                    model_height = hv_parameter.TupleSelect(1);
                }

                if (hv_DLResult.Length == 0) return false;

                int obj_count = hv_DLResult.Length;
                HOperatorSet.TupleGenConst(obj_count, "", out Defect_Name);
                HOperatorSet.TupleGenConst(obj_count, 0, out Defect_Area);

                //总共N个图片对象一起处理
                for (int i = 0; i < hv_DLResult.Length; i++)
                {
                    HOperatorSet.GetImageSize(image.SelectObj(i + 1), out new_width, out new_height);
                    new_width = new_width.TupleSelect(0);
                    new_height = new_height.TupleSelect(0);

                    hv_DLResult_select = hv_DLResult.TupleSelect(i);

                    //获取
                    ho_SegmentationImageResult.Dispose(); region.Dispose();
                    HOperatorSet.GetDictObject(out ho_SegmentationImageResult, hv_DLResult_select, "segmentation_image");
                    HOperatorSet.Threshold(ho_SegmentationImageResult, out region, hv_ClassIds, hv_ClassIds);
                    ho_SegmentationImageResult.Dispose();

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ZoomRegion(region, out ExpTmpOutVar_0, (double)new_width / model_width, (double)new_height / model_height);
                        region.Dispose();
                        region = ExpTmpOutVar_0;
                    }

                    //Get area of class regions.
                    hv_Areas.Dispose();
                    HOperatorSet.RegionFeatures(region, "area", out hv_Areas);
                    hv_Areas = hv_Areas.TupleRemove(0);

                    if (hv_Areas.Length > 0)
                    {
                        //检索所有区域，检测每一个AI比对区域
                        for (int j = 0; j < hv_Areas.Length; j++)
                        {
                            select_region = region.SelectObj(j + 2);

                            HOperatorSet.VectorAngleToRigid(new_height / 2, new_width / 2, 0, center_y, center_x, 0, out hom2d);
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.AffineTransRegion(select_region, out ExpTmpOutVar_0, hom2d, "nearest_neighbor");
                                select_region.Dispose();
                                select_region = ExpTmpOutVar_0;
                            }

                            //开始分析缺陷
                            analysis_region(ref select_region, parameter, camera, regedit, WinNO, j);

                            //转换ROI
                            /*{
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.AffineTransRegion(select_region, out ExpTmpOutVar_0, affine_hom2d, "nearest_neighbor");
                                select_region.Dispose();
                                select_region = ExpTmpOutVar_0;
                            }*/


                            HOperatorSet.AreaCenter(select_region, out hv_Area, out hv_Row, out hv_Column);
                            if (hv_Area.Length == 0) hv_Area = 0;
                            if (hv_Area > 0)
                            {
                                update_empty_material_flag(camera, hv_ClassNames[j + 1].ToString());
                                results = false;

                                Defect_Name = Defect_Name.TupleInsert(Defect_Name.Length, hv_ClassNames[j + 1]);
                                Defect_Area = Defect_Area.TupleInsert(Defect_Area.Length, hv_Area);

                                HOperatorSet.SetColor(WindowHandle, "red");
                                if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "red");

                                //显示面积报警
                                if (!auto_mode) display_win_imformation(WindowHandle, hv_ClassNames[j + 1] + ":" + hv_Area.ToDArr()[0].ToString());

                            }
                            else
                            {
                                HOperatorSet.SetColor(WindowHandle, "green");
                                if (b_save_identification) HOperatorSet.SetColor(dump_windowhandle, "green");
                            }


                            HOperatorSet.SetDraw(WindowHandle, "margin");
                            HOperatorSet.DispObj(select_region, WindowHandle);
                            if (b_save_identification)
                            {
                                HOperatorSet.SetDraw(dump_windowhandle, "margin");
                                HOperatorSet.DispObj(select_region, dump_windowhandle);
                            }
                        }

                        if (Defect_Name.Length > 1) Defect_Name = Defect_Name.TupleRemove(0);
                        if (Defect_Area.Length > 1) Defect_Area = Defect_Area.TupleRemove(0);
                    }
                }
            }
            catch (Exception ex)
            {
                results = false;
                //MessageBox.Show(ex.Message);
            }

            return results;
        }

    }

    public class AI_PARAMETER
    {
        public int ai_apply { get; set; } = 0;

        public int save_ai_img { get; set; } = 0;
        public int color_img_memery { get; set; } = 0;    //彩色图片内存
        public int coordinate { get; set; } = 0;
        public int io_select { get; set; } = 0;
        public double base_width { get; set; } = 1280;
        public double base_height { get; set; } = 1024;

    }

    public class AI_PARAMETER_NG_TYPE
    {
        public int ROI_apply { get; set; } = 0;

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
    }

    public class AI_TRAIN
    {
        public string train_path { get; set; } = "D:\\AI\\";
        public string train_mark_path { get; set; } = "D:\\AI\\";

        public int img_width { get; set; } = 256;
        public int img_height { get; set; } = 256;
        public int img_channel { get; set; } = 3;

        public int batch_size { get; set; } = 1;
        public int NumTrainSteps { get; set; } = 100;
        public double learn_rate { get; set; } = 0.0001;


    };
}
