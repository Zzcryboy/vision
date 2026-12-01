
namespace vision.FORM_SET
{
    partial class Form_camera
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
            this.components = new System.ComponentModel.Container();
            this.panel15 = new System.Windows.Forms.Panel();
            this.checkBox_display_line = new System.Windows.Forms.CheckBox();
            this.textBox_gain = new System.Windows.Forms.TextBox();
            this.label134 = new System.Windows.Forms.Label();
            this.textBox_trigger_delay = new System.Windows.Forms.TextBox();
            this.label87 = new System.Windows.Forms.Label();
            this.label133 = new System.Windows.Forms.Label();
            this.textBox_shutter = new System.Windows.Forms.TextBox();
            this.textBox_offset_rotato = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.panel17 = new System.Windows.Forms.Panel();
            this.button_load_img = new System.Windows.Forms.Button();
            this.button_cam_once = new System.Windows.Forms.Button();
            this.button_cam_real = new System.Windows.Forms.Button();
            this.label137 = new System.Windows.Forms.Label();
            this.button_save_para = new System.Windows.Forms.Button();
            this.button_save_img = new System.Windows.Forms.Button();
            this.button_snap = new System.Windows.Forms.Button();
            this.panel16 = new System.Windows.Forms.Panel();
            this.button_scale_calculate = new System.Windows.Forms.Button();
            this.button_scale_save = new System.Windows.Forms.Button();
            this.groupBox_scale = new System.Windows.Forms.GroupBox();
            this.textBox_scale_edge_strength = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.textBox_stand_x = new System.Windows.Forms.TextBox();
            this.textBox_stand_y = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.textBox_y_detect_pixel = new System.Windows.Forms.TextBox();
            this.textBox_x_detect_pixel = new System.Windows.Forms.TextBox();
            this.radioButton_y_scale_apply = new System.Windows.Forms.RadioButton();
            this.radioButton_x_scale_apply = new System.Windows.Forms.RadioButton();
            this.label186 = new System.Windows.Forms.Label();
            this.textBox_x_scale = new System.Windows.Forms.TextBox();
            this.textBox_y_scale = new System.Windows.Forms.TextBox();
            this.trackBar_scale_edge_strength = new System.Windows.Forms.TrackBar();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.radioButton_scale_9_point = new System.Windows.Forms.RadioButton();
            this.radioButton_scale_easy = new System.Windows.Forms.RadioButton();
            this.button_scale_9_point = new System.Windows.Forms.Button();
            this.label135 = new System.Windows.Forms.Label();
            this.contextMenuStrip_set = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.载入图片ToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.timer_grab = new System.Windows.Forms.Timer(this.components);
            this.panel15.SuspendLayout();
            this.panel17.SuspendLayout();
            this.panel16.SuspendLayout();
            this.groupBox_scale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_scale_edge_strength)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.contextMenuStrip_set.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel15
            // 
            this.panel15.BackColor = System.Drawing.Color.DimGray;
            this.panel15.Controls.Add(this.checkBox_display_line);
            this.panel15.Controls.Add(this.textBox_gain);
            this.panel15.Controls.Add(this.label134);
            this.panel15.Controls.Add(this.textBox_trigger_delay);
            this.panel15.Controls.Add(this.label87);
            this.panel15.Controls.Add(this.label133);
            this.panel15.Controls.Add(this.textBox_shutter);
            this.panel15.Controls.Add(this.textBox_offset_rotato);
            this.panel15.Controls.Add(this.label39);
            this.panel15.Controls.Add(this.label38);
            this.panel15.Location = new System.Drawing.Point(0, 0);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(453, 174);
            this.panel15.TabIndex = 86;
            // 
            // checkBox_display_line
            // 
            this.checkBox_display_line.AutoSize = true;
            this.checkBox_display_line.ForeColor = System.Drawing.Color.White;
            this.checkBox_display_line.Location = new System.Drawing.Point(33, 35);
            this.checkBox_display_line.Name = "checkBox_display_line";
            this.checkBox_display_line.Size = new System.Drawing.Size(84, 16);
            this.checkBox_display_line.TabIndex = 50;
            this.checkBox_display_line.Text = "十字线显示";
            this.checkBox_display_line.UseVisualStyleBackColor = true;
            // 
            // textBox_gain
            // 
            this.textBox_gain.Location = new System.Drawing.Point(308, 77);
            this.textBox_gain.MaxLength = 6;
            this.textBox_gain.Name = "textBox_gain";
            this.textBox_gain.Size = new System.Drawing.Size(100, 21);
            this.textBox_gain.TabIndex = 49;
            // 
            // label134
            // 
            this.label134.AutoSize = true;
            this.label134.BackColor = System.Drawing.Color.Transparent;
            this.label134.Font = new System.Drawing.Font("宋体", 9F);
            this.label134.ForeColor = System.Drawing.Color.White;
            this.label134.Location = new System.Drawing.Point(233, 81);
            this.label134.Name = "label134";
            this.label134.Size = new System.Drawing.Size(29, 12);
            this.label134.TabIndex = 48;
            this.label134.Text = "增益";
            // 
            // textBox_trigger_delay
            // 
            this.textBox_trigger_delay.Location = new System.Drawing.Point(307, 129);
            this.textBox_trigger_delay.MaxLength = 6;
            this.textBox_trigger_delay.Name = "textBox_trigger_delay";
            this.textBox_trigger_delay.Size = new System.Drawing.Size(100, 21);
            this.textBox_trigger_delay.TabIndex = 47;
            // 
            // label87
            // 
            this.label87.AutoSize = true;
            this.label87.BackColor = System.Drawing.Color.Transparent;
            this.label87.Font = new System.Drawing.Font("宋体", 9F);
            this.label87.ForeColor = System.Drawing.Color.White;
            this.label87.Location = new System.Drawing.Point(232, 133);
            this.label87.Name = "label87";
            this.label87.Size = new System.Drawing.Size(53, 12);
            this.label87.TabIndex = 46;
            this.label87.Text = "触发延时";
            // 
            // label133
            // 
            this.label133.AutoSize = true;
            this.label133.Font = new System.Drawing.Font("宋体", 12F);
            this.label133.ForeColor = System.Drawing.Color.Lime;
            this.label133.Location = new System.Drawing.Point(3, 4);
            this.label133.Name = "label133";
            this.label133.Size = new System.Drawing.Size(223, 16);
            this.label133.TabIndex = 0;
            this.label133.Text = "一：相机配置信息---------->";
            // 
            // textBox_shutter
            // 
            this.textBox_shutter.Location = new System.Drawing.Point(110, 77);
            this.textBox_shutter.MaxLength = 20;
            this.textBox_shutter.Name = "textBox_shutter";
            this.textBox_shutter.Size = new System.Drawing.Size(100, 21);
            this.textBox_shutter.TabIndex = 43;
            // 
            // textBox_offset_rotato
            // 
            this.textBox_offset_rotato.Location = new System.Drawing.Point(109, 129);
            this.textBox_offset_rotato.MaxLength = 6;
            this.textBox_offset_rotato.Name = "textBox_offset_rotato";
            this.textBox_offset_rotato.Size = new System.Drawing.Size(100, 21);
            this.textBox_offset_rotato.TabIndex = 45;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.BackColor = System.Drawing.Color.Transparent;
            this.label39.Font = new System.Drawing.Font("宋体", 9F);
            this.label39.ForeColor = System.Drawing.Color.White;
            this.label39.Location = new System.Drawing.Point(30, 133);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(53, 12);
            this.label39.TabIndex = 44;
            this.label39.Text = "图片旋转";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.BackColor = System.Drawing.Color.Transparent;
            this.label38.Font = new System.Drawing.Font("宋体", 9F);
            this.label38.ForeColor = System.Drawing.Color.White;
            this.label38.Location = new System.Drawing.Point(31, 81);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(53, 12);
            this.label38.TabIndex = 42;
            this.label38.Text = "快门时间";
            // 
            // panel17
            // 
            this.panel17.BackColor = System.Drawing.Color.Gray;
            this.panel17.Controls.Add(this.button_load_img);
            this.panel17.Controls.Add(this.button_cam_once);
            this.panel17.Controls.Add(this.button_cam_real);
            this.panel17.Controls.Add(this.label137);
            this.panel17.Controls.Add(this.button_save_para);
            this.panel17.Controls.Add(this.button_save_img);
            this.panel17.Controls.Add(this.button_snap);
            this.panel17.Location = new System.Drawing.Point(0, 177);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(453, 313);
            this.panel17.TabIndex = 89;
            // 
            // button_load_img
            // 
            this.button_load_img.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_load_img.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_load_img.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_load_img.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_load_img.Location = new System.Drawing.Point(273, 232);
            this.button_load_img.Name = "button_load_img";
            this.button_load_img.Size = new System.Drawing.Size(93, 43);
            this.button_load_img.TabIndex = 58;
            this.button_load_img.Text = "导入";
            this.button_load_img.UseVisualStyleBackColor = false;
            this.button_load_img.Click += new System.EventHandler(this.button_load_img_Click);
            // 
            // button_cam_once
            // 
            this.button_cam_once.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_cam_once.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_cam_once.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_cam_once.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_cam_once.Location = new System.Drawing.Point(75, 58);
            this.button_cam_once.Name = "button_cam_once";
            this.button_cam_once.Size = new System.Drawing.Size(93, 43);
            this.button_cam_once.TabIndex = 53;
            this.button_cam_once.Text = "单帧\r\n";
            this.button_cam_once.UseVisualStyleBackColor = false;
            this.button_cam_once.Click += new System.EventHandler(this.button_cam_once_Click);
            // 
            // button_cam_real
            // 
            this.button_cam_real.BackColor = System.Drawing.Color.Silver;
            this.button_cam_real.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_cam_real.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_cam_real.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_cam_real.Location = new System.Drawing.Point(273, 60);
            this.button_cam_real.Name = "button_cam_real";
            this.button_cam_real.Size = new System.Drawing.Size(93, 43);
            this.button_cam_real.TabIndex = 54;
            this.button_cam_real.Text = "连续\r\n";
            this.button_cam_real.UseVisualStyleBackColor = false;
            this.button_cam_real.Click += new System.EventHandler(this.button_cam_real_Click);
            // 
            // label137
            // 
            this.label137.AutoSize = true;
            this.label137.Font = new System.Drawing.Font("宋体", 12F);
            this.label137.ForeColor = System.Drawing.Color.Lime;
            this.label137.Location = new System.Drawing.Point(3, 4);
            this.label137.Name = "label137";
            this.label137.Size = new System.Drawing.Size(223, 16);
            this.label137.TabIndex = 0;
            this.label137.Text = "二：功能操作-------------->";
            // 
            // button_save_para
            // 
            this.button_save_para.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_save_para.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_save_para.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_save_para.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_save_para.Location = new System.Drawing.Point(75, 232);
            this.button_save_para.Name = "button_save_para";
            this.button_save_para.Size = new System.Drawing.Size(93, 43);
            this.button_save_para.TabIndex = 57;
            this.button_save_para.Text = "参数保存\r\n";
            this.button_save_para.UseVisualStyleBackColor = false;
            this.button_save_para.Click += new System.EventHandler(this.button_save_para_Click);
            // 
            // button_save_img
            // 
            this.button_save_img.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_save_img.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_save_img.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_save_img.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_save_img.Location = new System.Drawing.Point(273, 145);
            this.button_save_img.Name = "button_save_img";
            this.button_save_img.Size = new System.Drawing.Size(93, 43);
            this.button_save_img.TabIndex = 56;
            this.button_save_img.Text = "图片保存\r\n";
            this.button_save_img.UseVisualStyleBackColor = false;
            this.button_save_img.Click += new System.EventHandler(this.button_save_img_Click);
            // 
            // button_snap
            // 
            this.button_snap.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_snap.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_snap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_snap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_snap.Location = new System.Drawing.Point(75, 144);
            this.button_snap.Name = "button_snap";
            this.button_snap.Size = new System.Drawing.Size(93, 43);
            this.button_snap.TabIndex = 55;
            this.button_snap.Text = "拍摄\r\n";
            this.button_snap.UseVisualStyleBackColor = false;
            this.button_snap.Click += new System.EventHandler(this.button_snap_Click);
            // 
            // panel16
            // 
            this.panel16.BackColor = System.Drawing.Color.Black;
            this.panel16.Controls.Add(this.button_scale_calculate);
            this.panel16.Controls.Add(this.button_scale_save);
            this.panel16.Controls.Add(this.groupBox_scale);
            this.panel16.Controls.Add(this.groupBox4);
            this.panel16.Controls.Add(this.button_scale_9_point);
            this.panel16.Controls.Add(this.label135);
            this.panel16.Location = new System.Drawing.Point(0, 496);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(453, 264);
            this.panel16.TabIndex = 88;
            // 
            // button_scale_calculate
            // 
            this.button_scale_calculate.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_scale_calculate.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_scale_calculate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_scale_calculate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_scale_calculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_scale_calculate.ForeColor = System.Drawing.Color.Black;
            this.button_scale_calculate.Location = new System.Drawing.Point(293, 37);
            this.button_scale_calculate.Name = "button_scale_calculate";
            this.button_scale_calculate.Size = new System.Drawing.Size(70, 40);
            this.button_scale_calculate.TabIndex = 56;
            this.button_scale_calculate.Text = "计算";
            this.button_scale_calculate.UseVisualStyleBackColor = false;
            this.button_scale_calculate.Click += new System.EventHandler(this.button_scale_calculate_Click);
            // 
            // button_scale_save
            // 
            this.button_scale_save.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_scale_save.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_scale_save.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_scale_save.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_scale_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_scale_save.ForeColor = System.Drawing.Color.Black;
            this.button_scale_save.Location = new System.Drawing.Point(380, 37);
            this.button_scale_save.Name = "button_scale_save";
            this.button_scale_save.Size = new System.Drawing.Size(70, 40);
            this.button_scale_save.TabIndex = 55;
            this.button_scale_save.Text = "参数保存";
            this.button_scale_save.UseVisualStyleBackColor = false;
            this.button_scale_save.Click += new System.EventHandler(this.button_scale_save_Click);
            // 
            // groupBox_scale
            // 
            this.groupBox_scale.Controls.Add(this.textBox_scale_edge_strength);
            this.groupBox_scale.Controls.Add(this.label27);
            this.groupBox_scale.Controls.Add(this.textBox_stand_x);
            this.groupBox_scale.Controls.Add(this.textBox_stand_y);
            this.groupBox_scale.Controls.Add(this.label13);
            this.groupBox_scale.Controls.Add(this.label12);
            this.groupBox_scale.Controls.Add(this.pictureBox7);
            this.groupBox_scale.Controls.Add(this.textBox_y_detect_pixel);
            this.groupBox_scale.Controls.Add(this.textBox_x_detect_pixel);
            this.groupBox_scale.Controls.Add(this.radioButton_y_scale_apply);
            this.groupBox_scale.Controls.Add(this.radioButton_x_scale_apply);
            this.groupBox_scale.Controls.Add(this.label186);
            this.groupBox_scale.Controls.Add(this.textBox_x_scale);
            this.groupBox_scale.Controls.Add(this.textBox_y_scale);
            this.groupBox_scale.Controls.Add(this.trackBar_scale_edge_strength);
            this.groupBox_scale.ForeColor = System.Drawing.Color.White;
            this.groupBox_scale.Location = new System.Drawing.Point(6, 89);
            this.groupBox_scale.Name = "groupBox_scale";
            this.groupBox_scale.Size = new System.Drawing.Size(444, 165);
            this.groupBox_scale.TabIndex = 54;
            this.groupBox_scale.TabStop = false;
            this.groupBox_scale.Text = "标定步骤......";
            // 
            // textBox_scale_edge_strength
            // 
            this.textBox_scale_edge_strength.Location = new System.Drawing.Point(379, 30);
            this.textBox_scale_edge_strength.MaxLength = 3;
            this.textBox_scale_edge_strength.Name = "textBox_scale_edge_strength";
            this.textBox_scale_edge_strength.Size = new System.Drawing.Size(53, 21);
            this.textBox_scale_edge_strength.TabIndex = 87;
            this.textBox_scale_edge_strength.TextChanged += new System.EventHandler(this.textBox_scale_edge_strength_TextChanged);
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("宋体", 9F);
            this.label27.ForeColor = System.Drawing.Color.White;
            this.label27.Location = new System.Drawing.Point(15, 33);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(53, 12);
            this.label27.TabIndex = 86;
            this.label27.Text = "边缘强度";
            // 
            // textBox_stand_x
            // 
            this.textBox_stand_x.Font = new System.Drawing.Font("宋体", 9F);
            this.textBox_stand_x.Location = new System.Drawing.Point(231, 97);
            this.textBox_stand_x.Name = "textBox_stand_x";
            this.textBox_stand_x.Size = new System.Drawing.Size(56, 21);
            this.textBox_stand_x.TabIndex = 59;
            // 
            // textBox_stand_y
            // 
            this.textBox_stand_y.Font = new System.Drawing.Font("宋体", 9F);
            this.textBox_stand_y.Location = new System.Drawing.Point(231, 134);
            this.textBox_stand_y.Name = "textBox_stand_y";
            this.textBox_stand_y.Size = new System.Drawing.Size(56, 21);
            this.textBox_stand_y.TabIndex = 60;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("宋体", 9F);
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(227, 76);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(65, 12);
            this.label13.TabIndex = 58;
            this.label13.Text = "标准值(mm)";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("宋体", 9F);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(101, 76);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(83, 12);
            this.label12.TabIndex = 57;
            this.label12.Text = "像素值(Pixel)";
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackColor = System.Drawing.Color.Yellow;
            this.pictureBox7.Location = new System.Drawing.Point(1, 66);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(444, 1);
            this.pictureBox7.TabIndex = 13;
            this.pictureBox7.TabStop = false;
            // 
            // textBox_y_detect_pixel
            // 
            this.textBox_y_detect_pixel.Font = new System.Drawing.Font("宋体", 9F);
            this.textBox_y_detect_pixel.Location = new System.Drawing.Point(112, 134);
            this.textBox_y_detect_pixel.Name = "textBox_y_detect_pixel";
            this.textBox_y_detect_pixel.ReadOnly = true;
            this.textBox_y_detect_pixel.Size = new System.Drawing.Size(56, 21);
            this.textBox_y_detect_pixel.TabIndex = 56;
            // 
            // textBox_x_detect_pixel
            // 
            this.textBox_x_detect_pixel.Font = new System.Drawing.Font("宋体", 9F);
            this.textBox_x_detect_pixel.Location = new System.Drawing.Point(112, 97);
            this.textBox_x_detect_pixel.Name = "textBox_x_detect_pixel";
            this.textBox_x_detect_pixel.ReadOnly = true;
            this.textBox_x_detect_pixel.Size = new System.Drawing.Size(56, 21);
            this.textBox_x_detect_pixel.TabIndex = 55;
            // 
            // radioButton_y_scale_apply
            // 
            this.radioButton_y_scale_apply.AutoSize = true;
            this.radioButton_y_scale_apply.Location = new System.Drawing.Point(20, 136);
            this.radioButton_y_scale_apply.Name = "radioButton_y_scale_apply";
            this.radioButton_y_scale_apply.Size = new System.Drawing.Size(65, 16);
            this.radioButton_y_scale_apply.TabIndex = 53;
            this.radioButton_y_scale_apply.TabStop = true;
            this.radioButton_y_scale_apply.Text = "Y分辨率";
            this.radioButton_y_scale_apply.UseVisualStyleBackColor = true;
            // 
            // radioButton_x_scale_apply
            // 
            this.radioButton_x_scale_apply.AutoSize = true;
            this.radioButton_x_scale_apply.Location = new System.Drawing.Point(20, 99);
            this.radioButton_x_scale_apply.Name = "radioButton_x_scale_apply";
            this.radioButton_x_scale_apply.Size = new System.Drawing.Size(65, 16);
            this.radioButton_x_scale_apply.TabIndex = 52;
            this.radioButton_x_scale_apply.TabStop = true;
            this.radioButton_x_scale_apply.Text = "X分辨率";
            this.radioButton_x_scale_apply.UseVisualStyleBackColor = true;
            // 
            // label186
            // 
            this.label186.AutoSize = true;
            this.label186.Font = new System.Drawing.Font("宋体", 9F);
            this.label186.ForeColor = System.Drawing.Color.White;
            this.label186.Location = new System.Drawing.Point(331, 76);
            this.label186.Name = "label186";
            this.label186.Size = new System.Drawing.Size(101, 12);
            this.label186.TabIndex = 50;
            this.label186.Text = "分辨率(mm/Pixel)";
            // 
            // textBox_x_scale
            // 
            this.textBox_x_scale.Font = new System.Drawing.Font("宋体", 9F);
            this.textBox_x_scale.Location = new System.Drawing.Point(350, 97);
            this.textBox_x_scale.Name = "textBox_x_scale";
            this.textBox_x_scale.Size = new System.Drawing.Size(65, 21);
            this.textBox_x_scale.TabIndex = 46;
            // 
            // textBox_y_scale
            // 
            this.textBox_y_scale.Font = new System.Drawing.Font("宋体", 9F);
            this.textBox_y_scale.Location = new System.Drawing.Point(350, 134);
            this.textBox_y_scale.Name = "textBox_y_scale";
            this.textBox_y_scale.Size = new System.Drawing.Size(65, 21);
            this.textBox_y_scale.TabIndex = 47;
            // 
            // trackBar_scale_edge_strength
            // 
            this.trackBar_scale_edge_strength.AutoSize = false;
            this.trackBar_scale_edge_strength.BackColor = System.Drawing.Color.Black;
            this.trackBar_scale_edge_strength.Location = new System.Drawing.Point(82, 30);
            this.trackBar_scale_edge_strength.Maximum = 100;
            this.trackBar_scale_edge_strength.Minimum = 1;
            this.trackBar_scale_edge_strength.Name = "trackBar_scale_edge_strength";
            this.trackBar_scale_edge_strength.Size = new System.Drawing.Size(291, 25);
            this.trackBar_scale_edge_strength.SmallChange = 50;
            this.trackBar_scale_edge_strength.TabIndex = 85;
            this.trackBar_scale_edge_strength.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_scale_edge_strength.Value = 50;
            this.trackBar_scale_edge_strength.ValueChanged += new System.EventHandler(this.trackBar_scale_edge_strength_ValueChanged);
            this.trackBar_scale_edge_strength.MouseDown += new System.Windows.Forms.MouseEventHandler(this.trackBar_scale_edge_strength_MouseDown);
            this.trackBar_scale_edge_strength.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBar_scale_edge_strength_MouseUp);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.radioButton_scale_9_point);
            this.groupBox4.Controls.Add(this.radioButton_scale_easy);
            this.groupBox4.ForeColor = System.Drawing.Color.White;
            this.groupBox4.Location = new System.Drawing.Point(6, 29);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(189, 48);
            this.groupBox4.TabIndex = 52;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "标定算法......";
            // 
            // radioButton_scale_9_point
            // 
            this.radioButton_scale_9_point.AutoSize = true;
            this.radioButton_scale_9_point.Location = new System.Drawing.Point(111, 20);
            this.radioButton_scale_9_point.Name = "radioButton_scale_9_point";
            this.radioButton_scale_9_point.Size = new System.Drawing.Size(65, 16);
            this.radioButton_scale_9_point.TabIndex = 53;
            this.radioButton_scale_9_point.TabStop = true;
            this.radioButton_scale_9_point.Text = "9点标定";
            this.radioButton_scale_9_point.UseVisualStyleBackColor = true;
            // 
            // radioButton_scale_easy
            // 
            this.radioButton_scale_easy.AutoSize = true;
            this.radioButton_scale_easy.Location = new System.Drawing.Point(20, 20);
            this.radioButton_scale_easy.Name = "radioButton_scale_easy";
            this.radioButton_scale_easy.Size = new System.Drawing.Size(71, 16);
            this.radioButton_scale_easy.TabIndex = 52;
            this.radioButton_scale_easy.TabStop = true;
            this.radioButton_scale_easy.Text = "简易标定";
            this.radioButton_scale_easy.UseVisualStyleBackColor = true;
            // 
            // button_scale_9_point
            // 
            this.button_scale_9_point.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_scale_9_point.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_scale_9_point.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button_scale_9_point.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button_scale_9_point.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_scale_9_point.ForeColor = System.Drawing.Color.Black;
            this.button_scale_9_point.Location = new System.Drawing.Point(206, 37);
            this.button_scale_9_point.Name = "button_scale_9_point";
            this.button_scale_9_point.Size = new System.Drawing.Size(70, 40);
            this.button_scale_9_point.TabIndex = 51;
            this.button_scale_9_point.Text = "9点标定";
            this.button_scale_9_point.UseVisualStyleBackColor = false;
            this.button_scale_9_point.Click += new System.EventHandler(this.button_scale_9_point_Click);
            // 
            // label135
            // 
            this.label135.AutoSize = true;
            this.label135.Font = new System.Drawing.Font("宋体", 12F);
            this.label135.ForeColor = System.Drawing.Color.Lime;
            this.label135.Location = new System.Drawing.Point(3, 4);
            this.label135.Name = "label135";
            this.label135.Size = new System.Drawing.Size(223, 16);
            this.label135.TabIndex = 0;
            this.label135.Text = "三：相机标定信息---------->";
            // 
            // contextMenuStrip_set
            // 
            this.contextMenuStrip_set.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.载入图片ToolStripMenuItem6});
            this.contextMenuStrip_set.Name = "contextMenuStrip_set";
            this.contextMenuStrip_set.Size = new System.Drawing.Size(125, 26);
            // 
            // 载入图片ToolStripMenuItem6
            // 
            this.载入图片ToolStripMenuItem6.Name = "载入图片ToolStripMenuItem6";
            this.载入图片ToolStripMenuItem6.Size = new System.Drawing.Size(124, 22);
            this.载入图片ToolStripMenuItem6.Text = "载入图片";
            this.载入图片ToolStripMenuItem6.Click += new System.EventHandler(this.载入图片ToolStripMenuItem6_Click);
            // 
            // timer_grab
            // 
            this.timer_grab.Tick += new System.EventHandler(this.timer_grab_Tick);
            // 
            // Form_camera
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(453, 760);
            this.ControlBox = false;
            this.Controls.Add(this.panel17);
            this.Controls.Add(this.panel16);
            this.Controls.Add(this.panel15);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_camera";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_camera_Load);
            this.panel15.ResumeLayout(false);
            this.panel15.PerformLayout();
            this.panel17.ResumeLayout(false);
            this.panel17.PerformLayout();
            this.panel16.ResumeLayout(false);
            this.panel16.PerformLayout();
            this.groupBox_scale.ResumeLayout(false);
            this.groupBox_scale.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_scale_edge_strength)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.contextMenuStrip_set.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel15;
        private System.Windows.Forms.CheckBox checkBox_display_line;
        private System.Windows.Forms.TextBox textBox_gain;
        private System.Windows.Forms.Label label134;
        private System.Windows.Forms.TextBox textBox_trigger_delay;
        private System.Windows.Forms.Label label87;
        private System.Windows.Forms.Label label133;
        private System.Windows.Forms.TextBox textBox_shutter;
        private System.Windows.Forms.TextBox textBox_offset_rotato;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Panel panel17;
        private System.Windows.Forms.Button button_load_img;
        private System.Windows.Forms.Button button_cam_once;
        private System.Windows.Forms.Button button_cam_real;
        private System.Windows.Forms.Label label137;
        private System.Windows.Forms.Button button_save_para;
        private System.Windows.Forms.Button button_save_img;
        private System.Windows.Forms.Button button_snap;
        private System.Windows.Forms.Panel panel16;
        private System.Windows.Forms.Button button_scale_calculate;
        private System.Windows.Forms.Button button_scale_save;
        private System.Windows.Forms.GroupBox groupBox_scale;
        private System.Windows.Forms.TextBox textBox_scale_edge_strength;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox textBox_stand_x;
        private System.Windows.Forms.TextBox textBox_stand_y;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.TextBox textBox_y_detect_pixel;
        private System.Windows.Forms.TextBox textBox_x_detect_pixel;
        private System.Windows.Forms.RadioButton radioButton_y_scale_apply;
        private System.Windows.Forms.RadioButton radioButton_x_scale_apply;
        private System.Windows.Forms.Label label186;
        private System.Windows.Forms.TextBox textBox_x_scale;
        private System.Windows.Forms.TextBox textBox_y_scale;
        private System.Windows.Forms.TrackBar trackBar_scale_edge_strength;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton radioButton_scale_9_point;
        private System.Windows.Forms.RadioButton radioButton_scale_easy;
        private System.Windows.Forms.Button button_scale_9_point;
        private System.Windows.Forms.Label label135;
        private System.Windows.Forms.Timer timer_grab;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_set;
        private System.Windows.Forms.ToolStripMenuItem 载入图片ToolStripMenuItem6;
    }
}