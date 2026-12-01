using HalconDotNet;
using Microsoft.Office.Interop.Excel;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using RoboDk.API.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ViewWindow.Model;
using static vision.View.FORM_CONFIGURE.Form_character_model;

namespace vision.Utils
{
    internal class Character_Measure
    {

        private static Character_Measure _instance = null;
        public static Character_Measure GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Character_Measure();
                }
                return _instance;
            }
        }

        public struct MK_ATTRIBUTE
        {
            public int mk_width;
            public int mk_height;
            public int mk_area;
        };

        HTuple[] global_mk_shape_id = new HTuple[3];   //组合后的字码模型
        public HTuple mk_hom2d;

        //创建局部变量参数信息
        public CharacterMeasureParameter[] local_parameter = new CharacterMeasureParameter[Memery_Operate.define_camera_no];

        public HObject global_mk_region;
        public bool b_init { get; set; } = false;

        public bool[] tool_results = new bool[Memery_Operate.define_camera_no]; //存放结果
        public bool[,] b_io_ng_out = new bool[Memery_Operate.define_camera_no, 32];

        FileOperate FileOP = new FileOperate();

        public void _init(int program)
        {
            try
            {
                b_init = true;

                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    local_parameter[i] = new CharacterMeasureParameter();

                    for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                    {
                        for (int k = 0; k < Memery_Operate.define_win_no; k++)
                        {
                            Memery_Operate.GetInstance.character_parameter[i, j, k] = new Memery_Operate.CharacterMeasureParameter();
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

                        FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\character_measure\\";
                        FileOP.GetFolderName(FilePath, ref win_list);
                        for (int k = 0; k < win_list.Count; k++)  //for win
                        {
                            win_no = Convert.ToInt16(win_list[k]);

                            FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\character_measure\\" + win_list[k] + "\\";

                            if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no && win_no < Memery_Operate.define_win_no)
                            {
                                ReadROI(ref _object, null, program, cam_no, regedit_no, win_no, false);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\" + WinName + "\\";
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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\";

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

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\" + WinNO.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "ROI.reg";
                HOperatorSet.WriteRegion(AreaROI, FilePath + FileName);

                HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].ROI, 1, -1);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\" + WinNo.ToString() + "\\";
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
                            if (Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].ROI == null) HOperatorSet.GenEmptyObj(out Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].ROI);
                            Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].ROI.Dispose();
                            HOperatorSet.CopyObj(AreaROI, out Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].ROI, 1, -1);
                        }
                    }
                    else
                    {
                        HOperatorSet.CopyObj(Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].ROI, out AreaROI, 1, -1);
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\" + WinName.ToString() + "\\";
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
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\" + WinName + "\\";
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

        public void SavePara(int camera, int regedit_id, int WinNo)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\" + WinNo.ToString() + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");


                XElement color_img_memery = new XElement("color_img_memery", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].color_img_memery);
                XElement location = new XElement("location", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].location);
                XElement coordinate = new XElement("coordinate", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].coordinate);
                XElement mk_display_apply = new XElement("mk_display_apply", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].mk_display_apply);
                XElement mk_threshold = new XElement("mk_threshold", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].mk_threshold);
                XElement score = new XElement("score", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].score);
                XElement threshold = new XElement("threshold", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].threshold);
                XElement threshold2 = new XElement("threshold2", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].threshold2);
                XElement area_select = new XElement("area_select", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].area_select);
                XElement area_select2 = new XElement("area_select2", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].area_select2);
                XElement area_upper_precent = new XElement("area_upper_precent", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].area_upper_precent);
                XElement area_upper = new XElement("area_upper", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].area_upper);
                XElement ref_point_x = new XElement("ref_point_x", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].ref_point_x);
                XElement ref_point_y = new XElement("ref_point_y", Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNo].ref_point_y);

                root_xel.Add(color_img_memery);
                root_xel.Add(location);
                root_xel.Add(coordinate);
                root_xel.Add(mk_display_apply);
                root_xel.Add(mk_threshold);
                root_xel.Add(score);
                root_xel.Add(threshold);
                root_xel.Add(threshold2);
                root_xel.Add(area_select);
                root_xel.Add(area_select2);
                root_xel.Add(area_upper_precent);
                root_xel.Add(area_upper);
                root_xel.Add(ref_point_x);
                root_xel.Add(ref_point_y);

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
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + pro_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\" + WinNO.ToString() + "\\";
                    string FileName = "parameter.xml";
                    if (FileOP.FileExist(FilePath, FileName))
                    {

                        XDocument xDoc = XDocument.Load(FilePath + FileName);
                        var root_xele = xDoc.Root;

                        if (root_xele.Element("color_img_memery") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].color_img_memery = Convert.ToInt16(root_xele.Element("color_img_memery").Value);
                        if (root_xele.Element("location") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].location = Convert.ToInt16(root_xele.Element("location").Value);
                        if (root_xele.Element("coordinate") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].coordinate = Convert.ToInt16(root_xele.Element("coordinate").Value);
                        if (root_xele.Element("mk_display_apply") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].mk_display_apply = Convert.ToInt16(root_xele.Element("mk_display_apply").Value);
                        if (root_xele.Element("mk_threshold") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].mk_threshold = Convert.ToInt16(root_xele.Element("mk_threshold").Value);
                        if (root_xele.Element("score") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].score = Convert.ToDouble(root_xele.Element("score").Value);
                        if (root_xele.Element("threshold") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].threshold = Convert.ToDouble(root_xele.Element("threshold").Value);
                        if (root_xele.Element("threshold2") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].threshold2 = Convert.ToDouble(root_xele.Element("threshold2").Value);
                        if (root_xele.Element("area_select") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_select = Convert.ToDouble(root_xele.Element("area_select").Value);
                        if (root_xele.Element("area_select2") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_select2 = Convert.ToDouble(root_xele.Element("area_select2").Value);
                        if (root_xele.Element("area_upper_precent") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_upper_precent = Convert.ToDouble(root_xele.Element("area_upper_precent").Value);
                        if (root_xele.Element("area_upper") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_upper = Convert.ToDouble(root_xele.Element("area_upper").Value);
                        if (root_xele.Element("ref_point_x") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].ref_point_x = Convert.ToDouble(root_xele.Element("ref_point_x").Value);
                        if (root_xele.Element("ref_point_y") != null) Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].ref_point_y = Convert.ToDouble(root_xele.Element("ref_point_y").Value);
                    }
                }

                local_parameter[camera].color_img_memery = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].color_img_memery;
                local_parameter[camera].coordinate = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].coordinate;
                local_parameter[camera].location = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].location;
                local_parameter[camera].mk_display_apply = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].mk_display_apply;
                local_parameter[camera].mk_threshold = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].mk_threshold;
                local_parameter[camera].score = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].score;
                local_parameter[camera].threshold = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].threshold;
                local_parameter[camera].threshold2 = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].threshold2;
                local_parameter[camera].area_select = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_select;
                local_parameter[camera].area_select2 = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_select2;
                local_parameter[camera].area_upper_precent = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_upper_precent;
                local_parameter[camera].area_upper = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].area_upper;
                local_parameter[camera].ref_point_x = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].ref_point_x;
                local_parameter[camera].ref_point_y = Memery_Operate.GetInstance.character_parameter[camera, regedit_id, WinNO].ref_point_y;
            }
            catch (HOperatorException exception)
            {

            }
        }


        //开始检测
        public bool run_detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ListViewNF ListViewHandle, int b_export_data, int camera, int RegeNO)
        {
            bool flag = true;
            try
            {
                int WinNO = 0;
                CharacterMeasureParameter parameter = new CharacterMeasureParameter();
                List<string> Winlist = new List<string>();

                tool_results[camera] = true;

                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (RegeNO + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\character_measure\\";
                FileOP.GetWindowName(FilePath, ref Winlist);

                for (int i = 0; i < Winlist.Count; i++)
                {
                    WinNO = Convert.ToInt16(Winlist[i]);

                    //读取参数
                    ReadPara(0, camera, RegeNO, WinNO);

                    parameter = local_parameter[camera];

                    if (!detect(run_image, WindowHandle, dump_windowhandle, ref parameter, ListViewHandle, camera, RegeNO, WinNO, false))
                    {
                        flag = false;

                    }
                }
            }
            catch (System.Exception ex)
            {
                flag = false;
            }

            if (flag) return true;
            else
            {
                tool_results[camera] = false;
                return false;
            }
        }

        private string get_type(int mk_detect_count)
        {
            string s_mk_count = "";
            if (mk_detect_count == 1) s_mk_count = "单字码";
            else if (mk_detect_count == 3) s_mk_count = "三字码";
            else if (mk_detect_count == 4) s_mk_count = "四字码";

            return s_mk_count;

        }

        public bool detect(HObject[] run_image, HTuple WindowHandle, HTuple dump_windowhandle, ref CharacterMeasureParameter parameter, ListViewNF ListViewHandle, int camera, int RegeNO, int WinNO, bool set_mode)
        {
            bool flag = true;

            try
            {
                MK_ATTRIBUTE mk_attr = new MK_ATTRIBUTE();
                HObject roi, affine_roi, reduce_img, area_region, rect, new_mk_region, dark_region, new_mk_region_er, light_region, new_mk_region_dl, mk_defect_region, new_area_region;
                HTuple hom2d, hom2d2, new_row1, new_column1, new_row2, new_column2, area, row, column, angle, scale, score, area_row, area_column;
                HTuple rect2_row, rect2_column, rect2_phi, rect2_length1, rect2_length2;
                string sub_mk, s_mkcount, dispflag, s_location, disp_area_data;
                string[] mk_product = new string[2];
                bool is_180;
                double gap_dist, ref_mk_width;
                int mk_detect_count;

                HTuple[] shape_id = new HTuple[5];
                HTuple[] img_part_width = new HTuple[5];
                HTuple[] img_part_height = new HTuple[5];
                HObject[] ref_img_part_min = new HObject[5];
                HObject[] mk_segement_rect = new HObject[5];
                HObject[] ref_mk_region = new HObject[5];
                HObject[] affine_ref_mk_region = new HObject[5];
                int[] ref_area = new int[5];

                HOperatorSet.GenEmptyObj(out new_area_region);
                HOperatorSet.GenEmptyObj(out mk_defect_region);
                HOperatorSet.GenEmptyObj(out dark_region);
                HOperatorSet.GenEmptyObj(out new_mk_region_er);
                HOperatorSet.GenEmptyObj(out light_region);
                HOperatorSet.GenEmptyObj(out new_mk_region_dl);
                HOperatorSet.GenEmptyObj(out new_mk_region);
                HOperatorSet.GenEmptyObj(out rect);
                HOperatorSet.GenEmptyObj(out area_region);
                HOperatorSet.GenEmptyObj(out reduce_img);
                HOperatorSet.GenEmptyObj(out roi);
                HOperatorSet.GenEmptyObj(out affine_roi);
                HOperatorSet.GenEmptyObj(out global_mk_region);

                gap_dist = ref_mk_width = area = 0;
                is_180 = false;

                disp_area_data = "0";

                double angle_start = Data_Operate.GetInstance.AngleToRad(-180);
                double angle_antent = Data_Operate.GetInstance.AngleToRad(360);

                //读取ROI
                ReadROI(ref roi, WindowHandle, 0, camera, RegeNO, WinNO, false);

                affine_roi.Dispose();
                if (!set_mode && parameter.coordinate != 0)
                {
                    hom2d = TemplateMatch.GetInstance.get_match_hom2d(camera, parameter.coordinate - 1);

                    if (hom2d != null) HOperatorSet.AffineTransRegion(roi, out affine_roi, hom2d, "false");
                    else HOperatorSet.CopyObj(roi, out affine_roi, 1, -1);
                }
                else HOperatorSet.CopyObj(roi, out affine_roi, 1, -1);

                //读取当前生产的字码
                mk_product = read_mk_product().Split(',');
                mk_detect_count = mk_product[0].Length; s_mkcount = get_type(mk_detect_count);


                //判断字码正反
                if (!match_mk(run_image[0], affine_roi, ref parameter, WindowHandle, set_mode, ref is_180))
                {
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.SetColor(WindowHandle, "red");
                    HOperatorSet.DispObj(affine_roi, WindowHandle);
                }

                //if (mk_hom2d != null && !set_mode) HOperatorSet.AffineTransRegion(affine_roi, out affine_roi, mk_hom2d, "false");

                s_location = "第" + (parameter.location + 1).ToString() + "排";

                //读取字码间距
                read_mk_gap(ref gap_dist, s_location, s_mkcount);

                //生成模版
                if (is_180 && !set_mode)
                {
                    int local_count = 0;

                    for (int m = mk_detect_count - 1; m >= 0; m--)
                    {
                        sub_mk = mk_product[parameter.location].Substring(m, 1);

                        read_shape_id(sub_mk, s_location, s_mkcount, ref shape_id[local_count]);
                        read_mk_attribute(ref mk_attr, s_location, sub_mk, s_mkcount);

                        read_model_mk_img(ref ref_mk_region[local_count], s_location, ref ref_img_part_min[local_count], sub_mk, s_mkcount);
                        img_part_width[local_count] = mk_attr.mk_width;
                        img_part_height[local_count] = mk_attr.mk_height;
                        ref_area[local_count] = mk_attr.mk_area;

                        local_count++;
                        if (m > 0) ref_mk_width += gap_dist;
                    }

                }
                else
                {
                    for (int m = 0; m < mk_detect_count; m++)
                    {
                        sub_mk = mk_product[parameter.location].Substring(m, 1);

                        read_shape_id(sub_mk, s_location, s_mkcount, ref shape_id[m]);
                        read_mk_attribute(ref mk_attr, s_location, sub_mk, s_mkcount);
                        read_model_mk_img(ref ref_mk_region[m], s_location, ref ref_img_part_min[m], sub_mk, s_mkcount);
                        img_part_width[m] = mk_attr.mk_width;
                        img_part_height[m] = mk_attr.mk_height;
                        ref_area[m] = mk_attr.mk_area;
                        if (m > 0) ref_mk_width += gap_dist;

                    }
                }

                //字符总宽度
                ref_mk_width += img_part_width[0];

                reduce_img.Dispose(); area_region.Dispose();
                HOperatorSet.ReduceDomain(run_image[parameter.color_img_memery], affine_roi, out reduce_img);

                HOperatorSet.Threshold(reduce_img, out area_region, 0, parameter.mk_threshold);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningRectangle1(area_region, out ExpTmpOutVar_0, 5, 5);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ClosingRectangle1(area_region, out ExpTmpOutVar_0, 5, 5);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Connection(area_region, out ExpTmpOutVar_0);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {

                    HObject ExpTmpOutVar_0;
                    HOperatorSet.SelectShape(area_region, out ExpTmpOutVar_0, "area", "and", 100, 99999999);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Union1(area_region, out ExpTmpOutVar_0);
                    area_region.Dispose();
                    area_region = ExpTmpOutVar_0;
                }

                if (parameter.mk_display_apply == 1)
                {
                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(area_region, WindowHandle);
                }

                //生成字码区域 为后续的检测做屏蔽
                global_mk_region.Dispose();
                HOperatorSet.CopyObj(area_region, out global_mk_region, 1, -1);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.DilationRectangle1(global_mk_region, out ExpTmpOutVar_0, 10, 10);
                    global_mk_region.Dispose();
                    global_mk_region = ExpTmpOutVar_0;
                }

                //分割字码左右方向
                if (segement_mk_rect(run_image[parameter.color_img_memery], WindowHandle, area_region, ref mk_segement_rect, img_part_width, img_part_height, ref_img_part_min, mk_product[0], 0))
                {
                    //首先判断方向
                    HOperatorSet.SmallestRectangle2(area_region, out rect2_row, out rect2_column, out rect2_phi, out rect2_length1, out rect2_length2);
                    HOperatorSet.VectorAngleToRigid(rect2_row, rect2_column, rect2_phi, rect2_row, rect2_column, 0, out hom2d);
                    HOperatorSet.VectorAngleToRigid(rect2_row, rect2_column, 0, rect2_row, rect2_column, rect2_phi, out hom2d2);
                    HOperatorSet.AffineTransRegion(area_region, out area_region, hom2d, "false");

                    bool mk_flag = true;

                    for (int m = 0; m < mk_detect_count; m++)
                    {
                        mk_flag = true;

                        HOperatorSet.SmallestRectangle1(mk_segement_rect[m], out new_row1, out new_column1, out new_row2, out new_column2);

                        rect.Dispose();
                        HOperatorSet.GenRectangle1(out rect, new_row1, new_column1, new_row2, new_column2);

                        reduce_img.Dispose();
                        HOperatorSet.ReduceDomain(run_image[parameter.color_img_memery], rect, out reduce_img);
                        HOperatorSet.FindScaledShapeModel(reduce_img, shape_id[m], angle_start, angle_antent, 0.9, 1.1, 0.2, 1, 0.5, "least_squares", 0, 0.9, out row, out column, out angle, out scale, out score);
                        HOperatorSet.ClearShapeModel(shape_id[m]);
                        reduce_img.Dispose();

                        if (score.Length == 0) angle = score = 0;
                        if (score > parameter.score)
                        {
                            HOperatorSet.SetColor(WindowHandle, "yellow");
                            HOperatorSet.DispCross(WindowHandle, row, column, 10, angle);

                        }
                        else
                        {
                            //获取图片中心点坐标
                            HOperatorSet.AreaCenter(mk_segement_rect[m], out area, out row, out column);

                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispCross(WindowHandle, row, column, 10, angle);
                        }

                        //检测单颗面积
                        new_area_region.Dispose();
                        HOperatorSet.Intersection(area_region, mk_segement_rect[m], out new_area_region);
                        HOperatorSet.AreaCenter(new_area_region, out area, out area_row, out area_column);
                        if (area.Length == 0) area = 0;
                        //判断面积公差
                        if (area > ref_area[m] * (1 + parameter.area_upper_precent / 100.0) || area < ref_area[m] * (1 - parameter.area_upper_precent / 100.0))
                        {
                            flag = mk_flag = false;
                            HOperatorSet.SetColor(WindowHandle, "red");
                            HOperatorSet.DispObj(new_area_region, WindowHandle);

                        }
                        new_area_region.Dispose();

                        if (mk_flag)
                        {
                            //1:首先截取字码区域图片
                            HOperatorSet.VectorAngleToRigid(row - img_part_height[m] * 0.5, column - img_part_width[m] * 0.5, 0, 0, 0, 0, out hom2d);

                            new_mk_region.Dispose();
                            HOperatorSet.Intersection(rect, area_region, out new_mk_region);  //转换ROI

                            //将ROI转换到左上角
                            HOperatorSet.AffineTransRegion(new_mk_region, out new_mk_region, hom2d, "nearest_neighbor");

                            if (is_180) HOperatorSet.TransposeRegion(new_mk_region, out new_mk_region, img_part_height[m] / 2, img_part_width[m] / 2);

                            //检测断线
                            dark_region.Dispose(); new_mk_region_er.Dispose(); light_region.Dispose();
                            HOperatorSet.DilationRectangle1(new_mk_region, out new_mk_region_dl, parameter.threshold, parameter.threshold);
                            HOperatorSet.Difference(ref_mk_region[m], new_mk_region_dl, out dark_region);

                            //检测漏墨
                            HOperatorSet.DilationRectangle1(ref_mk_region[m], out new_mk_region_dl, parameter.threshold2, parameter.threshold2);
                            HOperatorSet.Difference(new_mk_region, new_mk_region_dl, out light_region);
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.OpeningRectangle1(light_region, out ExpTmpOutVar_0, 2, 2);
                                light_region.Dispose();
                                light_region = ExpTmpOutVar_0;
                            }
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.OpeningRectangle1(dark_region, out ExpTmpOutVar_0, 2, 2);
                                dark_region.Dispose();
                                dark_region = ExpTmpOutVar_0;

                            }

                            mk_defect_region.Dispose();
                            HOperatorSet.Union2(light_region, dark_region, out mk_defect_region);

                            light_region.Dispose();
                            dark_region.Dispose();

                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.Connection(mk_defect_region, out ExpTmpOutVar_0);
                                mk_defect_region.Dispose();
                                mk_defect_region = ExpTmpOutVar_0;
                            }
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.SelectShape(mk_defect_region, out ExpTmpOutVar_0, "area", "and", parameter.area_select, 99999999);
                                mk_defect_region.Dispose();
                                mk_defect_region = ExpTmpOutVar_0;
                            }
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.Union1(mk_defect_region, out ExpTmpOutVar_0);
                                mk_defect_region.Dispose();
                                mk_defect_region = ExpTmpOutVar_0;
                            }

                            HOperatorSet.AreaCenter(mk_defect_region, out area, out row, out column);
                            if (area.Length == 0) area = 0;

                            if (area > 0)
                            {
                                if (is_180) HOperatorSet.TransposeRegion(mk_defect_region, out mk_defect_region, img_part_height[m] / 2, img_part_width[m] / 2);
                                HOperatorSet.MoveRegion(mk_defect_region, out mk_defect_region, new_row1, new_column1);

                                HOperatorSet.AffineTransRegion(mk_defect_region, out mk_defect_region, hom2d2, "false");

                                HOperatorSet.SetDraw(WindowHandle, "margin");
                                HOperatorSet.SetColor(WindowHandle, "red");
                                HOperatorSet.DispObj(mk_defect_region, WindowHandle);

                                flag = false;

                                disp_area_data += area.ToDArr()[0] + ",";

                            }
                            else
                            {
                                HOperatorSet.SetColor(WindowHandle, "green");
                            }

                        }
                        else
                        {
                            HOperatorSet.SetColor(WindowHandle, "red");
                        }

                        HOperatorSet.SetDraw(WindowHandle, "margin");


                        HOperatorSet.AffineTransRegion(rect, out rect, hom2d2, "false");
                        HOperatorSet.DispObj(rect, WindowHandle);

                    }
                }
                else
                {
                    flag = false;

                    HOperatorSet.SetColor(WindowHandle, "red");
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(area_region, WindowHandle);
                }

                if (ListViewHandle != null)
                {
                    if (flag) dispflag = "OK";
                    else dispflag = "NG";

                    ListViewItem DATA = new ListViewItem();
                    DATA.Text = "字符检测";
                    DATA.SubItems.Add("相机" + (camera + 1).ToString());
                    DATA.SubItems.Add("窗口" + WinNO.ToString());
                    DATA.SubItems.Add("检测:" + disp_area_data);
                    DATA.SubItems.Add(dispflag);
                    ListViewHandle.Items.Add(DATA);

                    if (!flag) ListViewHandle.Items[ListViewHandle.Items.Count - 1].ForeColor = Color.Red;
                }

            }
            catch (Exception ex)
            {
                flag = false;

            }

            return flag;
        }

        //判断字码正反
        public bool match_mk(HObject image, HObject ROI, ref CharacterMeasureParameter parameter, HTuple WindowHandle, bool set_mode, ref bool is_180)
        {
            bool results = true;

            try
            {

                HObject reduce_img;
                HTuple row, column, angle, score;

                HOperatorSet.GenEmptyObj(out reduce_img);

                is_180 = false;

                reduce_img.Dispose();
                HOperatorSet.ReduceDomain(image, ROI, out reduce_img);


                double angle_start = Data_Operate.GetInstance.AngleToRad(-180);
                double angle_antent = Data_Operate.GetInstance.AngleToRad(360);

                HOperatorSet.FindShapeModel(reduce_img, global_mk_shape_id[parameter.location], angle_start, angle_antent, 0.5, 1, 0.5, "least_squares", 0, 0.9, out row, out column, out angle, out score);

                if (score.Length == 0) angle = score = 0;

                double m_angle = Data_Operate.GetInstance.RadToAngle(angle.ToDArr()[0]);

                if (Math.Abs(m_angle) > 150) is_180 = true;

                reduce_img.Dispose();

                if (score > 0)
                {
                    //开始转换ROI区域
                    HOperatorSet.SetColor(WindowHandle, "blue");
                    HOperatorSet.DispCross(WindowHandle, row, column, 20, angle);

                    if (set_mode)
                    {
                        parameter.ref_point_x = column.ToDArr()[0];
                        parameter.ref_point_y = row.ToDArr()[0];
                    }
                    else
                    {
                        HOperatorSet.VectorAngleToRigid(parameter.ref_point_y, parameter.ref_point_x, 0, row, column, 0, out mk_hom2d);
                    }

                    parameter.match_x = column.ToDArr()[0];
                    parameter.match_y = row.ToDArr()[0];

                }
                else
                {
                    mk_hom2d = null;

                    results = false;
                }

            }
            catch (Exception ex)
            {
                results = false;
            }

            return results;
        }

        private void set_select_area(ref HObject in_region, double area_select)
        {
            try
            {
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.OpeningRectangle1(in_region, out ExpTmpOutVar_0, 3, 3);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }

                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Connection(in_region, out ExpTmpOutVar_0);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.SelectShape(in_region, out ExpTmpOutVar_0, "area", "and", area_select, 9999999);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.Union1(in_region, out ExpTmpOutVar_0);
                    in_region.Dispose();
                    in_region = ExpTmpOutVar_0;
                }
            }
            catch (Exception)
            {


            }
        }

        //这个模型是从左到右分割
        private bool segement_mk_rect(HObject image, HTuple WindowHandle, HObject mk_region, ref HObject[] conn_mk_rect, HTuple[] img_part_width, HTuple[] img_part_height, HObject[] ref_img_part_min, string stand_mk, int display)
        {
            try
            {
                HObject mk_rect, union_rect, diff_rect, disp_rect, img_part, img_part_single, dark_region, light_region, mk_defect_region, dilat_region;
                HTuple origin_row1, origin_column1, origin_row2, origin_column2, img_width, img_height, hom2d, hom2d2;
                HTuple row1, column1, row2, column2, area, area_row, area_column;
                HTuple rect2_row, rect2_column, rect2_phi, rect2_length1, rect2_length2;
                HTuple local_row1, local_column1, local_row2, local_column2;
                bool[] flag = new bool[5];
                conn_mk_rect = new HObject[5];

                for (int i = 0; i < 5; i++)
                {
                    HOperatorSet.GenEmptyObj(out conn_mk_rect[i]);
                    flag[i] = true;
                }

                HOperatorSet.GenEmptyObj(out mk_rect);
                HOperatorSet.GenEmptyObj(out dilat_region);
                HOperatorSet.GenEmptyObj(out union_rect);
                HOperatorSet.GenEmptyObj(out diff_rect);
                HOperatorSet.GenEmptyObj(out disp_rect);
                HOperatorSet.GenEmptyObj(out img_part);
                HOperatorSet.GenEmptyObj(out dark_region);
                HOperatorSet.GenEmptyObj(out light_region);
                HOperatorSet.GenEmptyObj(out mk_defect_region);
                HOperatorSet.GenEmptyObj(out img_part_single);

                int mk_count_set = stand_mk.Length;

                //开始分割字码
                mk_rect.Dispose();

                //首先判断方向
                HOperatorSet.SmallestRectangle2(mk_region, out rect2_row, out rect2_column, out rect2_phi, out rect2_length1, out rect2_length2);
                HOperatorSet.VectorAngleToRigid(rect2_row, rect2_column, rect2_phi, rect2_row, rect2_column, 0, out hom2d);
                HOperatorSet.VectorAngleToRigid(rect2_row, rect2_column, 0, rect2_row, rect2_column, rect2_phi, out hom2d2);
                HOperatorSet.AffineTransRegion(mk_region, out mk_region, hom2d, "false");

                //HOperatorSet.DispObj(mk_region, WindowHandle);
                //return true;

                HOperatorSet.SmallestRectangle1(mk_region, out origin_row1, out origin_column1, out origin_row2, out origin_column2);
                HOperatorSet.GenRectangle1(out mk_rect, origin_row1, origin_column1, origin_row2, origin_column2);

                img_part.Dispose();
                HOperatorSet.CropPart(image, out img_part, origin_row1, origin_column1, origin_column2 - origin_column1, origin_row2 - origin_row1);
                HOperatorSet.MoveRegion(mk_region, out mk_region, 0 - origin_row1, 0 - origin_column1);   //移动region到截图中去
                HOperatorSet.MoveRegion(mk_rect, out mk_rect, 0 - origin_row1, 0 - origin_column1);   //移动region到截图中去
                HOperatorSet.GetImageSize(img_part, out img_width, out img_height);
                row1 = column1 = 0;
                row2 = img_height;
                column2 = img_width;

                if (display == 1) HOperatorSet.SetDraw(WindowHandle, "margin");

                //开始分割字码区域
                if (mk_count_set == 1)
                {
                    conn_mk_rect[0].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row2, column1 + img_part_width[0]);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);

                    if (display == 1)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);
                    }

                }
                if (mk_count_set == 2)
                {
                    conn_mk_rect[0].Dispose();
                    conn_mk_rect[1].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row2, column1 + img_part_width[0]);
                    HOperatorSet.GenRectangle1(out conn_mk_rect[1], row1, column2 - img_part_width[1], row2, column2);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[1], out conn_mk_rect[1], origin_row1, origin_column1);

                    if (display == 1)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[1], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                    }


                }
                if (mk_count_set == 3)
                {
                    conn_mk_rect[0].Dispose();
                    conn_mk_rect[2].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row2, column1 + img_part_width[0]);
                    HOperatorSet.GenRectangle1(out conn_mk_rect[2], row1, column2 - img_part_width[2], row2, column2);

                    union_rect.Dispose();
                    diff_rect.Dispose();
                    HOperatorSet.Union2(conn_mk_rect[0], conn_mk_rect[2], out union_rect);
                    HOperatorSet.Difference(mk_rect, union_rect, out diff_rect);
                    HOperatorSet.Intersection(mk_region, diff_rect, out diff_rect);

                    set_select_area(ref diff_rect, 100);

                    HOperatorSet.SmallestRectangle1(diff_rect, out local_row1, out local_column1, out local_row2, out local_column2);

                    if (local_row1.Length == 0) return false;

                    HTuple mid_x = (local_column1 + local_column2) / 2;
                    HOperatorSet.GenRectangle1(out conn_mk_rect[1], row1, mid_x - img_part_width[1] / 2, row2, mid_x + img_part_width[1] / 2);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[1], out conn_mk_rect[1], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[2], out conn_mk_rect[2], origin_row1, origin_column1);

                    if (display == 1)
                    {
                        //HOperatorSet.DispObj(diff_rect, WindowHandle);
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[1], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[2], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);
                    }

                }
                if (mk_count_set == 4)
                {
                    conn_mk_rect[0].Dispose();
                    conn_mk_rect[3].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row2, column1 + img_part_width[0]);
                    HOperatorSet.GenRectangle1(out conn_mk_rect[3], row1, column2 - img_part_width[3], row2, column2);

                    union_rect.Dispose();
                    diff_rect.Dispose();
                    HOperatorSet.Union2(conn_mk_rect[0], conn_mk_rect[3], out union_rect);

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.DilationRectangle1(union_rect, out ExpTmpOutVar_0, 4, 1);
                        union_rect.Dispose();
                        union_rect = ExpTmpOutVar_0;
                    }

                    HOperatorSet.Difference(mk_region, union_rect, out diff_rect);


                    //需要过滤边缘部分的干扰
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ClosingRectangle1(diff_rect, out ExpTmpOutVar_0, 10, 10);
                        diff_rect.Dispose();
                        diff_rect = ExpTmpOutVar_0;
                    }

                    set_select_area(ref diff_rect, 10);

                    HOperatorSet.SmallestRectangle1(diff_rect, out local_row1, out local_column1, out local_row2, out local_column2);

                    if (local_row1.Length == 0) return false;

                    conn_mk_rect[1].Dispose();
                    conn_mk_rect[2].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[1], row1, local_column1, row2, local_column1 + img_part_width[1]);

                    HTuple mk2_column_start = local_column1 + img_part_width[1];   //第二个字码起始位置
                    HTuple mk3_column_end = column2 - img_part_width[3];
                    HTuple mid_x = (mk2_column_start + mk3_column_end) / 2;
                    HOperatorSet.GenRectangle1(out conn_mk_rect[2], row1, mid_x - img_part_width[2] / 2, row2, mid_x + img_part_width[2] / 2);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[1], out conn_mk_rect[1], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[2], out conn_mk_rect[2], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[3], out conn_mk_rect[3], origin_row1, origin_column1);

                    if (display == 1)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[1], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[2], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[3], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);
                    }

                }

                union_rect.Dispose();
                diff_rect.Dispose();
                disp_rect.Dispose();

                return true;

            }
            catch (Exception e)
            {
                //分割失败
                return false;
            }
        }

        //这个模型是从上到下分割
        private bool segement_mk_rect2(HObject image, HTuple WindowHandle, HObject mk_region, ref HObject[] conn_mk_rect, HTuple[] img_part_width, HTuple[] img_part_height, HObject[] ref_img_part_min, string stand_mk, int display)
        {
            try
            {
                HObject mk_rect, union_rect, diff_rect, disp_rect, img_part, img_part_single, dark_region, light_region, mk_defect_region, dilat_region;
                HTuple origin_row1, origin_column1, origin_row2, origin_column2, img_width, img_height;
                HTuple row1, column1, row2, column2, area, area_row, area_column;
                HTuple local_row1, local_column1, local_row2, local_column2;
                bool[] flag = new bool[5];
                conn_mk_rect = new HObject[5];

                for (int i = 0; i < 5; i++)
                {
                    HOperatorSet.GenEmptyObj(out conn_mk_rect[i]);
                    flag[i] = true;
                }

                HOperatorSet.GenEmptyObj(out mk_rect);
                HOperatorSet.GenEmptyObj(out dilat_region);
                HOperatorSet.GenEmptyObj(out union_rect);
                HOperatorSet.GenEmptyObj(out diff_rect);
                HOperatorSet.GenEmptyObj(out disp_rect);
                HOperatorSet.GenEmptyObj(out img_part);
                HOperatorSet.GenEmptyObj(out dark_region);
                HOperatorSet.GenEmptyObj(out light_region);
                HOperatorSet.GenEmptyObj(out mk_defect_region);
                HOperatorSet.GenEmptyObj(out img_part_single);

                int mk_count_set = stand_mk.Length;

                //开始分割字码
                mk_rect.Dispose();
                HOperatorSet.SmallestRectangle1(mk_region, out origin_row1, out origin_column1, out origin_row2, out origin_column2);
                HOperatorSet.GenRectangle1(out mk_rect, origin_row1, origin_column1, origin_row2, origin_column2);

                img_part.Dispose();
                HOperatorSet.CropPart(image, out img_part, origin_row1, origin_column1, origin_column2 - origin_column1, origin_row2 - origin_row1);
                HOperatorSet.MoveRegion(mk_region, out mk_region, 0 - origin_row1, 0 - origin_column1);   //移动region到截图中去
                HOperatorSet.MoveRegion(mk_rect, out mk_rect, 0 - origin_row1, 0 - origin_column1);   //移动region到截图中去
                HOperatorSet.GetImageSize(img_part, out img_width, out img_height);
                row1 = column1 = 0;
                row2 = img_height;
                column2 = img_width;

                if (display == 1) HOperatorSet.SetDraw(WindowHandle, "margin");

                //开始分割字码区域
                if (mk_count_set == 1)
                {
                    conn_mk_rect[0].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row2, column1 + img_part_width[0]);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);

                    if (display == 1)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);
                    }

                }
                if (mk_count_set == 2)
                {
                    conn_mk_rect[0].Dispose();
                    conn_mk_rect[1].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row1 + img_part_height[0], column2);
                    HOperatorSet.GenRectangle1(out conn_mk_rect[1], row2 - img_part_height[1], column2, row2, column2);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[1], out conn_mk_rect[1], origin_row1, origin_column1);

                    if (display == 1)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[1], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                    }


                }
                if (mk_count_set == 3)
                {
                    conn_mk_rect[0].Dispose();
                    conn_mk_rect[2].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row1 + img_part_height[0], column2);
                    HOperatorSet.GenRectangle1(out conn_mk_rect[2], row2 - img_part_height[2], column1, row2, column2);

                    union_rect.Dispose();
                    diff_rect.Dispose();
                    HOperatorSet.Union2(conn_mk_rect[0], conn_mk_rect[2], out union_rect);
                    HOperatorSet.Difference(mk_rect, union_rect, out diff_rect);

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.OpeningRectangle1(diff_rect, out ExpTmpOutVar_0, 10, 10);
                        diff_rect.Dispose();
                        diff_rect = ExpTmpOutVar_0;
                    }
                    HOperatorSet.Intersection(diff_rect, mk_region, out diff_rect);


                    HOperatorSet.SmallestRectangle1(diff_rect, out local_row1, out local_column1, out local_row2, out local_column2);

                    if (local_row1.Length == 0) return false;

                    HTuple mid_y = (local_row1 + local_row2) / 2;
                    HOperatorSet.GenRectangle1(out conn_mk_rect[1], mid_y - img_part_height[1] / 2, column1, mid_y + img_part_height[1] / 2, column2);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[1], out conn_mk_rect[1], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[2], out conn_mk_rect[2], origin_row1, origin_column1);
                    //HOperatorSet.MoveRegion(diff_rect, out diff_rect, origin_row1, origin_column1);
                    if (display == 1)
                    {
                        //HOperatorSet.SetColor(WindowHandle, "red");
                        //HOperatorSet.DispObj(diff_rect, WindowHandle);
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[1], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[2], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);
                    }

                }
                if (mk_count_set == 4)
                {
                    conn_mk_rect[0].Dispose();
                    conn_mk_rect[3].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[0], row1, column1, row1 + img_part_height[0], column2);
                    HOperatorSet.GenRectangle1(out conn_mk_rect[3], row2 - img_part_height[3], column2, row2, column2);

                    union_rect.Dispose();
                    diff_rect.Dispose();
                    HOperatorSet.Union2(conn_mk_rect[0], conn_mk_rect[3], out union_rect);

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.DilationRectangle1(union_rect, out ExpTmpOutVar_0, 1, 4);
                        union_rect.Dispose();
                        union_rect = ExpTmpOutVar_0;
                    }

                    HOperatorSet.Difference(mk_region, union_rect, out diff_rect);


                    //需要过滤边缘部分的干扰
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ClosingRectangle1(diff_rect, out ExpTmpOutVar_0, 10, 10);
                        diff_rect.Dispose();
                        diff_rect = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.OpeningRectangle1(diff_rect, out ExpTmpOutVar_0, 3, 3);
                        diff_rect.Dispose();
                        diff_rect = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Connection(diff_rect, out ExpTmpOutVar_0);
                        diff_rect.Dispose();
                        diff_rect = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(diff_rect, out ExpTmpOutVar_0, "area", "and", 10, 99999);
                        diff_rect.Dispose();
                        diff_rect = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union1(diff_rect, out ExpTmpOutVar_0);
                        diff_rect.Dispose();
                        diff_rect = ExpTmpOutVar_0;
                    }


                    HOperatorSet.SmallestRectangle1(diff_rect, out local_row1, out local_column1, out local_row2, out local_column2);

                    if (local_row1.Length == 0) return false;

                    conn_mk_rect[1].Dispose();
                    conn_mk_rect[2].Dispose();
                    HOperatorSet.GenRectangle1(out conn_mk_rect[1], row1, local_column1, row1 + img_part_height[1], local_column2);

                    HTuple mk2_row_start = local_row1 + img_part_height[1];   //第二个字码起始位置
                    HTuple mk3_row_end = row2 - img_part_height[3];
                    HTuple mid_y = (mk2_row_start + mk3_row_end) / 2;
                    HOperatorSet.GenRectangle1(out conn_mk_rect[2], mid_y - img_part_height[2] / 2, local_column1, mid_y + img_part_height[2] / 2, local_column2);

                    //移动ROI
                    HOperatorSet.MoveRegion(conn_mk_rect[0], out conn_mk_rect[0], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[1], out conn_mk_rect[1], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[2], out conn_mk_rect[2], origin_row1, origin_column1);
                    HOperatorSet.MoveRegion(conn_mk_rect[3], out conn_mk_rect[3], origin_row1, origin_column1);

                    if (display == 1)
                    {
                        HOperatorSet.SetColor(WindowHandle, "green");

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[0], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[1], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[2], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);

                        disp_rect.Dispose();
                        HOperatorSet.CopyObj(conn_mk_rect[3], out disp_rect, 1, -1);
                        HOperatorSet.DispObj(disp_rect, WindowHandle);
                    }

                }

                union_rect.Dispose();
                diff_rect.Dispose();
                disp_rect.Dispose();

                return true;

            }
            catch (Exception e)
            {
                //分割失败
                return false;
            }
        }

        /*****************************************字码模版操作函数*******************************************************************************/
        public void save_mk_gap(double gap, string location, string s_mk_count)
        {
            try
            {
                string FilePath = "D:\\标准模板库\\" + location + "\\" + s_mk_count + "\\";

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement xl_gap = new XElement("gap", gap);

                root_xel.Add(xl_gap);
                XDoc.Add(root_xel);

                string FileName = "parameter.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception)
            {


            }
        }

        public void read_mk_gap(ref double gap, string location, string s_mk_count)
        {
            try
            {
                string FilePath = "D:\\标准模板库\\" + location + "\\" + s_mk_count + "\\";
                string FileName = "parameter.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    if (root_xele.Element("gap") != null) gap = Convert.ToDouble(root_xele.Element("gap").Value);
                }
                else
                {
                    gap = 20;
                }

            }
            catch (Exception)
            {


            }
        }

        public bool save_mk_attribute(MK_ATTRIBUTE mk_para, string location, string mk_name, string s_mk_count)
        {
            bool exist = false;

            try
            {
                HTuple[] tuple = new HTuple[5];
                HTuple tupleconcat;
                string filepath, filename;

                filepath = "D:\\标准模板库\\" + location + "\\" + s_mk_count + "\\" + mk_name + "\\属性\\";
                if (!FileOP.FolderExist(filepath)) FileOP.CreateFolder(filepath);

                HOperatorSet.TupleGenConst(1, mk_para.mk_width, out tuple[0]);
                HOperatorSet.TupleGenConst(1, mk_para.mk_height, out tuple[1]);
                HOperatorSet.TupleGenConst(1, mk_para.mk_area, out tuple[2]);

                HOperatorSet.TupleConcat(tuple[0], tuple[1], out tupleconcat);
                HOperatorSet.TupleConcat(tupleconcat, tuple[2], out tupleconcat);

                filename = "mk_attribute.tup";
                HOperatorSet.WriteTuple(tupleconcat, filepath + filename);

            }
            catch (System.Exception ex)
            {

            }

            return exist;
        }
        public bool read_mk_attribute(ref MK_ATTRIBUTE mk_parameter, string location, string mk_name, string s_mk_count)
        {
            bool exist = false;

            try
            {
                string filepath, filename;
                HTuple tuple;

                filepath = "D:\\标准模板库\\" + location + "\\" + s_mk_count + "\\" + mk_name + "\\属性\\";
                filename = "mk_attribute.tup";
                if (FileOP.FileExist(filepath, filename))
                {
                    HOperatorSet.ReadTuple(filepath + filename, out tuple);

                    mk_parameter.mk_width = tuple.TupleSelect(0).ToIArr()[0];
                    mk_parameter.mk_height = tuple.TupleSelect(1).ToIArr()[0];
                    mk_parameter.mk_area = tuple.TupleSelect(2).ToIArr()[0];
                    exist = true;


                }
                else
                {
                    mk_parameter.mk_width = 10;
                    mk_parameter.mk_height = 27;
                    mk_parameter.mk_area = 0;
                }

            }
            catch (System.Exception ex)
            {

            }

            return exist;
        }

        private bool read_shape_id(string mk_name, string location, string s_mk_count, ref HTuple shape_id)
        {
            try
            {
                string filepath = "D:\\标准模板库\\" + location + "\\" + s_mk_count + "\\" + mk_name + "\\属性\\";
                string filename = "MODEL_ID.shm";
                if (FileOP.FileExist(filepath, filename))
                {
                    HOperatorSet.ReadShapeModel(filepath + filename, out shape_id);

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

        public string read_mk_product()
        {
            string ss = "";
            try
            {
                string FilePath = "D:\\生产字码\\";
                string FileName = "mk.txt";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    ss = FileOP.ReadTxt(FilePath, FileName);
                }
            }
            catch (System.Exception ex)
            {

            }

            return ss;
        }

        public bool read_model_mk_img(ref HObject model_region, string s_location, ref HObject model_img_min, string mk_name, string s_mk_count)
        {
            bool exist = false;

            try
            {
                HOperatorSet.GenEmptyObj(out model_img_min);

                string FilePath = "D:\\标准模板库\\" + s_location + "\\" + s_mk_count + "\\" + mk_name + "\\属性\\";
                string FileName = "MK_MODEL_IMG_MIN.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadImage(out model_img_min, FilePath + FileName);

                    exist = true;

                }
                else model_img_min = null;

                FileName = "MK_MODEL_REGION.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadRegion(out model_region, FilePath + FileName);
                    exist = true;

                }
            }
            catch (System.Exception ex)
            {

            }

            return exist;
        }

        public bool create_new_shape_model(string s_mk, HTuple WindowHandle)
        {
            bool results = true;

            try
            {
                MK_ATTRIBUTE parameter = new MK_ATTRIBUTE();

                HObject union_xld;
                HObject[] countor = new HObject[1];
                HTuple[] shape_id = new HTuple[5];
                HTuple hom2d;
                int mk_detect_count;
                double gap_dist = 10;
                string sub_mk = "";
                string s_location = "";
                string s_mk_count = "";

                HOperatorSet.GenEmptyObj(out union_xld);

                string[] mk_array = s_mk.Split(',');

                for (int i = 0; i < mk_array.Length; i++)
                {
                    s_location = "第" + (i + 1).ToString() + "排";

                    mk_detect_count = mk_array[i].Length;

                    s_mk_count = get_type(mk_detect_count);

                    read_mk_gap(ref gap_dist, s_location, s_mk_count);

                    shape_id = new HTuple[mk_detect_count + 1];
                    countor = new HObject[mk_detect_count + 1];

                    for (int m = 0; m < mk_detect_count; m++)
                    {
                        HOperatorSet.GenEmptyObj(out countor[m]);

                        sub_mk = s_mk.Substring(m, 1);

                        if (read_shape_id(sub_mk, s_location, s_mk_count, ref shape_id[m]))
                        {
                            countor[m].Dispose();
                            HOperatorSet.GetShapeModelContours(out countor[m], shape_id[m], 1);

                            read_mk_attribute(ref parameter, s_location, sub_mk, s_mk_count);

                            HOperatorSet.ClearShapeModel(shape_id[m]);
                        }
                        else
                        {
                            results = false;
                        }
                    }

                    if (results)
                    {
                        for (int j = 1; j < mk_detect_count; j++)
                        {
                            HOperatorSet.VectorAngleToRigid(0, 0, 0, 0, j * gap_dist, 0, out hom2d);
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.AffineTransContourXld(countor[j], out ExpTmpOutVar_0, hom2d);
                                countor[j].Dispose();
                                countor[j] = ExpTmpOutVar_0;
                            }

                            if (j == 1)
                            {
                                union_xld.Dispose();
                                HOperatorSet.Union2ClosedContoursXld(countor[j - 1], countor[j], out union_xld);
                            }
                            else
                            {
                                HOperatorSet.Union2ClosedContoursXld(union_xld, countor[j], out union_xld);
                            }
                        }

                        HOperatorSet.CreateShapeModelXld(union_xld, "auto", -3.14, 6.28, "auto", "auto", "ignore_local_polarity", 5, out global_mk_shape_id[i]);

                    }

                    HOperatorSet.SetWindowParam(WindowHandle, "flush", "true");  //open display
                    HOperatorSet.SetColor(WindowHandle, "red");
                    HOperatorSet.DispObj(union_xld, WindowHandle);
                    //HOperatorSet.WriteShapeModel(global_mk_shape_id[i], "D:\\1.shm");
                }

            }
            catch (Exception ex)
            {
                results = false;
            }

            return results;
        }

        public bool mk_set_model(string input_set_mk, HTuple WindowHandle)
        {
            try
            {
                if (input_set_mk == "") return false;

                //保存当前生产的字码
                string FilePath = "D:\\生产字码\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "mk.txt";
                FileOP.WriteTxt(FilePath + FileName, input_set_mk);

                //重新生成字码模版
                if (!create_new_shape_model(input_set_mk, WindowHandle))
                {
                    MessageBox.Show("字码模版不存在,请先新建");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return false;

            }
        }

    }

    public class CharacterMeasureParameter
    {
        public int color_img_memery;
        public int coordinate;
        public int location;
        public int mk_display_apply;
        public int mk_threshold;
        public double score;
        public double threshold;
        public double threshold2;
        public double area_select;
        public double area_select2;

        public double area_upper_precent;
        public double area_upper;

        public double ref_point_x;
        public double ref_point_y;
        public double match_x;
        public double match_y;
    };
}
