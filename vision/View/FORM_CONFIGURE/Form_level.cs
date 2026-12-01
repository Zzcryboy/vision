using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vision
{
    public partial class Form_level : Form
    {
        public bool cancle_operate;

        public Form_level()
        {
            InitializeComponent();

            cancle_operate = true;
        }

        private void button_item1_Click(object sender, EventArgs e)
        {
            //弹出管理员验证
            /*GlobalVariables.user_accout_set = 1;

            //验证管理员模式密码
            Form_verification code = new Form_verification();
            code.ShowDialog();

            if (code.Passed)
            {
                cancle_operate = false;
                GlobalVariables.user_accout = 1;
                this.Close();
            }
            else
            {

            }*/


            cancle_operate = false;

            GlobalVariables.user_accout = 1;

            this.Close();

        }

        private void button_item2_Click(object sender, EventArgs e)
        {

            //验证管理员模式密码
            Form_verification code = new Form_verification();
            code.ShowDialog();

            if (code.Passed)
            {
                cancle_operate = false;
                GlobalVariables.user_accout = 2;
                this.Close();
            }
            else
            {

            }


        }

        private void Form_level_Load(object sender, EventArgs e)
        {

        }
    }
}
