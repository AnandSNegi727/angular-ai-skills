using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IExpirationRuleTestDAL
    {
        /// <summary>
        /// Inserts the expiration rules.
        /// </summary>
        /// <param name="objExpirationRuleInfo">The object expiration rule information.</param>
        void InsertExpirationRules(ExpirationRuleInfo objExpirationRuleInfo);
    }
}
