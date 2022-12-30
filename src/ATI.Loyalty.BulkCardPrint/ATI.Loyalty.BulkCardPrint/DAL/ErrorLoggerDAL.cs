using System.Runtime.CompilerServices;
using ATI.Loyalty.Common.Shared;

namespace BulkCardPrintCardPrint.DAL
{
    public static class ErrorLoggerDAL
    {
        #region ErrorLog

        /// <summary>
        /// Method to Log the Errors
        /// </summary>
        /// <param name="logType"></param>
        /// <param name="sourceType"></param>
        /// <param name="logMessage"></param>
        /// <param name="callerMethodName"></param>
        /// <param name="FiilePath"></param>
        /// <param name="lineNumber"></param>
        public static void ErrorLog(string logType, string sourceType, string logMessage, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0)
        {
            LoggingManager.WriteError($"{logType} | {sourceType} | {logMessage}", callerMethodName, FiilePath, lineNumber);
        }
        #endregion
    }
}
