using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using vision.Service;

namespace vision.View.FORM_SET
{
    public partial class Form_rs232_monitor : Form
    {
        public Form_rs232_monitor()
        {
            InitializeComponent();
        }

        private void Form_rs232_monitor_Load(object sender, EventArgs e)
        {
            timer1.Interval = 10;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (IOperate.GetInstance.io_parameter[0].rs232_apply == 0) return;
        }
    }
}
