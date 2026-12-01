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
    class Intensity_Measure
    {
        private static Intensity_Measure _instance = null;
        public static Intensity_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Intensity_Measure();
                }
                return _instance;
            }
        }

        public bool b_init { get; set; } = false;
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        public bool[] tool_results = new bool[Memery_Operate.define_camera_no];


        FileOperate FileOP = new FileOperate();


        public IntensityMeasureParameter[] local_intensity_parameter = new IntensityMeasureParameter[Memery_Operate.define_camera_no];


        public void _init(int program)
        {
            b_init = true;

            try
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_intensity_parameter[i] = new IntensityMeasureParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.intensity_parameter[i, j, k] = new Memery_Operate.IntensityMeasureParameter();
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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\intensity_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\intensity_measure\\" + win_list[k] + "\\";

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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\";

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
        public void preview_scale_img(HObject origin, HTuple WindowHandle, IntensityMeasureParameter parameter, HWindow_Final viewController)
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "Intensity_ROI.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);

                HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ROI, 1, -1);

            }
            catch (System.Exception ex)
            {
            }
        }
        public void ReadROI(ref HObject ROI, HTuple WindowHandle, int program, int camera, int regedit_id, int WinNO, bool OpenDisplay)
        {
            try
            {
                string pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinNO.ToString() + "\\";
                string FileName = "Intensity_ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out ROI);
                    ROI.Dispose();

                    if (b_init || !GlobalVariables.High_SpeedMode)
                    {
                        HOperatorSet.ReadRegion(out ROI, FilePath + FileName);

                        if (b_init)
                        {
                            if (Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ROI);
                            Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ROI.Dispose();
                            HOperatorSet.CopyObj(ROI, out Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ROI, out ROI, 1, -1);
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
                //MessageBox.Show(exception.Message, "HALCON Error #" + exception.GetErrorNumber());
            }
        }


        public void write_roi_xlm(int camera, int regedit_id, string WinName)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinName + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement CheckImageProcess = new XElement("CheckImageProcess", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].CheckImageProcess);
                XElement Mult = new XElement("Mult", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].Mult);
                XElement Add = new XElement("Add", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].Add);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].coordinate);
                XElement io_select = new XElement("io_select", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].io_select);
                XElement win_describe = new XElement("win_describe", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].win_describe);
                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].color_img_memery);
                XElement threshold_apply = new XElement("threshold_apply", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].threshold_apply);
                XElement ThresholdLower = new XElement("ThresholdLower", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ThresholdLower);
                XElement ThresholdUpper = new XElement("ThresholdUpper", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ThresholdUpper);
                XElement IntensityLower = new XElement("IntensityLower", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityLower);
                XElement IntensityUpper = new XElement("IntensityUpper", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityUpper);

                XElement root_out = new XElement("out_put");
                XElement out_value = new XElement("out_value", Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityValue);
                root_out.Add(out_value);

                root_xel.Add(CheckImageProcess);
                root_xel.Add(Mult);
                root_xel.Add(Add);
                root_xel.Add(coordinate);
                root_xel.Add(io_select);
                root_xel.Add(win_describe);
                root_xel.Add(color_img_memery);
                root_xel.Add(threshold_apply);
                root_xel.Add(ThresholdLower);
                root_xel.Add(ThresholdUpper);
                root_xel.Add(IntensityLower);
                root_xel.Add(IntensityUpper);
                root_xel.Add(root_out);

                XDoc.Add(root_xel);

                string FileName = "Parameter.xml";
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
                    string Pro_name = b_init ? "PM" + program.ToString() : GlobalVariables.global_input_varible.program_name;
                    string CamName = "Cam" + (camera + 1).ToString();
                    string RegeName = "Regedit" + (regedit_id + 1).ToString();
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + Pro_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "Parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("CheckImageProcess") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].CheckImageProcess = Convert.ToInt16(root_xele.Element("CheckImageProcess").Value);
                        if (root_xele.Element("Mult") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].Mult = Convert.ToDouble(root_xele.Element("Mult").Value);
                        if (root_xele.Element("Add") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].Add = Convert.ToDouble(root_xele.Element("Add").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("io_select") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].io_select = Convert.ToInt16(root_xele.Element("io_select").Value);
                        if (root_xele.Element("win_describe") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].win_describe = Convert.ToString(root_xele.Element("win_describe").Value);
                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("threshold_apply") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].threshold_apply = Convert.ToInt16(root_xele.Element("threshold_apply").Value);
                        if (root_xele.Element("ThresholdLower") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ThresholdLower = Convert.ToInt16(root_xele.Element("ThresholdLower").Value);
                        if (root_xele.Element("ThresholdUpper") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ThresholdUpper = Convert.ToInt16(root_xele.Element("ThresholdUpper").Value);
                        if (root_xele.Element("IntensityLower") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityLower = Convert.ToDouble(root_xele.Element("IntensityLower").Value);
                        if (root_xele.Element("IntensityUpper") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityUpper = Convert.ToDouble(root_xele.Element("IntensityUpper").Value);
                        if (root_xele.Element("out_put").Element("out_value") != null) Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityValue = Convert.ToDouble(root_xele.Element("out_put").Element("out_value").Value);

                    }

                }


                local_intensity_parameter[camera].CheckImageProcess = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].CheckImageProcess;
                local_intensity_parameter[camera].Mult = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].Mult;
                local_intensity_parameter[camera].Add = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].Add;
                local_intensity_parameter[camera].coordinate = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].coordinate;
                local_intensity_parameter[camera].io_select = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].io_select;
                local_intensity_parameter[camera].win_describe = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].win_describe;
                local_intensity_parameter[camera].color_img_memery = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_intensity_parameter[camera].threshold_apply = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].threshold_apply;
                local_intensity_parameter[camera].ThresholdLower = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ThresholdLower;
                local_intensity_parameter[camera].ThresholdUpper = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].ThresholdUpper;
                local_intensity_parameter[camera].IntensityLower = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityLower;
                local_intensity_parameter[camera].IntensityUpper = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityUpper;
                local_intensity_parameter[camera].IntensityValue = Memery_Operate.GetInstance.intensity_parameter[camera, regedit_id, WinNO].IntensityValue;

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool IntensityDeetctMeasure(HObject[] OriginImage, HTuple WindowHandle, HTuple dump_w_handle, ref IntensityMeasureParameter IntensityPara, ListViewNF ListViewHandle, bool load_data, bool run_mode, int b_export_data, int camera, int regedit_id, int WinNO)
        {

            bool Intensityflag = true;
            try
            {
                HObject ROI, affine_roi, ReduceImage, region, scale_img;
                HTuple Mean, Deviation, hom2d;
                string FilePath, FileName, CamName, RegeName, list_state;



                HOperatorSet.GenEmptyObj(out ROI);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out scale_img);
                HOperatorSet.GenEmptyObj(out region);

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

                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\" + WinNO.ToString() + "\\";
                FileName = "Intensity_ROI.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    ReadROI(ref ROI, WindowHandle, 0, camera, regedit_id, WinNO, false);


                    //跟踪定位
                    if (run_mode && IntensityPara.coordinate != 0)
                    {
                        hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, IntensityPara.coordinate - 1);

                        if (hom2d != null) HOperatorSet.AffineTransRegion(ROI, out affine_roi, hom2d, "false");
                        else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);
                    }
                    else HOperatorSet.CopyObj(ROI, out affine_roi, 1, -1);


                    //全局图像增强
                    scale_img.Dispose();
                    if (IntensityPara.CheckImageProcess == 1) HOperatorSet.ScaleImage(OriginImage[IntensityPara.color_img_memery], out scale_img, IntensityPara.Mult, IntensityPara.Add);
                    else HOperatorSet.CopyObj(OriginImage[IntensityPara.color_img_memery], out scale_img, 1, -1);

                    HOperatorSet.ReduceDomain(scale_img, affine_roi, out ReduceImage);
                    scale_img.Dispose();

                    //设定模式下需要显示处理图片的效果
                    if (!run_mode) HOperatorSet.DispObj(ReduceImage, WindowHandle);

                    region.Dispose();
                    if (IntensityPara.threshold_apply == 1) HOperatorSet.Threshold(ReduceImage, out region, IntensityPara.ThresholdLower, IntensityPara.ThresholdUpper);
                    else HOperatorSet.CopyObj(affine_roi, out region, 1, -1);

                    HOperatorSet.Intensity(region, ReduceImage, out Mean, out Deviation);
                    ReduceImage.Dispose();

                    if (Mean.Length == 0) Mean = 0;

                    IntensityPara.IntensityValue = Convert.ToInt32(Mean.DArr[0]);
                    if (IntensityPara.IntensityValue < IntensityPara.IntensityLower || IntensityPara.IntensityValue > IntensityPara.IntensityUpper)  //NG
                    {
                        HOperatorSet.SetColor(WindowHandle, "red");
                        if (b_save_identification) HOperatorSet.SetColor(dump_w_handle, "red");
                        Intensityflag = false;
                        list_state = "NG";
                    }

                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);

                    if (b_save_identification)
                    {
                        HOperatorSet.SetDraw(dump_w_handle, "margin");
                        HOperatorSet.DispObj(affine_roi, dump_w_handle);
                    }

                    if (IntensityPara.threshold_apply == 1)
                    {
                        HOperatorSet.SetDraw(WindowHandle, "fill");
                        HOperatorSet.DispObj(region, WindowHandle);
                        if (b_save_identification)
                        {
                            HOperatorSet.SetDraw(dump_w_handle, "fill");
                            HOperatorSet.DispObj(region, dump_w_handle);
                        }
                    }

                    region.Dispose();

                    if (run_mode)
                    {
                        display_win_imformation(affine_roi, WindowHandle, camera, IntensityPara.win_describe, Intensityflag);
                    }

                    if (run_mode && load_data)   //需要加载数据
                    {
                        ListViewItem DATA = new ListViewItem();
                        DATA.Text = "亮度检测";
                        DATA.SubItems.Add("相机" + (camera + 1).ToString());
                        DATA.SubItems.Add("窗口" + WinNO.ToString());
                        DATA.SubItems.Add("亮度值:" + IntensityPara.IntensityValue.ToString());
                        DATA.SubItems.Add(list_state);
                        ListViewHandle.Items.Add(DATA);

                        if (!Intensityflag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                    }


                }
            }
            catch (HOperatorException exception)
            {
                Intensityflag = false;

            }
            if (Intensityflag) return true;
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

        public bool run_intenity_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_w_handle, ListViewNF ListViewHandle, bool load_data, int b_export_data, int camera, int regedit_id)
        {
            bool Intensityflag = true;

            try
            {
                string FilePath, CamName, RegeName;
                int WinNO = 0;
                List<string> Winlist = new List<string>();
                IntensityMeasureParameter parameter = new IntensityMeasureParameter();

                tool_results[camera] = true;


                CamName = "Cam" + (camera + 1).ToString();
                RegeName = "Regedit" + (regedit_id + 1).ToString();
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\intensity_measure\\";
                FileOP.GetFolderName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {

                    WinNO = Convert.ToInt16(Winlist[i]);

                    ReadPara(0, camera, regedit_id, WinNO);

                    parameter = local_intensity_parameter[camera];

                    if (!IntensityDeetctMeasure(run_image, WindowHandle, dump_w_handle, ref parameter, ListViewHandle, load_data, true, b_export_data, camera, regedit_id, WinNO))
                    {
                        Intensityflag = tool_results[camera] = false;

                        //如果是单独输出IO的，则需要配置端口NG状态
                        if (parameter.io_select != 0) b_io_ng_out[camera, parameter.io_select-1] = true;
                    }
                }

            }
            catch (System.Exception ex)
            {
                Intensityflag = tool_results[camera] = false;
            }

            return Intensityflag;

        }
    }

    public class IntensityMeasureParameter
    {
        public HObject ROI;

        //图像处理参数
        public int CheckImageProcess { get; set; } = 0;    //是否图像处理
        public double Mult { get; set; } = 1;            //增益
        public double Add { get; set; } = 0;               //对比度

        public int coordinate { get; set; } = 0;
        public int io_select { get; set; } = 0;
        public string win_describe { get; set; } = "";
        public int color_img_memery { get; set; } = 0;     //彩色图片内存

        public int threshold_apply { get; set; } = 0;
        public int ThresholdLower { get; set; } = 0;
        public int ThresholdUpper { get; set; } = 255;

        public double IntensityLower { get; set; } = 0;
        public double IntensityUpper { get; set; } = 255;


        public double IntensityValue { get; set; } = 0;

        public IntensityMeasureParameter_Run_Out run_detect_data_out = new IntensityMeasureParameter_Run_Out();

    };
    public class IntensityMeasureParameter_Run_Out
    {
        public double[] IntensityValue = new double[Memery_Operate.define_win_no];
    }
}
