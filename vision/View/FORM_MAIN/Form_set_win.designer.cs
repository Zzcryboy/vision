
namespace vision
{
    partial class Form_set_win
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
            this.hWindowControl_set = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.contextMenuStrip_view = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.载入图片ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.另存为ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panel_load = new System.Windows.Forms.Panel();
            this.button_load = new System.Windows.Forms.Button();
            this.button_previous = new System.Windows.Forms.Button();
            this.button_next = new System.Windows.Forms.Button();
            this.label114 = new System.Windows.Forms.Label();
            this.comboBox_img_list = new System.Windows.Forms.ComboBox();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.contextMenuStrip_view.SuspendLayout();
            this.panel_load.SuspendLayout();
            this.SuspendLayout();
            // 
            // hWindowControl_set
            // 
            this.hWindowControl_set.b_win_rect = false;
            this.hWindowControl_set.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_set.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_set.ContextMenuStrip = this.contextMenuStrip_view;
            this.hWindowControl_set.DrawModel = false;
            this.hWindowControl_set.EditModel = true;
            this.hWindowControl_set.Image = null;
            this.hWindowControl_set.Location = new System.Drawing.Point(0, 29);
            this.hWindowControl_set.Name = "hWindowControl_set";
            this.hWindowControl_set.Size = new System.Drawing.Size(895, 732);
            this.hWindowControl_set.TabIndex = 0;
            // 
            // contextMenuStrip_view
            // 
            this.contextMenuStrip_view.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.载入图片ToolStripMenuItem,
            this.另存为ToolStripMenuItem});
            this.contextMenuStrip_view.Name = "contextMenuStrip_set";
            this.contextMenuStrip_view.Size = new System.Drawing.Size(137, 48);
            // 
            // 载入图片ToolStripMenuItem
            // 
            this.载入图片ToolStripMenuItem.Name = "载入图片ToolStripMenuItem";
            this.载入图片ToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
            this.载入图片ToolStripMenuItem.Text = "载入图片";
            this.载入图片ToolStripMenuItem.Click += new System.EventHandler(this.载入图片ToolStripMenuItem_Click);
            // 
            // 另存为ToolStripMenuItem
            // 
            this.另存为ToolStripMenuItem.Name = "另存为ToolStripMenuItem";
            this.另存为ToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
            this.另存为ToolStripMenuItem.Text = "图片另存为";
            this.另存为ToolStripMenuItem.Click += new System.EventHandler(this.另存为ToolStripMenuItem_Click);
            // 
            // panel_load
            // 
            this.panel_load.BackColor = System.Drawing.Color.DimGray;
            this.panel_load.Controls.Add(this.button_load);
            this.panel_load.Controls.Add(this.button_previous);
            this.panel_load.Controls.Add(this.button_next);
            this.panel_load.Controls.Add(this.label114);
            this.panel_load.Controls.Add(this.comboBox_img_list);
            this.panel_load.Location = new System.Drawing.Point(0, 0);
            this.panel_load.Name = "panel_load";
            this.panel_load.Size = new System.Drawing.Size(895, 28);
            this.panel_load.TabIndex = 73;
            // 
            // button_load
            // 
            this.button_load.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_load.Location = new System.Drawing.Point(40, 2);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(45, 25);
            this.button_load.TabIndex = 75;
            this.button_load.Text = "加载";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // button_previous
            // 
            this.button_previous.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_previous.Location = new System.Drawing.Point(85, 2);
            this.button_previous.Name = "button_previous";
            this.button_previous.Size = new System.Drawing.Size(45, 25);
            this.button_previous.TabIndex = 74;
            this.button_previous.Text = "上一张";
            this.button_previous.UseVisualStyleBackColor = true;
            this.button_previous.Click += new System.EventHandler(this.button_previous_Click);
            // 
            // button_next
            // 
            this.button_next.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button_next.Location = new System.Drawing.Point(130, 2);
            this.button_next.Name = "button_next";
            this.button_next.Size = new System.Drawing.Size(45, 25);
            this.button_next.TabIndex = 73;
            this.button_next.Text = "下一张";
            this.button_next.UseVisualStyleBackColor = true;
            this.button_next.Click += new System.EventHandler(this.button_next_Click);
            // 
            // label114
            // 
            this.label114.AutoSize = true;
            this.label114.Font = new System.Drawing.Font("宋体", 9F);
            this.label114.ForeColor = System.Drawing.Color.Lime;
            this.label114.Location = new System.Drawing.Point(6, 8);
            this.label114.Name = "label114";
            this.label114.Size = new System.Drawing.Size(29, 12);
            this.label114.TabIndex = 61;
            this.label114.Text = "加载";
            // 
            // comboBox_img_list
            // 
            this.comboBox_img_list.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_img_list.Font = new System.Drawing.Font("宋体", 9F);
            this.comboBox_img_list.FormattingEnabled = true;
            this.comboBox_img_list.Location = new System.Drawing.Point(175, 4);
            this.comboBox_img_list.Name = "comboBox_img_list";
            this.comboBox_img_list.Size = new System.Drawing.Size(717, 20);
            this.comboBox_img_list.TabIndex = 63;
            this.comboBox_img_list.SelectionChangeCommitted += new System.EventHandler(this.comboBox_img_list_SelectionChangeCommitted);
            // 
            // Form_set_win
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(895, 760);
            this.Controls.Add(this.panel_load);
            this.Controls.Add(this.hWindowControl_set);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_set_win";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Form_set_win";
            this.contextMenuStrip_view.ResumeLayout(false);
            this.panel_load.ResumeLayout(false);
            this.panel_load.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_set;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_view;
        private System.Windows.Forms.ToolStripMenuItem 载入图片ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 另存为ToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Panel panel_load;
        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.Button button_previous;
        private System.Windows.Forms.Button button_next;
        private System.Windows.Forms.Label label114;
        private System.Windows.Forms.ComboBox comboBox_img_list;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
    }
}