
namespace vision
{
    partial class Form_set
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_set));
            this.panel5 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button_remove = new System.Windows.Forms.Button();
            this.comboBox_cam_select = new System.Windows.Forms.ComboBox();
            this.button_maskpolyg = new System.Windows.Forms.Button();
            this.comboBox_color_memery = new System.Windows.Forms.ComboBox();
            this.label306 = new System.Windows.Forms.Label();
            this.label106 = new System.Windows.Forms.Label();
            this.label423 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBox_regedit_id = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button_maskrect1 = new System.Windows.Forms.Button();
            this.button_maskrect2 = new System.Windows.Forms.Button();
            this.button_point = new System.Windows.Forms.Button();
            this.button_maskcircle = new System.Windows.Forms.Button();
            this.button_Rect1 = new System.Windows.Forms.Button();
            this.button_line = new System.Windows.Forms.Button();
            this.button_circle = new System.Windows.Forms.Button();
            this.button_polyg = new System.Windows.Forms.Button();
            this.button_rect2 = new System.Windows.Forms.Button();
            this.button_ellip = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.button_pro = new System.Windows.Forms.Button();
            this.button_camera = new System.Windows.Forms.Button();
            this.button_process = new System.Windows.Forms.Button();
            this.button_match = new System.Windows.Forms.Button();
            this.button_edge = new System.Windows.Forms.Button();
            this.button_area = new System.Windows.Forms.Button();
            this.button_fit_circle = new System.Windows.Forms.Button();
            this.button_Intensity = new System.Windows.Forms.Button();
            this.button_color_area = new System.Windows.Forms.Button();
            this.button_scratch = new System.Windows.Forms.Button();
            this.button_defect = new System.Windows.Forms.Button();
            this.button_barcode = new System.Windows.Forms.Button();
            this.button_OCR = new System.Windows.Forms.Button();
            this.button_calculate = new System.Windows.Forms.Button();
            this.button_AI = new System.Windows.Forms.Button();
            this.button_motion_control = new System.Windows.Forms.Button();
            this.button_io_configure = new System.Windows.Forms.Button();
            this.button_sys_configure = new System.Windows.Forms.Button();
            this.panel_set = new vision.Resource.NewPanel();
            this.button_mk = new System.Windows.Forms.Button();
            this.panel5.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.DimGray;
            this.panel5.Controls.Add(this.button1);
            this.panel5.Controls.Add(this.button_remove);
            this.panel5.Controls.Add(this.comboBox_cam_select);
            this.panel5.Controls.Add(this.button_maskpolyg);
            this.panel5.Controls.Add(this.comboBox_color_memery);
            this.panel5.Controls.Add(this.label306);
            this.panel5.Controls.Add(this.label106);
            this.panel5.Controls.Add(this.label423);
            this.panel5.Controls.Add(this.label5);
            this.panel5.Controls.Add(this.comboBox_regedit_id);
            this.panel5.Controls.Add(this.label1);
            this.panel5.Controls.Add(this.button_maskrect1);
            this.panel5.Controls.Add(this.button_maskrect2);
            this.panel5.Controls.Add(this.button_point);
            this.panel5.Controls.Add(this.button_maskcircle);
            this.panel5.Controls.Add(this.button_Rect1);
            this.panel5.Controls.Add(this.button_line);
            this.panel5.Controls.Add(this.button_circle);
            this.panel5.Controls.Add(this.button_polyg);
            this.panel5.Controls.Add(this.button_rect2);
            this.panel5.Controls.Add(this.button_ellip);
            this.panel5.Location = new System.Drawing.Point(74, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1350, 30);
            this.panel5.TabIndex = 18;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button1.Location = new System.Drawing.Point(528, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(45, 25);
            this.button1.TabIndex = 37;
            this.button1.Text = "扇形";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button_remove
            // 
            this.button_remove.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_remove.Location = new System.Drawing.Point(660, 2);
            this.button_remove.Name = "button_remove";
            this.button_remove.Size = new System.Drawing.Size(49, 25);
            this.button_remove.TabIndex = 45;
            this.button_remove.Text = "删除ROI";
            this.button_remove.UseVisualStyleBackColor = true;
            this.button_remove.Click += new System.EventHandler(this.button_remove_Click);
            // 
            // comboBox_cam_select
            // 
            this.comboBox_cam_select.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_cam_select.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox_cam_select.FormattingEnabled = true;
            this.comboBox_cam_select.Location = new System.Drawing.Point(1111, 5);
            this.comboBox_cam_select.Name = "comboBox_cam_select";
            this.comboBox_cam_select.Size = new System.Drawing.Size(79, 20);
            this.comboBox_cam_select.TabIndex = 1;
            this.comboBox_cam_select.SelectionChangeCommitted += new System.EventHandler(this.comboBox_cam_select_SelectionChangeCommitted);
            // 
            // button_maskpolyg
            // 
            this.button_maskpolyg.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_maskpolyg.Location = new System.Drawing.Point(573, 2);
            this.button_maskpolyg.Name = "button_maskpolyg";
            this.button_maskpolyg.Size = new System.Drawing.Size(45, 25);
            this.button_maskpolyg.TabIndex = 43;
            this.button_maskpolyg.Text = "多边形";
            this.button_maskpolyg.UseVisualStyleBackColor = true;
            this.button_maskpolyg.Click += new System.EventHandler(this.button_maskpolyg_Click);
            // 
            // comboBox_color_memery
            // 
            this.comboBox_color_memery.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_color_memery.Font = new System.Drawing.Font("宋体", 9F);
            this.comboBox_color_memery.FormattingEnabled = true;
            this.comboBox_color_memery.Location = new System.Drawing.Point(967, 5);
            this.comboBox_color_memery.Name = "comboBox_color_memery";
            this.comboBox_color_memery.Size = new System.Drawing.Size(90, 20);
            this.comboBox_color_memery.TabIndex = 14;
            this.comboBox_color_memery.SelectionChangeCommitted += new System.EventHandler(this.comboBox_color_memery_SelectionChangeCommitted);
            // 
            // label306
            // 
            this.label306.AutoSize = true;
            this.label306.Font = new System.Drawing.Font("宋体", 9F);
            this.label306.ForeColor = System.Drawing.Color.Yellow;
            this.label306.Location = new System.Drawing.Point(360, 8);
            this.label306.Name = "label306";
            this.label306.Size = new System.Drawing.Size(29, 12);
            this.label306.TabIndex = 42;
            this.label306.Text = "屏蔽";
            // 
            // label106
            // 
            this.label106.AutoSize = true;
            this.label106.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label106.ForeColor = System.Drawing.Color.Lime;
            this.label106.Location = new System.Drawing.Point(1212, 9);
            this.label106.Name = "label106";
            this.label106.Size = new System.Drawing.Size(29, 12);
            this.label106.TabIndex = 8;
            this.label106.Text = "图片";
            // 
            // label423
            // 
            this.label423.AutoSize = true;
            this.label423.BackColor = System.Drawing.Color.Transparent;
            this.label423.Font = new System.Drawing.Font("宋体", 9F);
            this.label423.ForeColor = System.Drawing.Color.Lime;
            this.label423.Location = new System.Drawing.Point(923, 9);
            this.label423.Name = "label423";
            this.label423.Size = new System.Drawing.Size(29, 12);
            this.label423.TabIndex = 13;
            this.label423.Text = "内存";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 9F);
            this.label5.ForeColor = System.Drawing.Color.Yellow;
            this.label5.Location = new System.Drawing.Point(6, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 41;
            this.label5.Text = "区域";
            // 
            // comboBox_regedit_id
            // 
            this.comboBox_regedit_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_regedit_id.Font = new System.Drawing.Font("宋体", 9F);
            this.comboBox_regedit_id.FormattingEnabled = true;
            this.comboBox_regedit_id.Location = new System.Drawing.Point(1264, 5);
            this.comboBox_regedit_id.Name = "comboBox_regedit_id";
            this.comboBox_regedit_id.Size = new System.Drawing.Size(79, 20);
            this.comboBox_regedit_id.TabIndex = 7;
            this.comboBox_regedit_id.SelectionChangeCommitted += new System.EventHandler(this.comboBox_regedit_id_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(1068, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "相机";
            // 
            // button_maskrect1
            // 
            this.button_maskrect1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_maskrect1.Location = new System.Drawing.Point(393, 2);
            this.button_maskrect1.Name = "button_maskrect1";
            this.button_maskrect1.Size = new System.Drawing.Size(45, 25);
            this.button_maskrect1.TabIndex = 39;
            this.button_maskrect1.Text = "矩形1";
            this.button_maskrect1.UseVisualStyleBackColor = true;
            this.button_maskrect1.Click += new System.EventHandler(this.button_maskrect1_Click);
            // 
            // button_maskrect2
            // 
            this.button_maskrect2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_maskrect2.Location = new System.Drawing.Point(438, 2);
            this.button_maskrect2.Name = "button_maskrect2";
            this.button_maskrect2.Size = new System.Drawing.Size(45, 25);
            this.button_maskrect2.TabIndex = 40;
            this.button_maskrect2.Text = "矩形2";
            this.button_maskrect2.UseVisualStyleBackColor = true;
            this.button_maskrect2.Click += new System.EventHandler(this.button_maskrect2_Click);
            // 
            // button_point
            // 
            this.button_point.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_point.Location = new System.Drawing.Point(310, 2);
            this.button_point.Name = "button_point";
            this.button_point.Size = new System.Drawing.Size(45, 25);
            this.button_point.TabIndex = 40;
            this.button_point.Text = "点";
            this.button_point.UseVisualStyleBackColor = true;
            this.button_point.Click += new System.EventHandler(this.button_point_Click);
            // 
            // button_maskcircle
            // 
            this.button_maskcircle.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_maskcircle.Location = new System.Drawing.Point(483, 2);
            this.button_maskcircle.Name = "button_maskcircle";
            this.button_maskcircle.Size = new System.Drawing.Size(45, 25);
            this.button_maskcircle.TabIndex = 41;
            this.button_maskcircle.Text = "圆形";
            this.button_maskcircle.UseVisualStyleBackColor = true;
            this.button_maskcircle.Click += new System.EventHandler(this.button_maskcircle_Click);
            // 
            // button_Rect1
            // 
            this.button_Rect1.BackColor = System.Drawing.Color.Transparent;
            this.button_Rect1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_Rect1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_Rect1.Location = new System.Drawing.Point(40, 2);
            this.button_Rect1.Name = "button_Rect1";
            this.button_Rect1.Size = new System.Drawing.Size(45, 25);
            this.button_Rect1.TabIndex = 34;
            this.button_Rect1.Text = "矩形1";
            this.button_Rect1.UseVisualStyleBackColor = false;
            this.button_Rect1.Click += new System.EventHandler(this.button_Rect1_Click);
            // 
            // button_line
            // 
            this.button_line.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_line.Location = new System.Drawing.Point(220, 2);
            this.button_line.Name = "button_line";
            this.button_line.Size = new System.Drawing.Size(45, 25);
            this.button_line.TabIndex = 39;
            this.button_line.Text = "直线";
            this.button_line.UseVisualStyleBackColor = true;
            this.button_line.Click += new System.EventHandler(this.button_line_Click);
            // 
            // button_circle
            // 
            this.button_circle.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_circle.Location = new System.Drawing.Point(130, 2);
            this.button_circle.Name = "button_circle";
            this.button_circle.Size = new System.Drawing.Size(45, 25);
            this.button_circle.TabIndex = 36;
            this.button_circle.Text = "圆形";
            this.button_circle.UseVisualStyleBackColor = true;
            this.button_circle.Click += new System.EventHandler(this.button_circle_Click);
            // 
            // button_polyg
            // 
            this.button_polyg.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_polyg.Location = new System.Drawing.Point(265, 2);
            this.button_polyg.Name = "button_polyg";
            this.button_polyg.Size = new System.Drawing.Size(45, 25);
            this.button_polyg.TabIndex = 38;
            this.button_polyg.Text = "多边形";
            this.button_polyg.UseVisualStyleBackColor = true;
            this.button_polyg.Click += new System.EventHandler(this.button_polyg_Click);
            // 
            // button_rect2
            // 
            this.button_rect2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_rect2.Location = new System.Drawing.Point(85, 2);
            this.button_rect2.Name = "button_rect2";
            this.button_rect2.Size = new System.Drawing.Size(45, 25);
            this.button_rect2.TabIndex = 35;
            this.button_rect2.Text = "矩形2";
            this.button_rect2.UseVisualStyleBackColor = true;
            this.button_rect2.Click += new System.EventHandler(this.button_rect2_Click);
            // 
            // button_ellip
            // 
            this.button_ellip.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_ellip.Location = new System.Drawing.Point(175, 2);
            this.button_ellip.Name = "button_ellip";
            this.button_ellip.Size = new System.Drawing.Size(45, 25);
            this.button_ellip.TabIndex = 37;
            this.button_ellip.Text = "扇形";
            this.button_ellip.UseVisualStyleBackColor = true;
            this.button_ellip.Click += new System.EventHandler(this.button_ellip_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.button_pro);
            this.flowLayoutPanel1.Controls.Add(this.button_camera);
            this.flowLayoutPanel1.Controls.Add(this.button_process);
            this.flowLayoutPanel1.Controls.Add(this.button_match);
            this.flowLayoutPanel1.Controls.Add(this.button_edge);
            this.flowLayoutPanel1.Controls.Add(this.button_area);
            this.flowLayoutPanel1.Controls.Add(this.button_fit_circle);
            this.flowLayoutPanel1.Controls.Add(this.button_Intensity);
            this.flowLayoutPanel1.Controls.Add(this.button_color_area);
            this.flowLayoutPanel1.Controls.Add(this.button_scratch);
            this.flowLayoutPanel1.Controls.Add(this.button_defect);
            this.flowLayoutPanel1.Controls.Add(this.button_barcode);
            this.flowLayoutPanel1.Controls.Add(this.button_OCR);
            this.flowLayoutPanel1.Controls.Add(this.button_mk);
            this.flowLayoutPanel1.Controls.Add(this.button_calculate);
            this.flowLayoutPanel1.Controls.Add(this.button_AI);
            this.flowLayoutPanel1.Controls.Add(this.button_motion_control);
            this.flowLayoutPanel1.Controls.Add(this.button_io_configure);
            this.flowLayoutPanel1.Controls.Add(this.button_sys_configure);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(73, 790);
            this.flowLayoutPanel1.TabIndex = 19;
            // 
            // button_pro
            // 
            this.button_pro.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_pro.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_pro.Image = ((System.Drawing.Image)(resources.GetObject("button_pro.Image")));
            this.button_pro.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_pro.Location = new System.Drawing.Point(3, 3);
            this.button_pro.Name = "button_pro";
            this.button_pro.Size = new System.Drawing.Size(65, 60);
            this.button_pro.TabIndex = 73;
            this.button_pro.Text = "程序管理";
            this.button_pro.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_pro.UseVisualStyleBackColor = true;
            this.button_pro.Click += new System.EventHandler(this.button_pro_Click);
            // 
            // button_camera
            // 
            this.button_camera.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_camera.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_camera.Image = ((System.Drawing.Image)(resources.GetObject("button_camera.Image")));
            this.button_camera.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_camera.Location = new System.Drawing.Point(3, 69);
            this.button_camera.Name = "button_camera";
            this.button_camera.Size = new System.Drawing.Size(65, 60);
            this.button_camera.TabIndex = 7;
            this.button_camera.Text = "相机画面";
            this.button_camera.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_camera.UseVisualStyleBackColor = true;
            this.button_camera.Click += new System.EventHandler(this.button_camera_Click);
            // 
            // button_process
            // 
            this.button_process.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_process.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_process.Image = ((System.Drawing.Image)(resources.GetObject("button_process.Image")));
            this.button_process.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_process.Location = new System.Drawing.Point(3, 135);
            this.button_process.Name = "button_process";
            this.button_process.Size = new System.Drawing.Size(65, 60);
            this.button_process.TabIndex = 16;
            this.button_process.Text = "预处理";
            this.button_process.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_process.UseVisualStyleBackColor = true;
            this.button_process.Click += new System.EventHandler(this.button_process_Click);
            // 
            // button_match
            // 
            this.button_match.FlatAppearance.BorderSize = 2;
            this.button_match.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_match.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_match.Image = ((System.Drawing.Image)(resources.GetObject("button_match.Image")));
            this.button_match.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_match.Location = new System.Drawing.Point(3, 201);
            this.button_match.Name = "button_match";
            this.button_match.Size = new System.Drawing.Size(65, 60);
            this.button_match.TabIndex = 56;
            this.button_match.Text = "跟踪定位";
            this.button_match.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_match.UseVisualStyleBackColor = true;
            this.button_match.Click += new System.EventHandler(this.button_match_Click);
            // 
            // button_edge
            // 
            this.button_edge.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_edge.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_edge.Image = ((System.Drawing.Image)(resources.GetObject("button_edge.Image")));
            this.button_edge.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_edge.Location = new System.Drawing.Point(3, 267);
            this.button_edge.Name = "button_edge";
            this.button_edge.Size = new System.Drawing.Size(65, 60);
            this.button_edge.TabIndex = 5;
            this.button_edge.Text = "边缘检测";
            this.button_edge.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_edge.UseVisualStyleBackColor = true;
            this.button_edge.Click += new System.EventHandler(this.button_edge_Click);
            // 
            // button_area
            // 
            this.button_area.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_area.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_area.Image = ((System.Drawing.Image)(resources.GetObject("button_area.Image")));
            this.button_area.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_area.Location = new System.Drawing.Point(3, 333);
            this.button_area.Name = "button_area";
            this.button_area.Size = new System.Drawing.Size(65, 60);
            this.button_area.TabIndex = 46;
            this.button_area.Text = "面积检测";
            this.button_area.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_area.UseVisualStyleBackColor = true;
            this.button_area.Click += new System.EventHandler(this.button_area_Click);
            // 
            // button_fit_circle
            // 
            this.button_fit_circle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_fit_circle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_fit_circle.Image = ((System.Drawing.Image)(resources.GetObject("button_fit_circle.Image")));
            this.button_fit_circle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_fit_circle.Location = new System.Drawing.Point(3, 399);
            this.button_fit_circle.Name = "button_fit_circle";
            this.button_fit_circle.Size = new System.Drawing.Size(65, 60);
            this.button_fit_circle.TabIndex = 51;
            this.button_fit_circle.Text = "拟合圆心";
            this.button_fit_circle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_fit_circle.UseVisualStyleBackColor = true;
            this.button_fit_circle.Click += new System.EventHandler(this.button_fit_circle_Click);
            // 
            // button_Intensity
            // 
            this.button_Intensity.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_Intensity.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_Intensity.Image = ((System.Drawing.Image)(resources.GetObject("button_Intensity.Image")));
            this.button_Intensity.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Intensity.Location = new System.Drawing.Point(3, 465);
            this.button_Intensity.Name = "button_Intensity";
            this.button_Intensity.Size = new System.Drawing.Size(65, 60);
            this.button_Intensity.TabIndex = 59;
            this.button_Intensity.Text = "亮度检测";
            this.button_Intensity.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Intensity.UseVisualStyleBackColor = true;
            this.button_Intensity.Click += new System.EventHandler(this.button_Intensity_Click);
            // 
            // button_color_area
            // 
            this.button_color_area.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_color_area.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_color_area.Image = ((System.Drawing.Image)(resources.GetObject("button_color_area.Image")));
            this.button_color_area.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_color_area.Location = new System.Drawing.Point(3, 531);
            this.button_color_area.Name = "button_color_area";
            this.button_color_area.Size = new System.Drawing.Size(65, 60);
            this.button_color_area.TabIndex = 61;
            this.button_color_area.Text = "颜色面积";
            this.button_color_area.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_color_area.UseVisualStyleBackColor = true;
            this.button_color_area.Click += new System.EventHandler(this.button_color_area_Click);
            // 
            // button_scratch
            // 
            this.button_scratch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_scratch.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_scratch.Image = ((System.Drawing.Image)(resources.GetObject("button_scratch.Image")));
            this.button_scratch.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_scratch.Location = new System.Drawing.Point(3, 597);
            this.button_scratch.Name = "button_scratch";
            this.button_scratch.Size = new System.Drawing.Size(65, 60);
            this.button_scratch.TabIndex = 75;
            this.button_scratch.Text = "划伤检测";
            this.button_scratch.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_scratch.UseVisualStyleBackColor = true;
            this.button_scratch.Click += new System.EventHandler(this.button_scratch_Click);
            // 
            // button_defect
            // 
            this.button_defect.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_defect.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_defect.Image = ((System.Drawing.Image)(resources.GetObject("button_defect.Image")));
            this.button_defect.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_defect.Location = new System.Drawing.Point(3, 663);
            this.button_defect.Name = "button_defect";
            this.button_defect.Size = new System.Drawing.Size(65, 60);
            this.button_defect.TabIndex = 63;
            this.button_defect.Text = "缺陷检测";
            this.button_defect.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_defect.UseVisualStyleBackColor = true;
            this.button_defect.Click += new System.EventHandler(this.button_defect_Click);
            // 
            // button_barcode
            // 
            this.button_barcode.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_barcode.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_barcode.Image = ((System.Drawing.Image)(resources.GetObject("button_barcode.Image")));
            this.button_barcode.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_barcode.Location = new System.Drawing.Point(74, 3);
            this.button_barcode.Name = "button_barcode";
            this.button_barcode.Size = new System.Drawing.Size(65, 60);
            this.button_barcode.TabIndex = 65;
            this.button_barcode.Text = "条码识别";
            this.button_barcode.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_barcode.UseVisualStyleBackColor = true;
            this.button_barcode.Click += new System.EventHandler(this.button_barcode_Click);
            // 
            // button_OCR
            // 
            this.button_OCR.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_OCR.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_OCR.Image = ((System.Drawing.Image)(resources.GetObject("button_OCR.Image")));
            this.button_OCR.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_OCR.Location = new System.Drawing.Point(74, 69);
            this.button_OCR.Name = "button_OCR";
            this.button_OCR.Size = new System.Drawing.Size(65, 60);
            this.button_OCR.TabIndex = 67;
            this.button_OCR.Text = "字符识别";
            this.button_OCR.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_OCR.UseVisualStyleBackColor = true;
            this.button_OCR.Click += new System.EventHandler(this.button_OCR_Click);
            // 
            // button_calculate
            // 
            this.button_calculate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_calculate.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_calculate.Image = ((System.Drawing.Image)(resources.GetObject("button_calculate.Image")));
            this.button_calculate.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_calculate.Location = new System.Drawing.Point(74, 201);
            this.button_calculate.Name = "button_calculate";
            this.button_calculate.Size = new System.Drawing.Size(65, 60);
            this.button_calculate.TabIndex = 53;
            this.button_calculate.Text = "计算";
            this.button_calculate.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_calculate.UseVisualStyleBackColor = true;
            this.button_calculate.Click += new System.EventHandler(this.button_calculate_Click);
            // 
            // button_AI
            // 
            this.button_AI.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_AI.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_AI.Image = ((System.Drawing.Image)(resources.GetObject("button_AI.Image")));
            this.button_AI.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_AI.Location = new System.Drawing.Point(74, 267);
            this.button_AI.Name = "button_AI";
            this.button_AI.Size = new System.Drawing.Size(65, 60);
            this.button_AI.TabIndex = 78;
            this.button_AI.Text = "AI";
            this.button_AI.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_AI.UseVisualStyleBackColor = true;
            this.button_AI.Click += new System.EventHandler(this.button_AI_Click);
            // 
            // button_motion_control
            // 
            this.button_motion_control.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_motion_control.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_motion_control.Image = ((System.Drawing.Image)(resources.GetObject("button_motion_control.Image")));
            this.button_motion_control.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_motion_control.Location = new System.Drawing.Point(74, 333);
            this.button_motion_control.Name = "button_motion_control";
            this.button_motion_control.Size = new System.Drawing.Size(65, 60);
            this.button_motion_control.TabIndex = 77;
            this.button_motion_control.Text = "运动控制";
            this.button_motion_control.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_motion_control.UseVisualStyleBackColor = true;
            this.button_motion_control.Click += new System.EventHandler(this.button_motion_control_Click);
            // 
            // button_io_configure
            // 
            this.button_io_configure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_io_configure.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_io_configure.Image = ((System.Drawing.Image)(resources.GetObject("button_io_configure.Image")));
            this.button_io_configure.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_io_configure.Location = new System.Drawing.Point(74, 399);
            this.button_io_configure.Name = "button_io_configure";
            this.button_io_configure.Size = new System.Drawing.Size(65, 60);
            this.button_io_configure.TabIndex = 74;
            this.button_io_configure.Text = "IO配置";
            this.button_io_configure.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_io_configure.UseVisualStyleBackColor = true;
            this.button_io_configure.Click += new System.EventHandler(this.button_io_configure_Click);
            // 
            // button_sys_configure
            // 
            this.button_sys_configure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_sys_configure.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_sys_configure.Image = ((System.Drawing.Image)(resources.GetObject("button_sys_configure.Image")));
            this.button_sys_configure.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_sys_configure.Location = new System.Drawing.Point(74, 465);
            this.button_sys_configure.Name = "button_sys_configure";
            this.button_sys_configure.Size = new System.Drawing.Size(65, 60);
            this.button_sys_configure.TabIndex = 71;
            this.button_sys_configure.Text = "系统配置";
            this.button_sys_configure.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_sys_configure.UseVisualStyleBackColor = true;
            this.button_sys_configure.Click += new System.EventHandler(this.button_sys_configure_Click);
            // 
            // panel_set
            // 
            this.panel_set.AutoSize = true;
            this.panel_set.BackColor = System.Drawing.Color.Black;
            this.panel_set.Location = new System.Drawing.Point(74, 31);
            this.panel_set.Name = "panel_set";
            this.panel_set.Size = new System.Drawing.Size(1350, 760);
            this.panel_set.TabIndex = 20;
            // 
            // button_mk
            // 
            this.button_mk.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_mk.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_mk.Image = ((System.Drawing.Image)(resources.GetObject("button_mk.Image")));
            this.button_mk.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_mk.Location = new System.Drawing.Point(74, 135);
            this.button_mk.Name = "button_mk";
            this.button_mk.Size = new System.Drawing.Size(65, 60);
            this.button_mk.TabIndex = 79;
            this.button_mk.Text = "字符检测";
            this.button_mk.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_mk.UseVisualStyleBackColor = true;
            this.button_mk.Click += new System.EventHandler(this.button_mk_Click);
            // 
            // Form_set
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1425, 790);
            this.ControlBox = false;
            this.Controls.Add(this.panel_set);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_set";
            this.Text = "Form_set";
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.ComboBox comboBox_cam_select;
        private System.Windows.Forms.Button button_maskpolyg;
        public System.Windows.Forms.ComboBox comboBox_color_memery;
        private System.Windows.Forms.Label label306;
        private System.Windows.Forms.Label label106;
        private System.Windows.Forms.Label label423;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBox_regedit_id;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_maskrect1;
        private System.Windows.Forms.Button button_maskrect2;
        private System.Windows.Forms.Button button_point;
        private System.Windows.Forms.Button button_maskcircle;
        private System.Windows.Forms.Button button_Rect1;
        private System.Windows.Forms.Button button_line;
        private System.Windows.Forms.Button button_circle;
        private System.Windows.Forms.Button button_polyg;
        private System.Windows.Forms.Button button_rect2;
        private System.Windows.Forms.Button button_ellip;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button button_pro;
        private System.Windows.Forms.Button button_camera;
        private System.Windows.Forms.Button button_process;
        private System.Windows.Forms.Button button_match;
        private System.Windows.Forms.Button button_edge;
        private System.Windows.Forms.Button button_area;
        private System.Windows.Forms.Button button_fit_circle;
        private System.Windows.Forms.Button button_Intensity;
        private System.Windows.Forms.Button button_color_area;
        private System.Windows.Forms.Button button_scratch;
        private System.Windows.Forms.Button button_defect;
        private System.Windows.Forms.Button button_barcode;
        private System.Windows.Forms.Button button_OCR;
        private System.Windows.Forms.Button button_calculate;
        private System.Windows.Forms.Button button_io_configure;
        private System.Windows.Forms.Button button_sys_configure;
        private Resource.NewPanel panel_set;
        private System.Windows.Forms.Button button_motion_control;
        private System.Windows.Forms.Button button_AI;
        private System.Windows.Forms.Button button_remove;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button_mk;
    }
}