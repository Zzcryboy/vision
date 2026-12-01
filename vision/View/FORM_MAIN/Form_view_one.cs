using Bp.LogHelper;
using HalconDotNet;
using System;
using System.Drawing;
using System.Windows.Forms;
using vision.Data;
using vision.Service;
using vision.View.FORM_SET;

namespace vision.FORM_MAIN
{
    public partial class Form_view_one : Form
    {
        bool updata = true;
        bool[] cam_state = new bool[2];

        Form1 ParentFrom = null;
        Form_io_monitor sub_io_monitor_view;
        Form_ethernet_monitor sub_ethernet_monitor_view;
        Form_rs232_monitor sub_rs232_monitor_view;

        public Form_view_one(Form1 ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_manual_trigger_event += new SendEvenHandle_manual_trigger(manual_trigger);

            auto_run.GetInstance.send_updata_interface_event += new auto_run.SendEvenHandle_updata_interface(updata_interface);   //更新数据

            label_state.ForeColor = Color.FromArgb(0, 255, 0);
            label_state.Text = "OK";

            //加载运行模块界面
            sub_io_monitor_view = new Form_io_monitor();
            sub_io_monitor_view.TopLevel = false;
            sub_io_monitor_view.Parent = panel_monitor;
            panel_monitor.Controls.Add(sub_io_monitor_view);

            sub_ethernet_monitor_view = new Form_ethernet_monitor();
            sub_ethernet_monitor_view.TopLevel = false;
            sub_ethernet_monitor_view.Parent = panel_monitor;
            panel_monitor.Controls.Add(sub_ethernet_monitor_view);

            sub_rs232_monitor_view = new Form_rs232_monitor();
            sub_rs232_monitor_view.TopLevel = false;
            sub_rs232_monitor_view.Parent = panel_monitor;
            panel_monitor.Controls.Add(sub_rs232_monitor_view);

        }

        private void Form_view_one_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < Memery_Operate.define_regedit_no; i++)
            {
                auto_run.GetInstance.run_window[0, i] = hWindowControl_run.hWindowControl.HalconWindow;
                auto_run.GetInstance.hwindow_handle[0, i] = hWindowControl_run;
            }

            for (int i = 1; i <= Memery_Operate.define_regedit_no; i++) comboBox_run_regedit1.Items.Add("触发" + i.ToString());
            comboBox_run_regedit1.SelectedIndex = 0;

            listView_data.FullRowSelect = true;
            listView_data.View = System.Windows.Forms.View.Details;
            listView_data.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView_data.Columns.Add("检测模式", 70, HorizontalAlignment.Left);
            listView_data.Columns.Add("相机号", 50, HorizontalAlignment.Left);
            listView_data.Columns.Add("窗口号", 60, HorizontalAlignment.Left);
            listView_data.Columns.Add("测量数据", 250, HorizontalAlignment.Left);
            listView_data.Columns.Add("状态", 50, HorizontalAlignment.Left);

            if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
            {
                label_total_cam1.Visible = true;
                label_ok_cam1.Visible = true;
                label_ng_cam1.Visible = true;
                label_ok_yield_cam1.Visible = true;

            }
            else
            {
                label_total_cam1.Visible = false;
                label_ok_cam1.Visible = false;
                label_ng_cam1.Visible = false;
                label_ok_yield_cam1.Visible = false;
            }

            timer1.Interval = 100;
            timer1.Start();

