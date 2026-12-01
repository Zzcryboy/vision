
namespace vision.View.FORM_SET
{
    partial class Form_rs232_monitor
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox45 = new System.Windows.Forms.GroupBox();
            this.lbLed_ng2 = new LBSoft.IndustrialCtrls.Leds.LBLed();
            this.label6 = new System.Windows.Forms.Label();
            this.lbLed_ok2 = new LBSoft.IndustrialCtrls.Leds.LBLed();
            this.label7 = new System.Windows.Forms.Label();
            this.lbLed_ng = new LBSoft.IndustrialCtrls.Leds.LBLed();
            this.label4 = new System.Windows.Forms.Label();
            this.lbLed_ok = new LBSoft.IndustrialCtrls.Leds.LBLed();
            this.label3 = new System.Windows.Forms.Label();
            this.lbLed_heartbeat = new LBSoft.IndustrialCtrls.Leds.LBLed();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox41 = new System.Windows.Forms.GroupBox();
            this.lbLed_in1 = new LBSoft.IndustrialCtrls.Leds.LBLed();
            this.label5 = new System.Windows.Forms.Label();
            this.lbLed_in0 = new LBSoft.IndustrialCtrls.Leds.LBLed();
            this.label30 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.groupBox45.SuspendLayout();
            this.groupBox41.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Lime;
            this.label1.Font = new System.Drawing.Font("宋体", 10F);
            this.label1.Location = new System.Drawing.Point(1, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 14);
            this.label1.TabIndex = 2;
            this.label1.Text = "RS232/485监控";
            // 
            // groupBox45
            // 
            this.groupBox45.Controls.Add(this.lbLed_ng2);
            this.groupBox45.Controls.Add(this.label6);
            this.groupBox45.Controls.Add(this.lbLed_ok2);
            this.groupBox45.Controls.Add(this.label7);
            this.groupBox45.Controls.Add(this.lbLed_ng);
            this.groupBox45.Controls.Add(this.label4);
            this.groupBox45.Controls.Add(this.lbLed_ok);
            this.groupBox45.Controls.Add(this.label3);
            this.groupBox45.Controls.Add(this.lbLed_heartbeat);
            this.groupBox45.Controls.Add(this.label2);
            this.groupBox45.ForeColor = System.Drawing.Color.Lime;
            this.groupBox45.Location = new System.Drawing.Point(12, 124);
            this.groupBox45.Name = "groupBox45";
            this.groupBox45.Size = new System.Drawing.Size(360, 179);
            this.groupBox45.TabIndex = 158;
            this.groupBox45.TabStop = false;
            this.groupBox45.Text = "发送数据";
            // 
            // lbLed_ng2
            // 
            this.lbLed_ng2.BackColor = System.Drawing.Color.Transparent;
            this.lbLed_ng2.BlinkInterval = 500;
            this.lbLed_ng2.Font = new System.Drawing.Font("宋体", 9F);
            this.lbLed_ng2.ForeColor = System.Drawing.Color.Black;
            this.lbLed_ng2.Label = "";
            this.lbLed_ng2.LabelPosition = LBSoft.IndustrialCtrls.Leds.LBLed.LedLabelPosition.Top;
            this.lbLed_ng2.LedColor = System.Drawing.Color.Silver;
            this.lbLed_ng2.LedSize = new System.Drawing.SizeF(20F, 20F);
            this.lbLed_ng2.Location = new System.Drawing.Point(211, 84);
            this.lbLed_ng2.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.lbLed_ng2.Name = "lbLed_ng2";
            this.lbLed_ng2.Renderer = null;
            this.lbLed_ng2.Size = new System.Drawing.Size(25, 25);
            this.lbLed_ng2.State = LBSoft.IndustrialCtrls.Leds.LBLed.LedState.On;
            this.lbLed_ng2.Style = LBSoft.IndustrialCtrls.Leds.LBLed.LedStyle.Circular;
            this.lbLed_ng2.TabIndex = 165;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.ForeColor = System.Drawing.Color.Yellow;
            this.label6.Location = new System.Drawing.Point(164, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(23, 12);
            this.label6.TabIndex = 164;
            this.label6.Text = "NG2";
            // 
            // lbLed_ok2
            // 
            this.lbLed_ok2.BackColor = System.Drawing.Color.Transparent;
            this.lbLed_ok2.BlinkInterval = 500;
            this.lbLed_ok2.Font = new System.Drawing.Font("宋体", 9F);
            this.lbLed_ok2.ForeColor = System.Drawing.Color.Black;
            this.lbLed_ok2.Label = "";
            this.lbLed_ok2.LabelPosition = LBSoft.IndustrialCtrls.Leds.LBLed.LedLabelPosition.Top;
            this.lbLed_ok2.LedColor = System.Drawing.Color.Silver;
            this.lbLed_ok2.LedSize = new System.Drawing.SizeF(20F, 20F);
            this.lbLed_ok2.Location = new System.Drawing.Point(82, 84);
            this.lbLed_ok2.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.lbLed_ok2.Name = "lbLed_ok2";
            this.lbLed_ok2.Renderer = null;
            this.lbLed_ok2.Size = new System.Drawing.Size(25, 25);
            this.lbLed_ok2.State = LBSoft.IndustrialCtrls.Leds.LBLed.LedState.On;
            this.lbLed_ok2.Style = LBSoft.IndustrialCtrls.Leds.LBLed.LedStyle.Circular;
            this.lbLed_ok2.TabIndex = 163;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.ForeColor = System.Drawing.Color.Yellow;
            this.label7.Location = new System.Drawing.Point(35, 90);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(23, 12);
            this.label7.TabIndex = 162;
            this.label7.Text = "OK2";
            // 
            // lbLed_ng
            // 
            this.lbLed_ng.BackColor = System.Drawing.Color.Transparent;
            this.lbLed_ng.BlinkInterval = 500;
            this.lbLed_ng.Font = new System.Drawing.Font("宋体", 9F);
            this.lbLed_ng.ForeColor = System.Drawing.Color.Black;
            this.lbLed_ng.Label = "";
            this.lbLed_ng.LabelPosition = LBSoft.IndustrialCtrls.Leds.LBLed.LedLabelPosition.Top;
            this.lbLed_ng.LedColor = System.Drawing.Color.Silver;
            this.lbLed_ng.LedSize = new System.Drawing.SizeF(20F, 20F);
            this.lbLed_ng.Location = new System.Drawing.Point(211, 37);
            this.lbLed_ng.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.lbLed_ng.Name = "lbLed_ng";
            this.lbLed_ng.Renderer = null;
            this.lbLed_ng.Size = new System.Drawing.Size(25, 25);
            this.lbLed_ng.State = LBSoft.IndustrialCtrls.Leds.LBLed.LedState.On;
            this.lbLed_ng.Style = LBSoft.IndustrialCtrls.Leds.LBLed.LedStyle.Circular;
            this.lbLed_ng.TabIndex = 161;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.Yellow;
            this.label4.Location = new System.Drawing.Point(164, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 12);
            this.label4.TabIndex = 160;
            this.label4.Text = "NG1";
            // 
            // lbLed_ok
            // 
            this.lbLed_ok.BackColor = System.Drawing.Color.Transparent;
            this.lbLed_ok.BlinkInterval = 500;
            this.lbLed_ok.Font = new System.Drawing.Font("宋体", 9F);
            this.lbLed_ok.ForeColor = System.Drawing.Color.Black;
            this.lbLed_ok.Label = "";
            this.lbLed_ok.LabelPosition = LBSoft.IndustrialCtrls.Leds.LBLed.LedLabelPosition.Top;
            this.lbLed_ok.LedColor = System.Drawing.Color.Silver;
            this.lbLed_ok.LedSize = new System.Drawing.SizeF(20F, 20F);
            this.lbLed_ok.Location = new System.Drawing.Point(82, 37);
            this.lbLed_ok.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.lbLed_ok.Name = "lbLed_ok";
            this.lbLed_ok.Renderer = null;
            this.lbLed_ok.Size = new System.Drawing.Size(25, 25);
            this.lbLed_ok.State = LBSoft.IndustrialCtrls.Leds.LBLed.LedState.On;
            this.lbLed_ok.Style = LBSoft.IndustrialCtrls.Leds.LBLed.LedStyle.Circular;
            this.lbLed_ok.TabIndex = 159;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(35, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 12);
            this.label3.TabIndex = 158;
            this.label3.Text = "OK1";
            // 
            // lbLed_heartbeat
            // 
            this.lbLed_heartbeat.BackColor = System.Drawing.Color.Transparent;
            this.lbLed_heartbeat.BlinkInterval = 500;
            this.lbLed_heartbeat.Font = new System.Drawing.Font("宋体", 9F);
            this.lbLed_heartbeat.ForeColor = System.Drawing.Color.Black;
            this.lbLed_heartbeat.Label = "";
            this.lbLed_heartbeat.LabelPosition = LBSoft.IndustrialCtrls.Leds.LBLed.LedLabelPosition.Top;
            this.lbLed_heartbeat.LedColor = System.Drawing.Color.Silver;
            this.lbLed_heartbeat.LedSize = new System.Drawing.SizeF(20F, 20F);
            this.lbLed_heartbeat.Location = new System.Drawing.Point(82, 136);
            this.lbLed_heartbeat.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.lbLed_heartbeat.Name = "lbLed_heartbeat";
            this.lbLed_heartbeat.Renderer = null;
            this.lbLed_heartbeat.Size = new System.Drawing.Size(25, 25);
            this.lbLed_heartbeat.State = LBSoft.IndustrialCtrls.Leds.LBLed.LedState.On;
            this.lbLed_heartbeat.Style = LBSoft.IndustrialCtrls.Leds.LBLed.LedStyle.Circular;
            this.lbLed_heartbeat.TabIndex = 157;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(35, 142);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 156;
            this.label2.Text = "心跳";
            // 
            // groupBox41
            // 
            this.groupBox41.Controls.Add(this.lbLed_in1);
            this.groupBox41.Controls.Add(this.label5);
            this.groupBox41.Controls.Add(this.lbLed_in0);
            this.groupBox41.Controls.Add(this.label30);
            this.groupBox41.ForeColor = System.Drawing.Color.Lime;
            this.groupBox41.Location = new System.Drawing.Point(12, 30);
            this.groupBox41.Name = "groupBox41";
            this.groupBox41.Size = new System.Drawing.Size(360, 75);
            this.groupBox41.TabIndex = 157;
            this.groupBox41.TabStop = false;
            this.groupBox41.Text = "接收数据";
            // 
            // lbLed_in1
            // 
            this.lbLed_in1.BackColor = System.Drawing.Color.Transparent;
            this.lbLed_in1.BlinkInterval = 500;
            this.lbLed_in1.Font = new System.Drawing.Font("宋体", 9F);
            this.lbLed_in1.ForeColor = System.Drawing.Color.Black;
            this.lbLed_in1.Label = "";
            this.lbLed_in1.LabelPosition = LBSoft.IndustrialCtrls.Leds.LBLed.LedLabelPosition.Top;
            this.lbLed_in1.LedColor = System.Drawing.Color.Silver;
            this.lbLed_in1.LedSize = new System.Drawing.SizeF(20F, 20F);
            this.lbLed_in1.Location = new System.Drawing.Point(202, 33);
            this.lbLed_in1.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.lbLed_in1.Name = "lbLed_in1";
            this.lbLed_in1.Renderer = null;
            this.lbLed_in1.Size = new System.Drawing.Size(25, 25);
            this.lbLed_in1.State = LBSoft.IndustrialCtrls.Leds.LBLed.LedState.On;
            this.lbLed_in1.Style = LBSoft.IndustrialCtrls.Leds.LBLed.LedStyle.Circular;
            this.lbLed_in1.TabIndex = 157;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.ForeColor = System.Drawing.Color.Yellow;
            this.label5.Location = new System.Drawing.Point(155, 39);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 12);
            this.label5.TabIndex = 156;
            this.label5.Text = "触发2";
            // 
            // lbLed_in0
            // 
            this.lbLed_in0.BackColor = System.Drawing.Color.Transparent;
            this.lbLed_in0.BlinkInterval = 500;
            this.lbLed_in0.Font = new System.Drawing.Font("宋体", 9F);
            this.lbLed_in0.ForeColor = System.Drawing.Color.Black;
            this.lbLed_in0.Label = "";
            this.lbLed_in0.LabelPosition = LBSoft.IndustrialCtrls.Leds.LBLed.LedLabelPosition.Top;
            this.lbLed_in0.LedColor = System.Drawing.Color.Silver;
            this.lbLed_in0.LedSize = new System.Drawing.SizeF(20F, 20F);
            this.lbLed_in0.Location = new System.Drawing.Point(82, 33);
            this.lbLed_in0.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.lbLed_in0.Name = "lbLed_in0";
            this.lbLed_in0.Renderer = null;
            this.lbLed_in0.Size = new System.Drawing.Size(25, 25);
            this.lbLed_in0.State = LBSoft.IndustrialCtrls.Leds.LBLed.LedState.On;
            this.lbLed_in0.Style = LBSoft.IndustrialCtrls.Leds.LBLed.LedStyle.Circular;
            this.lbLed_in0.TabIndex = 155;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label30.ForeColor = System.Drawing.Color.Yellow;
            this.label30.Location = new System.Drawing.Point(35, 39);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(35, 12);
            this.label30.TabIndex = 5;
            this.label30.Text = "触发1";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form_rs232_monitor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(398, 317);
            this.Controls.Add(this.groupBox45);
            this.Controls.Add(this.groupBox41);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_rs232_monitor";
            this.Text = "Form_rs232_monitor";
            this.Load += new System.EventHandler(this.Form_rs232_monitor_Load);
            this.groupBox45.ResumeLayout(false);
            this.groupBox45.PerformLayout();
            this.groupBox41.ResumeLayout(false);
            this.groupBox41.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox45;
        private System.Windows.Forms.GroupBox groupBox41;
        private System.Windows.Forms.Label label30;
        private LBSoft.IndustrialCtrls.Leds.LBLed lbLed_ng;
        private System.Windows.Forms.Label label4;
        private LBSoft.IndustrialCtrls.Leds.LBLed lbLed_ok;
        private System.Windows.Forms.Label label3;
        private LBSoft.IndustrialCtrls.Leds.LBLed lbLed_heartbeat;
        private System.Windows.Forms.Label label2;
        private LBSoft.IndustrialCtrls.Leds.LBLed lbLed_in0;
        private System.Windows.Forms.Timer timer1;
        private LBSoft.IndustrialCtrls.Leds.LBLed lbLed_in1;
        private System.Windows.Forms.Label label5;
        private LBSoft.IndustrialCtrls.Leds.LBLed lbLed_ng2;
        private System.Windows.Forms.Label label6;
        private LBSoft.IndustrialCtrls.Leds.LBLed lbLed_ok2;
        private System.Windows.Forms.Label label7;
    }
}