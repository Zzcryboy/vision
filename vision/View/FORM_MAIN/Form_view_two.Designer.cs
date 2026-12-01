namespace vision.View.FORM_MAIN
{
    partial class Form_view_two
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
            this.contextMenuStrip_view = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.查看效果ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.载入图片ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip_view2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.panel_monitor = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox_run_regedit1 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run1 = new System.Windows.Forms.ComboBox();
            this.comboBox_run_regedit2 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run2 = new System.Windows.Forms.ComboBox();
            this.label_state = new System.Windows.Forms.Label();
            this.label_state2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label_ok_yield_cam1 = new System.Windows.Forms.Label();
            this.label_ng_cam1 = new System.Windows.Forms.Label();
            this.label_ok_cam1 = new System.Windows.Forms.Label();
            this.label_total_cam1 = new System.Windows.Forms.Label();
            this.label_ok_yield_cam2 = new System.Windows.Forms.Label();
            this.label_ng_cam2 = new System.Windows.Forms.Label();
            this.label_ok_cam2 = new System.Windows.Forms.Label();
            this.label_total_cam2 = new System.Windows.Forms.Label();
            this.hWindowControl_run = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run2 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.label2 = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.textBox_mk_product = new System.Windows.Forms.TextBox();
            this.button_set = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.listView_data = new vision.ListViewNF();
            this.checkBox_ingore_alarm = new System.Windows.Forms.CheckBox();
            this.contextMenuStrip_view.SuspendLayout();
            this.contextMenuStrip_view2.SuspendLayout();
            this.panel_monitor.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip_view
            // 
            this.contextMenuStrip_view.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.查看效果ToolStripMenuItem,
            this.载入图片ToolStripMenuItem});
            this.contextMenuStrip_view.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view.Size = new System.Drawing.Size(125, 70);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem1.Text = "原始图像";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // 查看效果ToolStripMenuItem
            // 
            this.查看效果ToolStripMenuItem.Name = "查看效果ToolStripMenuItem";
            this.查看效果ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.查看效果ToolStripMenuItem.Text = "查看效果";
            this.查看效果ToolStripMenuItem.Click += new System.EventHandler(this.查看效果ToolStripMenuItem_Click);
            // 
            // 载入图片ToolStripMenuItem
            // 
            this.载入图片ToolStripMenuItem.Name = "载入图片ToolStripMenuItem";
            this.载入图片ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.载入图片ToolStripMenuItem.Text = "载入图片";
            this.载入图片ToolStripMenuItem.Click += new System.EventHandler(this.载入图片ToolStripMenuItem_Click);
            // 
            // contextMenuStrip_view2
            // 
            this.contextMenuStrip_view2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4});
            this.contextMenuStrip_view2.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view2.Size = new System.Drawing.Size(125, 70);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem2.Text = "原始图像";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem3.Text = "查看效果";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem4.Text = "载入图片";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // panel_monitor
            // 
            this.panel_monitor.BackColor = System.Drawing.Color.Black;
            this.panel_monitor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_monitor.Controls.Add(this.label1);
            this.panel_monitor.Location = new System.Drawing.Point(1024, 472);
            this.panel_monitor.Name = "panel_monitor";
            this.panel_monitor.Size = new System.Drawing.Size(398, 317);
            this.panel_monitor.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(72, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "未选择监控项目!";
            // 
            // comboBox_run_regedit1
            // 
            this.comboBox_run_regedit1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit1.FormattingEnabled = true;
            this.comboBox_run_regedit1.Location = new System.Drawing.Point(3, 350);
            this.comboBox_run_regedit1.Name = "comboBox_run_regedit1";
            this.comboBox_run_regedit1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit1.TabIndex = 150;
            this.comboBox_run_regedit1.Visible = false;
            this.comboBox_run_regedit1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit1_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run1
            // 
            this.comboBox_img_list_run1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1.FormattingEnabled = true;
            this.comboBox_img_list_run1.Location = new System.Drawing.Point(3, 371);
            this.comboBox_img_list_run1.Name = "comboBox_img_list_run1";
            this.comboBox_img_list_run1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1.TabIndex = 149;
            this.comboBox_img_list_run1.Visible = false;
            this.comboBox_img_list_run1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_SelectionChangeCommitted);
            // 
            // comboBox_run_regedit2
            // 
            this.comboBox_run_regedit2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit2.FormattingEnabled = true;
            this.comboBox_run_regedit2.Location = new System.Drawing.Point(3, 664);
            this.comboBox_run_regedit2.Name = "comboBox_run_regedit2";
            this.comboBox_run_regedit2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit2.TabIndex = 152;
            this.comboBox_run_regedit2.Visible = false;
            this.comboBox_run_regedit2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit2_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run2
            // 
            this.comboBox_img_list_run2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run2.FormattingEnabled = true;
            this.comboBox_img_list_run2.Location = new System.Drawing.Point(3, 685);
            this.comboBox_img_list_run2.Name = "comboBox_img_list_run2";
            this.comboBox_img_list_run2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run2.TabIndex = 151;
            this.comboBox_img_list_run2.Visible = false;
            this.comboBox_img_list_run2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run2_SelectionChangeCommitted);
            // 
            // label_state
            // 
            this.label_state.BackColor = System.Drawing.Color.Black;
            this.label_state.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state.ForeColor = System.Drawing.Color.Red;
            this.label_state.Location = new System.Drawing.Point(940, 4);
            this.label_state.Name = "label_state";
            this.label_state.Size = new System.Drawing.Size(51, 31);
            this.label_state.TabIndex = 153;
            this.label_state.Text = "OK";
            this.label_state.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_state2
            // 
            this.label_state2.BackColor = System.Drawing.Color.Black;
            this.label_state2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state2.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state2.ForeColor = System.Drawing.Color.Red;
            this.label_state2.Location = new System.Drawing.Point(940, 400);
            this.label_state2.Name = "label_state2";
            this.label_state2.Size = new System.Drawing.Size(51, 31);
            this.label_state2.TabIndex = 154;
            this.label_state2.Text = "OK";
            this.label_state2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label_ok_yield_cam1
            // 
            this.label_ok_yield_cam1.AutoSize = true;
            this.label_ok_yield_cam1.BackColor = System.Drawing.Color.Black;
            this.label_ok_yield_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_yield_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_yield_cam1.Location = new System.Drawing.Point(6, 60);
            this.label_ok_yield_cam1.Name = "label_ok_yield_cam1";
            this.label_ok_yield_cam1.Size = new System.Drawing.Size(41, 12);
            this.label_ok_yield_cam1.TabIndex = 185;
            this.label_ok_yield_cam1.Text = "良率：";
            // 
            // label_ng_cam1
            // 
            this.label_ng_cam1.AutoSize = true;
            this.label_ng_cam1.BackColor = System.Drawing.Color.Black;
            this.label_ng_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ng_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_ng_cam1.Location = new System.Drawing.Point(6, 42);
            this.label_ng_cam1.Name = "label_ng_cam1";
            this.label_ng_cam1.Size = new System.Drawing.Size(29, 12);
            this.label_ng_cam1.TabIndex = 184;
            this.label_ng_cam1.Text = "NG：";
            // 
            // label_ok_cam1
            // 
            this.label_ok_cam1.AutoSize = true;
            this.label_ok_cam1.BackColor = System.Drawing.Color.Black;
            this.label_ok_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_cam1.Location = new System.Drawing.Point(6, 24);
            this.label_ok_cam1.Name = "label_ok_cam1";
            this.label_ok_cam1.Size = new System.Drawing.Size(29, 12);
            this.label_ok_cam1.TabIndex = 183;
            this.label_ok_cam1.Text = "OK：";
            // 
            // label_total_cam1
            // 
            this.label_total_cam1.AutoSize = true;
            this.label_total_cam1.BackColor = System.Drawing.Color.Black;
            this.label_total_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_total_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_total_cam1.Location = new System.Drawing.Point(6, 6);
            this.label_total_cam1.Name = "label_total_cam1";
            this.label_total_cam1.Size = new System.Drawing.Size(41, 12);
            this.label_total_cam1.TabIndex = 182;
            this.label_total_cam1.Text = "总数：";
            // 
            // label_ok_yield_cam2
            // 
            this.label_ok_yield_cam2.AutoSize = true;
            this.label_ok_yield_cam2.BackColor = System.Drawing.Color.Black;
            this.label_ok_yield_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_yield_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_yield_cam2.Location = new System.Drawing.Point(6, 457);
            this.label_ok_yield_cam2.Name = "label_ok_yield_cam2";
            this.label_ok_yield_cam2.Size = new System.Drawing.Size(41, 12);
            this.label_ok_yield_cam2.TabIndex = 189;
            this.label_ok_yield_cam2.Text = "良率：";
            // 
            // label_ng_cam2
            // 
            this.label_ng_cam2.AutoSize = true;
            this.label_ng_cam2.BackColor = System.Drawing.Color.Black;
            this.label_ng_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ng_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_ng_cam2.Location = new System.Drawing.Point(6, 439);
            this.label_ng_cam2.Name = "label_ng_cam2";
            this.label_ng_cam2.Size = new System.Drawing.Size(29, 12);
            this.label_ng_cam2.TabIndex = 188;
            this.label_ng_cam2.Text = "NG：";
            // 
            // label_ok_cam2
            // 
            this.label_ok_cam2.AutoSize = true;
            this.label_ok_cam2.BackColor = System.Drawing.Color.Black;
            this.label_ok_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_cam2.Location = new System.Drawing.Point(6, 421);
            this.label_ok_cam2.Name = "label_ok_cam2";
            this.label_ok_cam2.Size = new System.Drawing.Size(29, 12);
            this.label_ok_cam2.TabIndex = 187;
            this.label_ok_cam2.Text = "OK：";
            // 
            // label_total_cam2
            // 
            this.label_total_cam2.AutoSize = true;
            this.label_total_cam2.BackColor = System.Drawing.Color.Black;
            this.label_total_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_total_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_total_cam2.Location = new System.Drawing.Point(6, 403);
            this.label_total_cam2.Name = "label_total_cam2";
            this.label_total_cam2.Size = new System.Drawing.Size(41, 12);
            this.label_total_cam2.TabIndex = 186;
            this.label_total_cam2.Text = "总数：";
            // 
            // hWindowControl_run
            // 
            this.hWindowControl_run.b_win_rect = false;
            this.hWindowControl_run.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run.DrawModel = false;
            this.hWindowControl_run.EditModel = true;
            this.hWindowControl_run.Image = null;
            this.hWindowControl_run.Location = new System.Drawing.Point(0, 0);
            this.hWindowControl_run.Name = "hWindowControl_run";
            this.hWindowControl_run.Size = new System.Drawing.Size(1022, 395);
            this.hWindowControl_run.TabIndex = 190;
            // 
            // hWindowControl_run2
            // 
            this.hWindowControl_run2.b_win_rect = false;
            this.hWindowControl_run2.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run2.ContextMenuStrip = this.contextMenuStrip_view2;
            this.hWindowControl_run2.DrawModel = false;
            this.hWindowControl_run2.EditModel = true;
            this.hWindowControl_run2.Image = null;
            this.hWindowControl_run2.Location = new System.Drawing.Point(0, 395);
            this.hWindowControl_run2.Name = "hWindowControl_run2";
            this.hWindowControl_run2.Size = new System.Drawing.Size(1022, 395);
            this.hWindowControl_run2.TabIndex = 191;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(1029, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 192;
            this.label2.Text = "生产字码";
            // 
            // timer2
            // 
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // textBox_mk_product
            // 
            this.textBox_mk_product.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_mk_product.Location = new System.Drawing.Point(1106, 9);
            this.textBox_mk_product.Name = "textBox_mk_product";
            this.textBox_mk_product.Size = new System.Drawing.Size(227, 26);
            this.textBox_mk_product.TabIndex = 193;
            this.textBox_mk_product.TextChanged += new System.EventHandler(this.textBox_mk_product_TextChanged);
            // 
            // button_set
            // 
            this.button_set.Font = new System.Drawing.Font("宋体", 10F);
            this.button_set.Location = new System.Drawing.Point(1339, 11);
            this.button_set.Name = "button_set";
            this.button_set.Size = new System.Drawing.Size(74, 23);
            this.button_set.TabIndex = 194;
            this.button_set.Text = "设定";
            this.button_set.UseVisualStyleBackColor = true;
            this.button_set.Click += new System.EventHandler(this.button_set_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1, 756);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 32);
            this.button1.TabIndex = 195;
            this.button1.Text = "字码模版";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listView_data
            // 
            this.listView_data.FullRowSelect = true;
            this.listView_data.GridLines = true;
            this.listView_data.HideSelection = false;
            this.listView_data.Location = new System.Drawing.Point(1024, 42);
            this.listView_data.MultiSelect = false;
            this.listView_data.Name = "listView_data";
            this.listView_data.Size = new System.Drawing.Size(398, 427);
            this.listView_data.TabIndex = 19;
            this.listView_data.UseCompatibleStateImageBehavior = false;
            // 
            // checkBox_ingore_alarm
            // 
            this.checkBox_ingore_alarm.AutoSize = true;
            this.checkBox_ingore_alarm.Location = new System.Drawing.Point(946, 770);
            this.checkBox_ingore_alarm.Name = "checkBox_ingore_alarm";
            this.checkBox_ingore_alarm.Size = new System.Drawing.Size(72, 16);
            this.checkBox_ingore_alarm.TabIndex = 196;
            this.checkBox_ingore_alarm.Text = "屏蔽报警";
            this.checkBox_ingore_alarm.UseVisualStyleBackColor = true;
            // 
            // Form_view_two
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1425, 790);
            this.Controls.Add(this.checkBox_ingore_alarm);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_set);
            this.Controls.Add(this.textBox_mk_product);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_ok_yield_cam2);
            this.Controls.Add(this.label_ng_cam2);
            this.Controls.Add(this.label_ok_cam2);
            this.Controls.Add(this.label_total_cam2);
            this.Controls.Add(this.label_ok_yield_cam1);
            this.Controls.Add(this.label_ng_cam1);
            this.Controls.Add(this.label_ok_cam1);
            this.Controls.Add(this.label_total_cam1);
            this.Controls.Add(this.label_state2);
            this.Controls.Add(this.label_state);
            this.Controls.Add(this.comboBox_run_regedit2);
            this.Controls.Add(this.comboBox_img_list_run2);
            this.Controls.Add(this.comboBox_run_regedit1);
            this.Controls.Add(this.comboBox_img_list_run1);
            this.Controls.Add(this.panel_monitor);
            this.Controls.Add(this.listView_data);
            this.Controls.Add(this.hWindowControl_run);
            this.Controls.Add(this.hWindowControl_run2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_view_two";
            this.Text = "Form_view_two";
            this.Load += new System.EventHandler(this.Form_view_two_Load);
            this.contextMenuStrip_view.ResumeLayout(false);
            this.contextMenuStrip_view2.ResumeLayout(false);
            this.panel_monitor.ResumeLayout(false);
            this.panel_monitor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ListViewNF listView_data;
        private System.Windows.Forms.Panel panel_monitor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_run_regedit1;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1;
        private System.Windows.Forms.ComboBox comboBox_run_regedit2;
        private System.Windows.Forms.ComboBox comboBox_img_list_run2;
        private System.Windows.Forms.Label label_state;
        private System.Windows.Forms.Label label_state2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 查看效果ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 载入图片ToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.Label label_ok_yield_cam1;
        private System.Windows.Forms.Label label_ng_cam1;
        private System.Windows.Forms.Label label_ok_cam1;
        private System.Windows.Forms.Label label_total_cam1;
        private System.Windows.Forms.Label label_ok_yield_cam2;
        private System.Windows.Forms.Label label_ng_cam2;
        private System.Windows.Forms.Label label_ok_cam2;
        private System.Windows.Forms.Label label_total_cam2;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.TextBox textBox_mk_product;
        private System.Windows.Forms.Button button_set;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox checkBox_ingore_alarm;
    }
}