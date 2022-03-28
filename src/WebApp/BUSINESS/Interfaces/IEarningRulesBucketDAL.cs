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
    public interface IEarningRulesBucketDAL
    {
        /// <summary>
        /// Gets the earning rules.
        /// </summary>
        /// <returns></returns>
        DataSet GetEarningRules();
       
        /// <summary>
        /// Gets the specific earning rules.
        /// </summary>
        /// <param name="lEaringRuleId">The l earing rule identifier.</param>
        /// <returns></returns>
        DataSet GetSpecificEarningRules(long lEaringRuleId);
        /// <summary>
        /// Deletes the earning rules.
        /// </summary>
        /// <param name="lEaringRuleId">The l earing rule identifier.</param>
        /// <returns></returns>
        int DeleteEarningRules(long lEaringRuleId);

    }
}
