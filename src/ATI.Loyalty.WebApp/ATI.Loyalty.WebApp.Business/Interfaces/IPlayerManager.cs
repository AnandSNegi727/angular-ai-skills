using ATI.Loyalty.Models.BO.Balance;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// Interface IPlayerManager
    /// </summary>
    public interface IPlayerManager
    {
        /// <summary>
        /// Gets the player corporate reward information.
        /// </summary>
        /// <param name="fileData">The file data.</param>
        /// <param name="failedToUploadIDs">The failed to upload i ds.</param>
        /// <returns>CorporateRewardInfo.</returns>
        CorporateRewardInfo GetPlayerCorporateRewardInfo(List<string> fileData, List<PlayerInfo> failedToUploadIDs, long propertyId, bool dapOverride);

        /// <summary>
        /// Adds the remove deaceased flag.
        /// </summary>
        /// <param name="isPlayerDeceased">if set to <c>true</c> [is player deceased].</param>
        DataSet AddRemoveDeaceasedFlag(long playerId,bool isPlayerDeceased, string userId);

        List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool isActive);
        List<BucketBalanceExpiration> GetPlayerBucketExpirationDetails(long playerId, TimeZoneInfo timeZoneInfo);

    }
}
