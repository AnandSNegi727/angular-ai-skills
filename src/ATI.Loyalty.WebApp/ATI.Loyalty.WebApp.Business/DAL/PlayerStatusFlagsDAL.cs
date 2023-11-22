using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BUSINESS.Config;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Entity;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Shared;
using System.Transactions;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Reflection;

namespace ATI.Loyalty.WebApp.Business
{
   public class PlayerStatusFlagsDAL
    {
        #region PlayerStatusFlags
        public DataSet GetPlayerStatusFlagsList(long playerid)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_FlagType_GetAll");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerStatusFlagsList", "PlayerStatusFlagsDAL", ex.Message);
            }

            return dsSysnc;

        }

        public List<PlayerFlag> GetPlayerFlagsDetail(long playerid, int flagTypeId, bool fetchHistory)
        {
            List<PlayerFlag> flagDetails = new List<PlayerFlag>();
            DataSet dsPlayerFlagDetails = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerFlagType_sel");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@FlagTypeID", DbType.Int64, flagTypeId);
            db.AddInParameter(dbCommand, "@PlayerHistoryFlag", DbType.Boolean, fetchHistory);            
            try
            {
                dsPlayerFlagDetails = db.ExecuteDataSet(dbCommand);
                flagDetails = ConversionHelper.ConvertDataTableToList<PlayerFlag>(dsPlayerFlagDetails.Tables[0]);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return flagDetails;
        }

        public  long UpdatePlayerStatusFlags(PlayerStatusFlags playerStatusFlag)
        {
            long flagTypeId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerFlagType_InsUpd"))
                    {
                        db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerStatusFlag.PlayerId);
                        db.AddInParameter(dbCommand, "@FlagTypeID", DbType.Int64, playerStatusFlag.FlagTypeID);
                        db.AddInParameter(dbCommand, "@Active", DbType.Boolean, playerStatusFlag.Active);
                        db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, playerStatusFlag.CreatedBy);
                        db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                        db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, playerStatusFlag.sourcePropertyID);
                        db.AddInParameter(dbCommand, "@userId", DbType.String, playerStatusFlag.userId);
                        db.AddInParameter(dbCommand, "@authorizerID", DbType.String, playerStatusFlag.authorizerID);
                        db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);

                        flagTypeId = DBUtil.Parse<Int64>(db.ExecuteScalar(dbCommand));
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "PlayerStatusFlagsDAL", ex.Message);

            }                    
           
            return flagTypeId;
        }
        # endregion
    }
}