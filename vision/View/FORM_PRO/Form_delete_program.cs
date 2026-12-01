using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace vision
{
    public partial class Form_delete_program : Form
    {
        FileOperate FileOP;
        public bool CancleOperate = true;
        public int new_pro_cursel;

        public Form_delete_program()
        {
            InitializeComponent();

            FileOP = new FileOperate();

            this.listView_delete_program_list.View = System.Windows.Forms.View.Details;
            this.listView_delete_program_list.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            listView_delete_program_list.Columns.Add("程序号", 70, HorizontalAlignment.Center);
            listView_delete_program_list.Columns.Add("程序名", 250, HorizontalAlignment.Center);
        }

        private void Form_delete_program_Load(object sender, EventArgs e)
        {
            try
            {
                CancleOperate = true;
                new_pro_cursel = -1;

                string ProgramTxt;

                List<string> ProName = new List<string>();
                int Count = 0;
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\";
                FileOP.GetProgramName(FilePath, ref ProName, ref Count);

                comboBox_programlist.Items.Clear();
                for (int i = 0; i < Count; i++)
                {
                    ProgramTxt = FileOP.ReadTxt(FilePath + ProName[i] + "\\", "ProgramSel.txt");
                    comboBox_programlist.Items.Add(ProName[i] + "   " + ProgramTxt);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_sure_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("        是否确认删除程序?", "小提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string FilePath = Environment.CurrentDirectory + "\\ProgramData\\";
                    string FileTemp = Convert.ToString("PM" + Convert.ToInt32(comboBox_programlist.Text.Substring(2, 3)));

                    FilePath = FilePath + FileTemp;

                    if (FileOP.FolderExist(FilePath))   //文件夹存在
                    {
                        FileOP.DeleteFolder(FilePath);

                        comboBox_programlist.Items.RemoveAt(comboBox_programlist.SelectedIndex);

                        if (comboBox_programlist.Items.Count > 0)
                        {
                            if (comboBox_programlist.Items.Count > 1) comboBox_programlist.SelectedIndex = comboBox_programlist.SelectedIndex - 1;  //显示上一个程序
                            else comboBox_programlist.SelectedIndex = 0;

                            new_pro_cursel = comboBox_programlist.SelectedIndex;
                            GlobalVariables.global_input_varible.program_name = "PM" + Convert.ToInt32(Convert.ToInt32(comboBox_programlist.Text.Substring(2, 3)));
                            GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + GlobalVariables.global_input_varible.camera_name + "\\" + GlobalVariables.global_input_varible.regedit_name + "\\";

                            GlobalVariables.global_input_varible.program_exist = true;


                        }
                        else GlobalVariables.global_input_varible.program_exist = false;

                        MessageBox.Show("删除程序成功!");

                        CancleOperate = false;
                    }
                    else MessageBox.Show("程序不存在!");

                    this.Close();
                }

            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        private void button_cancle_Click(object sender, EventArgs e)
        {
            CancleOperate = true;
            this.Close();
        }

    }
}
