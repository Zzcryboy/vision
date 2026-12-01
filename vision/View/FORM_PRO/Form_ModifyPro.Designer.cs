namespace vision
{
    partial class Form_ModifyPro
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
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_new_programnote = new System.Windows.Forms.TextBox();
            this.textBox_programnote = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.comboBox_programlist = new System.Windows.Forms.ComboBox();
            this.button_cancle = new System.Windows.Forms.Button();
            this.button_sure = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("宋体", 21.75F);
            this.label4.Location = new System.Drawing.Point(87, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 29);
            this.label4.TabIndex = 32;
            this.label4.Text = "修 改 注 释";
            // 
            // textBox_new_programnote
            // 
            this.textBox_new_programnote.Font = new System.Drawing.Font("宋体", 12.75F);
            this.textBox_new_programnote.Location = new System.Drawing.Point(156, 216);
            this.textBox_new_programnote.Name = "textBox_new_programnote";
            this.textBox_new_programnote.Size = new System.Drawing.Size(190, 27);
            this.textBox_new_programnote.TabIndex = 31;
            // 
            // textBox_programnote
            // 
            this.textBox_programnote.Font = new System.Drawing.Font("宋体", 12.75F);
            this.textBox_programnote.Location = new System.Drawing.Point(156, 141);
            this.textBox_programnote.Name = "textBox_programnote";
            this.textBox_programnote.ReadOnly = true;
            this.textBox_programnote.Size = new System.Drawing.Size(190, 27);
            this.textBox_programnote.TabIndex = 30;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12.75F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(21, 221);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 17);
            this.label3.TabIndex = 29;
            this.label3.Text = "新程序注释";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(19, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 17);
            this.label2.TabIndex = 28;
            this.label2.Text = "原程序注释";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(21, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 17);
            this.label1.TabIndex = 27;
            this.label1.Text = "程序列表";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Location = new System.Drawing.Point(0, 47);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(345, 2);
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            // 
            // comboBox_programlist
            // 
            this.comboBox_programlist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_programlist.Font = new System.Drawing.Font("宋体", 12.75F);
            this.comboBox_programlist.FormattingEnabled = true;
            this.comboBox_programlist.Location = new System.Drawing.Point(156, 76);
            this.comboBox_programlist.Name = "comboBox_programlist";
            this.comboBox_programlist.Size = new System.Drawing.Size(190, 25);
            this.comboBox_programlist.TabIndex = 34;
            this.comboBox_programlist.SelectionChangeCommitted += new System.EventHandler(this.comboBox_programlist_SelectionChangeCommitted);
            // 
            // button_cancle
            // 
            this.button_cancle.Location = new System.Drawing.Point(267, 273);
            this.button_cancle.Name = "button_cancle";
            this.button_cancle.Size = new System.Drawing.Size(78, 42);
            this.button_cancle.TabIndex = 36;
            this.button_cancle.Text = "取消";
            this.button_cancle.UseVisualStyleBackColor = true;
            this.button_cancle.Click += new System.EventHandler(this.button_cancle_Click);
            // 
            // button_sure
            // 
            this.button_sure.Location = new System.Drawing.Point(183, 273);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(78, 42);
            this.button_sure.TabIndex = 35;
            this.button_sure.Text = "确认";
            this.button_sure.UseVisualStyleBackColor = true;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // Form_ModifyPro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(354, 334);
            this.Controls.Add(this.button_cancle);
            this.Controls.Add(this.button_sure);
            this.Controls.Add(this.comboBox_programlist);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox_new_programnote);
            this.Controls.Add(this.textBox_programnote);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_ModifyPro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "修改程序";
            this.Load += new System.EventHandler(this.Form_ModifyPro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_new_programnote;
        public System.Windows.Forms.TextBox textBox_programnote;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox comboBox_programlist;
        private System.Windows.Forms.Button button_cancle;
        private System.Windows.Forms.Button button_sure;
    }
}