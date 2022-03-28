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
    public interface IManualTierExpirationDAL
    {
        /// <summary>
        /// Tiers the expiration batch insert.
        /// </summary>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        long TierExpirationBatchInsert(string createdBy);
        /// <summary>
        /// Cancels the tier expiration process.
        /// </summary>
        /// <param name="batchId">The batch identifier.</param>
        void CancelTierExpirationProcess(long batchId);
        /// <summary>
        /// Reprocesses the failed process.
        /// </summary>
        /// <param name="batchId">The batch identifier.</param>
        void ReprocessFailedProcess(long batchId);
        /// <summary>
        /// Lasts the running batch status.
        /// </summary>
        /// <returns></returns>
        bool LastRunningBatchStatus();
        /// <summary>
        /// Lasts the running error status.
        /// </summary>
        /// <returns></returns>
        bool LastRunningErrorStatus();
        /// <summary>
        /// Lasts the running batch identifier.
        /// </summary>
        /// <returns></returns>
        long LastRunningBatchID();
        /// <summary>
        /// Gets the tier expiration detail by batch identifier.
        /// </summary>
        /// <param name="BatchID">The batch identifier.</param>
        /// <returns></returns>
        DataSet GetTierExpirationDetail_ByBatchID(long BatchID);
        /// <summary>
        /// Checks the tier expiration.
        /// </summary>
        /// <returns></returns>
        bool CheckTierExpiration();
        /// <summary>
        /// Gets the manual tier expiratin configuration value.
        /// </summary>
        /// <returns></returns>
        DataSet GetManualTierExpiratinConfigValue();

    }
}
