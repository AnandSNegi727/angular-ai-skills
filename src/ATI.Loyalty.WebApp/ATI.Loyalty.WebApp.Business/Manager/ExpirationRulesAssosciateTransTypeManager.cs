using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class ExpirationRulesAssosciateTransTypeManager
    {
        #region Private variables
        /// <summary>
        /// The expiration rules associate trans type dal
        /// </summary>
        private readonly IExpirationRulesAssociateTransTypeDAL _expirationRulesAssociateTransTypeDAL = null;
        #endregion

        #region constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRulesAssosciateTransTypeManager" /> class.
        /// </summary>
        public ExpirationRulesAssosciateTransTypeManager()
        {
            _expirationRulesAssociateTransTypeDAL = new ExpirationRulesAssosciateTransTypeDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRulesAssosciateTransTypeManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ExpirationRulesAssosciateTransTypeManager(IExpirationRulesAssociateTransTypeDAL _dbop)
        {
            _expirationRulesAssociateTransTypeDAL = _dbop;
        }
        #endregion

        #region GetAllTransactionTypes
        /// <summary>
        /// Gets all transactions without exp rule.
        /// </summary>
        /// <param name="ExpirationRuleID">The expiration rule identifier.</param>
        /// <returns></returns>
        public DataSet GetAllTransactionsWithoutExpRule(long ExpirationRuleID)
        {
            return _expirationRulesAssociateTransTypeDAL.GetAllTransactionsWithoutExpRule(ExpirationRuleID);
        }
        #endregion

        #region GetAllTransactionsByExpRuleId
        /// <summary>
        /// Gets all transactions by exp rule identifier.
        /// </summary>
        /// <param name="ExpirationRuleId">The expiration rule identifier.</param>
        /// <returns></returns>
        public DataSet GetAllTransactionsByExpRuleId(long ExpirationRuleId)
        {
            return _expirationRulesAssociateTransTypeDAL.GetAllTransactionsByExpRuleId(ExpirationRuleId);
        }
        #endregion
       
    }
}
