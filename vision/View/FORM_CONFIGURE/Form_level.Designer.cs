namespace vision
{
    partial class Form_level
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_level));
            this.label1 = new System.Windows.Forms.Label();
            this.button_item1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button_item2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 20F);
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(43, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 27);
            this.label1.TabIndex = 60;
            this.label1.Text = "操作员";
            // 
            // button_item1
            // 
            this.button_item1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_item1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_item1.Image = ((System.Drawing.Image)(resources.GetObject("button_item1.Image")));
            this.button_item1.Location = new System.Drawing.Point(41, 27);
            this.button_item1.Name = "button_item1";
            this.button_item1.Size = new System.Drawing.Size(100, 100);
            this.button_item1.TabIndex = 59;
            this.button_item1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_item1.UseVisualStyleBackColor = true;
            this.button_item1.Click += new System.EventHandler(this.button_item1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 20F);
            this.label2.ForeColor = System.Drawing.Color.Lime;
            this.label2.Location = new System.Drawing.Point(180, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 27);
            this.label2.TabIndex = 62;
            this.label2.Text = "管理员";
            // 
            // button_item2
            // 
            this.button_item2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_item2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_item2.Image = ((System.Drawing.Image)(resources.GetObject("button_item2.Image")));
            this.button_item2.Location = new System.Drawing.Point(176, 27);
            this.button_item2.Name = "button_item2";
            this.button_item2.Size = new System.Drawing.Size(100, 100);
            this.button_item2.TabIndex = 61;
            this.button_item2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_item2.UseVisualStyleBackColor = true;
            this.button_item2.Click += new System.EventHandler(this.button_item2_Click);
            // 
            // Form_level
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(324, 198);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button_item2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_item1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_level";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "权限验证";
            this.Load += new System.EventHandler(this.Form_level_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_item1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_item2;
    }
}