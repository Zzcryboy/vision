using HalconDotNet;
using Microsoft.Office.Interop.Excel;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using System.Xml.Linq;
using vision.Data;
using vision.Utils;

namespace vision.View.FORM_CONFIGURE
{
    public partial class Form_character_model : Form
    {
        HTuple set_window, model_min_window;
        HObject set_img, model_img_min;

        int camera, regedit;

        HObject region, draw_roi;
        string s_mk_count;
        double mk_gap;

        FileOperate FileOP = new FileOperate();
        CameraOperate CamOP = new CameraOperate();

        Character_Measure.MK_ATTRIBUTE mk_para;

        public Form_character_model()
        {
            InitializeComponent();

            camera = GlobalVariables.global_input_varible.camera;
            regedit = GlobalVariables.global_input_varible.regedit;

            camera=1;

            HOperatorSet.GenEmptyObj(out region);
            HOperatorSet.GenEmptyObj(out draw_roi);
            HOperatorSet.GenEmptyObj(out set_img);
            HOperatorSet.GenEmptyObj(out model_img_min);

            set_window = hWindow_set.hWindowControl.HalconWindow;
            model_min_window = hWindowControl_model_min.hWindowControl.HalconWindow;

            textBox_threshold.Text = "60";

            comboBox_mk_count.Items.Add("单字码");
            comboBox_mk_count.Items.Add("三字码");
            comboBox_mk_count.Items.Add("四字码");
            comboBox_mk_count.SelectedIndex = 1;

            comboBox_location.Items.Add("第1排");
            comboBox_location.Items.Add("第2排");
            comboBox_location.SelectedIndex = 0;

            textBox_model_light.Text = "30";
            textBox_model_filter.Text = "30";

            textBox_model_width.Text = "3";

            hWindowControl_model_min.DrawModel = true;
        }

        private void Form_character_Load(object sender, EventArgs e)
        {

            add_font();

            ReadRegisterImage(ref set_img, set_window);

            HOperatorSet.SetWindowParam(set_window, "flush", "true");  //open display
            HOperatorSet.ClearWindow(set_window);
            hWindow_set.var_add_image(set_img);
            HOperatorSet.DispObj(set_img, set_window);

            read_mk_information();
        }

        private void add_font()
        {
            comboBox_font_select.Items.Clear();

            comboBox_font_select.Items.Add("0");
            comboBox_font_select.Items.Add("1");
            comboBox_font_select.Items.Add("2");
            comboBox_font_select.Items.Add("3");
            comboBox_font_select.Items.Add("4");
            comboBox_font_select.Items.Add("5");
            comboBox_font_select.Items.Add("6");
            comboBox_font_select.Items.Add("7");
            comboBox_font_select.Items.Add("8");
            comboBox_font_select.Items.Add("9");
            comboBox_font_select.Items.Add("A");
            comboBox_font_select.Items.Add("B");
            comboBox_font_select.Items.Add("C");
            comboBox_font_select.Items.Add("D");
            comboBox_font_select.Items.Add("E");
            comboBox_font_select.Items.Add("F");
            comboBox_font_select.Items.Add("G");
            comboBox_font_select.Items.Add("H");
            comboBox_font_select.Items.Add("J");
            comboBox_font_select.Items.Add("K");
            comboBox_font_select.Items.Add("L");
            comboBox_font_select.Items.Add("M");
            comboBox_font_select.Items.Add("N");
            comboBox_font_select.Items.Add("P");
            comboBox_font_select.Items.Add("Q");
            comboBox_font_select.Items.Add("R");
            comboBox_font_select.Items.Add("S");
            comboBox_font_select.Items.Add("T");
            comboBox_font_select.Items.Add("U");
            comboBox_font_select.Items.Add("V");
            comboBox_font_select.Items.Add("W");
            comboBox_font_select.Items.Add("X");
            comboBox_font_select.Items.Add("Y");
            comboBox_font_select.Items.Add("Z");
            comboBox_font_select.Items.Add(".");
            comboBox_font_select.SelectedIndex = 0;


        }

