namespace vision
{
    partial class Form_Modify_Passward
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
            this.button_cancle = new System.Windows.Forms.Button();
            this.button_sure = new System.Windows.Forms.Button();
            this.textBox_new_passward2 = new System.Windows.Forms.TextBox();
            this.textBox_new_passward = new System.Windows.Forms.TextBox();
            this.textBox_origin_passward = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label_user = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button_cancle
            // 
            this.button_cancle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_cancle.Location = new System.Drawing.Point(214, 216);
            this.button_cancle.Margin = new System.Windows.Forms.Padding(2);
            this.button_cancle.Name = "button_cancle";
            this.button_cancle.Size = new System.Drawing.Size(75, 38);
            this.button_cancle.TabIndex = 28;
            this.button_cancle.Text = "取消\r\n";
            this.button_cancle.UseVisualStyleBackColor = true;
            this.button_cancle.Click += new System.EventHandler(this.button_cancle_Click);
            // 
            // button_sure
            // 
            this.button_sure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_sure.Location = new System.Drawing.Point(114, 216);
            this.button_sure.Margin = new System.Windows.Forms.Padding(2);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(75, 38);
            this.button_sure.TabIndex = 27;
            this.button_sure.Text = "修改\r\n";
            this.button_sure.UseVisualStyleBackColor = true;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // textBox_new_passward2
            // 
            this.textBox_new_passward2.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_new_passward2.Location = new System.Drawing.Point(158, 160);
            this.textBox_new_passward2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_new_passward2.Name = "textBox_new_passward2";
            this.textBox_new_passward2.PasswordChar = '*';
            this.textBox_new_passward2.Size = new System.Drawing.Size(131, 26);
            this.textBox_new_passward2.TabIndex = 26;
            // 
            // textBox_new_passward
            // 
            this.textBox_new_passward.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_new_passward.Location = new System.Drawing.Point(158, 109);
            this.textBox_new_passward.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_new_passward.Name = "textBox_new_passward";
            this.textBox_new_passward.PasswordChar = '*';
            this.textBox_new_passward.Size = new System.Drawing.Size(131, 26);
            this.textBox_new_passward.TabIndex = 25;
            // 
            // textBox_origin_passward
            // 
            this.textBox_origin_passward.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_origin_passward.Location = new System.Drawing.Point(158, 59);
            this.textBox_origin_passward.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_origin_passward.Name = "textBox_origin_passward";
            this.textBox_origin_passward.PasswordChar = '*';
            this.textBox_origin_passward.Size = new System.Drawing.Size(131, 26);
            this.textBox_origin_passward.TabIndex = 24;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F);
            this.label4.Location = new System.Drawing.Point(25, 163);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 16);
            this.label4.TabIndex = 23;
            this.label4.Text = "再次输入密码";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.Location = new System.Drawing.Point(25, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 16);
            this.label3.TabIndex = 22;
            this.label3.Text = "输入新密码";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(25, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 21;
            this.label2.Text = "原密码";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 14F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 19);
            this.label1.TabIndex = 20;
            this.label1.Text = "密码修改-->";
            // 
            // label_user
            // 
            this.label_user.AutoSize = true;
            this.label_user.Font = new System.Drawing.Font("宋体", 14F, System.Drawing.FontStyle.Bold);
            this.label_user.ForeColor = System.Drawing.Color.Gray;
            this.label_user.Location = new System.Drawing.Point(140, 10);
            this.label_user.Name = "label_user";
            this.label_user.Size = new System.Drawing.Size(31, 19);
            this.label_user.TabIndex = 29;
            this.label_user.Text = "--";
            // 
            // Form_Modify_Passward
            // 
            this.AcceptButton = this.button_sure;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(305, 262);
            this.Controls.Add(this.label_user);
            this.Controls.Add(this.button_cancle);
            this.Controls.Add(this.button_sure);
            this.Controls.Add(this.textBox_new_passward2);
            this.Controls.Add(this.textBox_new_passward);
            this.Controls.Add(this.textBox_origin_passward);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Modify_Passward";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "密码修改";
            this.Load += new System.EventHandler(this.Form_Modify_Passward_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_cancle;
        private System.Windows.Forms.Button button_sure;
        private System.Windows.Forms.TextBox textBox_new_passward2;
        private System.Windows.Forms.TextBox textBox_new_passward;
        private System.Windows.Forms.TextBox textBox_origin_passward;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_user;
    }
}