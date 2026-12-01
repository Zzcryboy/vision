namespace vision.View.FORM_MAIN
{
    partial class Form_view_three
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
            this.panel_monitor = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label_state2 = new System.Windows.Forms.Label();
            this.label_state = new System.Windows.Forms.Label();
            this.comboBox_run_regedit2 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run2 = new System.Windows.Forms.ComboBox();
            this.comboBox_run_regedit1 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run1 = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip_view2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip_view = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.查看效果ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.载入图片ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label_state3 = new System.Windows.Forms.Label();
            this.comboBox_run_regedit3 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run3 = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip_view3 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label_total_cam1 = new System.Windows.Forms.Label();
            this.label_ok_cam1 = new System.Windows.Forms.Label();
            this.label_ng_cam1 = new System.Windows.Forms.Label();
            this.label_ok_yield_cam1 = new System.Windows.Forms.Label();
            this.label_ok_yield_cam2 = new System.Windows.Forms.Label();
            this.label_ng_cam2 = new System.Windows.Forms.Label();
            this.label_ok_cam2 = new System.Windows.Forms.Label();
            this.label_total_cam2 = new System.Windows.Forms.Label();
            this.label_ok_yield_cam3 = new System.Windows.Forms.Label();
            this.label_ng_cam3 = new System.Windows.Forms.Label();
            this.label_ok_cam3 = new System.Windows.Forms.Label();
            this.label_total_cam3 = new System.Windows.Forms.Label();
            this.hWindowControl_run = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run2 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run3 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_work_count = new System.Windows.Forms.TextBox();
            this.button_clear = new System.Windows.Forms.Button();
            this.listView_data = new vision.ListViewNF();
            this.重新加载AI模型ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.重新加载AI模型ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.重新加载AI模型ToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.panel_monitor.SuspendLayout();
            this.contextMenuStrip_view2.SuspendLayout();
            this.contextMenuStrip_view.SuspendLayout();
            this.contextMenuStrip_view3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_monitor
            // 
            this.panel_monitor.BackColor = System.Drawing.Color.Black;
            this.panel_monitor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_monitor.Controls.Add(this.label1);
            this.panel_monitor.Location = new System.Drawing.Point(1024, 471);
            this.panel_monitor.Name = "panel_monitor";
            this.panel_monitor.Size = new System.Drawing.Size(398, 317);
            this.panel_monitor.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(72, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "未选择监控项目!";
            // 
            // label_state2
            // 
            this.label_state2.BackColor = System.Drawing.Color.Black;
            this.label_state2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state2.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state2.ForeColor = System.Drawing.Color.Red;
            this.label_state2.Location = new System.Drawing.Point(969, 4);
            this.label_state2.Name = "label_state2";
            this.label_state2.Size = new System.Drawing.Size(51, 31);
            this.label_state2.TabIndex = 171;
            this.label_state2.Text = "OK";
            this.label_state2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_state
            // 
            this.label_state.BackColor = System.Drawing.Color.Black;
            this.label_state.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state.ForeColor = System.Drawing.Color.Red;
            this.label_state.Location = new System.Drawing.Point(454, 4);
            this.label_state.Name = "label_state";
            this.label_state.Size = new System.Drawing.Size(51, 31);
            this.label_state.TabIndex = 170;
            this.label_state.Text = "OK";
            this.label_state.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBox_run_regedit2
            // 
            this.comboBox_run_regedit2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit2.FormattingEnabled = true;
            this.comboBox_run_regedit2.Location = new System.Drawing.Point(936, 351);
            this.comboBox_run_regedit2.Name = "comboBox_run_regedit2";
            this.comboBox_run_regedit2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit2.TabIndex = 169;
            this.comboBox_run_regedit2.Visible = false;
            this.comboBox_run_regedit2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit2_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run2
            // 
            this.comboBox_img_list_run2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run2.FormattingEnabled = true;
            this.comboBox_img_list_run2.Location = new System.Drawing.Point(936, 373);
            this.comboBox_img_list_run2.Name = "comboBox_img_list_run2";
            this.comboBox_img_list_run2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run2.TabIndex = 168;
            this.comboBox_img_list_run2.Visible = false;
            this.comboBox_img_list_run2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run2_SelectionChangeCommitted);
            // 
            // comboBox_run_regedit1
            // 
            this.comboBox_run_regedit1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit1.FormattingEnabled = true;
            this.comboBox_run_regedit1.Location = new System.Drawing.Point(425, 351);
            this.comboBox_run_regedit1.Name = "comboBox_run_regedit1";
            this.comboBox_run_regedit1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit1.TabIndex = 167;
            this.comboBox_run_regedit1.Visible = false;
            this.comboBox_run_regedit1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit1_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run1
            // 
            this.comboBox_img_list_run1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1.FormattingEnabled = true;
            this.comboBox_img_list_run1.Location = new System.Drawing.Point(425, 373);
            this.comboBox_img_list_run1.Name = "comboBox_img_list_run1";
            this.comboBox_img_list_run1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1.TabIndex = 166;
            this.comboBox_img_list_run1.Visible = false;
            this.comboBox_img_list_run1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_SelectionChangeCommitted);
            // 
            // contextMenuStrip_view2
            // 
            this.contextMenuStrip_view2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.重新加载AI模型ToolStripMenuItem1});
            this.contextMenuStrip_view2.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view2.Size = new System.Drawing.Size(161, 92);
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
            // contextMenuStrip_view
            // 
            this.contextMenuStrip_view.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.查看效果ToolStripMenuItem,
            this.载入图片ToolStripMenuItem,
            this.重新加载AI模型ToolStripMenuItem});
            this.contextMenuStrip_view.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view.Size = new System.Drawing.Size(161, 92);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem1.Text = "原始图像";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // 查看效果ToolStripMenuItem
            // 
            this.查看效果ToolStripMenuItem.Name = "查看效果ToolStripMenuItem";
            this.查看效果ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.查看效果ToolStripMenuItem.Text = "查看效果";
            this.查看效果ToolStripMenuItem.Click += new System.EventHandler(this.查看效果ToolStripMenuItem_Click);
            // 
            // 载入图片ToolStripMenuItem
            // 
            this.载入图片ToolStripMenuItem.Name = "载入图片ToolStripMenuItem";
            this.载入图片ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.载入图片ToolStripMenuItem.Text = "载入图片";
            this.载入图片ToolStripMenuItem.Click += new System.EventHandler(this.载入图片ToolStripMenuItem_Click);
            // 
            // label_state3
            // 
            this.label_state3.BackColor = System.Drawing.Color.Black;
            this.label_state3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state3.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state3.ForeColor = System.Drawing.Color.Red;
            this.label_state3.Location = new System.Drawing.Point(687, 398);
            this.label_state3.Name = "label_state3";
            this.label_state3.Size = new System.Drawing.Size(51, 31);
            this.label_state3.TabIndex = 175;
            this.label_state3.Text = "OK";
            this.label_state3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBox_run_regedit3
            // 
            this.comboBox_run_regedit3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit3.FormattingEnabled = true;
            this.comboBox_run_regedit3.Location = new System.Drawing.Point(655, 745);
            this.comboBox_run_regedit3.Name = "comboBox_run_regedit3";
            this.comboBox_run_regedit3.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit3.TabIndex = 174;
            this.comboBox_run_regedit3.Visible = false;
            this.comboBox_run_regedit3.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit3_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run3
            // 
            this.comboBox_img_list_run3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run3.FormattingEnabled = true;
            this.comboBox_img_list_run3.Location = new System.Drawing.Point(655, 767);
            this.comboBox_img_list_run3.Name = "comboBox_img_list_run3";
            this.comboBox_img_list_run3.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run3.TabIndex = 173;
            this.comboBox_img_list_run3.Visible = false;
            this.comboBox_img_list_run3.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run3_SelectionChangeCommitted);
            // 
            // contextMenuStrip_view3
            // 
            this.contextMenuStrip_view3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem5,
            this.toolStripMenuItem6,
            this.toolStripMenuItem7,
            this.重新加载AI模型ToolStripMenuItem2});
            this.contextMenuStrip_view3.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view3.Size = new System.Drawing.Size(181, 114);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem5.Text = "原始图像";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem6.Text = "查看效果";
            this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem7.Text = "载入图片";
            this.toolStripMenuItem7.Click += new System.EventHandler(this.toolStripMenuItem7_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label_total_cam1
            // 
            this.label_total_cam1.AutoSize = true;
            this.label_total_cam1.BackColor = System.Drawing.Color.Black;
            this.label_total_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_total_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_total_cam1.Location = new System.Drawing.Point(5, 323);
            this.label_total_cam1.Name = "label_total_cam1";
            this.label_total_cam1.Size = new System.Drawing.Size(35, 12);
            this.label_total_cam1.TabIndex = 178;
            this.label_total_cam1.Text = "total";
            // 
            // label_ok_cam1
            // 
            this.label_ok_cam1.AutoSize = true;
            this.label_ok_cam1.BackColor = System.Drawing.Color.Black;
            this.label_ok_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_cam1.Location = new System.Drawing.Point(5, 341);
            this.label_ok_cam1.Name = "label_ok_cam1";
            this.label_ok_cam1.Size = new System.Drawing.Size(17, 12);
            this.label_ok_cam1.TabIndex = 179;
            this.label_ok_cam1.Text = "ok";
            // 
            // label_ng_cam1
            // 
            this.label_ng_cam1.AutoSize = true;
            this.label_ng_cam1.BackColor = System.Drawing.Color.Black;
            this.label_ng_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ng_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_ng_cam1.Location = new System.Drawing.Point(5, 359);
            this.label_ng_cam1.Name = "label_ng_cam1";
            this.label_ng_cam1.Size = new System.Drawing.Size(17, 12);
            this.label_ng_cam1.TabIndex = 180;
            this.label_ng_cam1.Text = "ng";
            // 
            // label_ok_yield_cam1
            // 
            this.label_ok_yield_cam1.AutoSize = true;
            this.label_ok_yield_cam1.BackColor = System.Drawing.Color.Black;
            this.label_ok_yield_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_yield_cam1.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_yield_cam1.Location = new System.Drawing.Point(5, 377);
            this.label_ok_yield_cam1.Name = "label_ok_yield_cam1";
            this.label_ok_yield_cam1.Size = new System.Drawing.Size(35, 12);
            this.label_ok_yield_cam1.TabIndex = 181;
            this.label_ok_yield_cam1.Text = "yield";
            // 
            // label_ok_yield_cam2
            // 
            this.label_ok_yield_cam2.AutoSize = true;
            this.label_ok_yield_cam2.BackColor = System.Drawing.Color.Black;
            this.label_ok_yield_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_yield_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_yield_cam2.Location = new System.Drawing.Point(518, 377);
            this.label_ok_yield_cam2.Name = "label_ok_yield_cam2";
            this.label_ok_yield_cam2.Size = new System.Drawing.Size(35, 12);
            this.label_ok_yield_cam2.TabIndex = 185;
            this.label_ok_yield_cam2.Text = "yield";
            // 
            // label_ng_cam2
            // 
            this.label_ng_cam2.AutoSize = true;
            this.label_ng_cam2.BackColor = System.Drawing.Color.Black;
            this.label_ng_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ng_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_ng_cam2.Location = new System.Drawing.Point(518, 359);
            this.label_ng_cam2.Name = "label_ng_cam2";
            this.label_ng_cam2.Size = new System.Drawing.Size(17, 12);
            this.label_ng_cam2.TabIndex = 184;
            this.label_ng_cam2.Text = "ng";
            // 
            // label_ok_cam2
            // 
            this.label_ok_cam2.AutoSize = true;
            this.label_ok_cam2.BackColor = System.Drawing.Color.Black;
            this.label_ok_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_cam2.Location = new System.Drawing.Point(518, 341);
            this.label_ok_cam2.Name = "label_ok_cam2";
            this.label_ok_cam2.Size = new System.Drawing.Size(17, 12);
            this.label_ok_cam2.TabIndex = 183;
            this.label_ok_cam2.Text = "ok";
            // 
            // label_total_cam2
            // 
            this.label_total_cam2.AutoSize = true;
            this.label_total_cam2.BackColor = System.Drawing.Color.Black;
            this.label_total_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_total_cam2.ForeColor = System.Drawing.Color.Yellow;
            this.label_total_cam2.Location = new System.Drawing.Point(518, 323);
            this.label_total_cam2.Name = "label_total_cam2";
            this.label_total_cam2.Size = new System.Drawing.Size(35, 12);
            this.label_total_cam2.TabIndex = 182;
            this.label_total_cam2.Text = "total";
            // 
            // label_ok_yield_cam3
            // 
            this.label_ok_yield_cam3.AutoSize = true;
            this.label_ok_yield_cam3.BackColor = System.Drawing.Color.Black;
            this.label_ok_yield_cam3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_yield_cam3.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_yield_cam3.Location = new System.Drawing.Point(236, 774);
            this.label_ok_yield_cam3.Name = "label_ok_yield_cam3";
            this.label_ok_yield_cam3.Size = new System.Drawing.Size(35, 12);
            this.label_ok_yield_cam3.TabIndex = 189;
            this.label_ok_yield_cam3.Text = "yield";
            // 
            // label_ng_cam3
            // 
            this.label_ng_cam3.AutoSize = true;
            this.label_ng_cam3.BackColor = System.Drawing.Color.Black;
            this.label_ng_cam3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ng_cam3.ForeColor = System.Drawing.Color.Yellow;
            this.label_ng_cam3.Location = new System.Drawing.Point(236, 756);
            this.label_ng_cam3.Name = "label_ng_cam3";
            this.label_ng_cam3.Size = new System.Drawing.Size(17, 12);
            this.label_ng_cam3.TabIndex = 188;
            this.label_ng_cam3.Text = "ng";
            // 
            // label_ok_cam3
            // 
            this.label_ok_cam3.AutoSize = true;
            this.label_ok_cam3.BackColor = System.Drawing.Color.Black;
            this.label_ok_cam3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_ok_cam3.ForeColor = System.Drawing.Color.Yellow;
            this.label_ok_cam3.Location = new System.Drawing.Point(236, 738);
            this.label_ok_cam3.Name = "label_ok_cam3";
            this.label_ok_cam3.Size = new System.Drawing.Size(17, 12);
            this.label_ok_cam3.TabIndex = 187;
            this.label_ok_cam3.Text = "ok";
            // 
            // label_total_cam3
            // 
            this.label_total_cam3.AutoSize = true;
            this.label_total_cam3.BackColor = System.Drawing.Color.Black;
            this.label_total_cam3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_total_cam3.ForeColor = System.Drawing.Color.Yellow;
            this.label_total_cam3.Location = new System.Drawing.Point(236, 720);
            this.label_total_cam3.Name = "label_total_cam3";
            this.label_total_cam3.Size = new System.Drawing.Size(35, 12);
            this.label_total_cam3.TabIndex = 186;
            this.label_total_cam3.Text = "total";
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
            this.hWindowControl_run.Size = new System.Drawing.Size(510, 395);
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
            this.hWindowControl_run2.Location = new System.Drawing.Point(511, 0);
            this.hWindowControl_run2.Name = "hWindowControl_run2";
            this.hWindowControl_run2.Size = new System.Drawing.Size(510, 395);
            this.hWindowControl_run2.TabIndex = 191;
            // 
            // hWindowControl_run3
            // 
            this.hWindowControl_run3.b_win_rect = false;
            this.hWindowControl_run3.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run3.ContextMenuStrip = this.contextMenuStrip_view3;
            this.hWindowControl_run3.DrawModel = false;
            this.hWindowControl_run3.EditModel = true;
            this.hWindowControl_run3.Image = null;
            this.hWindowControl_run3.Location = new System.Drawing.Point(231, 395);
            this.hWindowControl_run3.Name = "hWindowControl_run3";
            this.hWindowControl_run3.Size = new System.Drawing.Size(510, 395);
            this.hWindowControl_run3.TabIndex = 192;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Lime;
            this.label2.Font = new System.Drawing.Font("宋体", 15F);
            this.label2.Location = new System.Drawing.Point(1025, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 20);
            this.label2.TabIndex = 193;
            this.label2.Text = "检测数量";
            // 
            // textBox_work_count
            // 
            this.textBox_work_count.BackColor = System.Drawing.Color.Black;
            this.textBox_work_count.Font = new System.Drawing.Font("宋体", 15F);
            this.textBox_work_count.ForeColor = System.Drawing.Color.Lime;
            this.textBox_work_count.Location = new System.Drawing.Point(1120, 6);
            this.textBox_work_count.Name = "textBox_work_count";
            this.textBox_work_count.Size = new System.Drawing.Size(243, 30);
            this.textBox_work_count.TabIndex = 194;
            this.textBox_work_count.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button_clear
            // 
            this.button_clear.Location = new System.Drawing.Point(1368, 7);
            this.button_clear.Name = "button_clear";
            this.button_clear.Size = new System.Drawing.Size(55, 30);
            this.button_clear.TabIndex = 195;
            this.button_clear.Text = "清零";
            this.button_clear.UseVisualStyleBackColor = true;
            this.button_clear.Click += new System.EventHandler(this.button_clear_Click);
            // 
            // listView_data
            // 
            this.listView_data.BackColor = System.Drawing.Color.White;
            this.listView_data.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listView_data.ForeColor = System.Drawing.Color.Black;
            this.listView_data.FullRowSelect = true;
            this.listView_data.GridLines = true;
            this.listView_data.HideSelection = false;
            this.listView_data.Location = new System.Drawing.Point(1024, 42);
            this.listView_data.MultiSelect = false;
            this.listView_data.Name = "listView_data";
            this.listView_data.Size = new System.Drawing.Size(398, 427);
            this.listView_data.TabIndex = 21;
            this.listView_data.UseCompatibleStateImageBehavior = false;
            // 
            // 重新加载AI模型ToolStripMenuItem
            // 
            this.重新加载AI模型ToolStripMenuItem.Name = "重新加载AI模型ToolStripMenuItem";
            this.重新加载AI模型ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.重新加载AI模型ToolStripMenuItem.Text = "重新加载AI模型";
            this.重新加载AI模型ToolStripMenuItem.Click += new System.EventHandler(this.重新加载AI模型ToolStripMenuItem_Click);
            // 
            // 重新加载AI模型ToolStripMenuItem1
            // 
            this.重新加载AI模型ToolStripMenuItem1.Name = "重新加载AI模型ToolStripMenuItem1";
            this.重新加载AI模型ToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.重新加载AI模型ToolStripMenuItem1.Text = "重新加载AI模型";
            this.重新加载AI模型ToolStripMenuItem1.Click += new System.EventHandler(this.重新加载AI模型ToolStripMenuItem1_Click);
            // 
            // 重新加载AI模型ToolStripMenuItem2
            // 
            this.重新加载AI模型ToolStripMenuItem2.Name = "重新加载AI模型ToolStripMenuItem2";
            this.重新加载AI模型ToolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.重新加载AI模型ToolStripMenuItem2.Text = "重新加载AI模型";
            this.重新加载AI模型ToolStripMenuItem2.Click += new System.EventHandler(this.重新加载AI模型ToolStripMenuItem2_Click);
            // 
            // Form_view_three
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1425, 790);
            this.Controls.Add(this.button_clear);
            this.Controls.Add(this.textBox_work_count);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_ok_yield_cam3);
            this.Controls.Add(this.label_ng_cam3);
            this.Controls.Add(this.label_ok_cam3);
            this.Controls.Add(this.label_total_cam3);
            this.Controls.Add(this.label_ok_yield_cam2);
            this.Controls.Add(this.label_ng_cam2);
            this.Controls.Add(this.label_ok_cam2);
            this.Controls.Add(this.label_total_cam2);
            this.Controls.Add(this.label_ok_yield_cam1);
            this.Controls.Add(this.label_ng_cam1);
            this.Controls.Add(this.label_ok_cam1);
            this.Controls.Add(this.label_total_cam1);
            this.Controls.Add(this.label_state3);
            this.Controls.Add(this.comboBox_run_regedit3);
            this.Controls.Add(this.comboBox_img_list_run3);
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
            this.Controls.Add(this.hWindowControl_run3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_view_three";
            this.Text = "Form_view_three";
            this.Load += new System.EventHandler(this.Form_view_three_Load);
            this.panel_monitor.ResumeLayout(false);
            this.panel_monitor.PerformLayout();
            this.contextMenuStrip_view2.ResumeLayout(false);
            this.contextMenuStrip_view.ResumeLayout(false);
            this.contextMenuStrip_view3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_monitor;
        private System.Windows.Forms.Label label1;
        private ListViewNF listView_data;
        private System.Windows.Forms.Label label_state2;
        private System.Windows.Forms.Label label_state;
        private System.Windows.Forms.ComboBox comboBox_run_regedit2;
        private System.Windows.Forms.ComboBox comboBox_img_list_run2;
        private System.Windows.Forms.ComboBox comboBox_run_regedit1;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1;
        private System.Windows.Forms.Label label_state3;
        private System.Windows.Forms.ComboBox comboBox_run_regedit3;
        private System.Windows.Forms.ComboBox comboBox_img_list_run3;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 查看效果ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 载入图片ToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label_total_cam1;
        private System.Windows.Forms.Label label_ok_cam1;
        private System.Windows.Forms.Label label_ng_cam1;
        private System.Windows.Forms.Label label_ok_yield_cam1;
        private System.Windows.Forms.Label label_ok_yield_cam2;
        private System.Windows.Forms.Label label_ng_cam2;
        private System.Windows.Forms.Label label_ok_cam2;
        private System.Windows.Forms.Label label_total_cam2;
        private System.Windows.Forms.Label label_ok_yield_cam3;
        private System.Windows.Forms.Label label_ng_cam3;
        private System.Windows.Forms.Label label_ok_cam3;
        private System.Windows.Forms.Label label_total_cam3;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run2;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_work_count;
        private System.Windows.Forms.Button button_clear;
        private System.Windows.Forms.ToolStripMenuItem 重新加载AI模型ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 重新加载AI模型ToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 重新加载AI模型ToolStripMenuItem2;
    }
}