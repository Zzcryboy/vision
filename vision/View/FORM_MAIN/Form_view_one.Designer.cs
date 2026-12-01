
namespace vision.FORM_MAIN
{
    partial class Form_view_one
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
            this.panel_monitor = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox_run_regedit1 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run1 = new System.Windows.Forms.ComboBox();
            this.label_state = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label_ok_yield_cam1 = new System.Windows.Forms.Label();
            this.label_ng_cam1 = new System.Windows.Forms.Label();
            this.label_ok_cam1 = new System.Windows.Forms.Label();
            this.label_total_cam1 = new System.Windows.Forms.Label();
            this.hWindowControl_run = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.listView_data = new vision.ListViewNF();
            this.contextMenuStrip_view.SuspendLayout();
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
            // panel_monitor
            // 
            this.panel_monitor.BackColor = System.Drawing.Color.Black;
            this.panel_monitor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_monitor.Controls.Add(this.label1);
            this.panel_monitor.Location = new System.Drawing.Point(1024, 473);
            this.panel_monitor.Name = "panel_monitor";
            this.panel_monitor.Size = new System.Drawing.Size(398, 317);
            this.panel_monitor.TabIndex = 18;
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
            this.comboBox_run_regedit1.Location = new System.Drawing.Point(2, 748);
            this.comboBox_run_regedit1.Name = "comboBox_run_regedit1";
            this.comboBox_run_regedit1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_run_regedit1.TabIndex = 148;
            this.comboBox_run_regedit1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_run_regedit1_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run1
            // 
            this.comboBox_img_list_run1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1.FormattingEnabled = true;
            this.comboBox_img_list_run1.Location = new System.Drawing.Point(2, 768);
            this.comboBox_img_list_run1.Name = "comboBox_img_list_run1";
            this.comboBox_img_list_run1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1.TabIndex = 147;
            this.comboBox_img_list_run1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_SelectionChangeCommitted);
            // 
            // label_state
            // 
            this.label_state.BackColor = System.Drawing.Color.Black;
            this.label_state.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_state.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label_state.ForeColor = System.Drawing.Color.Red;
            this.label_state.Location = new System.Drawing.Point(889, 3);
            this.label_state.Name = "label_state";
            this.label_state.Size = new System.Drawing.Size(129, 31);
            this.label_state.TabIndex = 149;
            this.label_state.Text = "OK";
            this.label_state.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.label_ok_yield_cam1.Location = new System.Drawing.Point(5, 59);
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
            this.label_ng_cam1.Location = new System.Drawing.Point(5, 41);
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
            this.label_ok_cam1.Location = new System.Drawing.Point(5, 23);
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
            this.label_total_cam1.Location = new System.Drawing.Point(5, 5);
            this.label_total_cam1.Name = "label_total_cam1";
            this.label_total_cam1.Size = new System.Drawing.Size(41, 12);
            this.label_total_cam1.TabIndex = 182;
            this.label_total_cam1.Text = "总数：";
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
            this.hWindowControl_run.Size = new System.Drawing.Size(1022, 790);
            this.hWindowControl_run.TabIndex = 186;
            // 
            // listView_data
            // 
            this.listView_data.FullRowSelect = true;
            this.listView_data.GridLines = true;
            this.listView_data.HideSelection = false;
            this.listView_data.Location = new System.Drawing.Point(1024, 0);
            this.listView_data.MultiSelect = false;
            this.listView_data.Name = "listView_data";
            this.listView_data.Size = new System.Drawing.Size(398, 469);
            this.listView_data.TabIndex = 17;
            this.listView_data.UseCompatibleStateImageBehavior = false;
            // 
            // Form_view_one
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1425, 790);
            this.Controls.Add(this.label_ok_yield_cam1);
            this.Controls.Add(this.label_ng_cam1);
            this.Controls.Add(this.label_ok_cam1);
            this.Controls.Add(this.label_total_cam1);
            this.Controls.Add(this.label_state);
            this.Controls.Add(this.comboBox_run_regedit1);
            this.Controls.Add(this.comboBox_img_list_run1);
            this.Controls.Add(this.panel_monitor);
            this.Controls.Add(this.listView_data);
            this.Controls.Add(this.hWindowControl_run);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_view_one";
            this.Text = "Form_view_one";
            this.Load += new System.EventHandler(this.Form_view_one_Load);
            this.contextMenuStrip_view.ResumeLayout(false);
            this.panel_monitor.ResumeLayout(false);
            this.panel_monitor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ListViewNF listView_data;
        private System.Windows.Forms.Panel panel_monitor;
        private System.Windows.Forms.ComboBox comboBox_run_regedit1;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1;
        private System.Windows.Forms.Label label_state;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 查看效果ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 载入图片ToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label_ok_yield_cam1;
        private System.Windows.Forms.Label label_ng_cam1;
        private System.Windows.Forms.Label label_ok_cam1;
        private System.Windows.Forms.Label label_total_cam1;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run;
    }
}