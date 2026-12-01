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
    public partial class Form_ModifyPro : Form
    {
        string FilePath, FileName;
        FileOperate FileOP;
        public bool CancleOperate = false;


        public Form_ModifyPro()
        {
            InitializeComponent();

            FileOP = new FileOperate();
        }

        private void button_sure_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_new_programnote.Text != "")
                {
                    FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + comboBox_programlist.Text + "\\";
                    FileName = "ProgramSel.txt";
                    if (FileOP.FolderExist(FilePath))
                    {
                        FileOP.WriteTxt2(FilePath + FileName, textBox_new_programnote.Text,true);

                        MessageBox.Show("注释修改成功!");

                    }
                    else MessageBox.Show("程序不存在");


                    this.Close();

                }
                else
                {
                    MessageBox.Show("没有输入新程序注释!");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_cancle_Click(object sender, EventArgs e)
        {
            CancleOperate = true;
            this.Close();
        }

        private void comboBox_programlist_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + comboBox_programlist.Text + "\\";
                FileName = "ProgramSel.txt";

                if (FileOP.FileExist(FilePath, FileName)) textBox_programnote.Text = FileOP.ReadTxt(FilePath, FileName);
                else textBox_programnote.Text = "";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form_ModifyPro_Load(object sender, EventArgs e)
        {
            try
            {

                List<string> ProName = new List<string>();
                int Count = 0;
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\";
                FileOP.GetProgramName(FilePath, ref ProName, ref Count);

                textBox_new_programnote.Text = "";
                comboBox_programlist.Items.Clear();
                for (int i = 0; i < Count; i++) comboBox_programlist.Items.Add(ProName[i]);

                comboBox_programlist.SelectedIndex = 0;

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + comboBox_programlist.Text + "\\";

                textBox_programnote.Text = FileOP.ReadTxt(FilePath, FileName);

                FilePath = Environment.CurrentDirectory + "\\ProgramData\\" + comboBox_programlist.Text + "\\";
                FileName = "ProgramSel.txt";

                if (FileOP.FileExist(FilePath, FileName)) textBox_programnote.Text = FileOP.ReadTxt(FilePath, FileName);
                else textBox_programnote.Text = "";
            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
