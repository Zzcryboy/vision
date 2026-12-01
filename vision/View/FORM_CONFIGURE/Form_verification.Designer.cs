namespace vision
{
    partial class Form_verification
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
            this.label_user = new System.Windows.Forms.Label();
            this.button_modify = new System.Windows.Forms.Button();
            this.textBox_code_input = new System.Windows.Forms.TextBox();
            this.button_cancle = new System.Windows.Forms.Button();
            this.button_sure = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_user
            // 
            this.label_user.AutoSize = true;
            this.label_user.Font = new System.Drawing.Font("宋体", 14F, System.Drawing.FontStyle.Bold);
            this.label_user.ForeColor = System.Drawing.Color.Gray;
            this.label_user.Location = new System.Drawing.Point(131, 6);
            this.label_user.Name = "label_user";
            this.label_user.Size = new System.Drawing.Size(31, 19);
            this.label_user.TabIndex = 27;
            this.label_user.Text = "--";
            this.label_user.Visible = false;
            // 
            // button_modify
            // 
            this.button_modify.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_modify.Location = new System.Drawing.Point(96, 115);
            this.button_modify.Margin = new System.Windows.Forms.Padding(2);
            this.button_modify.Name = "button_modify";
            this.button_modify.Size = new System.Drawing.Size(75, 40);
            this.button_modify.TabIndex = 26;
            this.button_modify.Text = "修改\r\n";
            this.button_modify.UseVisualStyleBackColor = true;
            this.button_modify.Click += new System.EventHandler(this.button_modify_Click);
            // 
            // textBox_code_input
            // 
            this.textBox_code_input.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_code_input.Location = new System.Drawing.Point(114, 60);
            this.textBox_code_input.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_code_input.Name = "textBox_code_input";
            this.textBox_code_input.PasswordChar = '*';
            this.textBox_code_input.Size = new System.Drawing.Size(237, 26);
            this.textBox_code_input.TabIndex = 25;
            // 
            // button_cancle
            // 
            this.button_cancle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_cancle.Location = new System.Drawing.Point(300, 115);
            this.button_cancle.Margin = new System.Windows.Forms.Padding(2);
            this.button_cancle.Name = "button_cancle";
            this.button_cancle.Size = new System.Drawing.Size(75, 40);
            this.button_cancle.TabIndex = 24;
            this.button_cancle.Text = "取消\r\n";
            this.button_cancle.UseVisualStyleBackColor = true;
            this.button_cancle.Click += new System.EventHandler(this.button_cancle_Click);
            // 
            // button_sure
            // 
            this.button_sure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_sure.Location = new System.Drawing.Point(197, 115);
            this.button_sure.Margin = new System.Windows.Forms.Padding(2);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(75, 40);
            this.button_sure.TabIndex = 23;
            this.button_sure.Text = "确认\r\n";
            this.button_sure.UseVisualStyleBackColor = true;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(13, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 16);
            this.label2.TabIndex = 22;
            this.label2.Text = "密码输入";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 14F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(3, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 19);
            this.label1.TabIndex = 21;
            this.label1.Text = "密码验证-->";
            // 
            // Form_verification
            // 
            this.AcceptButton = this.button_sure;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(404, 170);
            this.Controls.Add(this.label_user);
            this.Controls.Add(this.button_modify);
            this.Controls.Add(this.textBox_code_input);
            this.Controls.Add(this.button_cancle);
            this.Controls.Add(this.button_sure);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_verification";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "密码验证‘";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_user;
        private System.Windows.Forms.Button button_modify;
        private System.Windows.Forms.TextBox textBox_code_input;
        private System.Windows.Forms.Button button_cancle;
        private System.Windows.Forms.Button button_sure;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}