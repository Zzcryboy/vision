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
    public partial class Form_verification : Form
    {

        public bool Passed = false;
        FileOperate FileOP = new FileOperate();

        public Form_verification()
        {
            InitializeComponent();

        }

        private void button_sure_Click(object sender, EventArgs e)
        {
            string CodePath = Environment.CurrentDirectory + "\\";
            string Code, code_name;

            Code = "";

            code_name = "Code.txt";

            if (FileOP.FileExist(CodePath, code_name))
            {
                Code = FileOP.ReadTxt(CodePath, code_name);
            }
            else
            {
                Code = "123456";
            }

            if (textBox_code_input.Text == Code)
            {
                Passed = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("密码错误(Password error)");
                Passed = false;
                textBox_code_input.Text = "";
            }
        }

        private void button_modify_Click(object sender, EventArgs e)
        {
            Form_Modify_Passward formModify = new Form_Modify_Passward();
            formModify.Show();
        }

        private void button_cancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
