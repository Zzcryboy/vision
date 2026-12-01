using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vision.View.FORM_CONFIGURE
{
    public partial class Form_licence : Form
    {

        FileOperate fileoperate = new FileOperate();
        public Form_licence()
        {
            InitializeComponent();
        }

        private void button_updata_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_code.Text == "Licence-001")
                {
                    fileoperate. save_user_count(0);

                    this.Close();
                }
                else if (textBox_code.Text == "Licence-2023")
                {
                    fileoperate.save_user_count(0);

                    this.Close();

                    //写入
                    fileoperate.save_licence_apply();   //应用Licence
                }
                else
                {
                    MessageBox.Show("请输入正确的序列号!");

                    textBox_code.Text = "";
                }

                
            }
            catch (Exception)
            {
            }
        }

     
    }
}
