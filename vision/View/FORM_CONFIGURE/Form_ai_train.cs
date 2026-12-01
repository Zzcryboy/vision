using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;

namespace vision
{
    public partial class Form_ai_train : Form
    {
        HObject train_img, train_scale_img, train_mk_img, draw_roi, draw_roi_union;
        HTuple train_window, train_mk_window, disp_window;

        bool b_mouse_press;
        string img_name;
        List<string> label_list = new List<string>();
        List<string> image_list = new List<string>();

        public bool draw_ing;

        int camera = 0;
        int regedit = 0;

        public Form_ai_train()
        {
            InitializeComponent();

            for (int i = 0; i < Memery_Operate.define_camera_no; i++) comboBox_cam_select.Items.Add("相机" + (i + 1).ToString());
            comboBox_cam_select.SelectedIndex = 0;

            comboBox_sort.Items.Add("时间");
            comboBox_sort.Items.Add("已训练");
            comboBox_sort.SelectedIndex = 1;

            camera = comboBox_cam_select.SelectedIndex;

            this.listView_log.View = System.Windows.Forms.View.Details;
            this.listView_log.HeaderStyle = ColumnHeaderStyle.None;
            this.listView_log.FullRowSelect = true;
            this.listView_log.Columns.Add("");
            this.listView_log.Columns[0].Width = this.listView_log.Width - 24;
            this.listView_log.Scrollable = true;

            train_window = hWindow_origin.hWindowControl.HalconWindow;
            train_mk_window = hWindow_mark.hWindowControl.HalconWindow;
            disp_window = hWindow_model.hWindowControl.HalconWindow;

            trackBar_mult.Value = 10;
            trackBar_add.Value = 0;
            textBox_mult.Text = "1";
            textBox_add.Text = "0";

            HOperatorSet.GenEmptyObj(out draw_roi);
            HOperatorSet.GenEmptyObj(out draw_roi_union);
            HOperatorSet.GenEmptyObj(out train_scale_img);
            HOperatorSet.GenEmptyObj(out train_img);
            HOperatorSet.GenEmptyObj(out train_mk_img);

        }

        private void Form_ai_train_Load(object sender, EventArgs e)
        {
            updata_ai_parameter();

            //自动标记OM文件夹的图片
            if (comboBox_ng_type.SelectedIndex == 0) auto_create_ok_mark();

            display_empty_img();

            timer1.Interval = 200;
            timer1.Start();
        }

        //显示一个空白图片
        private void display_empty_img()
        {
            try
            {
                HObject image;
                HOperatorSet.GenEmptyObj(out image);


                string path = Environment.CurrentDirectory + "//empty.png";
                HOperatorSet.ReadImage(out image, path);


                hWindow_model.var_add_image(image);
                HOperatorSet.DispObj(image, disp_window);
            }
            catch (Exception)
            {

            }
        }

        private void auto_create_ok_mark()
        {
            try
            {
                for (int i = 0; i < dataGridView_img_list.Rows.Count; i++)
                {
                    img_name = dataGridView_img_list.Rows[i].Cells[0].Value.ToString();

                    if (dataGridView_img_list.Rows[i].Cells[1].Value.ToString() != "OK")
                    {
                        AI_Measure.GetInstance.read_train_img(ref train_img, comboBox_ng_type.Text, img_name, camera, regedit);
                        AI_Measure.GetInstance.create_mark_ok(train_img, camera, regedit, comboBox_ng_type.Text, img_name);
                    }

                }

                //重新加载OK
                add_image_list();
            }
            catch (Exception)
            {

            }
        }


