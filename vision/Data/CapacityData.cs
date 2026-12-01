using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace vision
{
    class CapacityData
    {

        private static CapacityData _instance = null;
        public static CapacityData GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CapacityData();
                }
                return _instance;
            }
        }
        public struct GLOBAL_STATISTICAL_DATA
        {
            public string date;
            public int total_count;
            public int ok_count;
            public int ng_count;
            public double ok_yield;
        }

        FileOperate FileOP = new FileOperate();


        public GLOBAL_STATISTICAL_DATA[] capacity_statistical_data = new GLOBAL_STATISTICAL_DATA[Memery_Operate.define_camera_no];


        public void save_capacity_statistical_data()
        {
            try
            {
                string FilePath = Environment.CurrentDirectory + "\\Count\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                XDocument XDoc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"));
                XElement root_xel = new XElement("paramater");

                //保存当前日期
                capacity_statistical_data[0].date = DateTime.Now.ToString("yyyy-MM-dd");
                XElement root_data = new XElement("SAVE_DATE");
                XElement xel_data = new XElement("date", capacity_statistical_data[0].date);
                root_data.Add(xel_data);

                XElement root_cam = new XElement("Count");
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    XElement root_cam_temp = new XElement("CAM_" + (i + 1).ToString());

                    XElement total_count = new XElement("total_count", capacity_statistical_data[i].total_count);
                    XElement ok_count = new XElement("ok_count", capacity_statistical_data[i].ok_count);
                    XElement ng_count = new XElement("ng_count", capacity_statistical_data[i].ng_count);
                    XElement ok_yield = new XElement("ok_yield", capacity_statistical_data[i].ok_yield);

                    root_cam_temp.Add(total_count);
                    root_cam_temp.Add(ok_count);
                    root_cam_temp.Add(ng_count);
                    root_cam_temp.Add(ok_yield);

                    root_cam.Add(root_cam_temp);
                }

                root_xel.Add(root_data);
                root_xel.Add(root_cam);
                XDoc.Add(root_xel);

                string FileName = "count.xml";
                XDoc.Save(FilePath + FileName);

            }
            catch (Exception)
            {

            }
        }

        public void read_capacity_statistical_data()
        {
            try
            {
                int count = 0;
                string FilePath = Environment.CurrentDirectory + "\\Count\\";
                string FileName = "count.xml";
                if (FileOP.FileExist(FilePath, FileName))
                {
                    XDocument xDoc = XDocument.Load(FilePath + FileName);
                    var root_xele = xDoc.Root;

                    //read current date
                    var node_data = root_xele.Descendants("SAVE_DATE").FirstOrDefault();
                    if (node_data.Elements().Count() > 0)
                    {
                        capacity_statistical_data[0].date = node_data.Element("date").Value.ToString();
                    }

                    var node_cam = root_xele.Descendants("Count").FirstOrDefault();
                    count = node_cam.Elements().Count();
                    for (int i = 0; i < count; i++)
                    {
                        var node_cam_temp = node_cam.Element("CAM_" + (i + 1).ToString());

                        capacity_statistical_data[i].total_count = Convert.ToInt32(node_cam_temp.Element("total_count").Value.ToString());
                        capacity_statistical_data[i].ok_count = Convert.ToInt32(node_cam_temp.Element("ok_count").Value.ToString());
                        capacity_statistical_data[i].ng_count = Convert.ToInt32(node_cam_temp.Element("ng_count").Value.ToString());
                        capacity_statistical_data[i].ok_yield = Convert.ToDouble(node_cam_temp.Element("ok_yield").Value.ToString());
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public void clear_capacity_statistical_data()
        {
            try
            {
                for (int i = 0; i < Memery_Operate.define_camera_no; i++)
                {
                    capacity_statistical_data[i].total_count = 0;
                    capacity_statistical_data[i].ok_count = 0;
                    capacity_statistical_data[i].ng_count = 0;
                    capacity_statistical_data[i].ok_yield = 0;
                }

                save_capacity_statistical_data();
            }
            catch (Exception)
            {

            }
        }


        public void save_csv_file(int save_path)
        {
            try
            {
                DateTime ts = DateTime.Now;
                string RunData = ts.ToString("yyyy-MM-dd");

                string save_root_path = "D:\\";
                if (save_path == 0) save_root_path = "C:\\";
                else if (save_path == 1) save_root_path = "D:\\";
                else if (save_path == 2) save_root_path = "E:\\";
                else if (save_path == 3) save_root_path = "F:\\";
                else if (save_path == 4) save_root_path = "G:\\";

                string FilePath = save_root_path + "导出数据\\" + RunData + "\\数据\\" + GlobalVariables.global_input_varible.program_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);

                string FileName = "measure_data.csv";

                add_csv_file(FilePath, FileName);

            }
            catch (Exception)
            {
            }
        }

        private void add_csv_file(string FilePath, string FileName)
        {
            try
            {
                XSSFWorkbook workbook = new XSSFWorkbook();
                XSSFSheet newsheet = (XSSFSheet)workbook.CreateSheet("Sheet1");
                ICellStyle cellStyle = workbook.CreateCellStyle();
                XSSFRow newRow = null;
                ICell cell;

                string csv_header = "";

                //写入表头
                if (!FileOP.FileExist(FilePath, FileName))
                {
                    //添加边框
                    cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;    //下边框线
                    cellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;      //左边框线
                    cellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;     //右边框线
                    cellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;       //上边框线

                    for (int i = 0; i < 50; i++)
                    {
                        //csv_header += GlobalVariables.global_csv_head[i] + "\t";
                    }


                    newRow = (XSSFRow)newsheet.CreateRow(0);

                    string[] head = csv_header.Split('\t');
                    for (int i = 0; i < head.Length; i++)
                    {
                        XSSFCell newcell = (XSSFCell)newRow.CreateCell(i);
                        newcell.SetCellValue(head[i]);
                        newcell.CellStyle = cellStyle;
                    }

                    workbook.Write(new FileStream(FilePath + FileName, FileMode.OpenOrCreate, FileAccess.ReadWrite));
                    workbook.Close();

                }

                string csv_data = "";
                for (int i = 0; i < 50; i++)
                {
                    //if (i == 49) csv_data += GlobalVariables.global_csv_data[i];
                    //else csv_data += GlobalVariables.global_csv_data[i] + "\t";

                }

                //需要打开文件
                using (FileStream stream = new FileStream(FilePath + FileName, FileMode.Open, FileAccess.Read))
                {
                    workbook = new XSSFWorkbook(stream);
                }

                // 第二步：创建新数据行
                newsheet = (XSSFSheet)workbook.GetSheetAt(0);

                string[] row_data = csv_data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (row_data.Length > 0)
                {
                    for (int i = 0; i < row_data.Length; i++)
                    {
                        IRow row = newsheet.CreateRow(newsheet.LastRowNum + 1);

                        //写入数据
                        string[] i_data = row_data[i].Split('\t');

                        for (int j = 0; j < i_data.Length; j++)
                        {
                            // 创建单元格样式
                            cellStyle = workbook.CreateCellStyle();
                            cellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;
                            cellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;
                            cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;
                            cellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
                            cellStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Left;
                            cellStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                            cellStyle.FillPattern = FillPattern.SolidForeground;

                            /*if (GlobalVariables.global_csv_flag[j] != 1)
                            {
                                if (GlobalVariables.global_csv_flag[j] == 2) cellStyle.FillForegroundColor = 16;
                                else cellStyle.FillForegroundColor = 17;
                            }
                            else
                            {
                                cellStyle.FillForegroundColor = 9;

                            }*/

                            cell = row.CreateCell(j);
                            cell.CellStyle = cellStyle;
                            cell.SetCellValue(i_data[j]);
                        }
                    }
                }

                //自动设置列宽
                for (int i = 0; i < 50; i++) newsheet.AutoSizeColumn(i);

                // 第三步：写入文件流
                using (FileStream stream = new FileStream(FilePath + FileName, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(stream);
                    workbook.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void add_csv_file(string FilePath, string FileName, string Data)
        {
            try
            {
                XSSFWorkbook workbook = new XSSFWorkbook();
                XSSFSheet newsheet = (XSSFSheet)workbook.CreateSheet("Sheet1");
                ICellStyle cellStyle = workbook.CreateCellStyle();
                XSSFRow newRow = null;

                string csv_header = "";

                //写入表头
                if (!FileOP.FileExist(FilePath, FileName))
                {
                    //添加边框
                    cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;    //下边框线
                    cellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;      //左边框线
                    cellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;     //右边框线
                    cellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;       //上边框线

                    //需要添加表头
                    csv_header = "时间\t报警内容\t备注";

                    newRow = (XSSFRow)newsheet.CreateRow(0);

                    string[] head = csv_header.Split('\t');
                    for (int i = 0; i < head.Length; i++)
                    {
                        XSSFCell newcell = (XSSFCell)newRow.CreateCell(i);
                        newcell.SetCellValue(head[i]);
                        newcell.CellStyle = cellStyle;
                    }

                    workbook.Write(new FileStream(FilePath + FileName, FileMode.OpenOrCreate, FileAccess.ReadWrite));
                    workbook.Close();

                }

                //需要打开文件
                using (FileStream stream = new FileStream(FilePath + FileName, FileMode.Open, FileAccess.Read))
                {
                    workbook = new XSSFWorkbook(stream);
                }

                // 创建单元格样式
                cellStyle = workbook.CreateCellStyle();
                cellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;
                cellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;
                cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;
                cellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
                cellStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Left;
                cellStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                // 第二步：创建新数据行
                newsheet = (XSSFSheet)workbook.GetSheetAt(0);
                IRow row = newsheet.CreateRow(newsheet.LastRowNum + 1);
                ICell cell;

                //写入数据
                string[] i_data = Data.Split('\t');
                for (int i = 0; i < i_data.Length; i++)
                {
                    cell = row.CreateCell(i);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(i_data[i]);
                }

                //自动设置列宽
                for (int i = 0; i < i_data.Length; i++) newsheet.AutoSizeColumn(i);

                // 第三步：写入文件流
                using (FileStream stream = new FileStream(FilePath + FileName, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(stream);
                    workbook.Close();
                }

            }
            catch (Exception ex)
            {
            }
        }

        // 保存CSV文件 是原版保存 使用excel不会报错
        public void write_csv_file(string FilePath, string FileName, string csv_data)
        {
            try
            {
                string csv_header;

                csv_header = "";

                if (!FileOP.FileExist(FilePath, FileName))
                {
                    csv_header = "时间\t报警内容\t备注";

                    //首先保存表头
                    GenerateCSV(FilePath, FileName, csv_header);
                }

                AppendToCSV(FilePath, FileName, csv_data);

            }
            catch (Exception)
            {

            }
        }


        public void GenerateCSV(string FilePath, string FileName, string scv_data)
        {
            var csvContent = new StringBuilder();
            csvContent.AppendLine(scv_data);

            //支持中文
            File.WriteAllText(FilePath + FileName, csvContent.ToString(), Encoding.GetEncoding("GB18030"));

        }

        public void AppendToCSV(string FilePath, string FileName, string csv_data)
        {
            // 定义要追加的内容（确保格式符合 CSV 规范）
            string newLine = csv_data;

            // 方法1：直接追加一行（自动处理换行）
            File.AppendAllText(FilePath + FileName, newLine + Environment.NewLine, Encoding.GetEncoding("GB18030"));

        }

        //保存每次触发的检测数据
        public void write_excel_data(int save_path, string ExcelData, bool reset_date)
        {
            try
            {
                DateTime ts = DateTime.Now;
                string RunData = ts.ToString("yyyy-MM-dd");
                string RunTime = ts.ToString("HH:mm:ss");

                string save_root_path = "D:\\";
                if (save_path == 0) save_root_path = "C:\\";
                else if (save_path == 1) save_root_path = "D:\\";
                else if (save_path == 2) save_root_path = "E:\\";
                else if (save_path == 3) save_root_path = "F:\\";
                else if (save_path == 4) save_root_path = "G:\\";

                string FilePath = save_root_path + "导出数据\\" + RunData + "\\数据\\" + GlobalVariables.global_input_varible.program_name + "\\";
                if (!FileOP.FolderExist(FilePath)) FileOP.CreateFolder(FilePath);
                string FileName = "data.csv";

                //需要清空数据
                if (reset_date) FileOP.DeleteFile(FilePath, FileName);

                if (!FileOP.FileExist(FilePath, FileName))
                {
                    //添加表头
                    FileOP.AppentTxt(FilePath, FileName, "时间\t相机1.总量\t相机1.OK\t相机1.NG\t相机2.总量\t相机2.OK\t相机2.NG\t\t");

                }

                FileOP.AppentTxt(FilePath, FileName, RunTime + "\t" + ExcelData + "\t\t");

            }
            catch (System.Exception ex)
            {

            }
        }
        public void write_alarm_information(int camera, string alarm_data, string notes)
        {
            try
            {
                if (alarm_data == "") return;

                DateTime ts = DateTime.Now;

                string RunData = ts.ToString("yyyy-MM-dd");
                string RunTime = ts.ToString("HH:mm:ss");
                string CamName = "相机" + (camera + 1).ToString();

                string filepath = "D:\\生产信息\\" + RunData + "\\" + CamName + "\\";
                if (!FileOP.FolderExist(filepath)) FileOP.CreateFolder(filepath);
                string filename = "production .csv";

                add_csv_file(filepath, filename, RunData + " " + RunTime + "\t" + alarm_data + "\t" + notes);
            }
            catch (Exception)
            {


            }
        }


        public void write_log_information(string log_data)
        {
            try
            {
                if (log_data == "") return;

                DateTime ts = DateTime.Now;

                string RunData = ts.ToString("yyyy-MM-dd");
                string RunTime = ts.ToString("HH:mm:ss");

                string filepath = "D:\\RUN_LOG\\" + RunData + "\\";

                if (!FileOP.FolderExist(filepath)) FileOP.CreateFolder(filepath);

                string filename = "_log.txt";
                FileOP.AppentTxt(filepath, filename, RunTime +"----------->"+  log_data);

            }
            catch (System.Exception ex)
            {

            }
        }


    }
}
