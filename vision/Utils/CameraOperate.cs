using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using vision.Data;

namespace vision
{
    class CameraOperate
    {
        private static CameraOperate _instance = null;
        public static CameraOperate GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CameraOperate();
                }
                return _instance;
            }
        }

        FileOperate FileOP = new FileOperate();

        private bool is_commect;
        public bool Is_commect { get => is_commect; }
        public bool b_init { get; set; } = false;

        public bool b_grabing { get; set; } = false;    //采集图像中

        public bool _draw_img { get; set; } = false;

        private HTuple[] AcqHandle { get; set; } = { null, null, null, null, null, null, null, null, null, null };
        public HObject _draw_roi_object, _draw_mask_roi_object;

        //ROI数据参数
        public HTuple CircleRow { get; set; } = 0;
        public HTuple CircleColumn { get; set; } = 0;
        public HTuple CircleRadius { get; set; } = 0;
        public HTuple PointRow { get; set; } = 0;
        public HTuple PointColumn { get; set; } = 0;
        public HTuple line_row1 { get; set; } = 0;
        public HTuple line_column1 { get; set; } = 0;
        public HTuple line_row2 { get; set; } = 0;
        public HTuple line_column2 { get; set; } = 0;
        public HTuple rect2_Row { get; set; } = 0;
        public HTuple rect2_Column { get; set; } = 0;
        public HTuple rect2_Phi { get; set; } = 0;
        public HTuple rect2_Length1 { get; set; } = 0;
        public HTuple rect2_Length2 { get; set; } = 0;

        //定义全局变量--相机标定信息
        public CAMERA_SCALE_INFORMATION[] camera_attributes = new CAMERA_SCALE_INFORMATION[Memery_Operate.define_camera_no];
        public CAMERA_PARAMETER[,] camera_parameter = new CAMERA_PARAMETER[Memery_Operate.define_camera_no, Memery_Operate.define_regedit_no];

        public CameraOperate()
        {
            HOperatorSet.GenEmptyObj(out _draw_roi_object);
            HOperatorSet.GenEmptyObj(out _draw_mask_roi_object);
        }

        public void _init(int program)
        {
            b_init = true;

            for (int i = 0; i < Memery_Operate.define_camera_no; i++)
            {
                camera_attributes[i] = new CAMERA_SCALE_INFORMATION();

                for (int j = 0; j < Memery_Operate.define_regedit_no; j++)
                {
                    camera_parameter[i, j] = new CAMERA_PARAMETER();

                    HOperatorSet.GenEmptyObj(out camera_parameter[i, j].regedit_image);
                }
            }

            List<string> cam_list = new List<string>();
            List<string> regedit_list = new List<string>();
            int cam_no, regedit_no;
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

                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\" + CameraName + "\\" + RegeditName + "\\Cam\\";

                    if (cam_no < Memery_Operate.define_camera_no && regedit_no < Memery_Operate.define_regedit_no)
                        read_camera_parameter(FilePath, cam_no, regedit_no);

                }

                if (cam_no < Memery_Operate.define_camera_no)
                {
                    //读取标定参数
                    read_camera_attributes(cam_no);
                    read_center_scale_information(cam_no);
                    read_self_scale_information(cam_no);
                    read_scale_information(cam_no);
                    read_scale_roi_parameter(cam_no);
                }

            }

            b_init = false;
        }

        public void read_camera_parameter(string FilePath, int camera, int regedit)
        {
            try
            {
                string FileName = "Img.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out camera_parameter[camera, regedit].regedit_image);

                    camera_parameter[camera, regedit].regedit_image.Dispose();
                    HOperatorSet.ReadImage(out camera_parameter[camera, regedit].regedit_image, FilePath + FileName);
                }

                //Cam参数
                ReadCamParameter(camera, regedit);

            }
            catch (System.Exception ex)
            {

            }
        }

        public void DrawROI(int Shape, HObject image, HTuple window, bool updata, bool mask_mode)
        {
            //draw ROI
            ROI_Control.GetInstance.draw_roi(image, Shape, mask_mode);
        }

        public void DrawROI(int Shape, ref HObject DrawedROI, HObject image, HTuple window, bool mask_mode)
        {

            //draw ROI
            HTuple Row1, Row2, Column1, Column2;

            Row1 = Column1 = 0;

            HOperatorSet.SetColor(window, "green");
            HOperatorSet.SetDraw(window, "margin");
            HOperatorSet.SetLineWidth(window, 1);

            HOperatorSet.SetWindowParam(window, "flush", "true");  //open display

            try
            {
                if (!_draw_img)
                {
                    HOperatorSet.ClearWindow(window);
                    HOperatorSet.DispObj(image, window);

                    _draw_img = true;
                    HOperatorSet.DrawRectangle1(window, out Row1, out Column1, out Row2, out Column2);
                    HOperatorSet.GenRectangle1(out DrawedROI, Row1, Column1, Row2, Column2);

                    HOperatorSet.ClearWindow(window);
                    HOperatorSet.DispObj(image, window);

                    HOperatorSet.DispRegion(DrawedROI, window);

                    _draw_img = false;

                }//if draw_ing
                else
                {

                    MessageBox.Show("请先鼠标右键释放窗口(Please click the right mouse button to release the window)");
                }
            }
            catch (HOperatorException exception)
            {
                _draw_img = false;
                MessageBox.Show(exception.Message, "HALCON Error # " + exception.GetErrorNumber());
            }
        }

        /// <summary>
        /// 返回Cam总数
        /// </summary>
        /// <returns></returns>
        public bool QueryCamera(int acquisition_interface, ref int camera_count, ref HTuple device_list, int set_camera_count, bool b_Advanced)
        {
            try
            {
                HTuple Information, _index;
                string s_interface_name;

                Information = device_list = null;

                switch (acquisition_interface)
                {
                    case 0:
                        {
                            s_interface_name = "GigEVision2";
                            break;
                        }
                    case 1:
                        {
                            s_interface_name = "USB3Vision";
                            break;
                        }
                    case 2:
                        {
                            s_interface_name = "MVision";
                            break;
                        }
                    case 3:
                        {
                            s_interface_name = "HMV3rdParty";
                            break;
                        }
                    case 4:
                        {
                            if (!GlobalVariables.analog_mode) s_interface_name = "MindVision17_X64";
                            else s_interface_name = "GigEVision2";
                            break;
                        }
                    case 5:
                        {
                            s_interface_name = "GenICamTL";
                            break;
                        }
                    default:
                        {
                            s_interface_name = "GigEVision2";
                            break;
                        }
                }

                if (s_interface_name == "GigEVision2" || s_interface_name == "GenICamTL") HOperatorSet.InfoFramegrabber(s_interface_name, "info_boards", out Information, out device_list);
                else HOperatorSet.InfoFramegrabber(s_interface_name, "device", out Information, out device_list);

                if (device_list.TupleLength() > 0)
                {
                    _index = device_list.TupleFind("default");
                    if (_index != -1) device_list = device_list.TupleRemove(_index);
                }

                camera_count = device_list.TupleLength();
                device_list = device_list.TupleSort();

                if (b_Advanced) //使用高级模式，可以不连接相机
                {
                    if (camera_count >= 0) return true;
                    else return false;
                }
                else
                {
                    if (camera_count > set_camera_count - 1) return true;
                    else return false;
                }

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);

                camera_count = 0;

                return false;
            }
        }


        private void local_openframegrabber(int acquisition_interface, HTuple camera_name, int camera_index)
        {
            try
            {
                switch (acquisition_interface)
                {
                    case 0:
                        {
                            HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", camera_name, 0, -1, out AcqHandle[camera_index]);
                            break;
                        }
                    case 1:
                        {
                            HOperatorSet.OpenFramegrabber("USB3Vision", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", camera_name, 0, -1, out AcqHandle[camera_index]);
                            break;
                        }
                    case 2:
                        {
                            HOperatorSet.OpenFramegrabber("MVision", 1, 1, 0, 0, 0, 0, "progressive", 8, "default", -1, "false", "auto", camera_name, 0, -1, out AcqHandle[camera_index]);
                            //HOperatorSet.SetFramegrabberParam(AcqHandle[camera_index], "grab_timeout", 100000);
                            break;
                        }
                    case 3:
                        {
                            HOperatorSet.OpenFramegrabber("HMV3rdParty", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", camera_name, 0, -1, out AcqHandle[camera_index]);
                            break;
                        }
                    case 4:
                        {
                            //color
                            HOperatorSet.OpenFramegrabber("MindVision17_X64", 1, 1, 0, 0, 0, 0, "progressive", 8, "BGR24", -1, "false", "auto", camera_name, 0, -1, out AcqHandle[camera_index]);
                            break;
                        }
                    case 5:
                        {
                            HOperatorSet.OpenFramegrabber("GenICamTL", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", /*"MV-CH650-90YM-M58S-NN(DA4725127)"*/camera_name, 0, -1, out AcqHandle[camera_index]);
                            break;
                        }
                    default:
                        {
                            HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", camera_name, 0, -1, out AcqHandle[camera_index]);
                            break;
                        }
                }

            }
            catch (Exception ex)
            {
                HOperatorSet.OpenFramegrabber("File", 1, 1, 0, 0, 0, 0, "default", -1, "default", -1, "default", Environment.CurrentDirectory + "\\C" + (camera_index + 1).ToString(), "default", -1, 1, out AcqHandle[camera_index]);


                MessageBox.Show(ex.Message);

            }
        }

        //连接相机失败
        private void open_camera_fail()
        {
            for (int i = 0; i < 9; i++) HOperatorSet.OpenFramegrabber("File", 1, 1, 0, 0, 0, 0, "default", -1, "default", -1, "default", Environment.CurrentDirectory + "\\C" + (i + 1).ToString(), "default", -1, 1, out AcqHandle[i]);
            is_commect = false;
        }

        public void opencamera()
        {
            try
            {

                bool time_out = false;

                int device_count, conn_count;
                HTuple device_list;

                device_count = conn_count = 0;
                device_list = null;

                //变量初始化
                HOperatorSet.SetCheck("~give_error");
                HOperatorSet.CloseAllFramegrabbers();  //close all camera 

                Thread.Sleep(100);

                if (GlobalVariables.analog_mode)
                {
                    open_camera_fail();
                    return;
                }

                //获取需要打开的Cam参数
                if (SystemConfigure.GetInstance.cam_advanced_parameter.advanced_configure_apply == 1)  //使用的高级配置参数
                {
                    while (!QueryCamera(SystemConfigure.GetInstance.cam_advanced_parameter.acquisition_interface, ref device_count, ref device_list, Memery_Operate.define_camera_no, true))
                    {
                        Thread.Sleep(1);
                        conn_count++;
                        if (conn_count > 10)
                        {
                            time_out = true;
                            break;

                        }
                    }
                    if (device_count >= 0)
                    {
                        for (int i = 0; i < Memery_Operate.define_camera_no; i++) //2023-6-23修改,使用配置个数
                        {
                            if (SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[i] == "模拟文件")   //是文件方式
                            {
                                HOperatorSet.OpenFramegrabber("File", 1, 1, 0, 0, 0, 0, "default", -1, "default", -1, "default", Environment.CurrentDirectory + "\\C" + (i + 1).ToString(), "default", -1, 1, out AcqHandle[i]);
                            }
                            else
                            {
                                //查找现在连接的Cam列表和配置的是否一致
                                if (queue_cam_exist(device_list, SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[i]))
                                {
                                    local_openframegrabber(SystemConfigure.GetInstance.cam_advanced_parameter.acquisition_interface, SystemConfigure.GetInstance.cam_advanced_parameter.camera_port[i], i);
                                }
                                else HOperatorSet.OpenFramegrabber("File", 1, 1, 0, 0, 0, 0, "default", -1, "default", -1, "default", Environment.CurrentDirectory + "\\C" + (i + 1).ToString(), "default", -1, 1, out AcqHandle[i]);

                            }

                        }

                        is_commect = true;
                    }
                    else
                    {
                        open_camera_fail();
                        is_commect = false;
                    }


                }
                else
                {
                    while (!QueryCamera(SystemConfigure.GetInstance.SysConfigurePara.acquisition_interface, ref device_count, ref device_list, Memery_Operate.define_camera_no, false))
                    {
                        Thread.Sleep(1);

                        conn_count++;
                        if (conn_count > 10)
                        {
                            time_out = true;

                            break;

                        }
                    }

                    if (device_count > 0)
                    {
                        for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                        {
                            if (device_count > i) local_openframegrabber(SystemConfigure.GetInstance.SysConfigurePara.acquisition_interface, device_list.TupleSelect(i), i);
                            else HOperatorSet.OpenFramegrabber("File", 1, 1, 0, 0, 0, 0, "default", -1, "default", -1, "default", Environment.CurrentDirectory + "\\C" + (i + 1).ToString(), "default", -1, 1, out AcqHandle[i]);
                        }

                        is_commect = true;
                    }
                    else
                    {
                        open_camera_fail();
                        is_commect = false;
                    }
                }

                //HOperatorSet.OpenFramegrabber("GenICamTL", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", "MV-CH650-90YM-M58S-NN(DA4725127)", 0, -1, out AcqHandle[0]);
            }
            catch (HOperatorException exception)
            {
                open_camera_fail();
                is_commect = false;

                UIMessageBox.ShowError("打开相机失败..." + exception.Message);

            }

        }

        private bool queue_cam_exist(HTuple all_device_list, HTuple set_cam_list)
        {
            bool flag = false;

            try
            {
                HTuple index;

                if (all_device_list != null)
                {
                    if (all_device_list.Length > 0)
                    {
                        HOperatorSet.TupleFind(all_device_list, set_cam_list, out index);
                        if (index != -1) flag = true;
                    }
                }
                else flag = true;

            }
            catch (System.Exception ex)
            {

            }

            return flag;
        }

        public void updata_camera_parameter(bool auto_mode)
        {
            try
            {
                if (auto_mode)   //只有在自动模式下才要设定触发参数
                {
                    for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                    {
                        CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[i, 0], i);

                        if (SystemConfigure.GetInstance.SysConfigurePara.trigger_mode == 1)
                        {
                            CameraOperate.GetInstance.Set_TriggerMode(1, i);

                            Thread.Sleep(1);
                        }

                    }

                }
                else
                {
                    if (SystemConfigure.GetInstance.SysConfigurePara.trigger_mode == 1)
                    {
                        for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                        {
                            CameraOperate.GetInstance.Set_TriggerMode(0, i);
                            Thread.Sleep(1);
                        }


                    }

                }
            }
            catch (System.Exception ex)
            {

            }
        }

        public void set_out(bool state)
        {
            if (state)
            {
                HOperatorSet.SetFramegrabberParam(AcqHandle[0], "StrobePolarity", "positive");
            }
            else HOperatorSet.SetFramegrabberParam(AcqHandle[0], "StrobePolarity", "negative");

        }

        //获取相机型号
        private int get_cam_product(int camera)
        {
            int product = 0;

            try
            {
                if (SystemConfigure.GetInstance.cam_advanced_parameter.advanced_configure_apply == 1)
                    product = SystemConfigure.GetInstance.cam_advanced_parameter.camera_product[camera];
                else
                    product = SystemConfigure.GetInstance.SysConfigurePara.camera_product;
            }
            catch (System.Exception ex)
            {

            }

            return product;
        }

        public void DeleteRegisterImage(int camera, int regedit_id)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";
                string FileName = "Img.bmp";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    DialogResult dr;
                    dr = MessageBox.Show("是否删除？", "删除对话框", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);

                    if (dr == DialogResult.Yes)
                    {
                        FileOP.DeleteFile(FilePath, FileName);

                        //(((GlobalVariables.ArrayListCameraMachine1[GlobalVariables.GlobalProgramNO] as ArrayList)[CameraNO] as ArrayList)[GlobalVariables.GlobalRegeditNO] as ArrayList)[0] = null;

                        MessageBox.Show("删除成功!");
                    }
                }
            }
            catch (System.Exception ex)
            {

            }

        }

        public bool SaveRegisterImage(HObject ResisterImage, int camera, int regedit_id)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";

                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "Img.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    //bool flag = UIMessageDialog.ShowMessageDialog("是否覆盖原来的注册图片", UILocalize.InfoTitle, true, UIStyle.Black);
                    bool flag = UIMessageBox.ShowAsk("是否覆盖原来的注册图片");

                    if (!flag) return false;

                    //保存文件
                    HOperatorSet.WriteImage(ResisterImage, "bmp", 0, FilePath + FileName);

                    camera_parameter[camera, regedit_id].regedit_image.Dispose();
                    HOperatorSet.CopyObj(ResisterImage, out camera_parameter[camera, regedit_id].regedit_image, 1, -1);

                    UIMessageBox.ShowInfo("保存成功");
                    return true;

                }
                else  //不存在文件夹，直接保存
                {
                    HOperatorSet.WriteImage(ResisterImage, "bmp", 0, FilePath + FileName);

                    camera_parameter[camera, regedit_id].regedit_image.Dispose();
                    HOperatorSet.CopyObj(ResisterImage, out camera_parameter[camera, regedit_id].regedit_image, 1, -1);

                    //UIMessageDialog.ShowMessageDialog("保存成功", UILocalize.InfoTitle, false, UIStyle.Green);
                    UIMessageBox.ShowInfo("保存成功");
                    return true;
                }



            }
            catch (System.Exception ex)
            {
                //UIMessageDialog.ShowMessageDialog("保存失败:" + ex.Message, UILocalize.InfoTitle, false, UIStyle.Red);
                UIMessageBox.ShowError("保存失败");
                return false;
            }

        }

        public bool img_is_color(HObject origin_img)
        {
            bool is_color = false;

            try
            {
                HTuple channels;

                HOperatorSet.CountChannels(origin_img, out channels); //获取图片是黑白的还是彩色的

                if (channels == 3) is_color = true;
            }
            catch (System.Exception ex)
            {

            }

            return is_color;
        }

        public bool ReadRegisterImage(ref HObject ResisterImage, HTuple WinHandle, int camera, int regedit_id, bool Display)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";
                string FileName = "Img.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.GenEmptyObj(out ResisterImage);
                    ResisterImage.Dispose();

                    if (GlobalVariables.High_SpeedMode) HOperatorSet.CopyObj(camera_parameter[camera, regedit_id].regedit_image, out ResisterImage, 1, -1);
                    else HOperatorSet.ReadImage(out ResisterImage, FilePath + FileName);

                    if (Display)
                    {
                        HOperatorSet.SetWindowParam(WinHandle, "flush", "true");
                        HOperatorSet.ClearWindow(WinHandle);
                        HOperatorSet.DispObj(ResisterImage, WinHandle);
                    }
                    return true;

                }
                else
                {
                    if (Display)
                    {
                        HOperatorSet.SetWindowParam(WinHandle, "flush", "true");
                        HOperatorSet.ClearWindow(WinHandle);
                    }
                    return false;
                }

            }
            catch (HOperatorException exception)
            {

                if (Display) HOperatorSet.ClearWindow(WinHandle);
                return false;
            }

        }

        public bool display_template_img(HTuple WinHandle, int camera, int regedit_id, int color_memery, HWindow_Final view_port)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";
                string FileName = "Img.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (color_memery == 0)  //显示原始图片
                    {
                        common_memory.GetInstance.template_img[0].Dispose();
                        HOperatorSet.CopyObj(camera_parameter[camera, regedit_id].regedit_image, out common_memory.GetInstance.template_img[0], 1, -1);
                    }

                    HOperatorSet.SetWindowParam(WinHandle, "flush", "true");  //open display
                    HOperatorSet.ClearWindow(WinHandle);
                    view_port.var_add_image(common_memory.GetInstance.template_img[color_memery]);
                    HOperatorSet.DispObj(common_memory.GetInstance.template_img[color_memery], WinHandle);

                    return true;

                }
                else
                {

                    HOperatorSet.SetWindowParam(WinHandle, "flush", "true");  //open display
                    HOperatorSet.ClearWindow(WinHandle);
                    view_port.ClearWindow();
                    return false;
                }

            }
            catch (HOperatorException exception)
            {

                HOperatorSet.ClearWindow(WinHandle);

                return false;
            }

        }

        public bool display_template_img(ref HObject imag, HTuple WinHandle, int camera, int regedit_id, HWindow_Final view_port)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";
                string FileName = "Img.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    imag.Dispose();
                    HOperatorSet.CopyObj(camera_parameter[camera, regedit_id].regedit_image, out imag, 1, -1);

                    HOperatorSet.SetWindowParam(WinHandle, "flush", "true");  //open display
                    HOperatorSet.ClearWindow(WinHandle);
                    view_port.var_add_image(imag);
                    HOperatorSet.DispObj(imag, WinHandle);

                    return true;

                }
                else
                {

                    HOperatorSet.SetWindowParam(WinHandle, "flush", "true");  //open display
                    HOperatorSet.ClearWindow(WinHandle);
                    view_port.ClearWindow();
                    return false;
                }

            }
            catch (HOperatorException exception)
            {

                HOperatorSet.ClearWindow(WinHandle);

                return false;
            }

        }


        public bool ReadRegisterImage_color_mode(ref HObject[] ResisterImage, HTuple WinHandle, int camera, int regedit_id, bool Display, int color_memery, HWindow_Final view_port)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";
                string FileName = "Img.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    if (Display)
                    {
                        HOperatorSet.SetWindowParam(WinHandle, "flush", "true");  //open display
                        HOperatorSet.ClearWindow(WinHandle);

                        view_port.var_add_image(ResisterImage[color_memery]);
                        HOperatorSet.DispObj(ResisterImage[color_memery], WinHandle);
                    }

                    return true;

                }
                else
                {

                    if (Display) HOperatorSet.ClearWindow(WinHandle);

                    return false;
                }

            }
            catch (HOperatorException exception)
            {

                if (Display) HOperatorSet.ClearWindow(WinHandle);

                return false;
            }

        }


        public bool GrabImage(ref HObject NewImage, int CamAcqMode, int camera, double img_rotato)
        {
            bool Flag = true;
            try
            {
                NewImage.Dispose();

                if (CamAcqMode == 0) HOperatorSet.GrabImage(out NewImage, AcqHandle[camera]);
                else HOperatorSet.GrabImageAsync(out NewImage, AcqHandle[camera], -1);

                if (img_rotato != 0)
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.RotateImage(NewImage, out ExpTmpOutVar_0, img_rotato, "constant");
                    NewImage.Dispose();
                    NewImage = ExpTmpOutVar_0;
                }
            }

            catch (HOperatorException ex)
            {
                Flag = false;
            }
            return Flag;
        }

        public bool run_color_trans_img(ref HObject[] NewImage)
        {
            //NewImage[0]:原始图片
            //NewImage[1]:gray
            //NewImage[2]:r
            //NewImage[3]:g
            //NewImage[4]:b
            //NewImage[5]:h
            //NewImage[6]:s
            //NewImage[7]:v

            bool Flag = true;

            try
            {

                NewImage[1].Dispose();
                NewImage[2].Dispose();
                NewImage[3].Dispose();
                NewImage[4].Dispose();
                NewImage[5].Dispose();
                NewImage[6].Dispose();
                NewImage[7].Dispose();

                if (img_is_color(NewImage[0]))     //是彩色图像
                {
                    HOperatorSet.Rgb1ToGray(NewImage[0], out NewImage[1]);
                    HOperatorSet.Decompose3(NewImage[0], out NewImage[2], out NewImage[3], out NewImage[4]);
                    HOperatorSet.TransFromRgb(NewImage[2], NewImage[3], NewImage[4], out NewImage[5], out NewImage[6], out NewImage[7], "hsv");
                }
            }
            catch (HOperatorException exception)
            {
                Flag = false;
            }
            return Flag;
        }
        public void set_trigger(int CamNO)
        {
            try
            {
                HOperatorSet.SetFramegrabberParam(AcqHandle[CamNO], "TriggerSoftware", "true");
            }
            catch (System.Exception ex)
            {

            }
        }
        public bool Set_CamShutter(CAMERA_PARAMETER parameter, int camera)
        {
            bool Flag = true;
            try
            {

                double shutter = parameter.shutter;
                double gain = parameter.gain;

                switch (get_cam_product(camera))
                {
                    case 0:   //大恒
                    case 1:   //海康
                        {
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "ExposureTime", shutter);
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "Gain", gain);
                            break;
                        }
                    case 2:  //巴斯勒
                        {
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "ExposureTimeAbs", shutter);
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "GainRaw", (int)gain);
                            break;
                        }
                    case 3:  //大华
                        {
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "ExposureTime", shutter);
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "GainRaw", gain);
                            break;
                        }
                    case 4:  //迈德威视
                        {
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "shutter", (int)shutter);
                            HOperatorSet.SetFramegrabberParam(AcqHandle[camera], "gain", gain);
                            break;
                        }
                }

            }
            catch (HOperatorException exception)
            {
                Flag = false;
            }
            return Flag;

        }

        public void RotateGrabImage(HObject image, out HObject new_image, double rorate)
        {
            try
            {
                HOperatorSet.RotateImage(image, out new_image, rorate, "constant");
            }
            catch (System.Exception ex)
            {
                new_image = image;
            }
        }
        public void OffsetGrabImage(ref HObject image, double offset_x, double offset_y)
        {
            try
            {
                HTuple width, height;
                HOperatorSet.GetImageSize(image, out width, out height);

                HOperatorSet.TileImagesOffset(image, out image, offset_y, offset_x, -1, -1, -1, -1, width, height);
            }
            catch (System.Exception ex)
            {

            }
        }
        /// <summary>
        /// mode=0 内部触发 mode=1 外部触发
        /// CamNO=0 Cam1 CamNO=1 Cam2
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        public bool Set_TriggerMode(int trigger_mode, int CamNO)
        {
            bool Flag = true;
            try
            {
                //Off   On
                if (trigger_mode == 0)
                {
                    HOperatorSet.SetFramegrabberParam(AcqHandle[CamNO], "TriggerSource", "Software");
                    HOperatorSet.SetFramegrabberParam(AcqHandle[CamNO], "TriggerMode", "On");

                }
                else
                {
                    HOperatorSet.SetFramegrabberParam(AcqHandle[CamNO], "TriggerSource", "Line0");
                    HOperatorSet.SetFramegrabberParam(AcqHandle[CamNO], "TriggerMode", "On");
                }

                HOperatorSet.GrabImageStart(AcqHandle[CamNO], -1);
            }
            catch (HOperatorException exception)
            {
                Flag = false;
            }
            return Flag;

        }

        public bool SetImageSize(int HorizontalResolution, int HorizontalOffset, int CamNO)
        {
            bool flag = true;
            try
            {

                HOperatorSet.SetFramegrabberParam(AcqHandle[CamNO], "vertical_resolution", HorizontalResolution);
                HOperatorSet.SetFramegrabberParam(AcqHandle[CamNO], "vertical_offset", HorizontalOffset);

            }
            catch (HOperatorException exception)
            {
                MessageBox.Show(exception.Message, "HALCON Error # " + exception.GetErrorNumber());
                flag = false;
            }
            return flag;

        }

        public void CloseCamera()
        {
            try
            {
                HOperatorSet.CloseAllFramegrabbers();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public bool ReleaseGrabImage(int CamNO)
        {

            HObject image1;
            bool Flag = true;
            try
            {

                //HOperatorSet.GrabImage(out image1, AcqHandle[CamNO]);

            }

            catch (HOperatorException exception)
            {
                //MessageBox.Show(exception.Message, "HALCON Error # " + exception.GetErrorNumber());
                Flag = false;
            }
            return Flag;
        }

        public void SaveCamParameter(int camera, int regedit_id)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement shutter = new XElement("shutter", camera_parameter[camera, regedit_id].shutter);
                XElement gain = new XElement("gain", camera_parameter[camera, regedit_id].gain);
                XElement ImageRotate = new XElement("ImageRotate", camera_parameter[camera, regedit_id].ImageRotate);
                XElement DelayTime = new XElement("DelayTime", camera_parameter[camera, regedit_id].DelayTime);

                root_xel.Add(shutter);
                root_xel.Add(gain);
                root_xel.Add(ImageRotate);
                root_xel.Add(DelayTime);

                XDoc.Add(root_xel);

                string FileName = "camera_parameter.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {

            }

        }

        public void get_parameter(ref CAMERA_PARAMETER parameter, int camera, int regedit)
        {
            parameter.shutter = camera_parameter[camera, regedit].shutter;
            parameter.gain = camera_parameter[camera, regedit].gain;
            parameter.ImageRotate = camera_parameter[camera, regedit].ImageRotate;
            parameter.DelayTime = camera_parameter[camera, regedit].DelayTime;
        }

        public void ReadCamParameter(int camera, int regedit_id)
        {
            try
            {
                if (!b_init && GlobalVariables.High_SpeedMode) return;


                string CamName = "Cam" + (camera + 1).ToString();
                string RegeName = "Regedit" + (regedit_id + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";
                string FileName = "camera_parameter.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    if (root_xele.Element("shutter") != null) camera_parameter[camera, regedit_id].shutter = Convert.ToDouble(root_xele.Element("shutter").Value);
                    if (root_xele.Element("gain") != null) camera_parameter[camera, regedit_id].gain = Convert.ToDouble(root_xele.Element("gain").Value);
                    if (root_xele.Element("ImageRotate") != null) camera_parameter[camera, regedit_id].ImageRotate = Convert.ToDouble(root_xele.Element("ImageRotate").Value);
                    if (root_xele.Element("DelayTime") != null) camera_parameter[camera, regedit_id].DelayTime = Convert.ToInt16(root_xele.Element("DelayTime").Value);
                }


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public void save_img2(HObject image, string lot, int camera, int regedit)
        {
            try
            {
                string FileName = "";

                if (lot == "") lot = "未扫描条码";

                string FilePath = "D:\\图片\\" + lot + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);


                if (camera == 0)
                {
                    switch (regedit)
                    {
                        case 0:
                            {
                                FileName = "SourceImage1_Cam1.jpeg";
                                break;
                            }
                        case 1:
                            {
                                FileName = "SourceImage2_Cam1.jpeg";
                                break;
                            }
                        case 2:
                            {
                                FileName = "SourceImage3_Cam1.jpeg";
                                break;
                            }
                        case 3:
                            {
                                FileName = "SourceImage4_Cam1.jpeg";
                                break;
                            }
                        default: break;
                    }
                }
                else if (camera == 1)
                {
                    switch (regedit)
                    {
                        case 0:
                            {
                                FileName = "SourceImage1_Cam2.jpeg";
                                break;
                            }
                        case 1:
                            {
                                FileName = "SourceImage2_Cam2.jpeg";
                                break;
                            }
                        case 2:
                            {
                                FileName = "SourceImage3_Cam2.jpeg";
                                break;
                            }
                        case 3:
                            {
                                FileName = "SourceImage4_Cam2.jpeg";
                                break;
                            }
                        default: break;
                    }
                }
                HOperatorSet.WriteImage(image, "jpeg", 0, FilePath + FileName);


            }
            catch (System.Exception ex)
            {

            }

        }

        public void SaveImage(HObject image, int camera, bool state, int save_img_day_limit, int save_path)
        {
            try
            {
                string img_class, save_root_path, FileName;
                save_root_path = img_class  = "";

                DateTime ts = DateTime.Now;
                string RunData = ts.ToString("yyyy-MM-dd");
                string RunTime = ts.ToString("HH-mm-ss") + "-" + ts.Millisecond.ToString("000");
                string cam_name = "相机" + (camera + 1).ToString();
      
                img_class = state ? "OK图片" : "NG图片";
                FileName =RunTime + ".jpeg";
        
                if (save_path == 0) save_root_path = "C:\\";
                else if (save_path == 1) save_root_path = "D:\\";
                else if (save_path == 2) save_root_path = "E:\\";
                else if (save_path == 3) save_root_path = "F:\\";
                else if (save_path == 4) save_root_path = "G:\\";

                string FilePath = save_root_path + "\\图片记录\\" + RunData + "\\" + GlobalVariables.global_input_varible.program_name + "\\" + cam_name  + "\\" + img_class + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                try
                {
                    HOperatorSet.WriteImage(image, "jpeg", 0, FilePath + FileName);
                }
                catch (Exception)
                {

                }

            }
            catch (System.Exception ex)
            {

            }

        }

        public void check_save_folder(int save_path, int save_img_day_limit)
        {
            try
            {
                List<string> folderlist = new List<string>();
                List<string> filelist = new List<string>();

                string save_root_path = "";

                if (save_path == 0) save_root_path = "C:\\";
                else if (save_path == 1) save_root_path = "D:\\";
                else if (save_path == 2) save_root_path = "E:\\";
                else if (save_path == 3) save_root_path = "F:\\";
                else if (save_path == 4) save_root_path = "G:\\";

                //判断有没有超过10个文件夹，超过则将最早的记录删除
                string FilePath = save_root_path + "导出数据\\图片记录\\";
                FileOP.GetFolderName(FilePath, ref folderlist);
                if (folderlist.Count > save_img_day_limit) FileOP.DeleteFolder(FilePath + "\\" + folderlist[0]);
            }
            catch (Exception)
            {

            }
        }

        public void save_ai_img(HObject img, bool results, int camera)
        {
            try
            {
                DateTime ts = DateTime.Now;
                string RunData = ts.ToString("yyyy-MM-dd");
                string RunTime = ts.ToString("HH-mm-ss") + "-" + ts.Millisecond.ToString("000");

                string CamName = "相机" + (camera + 1).ToString();
                string s_results = results ? "OK" : "NG";
                string FilePath = "E:\\AI训练图\\" + CamName + "\\" + s_results + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = RunTime + ".png";

                try
                {
                    HOperatorSet.WriteImage(img, "png", 0, FilePath + FileName);
                }
                catch (Exception)
                {
                }

            }
            catch (Exception)
            {

            }
        }

        //图片另存为
        public void image_save_as(HObject Image, string FilePath)
        {
            try
            {
                HOperatorSet.WriteImage(Image, "bmp", 0, FilePath);
            }
            catch (Exception)
            {


            }
        }


        public void SaveRegisterImage_scale(HObject ResisterImage, int CameraNO, int RegeNO)
        {
            try
            {
                string CamName = "Cam" + (CameraNO + 1).ToString();
                string RegeName = "Regedit" + (RegeNO + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + CamName + "\\" + RegeName + "\\Cam\\";

                //CamFilePath = GlobalVariables.GlobalParamPath + "Cam\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "Img.bmp";

                HOperatorSet.WriteImage(ResisterImage, "bmp", 0, FilePath + FileName);


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }

        //标定信息参数部分功能
        public void save_scale_information(int camera)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\configure\\scale\\" + CamName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("parameter");

                XElement scale_algorithm = new XElement("scale_algorithm", camera_attributes[camera].scale_algorithm);
                XElement edge_strength = new XElement("edge_strength", camera_attributes[camera].edge_strength);
                XElement detect_pixel_x = new XElement("detect_pixel_x", camera_attributes[camera].detect_pixel_x);
                XElement detect_pixel_y = new XElement("detect_pixel_y", camera_attributes[camera].detect_pixel_y);
                XElement stand_x = new XElement("stand_x", camera_attributes[camera].stand_x);
                XElement stand_y = new XElement("stand_y", camera_attributes[camera].stand_y);
                XElement x_scale_data = new XElement("x_scale_data", camera_attributes[camera].x_scale_data);
                XElement y_scale_data = new XElement("y_scale_data", camera_attributes[camera].y_scale_data);

                root_xel.Add(scale_algorithm);
                root_xel.Add(edge_strength);
                root_xel.Add(detect_pixel_x);
                root_xel.Add(detect_pixel_y);
                root_xel.Add(stand_x);
                root_xel.Add(stand_y);
                root_xel.Add(x_scale_data);
                root_xel.Add(y_scale_data);

                XDoc.Add(root_xel);

                string FileName = "scale_data.xml";
                XDoc.Save(FilePath + FileName);


            }
            catch (System.Exception ex)
            {

            }
        }

        public void read_scale_information(int camera)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\configure\\scale\\" + CamName + "\\";
                string FileName = "scale_data.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    if (root_xele.Element("scale_algorithm") != null) camera_attributes[camera].scale_algorithm = Convert.ToInt16(root_xele.Element("scale_algorithm").Value);
                    if (root_xele.Element("edge_strength") != null) camera_attributes[camera].edge_strength = Convert.ToInt16(root_xele.Element("edge_strength").Value);
                    if (root_xele.Element("detect_pixel_x") != null) camera_attributes[camera].detect_pixel_x = Convert.ToDouble(root_xele.Element("detect_pixel_x").Value);
                    if (root_xele.Element("detect_pixel_y") != null) camera_attributes[camera].detect_pixel_y = Convert.ToDouble(root_xele.Element("detect_pixel_y").Value);
                    if (root_xele.Element("stand_x") != null) camera_attributes[camera].stand_x = Convert.ToDouble(root_xele.Element("stand_x").Value);
                    if (root_xele.Element("stand_y") != null) camera_attributes[camera].stand_y = Convert.ToDouble(root_xele.Element("stand_y").Value);
                    if (root_xele.Element("x_scale_data") != null) camera_attributes[camera].x_scale_data = Convert.ToDouble(root_xele.Element("x_scale_data").Value);
                    if (root_xele.Element("y_scale_data") != null) camera_attributes[camera].y_scale_data = Convert.ToDouble(root_xele.Element("y_scale_data").Value);

                }

            }
            catch (System.Exception ex)
            {

            }

        }

        //保存9点标定硬件参数信息
        public void save_camera_attributes(int camera)
        {
            try
            {

                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + CamName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement lens_focal = new XElement("lens_focal", camera_attributes[camera].lens_focal);
                XElement pixel_size_x = new XElement("pixel_size_x", camera_attributes[camera].pixel_size_x);
                XElement pixel_size_y = new XElement("pixel_size_y", camera_attributes[camera].pixel_size_y);
                XElement image_size_x = new XElement("image_size_x", camera_attributes[camera].image_size_x);
                XElement image_size_y = new XElement("image_size_y", camera_attributes[camera].image_size_y);

                root_xel.Add(lens_focal);
                root_xel.Add(pixel_size_x);
                root_xel.Add(pixel_size_y);
                root_xel.Add(image_size_x);
                root_xel.Add(image_size_y);

                XDoc.Add(root_xel);

                string FileName = "camera_attribute.xml";
                XDoc.Save(FilePath + FileName);

                //组合CamScale信息
                HOperatorSet.TupleConcat(camera_attributes[camera].lens_focal / 1000, 0, out camera_attributes[camera].CameraParam);  //镜头焦距  0：远心镜头
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].pixel_size_x / 1000000, out camera_attributes[camera].CameraParam);  //像元尺寸X
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].pixel_size_y / 1000000, out camera_attributes[camera].CameraParam);  //像元尺寸Y                                        
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_x / 2, out camera_attributes[camera].CameraParam);
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_y / 2, out camera_attributes[camera].CameraParam);
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_x, out camera_attributes[camera].CameraParam);
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_y, out camera_attributes[camera].CameraParam);

            }
            catch (System.Exception ex)
            {

            }
        }

        //读取9点标定硬件参数信息
        public void read_camera_attributes(int camera)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + CamName + "\\";
                string FileName = "camera_attribute.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("lens_focal") != null) camera_attributes[camera].lens_focal = Convert.ToInt16(root_xele.Element("lens_focal").Value);
                    if (root_xele.Element("pixel_size_x") != null) camera_attributes[camera].pixel_size_x = Convert.ToDouble(root_xele.Element("pixel_size_x").Value);
                    if (root_xele.Element("pixel_size_y") != null) camera_attributes[camera].pixel_size_y = Convert.ToDouble(root_xele.Element("pixel_size_y").Value);
                    if (root_xele.Element("image_size_x") != null) camera_attributes[camera].image_size_x = Convert.ToInt16(root_xele.Element("image_size_x").Value);
                    if (root_xele.Element("image_size_y") != null) camera_attributes[camera].image_size_y = Convert.ToInt16(root_xele.Element("image_size_y").Value);
                }

                //组合CamScale信息
                HOperatorSet.TupleConcat(camera_attributes[camera].lens_focal / 1000, 0, out camera_attributes[camera].CameraParam);  //镜头焦距  0：远心镜头
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].pixel_size_x / 1000000, out camera_attributes[camera].CameraParam);  //像元尺寸X
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].pixel_size_y / 1000000, out camera_attributes[camera].CameraParam);  //像元尺寸Y                                        
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_x / 2, out camera_attributes[camera].CameraParam);
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_y / 2, out camera_attributes[camera].CameraParam);
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_x, out camera_attributes[camera].CameraParam);
                HOperatorSet.TupleConcat(camera_attributes[camera].CameraParam, camera_attributes[camera].image_size_y, out camera_attributes[camera].CameraParam);

                //读取Scale信息
                FileName = "scale_vector_pos.tup";
                if (FileOP.FileExist(FilePath, FileName)) HOperatorSet.ReadTuple(FilePath + FileName, out camera_attributes[camera].scale_vector_pose);
                else camera_attributes[camera].scale_vector_pose = null;

            }
            catch (System.Exception ex)
            {

            }
        }

        //保存旋转中心标定信息
        public void save_center_scale_information(int camera)
        {
            try
            {
                string txt_data = "";
                string cam_name = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + cam_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement center_scale_apply = new XElement("center_scale_apply", camera_attributes[camera].center_scale_apply);
                XElement center_init_x = new XElement("center_init_x", camera_attributes[camera].center_init_x);
                XElement center_init_y = new XElement("center_init_y", camera_attributes[camera].center_init_y);
                XElement center_init_a = new XElement("center_init_a", camera_attributes[camera].center_init_a);
                XElement center_rotato_x = new XElement("center_rotato_x", camera_attributes[camera].center_rotato_x);
                XElement center_rotato_y = new XElement("center_rotato_y", camera_attributes[camera].center_rotato_y);
                XElement center_rotato_a = new XElement("center_rotato_a", camera_attributes[camera].center_rotato_a);
                XElement center_calculate_x = new XElement("center_calculate_x", camera_attributes[camera].center_calculate_x);
                XElement center_calculate_y = new XElement("center_calculate_y", camera_attributes[camera].center_calculate_y);

                root_xel.Add(center_scale_apply);
                root_xel.Add(center_init_x);
                root_xel.Add(center_init_y);
                root_xel.Add(center_init_a);
                root_xel.Add(center_rotato_x);
                root_xel.Add(center_rotato_y);
                root_xel.Add(center_rotato_a);
                root_xel.Add(center_calculate_x);
                root_xel.Add(center_calculate_y);

                XDoc.Add(root_xel);

                string FileName = "center_scale.xml";
                XDoc.Save(FilePath + FileName);


            }
            catch (Exception)
            {

            }
        }

        //读取旋转中心标定信息
        public void read_center_scale_information(int camera)
        {
            try
            {
                string cam_name = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + cam_name + "\\";
                string FileName = "center_scale.xml";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("center_scale_apply") != null) camera_attributes[camera].center_scale_apply = Convert.ToInt16(root_xele.Element("center_scale_apply").Value);
                    if (root_xele.Element("center_init_x") != null) camera_attributes[camera].center_init_x = Convert.ToDouble(root_xele.Element("center_init_x").Value);
                    if (root_xele.Element("center_init_y") != null) camera_attributes[camera].center_init_y = Convert.ToDouble(root_xele.Element("center_init_y").Value);
                    if (root_xele.Element("center_init_a") != null) camera_attributes[camera].center_init_a = Convert.ToDouble(root_xele.Element("center_init_a").Value);
                    if (root_xele.Element("center_rotato_x") != null) camera_attributes[camera].center_rotato_x = Convert.ToDouble(root_xele.Element("center_rotato_x").Value);
                    if (root_xele.Element("center_rotato_y") != null) camera_attributes[camera].center_rotato_y = Convert.ToDouble(root_xele.Element("center_rotato_y").Value);
                    if (root_xele.Element("center_rotato_a") != null) camera_attributes[camera].center_rotato_a = Convert.ToDouble(root_xele.Element("center_rotato_a").Value);
                    if (root_xele.Element("center_calculate_x") != null) camera_attributes[camera].center_calculate_x = Convert.ToDouble(root_xele.Element("center_calculate_x").Value);
                    if (root_xele.Element("center_calculate_y") != null) camera_attributes[camera].center_calculate_y = Convert.ToDouble(root_xele.Element("center_calculate_y").Value);
                }

            }
            catch (Exception)
            {

            }
        }


        //保存自学习标定信息
        public void save_self_scale_information(int camera)
        {
            try
            {
                string txt_data = "";
                string cam_name = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + cam_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);


                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement self_scale_cam_x = new XElement("self_scale_cam_x", camera_attributes[camera].self_scale_cam_x);
                XElement self_scale_cam_y = new XElement("self_scale_cam_y", camera_attributes[camera].self_scale_cam_y);
                XElement self_scale_cam_a = new XElement("self_scale_cam_a", camera_attributes[camera].self_scale_cam_a);
                XElement self_scale_robot_x = new XElement("self_scale_robot_x", camera_attributes[camera].self_scale_robot_x);
                XElement self_scale_robot_y = new XElement("self_scale_robot_y", camera_attributes[camera].self_scale_robot_y);
                XElement self_scale_robot_a = new XElement("self_scale_robot_a", camera_attributes[camera].self_scale_robot_a);

                root_xel.Add(self_scale_cam_x);
                root_xel.Add(self_scale_cam_y);
                root_xel.Add(self_scale_cam_a);
                root_xel.Add(self_scale_robot_x);
                root_xel.Add(self_scale_robot_y);
                root_xel.Add(self_scale_robot_a);

                XDoc.Add(root_xel);

                string FileName = "self_scale.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception)
            {

            }
        }

        //读取自学习标定信息
        public void read_self_scale_information(int camera)
        {
            try
            {
                string cam_name = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + cam_name + "\\";
                string FileName = "self_scale.xml";

                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("self_scale_cam_x") != null) camera_attributes[camera].self_scale_cam_x = Convert.ToDouble(root_xele.Element("self_scale_cam_x").Value);
                    if (root_xele.Element("self_scale_cam_y") != null) camera_attributes[camera].self_scale_cam_y = Convert.ToDouble(root_xele.Element("self_scale_cam_y").Value);
                    if (root_xele.Element("self_scale_cam_a") != null) camera_attributes[camera].self_scale_cam_a = Convert.ToDouble(root_xele.Element("self_scale_cam_a").Value);
                    if (root_xele.Element("self_scale_robot_x") != null) camera_attributes[camera].self_scale_robot_x = Convert.ToDouble(root_xele.Element("self_scale_robot_x").Value);
                    if (root_xele.Element("self_scale_robot_y") != null) camera_attributes[camera].self_scale_robot_y = Convert.ToDouble(root_xele.Element("self_scale_robot_y").Value);
                    if (root_xele.Element("self_scale_robot_a") != null) camera_attributes[camera].self_scale_robot_a = Convert.ToDouble(root_xele.Element("self_scale_robot_a").Value);
                }

            }
            catch (Exception)
            {

            }
        }

        public void save_scale_roi_parameter(HObject ROI, int camera)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\configure\\scale\\" + CamName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "save_roi.reg";
                HOperatorSet.WriteRegion(ROI, FilePath + FileName);
                camera_attributes[camera].ROI = ROI;

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                XElement Rectangle2_Row = new XElement("Rectangle2_Row", camera_attributes[camera].Rectangle2_Row);
                XElement Rectangle2_Column = new XElement("Rectangle2_Column", camera_attributes[camera].Rectangle2_Column);
                XElement Rectangle2_Phi = new XElement("Rectangle2_Phi", camera_attributes[camera].Rectangle2_Phi);
                XElement Rectangle2_Length1 = new XElement("Rectangle2_Length1", camera_attributes[camera].Rectangle2_Length1);
                XElement Rectangle2_Length2 = new XElement("Rectangle2_Length2", camera_attributes[camera].Rectangle2_Length2);

                root_xel.Add(Rectangle2_Row);
                root_xel.Add(Rectangle2_Column);
                root_xel.Add(Rectangle2_Phi);
                root_xel.Add(Rectangle2_Length1);
                root_xel.Add(Rectangle2_Length2);

                XDoc.Add(root_xel);

                FileName = "scale_roi_parameter.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (System.Exception ex)
            {

            }


        }

        public void read_scale_roi_parameter(int camera)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\configure\\scale\\" + CamName + "\\";
                string FileName = "save_roi.reg";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadRegion(out camera_attributes[camera].ROI, FilePath + FileName);

                }
                else
                {
                    camera_attributes[camera].ROI = null;
                }

                FileName = "scale_roi_parameter.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);

                    var root_xele = xDoc.Root;

                    if (root_xele.Element("Rectangle2_Row") != null) camera_attributes[camera].Rectangle2_Row = Convert.ToDouble(root_xele.Element("Rectangle2_Row").Value);
                    if (root_xele.Element("Rectangle2_Column") != null) camera_attributes[camera].Rectangle2_Column = Convert.ToDouble(root_xele.Element("Rectangle2_Column").Value);
                    if (root_xele.Element("Rectangle2_Phi") != null) camera_attributes[camera].Rectangle2_Phi = Convert.ToDouble(root_xele.Element("Rectangle2_Phi").Value);
                    if (root_xele.Element("Rectangle2_Length1") != null) camera_attributes[camera].Rectangle2_Length1 = Convert.ToDouble(root_xele.Element("Rectangle2_Length1").Value);
                    if (root_xele.Element("Rectangle2_Length2") != null) camera_attributes[camera].Rectangle2_Length2 = Convert.ToDouble(root_xele.Element("Rectangle2_Length2").Value);
                }
            }
            catch (HOperatorException exception)
            {

            }
        }

        public double edge_calculate_scale(HObject image, HTuple WindowHandle, ref CAMERA_SCALE_INFORMATION scale_parameter, int camera)
        {
            double detect_value = 0;

            try
            {
                HObject ReduceImage;
                HTuple ImgWidht, ImgHeight, EdgeMeasureHandle;
                HTuple EdgeRow, EdgeColumn, EdgeAmplitude, EdgeDistance;

                HOperatorSet.GenEmptyObj(out ReduceImage);

                HOperatorSet.SetColor(WindowHandle, "green");
                HOperatorSet.SetDraw(WindowHandle, "margin");
                HOperatorSet.SetLineWidth(WindowHandle, 1);

                ReduceImage.Dispose();
                HOperatorSet.ReduceDomain(image, _draw_roi_object, out ReduceImage);

                ////edgepos
                HOperatorSet.GetImageSize(ReduceImage, out ImgWidht, out ImgHeight);

                HOperatorSet.GenMeasureRectangle2(scale_parameter.Rectangle2_Row, scale_parameter.Rectangle2_Column, scale_parameter.Rectangle2_Phi, scale_parameter.Rectangle2_Length1, scale_parameter.Rectangle2_Length2, ImgWidht, ImgHeight, "nearest_neighbor", out EdgeMeasureHandle);
                HOperatorSet.MeasurePos(ReduceImage, EdgeMeasureHandle, 5, scale_parameter.edge_strength, "all", "all", out EdgeRow, out EdgeColumn, out EdgeAmplitude, out EdgeDistance);
                HOperatorSet.CloseMeasure(EdgeMeasureHandle);

                //获取边缘条数
                int Count = EdgeRow.Length;

                if (Count >= 2)
                {
                    //找到的边缘条数
                    HOperatorSet.DistancePp(EdgeRow[0], EdgeColumn[0], EdgeRow[Count - 1], EdgeColumn[Count - 1], out EdgeDistance);

                    if (EdgeDistance.Length == 0) EdgeDistance = 0;

                    detect_value = EdgeDistance.ToDArr()[0];

                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    ///显示Cross
                    HOperatorSet.DispCross(WindowHandle, EdgeRow[0], EdgeColumn[0], 3, scale_parameter.Rectangle2_Phi);
                    HOperatorSet.DispCross(WindowHandle, EdgeRow[Count - 1], EdgeColumn[Count - 1], 3, scale_parameter.Rectangle2_Phi);
                    //显示Line
                    HOperatorSet.DispRectangle2(WindowHandle, EdgeRow[0], EdgeColumn[0], scale_parameter.Rectangle2_Phi, 0, scale_parameter.Rectangle2_Length2);
                    HOperatorSet.DispRectangle2(WindowHandle, EdgeRow[Count - 1], EdgeColumn[Count - 1], scale_parameter.Rectangle2_Phi, 0, scale_parameter.Rectangle2_Length2);


                }
                else
                {
                    HOperatorSet.SetColor(WindowHandle, "red");
                }

                HOperatorSet.DispObj(_draw_roi_object, WindowHandle);
            }
            catch (System.Exception ex)
            {

            }

            return detect_value;
        }


    }

    //数据结构
    public class CAMERA_PARAMETER
    {
        public HObject regedit_image;

        public double shutter { get; set; } = 1000;
        public double gain { get; set; } = 1;
        public double ImageRotate { get; set; } = 0;
        public int DelayTime { get; set; } = 0;
    };

    //CamScale属性信息
    public class CAMERA_SCALE_INFORMATION
    {
        public int scale_algorithm { get; set; } = 0;  //标定算法   0：简易标定  1:9点标定

        //硬件配置信息
        public double lens_focal { get; set; } = 25;         //镜头焦距
        public double pixel_size_x { get; set; } = 24;       //像元尺寸X
        public double pixel_size_y { get; set; } = 24;       //像元尺寸Y
        public int image_size_x { get; set; } = 5472;        //图像尺寸X
        public int image_size_y { get; set; } = 3648;        //图像尺寸Y
        public HTuple CameraParam;                           //转换矩阵

        //旋转中心Scale
        public int center_scale_apply { get; set; } = 0;    //是否启用
        public double center_init_x { get; set; } = 0;
        public double center_init_y { get; set; } = 0;
        public double center_init_a { get; set; } = 0;
        public double center_rotato_x { get; set; } = 0;
        public double center_rotato_y { get; set; } = 0;
        public double center_rotato_a { get; set; } = 0;
        public double center_calculate_x { get; set; } = 0;
        public double center_calculate_y { get; set; } = 0;

        //自学习Scale
        public double self_scale_cam_x { get; set; } = 0;
        public double self_scale_cam_y { get; set; } = 0;
        public double self_scale_cam_a { get; set; } = 0;
        public double self_scale_robot_x { get; set; } = 0;
        public double self_scale_robot_y { get; set; } = 0;
        public double self_scale_robot_a { get; set; } = 0;

        //Scale系数
        public HTuple scale_vector_pose;

        public int edge_strength { get; set; } = 30;       //边缘强度
        public double detect_pixel_x { get; set; } = 0;    //测量X
        public double detect_pixel_y { get; set; } = 0;    //测量Y
        public double stand_x { get; set; } = 0;           //标准距离X
        public double stand_y { get; set; } = 0;           //标准距离Y
        public double x_scale_data { get; set; } = 1;      //X-分辨率
        public double y_scale_data { get; set; } = 1;      //Y-分辨率

        //ROI
        public HObject ROI;
        public double Rectangle2_Row;
        public double Rectangle2_Column;
        public double Rectangle2_Phi;
        public double Rectangle2_Length1;
        public double Rectangle2_Length2;
    };


}
