using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using GiftPointsRedemptionClient.Entities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using GiftPointsRedemptionClient.Common;
using ATI.Loyalty.Common.Shared;

namespace GiftPointsRedemptionClient.DAL
{
    /// <summary>
    /// Error Logger Data Access Layer
    /// </summary>
    public static class ErrorLoggerDal
    {
        #region ErrorLog

        /// <summary>
        /// Method to Log the Errors
        /// </summary>
        /// <param name="logType"></param>
        /// <param name="sourceType"></param>
        /// <param name="logMessage"></param>
        public static void ErrorLog(string logType, string sourceType, string logMessage)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.OasisLoyaltyDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_L_ErrorLog_Insert");
                db.AddInParameter(dbCommand, "@LogType", DbType.AnsiString, logType);
                db.AddInParameter(dbCommand, "@SourceType", DbType.AnsiString, sourceType);
                db.AddInParameter(dbCommand, "@LogMessage", DbType.AnsiString, logMessage);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                db.AddInParameter(dbCommand, "@LogDateTime", DbType.DateTime, DateTime.Now);

                db.ExecuteNonQuery(dbCommand);
            }
            catch (SqlException)
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgException;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.Exceptions;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgException;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);      
            }
        }
        #endregion
    }
}