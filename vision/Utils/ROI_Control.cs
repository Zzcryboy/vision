using System;
using System.Collections.Generic;
using ChoiceTech.Halcon.Control;
using HalconDotNet;
using System.Windows.Forms;
using System.IO;

namespace vision
{
    class ROI_Control
    {
        private static ROI_Control _instance = null;
        public static ROI_Control GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ROI_Control();
                }
                return _instance;
            }
        }

        HObject pology = new HObject();
        public bool b_drawing;
        public static ViewWindow.Model.ROI roi_data = new ViewWindow.Model.ROI();

        public static HWindow_Final roi_handle = new HWindow_Final();
        public static List<ViewWindow.Model.ROI> roi_regions = new List<ViewWindow.Model.ROI>();//roi集合
        public static List<ViewWindow.Model.ROI> roi_affine_regions = new List<ViewWindow.Model.ROI>();//roi集合

        public bool draw = false;//是否要绘制
        public int style = 0;//要绘制的类型0--直线，1圆，2，矩形，3，角度矩形，4，扇形
        bool draw_moving;

        public void init_roi(HWindow_Final hwin_handle)
        {
            try
            {
                //设定ROI的框大小
                ViewWindow.Model.ROI.ROI_MSIZE = 5;

                roi_handle = hwin_handle;

                //注册窗口鼠标事件
                roi_handle.hWindowControl.MouseUp += Hwindow_MouseUp;
                roi_handle.hWindowControl.HMouseMove += Hwindow_MouseMove;
                roi_handle.hWindowControl.MouseDown += HWindowControl_MouseDown;

            }
            catch (System.Exception ex)
            {

            }
        }

        public void clear_all_roi()
        {
            try
            {
                if (roi_regions == null || roi_regions.Count == 0)
                    return;

                roi_handle.viewWindow.removeAllROI(ref roi_regions);

            }
            catch (System.Exception ex)
            {

            }
        }

        //删除选中的ROI
        public void delete_ActiveROI()
        {
            try
            {
                roi_handle.viewWindow.removeActiveROI(ref roi_regions);

            }
            catch (System.Exception ex)
            {

            }
        }

        public HObject get_roi_object()
        {
            if (roi_regions.Count == 0) return null;
            else if (roi_regions.Count == 1) return roi_regions[0].getRegionObject();
            else
            {
                HObject new_roi;
                HOperatorSet.GenEmptyObj(out new_roi);

                //显示MASK区域
                for (int i = 0; i < roi_regions.Count; i++)
                {
                    if (i > 0)
                    {
                        //new_roi.Dispose();
                        if (i == 1) HOperatorSet.Difference(roi_regions[0].getRegionObject(), roi_regions[1].getRegionObject(), out new_roi);
                        else HOperatorSet.Difference(new_roi, roi_regions[i].getRegionObject(), out new_roi);
                    }
                }

                return new_roi;

            }
        }

        public HObject get_affine_roi_object()
        {
            if (roi_affine_regions.Count == 0) return null;
            else if (roi_affine_regions.Count == 1) return roi_affine_regions[0].getRegionObject();
            else
            {
                HObject new_roi;
                HOperatorSet.GenEmptyObj(out new_roi);

                //显示MASK区域
                for (int i = 0; i < roi_affine_regions.Count; i++)
                {
                    if (i > 0)
                    {
                        //new_roi.Dispose();
                        if (i == 1) HOperatorSet.Difference(roi_affine_regions[0].getRegionObject(), roi_affine_regions[1].getRegionObject(), out new_roi);
                        else HOperatorSet.Difference(new_roi, roi_affine_regions[i].getRegionObject(), out new_roi);
                    }
                }

                return new_roi;

            }
        }


        public HTuple get_roi_data()
        {
            if (roi_regions.Count == 0) return null;
            else
            {
                return roi_regions[0].getModelData();

            }
        }

        public int get_roi_shape(int roi_index)
        {
            if (roi_regions.Count == 0) return -1;
            else
            {
                int r_data = -1;
                switch (roi_regions[roi_index].Type)
                {
                    case "ROIRectangle1":
                        {
                            r_data = 0;
                            break;
                        }
                    case "ROIRectangle2":
                        {
                            r_data = 1;
                            break;
                        }
                    case "ROICircle":
                        {
                            r_data = 2;
                            break;
                        }
                    case "ROICircularArc":
                        {
                            r_data = 4;
                            break;
                        }
                    case "ROILine":
                        {
                            r_data = 5;
                            break;
                        }
                    case "ROIPoint":
                        {
                            r_data = 6;
                            break;
                        }
                    case "ROIPolygon":
                        {
                            r_data = 7;
                            break;
                        }
                    default: break;
                }

                return r_data;
            }
        }

        public void save_roi(string FilePath)
        {
            if (roi_regions.Count == 0)
                return;

            roi_handle.viewWindow.saveROI(roi_regions, FilePath);
        }

        public void save_affine_roi(string FilePath)
        {
            if (roi_affine_regions.Count == 0)
                return;

            roi_handle.viewWindow.saveROI(roi_affine_regions, FilePath);
        }

        public void save_roi(HObject ROI, string FilePath, string FileName)
        {

            HOperatorSet.WriteRegion(ROI, FilePath + FileName);

        }

        public void read_roi(ref HObject ROI, string FilePath, string FileName, HTuple WindowHandle, bool display)
        {
            if (FileExist(FilePath, FileName))
            {
                HOperatorSet.ReadRegion(out ROI, FilePath + FileName);

                if (display)
                {
                    HOperatorSet.SetColor(WindowHandle, "green");
                    HOperatorSet.SetDraw(WindowHandle, "margin");
                    HOperatorSet.DispObj(ROI, WindowHandle);
                }
            }


        }

        //读取ROI，用于编辑
        public void read_roi(string FilePath, string FileName)
        {
            if (FileExist(FilePath, FileName))
            {
                roi_handle.viewWindow.loadROI(FilePath + FileName, out roi_regions);

            }
        }


        public bool FileExist(string FilePath, string FileName)
        {
            //file exist
            try
            {
                if (File.Exists(FilePath + FileName)) return true;
                else return false;
            }
            catch (System.Exception ex)
            {

                //MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void disp_mask_roi()
        {
            try
            {
                if (draw_moving)    //ROI在移动中，则计算msak roi 区域
                {
                    if (roi_regions.Count <= 1)
                        return;

                    HObject region;
                    HOperatorSet.GenEmptyObj(out region);

                    //显示MASK区域
                    for (int i = 0; i < roi_regions.Count; i++)
                    {
                        roi_regions[i].Color = "gray";

                        if (i > 0)
                        {
                            if (i == 1) HOperatorSet.Difference(roi_regions[0].getRegionObject(), roi_regions[1].getRegionObject(), out region);
                            else HOperatorSet.Difference(region, roi_regions[i].getRegionObject(), out region);
                        }
                    }

                    HOperatorSet.SetColor(roi_handle.HWindowHalconID, "blue");
                    HOperatorSet.DispObj(region, roi_handle.HWindowHalconID);


                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void HWindowControl_MouseDown(object sender, MouseEventArgs e)
        {

            draw_moving = true;  //在移动中

            int x, y, b;

            if (draw == false)
            {
                disp_mask_roi();
                return;
            }

            roi_handle.hWindowControl.HalconWindow.GetMposition(out y, out x, out b);

            if (b == 4)
            {
                disp_mask_roi();

                draw = draw_moving = false;
                return;//按下的是右键
            }

            /*switch (style)
            {
                case 0://矩形
                    roi_handle.viewWindow.genRect1(y - 100, x - 100, y + 100, x + 100, ref roi_regions);
                    break;
                case 1://角度矩形
                    roi_handle.viewWindow.genRect2(y, x, 0, 100.0, 50.0, ref roi_regions);
                    break;
                case 2://圆
                    roi_handle.viewWindow.genCircle(y, x, 100.0, ref roi_regions);
                    break;
                case 3://椭圆
                    break;
                case 4://扇形
                    roi_handle.viewWindow.genCircularArc(y, x, 100.0, 0, -3.14, "negative", ref roi_regions);
                    break;
                case 5://直线
                    roi_handle.viewWindow.genLine(y, x - 100.0, y, x + 100.0, ref roi_regions);
                    break;
                case 6://point
                    roi_handle.viewWindow.genPoint(y, x, ref roi_regions);
                    break;
                case 7://point
                    break;
                default:
                    draw = false;//退出
                    return;
            }*/

            draw = false;
        }

        private void Hwindow_MouseUp(object sender, MouseEventArgs e)
        {
            draw_moving = false;

        }

        private void Hwindow_MouseMove(object sender, HMouseEventArgs e)
        {
            disp_mask_roi();
        }


        public void draw_roi(HObject image, int shape, bool mask_mode)
        {

            try
            {
                if (b_drawing)
                {
                    MessageBox.Show("请先鼠标右键结束!");
                    return;
                }

                HTuple Row1, Row2, Column1, Column2, Phi, Radius, Length1, Length2;
                HTuple winhandle = roi_handle.hWindowControl.HalconWindow;

                if (!mask_mode)
                {
                    clear_all_roi();
                    HOperatorSet.SetWindowParam(winhandle, "flush", "true");
                    HOperatorSet.ClearWindow(winhandle);
                    HOperatorSet.DispObj(image, winhandle);

                }
                HOperatorSet.SetColor(winhandle, "green");
                HOperatorSet.SetDraw(winhandle, "margin");

                b_drawing = true;
                roi_handle.DrawModel = true;

                switch (shape)
                {
                    case -1:
                        {
                            delete_ActiveROI();
                            break;
                        }
                    case 0:
                        {
                            //rectangle1
                            HOperatorSet.DrawRectangle1(winhandle, out Row1, out Column1, out Row2, out Column2);
                            roi_handle.viewWindow.genRect1(Row1, Column1, Row2, Column2, ref roi_regions);
                            break;
                        }
                    case 1:
                        {
                            //rectangle2
                            HOperatorSet.DrawRectangle2(winhandle, out Row1, out Column1, out Phi, out Length1, out Length2);
                            roi_handle.viewWindow.genRect2(Row1, Column1, Phi, Length1, Length2, ref roi_regions);
                            break;
                        }
                    case 2:
                        {
                            //circle
                            HOperatorSet.DrawCircle(winhandle, out Row1, out Column1, out Radius);
                            roi_handle.viewWindow.genCircle(Row1, Column1, Radius, ref roi_regions);
                            break;
                        }
                    case 3:
                        {
                            //ellipse
                            break;
                        }
                    case 4:
                        {
                            //扇形
                            HOperatorSet.DrawCircle(winhandle, out Row1, out Column1, out Radius);
                            roi_handle.viewWindow.genCircularArc(Row1, Column1, Radius, 0, -3.14, "negative", ref roi_regions);
                            break;
                        }
                    case 5:
                        {
                            //line
                            HOperatorSet.DrawLine(winhandle, out Row1, out Column1, out Row2, out Column2);
                            roi_handle.viewWindow.genLine(Row1, Column1, Row2, Column2, ref roi_regions);
                            break;
                        }
                    case 6:
                        {
                            //point
                            HOperatorSet.DrawPoint(winhandle, out Row1, out Column1);
                            roi_handle.viewWindow.genPoint(Row1, Column1, ref roi_regions);
                            break;
                        }
                    case 7:
                        {
                            //polgy
                            HOperatorSet.DrawRegion(out pology, winhandle);
                            HOperatorSet.GetRegionRuns(pology, out Row1, out Column1, out Column2);
                            roi_handle.viewWindow.genPolygon(Row1, Column1, Column2, ref roi_regions);
                            break;
                        }
                    default: break;
                }

                b_drawing = false;
                roi_handle.DrawModel = false;
            }
            catch (Exception)
            {
            }
        }


        public bool roi_exist(ref HObject ROI)
        {
            try
            {
                if (roi_regions.Count == 0) return false;
                ROI = get_roi_object();

                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }


    }
}
