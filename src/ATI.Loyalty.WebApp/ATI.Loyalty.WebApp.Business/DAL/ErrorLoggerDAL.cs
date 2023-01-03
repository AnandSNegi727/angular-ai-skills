using ATI.Loyalty.Common.Shared;
using System.Configuration;
using System.Data;

namespace ATI.Loyalty.WebApp.Business
{
	public static class ErrorLoggerDAL
	{
		#region Private Constants

		private const string USP_UC_L_ERRORLOG_STATUS_UPDATE = "[USP_UC_L_ErrorLog_Status_Update]";
		private const string PARAM_ERROR_LOG_ID = "@ErrorLogID";
		private const string PARAM_CLEARED = "@Cleared";

		#endregion Private Constants

		#region Methods

		/// <summary>
		///  ERROR LOG DETAILS
		/// </summary>
		/// <param name="sessionId"></param>
		/// <param name="application"></param>
		/// <param name="UpdatedBy"></param>
		/// <param name="module"></param>
		/// <param name="method"></param>
		/// <param name="errorCommand"></param>
		/// <param name="errorDescription"></param>
		/// <param name="stackTrace"></param>
		public static void ErrorLog(string LogType, string SourceType, string LogMessage)
		{
			LoggingManagerSerilog.Log.Error($"{LogType} | {SourceType} | {LogMessage}");

			var dbLoggingEnabled = ConfigurationManager.AppSettings.Get("DataBaseLogging");
			if (!string.IsNullOrEmpty(dbLoggingEnabled) && dbLoggingEnabled.Equals("true", System.StringComparison.InvariantCultureIgnoreCase))
			{
				ATI.Loyalty.Common.Data.CoreCommonErrorLoggerDAL.ErrorLog(LogType, SourceType, LogMessage);
			}
		}

		/// <summary>
		/// Gets the error log details.
		/// </summary>
		/// <returns></returns>
		public static DataSet GetErrorLogDetails()
		{
			return ATI.Loyalty.Common.Data.CoreCommonErrorLoggerDAL.GetErrorLogDetails();
		}

		/// <summary>
		/// Errors the log update.
		/// </summary>
		/// <param name="ln_ErrorLogID">The ln error log identifier.</param>
		/// <param name="bl_Cleared">if set to <c>true</c> [bl cleared].</param>
		public static void ErrorLogUpdate(long ln_ErrorLogID, bool bl_Cleared)
		{
			ATI.Loyalty.Common.Data.CoreCommonErrorLoggerDAL.ErrorLogUpdate(ln_ErrorLogID, bl_Cleared);
		}

		#endregion Methods
	}
}