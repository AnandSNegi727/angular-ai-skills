using System;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using Entity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IManualTierExpirationDAL" />
    public class ManualTierExpirationDAL: IManualTierExpirationDAL
    {
        #region Insert UPDATE DELTE
        /// <summary>
        /// Tiers the expiration batch insert.
        /// </summary>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public long TierExpirationBatchInsert(string createdBy)
        {
            long retVal = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_TierExpirationBatch_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@createdBy", DbType.String, createdBy);
                retVal = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TierExpirationBatchInsert", "ManualTierExpirationDAL", ex.Message);
            }
            return retVal;
        }

        /// <summary>
        /// Cancels the tier expiration process.
        /// </summary>
        /// <param name="batchId">The batch identifier.</param>
        public void CancelTierExpirationProcess(long batchId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_CancelTierExpirationProcess");
            try
            {
                db.AddInParameter(dbCommand, "@BatchNumber", DbType.Int64, batchId);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CancelTierExpirationProcess", "ManualTierExpirationDAL", ex.Message);
            }
        }

        /// <summary>
        /// Reprocesses the failed process.
        /// </summary>
        /// <param name="batchId">The batch identifier.</param>
        public void ReprocessFailedProcess(long batchId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_ReprocessTierExpiration");
            try
            {
                db.AddInParameter(dbCommand, "@BatchNumber", DbType.Int64, batchId);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReprocessFailedProcess", "ManualTierExpirationDAL", ex.Message);
            }
        }
        #endregion

        #region Get
        /// <summary>
        /// Lasts the running batch status.
        /// </summary>
        /// <returns></returns>
        public bool LastRunningBatchStatus()
        {
            bool isValid = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierExpirationBatch_GetLatestStatus");

            try
            {
                isValid = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LastRunningBatchStatus", "ManualTierExpirationDAL", ex.Message);
            }
            return isValid;
        }

        /// <summary>
        /// Lasts the running error status.
        /// </summary>
        /// <returns></returns>
        public bool LastRunningErrorStatus()
        {
            bool isValid = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierExpirationDetail_ErrorStatus");

            try
            {
                isValid = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LastRunningErrorStatus", "ManualTierExpirationDAL", ex.Message);
            }
            return isValid;

        }

        /// <summary>
        /// Lasts the running batch identifier.
        /// </summary>
        /// <returns></returns>
        public long LastRunningBatchID()
        {
            long BatchID = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierExpirationBatch_GetLatestId");

            try
            {
                BatchID = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LastRunningBatchID", "ManualTierExpirationDAL", ex.Message);
            }
            return BatchID;
        }

        /// <summary>
        /// Gets the tier expiration detail by batch identifier.
        /// </summary>
        /// <param name="BatchID">The batch identifier.</param>
        /// <returns></returns>
        public DataSet GetTierExpirationDetail_ByBatchID(long BatchID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierExpirationDetail_GetByBatchId");
                db.AddInParameter(dbCommand, "@BatchID", DbType.Int64, BatchID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LastRunningBatchID", "ManualTierExpirationDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Checks the tier expiration.
        /// </summary>
        /// <returns></returns>
        public bool CheckTierExpiration()
        {
            bool isValid = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_TierExpiration_Exist");

            try
            {
                isValid = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckTierExpiration", "ManualTierExpirationDAL", ex.Message);
            }
            return isValid;
        }

        /// <summary>
        /// Gets the manual tier expiratin configuration value.
        /// </summary>
        /// <returns></returns>
        public DataSet GetManualTierExpiratinConfigValue()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsManualTier = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_ManualTierExpirationConfigValue_Get");
                dsManualTier = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetManualTierExpiratinConfigValue", "ManualTierExpirationDAL", ex.Message);
            }
            return dsManualTier;
        }


        #endregion
    }
}
