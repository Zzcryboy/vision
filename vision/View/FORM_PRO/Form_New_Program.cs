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
    public partial class Form_New_Program : Form
    {

        FileOperate FileOP = new FileOperate();
        public bool CancleOperate = true;
        bool ProgramSame = false;

        List<string> ProgramName = new List<string>();


        public Form_New_Program()
        {
            InitializeComponent();


            this.listView_programlist.View = System.Windows.Forms.View.Details;
            this.listView_programlist.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            listView_programlist.Columns.Add("程序号", 60, HorizontalAlignment.Center);
            listView_programlist.Columns.Add("程序名", 230, HorizontalAlignment.Center);
        }

        private void button_sure_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_programname.Text != "")
                {
                    if (!ProgramSame)  //程序名不相同
                    {
                        int newcursel = FileOP.GetNewProgramCursel();   //GetNewProgramCursel

                        textBox_programcursel.Text = Convert.ToString(newcursel);

                        GlobalVariables.global_input_varible.program_name = "PM" + Convert.ToString(newcursel);
                        GlobalVariables.global_input_varible.program_no = newcursel;

                        string name = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\";
                        GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + GlobalVariables.global_input_varible.camera_name + "\\" + GlobalVariables.global_input_varible.regedit_name + "\\";
                        FileOP.CreateFolder(GlobalVariables.global_input_varible.program_path);
                        CancleOperate = false;
                        MessageBox.Show("新建程序成功!");

                        GlobalVariables.global_input_varible.program_exist = true;

                        name += "ProgramSel.txt";
                        FileOP.WriteTxt2(name, textBox_programname.Text,true);

                        this.Close();
                    }
                    else MessageBox.Show("程序已存在!");

                }
                else MessageBox.Show("程序名不能为空!");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_cancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_New_Program_Load(object sender, EventArgs e)
        {
            try
            {
                textBox_programname.Text = "";
                textBox_programcursel.Text = "";
                listView_programlist.Items.Clear();
                CancleOperate = true;
            }
            catch (System.Exception ex)
            {

            }
        }

        private void textBox_programname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (textBox_programname.Text.Length > 0)
                {
                    ProgramSame = false;
                    int count = 0;
                    int count1 = textBox_programname.Text.Length;
                    string ProgramPath = Environment.CurrentDirectory + "\\ProgramData\\";
                    string ProgramTxt, FileTemp;

                    listView_programlist.Items.Clear();

                    if (FileOP.FolderExist(ProgramPath))
                    {
                        FileOP.GetProgramName(ProgramPath, ref ProgramName, ref count);

                        for (int i = 0; i < count; i++)
                        {
                            FileTemp = ProgramPath + ProgramName[i] + "\\";
                            ProgramTxt = FileOP.ReadTxt(FileTemp, "ProgramSel.txt");

                            if (ProgramTxt.Length >= count1)
                            {
                                if (ProgramTxt.Substring(0, count1) == textBox_programname.Text)  //首字母相同 ，添加进列表
                                {
                                    listView_programlist.Items.Add(ProgramName[i]).SubItems.Add(ProgramTxt);
                                }
                                if (ProgramTxt == textBox_programname.Text) ProgramSame = true;
                            }

                        }
                    }
                }
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
