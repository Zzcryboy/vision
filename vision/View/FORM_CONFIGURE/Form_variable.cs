using System;
using System.Windows.Forms;

namespace vision
{
    public partial class Form_variable : Form
    {
        //事件处理
        public event EventHandler view_display;

        public struct calaulate_out_data
        {
            public string parent_node;       //模式
            public int data_mode;            //0:POINT  1:LINE   2:TOTAL
            public int win_no;               //窗口号
            public int p_serial_number;      //选择是同一个窗口中的第N个点坐标
            public string parent_out_data;   //
        };

        public int cam_select, regedit_select;

        public bool cancale_mode = true;

        public calaulate_out_data out_Data;

        public Form_variable()
        {
            InitializeComponent();
        }

        private void Form_variable_Load(object sender, EventArgs e)
        {
            //加载工具坐标直线信息
            //Calculate_Measure.GetInstance.load_calculate_data(GlobalVariables.global_input_varible.camera, GlobalVariables.global_input_varible.regedit, treeView_variable);

            Calculate_Measure.GetInstance.load_calculate_data(cam_select, regedit_select, treeView_variable);

        }

        private void button_sure_Click(object sender, EventArgs e)
        {
            try
            {
                int index = 0;
                string node_string, s_data;
                string mode = "";
                s_data = "";
                int cursel = -1;

                if (treeView_variable.SelectedNode.Text != "")
                {
                    if (treeView_variable.SelectedNode.Parent != null)
                    {

                        s_data = treeView_variable.SelectedNode.Text;
                        node_string = treeView_variable.SelectedNode.Parent.Text;

                        out_Data.parent_node = treeView_variable.SelectedNode.Parent.Parent.Text;

                        index = node_string.IndexOf("窗口");

                        mode = node_string.Substring(0, index - 1);

                        if (mode == "POINT") out_Data.data_mode = 0;
                        else out_Data.data_mode = 1;

                        out_Data.win_no = Convert.ToInt16(node_string.Substring(index + 2, node_string.Length - index - 2));
                        out_Data.p_serial_number = treeView_variable.SelectedNode.Parent.Nodes.IndexOf(treeView_variable.SelectedNode);
                        out_Data.parent_out_data = "";
                        if (s_data.Length > 1)
                        {
                            cursel = s_data.IndexOf("字符=");
                            if (cursel != -1)
                            {
                                out_Data.parent_out_data = s_data.Substring(cursel + 3, s_data.Length - cursel - 4);
                            }
                        }

                        cancale_mode = false;

                        this.Close();
                    }

                }
            }
            catch (System.Exception ex)
            {

            }
        }
        private void treeView_variable_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (treeView_variable.SelectedNode.Text == "") return;
                if (treeView_variable.SelectedNode.Parent == null) return;

                //发送消息，直接执行到对应设定参数那边
                if (view_display == null || treeView_variable.SelectedNode.Parent.Parent == null) return;

                int index = 0;
                string node_string;
                string mode = "";

                //变量赋值
                node_string = treeView_variable.SelectedNode.Parent.Text;
                out_Data.parent_node = treeView_variable.SelectedNode.Parent.Parent.Text;

                index = node_string.IndexOf("窗口");
                mode = node_string.Substring(0, index - 1);

                if (mode == "POINT") out_Data.data_mode = 0;
                else out_Data.data_mode = 1;

                out_Data.win_no = Convert.ToInt16(node_string.Substring(index + 2, node_string.Length - index - 2));
                out_Data.p_serial_number = treeView_variable.SelectedNode.Parent.Nodes.IndexOf(treeView_variable.SelectedNode);

             

                view_display(this, e);

            }
            catch (System.Exception ex)
            {

            }
        }
    }
}
