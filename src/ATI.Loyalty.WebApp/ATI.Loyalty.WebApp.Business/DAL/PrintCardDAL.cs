using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class PrintCardDAL: IPrintCardDAL
    {
        private const string CHECKPLAYERDAILYPRINTLIMIT = "USP_UC_PL_CheckPlayerDailyPrintLimit";
        private const string PLAYERID = "PlayerId";
        private const string PROPERTYID = "PropertyID";
        private const string REISSUE = "ReIssue";
        private const string CHKDAILYLIMIT = "CheckPlayerDailyPrintLimit";
        private const string PRINTCARDDAL = "PrintCardDAL";
        #region GetPrintcardDetails
        /// <summary>
        /// Get Printcard details
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPrintcardDetails(long PlayerId)
        {
            DataSet dsPrintCard = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_PL_CardRePrint_GetAll");
            if (PlayerId > 0)
                db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, PlayerId);
            else
                db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, DBNull.Value);
            try
            {
                dsPrintCard = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPrintcardDetails", PRINTCARDDAL, ex.Message);
            }
            return dsPrintCard;
        }

        /// <summary>
        /// Gets the print template formate.
        /// </summary>
        /// <param name="lnFormId">The ln form identifier.</param>
        /// <returns></returns>
        public DataSet GetPrintTemplateFormate(long lnFormId)
        {
            DataSet dsPrintCard = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_X_Form_Get");
            db.AddInParameter(Dbcmd, "FormId", DbType.Int64, lnFormId);

            try
            {
                dsPrintCard = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPrintTemplateFormate", PRINTCARDDAL, ex.Message);
            }
            return dsPrintCard;
        }

        /// <summary>
        /// Gets the card suffix.
        /// </summary>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <returns></returns>
        public DataSet GetCardSuffix(long lnPlayerID)
        {
            DataSet dsPrintCard = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_PL_Card_GetCardSuffix");
            db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, lnPlayerID);

            try
            {
                dsPrintCard = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCardSuffix", PRINTCARDDAL, ex.Message);
            }
            return dsPrintCard;
        }
        #endregion

        #region InsertPrintCardDetails
        
        /// <summary>
        /// Checks the player daily print limit.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns></returns>
        public int CheckPlayerDailyPrintLimit(long PlayerId, long PropertyId, bool IsReIssue = false)
        {
            DataSet dsPrintCardLimit = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand(CHECKPLAYERDAILYPRINTLIMIT);
            if (PlayerId > 0)
                db.AddInParameter(Dbcmd, PLAYERID, DbType.Int64, PlayerId);
            else
                db.AddInParameter(Dbcmd, PLAYERID, DbType.Int64, DBNull.Value);
            if (PropertyId > 0)
                db.AddInParameter(Dbcmd, PROPERTYID, DbType.Int64, PropertyId);
            else
                db.AddInParameter(Dbcmd, PROPERTYID, DbType.Int64, DBNull.Value);
            db.AddInParameter(Dbcmd, REISSUE, DbType.Boolean, IsReIssue);
            try
            {
                dsPrintCardLimit = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(CHKDAILYLIMIT, PRINTCARDDAL, ex.Message);
            }
            return Convert.ToInt32(dsPrintCardLimit.Tables[0].Rows[0][0]);

        }

        /// <summary>
        /// Gets the system messages.
        /// </summary>
        /// <param name="MessageConfigID">The message configuration identifier.</param>
        /// <returns></returns>
        public string GetSystemMessages(long MessageConfigID)
        {
            string StrMessage = "";
            DataSet dsPrintCardLimit = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_X_SystemMessage_GetFirst");
            if (MessageConfigID > 0)
                db.AddInParameter(Dbcmd, "MessageConfigID", DbType.Int64, MessageConfigID);
            else
                db.AddInParameter(Dbcmd, PLAYERID, DbType.Int64, DBNull.Value);
            try
            {
                dsPrintCardLimit = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSystemMessages", PRINTCARDDAL, ex.Message);
            }
            if (dsPrintCardLimit.Tables.Count > 0)
            {
                if (dsPrintCardLimit.Tables[0].Rows.Count > 0)
                {
                    StrMessage = Convert.ToString(dsPrintCardLimit.Tables[0].Rows[0]["SystemMessage"]);
                }
            }
            return StrMessage;
        }

        #endregion

        /// <summary>
        /// Prints the card count.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public int PrintCardCount(long PlayerID)
        {
            int result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Card_GetActiveCount");
            db.AddInParameter(dbCommand, "@playerID", DbType.Int64, PlayerID);
            try
            {
                result = Convert.ToInt32(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PrintCardCount", PRINTCARDDAL, ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the card track data.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="isReissue">if set to <c>true</c> [is reissue].</param>
        /// <returns></returns>
        public DataSet GetCardTrackData(long propertyId, long playerId, bool isReissue = false)
        {
            DataSet dsResult = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_CardPrintInfo_GetTrackInfo");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@IsReissue", DbType.Boolean, isReissue);
            try
            {
                dsResult = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCardTrackData", PRINTCARDDAL, ex.Message);
            }
            return dsResult;
        }
    }
}