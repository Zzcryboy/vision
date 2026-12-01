using System;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using vision.Data;
using vision.Service;
using vision.View.FORM_SET;

namespace vision.View.FORM_MAIN
{
    public partial class Form_view_eight : Form
    {

        Form1 ParentFrom = null;
        Form_io_monitor sub_io_monitor_view;
        Form_ethernet_monitor sub_ethernet_monitor_view;
        Form_rs232_monitor sub_rs232_monitor_view;

        bool[] b_list_updata = new bool[4];
        object ball = new object();

        int win_index_cam, win_index_regedit;

        public Form_view_eight(Form1 ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;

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

            this.ParentFrom.send_manual_trigger_event += new SendEvenHandle_manual_trigger(manual_trigger);
            auto_run.GetInstance.send_updata_interface_event += new auto_run.SendEvenHandle_updata_interface(updata_interface);   //更新数据
        }

        private void Form_view_eight_Load(object sender, EventArgs e)
        {
            auto_run.GetInstance.run_window[0, 0] = hWindowControl_run1_1.hWindowControl.HalconWindow;
            auto_run.GetInstance.run_window[0, 1] = hWindowControl_run1_2.hWindowControl.HalconWindow;
            auto_run.GetInstance.run_window[0, 2] = hWindowControl_run1_3.hWindowControl.HalconWindow;
            auto_run.GetInstance.run_window[0, 3] = hWindowControl_run1_4.hWindowControl.HalconWindow;
            auto_run.GetInstance.run_window[1, 0] = hWindowControl_run2_1.hWindowControl.HalconWindow;
            auto_run.GetInstance.run_window[1, 1] = hWindowControl_run2_2.hWindowControl.HalconWindow;
            auto_run.GetInstance.run_window[1, 2] = hWindowControl_run2_3.hWindowControl.HalconWindow;
            auto_run.GetInstance.run_window[1, 3] = hWindowControl_run2_4.hWindowControl.HalconWindow;

            auto_run.GetInstance.hwindow_handle[0, 0] = hWindowControl_run1_1;
            auto_run.GetInstance.hwindow_handle[0, 1] = hWindowControl_run1_2;
            auto_run.GetInstance.hwindow_handle[0, 2] = hWindowControl_run1_3;
            auto_run.GetInstance.hwindow_handle[0, 3] = hWindowControl_run1_4;
            auto_run.GetInstance.hwindow_handle[1, 0] = hWindowControl_run2_1;
            auto_run.GetInstance.hwindow_handle[1, 1] = hWindowControl_run2_2;
            auto_run.GetInstance.hwindow_handle[1, 2] = hWindowControl_run2_3;
            auto_run.GetInstance.hwindow_handle[1, 3] = hWindowControl_run2_4;

            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_1, 0, 0);
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_2, 0, 0);
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_3, 0, 0);
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_4, 0, 0);
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_1, 0, 0);
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_2, 0, 0);
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_3, 0, 0);
            Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_4, 0, 0);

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
            if (IOperate.GetInstance.io_parameter[0].ethernet_apply == 1)
            {
                panel_monitor.Controls.Clear();
                panel_monitor.Controls.Add(sub_ethernet_monitor_view);//将子窗体载入panel
                sub_ethernet_monitor_view.Show();
            }

            win_index_cam = win_index_regedit = 0;

            timer1.Interval = 1;
            timer1.Start();
        }

        private void manual_trigger(bool is_new_img, int camera, int regedit, bool b_single_test)
        {
            int img_memery;
            img_memery = 0;

            if (camera == 0)
            {
                if (regedit == 0) img_memery = comboBox_img_list_run1_1.SelectedIndex;
                else if (regedit == 1) img_memery = comboBox_img_list_run1_2.SelectedIndex;
                else if (regedit == 2) img_memery = comboBox_img_list_run1_3.SelectedIndex;
                else if (regedit == 3) img_memery = comboBox_img_list_run1_4.SelectedIndex;
            }
            else if (camera == 1)
            {
                if (regedit == 0) img_memery = comboBox_img_list_run2_1.SelectedIndex;
                else if (regedit == 1) img_memery = comboBox_img_list_run2_2.SelectedIndex;
                else if (regedit == 2) img_memery = comboBox_img_list_run2_3.SelectedIndex;
                else if (regedit == 3) img_memery = comboBox_img_list_run2_4.SelectedIndex;
            }

            auto_run.GetInstance.excute_trigger(common_memory.GetInstance.run_img[camera][regedit], auto_run.GetInstance.run_window[camera, regedit], is_new_img, camera, regedit, img_memery, ref auto_run.GetInstance.listView_run[camera], false);

            if (!b_single_test) b_list_updata[camera] = true;

            updata_interface(3, auto_run.GetInstance.cam_state[camera], auto_run.GetInstance.listView_run[camera], camera, regedit);

        }

        private void updata_interface(int view_layout, bool excute_results, ListViewNF list_view, int camera, int regedit)
        {
            if (view_layout != 7) return;

            switch (camera)
            {
                case 0:
                    {
                        switch (regedit)
                        {
                            case 0:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run1_1.SelectedIndex)
                                    {
                                        comboBox_img_list_run1_1.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }

                                 
                                    break;
                                }
                            case 1:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run1_2.SelectedIndex)
                                    {
                                        comboBox_img_list_run1_2.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }


                                    break;
                                }
                            case 2:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run1_3.SelectedIndex)
                                    {
                                        comboBox_img_list_run1_3.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }

                                 
                                    break;
                                }
                            case 3:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run1_4.SelectedIndex)
                                    {
                                        comboBox_img_list_run1_4.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }

                                 
                                    break;
                                }
                            default: break;
                        }

                        break;
                    }
                case 1:
                    {

                        switch (regedit)
                        {
                            case 0:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run2_1.SelectedIndex)
                                    {
                                        comboBox_img_list_run2_1.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }

                               
                                    break;
                                }
                            case 1:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run2_2.SelectedIndex)
                                    {
                                        comboBox_img_list_run2_2.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }

                                    break;
                                }
                            case 2:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run2_3.SelectedIndex)
                                    {
                                        comboBox_img_list_run2_3.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }

                                

                                    break;
                                }
                            case 3:
                                {
                                    if (auto_run.GetInstance.img_memery_display[camera] != comboBox_img_list_run2_4.SelectedIndex)
                                    {
                                        comboBox_img_list_run2_4.SelectedIndex = auto_run.GetInstance.img_memery_display[camera];
                                    }

                              

                                    break;
                                }
                            default: break;
                        }
                        break;
                    }
                case 2:
                    {

                        break;
                    }
                case 3:
                    {
                        break;
                    }
                default: break;
            }



        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (common_memory.GetInstance.b_updata_run_list)
            {
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_1, 0, 0);
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_2, 0, 1);
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_3, 0, 2);
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run1_4, 0, 3);
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_1, 1, 0);
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_2, 1, 1);
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_3, 1, 2);
                Pretreatment_Measure.GetInstance.load_memery_list(ref comboBox_img_list_run2_4, 1, 3);

                //显示预处理
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run1_1, 0);
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run1_2, 1);
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run1_3, 2);
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run1_4, 3);
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run2_1, 0);
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run2_2, 1);
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run2_3, 2);
                auto_run.GetInstance.check_img_display_memery(ref comboBox_img_list_run2_4, 3);

                common_memory.GetInstance.b_updata_run_list = false;
            }

            //更新数据
            if (auto_run.GetInstance.b_updata_data)
            {
            
                auto_run.GetInstance.b_updata_data = false;
            }


            if (hWindowControl_run1_1.b_win_rect)
            {
                win_index_cam = 0;
                win_index_regedit = 0;
            }
            if (hWindowControl_run1_2.b_win_rect)
            {

                win_index_cam = 0;
                win_index_regedit = 1;
            }
            if (hWindowControl_run1_3.b_win_rect)
            {

                win_index_cam = 0;
                win_index_regedit = 2;
            }
            if (hWindowControl_run1_4.b_win_rect)
            {

                win_index_cam = 0;
                win_index_regedit = 3;
            }
            if (hWindowControl_run2_1.b_win_rect)
            {
                win_index_cam = 1;
                win_index_regedit = 0;
            }
            if (hWindowControl_run2_2.b_win_rect)
            {
                win_index_cam = 1;
                win_index_regedit = 1;
            }
            if (hWindowControl_run2_3.b_win_rect)
            {
                win_index_cam = 1;
                win_index_regedit = 2;
            }
            if (hWindowControl_run2_4.b_win_rect)
            {
                win_index_cam = 1;
                win_index_regedit = 3;
            }
        }

        private void comboBox_img_list_run1_1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[0] = comboBox_img_list_run1_1.SelectedIndex;
        }

        private void comboBox_img_list_run1_2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[0] = comboBox_img_list_run1_2.SelectedIndex;
        }

        private void comboBox_img_list_run1_3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[0] = comboBox_img_list_run1_3.SelectedIndex;
        }

        private void comboBox_img_list_run1_4_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[0] = comboBox_img_list_run1_4.SelectedIndex;
        }

        private void comboBox_img_list_run2_1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[1] = comboBox_img_list_run2_1.SelectedIndex;
        }

        private void comboBox_img_list_run2_2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[1] = comboBox_img_list_run2_2.SelectedIndex;
        }

        private void comboBox_img_list_run2_3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[1] = comboBox_img_list_run2_3.SelectedIndex;
        }

        private void comboBox_img_list_run2_4_SelectionChangeCommitted(object sender, EventArgs e)
        {
            auto_run.GetInstance.img_memery_display[1] = comboBox_img_list_run2_4.SelectedIndex;
        }

        private void hWindowControl_run1_1_MouseEnter_1(object sender, EventArgs e)
        {
            win_index_cam = 0;
            win_index_regedit = 0;
        }

        private void hWindowControl_run1_2_MouseEnter(object sender, EventArgs e)
        {
            win_index_cam = 0;
            win_index_regedit = 1;
        }

        private void hWindowControl_run1_3_MouseEnter(object sender, EventArgs e)
        {
            win_index_cam = 0;
            win_index_regedit = 2;
        }

        private void hWindowControl_run1_4_MouseEnter(object sender, EventArgs e)
        {
            win_index_cam = 0;
            win_index_regedit = 3;
        }

        private void hWindowControl_run2_1_MouseEnter(object sender, EventArgs e)
        {
            win_index_cam = 1;
            win_index_regedit = 0;
        }

        private void hWindowControl_run2_2_MouseEnter(object sender, EventArgs e)
        {
            win_index_cam = 1;
            win_index_regedit = 1;
        }

        private void hWindowControl_run2_3_MouseEnter(object sender, EventArgs e)
        {
            win_index_cam = 1;
            win_index_regedit = 2;
        }

        private void hWindowControl_run2_4_MouseEnter(object sender, EventArgs e)
        {
            win_index_cam = 1;
            win_index_regedit = 3;
        }

        private void 查看效果ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manual_trigger(false, win_index_cam, win_index_regedit, true);
        }

        private void 载入图片ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (common_memory.GetInstance.load_img_file(win_index_cam, win_index_regedit, false)) manual_trigger(false, win_index_cam, win_index_regedit, true);
        }

        private void label646_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            switch (win_index_cam)
            {
                case 0:
                    {
                        if (win_index_regedit == 0) hWindowControl_run1_1.clear_all_object();
                        if (win_index_regedit == 1) hWindowControl_run1_2.clear_all_object();
                        if (win_index_regedit == 2) hWindowControl_run1_3.clear_all_object();
                        if (win_index_regedit == 3) hWindowControl_run1_4.clear_all_object();

                        break;
                    }
                case 1:
                    {
                        if (win_index_regedit == 0) hWindowControl_run2_1.clear_all_object();
                        if (win_index_regedit == 1) hWindowControl_run2_2.clear_all_object();
                        if (win_index_regedit == 2) hWindowControl_run2_3.clear_all_object();
                        if (win_index_regedit == 3) hWindowControl_run2_4.clear_all_object();

                        break;
                    }
                default: break;
            }

        }
    }
}
