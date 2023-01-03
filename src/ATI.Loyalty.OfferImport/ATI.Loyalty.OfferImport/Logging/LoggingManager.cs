using System;
using System.Diagnostics;
using ATI.Loyalty.Common.Shared;
namespace ATI.Loyalty.OfferImport.Logging
{
    public class LoggingManager
    {
        /// <summary>
        ///  This method will log all the warning messages. To disable warning messages, change the logging setting 
        ///  for WARNING category
        /// </summary>
        /// <param name="value"></param>
        private static void WriteWarning(object logMessage, string entityName = null, long? entityId = null)
        {
            string message = $"{entityName} | {logMessage.ToString()} ";
            WriteToDefaultLog(message, TraceEventType.Warning);
        }

        public static Action<object, TraceEventType> WriteToDefaultLog { get; set; } = 
            (value, severity) =>
                {
                    switch (severity)
                    {
                        case TraceEventType.Verbose:
                            LoggingManagerSerilog.Log.Verbose(value.ToString());
                            break;
                        case TraceEventType.Information:
                            LoggingManagerSerilog.Log.Information(value.ToString());
                            break;
                        case TraceEventType.Error:
                            LoggingManagerSerilog.Log.Error(value.ToString());
                            break;
                        case TraceEventType.Warning:
                            LoggingManagerSerilog.Log.Warning(value.ToString());
                            break;
                        default:
                            LoggingManagerSerilog.Log.Information(value.ToString());
                            break;
                    }
                };

        /// <summary>
        ///  This method will log all the debug messages. To disable debug messages, change the logging setting 
        ///  for DEBUG category
        /// </summary>
        /// <param name="value"></param>
        public static void WriteDebug(object logMessage, string entityName = null, long? entityId = null)
        {
            string message = $"{entityName} | {logMessage.ToString()} ";
            WriteToDefaultLog(message, TraceEventType.Verbose);
        }

        /// <summary>
        ///  This method will log all the error messages. It also make event log entry in MGM.CDC log source. To disable error messages, change the logging setting 
        ///  for ERROR category
        /// </summary>
        /// <param name="value"></param>
        public static void WriteError(object logMessage, string entityName = null, long? entityId = null)
        {
            string message = $"{entityName} | {logMessage.ToString()} ";
            WriteToDefaultLog(message,TraceEventType.Error);
        }

        /// <summary>
        ///  This method will log all the error messages. It also make event log entry in MGM.CDC log source. To disable error messages, change the logging setting 
        ///  for ERROR category
        /// </summary>
        /// <param name="value"></param>
        public static void WriteError(object logMessage, Exception exp, string entityName = null, long? entityId = null)
        {
            string message = $"{entityName} | {logMessage.ToString()} Exception Message: {exp.Message} Exception: {exp.ToString()}";
            WriteToDefaultLog(message + " Mesg: " + exp.Message + " Stack:" + exp.StackTrace, TraceEventType.Error);
        }

        /// <summary>
        ///  This method will log all the info messages. To disable info messages, change the logging setting 
        ///  for INFO category
        /// </summary>
        /// <param name="value"></param>
        public static void WriteInfo(object logMessage, string entityName = null, long? entityId = null)
        {
            string message = $"{entityName} | {logMessage.ToString()} ";
            WriteToDefaultLog(message, TraceEventType.Information);
        }

        /// <summary>
        ///  This method will log all the info messages. To disable info messages, change the logging setting 
        ///  for INFO category
        /// </summary>
        /// <param name="value"></param>
        public static void WriteErrorForMonitor(Exception ex)
        {
            Microsoft.Practices.EnterpriseLibrary.Logging.Logger.Write(ex.Message + "\n" + ex.StackTrace, "MonitorDefault", -1, 0, TraceEventType.Error);
        }
    }
}
