using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IExpirationRulesAssociateTransTypeDAL
    {
        /// <summary>
        /// Gets all transactions without exp rule.
        /// </summary>
        /// <param name="ExpirationRuleID">The expiration rule identifier.</param>
        /// <returns></returns>
        DataSet GetAllTransactionsWithoutExpRule(long ExpirationRuleID);
        /// <summary>
        /// Gets all transactions by exp rule identifier.
        /// </summary>
        /// <param name="ExpirationRuleID">The expiration rule identifier.</param>
        /// <returns></returns>
        DataSet GetAllTransactionsByExpRuleId(long ExpirationRuleID);

    }
}
