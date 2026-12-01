using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;

namespace vision.Data
{
    public static class DiagnosticLogger
    {
        private static readonly string LogFilePath = @"D:\Vision_Diagnostic_Log.txt";
        private static readonly object _lockObj = new object();

        /// <summary>
        /// 写入诊断日志（带精确时间戳，多线程安全）
        /// </summary>
        public static void WriteLog(string message)
        {
            try
            {
                string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {message}";
                lock (_lockObj)
                {
                    File.AppendAllText(LogFilePath, logLine + Environment.NewLine);
                }
            }
            catch
            {
                // D盘无权限或被占用时不崩溃程序
            }
        }
    }
}
