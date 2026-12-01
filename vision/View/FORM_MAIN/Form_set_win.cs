using HalconDotNet;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using vision.Data;
using vision.Service;

namespace vision
{
    public partial class Form_set_win : Form
    {

        Form_set ParentFrom = null;
        FileOperate fileoperate = new FileOperate();
        ListViewNF listView_run = new ListViewNF();


        int img_memery, camera, regedit;
   
        public Form_set_win(Form_set ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_draw_roi_event += new SendEvenHandle_draw_roi(draw_roi);

            common_memory.GetInstance.HWindow_port = hWindowControl_set;
            common_memory.GetInstance.SettingWindow = hWindowControl_set.hWindowControl.HalconWindow;
            hWindowControl_set.show_img_coordinate();

            hWindowControl_set.DrawModel = false;

            //初始化ROI信息
            ROI_Control.GetInstance.init_roi(hWindowControl_set);
        }

        private void 另存为ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.InitialDirectory = @"D:\";
                saveFileDialog1.Filter = "图片文件(*.bmp) |图片文件(*.jpeg)| 所有文件(*.*) | *.*";
                saveFileDialog1.FileName = Data_Operate.GetInstance.get_time_bmp();

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    CameraOperate.GetInstance.image_save_as(common_memory.GetInstance.template_img[0], saveFileDialog1.FileName);
                }
            }
            catch (Exception)
            {

            }
        }

        private void button_load_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> ImageFile = new List<string>();

                // 设置当前选择的路径
                //folderBrowserDialog.SelectedPath = "D:\\图片记录\\相机1\\";

                // 允许在对话框中包括一个新建目录的按钮
                folderBrowserDialog.ShowNewFolderButton = false;

                // 设置对话框的说明信息
                folderBrowserDialog.Description = "请选择输出目录";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    //筛选文件名加载到列表中去
                    fileoperate.SearchFile_Image(folderBrowserDialog.SelectedPath, ref ImageFile);

                    comboBox_img_list.Items.Clear();
                    for (int i = 0; i < ImageFile.Count; i++) comboBox_img_list.Items.Add(ImageFile[i]);
                    if (ImageFile.Count > 0) comboBox_img_list.SelectedIndex = 0;
                }
            }
            catch (System.Exception ex)
            {
                UIMessageBox.ShowError(ex.Message);
            }
        }

        private void button_previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_img_list.Items.Count == 0) return;

                if (comboBox_img_list.SelectedIndex != 0) comboBox_img_list.SelectedIndex = comboBox_img_list.SelectedIndex - 1;

                common_memory.GetInstance.load_img_file(camera, regedit, comboBox_img_list.Text);

                display_img();
            }
            catch (Exception)
            {

            }
        }

        private void button_next_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_img_list.Items.Count == 0) return;

                if (comboBox_img_list.SelectedIndex != comboBox_img_list.Items.Count - 1) comboBox_img_list.SelectedIndex = comboBox_img_list.SelectedIndex + 1;

                common_memory.GetInstance.load_img_file(camera, regedit, comboBox_img_list.Text);

                display_img();
            }
            catch (Exception)
            {

            }
        }

        private void draw_roi(int tool_code, int shape, bool is_mask)
        {
            try
            {
                camera = GlobalVariables.global_input_varible.camera;
                regedit = GlobalVariables.global_input_varible.regedit;
                img_memery = GlobalVariables.global_input_varible.img_memery;

                hWindowControl_set.DrawModel = true;
                hWindowControl_set.ContextMenuStrip = null;
                CameraOperate.GetInstance.DrawROI(shape, common_memory.GetInstance.template_img[img_memery], common_memory.GetInstance.SettingWindow, true, is_mask);

                hWindowControl_set.DrawModel = false;
                hWindowControl_set.ContextMenuStrip = contextMenuStrip_view;


            }
            catch (Exception)
            {

            }
        }

        private void comboBox_img_list_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                common_memory.GetInstance.load_img_file(camera, regedit, comboBox_img_list.Text);

                display_img();
            }
            catch (Exception)
            {

            }
        }

        private void 载入图片ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            common_memory.GetInstance.load_img_file(camera, regedit, true);

            display_img();

        }

        private void display_img()
        {
            try
            {
                HOperatorSet.SetWindowParam(common_memory.GetInstance.SettingWindow, "flush", "true");  //close display
                HOperatorSet.ClearWindow(common_memory.GetInstance.SettingWindow);
                hWindowControl_set.var_add_image(common_memory.GetInstance.template_img[0]);
                HOperatorSet.DispObj(common_memory.GetInstance.template_img[0], common_memory.GetInstance.SettingWindow);

                manual_trigger(false,camera,regedit,false);
            }
            catch (Exception)
            {


            }
        }

        private void manual_trigger(bool is_new_img, int canera, int in_regedit, bool b_single_test)
        {
            camera = GlobalVariables.global_input_varible.camera;
            regedit = GlobalVariables.global_input_varible.regedit;
            img_memery = GlobalVariables.global_input_varible.img_memery;

            auto_run.GetInstance.excute_trigger(common_memory.GetInstance.template_img, common_memory.GetInstance.SettingWindow, is_new_img, canera, regedit, img_memery, ref listView_run, false);

        }
    }
}
