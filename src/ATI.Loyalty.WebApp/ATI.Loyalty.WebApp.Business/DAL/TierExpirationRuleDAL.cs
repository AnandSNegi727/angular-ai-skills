using System;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp.Business
{
    public class TierExpirationRuleDAL
    {
        public static DataSet GetTierExpirationRule(long ln_TierExpirationRuleID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_TierExpirationRule_Get");
            if (ln_TierExpirationRuleID != 0)
                db.AddInParameter(dbCommand, "@TierExpirationRuleID", DbType.Int32, ln_TierExpirationRuleID);
            
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierExpirationRule", "TierExpirationRuleDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetAllTierExpirationRule(long ln_TierExpirationRuleID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_TierExpirationRule_Get");
            if (ln_TierExpirationRuleID == 0)
                db.AddInParameter(dbCommand, "@TierExpirationRuleID", DbType.Int32, ln_TierExpirationRuleID);

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierExpirationRule", "TierExpirationRuleDAL", ex.Message);
            }
            return ds;
        }
    }
}