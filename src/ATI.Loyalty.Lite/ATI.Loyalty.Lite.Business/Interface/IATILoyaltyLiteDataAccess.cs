using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;


namespace ATI.Loyalty.Lite.Business.Interface
{
    public interface IATILoyaltyLiteDataAccess
    {

        /// <summary>
        /// Gets the buckets.
        /// </summary>
        /// <returns></returns>
        List<BucketDisplayName> GetBuckets();

        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="objErr">The object error.</param>
        void LogError(ErrorLogInfo objErr);

        /// <summary>
        /// Determines whether [is player promotion balance freeze] [the specified player identifier].
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player promotion balance freeze] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool IsPlayerPromotionBalanceFreeze(long playerId);


        /// <summary>
        /// Gets the frozen bucket balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="bucketType">Type of the bucket.</param>
        /// <returns></returns>
        List<BucketBalanceDataStore> GetFrozenBucketBalance(long playerID, BucketType bucketType);


        /// <summary>
        /// Uns the freeze bucket balance.
        /// </summary>
        /// <param name="frozenBucketBalanceList">The frozen bucket balance list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="propertyId">The property identifier.</param>
        void UnFreezeBucketBalance(List<BucketBalanceDataStore> frozenBucketBalanceList, string updatedBy, long propertyId);

        /// <summary>
        /// get Player Transaction Logs
        /// </summary>
        /// <param name="PlayerID"></param>
        /// <param name="TranID"></param>
        /// <returns></returns>
        ObservableCollection<PlayerTransactionLogs> getPlayerTransactionLog(long PlayerID, long? TranID = null);

        /// <summary>
        /// get Transaction Log UserID
        /// </summary>
        /// <returns></returns>
        List<PlayerTransactionLogs> getTransactionLogUserID();

        /// <summary>
        /// get User TransactionLogs
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="CorpPropCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="TranID"></param>
        /// <returns></returns>
        ObservableCollection<PlayerTransactionLogs> getUserTransactionLog(string userID = null, string CorpPropCode = null, DateTime? fromDate = null, DateTime? toDate = null, long? TranID = null);

        /// <summary>
        /// Get Property DAP by PlayerID
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        List<PropertyDAPPlayerPlans> GetPropertyDAPbyPlayerID(long playerId);

