using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface ITierExpirationTestDAL
    {
        /// <summary>
        /// Inserts the tier expiration rules.
        /// </summary>
        /// <param name="objTierExpirationRuleInfo">The object tier expiration rule information.</param>
        /// <returns></returns>
        bool InsertTierExpirationRules(TierExpirationRuleInfo objTierExpirationRuleInfo);
    }
}
