using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using ViewWindow.Model;

namespace vision.View.FORM_CONFIGURE
{
    public partial class Form_alarm : Form
    {
        public static FuncDelegate delegateDisplay;

        public Form_alarm()
        {
            InitializeComponent();

            delegateDisplay = new FuncDelegate(Updata_information);

        }

        public void Updata_information()
        {
            label_alarm.Text = GlobalVariables.global_display_alarm_item;

        }

        private void Form_alarm_Load(object sender, EventArgs e)
        {
            Updata_information();
        }
    }
}
