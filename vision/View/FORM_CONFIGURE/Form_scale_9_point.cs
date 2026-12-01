using HalconDotNet;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace vision
{
    public partial class Form_scale_9_point : Form
    {

        FileOperate FileOP = new FileOperate();

        HObject[] scale_image = new HObject[20];
        HTuple scale_window;
        int front_dist_no = 0;

        double[] cam_x = new double[9];
        double[] cam_y = new double[9];
        double[] robot_x = new double[9];
        double[] robot_y = new double[9];

        public Form_scale_9_point()
        {
            InitializeComponent();

            scale_window = hWindow_set.hWindowControl.HalconWindow;
            hWindow_set.show_img_coordinate();

            for (int i = 0; i < 20; i++) HOperatorSet.GenEmptyObj(out scale_image[i]);

        }

        private void Form_scale_9_point_Load(object sender, EventArgs e)
        {
            //首先获取当前的系统配置

            for (int i = 1; i <= Memery_Operate.define_camera_no; i++) comboBox_cam_select.Items.Add("相机" + i.ToString());
            comboBox_cam_select.SelectedIndex = 0;

            listView_data.FullRowSelect = true;
            listView_data.View = System.Windows.Forms.View.Details;
            listView_data.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView_data.Columns.Add("检测模式", 100, HorizontalAlignment.Left);
            listView_data.Columns.Add("相机号", 0, HorizontalAlignment.Left);
            listView_data.Columns.Add("窗口号", 60, HorizontalAlignment.Left);
            listView_data.Columns.Add("测量数据", 340, HorizontalAlignment.Left);
            listView_data.Columns.Add("状态", 50, HorizontalAlignment.Left);

            //9点数据表格初始化
            for (int i = 0; i < 9; i++) dataGridView_front_dist.Rows.Add((i + 1).ToString(), "", "", "", "");
            front_dist_no = 0;   //当前指针初始化

            updata_arrow();

            //初始化读取中心标定数据
            init_scale_information();

        }

        private void init_scale_information()
        {
            try
            {

                //读取9点标定硬件信息
                int camera = comboBox_cam_select.SelectedIndex;

                textBox_lens_focal.Text = CameraOperate.GetInstance.camera_attributes[camera].lens_focal.ToString();
                textBox_pixel_size_x.Text = CameraOperate.GetInstance.camera_attributes[camera].pixel_size_x.ToString();
                textBox_pixel_size_y.Text = CameraOperate.GetInstance.camera_attributes[camera].pixel_size_y.ToString();
                textBox_image_size_x.Text = CameraOperate.GetInstance.camera_attributes[camera].image_size_x.ToString();
                textBox_image_size_y.Text = CameraOperate.GetInstance.camera_attributes[camera].image_size_y.ToString();

                //读取旋转中心标定信息
                checkBox_center_apply.Checked = Convert.ToBoolean(CameraOperate.GetInstance.camera_attributes[camera].center_scale_apply);
                textBox_init_x.Text = CameraOperate.GetInstance.camera_attributes[camera].center_init_x.ToString();
                textBox_init_y.Text = CameraOperate.GetInstance.camera_attributes[camera].center_init_y.ToString();
                textBox_init_a.Text = CameraOperate.GetInstance.camera_attributes[camera].center_init_a.ToString();
                textBox_new_x.Text = CameraOperate.GetInstance.camera_attributes[camera].center_rotato_x.ToString();
                textBox_new_y.Text = CameraOperate.GetInstance.camera_attributes[camera].center_rotato_y.ToString();
                textBox_new_angle.Text = CameraOperate.GetInstance.camera_attributes[camera].center_rotato_a.ToString();
                textBox_center_px.Text = CameraOperate.GetInstance.camera_attributes[camera].center_calculate_x.ToString();
                textBox_center_py.Text = CameraOperate.GetInstance.camera_attributes[camera].center_calculate_y.ToString();

                //读取自标定参数
                textBox_get_x1.Text = CameraOperate.GetInstance.camera_attributes[camera].self_scale_cam_x.ToString();
                textBox_get_y1.Text = CameraOperate.GetInstance.camera_attributes[camera].self_scale_cam_y.ToString();
                textBox_get_a1.Text = CameraOperate.GetInstance.camera_attributes[camera].self_scale_cam_a.ToString();
                textBox_get_robot_x1.Text = CameraOperate.GetInstance.camera_attributes[camera].self_scale_robot_x.ToString();
                textBox_get_robot_y1.Text = CameraOperate.GetInstance.camera_attributes[camera].self_scale_robot_y.ToString();
                textBox_get_robot_a1.Text = CameraOperate.GetInstance.camera_attributes[camera].self_scale_robot_a.ToString();

                read_table_data(camera);

            }
            catch (Exception)
            {

            }
        }

        //更新当前更新的数据行索引
        private void updata_arrow()
        {
            try
            {
                switch (front_dist_no)
                {
                    case 0:
                        {
                            label_front_dist1.Visible = true;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 1:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = true;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 2:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = true;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 3:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = true;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 4:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = true;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 5:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = true;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 6:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = true;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 7:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = true;
                            label_front_dist9.Visible = false;
                            break;
                        }
                    case 8:
                        {
                            label_front_dist1.Visible = false;
                            label_front_dist2.Visible = false;
                            label_front_dist3.Visible = false;
                            label_front_dist4.Visible = false;
                            label_front_dist5.Visible = false;
                            label_front_dist6.Visible = false;
                            label_front_dist7.Visible = false;
                            label_front_dist8.Visible = false;
                            label_front_dist9.Visible = true;
                            break;
                        }

                }


            }
            catch (System.Exception ex)
            {

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                double cam_x, cam_y;
                double laser_x, laser_y;

                laser_x = laser_y = 0;

                cam_x = Convert.ToDouble(textBox_cam_x.Text);
                cam_y = Convert.ToDouble(textBox_cam_y.Text);

                FileOP.coor_convert_scale(cam_x, cam_y, ref laser_x, ref laser_y, comboBox_cam_select.SelectedIndex);

                textBox_robot_x.Text = laser_x.ToString("0.000");
                textBox_robot_y.Text = laser_y.ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }
        }


        private void Form_scale_9_point_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer_camera.Stop();
        }

        private void button_load_file_Click(object sender, EventArgs e)
        {
            try
            {
                excute_scale(true, comboBox_cam_select.SelectedIndex);
            }
            catch (Exception)
            {


            }
        }

        private void button_delete_scale_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("        是否删除标定文件?", "小提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (FileOP.delete_scale_info(comboBox_cam_select.SelectedIndex))
                    {
                        CameraOperate.GetInstance.camera_attributes[comboBox_cam_select.SelectedIndex].scale_vector_pose = null;

                        //清空列表
                        for (int i = 0; i < 9; i++)
                        {
                            dataGridView_front_dist.Rows[i].Cells[1].Value = 0;
                            dataGridView_front_dist.Rows[i].Cells[2].Value = 0;
                            dataGridView_front_dist.Rows[i].Cells[3].Value = 0;
                            dataGridView_front_dist.Rows[i].Cells[4].Value = 0;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            try
            {
                double cam_x, cam_y;
                double laser_x, laser_y;

                laser_x = laser_y = 0;

                cam_x = Convert.ToDouble(textBox_cam_x.Text);
                cam_y = Convert.ToDouble(textBox_cam_y.Text);

                FileOP.coor_convert_scale(cam_x, cam_y, ref laser_x, ref laser_y, comboBox_cam_select.SelectedIndex);

                textBox_robot_x.Text = laser_x.ToString("0.000");
                textBox_robot_y.Text = laser_y.ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_configure_save_Click(object sender, EventArgs e)
        {
            try
            {
                int camera = comboBox_cam_select.SelectedIndex;

                CameraOperate.GetInstance.camera_attributes[camera].lens_focal = Convert.ToDouble(textBox_lens_focal.Text);
                CameraOperate.GetInstance.camera_attributes[camera].pixel_size_x = Convert.ToDouble(textBox_pixel_size_x.Text);
                CameraOperate.GetInstance.camera_attributes[camera].pixel_size_y = Convert.ToDouble(textBox_pixel_size_y.Text);
                CameraOperate.GetInstance.camera_attributes[camera].image_size_x = Convert.ToInt16(textBox_image_size_x.Text);
                CameraOperate.GetInstance.camera_attributes[camera].image_size_y = Convert.ToInt16(textBox_image_size_y.Text);

                CameraOperate.GetInstance.save_camera_attributes(camera);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_front_dist_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (front_dist_no > 0)
                {
                    front_dist_no--;
                    updata_arrow();

                    dataGridView_front_dist.CurrentCell = dataGridView_front_dist.Rows[front_dist_no].Cells[0];
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_front_dist_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (front_dist_no < 9)
                {
                    front_dist_no++;
                    updata_arrow();

                    dataGridView_front_dist.CurrentCell = dataGridView_front_dist.Rows[front_dist_no].Cells[0];

                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_scale_Click(object sender, EventArgs e)
        {
            try
            {
                excute_scale(false, comboBox_cam_select.SelectedIndex);
            }
            catch (Exception)
            {


            }
        }

        private void checkBox_continue_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_continue.Checked)
            {
                timer_camera.Start();

                button_snap.Enabled = false;
            }
            else
            {
                timer_camera.Stop();
                button_snap.Enabled = true;
            }
        }

        private void timer_camera_Tick(object sender, EventArgs e)
        {
            try
            {
                button_snap_Click(this, null);

                //GC.Collect();
            }
            catch (System.Exception ex)
            {

            }
        }
        private void button_snap_Click(object sender, EventArgs e)
        {
            try
            {

                manual_img_process(scale_image, scale_window, comboBox_cam_select.SelectedIndex, 0);

                //追加到表格中去
                dataGridView_front_dist.Rows[front_dist_no].Cells[1].Value = Convert.ToDouble(GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_pixel_x.ToString("0.000"));
                dataGridView_front_dist.Rows[front_dist_no].Cells[2].Value = Convert.ToDouble(GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_pixel_y.ToString("0.000"));


            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_zoom_Click(object sender, EventArgs e)
        {
            try
            {
                hWindow_set.fit_image();
            }
            catch (Exception)
            {

            }
        }

        private void button_snap1_Click(object sender, EventArgs e)
        {
            try
            {
                manual_img_process(scale_image, scale_window, comboBox_cam_select.SelectedIndex, 0);

                //追加到表格中去
                textBox_init_x.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_actual_x.ToString("0.000");
                textBox_init_y.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_actual_y.ToString("0.000");
                textBox_init_a.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_actual_angle.ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }

        }

        private void set_data_position(HTuple WindowHandle, int camera)
        {
            try
            {
                string ss1 = "Arial-" + SystemConfigure.GetInstance.SysConfigurePara.img_font_size.ToString();

                HOperatorSet.SetFont(WindowHandle, ss1);

            }
            catch (System.Exception ex)
            {

            }
        }

        private void restart_load_img_memery(ref HObject[] image, int camera, int regedit)
        {
            try
            {
                HTuple channels;
                channels = 0;

                HOperatorSet.CountChannels(image[0], out channels); //获取图片是黑白的还是彩色的

                if (channels == 3)
                {
                    for (int i = 0; i < 19; i++) image[i + 1].Dispose();

                    HOperatorSet.Rgb1ToGray(image[0], out image[1]);
                    HOperatorSet.Decompose3(image[0], out image[2], out image[3], out image[4]);
                    HOperatorSet.TransFromRgb(image[2], image[3], image[4], out image[5], out image[6], out image[7], "hsv");

                }

                //开始检测颜色萃取内存
                Pretreatment_Measure.GetInstance.run_pretreatment_measure(ref image, 0, camera, regedit, false);

            }
            catch (Exception)
            {

            }
        }

        private void manual_img_process(HObject[] origin_img, HTuple WindowHandle, int camera, int regedit)
        {
            listView_data.BeginUpdate();
            listView_data.Items.Clear();

            try
            {
                bool[] flag = new bool[10];

                CameraOperate.GetInstance.Set_CamShutter(CameraOperate.GetInstance.camera_parameter[camera, regedit], camera);
                CameraOperate.GetInstance.GrabImage(ref origin_img[0], 0, camera, CameraOperate.GetInstance.camera_parameter[camera, regedit].ImageRotate);

                restart_load_img_memery(ref origin_img, camera, regedit);

                HOperatorSet.SetWindowParam(WindowHandle, "flush", "false");  //open display
                hWindow_set.var_add_image(origin_img[0]);
                HOperatorSet.DispObj(origin_img[0], WindowHandle);

                //清空运行内存
                set_data_position(WindowHandle, camera);

                flag[0] = TemplateMatch.GetInstance.run_template_detect(origin_img, WindowHandle, WindowHandle, listView_data, true, 0, camera, regedit, 0);

                if(flag[0])
                {
                    flag[1] = Edge_Measure.GetInstance.run_edge_detect(origin_img, WindowHandle, WindowHandle, listView_data, true, 0, camera, regedit,0);
                    flag[2] = Area_Measure.GetInstance.run_area_detect(origin_img, WindowHandle, WindowHandle, listView_data, 0, camera, regedit, false, 1);
                    flag[3] = FitCircle_Measure.GetInstance.run_fitcircle_detect(origin_img, WindowHandle, WindowHandle, listView_data, 0, camera, regedit, false);
                    flag[4] = Calculate_Measure.GetInstance.run_calculate_detect(WindowHandle, WindowHandle, listView_data, true, 0, camera, regedit);
                }


                HOperatorSet.FlushBuffer(WindowHandle);  //open display
                HOperatorSet.SetWindowParam(WindowHandle, "flush", "true");  //open display
            }
            catch (Exception)
            {

            }

            listView_data.EndUpdate();
        }

        private void button_snap2_Click(object sender, EventArgs e)
        {
            try
            {
                manual_img_process(scale_image, scale_window, comboBox_cam_select.SelectedIndex, 0);

                //追加到表格中去
                textBox_new_x.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_actual_x.ToString("0.000");
                textBox_new_y.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_actual_y.ToString("0.000");
                textBox_new_angle.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_actual_angle.ToString("0.000");
            }
            catch (Exception)
            {

            }
        }

        private void button_center_Click(object sender, EventArgs e)
        {
            try
            {
                double m, c, s, angle;

                int camera = comboBox_cam_select.SelectedIndex;

                //计算旋转中心坐标
                double x1 = Convert.ToDouble(textBox_init_x.Text);
                double y1 = Convert.ToDouble(textBox_init_y.Text);
                double a1 = Convert.ToDouble(textBox_init_a.Text);

                double x2 = Convert.ToDouble(textBox_new_x.Text);
                double y2 = Convert.ToDouble(textBox_new_y.Text);
                double a2 = Convert.ToDouble(textBox_new_angle.Text);

                double center_x, center_y;
                center_x = center_y = 0;

                Data_Operate.GetInstance.calculate_rotato_center(x1, y1, a1, x2, y2, a2, out center_x, out center_y);

                textBox_center_px.Text = center_x.ToString("0.0000");
                textBox_center_py.Text = center_y.ToString("0.0000");

                //保存参数结果
                CameraOperate.GetInstance.camera_attributes[camera].center_scale_apply = Convert.ToInt32(checkBox_center_apply.Checked);
                CameraOperate.GetInstance.camera_attributes[camera].center_init_x = x1;
                CameraOperate.GetInstance.camera_attributes[camera].center_init_y = y1;
                CameraOperate.GetInstance.camera_attributes[camera].center_init_a = a1;
                CameraOperate.GetInstance.camera_attributes[camera].center_rotato_x = x2;
                CameraOperate.GetInstance.camera_attributes[camera].center_rotato_y = y2;
                CameraOperate.GetInstance.camera_attributes[camera].center_rotato_a = a2;
                CameraOperate.GetInstance.camera_attributes[camera].center_calculate_x = center_x;
                CameraOperate.GetInstance.camera_attributes[camera].center_calculate_y = center_y;

                CameraOperate.GetInstance.save_center_scale_information(camera);

                MessageBox.Show("标定成功!");

            }
            catch (Exception)
            {

            }
        }

        private void button_scale1_Click(object sender, EventArgs e)
        {
            try
            {
                int camera = comboBox_cam_select.SelectedIndex;

                CameraOperate.GetInstance.camera_attributes[camera].self_scale_cam_x = Convert.ToDouble(textBox_get_x1.Text);
                CameraOperate.GetInstance.camera_attributes[camera].self_scale_cam_y = Convert.ToDouble(textBox_get_y1.Text);
                CameraOperate.GetInstance.camera_attributes[camera].self_scale_cam_a = Convert.ToDouble(textBox_get_a1.Text);
                CameraOperate.GetInstance.camera_attributes[camera].self_scale_robot_x = Convert.ToDouble(textBox_get_robot_x1.Text);
                CameraOperate.GetInstance.camera_attributes[camera].self_scale_robot_y = Convert.ToDouble(textBox_get_robot_y1.Text);
                CameraOperate.GetInstance.camera_attributes[camera].self_scale_robot_a = Convert.ToDouble(textBox_get_robot_a1.Text);

                CameraOperate.GetInstance.save_self_scale_information(camera);

                MessageBox.Show("标定成功!");
            }
            catch (Exception)
            {

            }
        }

        private void button_scale_snap1_Click(object sender, EventArgs e)
        {
            try
            {
                manual_img_process(scale_image, scale_window, comboBox_cam_select.SelectedIndex, 0);

                //追加到表格中去
                textBox_get_x1.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_pixel_x.ToString("0.000");
                textBox_get_y1.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_pixel_y.ToString("0.000");
                textBox_get_a1.Text = GlobalVariables.tools_points_out[comboBox_cam_select.SelectedIndex, 0].data_out_actual_angle.ToString("0.000");

            }
            catch (System.Exception ex)
            {

            }
        }

        private double AngleToRad(double Angle)
        {
            return Angle * Math.PI / 180;
        }
        private double RadToAngle(double Rad)
        {
            return Rad * 180 / Math.PI;
        }


        private void excute_scale(bool b_excel_file, int camera)
        {
            try
            {
                bool flag;
                double[] camera_x, camera_y, laser_x, laser_y;
                HTuple real_coordinate_x, real_coordinate_y, real_coordinate_z, cam_coordinate_x, cam_coordinate_y, Quality;

                flag = true;
                camera_x = camera_y = laser_x = laser_y = null;
                Quality = null;

                HOperatorSet.TupleGenConst(9, 0, out real_coordinate_x);
                HOperatorSet.TupleGenConst(9, 0, out real_coordinate_y);
                HOperatorSet.TupleGenConst(9, 0, out real_coordinate_z);
                HOperatorSet.TupleGenConst(9, 0, out cam_coordinate_x);
                HOperatorSet.TupleGenConst(9, 0, out cam_coordinate_y);

                if (b_excel_file)  //读取EXCEL文件
                {

                    OpenFileDialog fileDialog = new OpenFileDialog();

                    fileDialog.Multiselect = true;
                    fileDialog.Title = "请选择文件";
                    fileDialog.Filter = "所有文件(*.*)|*.xlsx";

                    if (fileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string file_name = fileDialog.FileName;

                        //读取Excel文件
                        //flag = FileOP.read_excel_data(file_name, ref camera_x, ref camera_y, ref laser_x, ref laser_y);

                        if (!flag)
                        {
                            MessageBox.Show("文件读取失败.");
                            return;
                        }

                        //导入表格中显示出来
                        for (int i = 0; i < 9; i++)
                        {
                            dataGridView_front_dist.Rows[i].Cells[1].Value = camera_x[i];
                            dataGridView_front_dist.Rows[i].Cells[2].Value = camera_y[i];
                            dataGridView_front_dist.Rows[i].Cells[3].Value = laser_x[i];
                            dataGridView_front_dist.Rows[i].Cells[4].Value = laser_y[i];
                        }
                    }
                    else
                    {
                        return;
                    }
                }

                //开始标定
                for (int i = 0; i < 9; i++)
                {
                    cam_x[i] = Convert.ToDouble(dataGridView_front_dist.Rows[i].Cells[1].Value);
                    cam_y[i] = Convert.ToDouble(dataGridView_front_dist.Rows[i].Cells[2].Value);
                    robot_x[i] = Convert.ToDouble(dataGridView_front_dist.Rows[i].Cells[3].Value);
                    robot_y[i] = Convert.ToDouble(dataGridView_front_dist.Rows[i].Cells[4].Value);

                    cam_coordinate_x[i] = cam_x[i];
                    cam_coordinate_y[i] = cam_y[i];
                    real_coordinate_x[i] = robot_x[i];
                    real_coordinate_y[i] = robot_y[i];
                }

                //生成坐标矩阵
                if (CameraOperate.GetInstance.camera_attributes[camera].lens_focal == 0)  //是圆心镜头
                {
                    //Halcon12  才有该函数
                    HOperatorSet.VectorToAniso(cam_coordinate_x, cam_coordinate_y, real_coordinate_x, real_coordinate_y, out CameraOperate.GetInstance.camera_attributes[camera].scale_vector_pose);
                }
                else
                {
                    HOperatorSet.VectorToPose(real_coordinate_x, real_coordinate_y, real_coordinate_z, cam_coordinate_y, cam_coordinate_x, CameraOperate.GetInstance.camera_attributes[camera].CameraParam, "iterative", "error", out CameraOperate.GetInstance.camera_attributes[camera].scale_vector_pose, out Quality);
                }

                //将数据保存起来
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + CamName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                string FileName = "scale_vector_pos.tup";
                HOperatorSet.WriteTuple(CameraOperate.GetInstance.camera_attributes[camera].scale_vector_pose, FilePath + FileName);

                save_table_data(camera);

                MessageBox.Show("标定成功！");
            }
            catch (Exception)
            {


            }
        }

        private void save_table_data(int camera)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + CamName + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                for (int i = 0; i < dataGridView_front_dist.RowCount; i++)
                {
                    XElement root_xel_row = new XElement("row" + (i + 1).ToString());

                    for (int j = 0; j < dataGridView_front_dist.ColumnCount; j++)
                    {
                        XElement column_data = new XElement("column" + (j + 1).ToString(), dataGridView_front_dist.Rows[i].Cells[j].Value);

                        root_xel_row.Add(column_data);
                    }
                    root_xel.Add(root_xel_row);
                }

                XDoc.Add(root_xel);

                string FileName = "table.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void read_table_data(int camera)
        {
            try
            {
                double _data = 0;

                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + CamName + "\\";
                string FileName = "table.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    XElement root_xele = xDoc.Root;

                    for (int i = 0; i < 9; i++)
                    {
                        var node_row = root_xele.Descendants("row" + (i + 1).ToString());
                        var node_column = node_row.FirstOrDefault();  //获取子项目

                        if (node_column != null)
                        {
                            for (int j = 0; j < 5; j++)
                            {
                                _data = 0;
                                if (node_row.FirstOrDefault().Element("column" + (j + 1).ToString()) != null) _data = Convert.ToDouble(node_row.FirstOrDefault().Element("column" + (j + 1).ToString()).Value);

                                dataGridView_front_dist.Rows[i].Cells[j].Value = _data;
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox_cam_select_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                init_scale_information();

            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
