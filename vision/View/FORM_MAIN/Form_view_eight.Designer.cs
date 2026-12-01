
namespace vision.View.FORM_MAIN
{
    partial class Form_view_eight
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
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.comboBox_img_list_run1_1 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run1_2 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run1_3 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run1_4 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run2_4 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run2_3 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run2_2 = new System.Windows.Forms.ComboBox();
            this.comboBox_img_list_run2_1 = new System.Windows.Forms.ComboBox();
            this.hWindowControl_run1_1 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run1_2 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run1_3 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run1_4 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run2_1 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run2_2 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run2_3 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWindowControl_run2_4 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_monitor = new System.Windows.Forms.Panel();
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
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // comboBox_img_list_run1_1
            // 
            this.comboBox_img_list_run1_1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1_1.FormattingEnabled = true;
            this.comboBox_img_list_run1_1.Location = new System.Drawing.Point(2, 290);
            this.comboBox_img_list_run1_1.Name = "comboBox_img_list_run1_1";
            this.comboBox_img_list_run1_1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1_1.TabIndex = 216;
            this.comboBox_img_list_run1_1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_1_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run1_2
            // 
            this.comboBox_img_list_run1_2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1_2.FormattingEnabled = true;
            this.comboBox_img_list_run1_2.Location = new System.Drawing.Point(317, 290);
            this.comboBox_img_list_run1_2.Name = "comboBox_img_list_run1_2";
            this.comboBox_img_list_run1_2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1_2.TabIndex = 217;
            this.comboBox_img_list_run1_2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_2_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run1_3
            // 
            this.comboBox_img_list_run1_3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1_3.FormattingEnabled = true;
            this.comboBox_img_list_run1_3.Location = new System.Drawing.Point(633, 290);
            this.comboBox_img_list_run1_3.Name = "comboBox_img_list_run1_3";
            this.comboBox_img_list_run1_3.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1_3.TabIndex = 218;
            this.comboBox_img_list_run1_3.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_3_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run1_4
            // 
            this.comboBox_img_list_run1_4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run1_4.FormattingEnabled = true;
            this.comboBox_img_list_run1_4.Location = new System.Drawing.Point(947, 290);
            this.comboBox_img_list_run1_4.Name = "comboBox_img_list_run1_4";
            this.comboBox_img_list_run1_4.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run1_4.TabIndex = 219;
            this.comboBox_img_list_run1_4.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run1_4_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run2_4
            // 
            this.comboBox_img_list_run2_4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run2_4.FormattingEnabled = true;
            this.comboBox_img_list_run2_4.Location = new System.Drawing.Point(947, 686);
            this.comboBox_img_list_run2_4.Name = "comboBox_img_list_run2_4";
            this.comboBox_img_list_run2_4.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run2_4.TabIndex = 223;
            this.comboBox_img_list_run2_4.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run2_4_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run2_3
            // 
            this.comboBox_img_list_run2_3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run2_3.FormattingEnabled = true;
            this.comboBox_img_list_run2_3.Location = new System.Drawing.Point(633, 686);
            this.comboBox_img_list_run2_3.Name = "comboBox_img_list_run2_3";
            this.comboBox_img_list_run2_3.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run2_3.TabIndex = 222;
            this.comboBox_img_list_run2_3.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run2_3_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run2_2
            // 
            this.comboBox_img_list_run2_2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run2_2.FormattingEnabled = true;
            this.comboBox_img_list_run2_2.Location = new System.Drawing.Point(317, 686);
            this.comboBox_img_list_run2_2.Name = "comboBox_img_list_run2_2";
            this.comboBox_img_list_run2_2.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run2_2.TabIndex = 221;
            this.comboBox_img_list_run2_2.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run2_2_SelectionChangeCommitted);
            // 
            // comboBox_img_list_run2_1
            // 
            this.comboBox_img_list_run2_1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list_run2_1.FormattingEnabled = true;
            this.comboBox_img_list_run2_1.Location = new System.Drawing.Point(2, 686);
            this.comboBox_img_list_run2_1.Name = "comboBox_img_list_run2_1";
            this.comboBox_img_list_run2_1.Size = new System.Drawing.Size(83, 20);
            this.comboBox_img_list_run2_1.TabIndex = 220;
            this.comboBox_img_list_run2_1.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_run2_1_SelectionChangeCommitted);
            // 
            // hWindowControl_run1_1
            // 
            this.hWindowControl_run1_1.b_win_rect = false;
            this.hWindowControl_run1_1.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run1_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run1_1.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run1_1.DrawModel = false;
            this.hWindowControl_run1_1.EditModel = true;
            this.hWindowControl_run1_1.Image = null;
            this.hWindowControl_run1_1.Location = new System.Drawing.Point(0, 0);
            this.hWindowControl_run1_1.Name = "hWindowControl_run1_1";
            this.hWindowControl_run1_1.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run1_1.TabIndex = 232;
            // 
            // hWindowControl_run1_2
            // 
            this.hWindowControl_run1_2.b_win_rect = false;
            this.hWindowControl_run1_2.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run1_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run1_2.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run1_2.DrawModel = false;
            this.hWindowControl_run1_2.EditModel = true;
            this.hWindowControl_run1_2.Image = null;
            this.hWindowControl_run1_2.Location = new System.Drawing.Point(315, 0);
            this.hWindowControl_run1_2.Name = "hWindowControl_run1_2";
            this.hWindowControl_run1_2.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run1_2.TabIndex = 233;
            // 
            // hWindowControl_run1_3
            // 
            this.hWindowControl_run1_3.b_win_rect = false;
            this.hWindowControl_run1_3.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run1_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run1_3.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run1_3.DrawModel = false;
            this.hWindowControl_run1_3.EditModel = true;
            this.hWindowControl_run1_3.Image = null;
            this.hWindowControl_run1_3.Location = new System.Drawing.Point(630, 0);
            this.hWindowControl_run1_3.Name = "hWindowControl_run1_3";
            this.hWindowControl_run1_3.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run1_3.TabIndex = 234;
            // 
            // hWindowControl_run1_4
            // 
            this.hWindowControl_run1_4.b_win_rect = false;
            this.hWindowControl_run1_4.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run1_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run1_4.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run1_4.DrawModel = false;
            this.hWindowControl_run1_4.EditModel = true;
            this.hWindowControl_run1_4.Image = null;
            this.hWindowControl_run1_4.Location = new System.Drawing.Point(945, 0);
            this.hWindowControl_run1_4.Name = "hWindowControl_run1_4";
            this.hWindowControl_run1_4.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run1_4.TabIndex = 235;
            // 
            // hWindowControl_run2_1
            // 
            this.hWindowControl_run2_1.b_win_rect = false;
            this.hWindowControl_run2_1.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run2_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run2_1.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run2_1.DrawModel = false;
            this.hWindowControl_run2_1.EditModel = true;
            this.hWindowControl_run2_1.Image = null;
            this.hWindowControl_run2_1.Location = new System.Drawing.Point(0, 397);
            this.hWindowControl_run2_1.Name = "hWindowControl_run2_1";
            this.hWindowControl_run2_1.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run2_1.TabIndex = 236;
            // 
            // hWindowControl_run2_2
            // 
            this.hWindowControl_run2_2.b_win_rect = false;
            this.hWindowControl_run2_2.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run2_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run2_2.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run2_2.DrawModel = false;
            this.hWindowControl_run2_2.EditModel = true;
            this.hWindowControl_run2_2.Image = null;
            this.hWindowControl_run2_2.Location = new System.Drawing.Point(315, 397);
            this.hWindowControl_run2_2.Name = "hWindowControl_run2_2";
            this.hWindowControl_run2_2.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run2_2.TabIndex = 237;
            // 
            // hWindowControl_run2_3
            // 
            this.hWindowControl_run2_3.b_win_rect = false;
            this.hWindowControl_run2_3.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run2_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run2_3.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run2_3.DrawModel = false;
            this.hWindowControl_run2_3.EditModel = true;
            this.hWindowControl_run2_3.Image = null;
            this.hWindowControl_run2_3.Location = new System.Drawing.Point(630, 397);
            this.hWindowControl_run2_3.Name = "hWindowControl_run2_3";
            this.hWindowControl_run2_3.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run2_3.TabIndex = 238;
            // 
            // hWindowControl_run2_4
            // 
            this.hWindowControl_run2_4.b_win_rect = false;
            this.hWindowControl_run2_4.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_run2_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_run2_4.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_run2_4.DrawModel = false;
            this.hWindowControl_run2_4.EditModel = true;
            this.hWindowControl_run2_4.Image = null;
            this.hWindowControl_run2_4.Location = new System.Drawing.Point(945, 397);
            this.hWindowControl_run2_4.Name = "hWindowControl_run2_4";
            this.hWindowControl_run2_4.Size = new System.Drawing.Size(314, 312);
            this.hWindowControl_run2_4.TabIndex = 239;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Lime;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(4, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "信号监控";
            // 
            // panel_monitor
            // 
            this.panel_monitor.BackColor = System.Drawing.Color.Black;
            this.panel_monitor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_monitor.Controls.Add(this.label1);
            this.panel_monitor.Location = new System.Drawing.Point(1261, 397);
            this.panel_monitor.Name = "panel_monitor";
            this.panel_monitor.Size = new System.Drawing.Size(164, 393);
            this.panel_monitor.TabIndex = 241;
            // 
            // Form_view_eight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1423, 790);
            this.Controls.Add(this.panel_monitor);
            this.Controls.Add(this.comboBox_img_list_run2_4);
            this.Controls.Add(this.comboBox_img_list_run2_3);
            this.Controls.Add(this.comboBox_img_list_run2_2);
            this.Controls.Add(this.comboBox_img_list_run2_1);
            this.Controls.Add(this.comboBox_img_list_run1_4);
            this.Controls.Add(this.comboBox_img_list_run1_3);
            this.Controls.Add(this.comboBox_img_list_run1_2);
            this.Controls.Add(this.comboBox_img_list_run1_1);
            this.Controls.Add(this.hWindowControl_run1_1);
            this.Controls.Add(this.hWindowControl_run1_2);
            this.Controls.Add(this.hWindowControl_run1_3);
            this.Controls.Add(this.hWindowControl_run1_4);
            this.Controls.Add(this.hWindowControl_run2_1);
            this.Controls.Add(this.hWindowControl_run2_2);
            this.Controls.Add(this.hWindowControl_run2_3);
            this.Controls.Add(this.hWindowControl_run2_4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_view_eight";
            this.Text = "Form_view_eight";
            this.Load += new System.EventHandler(this.Form_view_eight_Load);
            this.contextMenuStrip_view.ResumeLayout(false);
            this.panel_monitor.ResumeLayout(false);
            this.panel_monitor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1_1;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1_2;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1_3;
        private System.Windows.Forms.ComboBox comboBox_img_list_run1_4;
        private System.Windows.Forms.ComboBox comboBox_img_list_run2_4;
        private System.Windows.Forms.ComboBox comboBox_img_list_run2_3;
        private System.Windows.Forms.ComboBox comboBox_img_list_run2_2;
        private System.Windows.Forms.ComboBox comboBox_img_list_run2_1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 查看效果ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 载入图片ToolStripMenuItem;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run1_1;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run1_2;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run1_3;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run1_4;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run2_1;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run2_2;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run2_3;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_run2_4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel_monitor;
    }
}