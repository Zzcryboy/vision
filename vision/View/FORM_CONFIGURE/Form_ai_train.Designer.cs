namespace vision
{
    partial class Form_ai_train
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
            this.hWindow_origin = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.contextMenuStrip_run1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.hWindow_mark = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_select_path2 = new System.Windows.Forms.Button();
            this.button_select_path1 = new System.Windows.Forms.Button();
            this.textBox_ai_mark_path = new System.Windows.Forms.TextBox();
            this.textBox_ai_train_path = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button_polgy = new System.Windows.Forms.Button();
            this.button_rect = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button_rename = new System.Windows.Forms.Button();
            this.dataGridView_img_list = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comboBox_sort = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button_delete_mk = new System.Windows.Forms.Button();
            this.button_delete = new System.Windows.Forms.Button();
            this.comboBox_ng_type = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.textBox_channel = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox_train_height = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox_train_width = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.button_save = new System.Windows.Forms.Button();
            this.button_train_stop = new System.Windows.Forms.Button();
            this.button_train = new System.Windows.Forms.Button();
            this.textBox_learn_rate = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_NumTrainSteps = new System.Windows.Forms.TextBox();
            this.label153 = new System.Windows.Forms.Label();
            this.textBox_batch_size = new System.Windows.Forms.TextBox();
            this.label152 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.comboBox_cam_select = new System.Windows.Forms.ComboBox();
            this.button_previous = new System.Windows.Forms.Button();
            this.button_next = new System.Windows.Forms.Button();
            this.button_delete_mark = new System.Windows.Forms.Button();
            this.button_create_mark = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.trackBar_add = new System.Windows.Forms.TrackBar();
            this.trackBar_mult = new System.Windows.Forms.TrackBar();
            this.textBox_add = new System.Windows.Forms.TextBox();
            this.textBox_mult = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.listView_log = new System.Windows.Forms.ListView();
            this.hWindow_model = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_reset = new System.Windows.Forms.Button();
            this.button_circle = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.contextMenuStrip_run1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_img_list)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_add)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_mult)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // hWindow_origin
            // 
            this.hWindow_origin.b_win_rect = false;
            this.hWindow_origin.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_origin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_origin.ContextMenuStrip = this.contextMenuStrip_run1;
            this.hWindow_origin.DrawModel = false;
            this.hWindow_origin.EditModel = true;
            this.hWindow_origin.Image = null;
            this.hWindow_origin.Location = new System.Drawing.Point(313, 38);
            this.hWindow_origin.Name = "hWindow_origin";
            this.hWindow_origin.Size = new System.Drawing.Size(470, 355);
            this.hWindow_origin.TabIndex = 131;
            // 
            // contextMenuStrip_run1
            // 
            this.contextMenuStrip_run1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.contextMenuStrip_run1.Name = "contextMenuStrip_run";
            this.contextMenuStrip_run1.Size = new System.Drawing.Size(125, 26);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem1.Text = "重置区域";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // hWindow_mark
            // 
            this.hWindow_mark.b_win_rect = false;
            this.hWindow_mark.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_mark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_mark.DrawModel = false;
            this.hWindow_mark.EditModel = true;
            this.hWindow_mark.Image = null;
            this.hWindow_mark.Location = new System.Drawing.Point(789, 38);
            this.hWindow_mark.Name = "hWindow_mark";
            this.hWindow_mark.Size = new System.Drawing.Size(470, 355);
            this.hWindow_mark.TabIndex = 132;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_select_path2);
            this.groupBox1.Controls.Add(this.button_select_path1);
            this.groupBox1.Controls.Add(this.textBox_ai_mark_path);
            this.groupBox1.Controls.Add(this.textBox_ai_train_path);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(304, 123);
            this.groupBox1.TabIndex = 133;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "路径设定";
            // 
            // button_select_path2
            // 
            this.button_select_path2.Location = new System.Drawing.Point(250, 77);
            this.button_select_path2.Name = "button_select_path2";
            this.button_select_path2.Size = new System.Drawing.Size(39, 23);
            this.button_select_path2.TabIndex = 5;
            this.button_select_path2.Text = "选择";
            this.button_select_path2.UseVisualStyleBackColor = true;
            this.button_select_path2.Click += new System.EventHandler(this.button_select_path2_Click);
            // 
            // button_select_path1
            // 
            this.button_select_path1.Location = new System.Drawing.Point(251, 33);
            this.button_select_path1.Name = "button_select_path1";
            this.button_select_path1.Size = new System.Drawing.Size(39, 23);
            this.button_select_path1.TabIndex = 4;
            this.button_select_path1.Text = "选择";
            this.button_select_path1.UseVisualStyleBackColor = true;
            this.button_select_path1.Click += new System.EventHandler(this.button_select_path1_Click);
            // 
            // textBox_ai_mark_path
            // 
            this.textBox_ai_mark_path.Location = new System.Drawing.Point(110, 78);
            this.textBox_ai_mark_path.Name = "textBox_ai_mark_path";
            this.textBox_ai_mark_path.Size = new System.Drawing.Size(141, 21);
            this.textBox_ai_mark_path.TabIndex = 3;
            // 
            // textBox_ai_train_path
            // 
            this.textBox_ai_train_path.Location = new System.Drawing.Point(110, 34);
            this.textBox_ai_train_path.Name = "textBox_ai_train_path";
            this.textBox_ai_train_path.Size = new System.Drawing.Size(141, 21);
            this.textBox_ai_train_path.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "AI标注图路径";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "AI训练图路径";
            // 
            // button_polgy
            // 
            this.button_polgy.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_polgy.Location = new System.Drawing.Point(95, 4);
            this.button_polgy.Name = "button_polgy";
            this.button_polgy.Size = new System.Drawing.Size(45, 25);
            this.button_polgy.TabIndex = 137;
            this.button_polgy.Text = "多边形";
            this.button_polgy.UseVisualStyleBackColor = true;
            this.button_polgy.Click += new System.EventHandler(this.button_polgy_Click);
            // 
            // button_rect
            // 
            this.button_rect.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_rect.Font = new System.Drawing.Font("宋体", 9F);
            this.button_rect.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_rect.Location = new System.Drawing.Point(3, 4);
            this.button_rect.Name = "button_rect";
            this.button_rect.Size = new System.Drawing.Size(45, 25);
            this.button_rect.TabIndex = 21;
            this.button_rect.Text = "矩形";
            this.button_rect.UseVisualStyleBackColor = true;
            this.button_rect.Click += new System.EventHandler(this.button_rect_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button_rename);
            this.groupBox3.Controls.Add(this.dataGridView_img_list);
            this.groupBox3.Controls.Add(this.comboBox_sort);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.button_delete_mk);
            this.groupBox3.Controls.Add(this.button_delete);
            this.groupBox3.Controls.Add(this.comboBox_ng_type);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Location = new System.Drawing.Point(4, 266);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(304, 524);
            this.groupBox3.TabIndex = 135;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "路径设定";
            // 
            // button_rename
            // 
            this.button_rename.Location = new System.Drawing.Point(234, 491);
            this.button_rename.Name = "button_rename";
            this.button_rename.Size = new System.Drawing.Size(61, 23);
            this.button_rename.TabIndex = 141;
            this.button_rename.Text = "重命名";
            this.button_rename.UseVisualStyleBackColor = true;
            this.button_rename.Click += new System.EventHandler(this.button_rename_Click);
            // 
            // dataGridView_img_list
            // 
            this.dataGridView_img_list.AllowUserToAddRows = false;
            this.dataGridView_img_list.AllowUserToDeleteRows = false;
            this.dataGridView_img_list.AllowUserToResizeColumns = false;
            this.dataGridView_img_list.AllowUserToResizeRows = false;
            this.dataGridView_img_list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_img_list.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView_img_list.Location = new System.Drawing.Point(19, 106);
            this.dataGridView_img_list.MultiSelect = false;
            this.dataGridView_img_list.Name = "dataGridView_img_list";
            this.dataGridView_img_list.RowHeadersVisible = false;
            this.dataGridView_img_list.RowTemplate.Height = 23;
            this.dataGridView_img_list.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_img_list.Size = new System.Drawing.Size(275, 379);
            this.dataGridView_img_list.TabIndex = 140;
            this.dataGridView_img_list.SelectionChanged += new System.EventHandler(this.dataGridView_img_list_SelectionChanged);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "图片名称";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 140;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "是否训练";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // comboBox_sort
            // 
            this.comboBox_sort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_sort.FormattingEnabled = true;
            this.comboBox_sort.Location = new System.Drawing.Point(110, 30);
            this.comboBox_sort.Name = "comboBox_sort";
            this.comboBox_sort.Size = new System.Drawing.Size(103, 20);
            this.comboBox_sort.TabIndex = 3;
            this.comboBox_sort.SelectionChangeCommitted += new System.EventHandler(this.comboBox_sort_SelectionChangeCommitted);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "排序方式";
            // 
            // button_delete_mk
            // 
            this.button_delete_mk.Location = new System.Drawing.Point(74, 491);
            this.button_delete_mk.Name = "button_delete_mk";
            this.button_delete_mk.Size = new System.Drawing.Size(61, 23);
            this.button_delete_mk.TabIndex = 139;
            this.button_delete_mk.Text = "删除标签文件";
            this.button_delete_mk.UseVisualStyleBackColor = true;
            this.button_delete_mk.Click += new System.EventHandler(this.button_delete_mk_Click);
            // 
            // button_delete
            // 
            this.button_delete.Location = new System.Drawing.Point(19, 491);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(49, 23);
            this.button_delete.TabIndex = 137;
            this.button_delete.Text = "删除";
            this.button_delete.UseVisualStyleBackColor = true;
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            // 
            // comboBox_ng_type
            // 
            this.comboBox_ng_type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_ng_type.FormattingEnabled = true;
            this.comboBox_ng_type.Location = new System.Drawing.Point(110, 70);
            this.comboBox_ng_type.Name = "comboBox_ng_type";
            this.comboBox_ng_type.Size = new System.Drawing.Size(184, 20);
            this.comboBox_ng_type.TabIndex = 2;
            this.comboBox_ng_type.SelectionChangeCommitted += new System.EventHandler(this.comboBox_ng_type_SelectionChangeCommitted);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 12);
            this.label4.TabIndex = 1;
            this.label4.Text = "当前选择不良";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.textBox_channel);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.textBox_train_height);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.textBox_train_width);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.button_save);
            this.groupBox4.Controls.Add(this.button_train_stop);
            this.groupBox4.Controls.Add(this.button_train);
            this.groupBox4.Controls.Add(this.textBox_learn_rate);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.textBox_NumTrainSteps);
            this.groupBox4.Controls.Add(this.label153);
            this.groupBox4.Controls.Add(this.textBox_batch_size);
            this.groupBox4.Controls.Add(this.label152);
            this.groupBox4.Location = new System.Drawing.Point(313, 399);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(947, 82);
            this.groupBox4.TabIndex = 136;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "训练参数";
            // 
            // textBox_channel
            // 
            this.textBox_channel.Location = new System.Drawing.Point(270, 20);
            this.textBox_channel.Name = "textBox_channel";
            this.textBox_channel.Size = new System.Drawing.Size(70, 21);
            this.textBox_channel.TabIndex = 150;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(215, 24);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 12);
            this.label10.TabIndex = 149;
            this.label10.Text = "图像通道";
            // 
            // textBox_train_height
            // 
            this.textBox_train_height.Location = new System.Drawing.Point(84, 55);
            this.textBox_train_height.Name = "textBox_train_height";
            this.textBox_train_height.Size = new System.Drawing.Size(70, 21);
            this.textBox_train_height.TabIndex = 148;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(24, 59);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 147;
            this.label8.Text = "图像高度";
            // 
            // textBox_train_width
            // 
            this.textBox_train_width.Location = new System.Drawing.Point(84, 20);
            this.textBox_train_width.Name = "textBox_train_width";
            this.textBox_train_width.Size = new System.Drawing.Size(70, 21);
            this.textBox_train_width.TabIndex = 146;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(24, 24);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 12);
            this.label9.TabIndex = 145;
            this.label9.Text = "图像宽度";
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(826, 20);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(80, 50);
            this.button_save.TabIndex = 6;
            this.button_save.Text = "保存参数";
            this.button_save.UseVisualStyleBackColor = true;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // button_train_stop
            // 
            this.button_train_stop.Location = new System.Drawing.Point(711, 20);
            this.button_train_stop.Name = "button_train_stop";
            this.button_train_stop.Size = new System.Drawing.Size(80, 50);
            this.button_train_stop.TabIndex = 144;
            this.button_train_stop.Text = "停止储存";
            this.button_train_stop.UseVisualStyleBackColor = true;
            this.button_train_stop.Click += new System.EventHandler(this.button_train_stop_Click);
            // 
            // button_train
            // 
            this.button_train.Location = new System.Drawing.Point(596, 20);
            this.button_train.Name = "button_train";
            this.button_train.Size = new System.Drawing.Size(80, 50);
            this.button_train.TabIndex = 143;
            this.button_train.Text = "训练";
            this.button_train.UseVisualStyleBackColor = true;
            this.button_train.Click += new System.EventHandler(this.button_train_Click);
            // 
            // textBox_learn_rate
            // 
            this.textBox_learn_rate.Location = new System.Drawing.Point(453, 55);
            this.textBox_learn_rate.Name = "textBox_learn_rate";
            this.textBox_learn_rate.Size = new System.Drawing.Size(70, 21);
            this.textBox_learn_rate.TabIndex = 142;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(393, 59);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 141;
            this.label5.Text = "学习率";
            // 
            // textBox_NumTrainSteps
            // 
            this.textBox_NumTrainSteps.Location = new System.Drawing.Point(453, 20);
            this.textBox_NumTrainSteps.Name = "textBox_NumTrainSteps";
            this.textBox_NumTrainSteps.Size = new System.Drawing.Size(70, 21);
            this.textBox_NumTrainSteps.TabIndex = 140;
            // 
            // label153
            // 
            this.label153.AutoSize = true;
            this.label153.Location = new System.Drawing.Point(393, 24);
            this.label153.Name = "label153";
            this.label153.Size = new System.Drawing.Size(53, 12);
            this.label153.TabIndex = 139;
            this.label153.Text = "迭代次数";
            // 
            // textBox_batch_size
            // 
            this.textBox_batch_size.Location = new System.Drawing.Point(270, 55);
            this.textBox_batch_size.Name = "textBox_batch_size";
            this.textBox_batch_size.Size = new System.Drawing.Size(70, 21);
            this.textBox_batch_size.TabIndex = 138;
            // 
            // label152
            // 
            this.label152.AutoSize = true;
            this.label152.Location = new System.Drawing.Point(215, 59);
            this.label152.Name = "label152";
            this.label152.Size = new System.Drawing.Size(53, 12);
            this.label152.TabIndex = 137;
            this.label152.Text = "批次大小";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label41.Location = new System.Drawing.Point(806, 8);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(57, 12);
            this.label41.TabIndex = 139;
            this.label41.Text = "相机切换";
            // 
            // comboBox_cam_select
            // 
            this.comboBox_cam_select.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_cam_select.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox_cam_select.FormattingEnabled = true;
            this.comboBox_cam_select.Location = new System.Drawing.Point(870, 4);
            this.comboBox_cam_select.Name = "comboBox_cam_select";
            this.comboBox_cam_select.Size = new System.Drawing.Size(65, 20);
            this.comboBox_cam_select.TabIndex = 138;
            this.comboBox_cam_select.SelectionChangeCommitted += new System.EventHandler(this.comboBox_cam_select_SelectionChangeCommitted);
            // 
            // button_previous
            // 
            this.button_previous.Location = new System.Drawing.Point(180, 4);
            this.button_previous.Name = "button_previous";
            this.button_previous.Size = new System.Drawing.Size(61, 25);
            this.button_previous.TabIndex = 139;
            this.button_previous.Text = "上一张";
            this.button_previous.UseVisualStyleBackColor = true;
            this.button_previous.Click += new System.EventHandler(this.button_previous_Click);
            // 
            // button_next
            // 
            this.button_next.Location = new System.Drawing.Point(241, 4);
            this.button_next.Name = "button_next";
            this.button_next.Size = new System.Drawing.Size(61, 25);
            this.button_next.TabIndex = 140;
            this.button_next.Text = "下一张";
            this.button_next.UseVisualStyleBackColor = true;
            this.button_next.Click += new System.EventHandler(this.button_next_Click);
            // 
            // button_delete_mark
            // 
            this.button_delete_mark.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_delete_mark.Font = new System.Drawing.Font("宋体", 9F);
            this.button_delete_mark.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_delete_mark.Location = new System.Drawing.Point(375, 4);
            this.button_delete_mark.Name = "button_delete_mark";
            this.button_delete_mark.Size = new System.Drawing.Size(61, 25);
            this.button_delete_mark.TabIndex = 22;
            this.button_delete_mark.Text = "删除标签";
            this.button_delete_mark.UseVisualStyleBackColor = true;
            this.button_delete_mark.Click += new System.EventHandler(this.button_delete_mark_Click);
            // 
            // button_create_mark
            // 
            this.button_create_mark.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_create_mark.Font = new System.Drawing.Font("宋体", 9F);
            this.button_create_mark.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_create_mark.Location = new System.Drawing.Point(308, 4);
            this.button_create_mark.Name = "button_create_mark";
            this.button_create_mark.Size = new System.Drawing.Size(61, 25);
            this.button_create_mark.TabIndex = 140;
            this.button_create_mark.Text = "生成标签";
            this.button_create_mark.UseVisualStyleBackColor = true;
            this.button_create_mark.Click += new System.EventHandler(this.button_create_mark_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.trackBar_add);
            this.groupBox2.Controls.Add(this.trackBar_mult);
            this.groupBox2.Controls.Add(this.textBox_add);
            this.groupBox2.Controls.Add(this.textBox_mult);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(9, 134);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(298, 126);
            this.groupBox2.TabIndex = 141;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "亮度设定";
            // 
            // trackBar_add
            // 
            this.trackBar_add.AutoSize = false;
            this.trackBar_add.Location = new System.Drawing.Point(72, 78);
            this.trackBar_add.Maximum = 200;
            this.trackBar_add.Minimum = -500;
            this.trackBar_add.Name = "trackBar_add";
            this.trackBar_add.Size = new System.Drawing.Size(141, 21);
            this.trackBar_add.TabIndex = 5;
            this.trackBar_add.ValueChanged += new System.EventHandler(this.trackBar_add_ValueChanged);
            this.trackBar_add.MouseDown += new System.Windows.Forms.MouseEventHandler(this.trackBar_add_MouseDown);
            this.trackBar_add.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBar_add_MouseUp);
            // 
            // trackBar_mult
            // 
            this.trackBar_mult.AutoSize = false;
            this.trackBar_mult.Location = new System.Drawing.Point(72, 33);
            this.trackBar_mult.Maximum = 50;
            this.trackBar_mult.Minimum = 10;
            this.trackBar_mult.Name = "trackBar_mult";
            this.trackBar_mult.Size = new System.Drawing.Size(141, 21);
            this.trackBar_mult.TabIndex = 4;
            this.trackBar_mult.Value = 10;
            this.trackBar_mult.ValueChanged += new System.EventHandler(this.trackBar_mult_ValueChanged);
            this.trackBar_mult.MouseDown += new System.Windows.Forms.MouseEventHandler(this.trackBar_mult_MouseDown);
            this.trackBar_mult.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBar_mult_MouseUp);
            // 
            // textBox_add
            // 
            this.textBox_add.Location = new System.Drawing.Point(246, 78);
            this.textBox_add.Name = "textBox_add";
            this.textBox_add.Size = new System.Drawing.Size(37, 21);
            this.textBox_add.TabIndex = 3;
            // 
            // textBox_mult
            // 
            this.textBox_mult.Location = new System.Drawing.Point(246, 33);
            this.textBox_mult.Name = "textBox_mult";
            this.textBox_mult.Size = new System.Drawing.Size(37, 21);
            this.textBox_mult.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "对比度";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(17, 37);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 12);
            this.label7.TabIndex = 0;
            this.label7.Text = "增益";
            // 
            // listView_log
            // 
            this.listView_log.HideSelection = false;
            this.listView_log.Location = new System.Drawing.Point(313, 485);
            this.listView_log.Name = "listView_log";
            this.listView_log.Size = new System.Drawing.Size(470, 305);
            this.listView_log.TabIndex = 142;
            this.listView_log.UseCompatibleStateImageBehavior = false;
            // 
            // hWindow_model
            // 
            this.hWindow_model.b_win_rect = false;
            this.hWindow_model.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_model.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_model.DrawModel = false;
            this.hWindow_model.EditModel = true;
            this.hWindow_model.Image = null;
            this.hWindow_model.Location = new System.Drawing.Point(789, 485);
            this.hWindow_model.Name = "hWindow_model";
            this.hWindow_model.Size = new System.Drawing.Size(471, 305);
            this.hWindow_model.TabIndex = 143;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button1.Font = new System.Drawing.Font("宋体", 9F);
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.Location = new System.Drawing.Point(473, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(45, 25);
            this.button1.TabIndex = 144;
            this.button1.Text = "转换";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.button_reset);
            this.panel1.Controls.Add(this.button_circle);
            this.panel1.Controls.Add(this.button_rect);
            this.panel1.Controls.Add(this.button_polgy);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.button_previous);
            this.panel1.Controls.Add(this.button_delete_mark);
            this.panel1.Controls.Add(this.label41);
            this.panel1.Controls.Add(this.button_create_mark);
            this.panel1.Controls.Add(this.comboBox_cam_select);
            this.panel1.Controls.Add(this.button_next);
            this.panel1.Location = new System.Drawing.Point(313, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(947, 30);
            this.panel1.TabIndex = 145;
            // 
            // button_reset
            // 
            this.button_reset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_reset.Location = new System.Drawing.Point(530, 4);
            this.button_reset.Name = "button_reset";
            this.button_reset.Size = new System.Drawing.Size(61, 25);
            this.button_reset.TabIndex = 148;
            this.button_reset.Text = "重置关";
            this.button_reset.UseVisualStyleBackColor = true;
            this.button_reset.Click += new System.EventHandler(this.button_reset_Click);
            // 
            // button_circle
            // 
            this.button_circle.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_circle.Font = new System.Drawing.Font("宋体", 9F);
            this.button_circle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_circle.Location = new System.Drawing.Point(49, 4);
            this.button_circle.Name = "button_circle";
            this.button_circle.Size = new System.Drawing.Size(45, 25);
            this.button_circle.TabIndex = 145;
            this.button_circle.Text = "圆形";
            this.button_circle.UseVisualStyleBackColor = true;
            this.button_circle.Click += new System.EventHandler(this.button_circle_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label11.ForeColor = System.Drawing.Color.Lime;
            this.label11.Location = new System.Drawing.Point(316, 42);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 12);
            this.label11.TabIndex = 146;
            this.label11.Text = "原始图";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label12.ForeColor = System.Drawing.Color.Lime;
            this.label12.Location = new System.Drawing.Point(794, 42);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 12);
            this.label12.TabIndex = 147;
            this.label12.Text = "标注图";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form_ai_train
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 796);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.hWindow_model);
            this.Controls.Add(this.listView_log);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.hWindow_mark);
            this.Controls.Add(this.hWindow_origin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form_ai_train";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AI训练";
            this.Load += new System.EventHandler(this.Form_ai_train_Load);
            this.contextMenuStrip_run1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_img_list)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_add)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_mult)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ChoiceTech.Halcon.Control.HWindow_Final hWindow_origin;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindow_mark;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox_ai_mark_path;
        private System.Windows.Forms.TextBox textBox_ai_train_path;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_rect;
        private System.Windows.Forms.Button button_polgy;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox comboBox_ng_type;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox textBox_learn_rate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_NumTrainSteps;
        private System.Windows.Forms.Label label153;
        private System.Windows.Forms.TextBox textBox_batch_size;
        private System.Windows.Forms.Label label152;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.Button button_train_stop;
        private System.Windows.Forms.Button button_train;
        private System.Windows.Forms.Button button_save;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.ComboBox comboBox_cam_select;
        private System.Windows.Forms.ComboBox comboBox_sort;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_next;
        private System.Windows.Forms.Button button_previous;
        private System.Windows.Forms.Button button_delete_mark;
        private System.Windows.Forms.Button button_create_mark;
        private System.Windows.Forms.Button button_delete_mk;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TrackBar trackBar_add;
        private System.Windows.Forms.TrackBar trackBar_mult;
        private System.Windows.Forms.TextBox textBox_add;
        private System.Windows.Forms.TextBox textBox_mult;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button_select_path2;
        private System.Windows.Forms.Button button_select_path1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.ListView listView_log;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindow_model;
        private System.Windows.Forms.DataGridView dataGridView_img_list;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_run1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.Button button_rename;
        private System.Windows.Forms.TextBox textBox_train_height;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox_train_width;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox_channel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button button_circle;
        private System.Windows.Forms.Button button_reset;
    }
}