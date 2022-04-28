using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IEarningRulesBucketDAL" />
    public class EarningRulesBucketDAL: IEarningRulesBucketDAL
    {
        #region Get Function
        /// <summary>
        /// Function to return the EarningRules Details
        /// </summary>
        /// <returns>
        /// DataSet
        /// </returns>
        public DataSet GetEarningRules()
        {
            DataSet dsEarningRules = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EarningRule_Get");
            dsEarningRules = db.ExecuteDataSet(dbCommand);
            return dsEarningRules;
        }

        /// <summary>
        /// Gets the specific earning rules.
        /// </summary>
        /// <param name="lEaringRuleId">The l earing rule identifier.</param>
        /// <returns></returns>
        public DataSet GetSpecificEarningRules(long lEaringRuleId)
        {
            DataSet dsEarningRules = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EarningRule_Get");
            db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int64,lEaringRuleId);
            dsEarningRules = db.ExecuteDataSet(dbCommand);
            return dsEarningRules;
        }
        /// <summary>
        /// Deletes the earning rules.
        /// </summary>
        /// <param name="lEaringRuleId">The l earing rule identifier.</param>
        /// <returns></returns>
        public int DeleteEarningRules(long lEaringRuleId)
        {
            int ret = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EarningRule_Delete_New");
                db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int64, lEaringRuleId);
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteEarningRules", "EarningRulesBucketDAL", ex.Message);
            }
            return ret;
        }
        #endregion
    }
}
