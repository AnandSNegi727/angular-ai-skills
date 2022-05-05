using System;
using System.Runtime.CompilerServices;
using Shared = ATI.Loyalty.Common.Shared;


namespace BalanceLookupWidget.Logging
{
    /// <summary>
    /// Flat file exception and information logger
    /// </summary>
    public class LoggingManager
    {
        /// <summary>
        /// Log Detailed Exception
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="e"></param>
        public static void LogEvent(LogLevel logLevel, Exception e, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0)
        {
            LoggingManager.LogEvent(logLevel, e.ToString(), callerMethodName, FiilePath, lineNumber);
        }

        /// <summary>
        /// Log Simple Exception or Information
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="description"></param>
        public static void LogEvent(LogLevel logLevel, string description, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0)
        {
            switch (logLevel)
            {
                case LogLevel.Error:
                    {
                        Shared.LoggingManager.WriteError(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                case LogLevel.Warn:
                    {
                        Shared.LoggingManager.WriteWarning(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                case LogLevel.Info:
                    {
                        Shared.LoggingManager.WriteInfo(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                default:
                    {
                        Shared.LoggingManager.WriteDebug(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
            }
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
