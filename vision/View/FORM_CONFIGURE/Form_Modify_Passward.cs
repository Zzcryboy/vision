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
    public partial class Form_Modify_Passward : Form
    {
        FileOperate FileOP = new FileOperate();

        public Form_Modify_Passward()
        {
            InitializeComponent();

            if (GlobalVariables.user_accout == 1) label_user.Text = "操作员";
            else label_user.Text = "管理员";
        }

        private void button_sure_Click(object sender, EventArgs e)
        {

            string CodePath = Environment.CurrentDirectory + "\\";
            string Code, code_name;
            Code  = "";

            if (!FileOP.FolderExist(CodePath)) FileOP.CreateFolder(CodePath);

             code_name = "Code.txt";

            if (textBox_origin_passward.Text != "")
            {
                if (FileOP.FileExist(CodePath, code_name))
                {
                    Code = FileOP.ReadTxt(CodePath, code_name);

                   
                }
                else
                {
                    //转化为二进制密码
                    Code = "123456";

                }

                if (textBox_origin_passward.Text == Code)
                {
                    if (textBox_new_passward.Text != "" && textBox_new_passward2.Text != "")
                    {
                        if (textBox_new_passward.Text == textBox_new_passward2.Text)
                        {

                            //修改成功
                            FileOP.WriteTxt(CodePath + code_name, textBox_new_passward.Text);
                            MessageBox.Show("密码修改成功(Password modification success)!");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("新密码不一致(New passwords are not consistent)!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("新密码不能为空(The new password can not be empty)!");
                    }
                }
                else
                {
                    MessageBox.Show("原密码输入错误(Original password input error)！");
                }
            }
            else
            {
                MessageBox.Show("密码不能为空(Password can not be empty)！");
            }
        }

        private void button_cancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_Modify_Passward_Load(object sender, EventArgs e)
        {
            textBox_origin_passward.Text = textBox_new_passward.Text = textBox_new_passward2.Text = "";
        }
    }
}
