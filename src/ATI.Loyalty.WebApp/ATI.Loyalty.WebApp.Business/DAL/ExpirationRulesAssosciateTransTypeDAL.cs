using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using Entity;
using System.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using HA.HALo.WebApp.Entity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IExpirationRulesAssociateTransTypeDAL" />
    public class ExpirationRulesAssosciateTransTypeDAL: IExpirationRulesAssociateTransTypeDAL
    {
        #region GetAllTransactionTypes
        /// <summary>
        /// Gets all transactions without exp rule.
        /// </summary>
        /// <param name="ExpirationRuleID">The expiration rule identifier.</param>
        /// <returns></returns>
        public DataSet GetAllTransactionsWithoutExpRule(long ExpirationRuleID)
        {
            DataSet dsTrans = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_TransactionTypesWithoutExpirationRules_Get");
            if (ExpirationRuleID != 0)
                db.AddInParameter(dbCommand, "@ExpirationRuleID", DbType.Int64);
            dsTrans = db.ExecuteDataSet(dbCommand);

            return dsTrans;

        }
        #endregion

        #region GetAllTransactionsByExpRuleId
        /// <summary>
        /// Gets all transactions by exp rule identifier.
        /// </summary>
        /// <param name="ExpirationRuleID">The expiration rule identifier.</param>
        /// <returns></returns>
        public DataSet GetAllTransactionsByExpRuleId(long ExpirationRuleID)
        {
            DataSet dsTrans = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExpirationRuleTransactionTypeXRef_Get");
            if(ExpirationRuleID!=0)
                db.AddInParameter(dbCommand, "@ExpirationRuleID", DbType.Int64, ExpirationRuleID);
            dsTrans = db.ExecuteDataSet(dbCommand);

            return dsTrans;

        }
        #endregion
    }
}
