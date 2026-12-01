using HalconDotNet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using Excel = Microsoft.Office.Interop.Excel;

namespace vision
{
    class FileOperate
    {
        //INI文件操作
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32.dll")]
        public static extern IntPtr _lopen(string lpPathName, int iReadWrite);

        [DllImport("kernel32.dll")]
        public static extern bool CloseHandle(IntPtr hObject);
        public const int OF_READWRITE = 2;
        public const int OF_SHARE_DENY_NONE = 0x40;
        public static readonly IntPtr HFILE_ERROR = new IntPtr(-1);

        public int software_user_count;
        public double software_set_day;

        public FileOperate()
        {
            //default construct function
        }

        public void CreateFolder(string FilePath)
        {
            //create folder
            try
            {
                if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);
            }
            catch (System.Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        public void DeleteFolder(string FilePath)
        {
            //delete folder
            try
            {
                if (Directory.Exists(FilePath)) Directory.Delete(FilePath, true);
            }
            catch (System.Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        public void DeleteFile(string FilePath, string FileName)
        {
            //delete file
            try
            {
                if (File.Exists(FilePath + FileName)) File.Delete(FilePath + FileName);
            }
            catch (System.Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        public bool FileExist(string FilePath, string FileName)
        {
            //file exist
            try
            {
                if (File.Exists(FilePath + FileName)) return true;
                else return false;
            }
            catch (System.Exception ex)
            {

                //MessageBox.Show(ex.Message);
                return false;
            }
        }
        public bool FolderExist(string FilePath)
        {
            //folder exist
            bool Flag = false;
            try
            {
                if (Directory.Exists(FilePath)) Flag = true;
                else Flag = false;
            }
            catch (System.Exception ex)
            {

                MessageBox.Show(ex.Message);
                Flag = false;
            }
            return Flag;
        }

        public bool FolderCopy(string FileSourse, string FileDestination)
        {
            DirectoryInfo dir = new DirectoryInfo(FileSourse);
            try
            {
                if (!dir.Exists)
                    return false;
                DirectoryInfo dirD = dir as DirectoryInfo;
                if (dirD == null)
                    return false;
                else
                {
                    Directory.CreateDirectory(FileDestination);  //创建新路径

                    FileSystemInfo[] files = dirD.GetFileSystemInfos();

                    foreach (FileSystemInfo FSys in files)
                    {
                        FileInfo file = FSys as FileInfo;

                        if (file != null)
                        {//file
                            File.Copy(file.DirectoryName + "\\" + file.Name, FileDestination + "\\" + file.Name);
                        }
                        else
                        {//dir
                            FolderCopy(FileSourse + "\\" + FSys, FileDestination + "\\" + FSys);
                        }
                    }
                    return true;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

        }

        //判断文件是否是打开中
        public bool IsFileOpen(string path)
        {
            if (!File.Exists(path))
            {
                return false;
            }
            IntPtr vHandle = _lopen(path, OF_READWRITE | OF_SHARE_DENY_NONE);//windows Api上面有定义扩展方法
            if (vHandle == HFILE_ERROR)
            {
                return true;
            }
            CloseHandle(vHandle);
            return false;
        }

        public void kill_file(string process_name, string file_name)
        {
            try
            {
                foreach (var process in Process.GetProcessesByName(process_name)) //whatever you need to close 
                {
                    if (process.MainWindowTitle.Contains(file_name))
                    {
                        process.Kill();
                        break;
                    }
                }
            }
            catch (Exception)
            {


            }

        }

        public void GetFolderName(string FilePath, ref List<string> FolderName)
        {
            //获取指定文件夹下的文件夹名
            FolderName.Clear();
            if (FolderExist(FilePath))
            {
                string[] StrWindowName = Directory.GetDirectories(FilePath);

                for (int i = 0; i < StrWindowName.Length; i++)
                {
                    FolderName.Insert(i, Path.GetFileNameWithoutExtension(StrWindowName[i]));
                }

                LinqSort(ref FolderName);
            }
        }

        public void GetFileName(string FilePath, ref List<string> FileName, string Keyword)
        {
            //获取指定文件夹下的文件夹名
            FileName.Clear();
            if (FolderExist(FilePath))
            {
                string[] StrFileName = Directory.GetFiles(FilePath);

                for (int i = 0; i < StrFileName.Length; i++)
                {
                    FileName.Insert(i, Path.GetFileNameWithoutExtension(StrFileName[i]));
                }

                if (Keyword != "")
                {
                    List<string> listFind = FileName.FindAll(delegate (string s)
                    {
                        return s.Contains(Keyword);
                    });
                }

            }
        }

        public void SearchFile(string FilePath, ref List<string> FileName, string SearchPattern)
        {
            //获取指定文件夹下的文件夹名
            FileName.Clear();
            if (FolderExist(FilePath))
            {
                string[] StrFileName = Directory.GetFiles(FilePath, SearchPattern);

                for (int i = 0; i < StrFileName.Length; i++)
                {
                    //FileName.Insert(i, Path.GetFileNameWithoutExtension(StrFileName[i]));
                    FileName.Insert(i, Path.GetFileName(StrFileName[i]));
                }
            }
        }

        public void GetWindowName(string FilePath, ref List<string> WindowName)
        {

            //获取指定文件夹下的文件夹名
            WindowName.Clear();

            if (FolderExist(FilePath))
            {
                string[] StrWindowName = Directory.GetDirectories(FilePath);
                int Count = StrWindowName.Length;

                for (int i = 0; i < Count; i++)
                {
                    WindowName.Insert(i, Path.GetFileNameWithoutExtension(StrWindowName[i]));
                }

                LinqSort(ref WindowName);
            }

        }

        public void GetWindowName_Keyword(string FilePath, ref List<string> WindowName, string Keyword)
        {

            //获取指定文件夹下的文件夹名
            WindowName.Clear();

            if (FolderExist(FilePath))
            {
                string[] StrWindowName = Directory.GetDirectories(FilePath);
                int Count = StrWindowName.Length;

                for (int i = 0; i < Count; i++)
                {
                    WindowName.Insert(i, Path.GetFileNameWithoutExtension(StrWindowName[i]));
                }

                LinqSort(ref WindowName);

                List<string> listFind = WindowName.FindAll(delegate (string s)
                {
                    return s.Contains(Keyword);
                });

                WindowName = listFind;


            }

        }

        public void GetProgramName(string FileName, ref List<string> ProgramName, ref int Count)
        {
            //重新定义数据结构 
            if (FolderExist(FileName))
            {
                string Name;
                string[] str = Directory.GetDirectories(FileName);

                List<string> StrWindowName = new List<System.String>(str);

                Count = StrWindowName.Count;

                ProgramName.Clear();
                for (int i = 0; i < Count; i++)
                {
                    Name = Path.GetFileNameWithoutExtension(StrWindowName[i]);
                    ProgramName.Insert(i, Name);
                }

                ProgramName = ProgramName.OrderBy(s => s.Length).ToList();   //linq语句

            }
        }

        public void LinqSort(ref List<string> StrName, bool order_by_positive)
        {
            if (order_by_positive) StrName = StrName.OrderBy(s => s.Length).ToList();   //linq语句
            else StrName = StrName.OrderBy(s => s.Length).Reverse().ToList();   //linq语句

        }
        public void LinqSort(ref List<string> StrName)
        {
            StrName = StrName.OrderBy(s => s.Length).ToList();   //linq语句
        }

        public void InsertSort(ref int[] pData, int Count)      //直接插入排序
        {
            int iTemp;
            int iPos;
            for (int i = 1; i < Count; i++)
            {
                iTemp = pData[i];    //保存要插入的数 
                iPos = i - 1;        //被插入的数组数字个数
                while ((iPos >= 0) && (iTemp < pData[iPos])) //从最后一个（最大数字）开始对比，大于它的数字往后移位
                {
                    pData[iPos + 1] = pData[iPos];
                    iPos--;
                }
                pData[iPos + 1] = iTemp; //插入数字的位置
            }
        }

        public void InsertSortStr(ref String[] pData, int Count)      //直接插入排序
        {
            int iTemp;
            int iPos;
            int[] temp = new int[Count];
            for (int j = 1; j < Count; j++) temp[j] = Convert.ToInt32(pData[j]);

            for (int i = 1; i < Count; i++)
            {
                iTemp = temp[i];    //保存要插入的数 
                iPos = i - 1;        //被插入的数组数字个数
                while ((iPos >= 0) && (iTemp < temp[iPos])) //从最后一个（最大数字）开始对比，大于它的数字往后移位
                {
                    temp[iPos + 1] = temp[iPos];
                    iPos--;
                }
                temp[iPos + 1] = iTemp; //插入数字的位置
            }

            for (int k = 1; k < Count; k++) pData[k] = temp[k].ToString();
        }

        public int OutWinName(ref List<string> WinName)  //输出新建的窗口名
        {
            int i = 0;
            while (WinName.Contains(i.ToString()))
            {
                i++;
            }
            return i;
        }

        public void OutModelName(string FilePath, out string ModelName, out int Cursel)  //输出新建的窗口名
        {
            List<string> StrModelName = new List<string>();

            GetFolderName(FilePath, ref StrModelName);

            int Count = 0;

            do
            {
                Count++;

            } while (StrModelName.Contains("Match" + Count.ToString()));

            Cursel = Count - 1;
            ModelName = "Match" + Count.ToString();

            CreateFolder(FilePath + ModelName);

        }

        public void CreateTxt(string FilePath, string FileName, string FileData)
        {
            try
            {
                File.WriteAllText(FilePath + FileName, FileData);

            }
            catch (System.Exception ex)
            {

            }

        }
        public string ReadTxt(string FilePath, string FileName)
        {
            if (FileExist(FilePath, FileName)) return File.ReadAllText(FilePath + FileName, Encoding.Default);
            else return "";

        }
        public void WriteTxt(string FilePath, string FileData)
        {
            try
            {
                File.WriteAllText(FilePath, FileData);

            }
            catch (System.Exception ex)
            {

            }

        }
        public void WriteTxt2(string FilePath, string FileData, bool b_clear_origin)
        {
            try
            {
                //先将里面的数据清空
                if (b_clear_origin) WriteTxt(FilePath, "");

                FileStream fs = new FileStream(FilePath, FileMode.OpenOrCreate);
                StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);

                sw.WriteLine(FileData);

                sw.Flush();
                sw.Close();
                fs.Close();
                fs.Dispose();
            }
            catch (System.Exception ex)
            {

            }

        }
        public void save_testing_data(string FilePath, string FileName, string Data)
        {
            try
            {
                StreamWriter sw = new StreamWriter(FilePath + FileName, true, Encoding.Unicode);

                sw.WriteLine(Data, Encoding.Unicode);

                sw.Flush();

                sw.Close();
            }
            catch (System.Exception ex)
            {

            }


        }

        public int GetNewProgramCursel()   //暂时只支持99个程序
        {
            List<string> ProgramName = new List<string>();
            List<int> ProgramSel = new List<int>();

            int count = 0;
            //getprogramcursel
            string ProgramPath = Environment.CurrentDirectory + "\\ProgramData\\";
            if (FolderExist(ProgramPath))
            {
                GetProgramName(ProgramPath, ref ProgramName, ref count);

                if (count != 0)
                {
                    for (int i = 0; i < count; i++) ProgramSel.Add(Convert.ToInt16(ProgramName[i].Substring(2, ProgramName[i].Length - 2)));

                    ProgramSel.Sort();

                    int j = 0;
                    while (ProgramSel[j] == j)  //如果匹配，则继续循环
                    {
                        j++;
                        if (j == count) break;
                    }

                    return j;
                }
                else return 0;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// return true: Fail:      Create Disable
        ///        false:Success:   Create Enable
        /// </summary>
        /// <returns></returns>
        public bool Inquiry_Pro_NO_Exist(ref List<string> ProgramName, string CurrentName) //查询程序名是否存在
        {
            return ProgramName.Exists(item => item == CurrentName);//linq实现

            //return ProgramName.Contains(CurrentName);//list实现
        }

        //ArrayList的 IComparer排序实现
        class FilesNameComparerClass : IComparer
        {
            int IComparer.Compare(object a, object b)
            {
                float flotA = 0, flotB = 0;
                bool isFloat = float.TryParse(a.ToString(), out flotA) && float.TryParse(b.ToString(), out flotB);
                if (!isFloat)
                {
                    return string.Compare(a.ToString(), b.ToString(), false);
                }
                else
                {
                    return flotA == flotB ? 0 : (flotA > flotB ? 1 : -1);
                }
            }
        }

        private class Comp : Comparer<string>
        {
            public override int Compare(string x, string y)
            {
                return int.Parse(x) - int.Parse(y);
            }
        }

        public int read_pro_mode_run()
        {
            try
            {
                int ss = 0;
                string name = "";

                string path = Environment.CurrentDirectory + "\\ProgramData\\" + GlobalVariables.global_input_varible.program_name + "\\";
                string file_name = "Pro_mode.txt";
                name = ReadTxt(path, file_name);

                if (name == "MK") ss = 1;
                else ss = 0;

                return ss;


            }
            catch (System.Exception ex)
            {
                return -1;
            }
        }

        //输出程序索引
        public int get_program_cursel(int program_no, ComboBox program_list)
        {
            int cursel = -1;

            try
            {
                for (int i = 0; i < program_list.Items.Count; i++)
                {
                    if (program_no == Convert.ToInt32(program_list.Items[i].ToString().Substring(2, 3)))
                    {
                        cursel = i;
                    }
                }

                if (cursel == -1 && program_list.Items.Count > 0)
                {
                    cursel = 0;
                }

            }
            catch (System.Exception ex)
            {

            }

            return cursel;

        }



        //INI文件读写操作
        public string IniReadValue(string Section, string Key, string filepath)
        {
            StringBuilder temp = new StringBuilder(500);
            int i = GetPrivateProfileString(Section, Key, "", temp, 500, filepath);
            return temp.ToString();
        }

        public void IniWriteValue(string Section, string Key, string Value, string filepath)
        {
            WritePrivateProfileString(Section, Key, Value, filepath);
        }

        public bool num_to_bin(int num, ref string ss_num)
        {
            try
            {
                int code_length = 0;


                code_length = num.ToString().Length;

                if (code_length == 0)
                {
                    MessageBox.Show("密码为空，请修改密码！");

                    return false;
                }
                else
                {
                    int[] array_num = new int[code_length];
                    string[] ss = new string[code_length];

                    ss_num = "";

                    for (int i = 0; i < code_length; i++)
                    {
                        array_num[i] = Convert.ToInt16(num.ToString().Substring(i, 1));

                        ss[i] = Convert.ToString(array_num[i], 2).PadLeft(4, '0');

                        ss_num = ss_num + ss[i] + "\r\n";
                    }

                    return true;
                }

            }
            catch (System.Exception ex)
            {
                return false;

            }
        }

        public bool bin_to_num(string code_content, ref string num)
        {
            try
            {
                int length = 0;
                string[] ss = new string[50];      //存放二进制数据
                string[] new_ss = new string[50];  //存放转化后的数据

                ss = code_content.Split('\n');
                length = code_content.Split('\n').Length - 1;

                for (int i = 0; i < length; i++)
                {
                    new_ss[i] = (Convert.ToInt16(ss[i].Substring(0, 4), 2)).ToString();

                    num += new_ss[i];

                }

                return true;

            }
            catch (System.Exception ex)
            {
                return false;

            }
        }

        public bool queue_num()
        {
            try
            {
                int length = 0;
                string[] ss = new string[50];      //存放二进制数据
                string code_content;

                string[] new_ss = new string[50];  //存放转化后的数据

                string CodePath = Environment.CurrentDirectory + "\\";

                if (FileExist(CodePath, "Code.txt"))
                {


                    code_content = ReadTxt(CodePath, "Code.txt");

                    ss = code_content.Split('\n');
                    length = code_content.Split('\n').Length - 1;

                    if (length == 0)   //是原来的字码版本
                    {

                        //删除Code
                        DeleteFile(CodePath, "Code.txt");

                    }


                }

                return true;

            }
            catch (System.Exception ex)
            {
                return false;

            }
        }

        //读取程序名称
        public string ReadProgramName(string ProgramName)
        {
            string ProgramTxt;
            try
            {
                string ProgramPath = Environment.CurrentDirectory + "\\ProgramData\\" + ProgramName + "\\";
                string filename = "ProgramSel.txt";

                if (FileExist(ProgramPath, filename))
                {
                    ProgramTxt = ReadTxt(ProgramPath, filename);

                    //去除回车换行符号
                    ProgramTxt = ProgramTxt.Replace("\n", "").Replace(" ", "").Replace("\t", "").Replace("\r", "");
                }
                else ProgramTxt = "";
            }
            catch (System.Exception ex)
            {
                ProgramTxt = "ERROR";
            }
            return ProgramTxt;
        }

        public bool IsNumberic(string oText)
        {
            try
            {
                int var1 = Convert.ToInt32(oText);
                return true;
            }
            catch
            {
                return false;
            }
        }


        /*public bool read_excel_data(string filepath, ref double[] camera_x, ref double[] camera_y, ref double[] laser_x, ref double[] laser_y)
        {
            try
            {
                Excel.Application xApp = null;
                Excel.Worksheet xSheet = null;
                Excel.Workbook xBook = null;
                Excel.Range range = null;

                int m_nColumn_Count, m_nRow_Count;
                int coor_count = 0;

                xApp = new Excel.Application();
                xApp.Visible = false;
                //得到WorkBook对象, 可以用两种方式之一: 下面的是打开已有的文件 
                xBook = xApp.Workbooks._Open(filepath, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value
                                            , Missing.Value, Missing.Value, Missing.Value, Missing.Value);

                //获取第一个表单
                xSheet = (Excel.Worksheet)xBook.Sheets[1];

                //获取列数
                m_nColumn_Count = xSheet.UsedRange.Columns.Count;
                //获取行数
                m_nRow_Count = xSheet.UsedRange.Rows.Count;
                //读取，通过Range对象，得到单元格 ，行列都从1开始

                if (m_nRow_Count < 5)
                {
                    MessageBox.Show("Scale数据太少!");

                    return false;
                }
                else
                {

                    camera_x = new double[m_nRow_Count - 1];
                    camera_y = new double[m_nRow_Count - 1];
                    laser_x = new double[m_nRow_Count - 1];
                    laser_y = new double[m_nRow_Count - 1];

                    for (int i = 1; i < m_nRow_Count; i++)
                    {
                        for (int j = 1; j < m_nColumn_Count; j++)
                        {
                            switch (j)
                            {
                                case 1:
                                    {
                                        range = ((Excel.Range)xSheet.Cells[i + 1, j + 1]);
                                        if (range.Value != null) camera_x[coor_count] = range.Value;
                                        else camera_x[coor_count] = 0;
                                        break;
                                    }
                                case 2:
                                    {
                                        range = ((Excel.Range)xSheet.Cells[i + 1, j + 1]);
                                        if (range.Value != null) camera_y[coor_count] = range.Value;
                                        else camera_y[coor_count] = 0;
                                        break;
                                    }
                                case 3:
                                    {
                                        range = ((Excel.Range)xSheet.Cells[i + 1, j + 1]);
                                        if (range.Value != null) laser_x[coor_count] = range.Value;
                                        else laser_x[coor_count] = 0;
                                        break;
                                    }
                                case 4:
                                    {
                                        range = ((Excel.Range)xSheet.Cells[i + 1, j + 1]);
                                        if (range.Value != null) laser_y[coor_count] = range.Value;
                                        else laser_y[coor_count] = 0;
                                        break;
                                    }
                            }

                        }

                        coor_count++;
                    }
                }

                xSheet = null;
                xBook = null;
                if (null != xApp)
                {
                    xApp.Quit(); //这一句是非常重要的，否则Excel对象不能从内存中退出 
                    xApp = null;
                }

                return true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("导入文件格式错误，请选择正确的文件");
                return false;
            }
        }*/

        public bool delete_scale_info(int camera)
        {
            try
            {
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + CamName + "\\";

                if (FolderExist(FilePath)) DeleteFolder(FilePath);

                return true;
            }
            catch (System.Exception ex)
            {
                return false;
            }
        }

        public void coor_convert_scale(double cam_x, double cam_y, ref double robot_x, ref double robot_y, int camera)
        {
            try
            {
                //加载标定参数
                HTuple CameraParam = CameraOperate.GetInstance.camera_attributes[camera].CameraParam;
                HTuple scale_vector_pose = CameraOperate.GetInstance.camera_attributes[camera].scale_vector_pose;

                //首先判断文件是否存在
                string CamName = "Cam" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\Scale\\" + CamName + "\\";

                string FileName = "scale_vector_pos.tup";
                if (FileExist(FilePath, FileName))
                {
                    HTuple x, y;
                    x = y = 0;

                    HOperatorSet.ImagePointsToWorldPlane(CameraParam, scale_vector_pose, cam_y, cam_x, "m", out x, out y); //转到激光实际坐标

                    robot_x = x.ToDArr()[0];
                    robot_y = y.ToDArr()[0];
                }
                else
                {
                    robot_x = cam_x;
                    robot_y = cam_y;
                }

            }
            catch (System.Exception ex)
            {

            }

        }
        public void save_img_display(int[] img_memery_display)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\display\\" + GlobalVariables.global_input_varible.program_name + "\\";
                if (!FolderExist(FilePath)) CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("paramater");

                XElement root_display = new XElement("view");

                for (int i = 0; i < 10; i++)
                {
                    XElement xel_img_memery_display = new XElement("img_memery_display" + (i + 1).ToString(), img_memery_display[i].ToString());

                    root_display.Add(xel_img_memery_display);
                }

                root_xel.Add(root_display);
                XDoc.Add(root_xel);

                string FileName = "display.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (Exception)
            {

            }
        }

        public void read_img_display(ref int[] img_memery_display)
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\configure\\display\\" + GlobalVariables.global_input_varible.program_name + "\\";
                string FileName = "display.xml";
                if (FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    var node_display = root_xele.Descendants("view").FirstOrDefault();
                    int count = node_display.Elements().Count();

                    for (int i = 0; i < count; i++)
                    {
                        img_memery_display[i] = Convert.ToInt32(node_display.Element("img_memery_display" + (i + 1).ToString()).Value.ToString());

                    }

                }


            }
            catch (Exception)
            {

            }
        }


        public void SavePro(int Programname)
        {
            WriteTxt("D:\\Pro.txt", Programname.ToString());
        }

        public int read_current_pro()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\";
                string FileName = "pro.txt";
                if (FileExist(FilePath, FileName))
                {
                    string pro = ReadTxt(FilePath, FileName);

                    if (pro == "") return -1;
                    else return Convert.ToInt16(pro);

                }

                return -1;
            }
            catch (Exception)
            {
                return -1;
            }


        }

        public string ReadTxt(string FilePath)
        {

            return File.ReadAllText(FilePath, Encoding.Default);

        }

        //软件序列号查询以及更新
        public void read_user_count()
        {
            try
            {
                string f_data = "";

                string FilePath = "C:\\Windows\\";
                string FileName = "_user.txt";

                if (FileExist(FilePath, FileName))
                {
                    f_data = ReadTxt(FilePath + FileName);
                }
                else
                {
                    f_data = "0";
                }

                software_user_count = Convert.ToInt32(f_data);

            }
            catch (Exception)
            {

            }
        }

        public void save_user_count(int count)
        {
            try
            {
                string FilePath = "C:\\Windows\\";
                string FileName = "_user.txt";

                WriteTxt(FilePath + FileName, count.ToString());
            }
            catch (Exception)
            {

            }
        }

        //保存已经应用licence文件
        public void save_licence_apply()
        {
            try
            {
                string FilePath = "C:\\Windows\\";
                string FileName = "_user_licence.txt";

                WriteTxt(FilePath + FileName, "1");
            }
            catch (Exception)
            {

            }
        }

        public string read_licence_apply()
        {
            string data = "";

            try
            {
                string FilePath = "C:\\Windows\\";
                string FileName = "_user_licence.txt";

                if (FileExist(FilePath, FileName))
                {
                    data = ReadTxt(FilePath + FileName);
                }
                else
                {
                    data = "0";
                }

            }
            catch (Exception)
            {

            }

            return data;
        }
        public void AppentTxt(string FilePath, string FileName, string Data)
        {
            try
            {
                StreamWriter sw = new StreamWriter(FilePath + FileName, true, Encoding.Unicode);

                sw.WriteLine(Data, Encoding.Unicode);

                sw.Flush();

                sw.Close();
            }
            catch (System.Exception ex)
            {

            }


        }

        //追加文本数据
        public void AppentTxt2(string FilePath, string FileName, string Data)
        {
            try
            {
                if (FileExist(FilePath, FileName))
                {
                    //追加
                    using (StreamWriter sw = File.AppendText(FilePath + FileName))
                    {
                        sw.WriteLine(Data);
                    }
                }
                else
                {
                    File.WriteAllText(FilePath + FileName, Data);
                }
            }
            catch (System.Exception ex)
            {

            }
        }

        public void SearchFile(string FilePath, ref List<string> FileName, string SearchPattern, bool order_by_positive)
        {
            //获取指定文件夹下的文件夹名
            FileName.Clear();

            if (FolderExist(FilePath))
            {

                string[] str_pattern = SearchPattern.Split('|');

                if (str_pattern.Length == 1)
                {
                    string[] StrFileName = Directory.GetFiles(FilePath, SearchPattern);
                    string[] fileNames = StrFileName.Select(Path.GetFileName).ToArray();

                    for (int i = 0; i < fileNames.Length; i++) FileName.Insert(i, fileNames[i]);

                }
                else
                {
                    foreach (string pattern in str_pattern)
                    {

                        string[] fileNames = Directory.GetFiles(FilePath, pattern).Select(Path.GetFileName).ToArray();

                        for (int i = 0; i < fileNames.Length; i++) FileName.Insert(i, fileNames[i]);

                    }



                }

                LinqSort(ref FileName, order_by_positive);

            }
        }

        //加载不同的图片类型
        public void SearchFile_Image(string FilePath, ref List<string> FileName)
        {
            try
            {
                string[] imageFiles = Directory.GetFiles(FilePath, "*.*", SearchOption.TopDirectoryOnly).Where(
                          file => file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                          file.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                          file.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                          file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase) ||
                          file.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase)).ToArray();

                foreach (var file in imageFiles)
                {
                    FileName.Add(file);
                }
            }
            catch (Exception)
            {

            }
        }


    }
}
