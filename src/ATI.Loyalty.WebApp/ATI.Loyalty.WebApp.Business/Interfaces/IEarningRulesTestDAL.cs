using ATI.Loyalty.WebApp.Entity;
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
    public interface IEarningRulesTestDAL
    {
        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <returns></returns>
        DataSet GetAllProperty();
        /// <summary>
        /// Gets all game types.
        /// </summary>
        /// <returns></returns>
        DataSet GetAllGameTypes();
        /// <summary>
        /// Gets all rate types.
        /// </summary>
        /// <returns></returns>
        DataSet GetAllRateTypes();
        /// <summary>
        /// Inserts the earning rules.
        /// </summary>
        /// <param name="objEarningRuleInfo">The object earning rule information.</param>
        void InsertEarningRules(EarningRuleInfo objEarningRuleInfo);

    }
}
