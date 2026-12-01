using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vision
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            bool ret = false;
            System.Threading.Mutex m = new System.Threading.Mutex(true, Application.ProductName, out ret);
            if (!ret) { MessageBox.Show("程序已经运行！！", "系统提示！", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                //11.8.2.0: b980977c-3323-4876-b633-c0bef93d75c1
                //授权示例 Authorization example     a717c797-59e3-48de-b6b4-574a4e03dc79
                /*if (!HslCommunication.Authorization.SetAuthorizationCode("b980977c-3323-4876-b633-c0bef93d75c1"))
                {
                    MessageBox.Show("通讯协议库失败！", "ERROR");
                    return;
                }*/

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());

                m.ReleaseMutex();
            }
            catch (Exception ee)
            {
                string strException = string.Format("{0}发生系统异常。\r\n{1}\r\n\r\n\r\n", DateTime.Now, ee.Message);
                File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemException.log"), strException);
                MessageBox.Show("因如下错误导致程序即将中止，请将该错误截图并尽快联系我们，我们会马上更正。谢谢您的支持！\n软件因您而完善...\n\n错误信息：" + ee.Message + "\n错误位置：" + ee.TargetSite, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            string strException = string.Format("{0}发生系统异常。\r\n{1}\r\n\r\n\r\n", DateTime.Now, e.ExceptionObject.ToString());
            File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemException.log"), strException);
        }
    }
}
