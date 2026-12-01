namespace vision
{
    partial class Form_delete_program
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
            this.label2 = new System.Windows.Forms.Label();
            this.listView_delete_program_list = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button_cancle = new System.Windows.Forms.Button();
            this.button_sure = new System.Windows.Forms.Button();
            this.comboBox_programlist = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 21.75F);
            this.label2.Location = new System.Drawing.Point(89, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(174, 29);
            this.label2.TabIndex = 27;
            this.label2.Text = "删 除 程 序";
            // 
            // listView_delete_program_list
            // 
            this.listView_delete_program_list.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listView_delete_program_list.FullRowSelect = true;
            this.listView_delete_program_list.GridLines = true;
            this.listView_delete_program_list.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listView_delete_program_list.HideSelection = false;
            this.listView_delete_program_list.LabelWrap = false;
            this.listView_delete_program_list.Location = new System.Drawing.Point(6, 109);
            this.listView_delete_program_list.Name = "listView_delete_program_list";
            this.listView_delete_program_list.Size = new System.Drawing.Size(331, 187);
            this.listView_delete_program_list.TabIndex = 26;
            this.listView_delete_program_list.UseCompatibleStateImageBehavior = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(5, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 17);
            this.label1.TabIndex = 25;
            this.label1.Text = "选择程序";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Location = new System.Drawing.Point(0, 50);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(345, 3);
            this.pictureBox1.TabIndex = 28;
            this.pictureBox1.TabStop = false;
            // 
            // button_cancle
            // 
            this.button_cancle.Location = new System.Drawing.Point(258, 303);
            this.button_cancle.Name = "button_cancle";
            this.button_cancle.Size = new System.Drawing.Size(78, 42);
            this.button_cancle.TabIndex = 30;
            this.button_cancle.Text = "取消";
            this.button_cancle.UseVisualStyleBackColor = true;
            this.button_cancle.Click += new System.EventHandler(this.button_cancle_Click);
            // 
            // button_sure
            // 
            this.button_sure.Location = new System.Drawing.Point(174, 303);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(78, 42);
            this.button_sure.TabIndex = 29;
            this.button_sure.Text = "确认";
            this.button_sure.UseVisualStyleBackColor = true;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // comboBox_programlist
            // 
            this.comboBox_programlist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_programlist.Font = new System.Drawing.Font("宋体", 12F);
            this.comboBox_programlist.FormattingEnabled = true;
            this.comboBox_programlist.Location = new System.Drawing.Point(91, 73);
            this.comboBox_programlist.Name = "comboBox_programlist";
            this.comboBox_programlist.Size = new System.Drawing.Size(245, 24);
            this.comboBox_programlist.TabIndex = 31;
            // 
            // Form_delete_program
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(344, 355);
            this.Controls.Add(this.comboBox_programlist);
            this.Controls.Add(this.button_cancle);
            this.Controls.Add(this.button_sure);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.listView_delete_program_list);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_delete_program";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "删除程序";
            this.Load += new System.EventHandler(this.Form_delete_program_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.ListView listView_delete_program_list;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button_cancle;
        private System.Windows.Forms.Button button_sure;
        private System.Windows.Forms.ComboBox comboBox_programlist;
    }
}