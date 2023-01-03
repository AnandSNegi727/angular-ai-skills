
namespace ATI.Loyalty.OfferImport.DAL
{
    public static class ErrorLoggerDal
    {
        #region ErrorLog
        public static void ErrorLog(string logType, string sourceType, string logMessage)
        {
            Logging.LoggingManager.WriteError(logMessage, $"{sourceType} | {logType}");       
        }
        #endregion
    }
}
