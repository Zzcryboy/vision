namespace vision
{
    partial class Form_variable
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
            this.treeView_variable = new System.Windows.Forms.TreeView();
            this.button_sure = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // treeView_variable
            // 
            this.treeView_variable.Location = new System.Drawing.Point(2, 2);
            this.treeView_variable.Name = "treeView_variable";
            this.treeView_variable.Size = new System.Drawing.Size(423, 298);
            this.treeView_variable.TabIndex = 0;
            this.treeView_variable.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_variable_AfterSelect);
            // 
            // button_sure
            // 
            this.button_sure.Font = new System.Drawing.Font("宋体", 12F);
            this.button_sure.Location = new System.Drawing.Point(322, 306);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(91, 45);
            this.button_sure.TabIndex = 111;
            this.button_sure.Text = "选择";
            this.button_sure.UseVisualStyleBackColor = true;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // Form_variable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(425, 365);
            this.Controls.Add(this.button_sure);
            this.Controls.Add(this.treeView_variable);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_variable";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "变量选择";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_variable_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView treeView_variable;
        private System.Windows.Forms.Button button_sure;
    }
}