            if (IOperate.GetInstance.io_parameter[0].io_apply == 1)
            {
                panel_monitor.Controls.Clear();
                panel_monitor.Controls.Add(sub_io_monitor_view);  //将子窗体载入panel
                sub_io_monitor_view.Show();
            }
            if (IOperate.GetInstance.io_parameter[0].rs232_apply == 1)
            {
                panel_monitor.Controls.Clear();
                panel_monitor.Controls.Add(sub_rs232_monitor_view);//将子窗体载入panel
                sub_rs232_monitor_view.Show();
            }
            if (IOperate.GetInstance.io_parameter[0].ethernet_apply == 1 || IOperate.GetInstance.io_parameter[1].ethernet_apply == 1)
            {
                panel_monitor.Controls.Clear();
                panel_monitor.Controls.Add(sub_ethernet_monitor_view);//将子窗体载入panel
                sub_ethernet_monitor_view.Show();
            }

            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1, 0, 0);
            auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run1, 0);


        }

        private void manual_trigger( bool is_new_img, int canera, int in_regedit, bool b_single_test)
        {
            int regedit = comboBox_run_regedit1.SelectedIndex;
            int img_memery = comboBox_img_list_run1.SelectedIndex;

            auto_run.GetInstance.excute_trigger(common_memory.GetInstance.run_img[canera][regedit], auto_run.GetInstance.run_window[0, regedit], is_new_img, canera, regedit, img_memery, ref listView_data, false);

            if (auto_run.GetInstance.cam_state[canera])
            {
                label_state.ForeColor = Color.FromArgb(0, 255, 0);
                label_state.Text = "OK";
            }
            else
            {
                label_state.ForeColor = Color.FromArgb(255, 0, 0);
                label_state.Text = "NG";

            }

        }

        private void updata_interface(int view_layout, bool excute_results, ListViewNF list_view, int camera, int regedit)
        {
            if (view_layout != 0) return;

            //显示OK,NG
            if (excute_results)
            {
                label_state.ForeColor = Color.FromArgb(0, 255, 0);
                label_state.Text = "OK";
            }
            else
            {
                label_state.ForeColor = Color.FromArgb(255, 0, 0);
                label_state.Text = "NG";
            }

            //检查图片内存显示匹配
            if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run1.SelectedIndex)
            {
                comboBox_img_list_run1.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
            }

            label_total_cam1.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[0].total_count.ToString();
            label_ok_cam1.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[0].ok_count.ToString();
            label_ng_cam1.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[0].ng_count.ToString();
            label_ok_yield_cam1.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[0].ok_yield.ToString("0.00") + "%";

            //显示检测数据
            listView_data.BeginUpdate();
            listView_data.Items.Clear();

            foreach (ListViewItem item in list_view.Items) { listView_data.Items.Add((ListViewItem)item.Clone()); }

            listView_data.EndUpdate();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            hWindowControl_run.clear_all_object();

        }

        private void 查看效果ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int regedit= comboBox_run_regedit1.SelectedIndex;

            manual_trigger(false, 0, regedit, true);
        }

        private void 载入图片ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                int regedit = comboBox_run_regedit1.SelectedIndex;
                if (common_memory.GetInstance.load_img_file(0, regedit, false)) manual_trigger(false, 0, regedit, true);
            }
            catch (Exception)
            {

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (common_memory.GetInstance.b_updata_run_list)
                {
                    Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1, 0, 0);

                    //显示预处理
                    auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run1, 0);
                
                    common_memory.GetInstance.b_updata_run_list = false;
                }

                if (GlobalVariables.b_updata_clear_data)
                {
                    label_total_cam1.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[0].total_count.ToString();
                    label_ok_cam1.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[0].ok_count.ToString();
                    label_ng_cam1.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[0].ng_count.ToString();
                    label_ok_yield_cam1.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[0].ok_yield.ToString("0.00") + "%";

                    GlobalVariables.b_updata_clear_data = false;
                }
            }
            catch (Exception)
            {


            }
        }

        private void comboBox_img_list_run1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[0] = comboBox_img_list_run1.SelectedIndex;

            //保存过滤器选择项目
            auto_run.GetInstance.save_img_memery_display();
        }

        private void comboBox_run_regedit1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1, 0, comboBox_run_regedit1.SelectedIndex);
        }

        //加载日志信息
        public static void AddInfo(string strInfo, ListBox listInfo)
        {
            if (listInfo.InvokeRequired)
            {
                Action<string> fc = (str) =>
                {
                    try
                    {
                        if (listInfo.Items.Count > 500)
                        {
                            listInfo.Items.RemoveAt(0);
                        }
                        listInfo.Items.Add(DateTime.Now.ToString("HH:mm:ss ") + str);
                        listInfo.SelectedIndex = listInfo.Items.Count - 1;
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Error(ex.ToString());
                        //MessageBox.Show(" AddInfo Exception");
                    }

                };
                listInfo.BeginInvoke(fc, strInfo);
            }
            else
            {
                if (listInfo.Items.Count > 50)
                {
                    listInfo.Items.RemoveAt(0);
                }
                listInfo.Items.Add(DateTime.Now.ToString("HH:mm:ss ") + strInfo);
                listInfo.SelectedIndex = listInfo.Items.Count - 1;
            }
        }

    }
}
