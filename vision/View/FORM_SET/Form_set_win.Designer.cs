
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
            this.hWindowControl_set = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.SuspendLayout();
            // 
            // hWindowControl_set
            // 
            this.hWindowControl_set.BackColor = System.Drawing.Color.Transparent;
            this.hWindowControl_set.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindowControl_set.DrawModel = false;
            this.hWindowControl_set.EditModel = true;
            this.hWindowControl_set.Image = null;
            this.hWindowControl_set.Location = new System.Drawing.Point(0, 0);
            this.hWindowControl_set.Name = "hWindowControl_set";
            this.hWindowControl_set.Size = new System.Drawing.Size(725, 870);
            this.hWindowControl_set.TabIndex = 99;
            // 
            // Form_set_win
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(725, 870);
            this.Controls.Add(this.hWindowControl_set);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_set_win";
            this.Text = "Form_set_win";
            this.ResumeLayout(false);

        }

        #endregion

        private ChoiceTech.Halcon.Control.HWindow_Final hWindowControl_set;
    }
}