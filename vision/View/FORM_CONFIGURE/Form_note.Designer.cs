namespace vision
{
    partial class Form_note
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
            this.label_note = new System.Windows.Forms.Label();
            this.label_display = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_note
            // 
            this.label_note.AutoSize = true;
            this.label_note.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_note.ForeColor = System.Drawing.Color.Yellow;
            this.label_note.Location = new System.Drawing.Point(21, 61);
            this.label_note.Name = "label_note";
            this.label_note.Size = new System.Drawing.Size(300, 24);
            this.label_note.TabIndex = 0;
            this.label_note.Text = "读取图片中，请稍后.....";
            // 
            // label_display
            // 
            this.label_display.AutoSize = true;
            this.label_display.ForeColor = System.Drawing.Color.Lime;
            this.label_display.Location = new System.Drawing.Point(32, 123);
            this.label_display.Name = "label_display";
            this.label_display.Size = new System.Drawing.Size(17, 12);
            this.label_display.TabIndex = 1;
            this.label_display.Text = "--";
            // 
            // Form_note
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(337, 155);
            this.ControlBox = false;
            this.Controls.Add(this.label_display);
            this.Controls.Add(this.label_note);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_note";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "作业提示";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_note;
        public System.Windows.Forms.Label label_display;
    }
}