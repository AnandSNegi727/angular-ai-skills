using Ati.Buckets.Models.BO.Dcomp;
using Ati.Buckets.Models.BO.Transactions;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;

namespace ATI.Loyalty.Lite.Client.Manager
{
    public interface IClientManager
    {
        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        List<EventSheduleBlock> GetEventBlockDetails(long playerId);
        /// <summary>
        /// Gets the event block detail.
        /// </summary>
        /// <param name="scheduleBlockId">The schedule block identifier.</param>
        /// <returns></returns>
        List<EventSheduleBlock> GetEventBlockDetail(long scheduleBlockId);
        /// <summary>
        /// Searches the player.
        /// </summary>
        /// <param name="Player">The player.</param>
        /// <returns></returns>
        List<PlayerSearch> searchPlayer(PlayerInfo Player);
        /// <summary>
        /// Logs the information.
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="Description"></param>
        /// <param name="callerMethodName"></param>
        /// <param name="FiilePath"></param>
        /// <param name="lineNumber"></param>
        void LogInformation(LogLevel logLevel, string Description, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0);

        /// <summary>
        /// Updates the block allocation.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        decimal UpdateBlockAllocation(long BlockallocationID, long allocationStatusID, int allocationCount, string UpdatedBy, long? transactionId = null);

        KioskUrl GetKioskUrl(string userName, string domainName);

        /// <summary>
        /// Validate player pin repeat process
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="playerPIN"></param>
        /// <returns></returns>
        bool ProcessPINRepeatValidate(long playerID, string playerPIN);

        /// <summary>
        /// Gets the player restriction.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="hasDapOverridePermission">if set to <c>true</c> [has dap override permission].</param>
        /// <returns></returns>
        PlayerRestriction GetPlayerRestriction(long propertyId, string universalPlayerId, Restrictions restriction, bool hasDapOverridePermission = false);

        /// <summary>
        /// Resolves the restriction from rating type identifier.
        /// </summary>
        /// <param name="ratingTypeId">The rating type identifier.</param>
        /// <returns></returns>
        Restrictions ResolveRestrictionFromRatingTypeId(long ratingTypeId);

        /// <summary>
        /// Clears the player restriction cache.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        bool ClearPlayerRestrictionCache(long propertyId, string universalPlayerId);

        /// <summary>
        /// Gets Player Profitability Data
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="propertyIdCsv"></param>
        /// <param name="userPropId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="truncationLength"></param>
        /// <param name="isLinkedPlayerDetailNeeded"></param>
        /// <returns></returns>
        PlayerProfitabilityData GetPlayerProfitabilityData(long playerId, string propertyIdCsv, long userPropId, DateTime startDate, DateTime? endDate, int truncationLength, bool isLinkedPlayerDetailNeeded = false);

        /// <summary>
        /// Synchronizes the player after enrollment.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="sourceProperty">The source property.</param>
        void SyncPlayerAfterEnrollment(long playerID, string universalPlayerID, long propertyId, string transEmployee, long? sourceProperty = null);


        // <summary>
        /// Get Player Transactions.
        /// </summary>
        /// <param name = "sessionUserId" > The session identifier.</param>        
        /// <param name = "playerId" > The player identifier.</param>
        /// <param name = "playerTransactionSearch" > The trans employee.</param>       

        //object GetPlayerTransaction(long playerId, PlayerTransactionSearchOption playerTransactionSearch);
        List<PopupProperty> GetBucketBalancePopupProperties();
        DateTime GetPropertyDateTime(long propertyId);
        IEnumerable<BucketBalanceInfo> GetAllBucketBalanceInfo(long playerId, bool isFreePlayUniversalOnly = false);
        List<BucketViewPropertyBucketBalance> GetAllBucketViewBalanceByProperty(long playerId, long propertyId);
        List<DcompBalance> GetDcompBalances(long playerId, string propertyIds, string bucketViewIds);
        List<BucketViewAdGroup> GetAllBucketViewAdGroups();
        List<string> GetPlayerFlagNames(long playerId);
        DataTable GetAllNonUniversePropertiesGamingDate(bool excludeChildAndNonCasino = false);
        List<UC_PL_Card> GetPlayerCardsByPlayerId(long playerId);
        string GenerateNewOCR(long playerId);
        UC_PL_Player GetUniversalIdFromMagneticCardSwipeNumber(string cardSwipe);
        List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool active);
        List<ContactVerificationStatus> GetContactVerificationStatus();
        bool DeletePlayerFromGroup(int groupMasterId, string playerIds, out string errorMessage, string source = "");
        List<Group> GetGroups(GroupFilter groupFilter);
        List<GroupType> GetGroupTypes(GroupTypeFilter groupTypeFilter);
    }
}
