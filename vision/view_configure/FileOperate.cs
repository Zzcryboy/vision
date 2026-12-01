using HalconDotNet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace View_Configure
{
    class FileOperate
    {
        //INI文件操作
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        //9点标定参数信息
        public struct SCALEDATA
        {
            public double[] Real_x;
            public double[] Real_y;

            public double[] pixel_x;
            public double[] pixel_y;

            public double[] Real_x_theory;
            public double[] Real_y_theory;
        };

        //相机标定属性信息
        public struct CAMERA_SCALE_INFORMATION
        {
            //硬件配置信息
            public double lens_focal;     //镜头焦距
            public double pixel_size_x;   //像元尺寸X
            public double pixel_size_y;   //像元尺寸Y
            public int image_size_x;      //图像尺寸X
            public int image_size_y;      //图像尺寸Y

            //旋转中心标定
            public int center_scale_apply; //是否启用
            public double center_init_x; 
            public double center_init_y; 
            public double center_init_a;
            public double center_rotato_x;
            public double center_rotato_y;
            public double center_rotato_a;
            public double center_calculate_x;
            public double center_calculate_y;

            //自学习标定
            public double self_scale_cam_x;
            public double self_scale_cam_y;
            public double self_scale_cam_a;
            public double self_scale_robot_x;
            public double self_scale_robot_y;
            public double self_scale_robot_a;

            //标定系数
            public HTuple CameraParam;
            public HTuple scale_vector_pose;
        };

        //public static HTuple[] CameraParam = new HTuple[6];
        //public static HTuple[] scale_vector_pose = new HTuple[6];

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

        public void GetFileName(string FilePath, ref List<string> FileName)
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
                    FileName.Insert(i, Path.GetFileNameWithoutExtension(StrFileName[i]));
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
                string[] str = Directory.GetDirectories(FileName);

                List<string> StrWindowName = new List<System.String>(str);

                Count = StrWindowName.Count;

                string Name;

                for (int i = 0; i < Count; i++)
                {
                    Name = Path.GetFileNameWithoutExtension(StrWindowName[i]);
                    ProgramName.Insert(i, Name);
                }

                ProgramName = ProgramName.OrderBy(s => s.Length).ToList();   //linq语句

            }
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
            else return null;

        }
        public void WriteTxt(string FilePath, string FileData)
        {
            try
            {
                /*FileStream fs = new FileStream(FilePath, FileMode.Open);
                //获得字节数组
                byte[] data = System.Text.Encoding.Default.GetBytes(FileData);
                //开始写入
                fs.Write(data, 0, data.Length);
                //清空缓冲区、关闭流
                fs.Flush();
                fs.Close();*/

                File.WriteAllText(FilePath, FileData);

            }
            catch (System.Exception ex)
            {

            }

        }
        public void WriteTxt2(string FilePath, string FileData)
        {
            try
            {
                //File.WriteAllText(FilePath, FileData);

                FileStream fs = new FileStream(FilePath, FileMode.OpenOrCreate);
                StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);

                sw.WriteLine(FileData);

                sw.Flush();
                sw.Close();
                fs.Close();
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
            // Calls CaseInsensitiveComparer.Compare with the parameters reversed.
            ///<summary>
            ///比较两个字符串，如果含用数字，则数字按数字的大小来比较。
            ///</summary>
            ///<param name="x"></param>
            ///<param name="y"></param>
            ///<returns></returns>
            //             int IComparer.Compare(Object x, Object y)
            //             {
            //                 if (x == null || y == null)
            //                     throw new ArgumentException("Parameters can't be null");
            // 
            //                 string fileA = x as string;
            //                 string fileB = y as string;
            //                 char[] arr1 = fileA.ToCharArray();
            //                 char[] arr2 = fileB.ToCharArray();
            // 
            //                 int i = 0, j = 0;
            //                 while (i < arr1.Length && j < arr2.Length)
            //                 {
            //                     if (char.IsDigit(arr1[i]) && char.IsDigit(arr2[j]))
            //                     {
            //                         string s1 = "", s2 = "";
            //                         while (i < arr1.Length && char.IsDigit(arr1[i]))
            //                         {
            //                             s1 += arr1[i];
            //                             i++;
            //                         }
            //                         while (j < arr2.Length && char.IsDigit(arr2[j]))
            //                         {
            //                             s2 += arr2[j];
            //                             j++;
            //                         }
            // 
            //                         if (int.Parse(s1) > int.Parse(s2))
            //                         {
            //                             return 1;
            //                         }
            // 
            //                         if (int.Parse(s1) < int.Parse(s2))
            //                         {
            //                             return -1;
            //                         }
            // 
            //                     }
            //                     else
            //                     {
            //                         if (arr1[i] > arr2[j])
            //                         {
            //                             return 1;
            //                         }
            // 
            //                         if (arr1[i] < arr2[j])
            //                         {
            //                             return -1;
            //                         }
            //                         i++;
            //                         j++;
            // 
            //                     }
            // 
            //                 }
            // 
            //                 if (arr1.Length == arr2.Length)
            //                 {
            //                     return 0;
            //                 }
            //                 else
            //                 {
            //                     return arr1.Length > arr2.Length ? 1 : -1;
            //                 }
            // 
            //                 //            return string.Compare( fileA, fileB );
            //                 //            return( (new CaseInsensitiveComparer()).Compare( y, x ) );
            //             }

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

        /*public void WriteExcel(string FilePath, string FileName, string ExcelData)
        {
            try
            {
                if (!FileExist(FilePath, FileName))
                {
                    CreateFolder(FilePath);
                    //添加表头
                    //AppentTxt(FilePath, FileName, "日期\t生产批号\t检查次数(进料数)\tOK\tNG\tTotal\t塞网NG\t偏移NG\t");
                }
                //AppentTxt(FilePath, FileName, ExcelData);

                string header="日期\t生产批号\t检查次数(进料数)\tOK\tNG\tTotal\t塞网NG\t偏移NG\r\n";

                File.WriteAllText(FilePath + FileName, header+ExcelData, Encoding.Default);
            }
            catch (System.Exception ex)
            {

            }
        }*/



        public string ReadPro()
        {
            if (FileExist("D:\\", "Pro.txt"))
            {
                return ReadTxt("D:\\", "Pro.txt");
            }
            else return "0";

        }
        public void SavePro(int Programname)
        {
            WriteTxt("D:\\Pro.txt", Programname.ToString());
        }

        //输出程序索引
        public int get_program_cursel(int program_no,ComboBox program_list)
        {
            int cursel = -1;

            try
            {
                for (int i = 0; i < program_list.Items.Count;i++ )
                {
                    if (program_no==Convert.ToInt32(program_list.Items[i].ToString().Substring(2, 3)))
                    {
                        cursel = i;
                    }
                }

                if (cursel == -1 && program_list.Items.Count>0)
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

        //9点标定算法函数
        public void save_scale_info(SCALEDATA scale_data, int scale_count, int camera, string scale_file_path, double lens_type, ref CAMERA_SCALE_INFORMATION camera_scale_inform)
        {
            try
            {
                HTuple real_coordinate_x, real_coordinate_y, real_coordinate_x_theory, real_coordinate_y_theory, real_coordinate_z, pixel_coordinate_x, pixel_coordinate_y;
                HTuple temp_cam_x, temp_cam_y, temp_laser_x, temp_laser_y, temp_laser_z, temp_laser_x_theory, temp_laser_y_theory;
                HTuple Quality, angle;

                real_coordinate_x = real_coordinate_y = real_coordinate_z = pixel_coordinate_x = pixel_coordinate_y = real_coordinate_x_theory = real_coordinate_y_theory = 0;
                temp_cam_x = temp_cam_y = temp_laser_x = temp_laser_y = temp_laser_z = temp_laser_x_theory = temp_laser_y_theory = angle = null;

                string CamName = "相机" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\标定\\" + CamName + "\\";

                if (!FolderExist(FilePath)) CreateFolder(FilePath);

                for (int i = 0; i < scale_data.pixel_x.Length; i++)
                {
                    HOperatorSet.TupleGenConst(1, scale_data.Real_x[i], out temp_laser_x);
                    HOperatorSet.TupleGenConst(1, scale_data.Real_y[i], out temp_laser_y);
                    HOperatorSet.TupleGenConst(1, (HTuple)0, out temp_laser_z);
                    HOperatorSet.TupleGenConst(1, scale_data.pixel_x[i], out temp_cam_x);
                    HOperatorSet.TupleGenConst(1, scale_data.pixel_y[i], out temp_cam_y);


                    HOperatorSet.TupleConcat(real_coordinate_x, temp_laser_x, out real_coordinate_x);
                    HOperatorSet.TupleConcat(real_coordinate_y, temp_laser_y, out real_coordinate_y);
                    HOperatorSet.TupleConcat(real_coordinate_z, temp_laser_z, out real_coordinate_z);
                    HOperatorSet.TupleConcat(pixel_coordinate_x, temp_cam_x, out pixel_coordinate_x);
                    HOperatorSet.TupleConcat(pixel_coordinate_y, temp_cam_y, out pixel_coordinate_y);

                }

                pixel_coordinate_x = pixel_coordinate_x.TupleRemove(0);
                pixel_coordinate_y = pixel_coordinate_y.TupleRemove(0);
                real_coordinate_x = real_coordinate_x.TupleRemove(0);
                real_coordinate_y = real_coordinate_y.TupleRemove(0);
                real_coordinate_z = real_coordinate_z.TupleRemove(0);


                //生成坐标矩阵
                if (lens_type == 0)  //是圆心镜头
                {
                    //Halcon12  才有该函数
                    HOperatorSet.VectorToAniso(pixel_coordinate_x, pixel_coordinate_y, real_coordinate_x, real_coordinate_y, out camera_scale_inform.scale_vector_pose);
                }
                else
                {
                    HOperatorSet.VectorToPose(real_coordinate_x, real_coordinate_y, real_coordinate_z, pixel_coordinate_y, pixel_coordinate_x, camera_scale_inform.CameraParam, "iterative", "error", out camera_scale_inform.scale_vector_pose, out Quality);

                }

                string FileName = "scale_vector_pos.tup";
                HOperatorSet.WriteTuple(camera_scale_inform.scale_vector_pose, FilePath + FileName);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public bool delete_scale_info(int camera)
        {
            try
            {
                string CamName = "相机" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\标定\\" + CamName + "\\";

                if (FolderExist(FilePath)) DeleteFolder(FilePath);

                return true;
            }
            catch (System.Exception ex)
            {
                return false;
            }
        }

        public void save_camera_attributes(CAMERA_SCALE_INFORMATION camera_scale_parameter, int camera)
        {
            try
            {
                HTuple[] tuple = new HTuple[10];
                HTuple tupleconcat;

                string CamName = "相机" + (camera + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\标定\\" + CamName + "\\";

                if (!FolderExist(FilePath)) CreateFolder(FilePath);

                HOperatorSet.TupleGenConst(1, camera_scale_parameter.lens_focal, out tuple[0]);
                HOperatorSet.TupleGenConst(1, camera_scale_parameter.pixel_size_x, out tuple[1]);
                HOperatorSet.TupleGenConst(1, camera_scale_parameter.pixel_size_y, out tuple[2]);
                HOperatorSet.TupleGenConst(1, camera_scale_parameter.image_size_x, out tuple[3]);
                HOperatorSet.TupleGenConst(1, camera_scale_parameter.image_size_y, out tuple[4]);

                HOperatorSet.TupleConcat(tuple[0], tuple[1], out tupleconcat);
                HOperatorSet.TupleConcat(tupleconcat, tuple[2], out tupleconcat);
                HOperatorSet.TupleConcat(tupleconcat, tuple[3], out tupleconcat);
                HOperatorSet.TupleConcat(tupleconcat, tuple[4], out tupleconcat);

                string FileName = "camera_attribute.tup";
                HOperatorSet.WriteTuple(tupleconcat, FilePath + FileName);

                //组合相机标定信息
                HOperatorSet.TupleConcat(camera_scale_parameter.lens_focal / 1000, 0, out camera_scale_parameter.CameraParam);  //镜头焦距  0：远心镜头
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.pixel_size_x / 1000000, out camera_scale_parameter.CameraParam);  //像元尺寸X
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.pixel_size_y / 1000000, out camera_scale_parameter.CameraParam);  //像元尺寸Y                                        
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_x / 2, out camera_scale_parameter.CameraParam);
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_y / 2, out camera_scale_parameter.CameraParam);
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_x, out camera_scale_parameter.CameraParam);
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_y, out camera_scale_parameter.CameraParam);
            }
            catch (System.Exception ex)
            {

            }
        }

        public void save_center_scale_information(CAMERA_SCALE_INFORMATION camera_scale_information, int camera)
        {
            try
            {
                string txt_data = "";
                string cam_name = "相机" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\标定\\" + cam_name + "\\";
                if (!FolderExist(FilePath)) CreateFolder(FilePath);

                txt_data += camera_scale_information.center_scale_apply.ToString() + "\r\n";
                txt_data += camera_scale_information.center_init_x.ToString() + "\r\n";
                txt_data += camera_scale_information.center_init_y.ToString() + "\r\n";
                txt_data += camera_scale_information.center_init_a.ToString() + "\r\n";
                txt_data += camera_scale_information.center_rotato_x.ToString() + "\r\n";
                txt_data += camera_scale_information.center_rotato_y.ToString() + "\r\n";
                txt_data += camera_scale_information.center_rotato_a.ToString() + "\r\n";
                txt_data += camera_scale_information.center_calculate_x.ToString() + "\r\n";
                txt_data += camera_scale_information.center_calculate_y.ToString();

                string FileName = "center_scale.txt";
                WriteTxt(FilePath + FileName, txt_data);
            }
            catch (Exception)
            {

            }
        }

        public void read_center_scale_information(ref CAMERA_SCALE_INFORMATION camera_scale_information, int camera)
        {
            try
            {
                string txt_data = "";
                string[] data_line = new string[10];

                string cam_name = "相机" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\标定\\" + cam_name + "\\";
                string FileName = "center_scale.txt";

                if (FileExist(FilePath, FileName))
                {
                    txt_data = ReadTxt(FilePath, FileName);

                    data_line = txt_data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                    camera_scale_information.center_scale_apply = Convert.ToInt16(data_line[0]);
                    camera_scale_information.center_init_x = Convert.ToDouble(data_line[1]);
                    camera_scale_information.center_init_y = Convert.ToDouble(data_line[2]);
                    camera_scale_information.center_init_a = Convert.ToDouble(data_line[3]);
                    camera_scale_information.center_rotato_x = Convert.ToDouble(data_line[4]);
                    camera_scale_information.center_rotato_y = Convert.ToDouble(data_line[5]);
                    camera_scale_information.center_rotato_a = Convert.ToDouble(data_line[6]);
                    camera_scale_information.center_calculate_x = Convert.ToDouble(data_line[7]);
                    camera_scale_information.center_calculate_y = Convert.ToDouble(data_line[8]);
                }
                else
                {
                    camera_scale_information.center_scale_apply = 0;
                    camera_scale_information.center_init_x = 0;
                    camera_scale_information.center_init_y = 0;
                    camera_scale_information.center_init_a = 0;
                    camera_scale_information.center_rotato_x = 0;
                    camera_scale_information.center_rotato_y = 0;
                    camera_scale_information.center_rotato_a = 0;
                    camera_scale_information.center_calculate_x = 0;
                    camera_scale_information.center_calculate_y = 0;
                }

            }
            catch (Exception)
            {

            }
        }

        //保存自标定参数
        public void save_self_scale_information(CAMERA_SCALE_INFORMATION camera_scale_information, int camera)
        {
            try
            {
                string txt_data = "";
                string cam_name = "相机" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\标定\\" + cam_name + "\\";
                if (!FolderExist(FilePath)) CreateFolder(FilePath);

                txt_data += camera_scale_information.self_scale_cam_x.ToString() + "\r\n";
                txt_data += camera_scale_information.self_scale_cam_y.ToString() + "\r\n";
                txt_data += camera_scale_information.self_scale_cam_a.ToString() + "\r\n";
                txt_data += camera_scale_information.self_scale_robot_x.ToString() + "\r\n";
                txt_data += camera_scale_information.self_scale_robot_y.ToString() + "\r\n";
                txt_data += camera_scale_information.self_scale_robot_a.ToString();

                string FileName = "self_scale.txt";
                WriteTxt(FilePath + FileName, txt_data);
            }
            catch (Exception)
            {

            }
        }

        //读取自标定参数
        public void read_self_scale_information(ref CAMERA_SCALE_INFORMATION camera_scale_information, int camera)
        {
            try
            {
                string txt_data = "";
                string[] data_line = new string[10];

                string cam_name = "相机" + (camera + 1).ToString();
                string FilePath = Environment.CurrentDirectory + "\\标定\\" + cam_name + "\\";
                string FileName = "self_scale.txt";

                if (FileExist(FilePath, FileName))
                {
                    txt_data = ReadTxt(FilePath, FileName);

                    data_line = txt_data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                    camera_scale_information.self_scale_cam_x = Convert.ToDouble(data_line[0]);
                    camera_scale_information.self_scale_cam_y = Convert.ToDouble(data_line[1]);
                    camera_scale_information.self_scale_cam_a = Convert.ToDouble(data_line[2]);
                    camera_scale_information.self_scale_robot_x = Convert.ToDouble(data_line[3]);
                    camera_scale_information.self_scale_robot_y = Convert.ToDouble(data_line[4]);
                    camera_scale_information.self_scale_robot_a = Convert.ToDouble(data_line[5]);

                }
                else
                {
                    camera_scale_information.self_scale_cam_x = 0;
                    camera_scale_information.self_scale_cam_y = 0;
                    camera_scale_information.self_scale_cam_a = 0;
                    camera_scale_information.self_scale_robot_x = 0;
                    camera_scale_information.self_scale_robot_y = 0;
                    camera_scale_information.self_scale_robot_a = 0;
                }

            }
            catch (Exception)
            {

            }
        }


        public void read_camera_attributes(ref CAMERA_SCALE_INFORMATION camera_scale_parameter, int camera)
        {
            try
            {
                HTuple tuple;
                string CamName = "相机" + (camera + 1).ToString();

                string FilePath = Environment.CurrentDirectory + "\\标定\\" + CamName + "\\";
                string FileName = "camera_attribute.tup";

                if (FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadTuple(FilePath + FileName, out tuple);

                    camera_scale_parameter.lens_focal = tuple.TupleSelect(0).ToDArr()[0];
                    camera_scale_parameter.pixel_size_x = tuple.TupleSelect(1).ToDArr()[0];
                    camera_scale_parameter.pixel_size_y = tuple.TupleSelect(2).ToDArr()[0];
                    camera_scale_parameter.image_size_x = tuple.TupleSelect(3).ToIArr()[0];
                    camera_scale_parameter.image_size_y = tuple.TupleSelect(4).ToIArr()[0];
                }
                else
                {
                    camera_scale_parameter.lens_focal = 16;
                    camera_scale_parameter.pixel_size_x = 2.2;
                    camera_scale_parameter.pixel_size_y = 2.2;
                    camera_scale_parameter.image_size_x = 2592;
                    camera_scale_parameter.image_size_y = 1944;
                }

                //组合相机标定信息
                HOperatorSet.TupleConcat(camera_scale_parameter.lens_focal / 1000, 0, out camera_scale_parameter.CameraParam);  //镜头焦距  0：远心镜头
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.pixel_size_x / 1000000, out camera_scale_parameter.CameraParam);  //像元尺寸X
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.pixel_size_y / 1000000, out camera_scale_parameter.CameraParam);  //像元尺寸Y                                        
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_x / 2, out camera_scale_parameter.CameraParam);
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_y / 2, out camera_scale_parameter.CameraParam);
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_x, out camera_scale_parameter.CameraParam);
                HOperatorSet.TupleConcat(camera_scale_parameter.CameraParam, camera_scale_parameter.image_size_y, out camera_scale_parameter.CameraParam);

                //读取标定信息
                FileName = "scale_vector_pos.tup";
                if (FileExist(FilePath, FileName))
                {
                    HOperatorSet.ReadTuple(FilePath + FileName, out camera_scale_parameter.scale_vector_pose);
                }
                else camera_scale_parameter.scale_vector_pose = null;

                read_center_scale_information(ref camera_scale_parameter, camera);
                read_center_scale_information(ref camera_scale_parameter, camera);

            }
            catch (System.Exception ex)
            {

            }
        }

    }
}
