using ChoiceTech.Halcon.Control;
using HalconDotNet;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Media.Media3D;

namespace vision.Data
{
    class common_memory
    {
        private static common_memory _instance = null;
        public static common_memory GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new common_memory();
                }
                return _instance;
            }
        }

        public bool _b_updata_memery { get; set; } = false;
        public bool b_updata_run_list { get; set; } = false;

        public HTuple SettingWindow = null;
        public HWindow_Final HWindow_port;

        public int[] tool_apply = new int[15];     //检测模块功能应用

        public HObject[] template_img = new HObject[20];

        public List<List<HObject[]>> run_img = new List<List<HObject[]>>();
        public bool b_auto_run = true;
        public void _init()
        {
            int count = Memery_Operate.define_camera_no;      //获取相机数量
            int regedit_count = Memery_Operate.define_regedit_no;   //获取图片数量

            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out template_img[i]);

            //创建运行图片内存
            for (int i = 0; i < count; i++)
            {
                List<HObject[]> list_temp = new List<HObject[]>();
                for (int j = 0; j < regedit_count; j++)
                {
                    HObject[] temp_list = new HObject[20];
                    for (int k = 0; k < 20; k++) HOperatorSet.GenEmptyObj(out temp_list[k]);

                    list_temp.Add(temp_list);

                }

                run_img.Add(list_temp);

            }

            template_img[0].Dispose();
            HOperatorSet.CopyObj(GlobalVariables.global_input_varible.init_image, out template_img[0], 1, -1);
        }

        public void load_img_memery(int program, int camera, int regedit, bool set_mode, ref ComboBox comboBox_handle)
        {
            try
            {
                if (_b_updata_memery) return;

                HTuple channels;
                channels = 0;

                HOperatorSet.CountChannels(template_img[0], out channels); //获取图片是黑白的还是彩色的
                if (channels.Length > 0)
                {
                    if (channels == 3)
                    {
                        for (int i = 0; i < 19; i++) template_img[i + 1].Dispose();

                        HOperatorSet.Rgb1ToGray(template_img[0], out template_img[1]);
                        HOperatorSet.Decompose3(template_img[0], out template_img[2], out template_img[3], out template_img[4]);
                        HOperatorSet.TransFromRgb(template_img[2], template_img[3], template_img[4], out template_img[5], out template_img[6], out template_img[7], "hsv");
                    }
                    else
                    {
                        for (int i = 0; i < 7; i++)
                        {
                            template_img[i + 1].Dispose();
                            HOperatorSet.CopyObj(template_img[0], out template_img[i + 1], 1, -1);

                        }
                    }
                }

                //开始检测颜色萃取内存
                Pretreatment_Measure.GetInstance.run_pretreatment_measure(ref template_img, program, camera, regedit, false);

                if (set_mode) Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_handle, camera, regedit);

                _b_updata_memery = true;   //已经加载内存了
            }
            catch (Exception)
            {

            }
        }

        public void load_img_memery(int program, int camera, int regedit)
        {
            try
            {
                HTuple channels;
                channels = 0;

                HOperatorSet.CountChannels(template_img[0], out channels); //获取图片是黑白的还是彩色的

                if (channels.Length > 0)
                {
                    if (channels == 3)
                    {
                        for (int i = 0; i < 19; i++) template_img[i + 1].Dispose();

                        HOperatorSet.Rgb1ToGray(template_img[0], out template_img[1]);
                        HOperatorSet.Decompose3(template_img[0], out template_img[2], out template_img[3], out template_img[4]);
                        HOperatorSet.TransFromRgb(template_img[2], template_img[3], template_img[4], out template_img[5], out template_img[6], out template_img[7], "hsv");
                    }
                    else
                    {
                        for (int i = 0; i < 7; i++)
                        {
                            template_img[i + 1].Dispose();
                            HOperatorSet.CopyObj(template_img[0], out template_img[i + 1], 1, -1);

                        }
                    }
                }

                //开始检测颜色萃取内存
                Pretreatment_Measure.GetInstance.run_pretreatment_measure(ref template_img, program, camera, regedit, false);

            }
            catch (Exception)
            {

            }
        }


        public void auto_load_img_memery(ref HObject[] img, int program, int camera, int regedit)
        {
            try
            {
                HTuple channels;
                channels = 0;

                HOperatorSet.CountChannels(img[0], out channels); //获取图片是黑白的还是彩色的

                if (channels.Length > 0)
                {
                    if (channels == 3)
                    {
                        for (int i = 0; i < 19; i++) img[i + 1].Dispose();

                        HOperatorSet.Rgb1ToGray(img[0], out img[1]);
                        HOperatorSet.Decompose3(img[0], out img[2], out img[3], out img[4]);
                        HOperatorSet.TransFromRgb(img[2], img[3], img[4], out img[5], out img[6], out img[7], "hsv");
                    }
                    else
                    {
                        for (int i = 0; i < 7; i++)
                        {
                            img[i + 1].Dispose();
                            HOperatorSet.CopyObj(img[0], out img[i + 1], 1, -1);

                        }
                    }
                }


                //开始检测颜色萃取内存
                Pretreatment_Measure.GetInstance.run_pretreatment_measure(ref img, program, camera, regedit, false);

            }
            catch (Exception)
            {

            }
        }

        public bool load_img_file(int camera,int regedit,bool set_view)
        {
            try
            {
                string FilePath;
                System.Windows.Forms.OpenFileDialog file = new System.Windows.Forms.OpenFileDialog();
                file.ShowDialog();
                FilePath = file.FileName;

                if (FilePath != "")
                {
                    if(set_view)
                    {
                        HOperatorSet.ReadImage(out template_img[0], FilePath);
                    }
                    else
                    {
                        HOperatorSet.ReadImage(out run_img[camera][regedit][0], FilePath);
                    }
                   

                    return true;
                }

                return false;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool load_img_file(int camera, int regedit,string FilePath)
        {
            try
            {
                
                if (FilePath != "")
                {
                    HOperatorSet.ReadImage(out template_img[0], FilePath);

                    return true;
                }

                return false;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public void save_as(int camera, System.Windows.Forms.SaveFileDialog saveFileDialog1)
        {
            try
            {
                try
                {
                    //获取时间字符串
                    DateTime ts = DateTime.Now;
                    string RunData = ts.ToString("yyyy-MM-dd");
                    string RunTime = ts.ToString("HH_mm_ss");

                    //saveFileDialog1.InitialDirectory = @"D:\";
                    saveFileDialog1.Filter = "图片文件(*.bmp) |*.txt| 所有文件(*.*) | *.*";
                    saveFileDialog1.FileName = RunData + " " + RunTime + ".bmp";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        CameraOperate.GetInstance.image_save_as(common_memory.GetInstance.run_img[camera][0][0], saveFileDialog1.FileName);
                    }
                }
                catch (Exception)
                {


                }
            }
            catch (Exception)
            {

    
            }
        }

        // Chapter: Graphics / Text
        // Short Description: Set font independent of OS 
        public void set_display_font(HTuple hv_WindowHandle, HTuple hv_Size, HTuple hv_Font, HTuple hv_Bold, HTuple hv_Slant)
        {
            // Local control variables 
            HTuple hv_OS = null, hv_Fonts = new HTuple();
            HTuple hv_Style = null, hv_Exception = new HTuple(), hv_AvailableFonts = null;
            HTuple hv_Fdx = null, hv_Indices = new HTuple();
            HTuple hv_Font_COPY_INP_TMP = hv_Font.Clone();
            HTuple hv_Size_COPY_INP_TMP = hv_Size.Clone();

            // Initialize local and output iconic variables 
            //This procedure sets the text font of the current window with
            //the specified attributes.
            //
            //Input parameters:
            //WindowHandle: The graphics window for which the font will be set
            //Size: The font size. If Size=-1, the default of 16 is used.
            //Bold: If set to 'true', a bold font is used
            //Slant: If set to 'true', a slanted font is used
            //
            HOperatorSet.GetSystem("operating_system", out hv_OS);
            // dev_get_preferences(...); only in hdevelop
            // dev_set_preferences(...); only in hdevelop
            if ((int)((new HTuple(hv_Size_COPY_INP_TMP.TupleEqual(new HTuple()))).TupleOr(
                new HTuple(hv_Size_COPY_INP_TMP.TupleEqual(-1)))) != 0)
            {
                hv_Size_COPY_INP_TMP = 16;
            }
            if ((int)(new HTuple(((hv_OS.TupleSubstr(0, 2))).TupleEqual("Win"))) != 0)
            {
                //Restore previous behaviour
                hv_Size_COPY_INP_TMP = ((1.13677 * hv_Size_COPY_INP_TMP)).TupleInt();
            }
            else
            {
                hv_Size_COPY_INP_TMP = hv_Size_COPY_INP_TMP.TupleInt();
            }
            if ((int)(new HTuple(hv_Font_COPY_INP_TMP.TupleEqual("Courier"))) != 0)
            {
                hv_Fonts = new HTuple();
                hv_Fonts[0] = "Courier";
                hv_Fonts[1] = "Courier 10 Pitch";
                hv_Fonts[2] = "Courier New";
                hv_Fonts[3] = "CourierNew";
                hv_Fonts[4] = "Liberation Mono";
            }
            else if ((int)(new HTuple(hv_Font_COPY_INP_TMP.TupleEqual("mono"))) != 0)
            {
                hv_Fonts = new HTuple();
                hv_Fonts[0] = "Consolas";
                hv_Fonts[1] = "Menlo";
                hv_Fonts[2] = "Courier";
                hv_Fonts[3] = "Courier 10 Pitch";
                hv_Fonts[4] = "FreeMono";
                hv_Fonts[5] = "Liberation Mono";
            }
            else if ((int)(new HTuple(hv_Font_COPY_INP_TMP.TupleEqual("sans"))) != 0)
            {
                hv_Fonts = new HTuple();
                hv_Fonts[0] = "Luxi Sans";
                hv_Fonts[1] = "DejaVu Sans";
                hv_Fonts[2] = "FreeSans";
                hv_Fonts[3] = "Arial";
                hv_Fonts[4] = "Liberation Sans";
            }
            else if ((int)(new HTuple(hv_Font_COPY_INP_TMP.TupleEqual("serif"))) != 0)
            {
                hv_Fonts = new HTuple();
                hv_Fonts[0] = "Times New Roman";
                hv_Fonts[1] = "Luxi Serif";
                hv_Fonts[2] = "DejaVu Serif";
                hv_Fonts[3] = "FreeSerif";
                hv_Fonts[4] = "Utopia";
                hv_Fonts[5] = "Liberation Serif";
            }
            else
            {
                hv_Fonts = hv_Font_COPY_INP_TMP.Clone();
            }
            hv_Style = "";
            if ((int)(new HTuple(hv_Bold.TupleEqual("true"))) != 0)
            {
                hv_Style = hv_Style + "Bold";
            }
            else if ((int)(new HTuple(hv_Bold.TupleNotEqual("false"))) != 0)
            {
                hv_Exception = "Wrong value of control parameter Bold";
                throw new HalconException(hv_Exception);
            }
            if ((int)(new HTuple(hv_Slant.TupleEqual("true"))) != 0)
            {
                hv_Style = hv_Style + "Italic";
            }
            else if ((int)(new HTuple(hv_Slant.TupleNotEqual("false"))) != 0)
            {
                hv_Exception = "Wrong value of control parameter Slant";
                throw new HalconException(hv_Exception);
            }
            if ((int)(new HTuple(hv_Style.TupleEqual(""))) != 0)
            {
                hv_Style = "Normal";
            }
            HOperatorSet.QueryFont(hv_WindowHandle, out hv_AvailableFonts);
            hv_Font_COPY_INP_TMP = "";
            for (hv_Fdx = 0; (int)hv_Fdx <= (int)((new HTuple(hv_Fonts.TupleLength())) - 1); hv_Fdx = (int)hv_Fdx + 1)
            {
                hv_Indices = hv_AvailableFonts.TupleFind(hv_Fonts.TupleSelect(hv_Fdx));
                if ((int)(new HTuple((new HTuple(hv_Indices.TupleLength())).TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple(((hv_Indices.TupleSelect(0))).TupleGreaterEqual(0))) != 0)
                    {
                        hv_Font_COPY_INP_TMP = hv_Fonts.TupleSelect(hv_Fdx);
                        break;
                    }
                }
            }
            if ((int)(new HTuple(hv_Font_COPY_INP_TMP.TupleEqual(""))) != 0)
            {
                throw new HalconException("Wrong value of control parameter Font");
            }
            hv_Font_COPY_INP_TMP = (((hv_Font_COPY_INP_TMP + "-") + hv_Style) + "-") + hv_Size_COPY_INP_TMP;
            HOperatorSet.SetFont(hv_WindowHandle, hv_Font_COPY_INP_TMP);
            // dev_set_preferences(...); only in hdevelop

            return;
        }

        // Chapter: Graphics / Text
        // Short Description: This procedure writes a text message. 
        public void disp_message(HTuple hv_WindowHandle, HTuple hv_String, HTuple hv_CoordSystem, HTuple hv_Row, HTuple hv_Column, HTuple hv_Color, HTuple hv_Box)
        {
            // Local control variables 
            HTuple hv_GenParamName = null, hv_GenParamValue = null;
            HTuple hv_Color_COPY_INP_TMP = hv_Color.Clone();
            HTuple hv_Column_COPY_INP_TMP = hv_Column.Clone();
            HTuple hv_CoordSystem_COPY_INP_TMP = hv_CoordSystem.Clone();
            HTuple hv_Row_COPY_INP_TMP = hv_Row.Clone();

            // Initialize local and output iconic variables 
            //This procedure displays text in a graphics window.
            //
            //Input parameters:
            //WindowHandle: The WindowHandle of the graphics window, where
            //   the message should be displayed
            //String: A tuple of strings containing the text message to be displayed
            //CoordSystem: If set to 'window', the text position is given
            //   with respect to the window coordinate system.
            //   If set to 'image', image coordinates are used.
            //   (This may be useful in zoomed images.)
            //Row: The row coordinate of the desired text position
            //   A tuple of values is allowed to display text at different
            //   positions.
            //Column: The column coordinate of the desired text position
            //   A tuple of values is allowed to display text at different
            //   positions.
            //Color: defines the color of the text as string.
            //   If set to [], '' or 'auto' the currently set color is used.
            //   If a tuple of strings is passed, the colors are used cyclically...
            //   - if |Row| == |Column| == 1: for each new textline
            //   = else for each text position.
            //Box: If Box[0] is set to 'true', the text is written within an orange box.
            //     If set to' false', no box is displayed.
            //     If set to a color string (e.g. 'white', '#FF00CC', etc.),
            //       the text is written in a box of that color.
            //     An optional second value for Box (Box[1]) controls if a shadow is displayed:
            //       'true' -> display a shadow in a default color
            //       'false' -> display no shadow
            //       otherwise -> use given string as color string for the shadow color
            //
            //It is possible to display multiple text strings in a single call.
            //In this case, some restrictions apply:
            //- Multiple text positions can be defined by specifying a tuple
            //  with multiple Row and/or Column coordinates, i.e.:
            //  - |Row| == n, |Column| == n
            //  - |Row| == n, |Column| == 1
            //  - |Row| == 1, |Column| == n
            //- If |Row| == |Column| == 1,
            //  each element of String is display in a new textline.
            //- If multiple positions or specified, the number of Strings
            //  must match the number of positions, i.e.:
            //  - Either |String| == n (each string is displayed at the
            //                          corresponding position),
            //  - or     |String| == 1 (The string is displayed n times).
            //
            //
            //Convert the parameters for disp_text.
            if ((int)((new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(new HTuple()))).TupleOr(
                new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(new HTuple())))) != 0)
            {

                return;
            }
            if ((int)(new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hv_Row_COPY_INP_TMP = 12;
            }
            if ((int)(new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hv_Column_COPY_INP_TMP = 12;
            }
            //
            //Convert the parameter Box to generic parameters.
            hv_GenParamName = new HTuple();
            hv_GenParamValue = new HTuple();
            if ((int)(new HTuple((new HTuple(hv_Box.TupleLength())).TupleGreater(0))) != 0)
            {
                if ((int)(new HTuple(((hv_Box.TupleSelect(0))).TupleEqual("false"))) != 0)
                {
                    //Display no box
                    hv_GenParamName = hv_GenParamName.TupleConcat("box");
                    hv_GenParamValue = hv_GenParamValue.TupleConcat("false");
                }
                else if ((int)(new HTuple(((hv_Box.TupleSelect(0))).TupleNotEqual("true"))) != 0)
                {
                    //Set a color other than the default.
                    hv_GenParamName = hv_GenParamName.TupleConcat("box_color");
                    hv_GenParamValue = hv_GenParamValue.TupleConcat(hv_Box.TupleSelect(0));
                }
            }
            if ((int)(new HTuple((new HTuple(hv_Box.TupleLength())).TupleGreater(1))) != 0)
            {
                if ((int)(new HTuple(((hv_Box.TupleSelect(1))).TupleEqual("false"))) != 0)
                {
                    //Display no shadow.
                    hv_GenParamName = hv_GenParamName.TupleConcat("shadow");
                    hv_GenParamValue = hv_GenParamValue.TupleConcat("false");
                }
                else if ((int)(new HTuple(((hv_Box.TupleSelect(1))).TupleNotEqual("true"))) != 0)
                {
                    //Set a shadow color other than the default.
                    hv_GenParamName = hv_GenParamName.TupleConcat("shadow_color");
                    hv_GenParamValue = hv_GenParamValue.TupleConcat(hv_Box.TupleSelect(1));
                }
            }
            //Restore default CoordSystem behavior.
            if ((int)(new HTuple(hv_CoordSystem_COPY_INP_TMP.TupleNotEqual("window"))) != 0)
            {
                hv_CoordSystem_COPY_INP_TMP = "image";
            }
            //
            if ((int)(new HTuple(hv_Color_COPY_INP_TMP.TupleEqual(""))) != 0)
            {
                //disp_text does not accept an empty string for Color.
                hv_Color_COPY_INP_TMP = new HTuple();
            }
            //
            HOperatorSet.DispText(hv_WindowHandle, hv_String, hv_CoordSystem_COPY_INP_TMP, hv_Row_COPY_INP_TMP, hv_Column_COPY_INP_TMP, hv_Color_COPY_INP_TMP, hv_GenParamName, hv_GenParamValue);

            return;
        }

        // Procedures 
        // Chapter: Develop
        // Short Description: Open a new graphics window that preserves the aspect ratio of the given image. 
        public void dev_open_window_fit_image(HObject ho_Image, HTuple hv_Row, HTuple hv_Column, HTuple hv_WidthLimit, HTuple hv_HeightLimit, out HTuple hv_WindowHandle)
        {
            // Local control variables 
            HTuple hv_MinWidth = new HTuple(), hv_MaxWidth = new HTuple();
            HTuple hv_MinHeight = new HTuple(), hv_MaxHeight = new HTuple();
            HTuple hv_ResizeFactor = null, hv_ImageWidth = null, hv_ImageHeight = null;
            HTuple hv_TempWidth = null, hv_TempHeight = null, hv_WindowWidth = null;
            HTuple hv_WindowHeight = null;
            // Initialize local and output iconic variables 
            //This procedure opens a new graphics window and adjusts the size
            //such that it fits into the limits specified by WidthLimit
            //and HeightLimit, but also maintains the correct image aspect ratio.
            //
            //If it is impossible to match the minimum and maximum extent requirements
            //at the same time (f.e. if the image is very long but narrow),
            //the maximum value gets a higher priority,
            //
            //Parse input tuple WidthLimit
            if ((int)((new HTuple((new HTuple(hv_WidthLimit.TupleLength())).TupleEqual(0))).TupleOr(new HTuple(hv_WidthLimit.TupleLess(0)))) != 0)
            {
                hv_MinWidth = 500;
                hv_MaxWidth = 800;
            }
            else if ((int)(new HTuple((new HTuple(hv_WidthLimit.TupleLength())).TupleEqual(1))) != 0)
            {
                hv_MinWidth = 0;
                hv_MaxWidth = hv_WidthLimit.Clone();
            }
            else
            {
                hv_MinWidth = hv_WidthLimit.TupleSelect(0);
                hv_MaxWidth = hv_WidthLimit.TupleSelect(1);
            }
            //Parse input tuple HeightLimit
            if ((int)((new HTuple((new HTuple(hv_HeightLimit.TupleLength())).TupleEqual(0))).TupleOr(
                new HTuple(hv_HeightLimit.TupleLess(0)))) != 0)
            {
                hv_MinHeight = 400;
                hv_MaxHeight = 600;
            }
            else if ((int)(new HTuple((new HTuple(hv_HeightLimit.TupleLength())).TupleEqual(1))) != 0)
            {
                hv_MinHeight = 0;
                hv_MaxHeight = hv_HeightLimit.Clone();
            }
            else
            {
                hv_MinHeight = hv_HeightLimit.TupleSelect(0);
                hv_MaxHeight = hv_HeightLimit.TupleSelect(1);
            }
            //
            //Test, if window size has to be changed.
            hv_ResizeFactor = 1;
            HOperatorSet.GetImageSize(ho_Image, out hv_ImageWidth, out hv_ImageHeight);
            //First, expand window to the minimum extents (if necessary).
            if ((int)((new HTuple(hv_MinWidth.TupleGreater(hv_ImageWidth))).TupleOr(new HTuple(hv_MinHeight.TupleGreater(hv_ImageHeight)))) != 0)
            {
                hv_ResizeFactor = (((((hv_MinWidth.TupleReal()) / hv_ImageWidth)).TupleConcat((hv_MinHeight.TupleReal()) / hv_ImageHeight))).TupleMax();
            }
            hv_TempWidth = hv_ImageWidth * hv_ResizeFactor;
            hv_TempHeight = hv_ImageHeight * hv_ResizeFactor;
            //Then, shrink window to maximum extents (if necessary).
            if ((int)((new HTuple(hv_MaxWidth.TupleLess(hv_TempWidth))).TupleOr(new HTuple(hv_MaxHeight.TupleLess(hv_TempHeight)))) != 0)
            {
                hv_ResizeFactor = hv_ResizeFactor * ((((((hv_MaxWidth.TupleReal()) / hv_TempWidth)).TupleConcat((hv_MaxHeight.TupleReal()) / hv_TempHeight))).TupleMin());
            }
            hv_WindowWidth = hv_ImageWidth * hv_ResizeFactor;
            hv_WindowHeight = hv_ImageHeight * hv_ResizeFactor;

            //Resize window
            HOperatorSet.SetWindowAttr("background_color", "black");
            HOperatorSet.OpenWindow(hv_Row, hv_Column, hv_WindowWidth, hv_WindowHeight, 0, "buffer", "", out hv_WindowHandle);

            /*HDevWindowStack.Push(hv_WindowHandle);
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetPart(HDevWindowStack.GetActive(), 0, 0, hv_ImageHeight - 1, hv_ImageWidth - 1);
            }*/

            return;
        }
    }
}
