using ATI.Loyalty.Common.Shared;

namespace ATI.BulkUpdateUtility.Logger
{
    public static class LoggingManagerBulkUpload
    {
        public static void LogError(string logType, string sourceType, string logMessage)
        {
            LoggingManagerSerilog.Log.Error($"{logType} | {sourceType} | {logMessage}");

        }
    }
}
