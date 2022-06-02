using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface ITierInfoDal
    {
        /// <summary>
        /// Gets the tier progress information.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        DataSet GetTierProgressInfo(long playerID, int? tierBucketID);

        /// <summary>
        /// Gets the tier image information by tier identifier.
        /// </summary>
        /// <param name="TierID">The tier identifier.</param>
        /// <returns></returns>
        TierImageInfo GetTierImageInfoByTierID(long tierID);

        /// <summary>
        /// Gets the active tier.
        /// </summary>
        /// <returns></returns>
        DataSet GetActiveTier();

        /// <summary>
        /// Inserts the tier image information.
        /// </summary>
        /// <param name="objTierImageInfo">The object tier image information.</param>
        /// <returns></returns>
        long InsertTierImageInfo(TierImageInfo objTierImageInfo);
    }
}
