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
    public partial class Form_pro_select : Form
    {
        public bool CancleOperate = true;
        FileOperate fileoperate = new FileOperate();

        List<string> ProgramNO_list = new List<string>();
        List<string> ProgramName_list = new List<string>();

        public Form_pro_select()
        {
            InitializeComponent();

        }

        private void Form_pro_select_Load(object sender, EventArgs e)
        {
            load_program(false);
        }

        public void load_program(bool updata)
        {
            try
            {
                int index = 0;
                int origin_pro_no = 0;

                if (updata) origin_pro_no = comboBox_programlist.SelectedIndex;

                List<string> ProgramName = new List<string>();

                dataGridView_pro_list.SuspendLayout();


                ProgramNO_list.Clear();
                ProgramName_list.Clear();
                comboBox_programlist.Items.Clear();
                dataGridView_pro_list.Rows.Clear();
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
                        comboBox_programlist.Items.Add(ProgramName[i] + "   " + ProgramTxt);

                        //加载程序列表
                        ProgramNO_list.Add(ProgramName[i]);
                        ProgramName_list.Add(ProgramTxt);

                        index = dataGridView_pro_list.Rows.Add();
                        dataGridView_pro_list.Rows[index].Cells[0].Value = ProgramName[i];
                        dataGridView_pro_list.Rows[index].Cells[1].Value = ProgramTxt;

                    }
                    if (comboBox_programlist.Items.Count > 0) comboBox_programlist.SelectedIndex = origin_pro_no;
                }

                dataGridView_pro_list.ResumeLayout();
            }
            catch (System.Exception ex)
            {

            }
        }

        private void button_switch_Click(object sender, EventArgs e)
        {


            int current_pro_no = Convert.ToInt32(Convert.ToInt16(comboBox_programlist.Text.Substring(2, 3)));

            if (GlobalVariables.global_input_varible.program_no != current_pro_no)
            {
                CancleOperate = false;

                GlobalVariables.global_input_varible.program_no = Convert.ToInt32(Convert.ToInt16(comboBox_programlist.Text.Substring(2, 3)));
                GlobalVariables.global_input_varible.program_name = "PM" + GlobalVariables.global_input_varible.program_no;
                GlobalVariables.global_input_varible.program_path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\" + GlobalVariables.global_input_varible.camera_name + "\\" + GlobalVariables.global_input_varible.regedit_name + "\\";

                //保存当前程序号
                if (GlobalVariables.global_input_varible.program_exist) fileoperate.SavePro(GlobalVariables.global_input_varible.program_no);

                this.Close();
            }
            else MessageBox.Show("请选择其他程序!");
        }

        private void textBox_pro_key_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int index = 0;
                int dataGrid_index = 0;
                List<string> find_index = new List<string>();

                dataGridView_pro_list.SuspendLayout();
                dataGridView_pro_list.Rows.Clear();

                if (textBox_pro_key.Text.Length > 0)
                {

                    find_index = ProgramName_list.FindAll(delegate (string s) { return s.Contains(textBox_pro_key.Text); });

                    for (int i = 0; i < find_index.Count; i++)
                    {
                        //开始加载到列表中去
                        index = ProgramName_list.IndexOf(find_index[i]);
                        if (index != -1)
                        {
                            dataGrid_index = dataGridView_pro_list.Rows.Add();
                            dataGridView_pro_list.Rows[dataGrid_index].Cells[0].Value = ProgramNO_list[index];
                            dataGridView_pro_list.Rows[dataGrid_index].Cells[1].Value = ProgramName_list[index];
                        }
                    }

                    switch_current_pro();

                }
                else
                {
                    for (int i = 0; i < ProgramName_list.Count; i++)
                    {

                        dataGrid_index = dataGridView_pro_list.Rows.Add();
                        dataGridView_pro_list.Rows[dataGrid_index].Cells[0].Value = ProgramNO_list[i];
                        dataGridView_pro_list.Rows[dataGrid_index].Cells[1].Value = ProgramName_list[i];

                    }

                    switch_current_pro();
                }

                dataGridView_pro_list.ResumeLayout();
            }
            catch (Exception)
            {


            }
        }

        private void dataGridView_pro_list_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                switch_current_pro();

            }
            catch (Exception)
            {

            }
        }

        private void switch_current_pro()
        {
            try
            {
                int find_index = dataGridView_pro_list.SelectedRows[0].Index;
                int index = ProgramNO_list.IndexOf(dataGridView_pro_list.Rows[find_index].Cells[0].Value.ToString());
                comboBox_programlist.SelectedIndex = index;

            }
            catch (Exception)
            {

            }
        }
    }
}
