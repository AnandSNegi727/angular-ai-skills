using Ati.Buckets.Models.BO.CardPrint;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;
using DomainInfo = ATI.Loyalty.Lite.Entity.DomainInfo;
using ATI.Loyalty.Models.BO.Balance;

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
        /// Gets the property dap plan.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>DataSet.</returns>
        DataSet GetPropertyDapPlan(long PlayerID);

        /// <summary>
        /// Gets the scheduled tours by player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="ActiveStatus">if set to <c>true</c> [active status].</param>
        /// <returns>List&lt;Tour&gt;.</returns>
        List<Tour> GetScheduledToursByPlayerId(long PlayerID, bool? ActiveStatus = null);

        /// <summary>
        /// Gets the maximum name of the lengthfor player first and last.
        /// </summary>
        /// <returns>
        /// List&lt;System.String&gt;.
        /// </returns>
        List<string> GetMaxLengthforPlayerFirstAndLastName();

        /// <summary>
        /// Creates the preference.
        /// </summary>
        /// <param name="preferenceEntity">The preference entity.</param>
        /// <param name="User">The user.</param>
        /// <param name="Preference">The preference.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        long Create_Preference(PreferenceEntity preferenceEntity, string User, string Preference);


        /// <summary>
        /// Inserts the preference entry.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        long InsertPreferenceEntry(CurrentPreferenceDetails entity);


        /// <summary>
        /// Updates the preference.
        /// </summary>
        /// <param name="Preference">The preference.</param>
        /// <param name="PreferenceCategoryID">The preference category identifier.</param>
        /// <param name="isOriginal">if set to <c>true</c> [is original].</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        long Update_Preference(CurrentPreferenceDetails Preference, long? PreferenceCategoryID, bool isOriginal);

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
        /// Determines whether passed player contains the passed player flag type or not
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="flagType">The player flag type identifier.</param>
        /// <returns>
        ///   <c>true</c> if player has the passed in player flag type; otherwise, <c>false</c>.
        /// </returns>
        bool GetPlayer_ValidatePlayerFlagType(long playerID, PlayerFlagType flagType);

        /// <summary>
        /// Retrieves the list of player flag related properties
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive list of related properties</param>
        /// <param name="playerFlagTypeName">Passed in player flag type for which we need the list of properties</param>
        /// <returns>Dataset of properties related to the passed in player and flag type name</returns>
        DataSet GetAllPlayerRelatedProperties(long playerId, string playerFlagTypeName);

        /// <summary>
        /// Method to push the data of a player to the dash board.
        /// </summary>
        /// <param name="PlayerId">PlayerId</param>
        /// <param name="UniversalPlayerId">UniversalPlayerId</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ignoreCorporateRewardRestriction">if set to <c>true</c> [ignore corporate restriction].</param>
        /// <returns>
        /// AccountDetailsInfo.
        /// </returns>
        AccountDetailsInfo getAccountInfo(string PlayerId, string UniversalPlayerId, long propertyId, bool ignoreCorporateRewardRestriction);

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// PlayerEnrollmentInfo.
        /// </returns>
        PlayerEnrollmentInfo GetPlayerInfo(long playerId);

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="flagType">Type of the flag.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        List<string> GetPlayerExternalFlags(long playerId);

        /// <summary>
        /// Gets the earning hotel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        List<EarningHotelRating> GetEarningHotelRatingById(long iRatingId);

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
        /// Gets the earning parimutuel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        List<EarningParimutuelRating> GetEarningParimutuelRatingById(long iRatingId);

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

        /// <summary>
        /// GetUserTransactionLogTypeId
        /// </summary>
        /// <param name="userTransactionLogType"></param>
        /// <returns></returns>
        long GetUserTransactionLogTypeId(string userTransactionLogType);

        /// <summary>
        /// AddUserPlayerTransactionLog
        /// </summary>
        /// <param name="userTransactionTypeId"></param>
        /// <param name="propertyId"></param>
        /// <param name="weekNo"></param>
        /// <param name="userTransactionLogDetail"></param>
        /// <param name="userId"></param>
        void AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetail, string userId);

        /// <summary>
        /// Get Player Cards By PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        List<UC_PL_Card> GetPlayerCardsByPlayerId(long playerId);

        /// <summary>
        /// Get All Player Card Seeds By PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        List<PlayerCardSeeds> PlayerCardSeedsGetAll(long playerId);

        /// <summary>
        /// Gets the id corresponding to the passed in contact status
        /// </summary>
        /// <param name="contactStatus">the contact status</param>
        /// <returns>Returns the id corresponding to the passed in contact status</returns>
        long GetContactStatusId(ContactStatusTypeEnum contactStatus);

        /// <summary>
        /// insert an offer aginst multiple player
        /// </summary>
        /// <param name="patronOffer"></param>
        /// <returns></returns>
        DataSet PlayerOfferBulkUploadInsert(PatronOffer patronOffer);
        /// <summary>
        /// Update an offer aginst multiple player
        /// </summary>
        /// <param name="offerMasterId"></param>
        /// <param name="playerIds"></param>
        /// <param name="updatedBy"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="authorizerID"></param>
        /// <param name="assignmentSource"></param>
        /// <param name="ipAddress"></param>
        /// <param name="comment"></param>
        /// <param name="reasonId"></param>
        /// <param name="overrideTypeId"></param>
        /// <returns></returns>
        DataSet PlayerOfferBulkUpdate(long? offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId);

        bool IsAccountDigitConversionEnabled();
        decimal GetPlayerCashBackPointPromoBalance(long playerID);
        decimal GetPlayerCashBackPointBonusBalance(long playerID);
        decimal GetPlayerCashBackPointBaseBalance(long playerID);
        decimal GetPlayerCompPromoBalance(long playerID);
        decimal GetPlayerCompBonusBalance(long playerID);
        decimal GetPlayerCompBaseBalance(long playerID);
        DataSet CheckDuplicateEncoreID(string EncoreID, long PlayerID, string CardString);
        List<DomainInfo> getAllDomain();
        string ChangePassword(string _Username, string _OldPassword, string _NewPassword, string _configdetailcode);
        string GetUniversalPlayerByEncoreID(string EncoreID);
        long InsertCardTrackData(string TrackData, long playerID, string strlogin);
        bool GetSecondaryUserAuthorizationConfig();
        long DeleteBlockAllocationGuest(long BlockallocationID);
        long InsertBlockAllocationGuest(long playeid, long BlockallocationID, string CreatedBy);
        decimal UpdateBlockAllocation(long blockallocationId, long allocationStatusId, int allocationCount, string updatedBy, long? transactionId = null);
        List<ConfigDetailValues> GetConfigDetailsListById(long configID);
        bool IsTimeFrameOverlap(long playerId, long playerAddrId, DateTime startDate, DateTime endDate);
        DataSet GetScanDataByKey(string ScanDataKey, long propertyId);
        DataSet GetIndentificationValidationCheck(long playerId);
        bool CheckTempAccount(long PlayerID);
        bool CheckTempAddressFlag(long PlayerID);
        DataSet GetPlayerFlagsDetail(long playerid, int flagTypeId, bool fetchHistory);
        (long, decimal) GetTransactionToVoid(long? GroupTransactionID, long? EBTransactionID);
        List<BucketBalanceExpiration> GetBucketBalanceExpirationByPlayerId(long playerid);

    }
}
