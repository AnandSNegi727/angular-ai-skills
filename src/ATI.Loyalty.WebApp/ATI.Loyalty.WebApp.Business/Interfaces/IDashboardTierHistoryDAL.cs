using ATI.Loyalty.WebApp.Business;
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
    public interface IDashboardTierHistoryDAL
    {
        /// <summary>
        /// Gets the tier history.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        List<TierHistory> GetTierHistory(long PlayerID);

    }
}