        private void updata_ai_parameter()
        {
            try
            {
                camera = comboBox_cam_select.SelectedIndex;


                AI_Measure.GetInstance.read_train_parameter(0, camera, regedit);

                //读取参数信息
                textBox_ai_train_path.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].train_path;
                textBox_ai_mark_path.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].train_mark_path;
                textBox_train_width.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].img_width.ToString();
                textBox_train_height.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].img_height.ToString();
                textBox_channel.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].img_channel.ToString();
                textBox_batch_size.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].batch_size.ToString();
                textBox_NumTrainSteps.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].NumTrainSteps.ToString();
                textBox_learn_rate.Text = Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].learn_rate.ToString();

                //获取AI不良标签分类
                label_list = AI_Measure.GetInstance.get_ai_label(comboBox_cam_select.SelectedIndex, regedit);
                comboBox_ng_type.Items.Clear();
                if (label_list.Count > 0)
                {
                    for (int i = 0; i < label_list.Count; i++) comboBox_ng_type.Items.Add(label_list[i]);
                    comboBox_ng_type.SelectedIndex = 0;
                }

                add_image_list();

            }
            catch (Exception)
            {

            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            try
            {
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].train_path = textBox_ai_train_path.Text;
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].train_mark_path = textBox_ai_mark_path.Text;
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].batch_size = Convert.ToInt32(textBox_batch_size.Text);
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].NumTrainSteps = Convert.ToInt32(textBox_NumTrainSteps.Text);
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].learn_rate = Convert.ToDouble(textBox_learn_rate.Text);
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].img_width = Convert.ToInt32(textBox_train_width.Text);
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].img_height = Convert.ToInt32(textBox_train_height.Text);
                Memery_Operate.GetInstance.ai_train_parameter[camera, regedit].img_channel = Convert.ToInt32(textBox_channel.Text);

                AI_Measure.GetInstance.save_train_parameter(camera, regedit);

            }
            catch (Exception)
            {

            }
        }



        private void add_image_list()
        {
            try
            {
                bool exist = true;
                string l_name = "OK";

                //获取图片列表
                image_list = AI_Measure.GetInstance.get_ai_image_list(comboBox_ng_type.Text, camera, regedit);

                dataGridView_img_list.Rows.Clear();

                if (image_list.Count > 0)
                {
                    for (int i = 0; i < image_list.Count; i++)
                    {
                        //查找是否对应存在的标签图片
                        exist = AI_Measure.GetInstance.query_label_img_exist(comboBox_ng_type.Text, image_list[i], camera, regedit);

                        if (exist) l_name = "OK";
                        else l_name = "NG";

                        dataGridView_img_list.Rows.Add(image_list[i], l_name);
                        if (!exist) dataGridView_img_list.Rows[dataGridView_img_list.RowCount - 1].DefaultCellStyle.BackColor = Color.Red;
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }

        private void rename_image_list()
        {
            try
            {
                //获取图片列表
                image_list = AI_Measure.GetInstance.get_ai_image_list(comboBox_ng_type.Text, camera, regedit);

                for (int i = 0; i < image_list.Count; i++)
                {

                }

            }
            catch (Exception ex)
            {

            }
        }

        private void button_next_Click(object sender, EventArgs e)
        {
            if (dataGridView_img_list.Rows.Count == 0) return;

            if (dataGridView_img_list.CurrentCell.RowIndex < dataGridView_img_list.RowCount - 1)
            {
                dataGridView_img_list.CurrentCell = dataGridView_img_list[dataGridView_img_list.CurrentCell.ColumnIndex, dataGridView_img_list.CurrentCell.RowIndex + 1];

            }
        }

        private void button_previous_Click(object sender, EventArgs e)
        {
            if (dataGridView_img_list.Rows.Count == 0) return;

            if (dataGridView_img_list.CurrentCell.RowIndex > 0)
            {
                dataGridView_img_list.CurrentCell = dataGridView_img_list[dataGridView_img_list.CurrentCell.ColumnIndex, dataGridView_img_list.CurrentCell.RowIndex - 1];
            }
        }

        private void button_rect_Click(object sender, EventArgs e)
        {
            try
            {
                hWindow_origin.ContextMenuStrip = null;
                hWindow_origin.DrawModel = true;
                DrawROI(0, ref draw_roi, train_scale_img, train_window, true, false);
                hWindow_origin.DrawModel = false;

                HOperatorSet.Union2(draw_roi_union, draw_roi, out draw_roi_union);

                hWindow_origin.ContextMenuStrip = contextMenuStrip_run1;

                hWindow_origin.DispObj(draw_roi_union, "green");


            }
            catch (System.Exception ex)
            {
                MessageBox.Show("请先注册图片!");
            }
        }

        private void button_polgy_Click(object sender, EventArgs e)
        {
            try
            {
                hWindow_origin.ContextMenuStrip = null;
                hWindow_origin.DrawModel = true;

                DrawROI(4, ref draw_roi, train_scale_img, train_window, true, false);

                hWindow_origin.DrawModel = false;

                HOperatorSet.Union2(draw_roi_union, draw_roi, out draw_roi_union);

                hWindow_origin.ContextMenuStrip = contextMenuStrip_run1;

                hWindow_origin.DispObj(draw_roi_union, "green");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("请先注册图片!");
            }
        }

        private void button_create_mark_Click(object sender, EventArgs e)
        {
            try
            {
                string local_img_name = img_name.Substring(0, img_name.IndexOf("."));

                if (AI_Measure.GetInstance.save_train_roi(draw_roi_union, comboBox_cam_select.SelectedIndex, 0, comboBox_ng_type.Text, local_img_name))
                {
                    //生成标签图
                    AI_Measure.GetInstance.create_mark_img(train_img, draw_roi_union, comboBox_cam_select.SelectedIndex, 0, comboBox_ng_type.Text, img_name, comboBox_ng_type.SelectedIndex);

                    //显示标签图
                    read_mark_img();

                    //更新当前列表数据
                    updata_mark_status(true);

                    button_next_Click(this, null);
                }

            }
            catch (Exception)
            {

            }
        }

        private void updata_mark_status(bool ok)
        {
            try
            {
                if (dataGridView_img_list.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridView_img_list.SelectedRows[0];


                    int index = selectedRow.Index;

                    if (ok)
                    {
                        dataGridView_img_list.Rows[selectedRow.Index].Cells[1].Value = "OK";
                        dataGridView_img_list.Rows[selectedRow.Index].DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        dataGridView_img_list.Rows[selectedRow.Index].Cells[1].Value = "NG";
                        dataGridView_img_list.Rows[selectedRow.Index].DefaultCellStyle.BackColor = Color.Red;
                    }



                }
            }
            catch (Exception)
            {

            }
        }



        private void button_delete_mark_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("是否确认删除标签文件?", "小提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    AI_Measure.GetInstance.delete_train_roi(comboBox_ng_type.Text, img_name, camera, regedit);

                    HOperatorSet.GenEmptyObj(out draw_roi_union);

                    updata_mark_status(false);

                }


            }
            catch (Exception)
            {

            }
        }

        private void comboBox_cam_select_SelectionChangeCommitted(object sender, EventArgs e)
        {
            updata_ai_parameter();
        }

        private void trackBar_mult_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_mult_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_add_MouseDown(object sender, MouseEventArgs e)
        {
            b_mouse_press = true;
        }

        private void trackBar_add_MouseUp(object sender, MouseEventArgs e)
        {
            b_mouse_press = false;
        }

        private void trackBar_mult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_mult.Text = ((double)trackBar_mult.Value / 10).ToString("0.0");
                    preview_scale_img();
                }

            }
            catch (System.Exception ex)
            {

            }
        }


        //图像处理，预览图像窗口
        public void preview_scale_img()
        {
            try
            {
                double mult = Convert.ToDouble(textBox_mult.Text);
                double add = Convert.ToDouble(textBox_add.Text);

                train_scale_img.Dispose();
                HOperatorSet.ScaleImage(train_img, out train_scale_img, mult, add);

                hWindow_origin.var_add_image(train_scale_img);
                HOperatorSet.DispObj(train_scale_img, train_window);
            }
            catch (System.Exception ex)
            {

            }
        }

        private void trackBar_add_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (b_mouse_press)
                {
                    textBox_add.Text = trackBar_add.Value.ToString("0.0");
                    preview_scale_img();
                }

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_select_path2_Click(object sender, EventArgs e)
        {
            try
            {


                // 设置当前选择的路径
                folderBrowserDialog.SelectedPath = "D:\\AI训练\\";

                // 允许在对话框中包括一个新建目录的按钮
                folderBrowserDialog.ShowNewFolderButton = false;

                // 设置对话框的说明信息
                folderBrowserDialog.Description = "请选择输出目录";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox_ai_mark_path.Text = folderBrowserDialog.SelectedPath;

                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_train_stop_Click(object sender, EventArgs e)
        {
            AI_Measure.GetInstance.b_stop_train = true;
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("是否确认删除原文件?", "小提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                AI_Measure.GetInstance.delete_train_img(comboBox_ng_type.Text, img_name, camera, regedit);
                AI_Measure.GetInstance.delete_train_roi(comboBox_ng_type.Text, img_name, camera, regedit);

                add_image_list();
            }
        }

        private void dataGridView_img_list_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView_img_list.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridView_img_list.SelectedRows[0];

                    // 假设每行有3列，通过索引获取列数据
                    string FileName = selectedRow.Cells[0].Value.ToString();

                    //去除后缀
                    img_name = FileName;

                    //显示原始图片
                    if (AI_Measure.GetInstance.read_train_img(ref train_img, comboBox_ng_type.Text, FileName, camera, regedit))
                    {
                        HOperatorSet.SetWindowParam(train_window, "flush", "true");
                        preview_scale_img();
                    }

                    hWindow_origin.clear_all_object();

                    //显示标签图片
                    read_mark_img();

                    if (AI_Measure.GetInstance.read_train_roi(ref draw_roi_union, comboBox_ng_type.Text, img_name.Substring(0, img_name.IndexOf(".")), camera, regedit))
                    {
                        HOperatorSet.SetColor(train_window, "green");
                        HOperatorSet.DispObj(draw_roi_union, train_window);
                        hWindow_origin.DispObj(draw_roi_union, "green");
                    }


                }
            }
            catch (Exception)
            {

            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                hWindow_origin.clear_all_object();
                HOperatorSet.SetWindowParam(train_mk_window, "flush", "true");
                HOperatorSet.SetWindowParam(train_window, "flush", "true");

                //HOperatorSet.DispObj(train_img, train_window);
                //HOperatorSet.DispObj(train_mk_img, train_mk_window);

                preview_scale_img();

                HOperatorSet.GenEmptyObj(out draw_roi_union);
            }
            catch (Exception)
            {

            }
        }

        private void button_rename_Click(object sender, EventArgs e)
        {
            try
            {
                AI_Measure.GetInstance.rename_ai_image_list(camera, regedit);

                add_image_list();
            }
            catch (Exception)
            {


            }

        }

        private void button_delete_mk_Click(object sender, EventArgs e)
        {
            try
            {
                //删除标签文件
                if (MessageBox.Show("是否确认删除标签文件?", "小提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    AI_Measure.GetInstance.delete_train_mark_img(camera, comboBox_ng_type.Text);

                    add_image_list();
                }
            }
            catch (Exception)
            {

            }
        }

        private void comboBox_sort_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                dataGridView_img_list.Sort(dataGridView_img_list.Columns[comboBox_sort.SelectedIndex], ListSortDirection.Ascending);
            }
            catch (Exception)
            {

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                image_list = AI_Measure.GetInstance.get_ai_image_list_bmp(comboBox_ng_type.Text, camera, regedit);
            }
            catch (Exception)
            {


            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (comboBox_ng_type.SelectedIndex == 0)
            {
                button_rect.Enabled = false;
                button_polgy.Enabled = false;
            }
            else
            {
                button_rect.Enabled = true;
                button_polgy.Enabled = true;
            }
        }

        private void button_circle_Click(object sender, EventArgs e)
        {
            try
            {
                hWindow_origin.ContextMenuStrip = null;
                hWindow_origin.DrawModel = true;
                DrawROI(2, ref draw_roi, train_scale_img, train_window, true, false);
                hWindow_origin.DrawModel = false;

                HOperatorSet.Union2(draw_roi_union, draw_roi, out draw_roi_union);

                hWindow_origin.ContextMenuStrip = contextMenuStrip_run1;

                hWindow_origin.DispObj(draw_roi_union, "green");


            }
            catch (System.Exception ex)
            {
                MessageBox.Show("请先注册图片!");
            }
        }

        private void button_reset_Click(object sender, EventArgs e)
        {
            if (button_reset.Text.Contains("重置开"))
            {
                button_reset.Text = "重置关";
                button_reset.BackColor = Color.AntiqueWhite;

                AI_Measure.GetInstance.b_train_reset=false;
            }
            else
            {
                button_reset.Text = "重置开";
                button_reset.BackColor = Color.FromArgb(0, 255, 0);

                AI_Measure.GetInstance.b_train_reset = true;
            }
        }

        private void button_train_Click(object sender, EventArgs e)
        {
            try
            {
                if (AI_Measure.GetInstance.b_train_busy)
                {
                    MessageBox.Show("训练忙碌中!");
                    return;
                }

                AI_Measure.GetInstance.local_ai_train_parameter[camera].img_width = Convert.ToInt32(textBox_train_width.Text);
                AI_Measure.GetInstance.local_ai_train_parameter[camera].img_height = Convert.ToInt32(textBox_train_height.Text);
                AI_Measure.GetInstance.local_ai_train_parameter[camera].img_channel = Convert.ToInt32(textBox_channel.Text);
                AI_Measure.GetInstance.local_ai_train_parameter[camera].batch_size = Convert.ToInt32(textBox_batch_size.Text);
                AI_Measure.GetInstance.local_ai_train_parameter[camera].NumTrainSteps = Convert.ToInt32(textBox_NumTrainSteps.Text);
                AI_Measure.GetInstance.local_ai_train_parameter[camera].learn_rate = Convert.ToDouble(textBox_learn_rate.Text);

                AI_Measure.GetInstance.b_stop_train = false;

                listView_log.Items.Clear();
                AI_Measure.GetInstance.add_log("开始训练!", ref listView_log);

                Task t1 = Task.Factory.StartNew(() =>
                {
                    AI_Measure.GetInstance.ai_train_segmenta(disp_window, comboBox_cam_select.SelectedIndex, ref listView_log);
                });
            }
            catch (Exception)
            {

            }
        }

        private void button_select_path1_Click(object sender, EventArgs e)
        {
            try
            {
                // 设置当前选择的路径
                folderBrowserDialog.SelectedPath = "D:\\AI训练\\";

                // 允许在对话框中包括一个新建目录的按钮
                folderBrowserDialog.ShowNewFolderButton = false;

                // 设置对话框的说明信息
                folderBrowserDialog.Description = "请选择输出目录";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox_ai_train_path.Text = folderBrowserDialog.SelectedPath;

                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox_ng_type_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                add_image_list();

                //自动标记OM文件夹的图片
                if (comboBox_ng_type.SelectedIndex == 0 && comboBox_ng_type.Text.ToUpper() == "OK")
                {

                    GlobalVariables.display_note = "正在自动标注中......";
                    Form_note frmwait = new Form_note();
                    frmwait.Show();
                    frmwait.Refresh();

                    auto_create_ok_mark();

                    frmwait.Close();
                    this.Show();
                }

                //默认已经训练排序
                dataGridView_img_list.Sort(dataGridView_img_list.Columns[1], ListSortDirection.Ascending);


            }
            catch (Exception)
            {
            }
        }

        public void DrawROI(int Shape, ref HObject DrawedROI, HObject image, HTuple window, bool updata, bool mask)
        {

            //draw ROI
            HTuple Row1, Row2, Column1, Column2, Phi, Radius, Radius1, Length1, Length2;

            HOperatorSet.SetWindowParam(window, "flush", "true");

            if (mask) HOperatorSet.SetColor(window, "blue");
            else HOperatorSet.SetColor(window, "green");
            HOperatorSet.SetDraw(window, "margin");
            HOperatorSet.SetLineWidth(window, 1);

            try
            {
                if (!draw_ing)
                {
                    //if (updata) HOperatorSet.DispObj(image, window);

                    switch (Shape)
                    {
                        case 0: //rectangle1
                            draw_ing = true;
                            HOperatorSet.DrawRectangle1(window, out Row1, out Column1, out Row2, out Column2);
                            HOperatorSet.GenRectangle1(out DrawedROI, Row1, Column1, Row2, Column2);


                            HOperatorSet.DispRegion(DrawedROI, window);


                            draw_ing = false;
                            break;
                        case 1://rectangle2
                            draw_ing = true;
                            HOperatorSet.DrawRectangle2(window, out Row1, out Column1, out Phi, out Length1, out Length2);
                            HOperatorSet.GenRectangle2(out DrawedROI, Row1, Column1, Phi, Length1, Length2);
                            HOperatorSet.DispRegion(DrawedROI, window);

                            draw_ing = false;

                            break;
                        case 2://circle
                            draw_ing = true;
                            HOperatorSet.DrawCircle(window, out Row1, out Column1, out Radius);

                            HOperatorSet.GenCircle(out DrawedROI, Row1, Column1, Radius);
                            HOperatorSet.DispRegion(DrawedROI, window);

                            draw_ing = false;
                            break;
                        case 3://ellipse
                            draw_ing = true;
                            HOperatorSet.DrawEllipse(window, out Row1, out Column1, out Phi, out Radius, out Radius1);
                            HOperatorSet.GenEllipse(out DrawedROI, Row1, Column1, Phi, Radius, Radius1);
                            HOperatorSet.DispRegion(DrawedROI, window);

                            draw_ing = false;
                            break;
                        case 4://polgy

                            draw_ing = true;
                            HOperatorSet.DrawRegion(out DrawedROI, window);
                            HOperatorSet.DispRegion(DrawedROI, window);

                            draw_ing = false;
                            break;
                        case 5://line
                            draw_ing = true;
                            HOperatorSet.DrawLine(window, out Row1, out Column1, out Row2, out Column2);
                            HOperatorSet.GenRegionLine(out DrawedROI, Row1, Column1, Row2, Column2);
                            HOperatorSet.DispRegion(DrawedROI, window);

                            draw_ing = false;
                            break;
                        default: break;
                    }
                }//if draw_ing
                else
                {

                    MessageBox.Show("请先鼠标右键释放窗口");
                }
            }
            catch (HOperatorException exception)
            {
                draw_ing = false;
                MessageBox.Show(exception.Message, "HALCON Error # " + exception.GetErrorNumber());
            }
        }

        private void read_mark_img()
        {
            try
            {
                if (AI_Measure.GetInstance.read_train_mk_img(ref train_mk_img, comboBox_ng_type.Text, img_name, comboBox_cam_select.SelectedIndex, 0))
                {

                    display_mark_img(camera);

                }
                else
                {
                    hWindow_mark.ClearWindow();
                }
            }
            catch (Exception)
            {


            }
        }



        private void display_mark_img(int camera)
        {
            try
            {
                //显示
                HTuple area, row, column;
                HObject region, img_results, gray_img;
                HOperatorSet.GenEmptyObj(out region);
                HOperatorSet.GenEmptyObj(out img_results);
                HOperatorSet.GenEmptyObj(out gray_img);

                region.Dispose();
                HOperatorSet.Threshold(train_mk_img, out region, 1, 255);

                gray_img.Dispose();
                if (AI_Measure.GetInstance.local_ai_train_parameter[camera].img_channel == 3)
                {
                    //是彩色图像
                    HOperatorSet.Rgb1ToGray(train_img, out gray_img);
                }
                else
                {
                    HOperatorSet.CopyObj(train_img, out gray_img, 1, -1);
                }


                img_results.Dispose();
                HOperatorSet.AddImage(gray_img, train_mk_img, out img_results, 1, 0);

                gray_img.Dispose();

                HOperatorSet.SetWindowParam(train_mk_window, "flush", "true");
                hWindow_mark.var_add_image(img_results);
                HOperatorSet.DispObj(img_results, train_mk_window);

                HOperatorSet.AreaCenter(region, out area, out row, out column);
                if (area.Length == 0) area = 0;
                if (area > 0)
                {
                    HOperatorSet.SetDraw(train_mk_window, "fill");
                    HOperatorSet.SetColor(train_mk_window, "red");
                    HOperatorSet.DispObj(region, train_mk_window);
                }



            }
            catch (Exception)
            {


            }
        }
    }
}
