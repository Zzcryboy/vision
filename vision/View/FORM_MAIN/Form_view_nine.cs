using Microsoft.Win32;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using vision.Data;
using vision.Service;
using static NPOI.SS.Formula.Functions.Countif;

namespace vision.View.FORM_MAIN
{
    public partial class Form_view_nine : Form
    {
        Form1 ParentFrom = null;
        bool[] cam_state = new bool[10];
        bool[] b_list_updata = new bool[10];

        object ball = new object();

        public Form_view_nine(Form1 ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;

            this.ParentFrom.send_manual_trigger_event += new SendEvenHandle_manual_trigger(manual_trigger);
            auto_run.GetInstance.send_updata_interface_event += new auto_run.SendEvenHandle_updata_interface(updata_interface);   //更新数据

            label_state.ForeColor = Color.FromArgb(0, 255, 0);
            label_state.Text = "OK";
            label_state2.ForeColor = Color.FromArgb(0, 255, 0);
            label_state2.Text = "OK";
            label_state3.ForeColor = Color.FromArgb(0, 255, 0);
            label_state3.Text = "OK";
            label_state4.ForeColor = Color.FromArgb(0, 255, 0);
            label_state4.Text = "OK";
            label_state5.ForeColor = Color.FromArgb(0, 255, 0);
            label_state5.Text = "OK";
            label_state6.ForeColor = Color.FromArgb(0, 255, 0);
            label_state6.Text = "OK";
            label_state7.ForeColor = Color.FromArgb(0, 255, 0);
            label_state7.Text = "OK";
            label_state8.ForeColor = Color.FromArgb(0, 255, 0);
            label_state8.Text = "OK";
            label_state9.ForeColor = Color.FromArgb(0, 255, 0);
            label_state9.Text = "OK";
        }

