using Entity;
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
    /// <summary>
    /// 
    /// </summary>
    public interface IExpirationRuleBucketDAL
    {
        /// <summary>
        /// Gets the expiration rules.
        /// </summary>
        /// <returns></returns>
        DataSet GetExpirationRules();

        DataSet GetExpirationSchedule(long balanceExpirationRuleId);

        short InsertExpirationRule(Ati.Buckets.Models.BO.ExpirationRule expirationRule, int userId, long menuId, bool IsUpdate);

        long InsertExpirationSchedule(Ati.Buckets.Models.BO.ExpirationSchedule expirationSchedule, int userId, long menuId, bool IsUpdate);
        
        /// <summary>
        /// Gets the expiration method.
        /// </summary>
        /// <returns></returns>
        DataSet GetExpirationMethod();
        /// <summary>
        /// Gets the specific expiration rules.
        /// </summary>
        /// <param name="lExpirationRuleId">The l expiration rule identifier.</param>
        /// <returns></returns>
        DataSet GetSpecificExpirationRules(long lExpirationRuleId);
        /// <summary>
        /// Gets the expiration rule transaction types.
        /// </summary>
        /// <param name="l_ExpirationRuleId">The l expiration rule identifier.</param>
        /// <returns></returns>
        IDataReader GetExpirationRuleTransactionTypes(long l_ExpirationRuleId);
              
        /// <summary>
        /// Inserts the expiration rules.
        /// </summary>
        /// <param name="objExpirationRuleInfo">The object expiration rule information.</param>
        long InsertExpirationRules(ExpirationRuleInfo objExpirationRuleInfo);

        long InsertExpirationTVP(List<ExpirationRuleInfo> expirationRuleList, long userId);

        /// <summary>
        /// Gets bucket seed expiration ranges
        /// </summary>
        /// <param name="expirationRuleId">The expiration rule identifier</param>
        IDataReader GetSeedBuckeRanges(Int16 expirationRuleId);

        Int16 InsertExpirationBucketSeeding(Ati.Buckets.Models.BO.ExpirationBucketSeeding expirationBucketSeeding, int userId, long menuId, bool IsUpdate);
        Int16 InsertExpirationConfigRange(Ati.Buckets.Models.BO.ExpirationBucketSeeding expirationBucketSeeding, int userId, long menuId, bool IsUpdate);

        DataSet GetBucketExpirationSeeding(long balanceExpirationRuleId);
       int BucketSeedingDeletePlayers(short balanceExpirationRuleID, DataTable dtPlayers);
    }
}
