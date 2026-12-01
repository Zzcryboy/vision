namespace vision
{
    partial class Form_New_Program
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
            this.listView_programlist = new System.Windows.Forms.ListView();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_programcursel = new System.Windows.Forms.TextBox();
            this.textBox_programname = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button_sure = new System.Windows.Forms.Button();
            this.button_cancle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // listView_programlist
            // 
            this.listView_programlist.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listView_programlist.FullRowSelect = true;
            this.listView_programlist.GridLines = true;
            this.listView_programlist.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listView_programlist.HideSelection = false;
            this.listView_programlist.LabelWrap = false;
            this.listView_programlist.Location = new System.Drawing.Point(12, 146);
            this.listView_programlist.Name = "listView_programlist";
            this.listView_programlist.Size = new System.Drawing.Size(303, 230);
            this.listView_programlist.TabIndex = 19;
            this.listView_programlist.UseCompatibleStateImageBehavior = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(11, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 18;
            this.label2.Text = "程序号";
            // 
            // textBox_programcursel
            // 
            this.textBox_programcursel.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_programcursel.Location = new System.Drawing.Point(117, 105);
            this.textBox_programcursel.Name = "textBox_programcursel";
            this.textBox_programcursel.ReadOnly = true;
            this.textBox_programcursel.Size = new System.Drawing.Size(198, 26);
            this.textBox_programcursel.TabIndex = 17;
            // 
            // textBox_programname
            // 
            this.textBox_programname.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_programname.Location = new System.Drawing.Point(117, 60);
            this.textBox_programname.Name = "textBox_programname";
            this.textBox_programname.Size = new System.Drawing.Size(198, 26);
            this.textBox_programname.TabIndex = 16;
            this.textBox_programname.TextChanged += new System.EventHandler(this.textBox_programname_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(12, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 16);
            this.label1.TabIndex = 15;
            this.label1.Text = "程序名";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(70, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 29);
            this.label3.TabIndex = 24;
            this.label3.Text = "新 建 程 序";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Location = new System.Drawing.Point(0, 44);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(320, 3);
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // button_sure
            // 
            this.button_sure.Location = new System.Drawing.Point(154, 384);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(78, 42);
            this.button_sure.TabIndex = 26;
            this.button_sure.Text = "确认";
            this.button_sure.UseVisualStyleBackColor = true;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // button_cancle
            // 
            this.button_cancle.Location = new System.Drawing.Point(238, 384);
            this.button_cancle.Name = "button_cancle";
            this.button_cancle.Size = new System.Drawing.Size(78, 42);
            this.button_cancle.TabIndex = 27;
            this.button_cancle.Text = "取消";
            this.button_cancle.UseVisualStyleBackColor = true;
            this.button_cancle.Click += new System.EventHandler(this.button_cancle_Click);
            // 
            // Form_New_Program
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(321, 436);
            this.Controls.Add(this.button_cancle);
            this.Controls.Add(this.button_sure);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listView_programlist);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_programcursel);
            this.Controls.Add(this.textBox_programname);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_New_Program";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "新建程序";
            this.Load += new System.EventHandler(this.Form_New_Program_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView_programlist;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox textBox_programcursel;
        public System.Windows.Forms.TextBox textBox_programname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button_sure;
        private System.Windows.Forms.Button button_cancle;
    }
}