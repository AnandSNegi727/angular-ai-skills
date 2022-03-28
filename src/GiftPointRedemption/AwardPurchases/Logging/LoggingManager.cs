using System;
using System.Text;
using log4net;

namespace GiftPointsRedemptionClient.Logging
{
    /// <summary>
    /// Flat file exception and information logger
    /// </summary>
    public class LoggingManager
    {
        private static readonly ILog InfoLogger;
        private static readonly ILog ExceptionLogger;

        /// <summary>
        /// Initialize Logging Manager Instance
        /// </summary>
        static LoggingManager()
        {
            InfoLogger = LogManager.GetLogger("DebugFileAppender");
            ExceptionLogger = LogManager.GetLogger("ExceptionFileAppender");

            log4net.Config.XmlConfigurator.Configure();
        }

        /// <summary>
        /// Log Detailed Exception
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="e"></param>
        public static void LogEvent(LogLevel logLevel, Exception e)
        {
            var s = new StringBuilder();
            while (e != null)
            {
                s.AppendLine("Exception type: " + e.GetType().FullName);
                s.AppendLine("Message       : " + e.Message);
                s.AppendLine("Stacktrace:");
                s.AppendLine(e.StackTrace);
                s.AppendLine();
                e = e.InnerException;
            }
            LogEvent(logLevel, s.ToString());
        }

        /// <summary>
        /// Log Simple Exception or Information
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="description"></param>
        public static void LogEvent(LogLevel logLevel, string description)
        {
            if (logLevel == LogLevel.Info)
                InfoLogger.Info(logLevel + " : " + description);
            if (logLevel == LogLevel.Error)
                ExceptionLogger.Error(logLevel + " : " + description);
        }
    }

    /// <summary>
    /// Type of Log Levels 
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// Log level Critical
        /// </summary>
        Critical = 1,
        /// <summary>
        /// Log level Error
        /// </summary>
        Error = 2,
        /// <summary>
        /// Log level Warning
        /// </summary>
        Warn = 3,
        /// <summary>
        /// Log level Information
        /// </summary>
        Info = 4,
        /// <summary>
        /// Log level Debug
        /// </summary>
        Debug = 5,
        /// <summary>
        /// Log level All
        /// </summary>
        All = 6,
    };
}
