
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using log4net;
using log4net.Config;
namespace Bp.LogHelper
{
    public static class LogHelper
    {

        private static ILog log;

        static LogHelper()
        {
            XmlConfigurator.ConfigureAndWatch(new FileInfo(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile));
            log = LogManager.GetLogger(typeof(LogHelper));
        }

        public static void Debug(object message)
        {
            if(log.IsDebugEnabled)
            {
                log.Debug(message);
            }
            
        }

        public static void DebugFormatted(string format, params object[] args)
        {
            if(log.IsDebugEnabled)
            {
                log.DebugFormat(format, args);
            }
            
        }

        public static void Info(object message)
        {
            if(log.IsInfoEnabled)
            {
                log.Info(message);
            }
            
        }

        public static void InfoFormatted(string format, params object[] args)
        {
            if(log.IsInfoEnabled)
            {
                log.InfoFormat(format, args);
            }
            
        }

        public static void Warn(object message)
        {
            if(log.IsWarnEnabled)
            {
                log.Warn(message);
            }
            
        }

        public static void Warn(object message, Exception exception)
        {
            if(log.IsWarnEnabled)
            {
                log.Warn(message, exception);
            }
            
        }

        public static void WarnFormatted(string format, params object[] args)
        {
            if(log.IsWarnEnabled)
            {
                log.WarnFormat(format, args);
            }
            
        }

        public static void Error(object message)
        {
            if(log.IsErrorEnabled)
            {
                log.Error(message);
            }
           
        }

        public static void Error(object message, Exception exception)
        {
            if(log.IsErrorEnabled)
            {
                log.Error(message, exception);
            }
           
        }

        public static void ErrorFormatted(string format, params object[] args)
        {
            if(log.IsErrorEnabled)
            {
                log.ErrorFormat(format, args);
            }
            
        }

        public static void Fatal(object message)
        {
            if(log.IsFatalEnabled)
            {
                log.Fatal(message);
            }
            
        }

        public static void Fatal(object message, Exception exception)
        {
            if(log.IsFatalEnabled)
            {
                log.Fatal(message, exception);
            }
            
        }

        public static void FatalFormatted(string format, params object[] args)
        {
            if(log.IsFatalEnabled)
            {
                log.FatalFormat(format, args);
            }
            
        }

      
    }
}