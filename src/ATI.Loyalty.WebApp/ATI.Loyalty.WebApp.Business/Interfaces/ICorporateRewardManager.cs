using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// Interface ICorporateRewardManager
    /// </summary>
    public interface ICorporateRewardManager
    {
        /// <summary>
        /// Players the bulk insert.
        /// </summary>
        /// <param name="corporateRewardInfo">The corporate reward information.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        bool PlayerBulkInsert(CorporateRewardInfo corporateRewardInfo);

        /// <summary>
        /// Inserts the corporate reward.
        /// </summary>
        /// <param name="corporateReward">The corporate reward.</param>
        /// <returns></returns>
        long InsertCorporateReward(CorporateRewardInfo corporateReward);

        /// <summary>
        /// Gets the corporate reward.
        /// </summary>
        /// <param name="corporateRewardID">The corporate reward identifier.</param>
        /// <returns></returns>
        List<CorporateRewardInfo> GetCorporateReward(long? corporateRewardID = null);

        /// <summary>
        /// Updates the corporate reward.
        /// </summary>
        /// <param name="corporateReward">The corporate reward.</param>
        /// <returns></returns>
        long UpdateCorporateReward(CorporateRewardInfo corporateReward);

        /// <summary>
        /// Inserts the corporate reward adjustment.
        /// </summary>
        /// <param name="corporateReward">The corporate reward.</param>
        /// <returns></returns>
        long InsertCorporateRewardAdjustment(CorporateRewardInfo corporateReward);

        /// <summary>
        /// Inserts the property corporate reward mapping.
        /// </summary>
        /// <param name="corporateRewardID">The corporate reward identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        string InsertPropertyCorporateRewardMapping(long corporateRewardID, string propertyIDs);
    }
}
