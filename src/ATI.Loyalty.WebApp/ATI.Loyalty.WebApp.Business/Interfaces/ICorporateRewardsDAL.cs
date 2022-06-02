using Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// Interface ICorporateRewardsDAL
    /// </summary>
    public interface ICorporateRewardsDAL
    {
        /// <summary>
        /// Players the corporate information bulk insert.
        /// </summary>
        /// <param name="corporateRewardInfo">The corporate reward information.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        bool PlayerCorporateInfoBulkInsert(CorporateRewardInfo corporateRewardInfo);

        /// <summary>
        /// Corporates the reward insert.
        /// </summary>
        /// <param name="corporateReward">The corporate reward.</param>
        /// <returns></returns>
        long CorporateReward_Insert(CorporateRewardInfo corporateReward);

        /// <summary>
        /// Corporates the reward get.
        /// </summary>
        /// <param name="corporateRewardID">The corporate reward identifier.</param>
        /// <returns></returns>
        List<CorporateRewardInfo> CorporateReward_Get(long? corporateRewardID = null);

        /// <summary>
        /// Corporates the reward update.
        /// </summary>
        /// <param name="corporateReward">The corporate reward.</param>
        /// <returns></returns>
        long CorporateReward_Update(CorporateRewardInfo corporateReward);

        /// <summary>
        /// Usps the uc pl corporate reward adjustment insert.
        /// </summary>
        /// <param name="corporateReward">The corporate reward.</param>
        /// <returns></returns>
        long USP_UC_PL_CorporateRewardAdjustment_Insert(CorporateRewardInfo corporateReward);

        /// <summary>
        /// Usps the uc x property corporate reward mapping insert.
        /// </summary>
        /// <param name="corporateRewardID">The corporate reward identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        string USP_UC_X_PropertyCorporateRewardMapping_Insert(long corporateRewardID, string propertyIDs);

        /// <summary>
        /// Gets the CorporateReward-Property Mappings for given CorporateReward.
        /// </summary>
        /// <param name="corporateReward">CorporateReward against whom mappings has to be retrieved.</param>
        /// <returns>Corporate Reward Instance with updated Mappings.</returns>
        List<Property> USP_UC_X_PropertyCorporateRewardMapping_Get(long corporateRewardID);

        /// <summary>
        /// Gets the CorporateReward-Player Mappings for given CorporateRewardID.
        /// </summary>
        /// <param name="corporateReward">CorporateReward against whom mappings has to be retrieved.</param>
        /// <returns>Corporate Reward Instance with updated Mappings.</returns>
        CorporateRewardInfo USP_UC_PL_PlayerCorporateRewardMapping_Get(long CorporateRewardID, string UniversalPlayerID);

        /// <summary>
        /// Gets the reward running balances.
        /// </summary>
        /// <param name="corporateRewardId">The corporate reward identifier.</param>
        /// <returns>List of reward running balance</returns>
        List<RewardRunningBalance> GetRewardRunningBalances(long corporateRewardId);

        /// <summary>
        /// Gets the reward redemption detail.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns>reward redemption detail</returns>
        RewardRedemptionDetail GetRewardRedemptionDetail(long transactionId);
    }
}