        private void Form_view_nine_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < Memery_Operate.define_regedit_no; i++)
            {
                auto_run.GetInstance.run_window[0, i] = hWindowControl_run.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[1, i] = hWindowControl_run2.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[2, i] = hWindowControl_run3.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[3, i] = hWindowControl_run4.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[4, i] = hWindowControl_run5.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[5, i] = hWindowControl_run6.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[6, i] = hWindowControl_run7.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[7, i] = hWindowControl_run8.hWindowControl.HalconWindow;
                auto_run.GetInstance.run_window[8, i] = hWindowControl_run9.hWindowControl.HalconWindow;

                auto_run.GetInstance.hwindow_handle[0, i] = hWindowControl_run;
                auto_run.GetInstance.hwindow_handle[1, i] = hWindowControl_run2;
                auto_run.GetInstance.hwindow_handle[2, i] = hWindowControl_run3;
                auto_run.GetInstance.hwindow_handle[3, i] = hWindowControl_run4;
                auto_run.GetInstance.hwindow_handle[4, i] = hWindowControl_run5;
                auto_run.GetInstance.hwindow_handle[5, i] = hWindowControl_run6;
                auto_run.GetInstance.hwindow_handle[6, i] = hWindowControl_run7;
                auto_run.GetInstance.hwindow_handle[7, i] = hWindowControl_run8;
                auto_run.GetInstance.hwindow_handle[8, i] = hWindowControl_run9;
            }
        }

        private void manual_trigger(bool is_new_img, int canera, int in_regedit, bool b_single_test)
        {
            int regedit, img_memery;
            regedit = img_memery = 0;

            /*if (canera == 0)
            {
                regedit = comboBox_run_regedit1.SelectedIndex;
                img_memery = comboBox_img_list_run1.SelectedIndex;
            }
            else if (canera == 1)
            {
                regedit = comboBox_run_regedit2.SelectedIndex;
                img_memery = comboBox_img_list_run2.SelectedIndex;
            }
            else if (canera == 2)
            {
                regedit = comboBox_run_regedit3.SelectedIndex;
                img_memery = comboBox_img_list_run3.SelectedIndex;
            }
            else if (canera == 3)
            {
                regedit = comboBox_run_regedit4.SelectedIndex;
                img_memery = comboBox_img_list_run4.SelectedIndex;
            }
            else if (canera == 4)
            {
                regedit = comboBox_run_regedit5.SelectedIndex;
                img_memery = comboBox_img_list_run5.SelectedIndex;
            }
            else if (canera == 5)
            {
                regedit = comboBox_run_regedit6.SelectedIndex;
                img_memery = comboBox_img_list_run6.SelectedIndex;
            }*/

            auto_run.GetInstance.excute_trigger(common_memory.GetInstance.run_img[canera][regedit], auto_run.GetInstance.run_window[canera, regedit], is_new_img, canera, regedit, img_memery, ref auto_run.GetInstance.listView_run[canera], false);

            if (!b_single_test) b_list_updata[canera] = true;

            updata_interface(8, auto_run.GetInstance.cam_state[canera], auto_run.GetInstance.listView_run[canera], canera, regedit);

        }

        private void updata_interface(int view_layout, bool excute_results, ListViewNF list_view, int camera, int regedit)
        {
            if (view_layout != 8) return;

            switch (camera)
            {
                case 0:
                    {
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
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run1.SelectedIndex)
                        {
                            comboBox_img_list_run1.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam1.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[0].total_count.ToString();
                            label_ok_cam1.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[0].ok_count.ToString();
                            label_ng_cam1.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[0].ng_count.ToString();
                            label_ok_yield_cam1.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[0].ok_yield.ToString("0.00") + "%";
                        }*/



                        break;
                    }
                case 1:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state2.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state2.Text = "OK";

                        }
                        else
                        {
                            label_state2.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state2.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run2.SelectedIndex)
                        {
                            comboBox_img_list_run2.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam2.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[1].total_count.ToString();
                            label_ok_cam2.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[1].ok_count.ToString();
                            label_ng_cam2.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[1].ng_count.ToString();
                            label_ok_yield_cam2.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[1].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                case 2:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state3.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state3.Text = "OK";

                        }
                        else
                        {
                            label_state3.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state3.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run3.SelectedIndex)
                        {
                            comboBox_img_list_run3.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam3.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[2].total_count.ToString();
                            label_ok_cam3.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[2].ok_count.ToString();
                            label_ng_cam3.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[2].ng_count.ToString();
                            label_ok_yield_cam3.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[2].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                case 3:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state4.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state4.Text = "OK";

                        }
                        else
                        {
                            label_state4.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state4.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run4.SelectedIndex)
                        {
                            comboBox_img_list_run4.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam4.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[3].total_count.ToString();
                            label_ok_cam4.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[3].ok_count.ToString();
                            label_ng_cam4.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[3].ng_count.ToString();
                            label_ok_yield_cam4.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[3].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                case 4:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state5.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state5.Text = "OK";

                        }
                        else
                        {
                            label_state5.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state5.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run5.SelectedIndex)
                        {
                            comboBox_img_list_run5.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam5.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[4].total_count.ToString();
                            label_ok_cam5.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[4].ok_count.ToString();
                            label_ng_cam5.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[4].ng_count.ToString();
                            label_ok_yield_cam5.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[4].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                case 5:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state6.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state6.Text = "OK";

                        }
                        else
                        {
                            label_state6.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state6.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run6.SelectedIndex)
                        {
                            comboBox_img_list_run6.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam6.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[5].total_count.ToString();
                            label_ok_cam6.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_count.ToString();
                            label_ng_cam6.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[5].ng_count.ToString();
                            label_ok_yield_cam6.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                case 6:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state7.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state7.Text = "OK";

                        }
                        else
                        {
                            label_state7.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state7.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run6.SelectedIndex)
                        {
                            comboBox_img_list_run6.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam6.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[5].total_count.ToString();
                            label_ok_cam6.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_count.ToString();
                            label_ng_cam6.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[5].ng_count.ToString();
                            label_ok_yield_cam6.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                case 7:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state8.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state8.Text = "OK";

                        }
                        else
                        {
                            label_state8.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state8.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run6.SelectedIndex)
                        {
                            comboBox_img_list_run6.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam6.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[5].total_count.ToString();
                            label_ok_cam6.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_count.ToString();
                            label_ng_cam6.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[5].ng_count.ToString();
                            label_ok_yield_cam6.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                case 8:
                    {
                        //显示OK,NG
                        if (excute_results)
                        {
                            label_state9.ForeColor = Color.FromArgb(0, 255, 0);
                            label_state9.Text = "OK";

                        }
                        else
                        {
                            label_state9.ForeColor = Color.FromArgb(255, 0, 0);
                            label_state9.Text = "NG";
                        }

                        //检查图片内存显示匹配
                        /*if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run6.SelectedIndex)
                        {
                            comboBox_img_list_run6.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                        }

                        if (SystemConfigure.GetInstance.SysConfigurePara.display_count == 1)
                        {
                            label_total_cam6.Text = "Total:" + CapacityData.GetInstance.capacity_statistical_data[5].total_count.ToString();
                            label_ok_cam6.Text = "OK:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_count.ToString();
                            label_ng_cam6.Text = "NG:" + CapacityData.GetInstance.capacity_statistical_data[5].ng_count.ToString();
                            label_ok_yield_cam6.Text = "Precent:" + CapacityData.GetInstance.capacity_statistical_data[5].ok_yield.ToString("0.00") + "%";
                        }*/

                        break;
                    }
                default: break;
            }

            lock (ball)
            {
                //显示检测数据
                //listView_data.BeginUpdate();
                //listView_data.Items.Clear();

                //foreach (ListViewItem item in list_view.Items) { listView_data.Items.Add((ListViewItem)item.Clone()); }

                //listView_data.EndUpdate();


            }


        }

        private void 查看效果ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manual_trigger(false, 0, 0, true);
        }

        private void 另存为ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                common_memory.GetInstance.save_as(0, saveFileDialog1);
            }
            catch (Exception)
            {


            }
        }

        private void 载入图片ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (common_memory.GetInstance.load_img_file(0, 0, false)) manual_trigger(false, 0, 0, true);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            hWindowControl_run.clear_all_object();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            hWindowControl_run2.clear_all_object();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.save_as(1, saveFileDialog1);
        }

        private void toolStripMenuItem29_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.save_as(7, saveFileDialog1);
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.save_as(2, saveFileDialog1);
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.save_as(3, saveFileDialog1);
        }

        private void contextMenuStrip5_Opening(object sender, CancelEventArgs e)
        {
            common_memory.GetInstance.save_as(4, saveFileDialog1);
        }

        private void toolStripMenuItem21_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.save_as(5, saveFileDialog1);
        }

        private void contextMenuStrip6_Opening(object sender, CancelEventArgs e)
        {
            common_memory.GetInstance.save_as(6, saveFileDialog1);
        }

        private void contextMenuStrip7_Opening(object sender, CancelEventArgs e)
        {
            common_memory.GetInstance.save_as(7, saveFileDialog1);
        }

        private void contextMenuStrip8_Opening(object sender, CancelEventArgs e)
        {

        }

        private void toolStripMenuItem25_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.save_as(6, saveFileDialog1);
        }

        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.save_as(4, saveFileDialog1);
        }
    }
}