        /// <summary>
        /// Inserts the player access log.
        /// </summary>
        /// <param name="LogDateTime">The log date time.</param>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="AccountStatus">The account status.</param>
        /// <param name="FailedAttemptFlag">if set to <c>true</c> [failed attempt flag].</param>
        /// <param name="Comments">The comments.</param>
        /// <returns></returns>
        bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag, string Comments);

        /// <summary>
        /// Search for configurations
        /// </summary>
        /// <param name="searchCriteria"></param>
        /// <returns></returns>
        List<LoyaltyConfiguration> SearchConfiguration(LoyaltyConfiguration searchCriteria);

        /// <summary>
        /// Atis the outbound add deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet ATIOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Ballies the outbound add deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet BALLYOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Atis the outbound remove deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet ATIOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Ballies the outbound remove deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet BALLYOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Gets the other player properties.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="SysSupportedName">Name of the system supported.</param>
        /// <returns></returns>
        List<long> GetOtherPlayerProperties(long? PropertyID = null, long? PlayerID = null, string SysSupportedName = null);

        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        List<EventSheduleBlock> GetEventBlockDetails(long playerId);

        /// <summary>
        /// Gets the event block detail.
        /// </summary>
        /// <param name="eventScheduleBlockId">The event schedule block identifier.</param>
        /// <returns></returns>
        List<EventSheduleBlock> GetEventBlockDetail(long eventScheduleBlockId);

        /// <summary>
        /// Gets the player hotel is checked in.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        bool GetPlayerHotel_IsCheckedIN(long playerID, string groupList);
        /// <summary>
        /// Determines whether [is player in house] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player in house] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool IsPlayerInHouse(long playerID, long propertyID);

        /// <summary>
        /// Determines whether [Get Player Wallet Account Info] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [Get Player Wallet Account Info] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool GetPlayer_WalletAccountInfo(long PlayerID);

        /// <summary>
        /// Determines whether [Get Player PBTCash Account Info] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [Get Player PBTCash Account Info] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool GetPlayer_PBTCashAccountInfo(long PlayerId);
        KioskUrl GetKioskUrl(string userName, string domainName);

        void UpdateBadPinCount(long pinID, string universalPlayerID, string updatedBy, int badPinCount, long propertyID, string source, string userID);

        /// <summary>
        /// Validate player pin repeat process
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="playerPIN"></param>
        /// <returns></returns>
        bool ProcessPINRepeatValidate(long playerID, string playerPIN);
        List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adGroups = "", long patronId = 0);
        long AssignExclusionToPatron(ATI.Loyalty.Lite.Entity.ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate);
        List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetPatronExclusions(long patronId, DateTime currentDate, string userGroup, bool active = true, bool isIncludeRestrictedList = false);
        /// <summary>
        /// Get player's last activity.
        /// </summary>     
        DataTable FetchPlayerArchivalStatus(long playerId);
        /// <summary>
        /// Insert into player archiving details mass upload
        /// </summary> 
        DataSet InsertIntoPlayerArchivingDetailsMassUpload(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId);
        /// <summary>
        /// Update the player archiving details stop status code
        /// </summary> 
        bool UpdatePlayerArchivingDetailsStopStatusCode(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId, DataTable propertiesGamingDates = null);
        /// <summary>
        /// Update a player as "Not Archived".
        /// </summary>
        bool UpdateNotArchivePlayer(PlayerUnArchive unArchive);
        /// <summary>
        /// Gets Login details.
        /// </summary>
        UserLoginDataStore GetLoginDetails(string domain, string userName);
        /// <summary>
        /// Get player's last activity on the basis of propertyid.
        /// </summary>     
        DataTable FetchPlayerArchivalStatusActivity(long playerId, long defaultPropertyId);

        List<BucketViewAdGroup> GetAllBucketViewAdGroup(long? adGroupId);

        List<ADGroup> GetPlayerCompLimits(long playerId, List<long> adGroupIDs, int bucketViewId, DateTime gamingDate, long userId);

        List<ActiveDirectoryGroupInfo> GetActiveDirectoryGroups();

        List<TransactionTypes> GetTransactionInitiators();

        List<SharedEntity.Rule> GetRules(bool? activeFlag, bool? editableFlag, bool? viewableFlag, int pageSize, int pageIndex);

        DataSet GetPlayerEarnedTodayBalance(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission);

        List<PlayerBucketBalanceInfo> GetPlayerBucketBalances(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission);

        /// <summary>
        /// Get Enrollment Default List
        /// </summary>
        /// <returns></returns>
        DataSet GetEnrollmentDefaultList();

        /// <summary>
        /// Id Verified after Player UnArchive.
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        bool RecoverIdVerified(long playerId);
        /// <summary>
        /// Update Id verification status.
        /// </summary>
        /// <param name="idVerified"></param>
        /// <param name="playerId"></param>
        /// <returns></returns>
        bool UpdateIdVerificationStatus(bool idVerified, long playerId, long loggedInUser);

        /// <summary>
        /// ImageToDatabase
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="playerImage"></param>
        /// <param name="IDimage"></param>
        /// <returns></returns>
        int ImageToDatabase(long playerID, byte[] playerImage, byte[] IDimage);

        /// <summary>
        /// ProcessTierEvaluation
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="propertyId"></param>
        /// <param name="bucketId"></param>
        /// <param name="isDemoteOnRecalc"></param>
        void ProcessTierEvaluation(long playerId, long propertyId, int bucketId, bool isDemoteOnRecalc);
        long GetUserTransactionLogTypeId(string userTransactionLogType);
        void AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetail, string userId);
    }
}
