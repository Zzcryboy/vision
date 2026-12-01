using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace vision
{
    public partial class Form_copy_pro : Form
    {
        FileOperate FileOP = new FileOperate();
        List<string> ProgramName = new List<string>();
        public bool CancleOperate = true;
        bool ProgramSame = false;

        public Form_copy_pro()
        {
            InitializeComponent();

            load_pro_list();
        }

        private void load_pro_list()
        {
            try
            {
                CancleOperate = true;

                string ProgramTxt;

                List<string> ProName = new List<string>();
                int Count = 0;
                string FilePath = Environment.CurrentDirectory + "\\ProgramData\\";
                FileOP.GetProgramName(FilePath, ref ProName, ref Count);

                comboBox_pro_list.Items.Clear();
                for (int i = 0; i < Count; i++)
                {
                    ProgramTxt = FileOP.ReadTxt(FilePath + ProName[i] + "\\", "ProgramSel.txt");
                    comboBox_pro_list.Items.Add(ProName[i] + "   " + ProgramTxt);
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
                if (comboBox_pro_list.Items.Count > 0)
                {
                    if (textBox_pro_no.Text != "")
                    {
                        string txt_name, path;
                        txt_name = "";

                        string origin_pro_name = comboBox_pro_list.Text.Substring(0, 5);

                        path = Environment.CurrentDirectory + "\\ProgramData\\";

                        string DestFilePath = path + "PM" + Convert.ToInt32(textBox_pro_no.Text).ToString();

                        string SouceFilePath = path + "PM" + Convert.ToInt16(origin_pro_name.Substring(2, origin_pro_name.Length - 2));

                        if (FileOP.FolderExist(DestFilePath)) MessageBox.Show("程序已存在(Program already exists)!");
                        else
                        {
                            FileOP.FolderCopy(SouceFilePath, DestFilePath);

                            if (textBox_pro_name.Text == "") txt_name = FileOP.ReadTxt(DestFilePath, "ProgramSel.txt");
                            else
                            {
                                txt_name = textBox_pro_name.Text;
                                FileOP.WriteTxt2(DestFilePath + "\\ProgramSel.txt", txt_name,true);

                            }

                            GlobalVariables.global_input_varible.program_no = Convert.ToInt32(textBox_pro_no.Text);
                            GlobalVariables.global_input_varible.program_name = "PM" + Convert.ToInt32(textBox_pro_no.Text).ToString(); 
                            GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + GlobalVariables.global_input_varible.camera_name + "\\" + GlobalVariables.global_input_varible.regedit_name + "\\";


                            CancleOperate = false;

                            MessageBox.Show("复制程序成功!");

                            this.Close();
                        }
                    }
                }

            }
            catch (Exception)
            {


            }
        }

        private void button_cancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