        private void button_roi_rect_Click(object sender, EventArgs e)
        {
            try
            {
                hWindow_set.DrawModel = true;

                CamOP.DrawROI(0, ref draw_roi, set_img, set_window, false);

                hWindow_set.DrawModel = false;

            }
            catch (System.Exception ex)
            {
                MessageBox.Show("请先注册图片(Please register first)!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_mk_count.SelectedIndex == 0) s_mk_count = "单字码";
                else if (comboBox_mk_count.SelectedIndex == 1) s_mk_count = "三字码";
                else if (comboBox_mk_count.SelectedIndex == 2) s_mk_count = "四字码";

                //保存字码间距参数
                mk_gap = Convert.ToDouble(textBox_mk_gap.Text);
                Character_Measure.GetInstance.save_mk_gap(mk_gap, comboBox_location.Text, s_mk_count);
            }
            catch (Exception)
            {

            }
        }

        private void read_mk_information()
        {
            try
            {

                if (comboBox_mk_count.SelectedIndex == 0) s_mk_count = "单字码";
                else if (comboBox_mk_count.SelectedIndex == 1) s_mk_count = "三字码";
                else if (comboBox_mk_count.SelectedIndex == 2) s_mk_count = "四字码";

                if (read_model_mk_img(ref model_img_min, comboBox_location.Text, comboBox_font_select.Text, s_mk_count))
                {
                    Character_Measure.GetInstance.read_mk_attribute(ref mk_para, comboBox_location.Text, comboBox_font_select.Text, s_mk_count);

                    HOperatorSet.SetWindowParam(model_min_window, "flush", "true");  //open display
                    hWindowControl_model_min.ClearWindow();
                    HOperatorSet.SetPart(model_min_window, 0, 0, mk_para.mk_height - 1, mk_para.mk_width - 1);
                    HOperatorSet.DispObj(model_img_min, model_min_window);
                    textBox_mk_area.Text = mk_para.mk_area.ToString();
                }
                else
                {
                    HOperatorSet.ClearWindow(model_min_window);
                }

                Character_Measure.GetInstance.read_mk_gap(ref mk_gap, comboBox_location.Text, s_mk_count);
                textBox_mk_gap.Text = mk_gap.ToString();
            }
            catch (Exception)
            {


            }
        }

        public void read_mk_gap(ref double gap, string type, string s_mk_count)
        {
            try
            {
                string FilePath = "D:\\标准模板库\\" + type + "\\" + s_mk_count + "\\";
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

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {

                HObject ske_region;
                HOperatorSet.GenEmptyObj(out ske_region);

                int mk_width = Convert.ToInt16(textBox_model_width.Text);

                HOperatorSet.DilationRectangle1(draw_roi, out ske_region, mk_width, mk_width);

                HOperatorSet.SetWindowParam(set_window, "flush", "true");
                HOperatorSet.SetColor(set_window, "green");
                HOperatorSet.DispObj(ske_region, set_window);
            }
            catch (Exception)
            {

            }
        }

        private void button_test_Click(object sender, EventArgs e)
        {
            //二值化字码，将模板截取出来，并且显示在画面中
            img_process();
        }

        private void button_new_Click(object sender, EventArgs e)
        {
            try
            {
                //针对region区域计算
                if (region != null)
                {
                    HObject ImageModel, ModelRegion, reduce_img, mk_rect_region, img_part, region_v, ske_region;
                    HObject ref_img_min, bin_img, rect;
                    string FilePath, FileName;
                    HTuple rect_row1, rect_row2, rect_column1, rect_column2, ModelID, match_min_contrast;
                    HTuple shape_row, shape_column, shape_angle, shape_score;
                    HTuple center_x, center_y, HomMat2D, img_width, img_height;

                    HOperatorSet.GenEmptyObj(out bin_img);
                    HOperatorSet.GenEmptyObj(out ImageModel);
                    HOperatorSet.GenEmptyObj(out ModelRegion);
                    HOperatorSet.GenEmptyObj(out reduce_img);
                    HOperatorSet.GenEmptyObj(out img_part);
                    HOperatorSet.GenEmptyObj(out mk_rect_region);
                    HOperatorSet.GenEmptyObj(out ref_img_min);
                    HOperatorSet.GenEmptyObj(out region_v);
                    HOperatorSet.GenEmptyObj(out rect);
                    HOperatorSet.GenEmptyObj(out ske_region);

                    FilePath = FileName = "";
                    ModelID = 0;

                    double model_light = Convert.ToDouble(textBox_model_light.Text);
                    double model_filter = Convert.ToDouble(textBox_model_filter.Text);

                    int fit_model_apply = Convert.ToInt16(checkBox_fit_model.Checked);
                    int mk_width = Convert.ToInt16(textBox_model_width.Text);

                    //获取外接矩形
                    rect.Dispose();
                    HOperatorSet.SmallestRectangle1(region, out rect_row1, out rect_column1, out rect_row2, out rect_column2);
                    HOperatorSet.GenRectangle1(out rect, rect_row1, rect_column1, rect_row2, rect_column2);
                    HOperatorSet.Intersection(rect, region, out region);

                    HOperatorSet.SetWindowParam(set_window, "flush", "true");
                    HOperatorSet.SetColor(set_window, "green");

                    if (fit_model_apply == 1)
                    {
                        ske_region.Dispose();
                        HOperatorSet.Skeleton(region, out ske_region);
                        HOperatorSet.DilationRectangle1(ske_region, out ske_region, mk_width, mk_width);
                        HOperatorSet.DispObj(ske_region, set_window);
                    }
                    else
                    {
                        HOperatorSet.DispObj(region, set_window);
                    }


                    string mk_name = comboBox_font_select.Text;

                    if (comboBox_mk_count.SelectedIndex == 0) s_mk_count = "单字码";
                    else if (comboBox_mk_count.SelectedIndex == 1) s_mk_count = "三字码";
                    else if (comboBox_mk_count.SelectedIndex == 2) s_mk_count = "四字码";

                    FilePath = "D:\\标准模板库\\" + comboBox_location.Text + "\\" + s_mk_count + "\\" + mk_name + "\\属性\\";
                    if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                    //首先判断原来是否已经创建过模板
                    if (true)
                    {
                        mk_para.mk_width = rect_column2 - rect_column1;
                        mk_para.mk_height = rect_row2 - rect_row1;
                        mk_para.mk_area = Convert.ToInt16(textBox_mk_area.Text);

                        Character_Measure.GetInstance.save_mk_attribute(mk_para, comboBox_location.Text, mk_name, s_mk_count);

                        //创建轮廓匹配模板
                        ImageModel.Dispose();
                        ModelRegion.Dispose();
                        reduce_img.Dispose();

                        bin_img.Dispose();
                        HOperatorSet.GetImageSize(set_img, out img_width, out img_height);
                        if (fit_model_apply == 1) HOperatorSet.RegionToBin(ske_region, out bin_img, 255, 0, img_width, img_height);
                        else HOperatorSet.RegionToBin(region, out bin_img, 255, 0, img_width, img_height);

                        HOperatorSet.TupleConcat(model_light, model_filter, out match_min_contrast);

                        HOperatorSet.SetCheck("~give_error");
                        HOperatorSet.ReduceDomain(bin_img, draw_roi, out reduce_img);

                        HOperatorSet.InspectShapeModel(reduce_img, out ImageModel, out ModelRegion, 1, match_min_contrast);  //获取模板Region
                        HOperatorSet.CreateScaledShapeModel(reduce_img, "auto", -3.14, 6.28, "auto", 0.9, 1.1, "auto", "auto", "use_polarity", "auto", "auto", out ModelID);
                        HOperatorSet.SetCheck("give_error");
                        FileName = "MODEL_ID.shm";
                        HOperatorSet.WriteShapeModel(ModelID, FilePath + FileName);
                        HOperatorSet.ClearShapeModel(ModelID);

                        bin_img.Dispose();
                        reduce_img.Dispose();

                        HOperatorSet.SetWindowParam(set_window, "flush", "true");
                        HOperatorSet.DispObj(set_img, set_window);
                        HOperatorSet.SetColor(set_window, "blue");
                        HOperatorSet.DispObj(ModelRegion, set_window);
                    }
                    else
                    {
                        //读取模板ID
                        //read_shape_id(ref ModelID, comboBox_font_select.Text, type);
                    }

                    center_x = (rect_column1 + rect_column2) / 2;
                    center_y = (rect_row1 + rect_row2) / 2;

                    //获取字码的搜索区域
                    //mk_rect_region.Dispose();
                    //HOperatorSet.GenRegionPoints(out mk_rect_region, center_y, center_x);
                    //HOperatorSet.DilationRectangle1(mk_rect_region, out mk_rect_region, 4, 4);  //生成字码搜索区域

                    //匹配获取模板位置
                    //reduce_img.Dispose();
                    //HOperatorSet.ReduceDomain(set_img, mk_rect_region, out reduce_img);
                    //HOperatorSet.FindShapeModel(reduce_img, ModelID, 0, 0, 0.5, 0, 0.5, "least_squares", 0, 0.9, out shape_row, out shape_column, out shape_angle, out shape_score);
                    //HOperatorSet.ClearShapeModel(ModelID);

                    shape_score = 1;
                    if (shape_score.Length > 0)  //匹配到了，则执行下面的字码缺陷分析
                    {
                        //这个时候直接做匹配并且截取图片
                        HOperatorSet.VectorAngleToRigid(center_y - mk_para.mk_height * 0.5, center_x - mk_para.mk_width * 0.5, 0, 0, 0, 0, out HomMat2D);
                        //HOperatorSet.AffineTransImageSize(set_img, out img_part, HomMat2D, "constant", mk_para.mk_width, mk_para.mk_height);

                        reduce_img.Dispose(); img_part.Dispose();
                        HOperatorSet.ReduceDomain(set_img, rect, out reduce_img);
                        HOperatorSet.CropDomain(reduce_img, out img_part);

                        region_v.Dispose();
                        HOperatorSet.AffineTransRegion(region, out region_v, HomMat2D, "nearest_neighbor");

                        HOperatorSet.CopyObj(img_part, out ref_img_min, 1, -1);

                        //窗口显示模板图片
                        HOperatorSet.SetPart(model_min_window, 0, 0, mk_para.mk_height - 1, mk_para.mk_width - 1);
                        HOperatorSet.DispObj(ref_img_min, model_min_window);

                        //写入模板图片
                        FileName = "MK_MODEL_IMG_MIN.bmp";
                        HOperatorSet.WriteImage(ref_img_min, "bmp", 0, FilePath + FileName);

                        //写入Region
                        FileName = "MK_MODEL_REGION.reg";
                        HOperatorSet.WriteRegion(region_v, FilePath + FileName);
                        region_v.Dispose();

                    }
                    else
                    {
                        MessageBox.Show("匹配失败!");
                    }



                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        public bool read_model_mk_img(ref HObject model_img_min, string location, string mk_name, string s_mk_count)
        {
            bool exist = false;

            try
            {
                HOperatorSet.GenEmptyObj(out model_img_min);

                string FilePath = "D:\\标准模板库\\" + location + "\\" + s_mk_count + "\\" + mk_name + "\\属性\\";
                string FileName = "MK_MODEL_IMG_MIN.bmp";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadImage(out model_img_min, FilePath + FileName);

                    exist = true;

                }
                else model_img_min = null;

            }
            catch (System.Exception ex)
            {

            }

            return exist;
        }

        private void comboBox_font_select_SelectionChangeCommitted(object sender, EventArgs e)
        {
            read_mk_information();
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("        是否删除(Whether to delete)?", "小提示(Note)", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    if (comboBox_mk_count.SelectedIndex == 0) s_mk_count = "单字码";
                    else if (comboBox_mk_count.SelectedIndex == 1) s_mk_count = "三字码";
                    else if (comboBox_mk_count.SelectedIndex == 2) s_mk_count = "四字码";

                    delete_all_model(comboBox_font_select.Text, comboBox_location.Text, s_mk_count);

                    HOperatorSet.ClearWindow(model_min_window);
                }
            }
            catch (System.Exception ex)
            {

            }
        }
        private void delete_all_model(string mk_name,string location, string s_mk_count)
        {
            try
            {
                string filepath = "D:\\标准模板库\\"+ location+"\\" + s_mk_count + "\\" + mk_name + "\\";

                if (FileOP.FolderExist(filepath))
                {
                    FileOP.DeleteFolder(filepath);

                    //MessageBox.Show("删除成功!");
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_load_img_Click(object sender, EventArgs e)
        {
            try
            {
                string FilePath;

                OpenFileDialog file = new OpenFileDialog();
                file.ShowDialog();
                FilePath = file.FileName;

                if (FilePath != "")
                {
                    HOperatorSet.ReadImage(out set_img, FilePath);

                    HOperatorSet.SetWindowParam(set_window, "flush", "true");  //open display

                    hWindow_set.var_add_image(set_img);
                    HOperatorSet.DispObj(set_img, set_window);

                    //处理





                    HOperatorSet.FlushBuffer(set_window);
                }


            }
            catch (System.Exception ex)
            {

            }
        }

        private void comboBox_location_SelectionChangeCommitted(object sender, EventArgs e)
        {
            read_mk_information();
        }

        private void comboBox_mk_count_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                read_mk_information();
            }
            catch (Exception)
            {

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //CameraOperate.GetInstance.Set_CamShutter(parameter, camera);
                CameraOperate.GetInstance.GrabImage(ref set_img, 0, 1, 0);

                HOperatorSet.SetWindowParam(set_window, "flush", "true");  //open display
                HOperatorSet.DispObj(set_img, set_window);
                hWindow_set.var_add_image(set_img);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReadRegisterImage(ref HObject ResisterImage, HTuple WinHandle)
        {
            try
            {
                CameraOperate.GetInstance.display_template_img(ref set_img, set_window, camera, regedit, hWindow_set);
            }
            catch (HOperatorException exception)
            {

                // ResisterImage = null;
                HOperatorSet.ClearWindow(WinHandle);

            }

        }





        private void img_process()
        {
            try
            {
                HObject reduce_img, rect;
                HTuple rect_row1, rect_row2, rect_column1, rect_column2;
                HTuple area, row, column;

                HOperatorSet.GenEmptyObj(out region);
                HOperatorSet.GenEmptyObj(out rect);
                HOperatorSet.GenEmptyObj(out reduce_img);

                int threshold = Convert.ToInt16(textBox_threshold.Text);

                reduce_img.Dispose();
                region.Dispose();
                HOperatorSet.ReduceDomain(set_img, draw_roi, out reduce_img);
                HOperatorSet.Threshold(reduce_img, out region, 0, threshold);
                HOperatorSet.OpeningRectangle1(region, out region, 2, 2);
                HOperatorSet.Connection(region, out region);
                HOperatorSet.SelectShape(region, out region, "area", "and", 30, 999999);
                HOperatorSet.Union1(region, out region);

                //获取外接矩形
                rect.Dispose();
                HOperatorSet.SmallestRectangle1(region, out rect_row1, out rect_column1, out rect_row2, out rect_column2);
                HOperatorSet.GenRectangle1(out rect, rect_row1, rect_column1, rect_row2, rect_column2);

                HOperatorSet.SetWindowParam(set_window, "flush", "true");
                HOperatorSet.DispObj(set_img, set_window);
                HOperatorSet.SetColor(set_window, "green");
                HOperatorSet.SetDraw(set_window, "fill");
                HOperatorSet.DispObj(region, set_window);
                HOperatorSet.SetColor(set_window, "blue");
                HOperatorSet.SetDraw(set_window, "margin");
                HOperatorSet.DispObj(rect, set_window);

                HOperatorSet.AreaCenter(region, out area, out row, out column);
                if (area.Length == 0) area = 0;
                textBox_mk_area.Text = area.ToIArr()[0].ToString();

            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
