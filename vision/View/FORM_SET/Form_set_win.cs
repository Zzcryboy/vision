using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using vision.Data;

namespace vision
{
    public partial class Form_set_win : Form
    {

        Form1 ParentFrom = null;

        int img_memery, camera, regedit;
        bool b_mouse_press;

        public Form_set_win(Form1 ParentFrom)
        {
            InitializeComponent();

            this.ParentFrom = ParentFrom;
            this.ParentFrom.send_draw_roi_event += new SendEvenHandle_draw_roi(draw_roi);

            common_memory.GetInstance.HWindow_port = hWindowControl_set;
            common_memory.GetInstance.SettingWindow = hWindowControl_set.HWindowHalconID;
            hWindowControl_set.show_img_coordinate();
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

                if (!is_mask) CameraOperate.GetInstance.DrawROI(shape, common_memory.GetInstance.template_img[img_memery], common_memory.GetInstance.SettingWindow, true, is_mask);
                else CameraOperate.GetInstance.DrawMaskROI(shape, common_memory.GetInstance.template_img[img_memery], common_memory.GetInstance.SettingWindow, true);

                hWindowControl_set.DrawModel = false;

            }
            catch (Exception)
            {

            }
        }
    }
}
