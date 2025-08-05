using ColposcopeManager.Core.Model;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Logger
{
    public class NLogger : SingleInstance<NLogger>, INLogger
    {
        //private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly ILogger _log;

        private NLogger()
        {
            _log = LogManager.GetLogger("GlobalLogger");
        }
        public bool IsDebugEnabled { get; private set; } = false;

        public void Debug(Exception ex, string message)
        {
            Execute(LogLevel.Debug, ex, message);
        }

        public void Debug(string message)
        {
            Execute(LogLevel.Debug, message);
        }
        public void Error(Exception ex)
        {
            Execute(LogLevel.Error, ex);
        }
        public void Error(Exception ex, string message)
        {
            Execute(LogLevel.Error, ex, message);
        }

        public void Error(string message)
        {
            Execute(LogLevel.Error, message);
        }

        public void Fatal(Exception ex, string message)
        {
            Execute(LogLevel.Fatal, ex, message);
        }

        public void Fatal(string message)
        {
            Execute(LogLevel.Fatal, message);
        }

        public void Info(Exception ex, string message)
        {
            Execute(LogLevel.Info, ex, message);
        }

        public void Info(string message)
        {
            Execute(LogLevel.Info, message);
        }

        public void Warn(Exception ex, string message)
        {
            Execute(LogLevel.Warn, ex, message);
        }

        public void Warn(string message)
        {
            Execute(LogLevel.Warn, message);
        }
        public void Log(string message, MyLogLevel level)
        {
            LogLevel lv = LogLevel.Info;
            switch (level)
            {
                case MyLogLevel.Trace:
                    lv = LogLevel.Trace;
                    break;
                case MyLogLevel.Debug:
                    lv = LogLevel.Debug;
                    break;
                case MyLogLevel.Info:
                    lv = LogLevel.Info;
                    break;
                case MyLogLevel.Warn:
                    lv = LogLevel.Warn;
                    break;
                case MyLogLevel.Error:
                    lv = LogLevel.Error;
                    break;
                case MyLogLevel.Fatal:
                    lv = LogLevel.Fatal;
                    break;
                case MyLogLevel.None:
                    lv = LogLevel.Off;
                    break;
            }
            Execute(lv, message);
        }
        /// <summary>
        /// 是否启用
        /// </summary>
        private bool Enabled(LogLevel level)
        {
            if (level > LogLevel.Debug)
                return true;
            return IsDebugEnabled;
        }

        /// <summary>
        /// 执行
        /// </summary>
        private void Execute(LogLevel level, Exception ex, string message = "")
        {
            if (Enabled(level))
            {
                _log.Log(level, ex, message, null);
            }
        }

        /// <summary>
        /// 执行
        /// </summary>
        private void Execute(LogLevel level, string message)
        {
            if (Enabled(level))
            {
                _log.Log(level, message);
            }
        }
    }
}
