using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace vision.View
{
    public partial class Form_offset : Form
    {
        FileOperate FileOP = new FileOperate();

        public Form_offset()
        {
            InitializeComponent();
        }

        private void Form_offset_Load(object sender, EventArgs e)
        {
            //读取参数信息
            read_table_data(GlobalVariables.global_input_varible.camera);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                save_table_data(GlobalVariables.global_input_varible.camera);

            }
            catch (Exception)
            {

            }
        }

        private void save_table_data(int camera)
        {
            try
            {
                string cam_name = "CAM" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\configure\\" + GlobalVariables.global_input_varible.program_name + "\\" + cam_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("Configure");

                for (int i = 0; i < dataGridView1.RowCount; i++)
                {
                    XElement root_xel_row = new XElement("row" + (i + 1).ToString());

                    for (int j = 0; j < dataGridView1.ColumnCount; j++)
                    {
                        XElement column_data = new XElement("column" + (j + 1).ToString(), dataGridView1.Rows[i].Cells[j].Value);

                        root_xel_row.Add(column_data);
                    }
                    root_xel.Add(root_xel_row);
                }

                XDoc.Add(root_xel);

                string FileName = "accurate_offset.xml";
                XDoc.Save(FilePath + FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void read_table_data(int camera)
        {
            try
            {
                int row_count = 0;
                int column_count = 0;
                double _data = 0;
                double[] data = new double[5];

                string cam_name = "CAM" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\configure\\" + GlobalVariables.global_input_varible.program_name + "\\" + cam_name + "\\";
                string FileName = "accurate_offset.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    XElement root_xele = xDoc.Root;

                    row_count = root_xele.Elements().Count();
                    for (int i = 0; i < row_count-1; i++)
                    {
                        var node_row = root_xele.Descendants("row" + (i + 1).ToString());
                        var node_column = node_row.FirstOrDefault();  //获取子项目

                        if (node_column != null)
                        {
                            column_count = node_column.Elements().Count();
                            data = new double[column_count];
                            for (int j = 0; j < column_count; j++)
                            {
                                _data = 0;
                                if (node_row.FirstOrDefault().Element("column" + (j + 1).ToString()) != null) _data = Convert.ToDouble(node_row.FirstOrDefault().Element("column" + (j + 1).ToString()).Value);
                                data[j] = _data;
                            }

                            dataGridView1.Rows.Add(data[0], data[1], data[2],data[3]);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
