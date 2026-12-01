
namespace vision.View.FORM_CONFIGURE
{
    partial class Form_licence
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
            this.button_updata = new System.Windows.Forms.Button();
            this.textBox_code = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button_updata
            // 
            this.button_updata.Location = new System.Drawing.Point(433, 85);
            this.button_updata.Name = "button_updata";
            this.button_updata.Size = new System.Drawing.Size(75, 38);
            this.button_updata.TabIndex = 7;
            this.button_updata.Text = "更新";
            this.button_updata.UseVisualStyleBackColor = true;
            this.button_updata.Click += new System.EventHandler(this.button_updata_Click);
            // 
            // textBox_code
            // 
            this.textBox_code.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.textBox_code.Location = new System.Drawing.Point(96, 85);
            this.textBox_code.Name = "textBox_code";
            this.textBox_code.PasswordChar = '*';
            this.textBox_code.Size = new System.Drawing.Size(316, 38);
            this.textBox_code.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(18, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 27);
            this.label2.TabIndex = 5;
            this.label2.Text = "--->";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(18, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(490, 27);
            this.label1.TabIndex = 4;
            this.label1.Text = "软件产品密钥过期,请输入序列号更新!";
            // 
            // Form_licence
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(525, 150);
            this.Controls.Add(this.button_updata);
            this.Controls.Add(this.textBox_code);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_licence";
            this.Text = "licence";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_updata;
        private System.Windows.Forms.TextBox textBox_code;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}