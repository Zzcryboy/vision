namespace vision.View.FORM_MAIN
{
    partial class Form_view_four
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
            this.contextMenuStrip_view3 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip_view = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.查看效果ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.载入图片ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip_view4 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip_view2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.comboBox_run_regedit3 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run3 = new System.Windows.Forms.ComboBox();
            this.comboBox_run_regedit1 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run1 = new System.Windows.Forms.ComboBox();
            this.comboBox_run_regedit4 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run4 = new System.Windows.Forms.ComboBox();
            this.comboBox_run_regedit2 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run2 = new System.Windows.Forms.ComboBox();
            this.label_state3 = new System.Windows.Forms.Label();
            this.label_state = new System.Windows.Forms.Label();
            this.label_state4 = new System.Windows.Forms.Label();
            this.label_state2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.hWindowControl_run = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run3 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run2 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run4 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.listView_data = new vision.ListViewNF();
            this.panel_monitor.SuspendLayout();
            this.contextMenuStrip_view3.SuspendLayout();
            this.contextMenuStrip_view.SuspendLayout();
            this.contextMenuStrip_view4.SuspendLayout();
            this.contextMenuStrip_view2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_monitor
            // 
            this.panel_monitor.BackColor = System.Drawing.Color.Black;
            this.panel_monitor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_monitor.Controls.Add(this.label1);
            this.panel_monitor.Location = new System.Drawing.Point(1024, 397);
            this.panel_monitor.Name = "panel_monitor";
            this.panel_monitor.Size = new System.Drawing.Size(398, 392);
            this.panel_monitor.TabIndex = 22;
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
            // contextMenuStrip_view3
            // 
            this.contextMenuStrip_view3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem5,
            this.toolStripMenuItem6,
            this.toolStripMenuItem7});
            this.contextMenuStrip_view3.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view3.Size = new System.Drawing.Size(125, 70);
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
            // contextMenuStrip_view4
            // 
            this.contextMenuStrip_view4.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem8,
            this.toolStripMenuItem9,
            this.toolStripMenuItem10});
            this.contextMenuStrip_view4.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view4.Size = new System.Drawing.Size(125, 70);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem8.Text = "原始图像";
            this.toolStripMenuItem8.Click += new System.EventHandler(this.toolStripMenuItem8_Click);
            // 
            // toolStripMenuItem9
            // 
            this.toolStripMenuItem9.Name = "toolStripMenuItem9";
            this.toolStripMenuItem9.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem9.Text = "查看效果";
            this.toolStripMenuItem9.Click += new System.EventHandler(this.toolStripMenuItem9_Click_1);
            // 
            // toolStripMenuItem10
            // 
            this.toolStripMenuItem10.Name = "toolStripMenuItem10";
            this.toolStripMenuItem10.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem10.Text = "载入图片";
            this.toolStripMenuItem10.Click += new System.EventHandler(this.toolStripMenuItem10_Click);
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
            // comboBox_run_regedit3
            // 
            this.comboBox_run_regedit3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit3.FormattingEnabled = true;
            this.comboBox_run_regedit3.Location = new System.Drawing.Point(2, 747);
            this.comboBox_run_regedit3.Name = "comboBox_run_regedit3";
            this.comboBox_run_regedit3.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit3.TabIndex = 156;
            this.comboBox_run_regedit3.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit3_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run3
            // 
            this.comboBox_img_list_run3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run3.FormattingEnabled = true;
            this.comboBox_img_list_run3.Location = new System.Drawing.Point(2, 768);
            this.comboBox_img_list_run3.Name = "comboBox_img_list_run3";
            this.comboBox_img_list_run3.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run3.TabIndex = 155;
            this.comboBox_img_list_run3.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run3_SelectionChangeCommitted);
            // 
            // comboBox_run_regedit1
            // 
            this.comboBox_run_regedit1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit1.FormattingEnabled = true;
            this.comboBox_run_regedit1.Location = new System.Drawing.Point(2, 349);
            this.comboBox_run_regedit1.Name = "comboBox_run_regedit1";
            this.comboBox_run_regedit1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit1.TabIndex = 154;
            this.comboBox_run_regedit1.Visible = false;
            this.comboBox_run_regedit1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit1_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run1
            // 
            this.comboBox_img_list_run1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1.FormattingEnabled = true;
            this.comboBox_img_list_run1.Location = new System.Drawing.Point(2, 370);
            this.comboBox_img_list_run1.Name = "comboBox_img_list_run1";
            this.comboBox_img_list_run1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1.TabIndex = 153;
            this.comboBox_img_list_run1.Visible = false;
            this.comboBox_img_list_run1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_SelectionChangeCommitted);
            // 
            // comboBox_run_regedit4
            // 
            this.comboBox_run_regedit4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit4.FormattingEnabled = true;
            this.comboBox_run_regedit4.Location = new System.Drawing.Point(515, 747);
            this.comboBox_run_regedit4.Name = "comboBox_run_regedit4";
            this.comboBox_run_regedit4.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit4.TabIndex = 160;
            this.comboBox_run_regedit4.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit4_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run4
            // 
            this.comboBox_img_list_run4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run4.FormattingEnabled = true;
            this.comboBox_img_list_run4.Location = new System.Drawing.Point(515, 768);
            this.comboBox_img_list_run4.Name = "comboBox_img_list_run4";
            this.comboBox_img_list_run4.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run4.TabIndex = 159;
            this.comboBox_img_list_run4.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run4_SelectionChangeCommitted);
            // 
            // comboBox_run_regedit2
            // 
            this.comboBox_run_regedit2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_run_regedit2.FormattingEnabled = true;
            this.comboBox_run_regedit2.Location = new System.Drawing.Point(516, 349);
            this.comboBox_run_regedit2.Name = "comboBox_run_regedit2";
            this.comboBox_run_regedit2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit2.TabIndex = 158;
            this.comboBox_run_regedit2.Visible = false;
            this.comboBox_run_regedit2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit2_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run2
            // 
            this.comboBox_img_list_run2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run2.FormattingEnabled = true;
            this.comboBox_img_list_run2.Location = new System.Drawing.Point(516, 370);
            this.comboBox_img_list_run2.Name = "comboBox_img_list_run2";
            this.comboBox_img_list_run2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run2.TabIndex = 157;
            this.comboBox_img_list_run2.Visible = false;
            this.comboBox_img_list_run2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run2_SelectionChangeCommitted);
            // 
            // label_state3
            // 
            this.label_state3.BackColor = System.Drawing.Color.Black;
            this.label_state3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state3.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state3.ForeColor = System.Drawing.Color.Red;
            this.label_state3.Location = new System.Drawing.Point(454, 402);
            this.label_state3.Name = "label_state3";
            this.label_state3.Size = new System.Drawing.Size(51, 31);
            this.label_state3.TabIndex = 162;
            this.label_state3.Text = "OK";
            this.label_state3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_state
            // 
            this.label_state.BackColor = System.Drawing.Color.Black;
            this.label_state.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state.ForeColor = System.Drawing.Color.Red;
            this.label_state.Location = new System.Drawing.Point(455, 4);
            this.label_state.Name = "label_state";
            this.label_state.Size = new System.Drawing.Size(51, 31);
            this.label_state.TabIndex = 161;
            this.label_state.Text = "OK";
            this.label_state.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_state4
            // 
            this.label_state4.BackColor = System.Drawing.Color.Black;
            this.label_state4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state4.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state4.ForeColor = System.Drawing.Color.Red;
            this.label_state4.Location = new System.Drawing.Point(967, 399);
            this.label_state4.Name = "label_state4";
            this.label_state4.Size = new System.Drawing.Size(51, 31);
            this.label_state4.TabIndex = 164;
            this.label_state4.Text = "OK";
            this.label_state4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_state2
            // 
            this.label_state2.BackColor = System.Drawing.Color.Black;
            this.label_state2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state2.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state2.ForeColor = System.Drawing.Color.Red;
            this.label_state2.Location = new System.Drawing.Point(967, 5);
            this.label_state2.Name = "label_state2";
            this.label_state2.Size = new System.Drawing.Size(51, 31);
            this.label_state2.TabIndex = 163;
            this.label_state2.Text = "OK";
            this.label_state2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Lime;
            this.label2.Location = new System.Drawing.Point(471, 379);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 165;
            this.label2.Text = "相机1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Lime;
            this.label3.Location = new System.Drawing.Point(469, 773);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 166;
            this.label3.Text = "相机3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Lime;
            this.label4.Location = new System.Drawing.Point(983, 774);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 168;
            this.label4.Text = "相机4";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Lime;
            this.label5.Location = new System.Drawing.Point(980, 378);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 12);
            this.label5.TabIndex = 167;
            this.label5.Text = "相机2";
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
            this.hWindowControl_run.Location = new System.Drawing.Point(-2, 0);
            this.hWindowControl_run.Name = "hWindowControl_run";
            this.hWindowControl_run.Size = new System.Drawing.Size(510, 395);
            this.hWindowControl_run.TabIndex = 198;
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
            this.hWindowControl_run3.Location = new System.Drawing.Point(0, 396);
            this.hWindowControl_run3.Name = "hWindowControl_run3";
            this.hWindowControl_run3.Size = new System.Drawing.Size(509, 395);
            this.hWindowControl_run3.TabIndex = 199;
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
            this.hWindowControl_run2.Location = new System.Drawing.Point(512, 1);
            this.hWindowControl_run2.Name = "hWindowControl_run2";
            this.hWindowControl_run2.Size = new System.Drawing.Size(510, 395);
            this.hWindowControl_run2.TabIndex = 200;
            // 
            // hWindowControl_run4
            // 
            this.hWindowControl_run4.b_win_rect = false;
            this.hWindowControl_run4.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run4.ContextMenuStrip = this.contextMenuStrip_view4;
            this.hWindowControl_run4.DrawModel = false;
            this.hWindowControl_run4.EditModel = true;
            this.hWindowControl_run4.Image = null;
            this.hWindowControl_run4.Location = new System.Drawing.Point(512, 395);
            this.hWindowControl_run4.Name = "hWindowControl_run4";
            this.hWindowControl_run4.Size = new System.Drawing.Size(510, 395);
            this.hWindowControl_run4.TabIndex = 201;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.ForeColor = System.Drawing.Color.Yellow;
            this.label6.Location = new System.Drawing.Point(5, 403);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 12);
            this.label6.TabIndex = 202;
            this.label6.Text = "工位1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.ForeColor = System.Drawing.Color.Yellow;
            this.label7.Location = new System.Drawing.Point(518, 403);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 12);
            this.label7.TabIndex = 203;
            this.label7.Text = "工位2";
            // 
            // listView_data
            // 
            this.listView_data.FullRowSelect = true;
            this.listView_data.GridLines = true;
            this.listView_data.HideSelection = false;
            this.listView_data.Location = new System.Drawing.Point(1024, 0);
            this.listView_data.MultiSelect = false;
            this.listView_data.Name = "listView_data";
            this.listView_data.Size = new System.Drawing.Size(398, 391);
            this.listView_data.TabIndex = 21;
            this.listView_data.UseCompatibleStateImageBehavior = false;
            // 
            // Form_view_four
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1425, 790);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_state4);
            this.Controls.Add(this.label_state2);
            this.Controls.Add(this.label_state3);
            this.Controls.Add(this.label_state);
            this.Controls.Add(this.comboBox_run_regedit4);
            this.Controls.Add(this.comboBox_img_list_run4);
            this.Controls.Add(this.comboBox_run_regedit2);
            this.Controls.Add(this.comboBox_img_list_run2);
            this.Controls.Add(this.comboBox_run_regedit3);
            this.Controls.Add(this.comboBox_img_list_run3);
            this.Controls.Add(this.comboBox_run_regedit1);
            this.Controls.Add(this.comboBox_img_list_run1);
            this.Controls.Add(this.panel_monitor);
            this.Controls.Add(this.listView_data);
            this.Controls.Add(this.hWindowControl_run);
            this.Controls.Add(this.hWindowControl_run3);
            this.Controls.Add(this.hWindowControl_run2);
            this.Controls.Add(this.hWindowControl_run4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_view_four";
            this.Text = "Form_view_four";
            this.Load += new System.EventHandler(this.Form_view_four_Load);
            this.panel_monitor.ResumeLayout(false);
            this.panel_monitor.PerformLayout();
            this.contextMenuStrip_view3.ResumeLayout(false);
            this.contextMenuStrip_view.ResumeLayout(false);
            this.contextMenuStrip_view4.ResumeLayout(false);
            this.contextMenuStrip_view2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_monitor;
        private System.Windows.Forms.Label label1;
        private ListViewNF listView_data;
        private System.Windows.Forms.ComboBox comboBox_run_regedit3;
        private System.Windows.Forms.ComboBox comboBox_img_list_run3;
        private System.Windows.Forms.ComboBox comboBox_run_regedit1;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1;
        private System.Windows.Forms.ComboBox comboBox_run_regedit4;
        private System.Windows.Forms.ComboBox comboBox_img_list_run4;
        private System.Windows.Forms.ComboBox comboBox_run_regedit2;
        private System.Windows.Forms.ComboBox comboBox_img_list_run2;
        private System.Windows.Forms.Label label_state3;
        private System.Windows.Forms.Label label_state;
        private System.Windows.Forms.Label label_state4;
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
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run3;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run2;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}