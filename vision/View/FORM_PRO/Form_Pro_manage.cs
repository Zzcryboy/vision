using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace vision
{
    public partial class Form_Pro_manage : Form
    {

        public bool CancleOperate = true;
        FileOperate fileoperate = new FileOperate();
        List<string> CurrentProgramList = new List<string>();

        public Form_Pro_manage()
        {
            InitializeComponent();

        }

        private void button_new_Click(object sender, EventArgs e)
        {
            Form_New_Program FormNewProgram = new Form_New_Program();

            FormNewProgram.ShowDialog();

            if (!FormNewProgram.CancleOperate)
            {
                try
                {
                    string str = FormNewProgram.textBox_programname.Text;
                    int ListIndex = Convert.ToInt32(FormNewProgram.textBox_programcursel.Text);

                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("新建程序异常，请重新启动软件并初始化参数");
                }
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            try
            {
                Form_delete_program FormDeleteProgram = new Form_delete_program();
                FormDeleteProgram.ShowDialog();

                if (!FormDeleteProgram.CancleOperate)   //执行了删除操作
                {
                    //重新加载程序
                    reload_program(false);
                }
                else FormDeleteProgram.CancleOperate = false;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_modify_Click(object sender, EventArgs e)
        {
            try
            {
                Form_ModifyPro FormModifyProgram = new Form_ModifyPro();

                FormModifyProgram.ShowDialog();

                if (!FormModifyProgram.CancleOperate)
                {
                    //重新加载程序
                    reload_program(true);
                }
                else FormModifyProgram.CancleOperate = false;

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form_Pro_manage_Load(object sender, EventArgs e)
        {

            
        }

        private void reload_program(bool load_origin_program)
        {
            try
            {
                int origin_cursel;

                List<string> ProgramName = new List<string>();

                int count = 0;

                string ProgramPath = Environment.CurrentDirectory + "\\ProgramData\\";
                string ProgramTxt, FileTemp;

                if (fileoperate.FolderExist(ProgramPath))  //机台2文件参数存在
                {
                    fileoperate.GetProgramName(ProgramPath, ref ProgramName, ref count);

                    for (int i = 0; i < count; i++)   //加载程序
                    {
                        FileTemp = ProgramPath + ProgramName[i] + "\\";
                        ProgramTxt = fileoperate.ReadTxt(FileTemp, "ProgramSel.txt");

                    }
  
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_copy_Click(object sender, EventArgs e)
        {
            try
            {
                Form_copy_pro copy_pro = new Form_copy_pro();

                copy_pro.ShowDialog();

                if (!copy_pro.CancleOperate)
                {
                    try
                    {
                        string str = copy_pro.textBox_pro_name.Text;
                        int ListIndex = Convert.ToInt32(copy_pro.textBox_pro_no.Text);

                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("新建程序异常，请重新启动软件并初始化参数");
                    }
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
