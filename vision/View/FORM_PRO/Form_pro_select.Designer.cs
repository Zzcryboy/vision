namespace vision
{
    partial class Form_pro_select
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_switch = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox_programlist = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView_pro_list = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox_pro_key = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_pro_list)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AntiqueWhite;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button_switch);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.comboBox_programlist);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(2, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(503, 121);
            this.panel1.TabIndex = 3;
            // 
            // button_switch
            // 
            this.button_switch.BackColor = System.Drawing.Color.GreenYellow;
            this.button_switch.Font = new System.Drawing.Font("宋体", 14F);
            this.button_switch.Location = new System.Drawing.Point(418, 39);
            this.button_switch.Name = "button_switch";
            this.button_switch.Size = new System.Drawing.Size(75, 50);
            this.button_switch.TabIndex = 2;
            this.button_switch.Text = "切换";
            this.button_switch.UseVisualStyleBackColor = false;
            this.button_switch.Click += new System.EventHandler(this.button_switch_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Turquoise;
            this.label2.Font = new System.Drawing.Font("宋体", 14F);
            this.label2.Location = new System.Drawing.Point(2, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "切换程序";
            // 
            // comboBox_programlist
            // 
            this.comboBox_programlist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_programlist.Font = new System.Drawing.Font("宋体", 14F);
            this.comboBox_programlist.FormattingEnabled = true;
            this.comboBox_programlist.Location = new System.Drawing.Point(127, 52);
            this.comboBox_programlist.Name = "comboBox_programlist";
            this.comboBox_programlist.Size = new System.Drawing.Size(267, 27);
            this.comboBox_programlist.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 14F);
            this.label1.Location = new System.Drawing.Point(9, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "程序列表：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(9, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "程序关键字搜索";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dataGridView_pro_list);
            this.panel2.Controls.Add(this.textBox_pro_key);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(2, 122);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(503, 468);
            this.panel2.TabIndex = 6;
            // 
            // dataGridView_pro_list
            // 
            this.dataGridView_pro_list.AllowUserToAddRows = false;
            this.dataGridView_pro_list.AllowUserToDeleteRows = false;
            this.dataGridView_pro_list.AllowUserToResizeColumns = false;
            this.dataGridView_pro_list.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_pro_list.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_pro_list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_pro_list.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView_pro_list.Location = new System.Drawing.Point(9, 56);
            this.dataGridView_pro_list.MultiSelect = false;
            this.dataGridView_pro_list.Name = "dataGridView_pro_list";
            this.dataGridView_pro_list.ReadOnly = true;
            this.dataGridView_pro_list.RowHeadersVisible = false;
            this.dataGridView_pro_list.RowTemplate.Height = 23;
            this.dataGridView_pro_list.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_pro_list.Size = new System.Drawing.Size(485, 403);
            this.dataGridView_pro_list.TabIndex = 7;
            this.dataGridView_pro_list.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_pro_list_CellEnter);
            // 
            // Column1
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Column1.DefaultCellStyle = dataGridViewCellStyle2;
            this.Column1.HeaderText = "程序号";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Column2.DefaultCellStyle = dataGridViewCellStyle3;
            this.Column2.HeaderText = "程序名";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 375;
            // 
            // textBox_pro_key
            // 
            this.textBox_pro_key.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_pro_key.Location = new System.Drawing.Point(9, 27);
            this.textBox_pro_key.Name = "textBox_pro_key";
            this.textBox_pro_key.Size = new System.Drawing.Size(484, 26);
            this.textBox_pro_key.TabIndex = 7;
            this.textBox_pro_key.TextChanged += new System.EventHandler(this.textBox_pro_key_TextChanged);
            // 
            // Form_pro_select
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(506, 594);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_pro_select";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "程序切换";
            this.Load += new System.EventHandler(this.Form_pro_select_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_pro_list)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button_switch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox_programlist;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox textBox_pro_key;
        private System.Windows.Forms.DataGridView dataGridView_pro_list;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    }
}