
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Cache.Limits;
using Ati.Buckets.Models.BO.CardPrint;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Dcomp;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.BO.Transactions;
using Ati.Buckets.Models.SearchOptions;
using ATI.EAPI.Entities.Verification;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Entity.Enum;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.ServiceModel;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using BoTransaction = Ati.Buckets.Models.BO.Transactions;
using EbBucketStore = Ati.Buckets.Models.BO.BucketStore;
using EbBucketView = Ati.Buckets.Models.BO.BucketView;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;
using Transactions = Ati.Buckets.Models.Messages.Request.Transactions;
using ATI.Loyalty.Models.BO.Balance;

namespace ATI.Loyalty.Lite.Entity.ServiceInterface
{
    /// <summary>
    /// HaloSideCarService Interface
    /// </summary>
    [ServiceContract]
    public interface IATILoyaltyLiteService
    {
        /// <summary>
        /// Gets the ad domain.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<DomainInfo> getADDomain();

        /// <summary>
        /// Authenticates the user.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domainName">Name of the domain.</param>
        /// <param name="objprops">The objprops.</param>
        /// <param name="objFunctions">The object functions.</param>
        /// <param name="adGroups">The ad groups.</param>
        /// <param name="PwdExpNotifyPeriod">The password exp notify period.</param>
        /// <returns></returns>
        [OperationContract]
        bool authenticateUser(String userName, String password, String domainName, out List<propertyIdDet> objprops, out List<ADGroupFunctions> objFunctions, out List<string> adGroups, out long PwdExpNotifyPeriod, out bool isRestrictTransaction, out int sessionUserId);

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="_Username">The username.</param>
        /// <param name="_OldPassword">The old password.</param>
        /// <param name="_NewPassword">The new password.</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns></returns>
        [OperationContract]
        string ChangePassword(string _Username, string _OldPassword, string _NewPassword, string _configdetailcode);

        /// <summary>
        /// Searches the player.
        /// </summary>
        /// <param name="objPlayer">The object player.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerSearch> searchPlayer(PlayerInfo objPlayer);
        /// <summary>
        /// Searches the player Info.
        /// </summary>
        /// <param name="universalplayerid">The  universal playerid.</param>
        /// <returns></returns>
        [OperationContract]
        PlayerInf GetPlayerName(string universalplayerid);

        /// <summary>
        /// Gets the property list.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<PropertyInfo> getPropertyList();

        /// <summary>
        /// Retrieves the list of player flag related properties
        /// </summary>
        /// <param name="playerID">Passed in player ID of which we need to retrive list of related properties</param>
        /// <param name="playerFlagTypeName">Passed in player flag type for which we need the list of properties</param>
        /// <returns>Dataset of properties related to the passed in player and flag type name</returns>
        [OperationContract]
        DataSet GetAllPlayerRelatedProperties(long playerID, string playerFlagTypeName);

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List of player flags</returns>
        [OperationContract]
        List<string> GetPlayerExternalFlags(long playerId);

        /// <summary>
        /// Gets the override types.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<OverrideTypeInfo> GetOverrideTypes();

        /// <summary>
        /// Ads the group maximum tier adjustment available tiers.
        /// </summary>
        /// <param name="adGroupIds">The ad group ids.</param>
        /// <returns></returns>
        [OperationContract]
        List<TierInfo> ADGroupMaxTierAdjustmentAvailableTiers(string adGroupIds);

        /// <summary>
        /// Gets the tier list.
        /// </summary>
        /// <param name="objTier">The object tier.</param>
        /// <returns></returns>
        [OperationContract]
        List<TierInfo> getTierList(TierInfo objTier);

        /// <summary>
        /// Gets the execute host list.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ExecHostInfo> getExecHostList();

        /// <summary>
        /// Gets the account details.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="UniversalPlayerId">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ignoreCorporateRewardRestriction">if set to <c>true</c> [ignore corporate restriction].</param>
        /// <returns></returns>
        [OperationContract]
        AccountDetailsInfo getAccountDetails(String PlayerId, String UniversalPlayerId, long propertyId, bool ignoreCorporateRewardRestriction);

        /// <summary>
        /// Gets the status types.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<StatusInfo> getStatusTypes();

        [OperationContract]
        DuplicateEnrollmentCriteria getDuplicateEnrollmentCriteria();
        /// <summary>
        /// Gets the reason codes.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> getReasonCodes();

        /// <summary>
        /// Gets the lock types.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<LockTypeInfo> getLockTypes();

        /// <summary>
        /// Gets all ati screen definition.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ATIScreenDef> getAllATIScreenDef();

        /// <summary>
        /// Adjusts the player status.
        /// </summary>
        /// <param name="objstatus">The objstatus.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet adjustPlayerStatus(StatusInfo objstatus);

        /// <summary>
        /// Determines whether [has scheduled tours] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has scheduled tours] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool HasScheduledTours(long PlayerID);

        /// <summary>
        /// Adjusts the status points.
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns></returns>
        [OperationContract]
        bool adjustStatusPoints(StatusPointInfo objStatus);

        /// <summary>
        /// Adjusts the unlink player.
        /// </summary>
        /// <param name="objLinkinfo">The object linkinfo.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet AdjustPlayerLinking(LinkInfo objLinkinfo, OverRideType overRideType);

        /// <summary>
        /// Gets the status point earnings.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<StatusPoint> getStatusPointEarnings(long playerID, long? propertyId);

        /// <summary>
        /// Gets the properties.
        /// </summary>
        /// <param name="AssignedPropertyIDs">The assigned property i ds.</param>
        /// <param name="isGlobal">if set to <c>true</c> [is global].</param>
        /// <returns></returns>
        [OperationContract]
        List<PropertyInfo> GetProperties(string AssignedPropertyIDs, bool isGlobal = false);

        /// <summary>
        /// Logs the event.
        /// </summary>
        /// <param name="objEvent">The object event.</param>
        /// <returns></returns>
        [OperationContract]
        bool LogEvent(EventLogInfo objEvent);

        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="objError">The object error.</param>
        /// <returns></returns>
        [OperationContract]
        bool LogError(ErrorLogInfo objError);

        /// <summary>
        /// Gets the states.
        /// </summary>
        /// <param name="TierID">The tier identifier.</param>
        /// <returns></returns>
        [OperationContract]
        TierImageInfo LoadTierImageData(long TierID);

        /// <summary>
        /// Gets the states.
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<StateDetails> getStates(long? countryCodeId);

        /// <summary>
        /// Gets the reason adjust.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> getReasonAdjust();

        /// <summary>
        /// Gets the status history.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<StatusHistoryInfo> getStatusHistory(long PlayerID);

        [OperationContract]
        List<CompItemSearch> GetCompItemDetails(string compItemName, string assignedProperties);

        /// <summary>
        /// Gets the messages.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<AppMessages> getMessages();

        /// <summary>
        /// Gets the link reason codes.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> getLinkReasonCodes(string reasonType);

        /// <summary>
        /// Gets the override reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> getOverrideReasonCodes(long OverrideTypeId);

        /// <summary>
        /// Gets the sreen definitions.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> GetSecondaryUserAuthorizationReasonCodes(long OverrideTypeId);

        /// <summary>
        /// Gets the sreen definitions.
        /// </summary>
        /// <param name="spname">The spname.</param>
        /// <returns></returns>
        [OperationContract]
        List<PageInfo> getSreenDefinitions(string spname);

        /// <summary>
        /// Gets the timer interval.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        int getTimerInterval();

        /// <summary>
        /// Gets the default comment expiration.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        int getDefaultCommentExpiration();

        /// <summary>
        /// Gets the display name of the tier.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        string getTierDisplayName();

        /// <summary>
        /// Gets the reservation screen.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        string getReservationScreen();

        /// <summary>
        /// Getsinglepropertymodes this instance.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        bool getsinglepropertymode();

        /// <summary>
        /// Gets the maximum comp qty.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        int getMaxCompQty();

        /// <summary>
        /// Getcorpprops this instance.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        string getcorpprop();

        /// <summary>
        /// Gets the nine digit player identifier.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        bool getNineDigitPlayerId();

        /// <summary>
        /// Gets the password exp notify period.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is encore search enabled]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsEncoreSearchEnabled();

        /// <summary>
        /// Determines whether [is hybrid CMS enabled].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is hybrid CMS enabled]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsHybridCMSEnabled();

        /// <summary>
        /// Gets the password exp notify period.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        long getPwdExpNotifyPeriod();

        #region ProxyCOnstruct


        //[OperationContract]
        //long RetrieveReservationsChoiceCredits(RetrieveReservations objreservation);


        #endregion
        /// <summary>
        /// Retrieves the reservations choice credits.
        /// </summary>
        /// <param name="objrequest">The objrequest.</param>
        /// <returns></returns>
        [OperationContract]
        List<RedeemRoomRates> RetrieveReservationsChoiceCredits(RetrieveReservationDetails objrequest);

        /// <summary>
        /// Redeems the choice credit confirm.
        /// </summary>
        /// <param name="reservation">The reservation.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        bool RedeemChoiceCreditConfirm(string reservation, long PlayerID);

        /// <summary>
        /// Gets the player information synchronize data.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        PlayerInfoSyncData GetPlayerInformationSyncData(String universalPlayerID);

        /// <summary>
        /// Synchronizes the player.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="properties">The properties.</param>
        /// <returns></returns>
        [OperationContract]
        bool SyncPlayer(String universalPlayerID, List<propertyIdDet> properties, long userId);

        /// <summary>
        /// Synchronizes the player after update.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="transStation">The trans station.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="profileChanged">if set to <c>true</c> [profile changed].</param>
        /// <param name="addressChanged">if set to <c>true</c> [address changed].</param>
        /// <param name="emailChanged">if set to <c>true</c> [email changed].</param>
        /// <param name="identChanged">if set to <c>true</c> [ident changed].</param>
        /// <param name="stopChanged">if set to <c>true</c> [stop changed].</param>
        /// <param name="phoneChanged">if set to <c>true</c> [phone changed].</param>
        /// <param name="clubChanged">if set to <c>true</c> [club changed].</param>
        [OperationContract]
        void SyncPlayerAfterUpdate(long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged, long userId);

        /// <summary>
        /// Synchronizes the player pin.
        /// </summary>
        /// <param name="PlayerPin">The player pin.</param>
        /// <param name="DefaultPropId">The default property identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="transStation">The trans station.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="profileChanged">if set to <c>true</c> [profile changed].</param>
        /// <param name="addressChanged">if set to <c>true</c> [address changed].</param>
        /// <param name="emailChanged">if set to <c>true</c> [email changed].</param>
        /// <param name="identChanged">if set to <c>true</c> [ident changed].</param>
        /// <param name="stopChanged">if set to <c>true</c> [stop changed].</param>
        /// <param name="phoneChanged">if set to <c>true</c> [phone changed].</param>
        /// <param name="clubChanged">if set to <c>true</c> [club changed].</param>
        [OperationContract]
        void SyncPlayerPin(string PlayerPin, long DefaultPropId, long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged, long userId);

        /// <summary>
        /// Gets the push enrollment data.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        PushEnrollmentData GetDeliveryEnrollmentData(String universalPlayerID);

        /// <summary>
        /// Pushes the enrollment.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="property">The property.</param>
        /// <returns></returns>
        [OperationContract]
        void PushEnrollment(String universalPlayerId, long playerId, List<propertyIdDet> properties, long? SessionUserId);

        /// <summary>
        /// Gets the display name of the bucket.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<BucketDisplayName> GetBucketDisplayName();

        /// <summary>
        /// Gets the comment priority.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<CommentPriority> GetCommentPriority();

        /// <summary>
        /// Gets the comment types.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<CommentType> GetCommentTypes();

        /// <summary>
        /// Gets the ad group department xref.
        /// </summary>
        /// <param name="ADGroupIDs">The ad group i ds.</param>
        /// <returns></returns>
        [OperationContract]
        List<ADGroupDepartmentXref> GetADGroupDepartmentXref(string ADGroupIDs);

        /// <summary>
        /// Gets the comment.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="adGroupIDs">The ad group i ds.</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        [OperationContract]
        List<Comment> GetComment(long PlayerId, string adGroupIDs, string user);

        /// <summary>
        /// Inserts the comment.
        /// </summary>
        /// <param name="objCommen">The object commen.</param>
        /// <returns></returns>
        [OperationContract]
        bool InsertComment(Comment objCommen, long? sessionUserId);
        /// <summary>
        /// Inserts the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns></returns>
        [OperationContract]
        bool InsertCommentEntry(CommentEntry objCommentEntry, long? sessionUserId);

        /// <summary>
        /// Inserts the comment audit log.
        /// </summary>
        /// <param name="objCommentAuditLog">The object comment audit log.</param>
        /// <returns></returns>
        [OperationContract]
        bool InsertCommentAuditLog(CommentAuditLog objCommentAuditLog);

        /// <summary>
        /// Updates the comment.
        /// </summary>
        /// <param name="objComment">The object comment.</param>
        /// <param name="commentEntry">The comment entry.</param>
        /// <returns></returns>
        [OperationContract]
        bool UpdateComment(Comment objComment, CommentEntry commentEntry, long? sessionUserId);

        /// <summary>
        /// Updates the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns></returns>
        [OperationContract]
        bool UpdateCommentEntry(CommentEntry objCommentEntry, long? sessionUserId);

        /// <summary>
        /// Inserts the interest ins and update.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="interestList">The interest list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        [OperationContract]
        bool InsertInterest_InsAndUpdate(long PlayerId, string interestList, string updatedBy);

        /// <summary>
        /// Gets the player un selected interest.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<Interest> GetPlayerUnSelectedInterest(long playerID);

        /// <summary>
        /// Gets the player selected interest.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<Interest> GetPlayerSelectedInterest(long playerID);

        /// <summary>
        /// Gets the player hosts by player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        IEnumerable<PlayerHost> GetPlayerHostsByPlayerId(long playerId);

        /// <summary>
        /// Saving Player's primary host per host type
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="userId"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="playerHosts"></param>
        /// <returns></returns>
        [OperationContract]
        long PlayerHostDetail_Primary_Update(long playerId, string userId, long? sourcePropertyID, List<PlayerHost> playerHosts);

        /// <summary>
        /// Gets the player host detail by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        [OperationContract]
        PlayerHostDetail GetPlayerHostDetailById(long id);

        [OperationContract]
        List<Ati.Buckets.Models.BO.PlayerCompTransaction> GetPlayerCompTransactions(long playerId, long UpdatedBy, PlayerTransactionSearchOption playerTransactionSearchOption);
        [OperationContract]
        List<Ati.Buckets.Models.BO.PlayerNonCompTransaction> GetPlayerNonCompTransactions(long playerId, long UpdatedBy, PlayerTransactionSearchOption playerTransactionSearchOption);
        [OperationContract]
        Ati.Buckets.Models.BO.PlayerCompTransactionDetail GetPlayerCompTransactionsDetail(long transactionId, long UpdatedBy);
        [OperationContract]
        Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail GetPlayerNonCompTransactionsDetail(long transactionId, long UpdatedBy);

        /// <summary>
        /// Gets the hotel stay.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<HotelStay> GetHotelStay(long playerId);

        /// <summary>
        /// Gets the merge survivor.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        PlayerSurvivorInfo GetMergeSurvivor(long playerId);

        /// <summary>
        /// Gets the player promotions.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerPromotion> GetPlayerPromotions(string universalPlayerId);

        /// <summary>
        /// Gets the promotion event achiever.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PromotionEvent> GetPromotionEventAchiever(int promotionId, string universalPlayerId);

        /// <summary>
        /// Gets the promotion event achiever prize.
        /// </summary>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PromotionEventPrize> GetPromotionEventAchieverPrize(long promotionEventId, long playerId);

        /// <summary>
        /// Gets the promotion event achiever prize criteria.
        /// </summary>
        /// <param name="promotionEventPrizeId">The promotion event prize identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PromotionEventPrizeCriteria> GetPromotionEventAchieverPrizeCriteria(long promotionEventPrizeId, long playerId);

        /// <summary>
        /// Gets the promotion event pick x.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PromotionEvent> GetPromotionEventPickX(int promotionId, string universalPlayerId);

        /// <summary>
        /// Gets the promotion event entries detail.
        /// </summary>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        PromotionEventEntriesDetail GetPromotionEventEntriesDetail(int promotionEventId, long playerId);

        /// <summary>
        /// Gets the available un assigned promotions.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerPromotion> GetAvailableUnAssignedPromotions(long playerId);

        /// <summary>
        /// Gets the player promotions reason codes.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> GetPlayerPromotionsReasonCodes();

        /// <summary>
        /// Adds the promotion to player.
        /// </summary>
        /// <param name="playerPromotion">The player promotion.</param>
        /// <returns></returns>
        [OperationContract]
        bool AddPromotionToPlayer(PlayerPromotion playerPromotion);

        /// <summary>
        /// Adds the promotion event to player.
        /// </summary>
        /// <param name="promotionEvent">The promotion event.</param>
        /// <returns></returns>
        [OperationContract]
        bool AddPromotionEventToPlayer(PromotionEvent promotionEvent);

        /// <summary>
        /// Qualifies the player for award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="prizeId">The prize identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns></returns>
        [OperationContract]
        bool QualifyPlayerForAward(long playerId, long prizeId, string source);

        /// <summary>
        /// Acvs the verify player for award redeem.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="PromoEventPrizeID">The promo event prize identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet acv_VerifyPlayerForAwardRedeem(string playerId, long PromoEventPrizeID);

        /// <summary>
        /// Activates the remaining entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns></returns>
        [OperationContract]
        bool ActivateRemainingEntries(long playerId, int promotionEventId, string source);

        /// <summary>
        /// Adjusts the activated entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="amount">The amount.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="comments">The comments.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <returns></returns>
        [OperationContract]
        bool AdjustActivatedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed);

        /// <summary>
        /// Adjusts the awarded entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="amount">The amount.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="comments">The comments.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <returns></returns>
        [OperationContract]
        bool AdjustAwardedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed);

        /// <summary>
        /// Gets the pick x entry print template.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <returns></returns>
        [OperationContract]
        string GetPickXEntryPrintTemplate(int promotionId);

        /// <summary>
        /// Records the printed pick x entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="entryCount">The entry count.</param>
        /// <param name="action">The action.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <returns></returns>
        [OperationContract]
        bool RecordPrintedPickXEntries(long playerId, int promotionId, int entryCount, string action, string loggedInUser);

        /// <summary>
        /// Gets the available un assigned promotion events.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PromotionEvent> GetAvailableUnAssignedPromotionEvents(long playerId, int promotionId);

        /// <summary>
        /// Gets the player offers.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIds">The property ids.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">The dap override.</param>
        /// <returns></returns>
        [OperationContract]
        List<Offer> GetPlayerOffers(long playerId, string propertyIds, long defaultPropertyID, string statusList, string offerName = "", DateTime? validFromDate = null, DateTime? validToDate = null);

        /// <summary>
        /// Gets all active offers not associated to player.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<Offer> GetAllActiveOffersNotAssociatedToPlayer(long playerId, string propertyIDs, long defaultPropertyID, string offerName = null, DateTime? fromDate = null, DateTime? toDate = null, bool? isPrivate = false, int skip = 0, int top = 1000);

        /// <summary>
        /// Gets the offer details.
        /// </summary>
        /// <param name="OfferMasterId">The offer master identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        [OperationContract]
        Offer GetOfferDetails(long? OfferMasterId, long? playerId, string propertyIDs);

        /// <summary>
        /// Removes the player offer.
        /// </summary>
        /// <param name="playerOfferID">The player offer identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="UserId">The user identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        [OperationContract]
        void RemovePlayerOffer(long playerOfferID, string loggedInUser, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate, string offerType, int sessionUserId, long playerId, string comments, long? reasonCodeId, bool? isPasswordUsed);

        /// <summary>
        /// Reservers the player offer.
        /// </summary>
        /// <param name="playerOfferID">The player offer identifier.</param>
        /// <param name="isReserve">if set to <c>true</c> [is reserve].</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="strComments">The string comments.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="passwordEntered">The password entered.</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="UserId">The user identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        [OperationContract]
        void ReserverPlayerOffer(long playerOfferID, bool isReserve, string loggedInUser, string strComments, long playerId, long propertyId, long? reasonCodeId, bool? passwordEntered, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate);

        /// <summary>
        /// Assigns the offer to player.
        /// </summary>
        /// <param name="offer">The offer.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="comments">The comments.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <returns></returns>
        [OperationContract]
        long AssignOfferToPlayer(Offer offer, long playerId, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed, string Source, long PropertyId, string AuthorizerId, int sessionUserId, bool hasDapOverridePermission);

        /// <summary>
        /// Gets the assign offers reason code.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> getAssignOffersReasonCode();

        /// <summary>
        /// Gets the offer restrictions.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<OfferRestrictions> GetOfferRestrictions(long offerId);

        /// <summary>
        /// Gets the player bucket awards.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">The dap override.</param>
        /// <returns></returns>
        [OperationContract]
        List<BucketAward> GetPlayerBucketAwards(long playerId, string statusList, bool? DapOverride = false, List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null);

        [OperationContract]
        DataSet GetBucketAwardTransaction(long bucketAwardId);

        /// <summary>
        /// Usps the uc x bucket award void by bucket award identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <returns></returns>
        [OperationContract]
        string USP_UC_X_BucketAward_VoidByBucketAwardId(long BucketAwardId, long UpdatedBy, long defaultProperty, long playerId);

        [OperationContract]
        long VoidUploadedAwardBatch(long? batchId, long? bucketAwardID, long UpdatedBy, long userPropertyId, bool isDapOverrideGranted);

        /// <summary>
        /// Usps the uc pl bucket award insert.
        /// </summary>
        /// <param name="bucketAwardTypeId">The bucket award type identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <returns></returns>
        [OperationContract]
        long usp_UC_PL_BucketAward_Insert(long bucketAwardTypeId, long playerId, int createdBy, long defaultProperty, DateTime? startDate, DateTime? endDate);

        [OperationContract]
        string AddPlayerAward(long playerId, long bucketAwardId, int sessionId, long propertyId, bool hasDapOverridePermission, int BucketViewId = 0);

        /// <summary>
        /// Gets the not assigned bucket award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns></returns>
        [OperationContract]
        List<BucketAward> GetNotAssignedBucketAward(long playerId, string statusList, List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null, bool? IsPrivate = null);

        /// <summary>
        /// Gets the player bucket awards by identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="bucketTransId">The bucket trans identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<BucketAwardDetail> GetPlayerBucketAwardsByID(long? BucketAwardId, long? bucketTransId);

        /// <summary>
        /// Gets the bucket award blackout by type identifier.
        /// </summary>
        /// <param name="bucketAwardBlackoutID">The bucket award blackout identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<BucketAwardBlackoutDetail> GetBucketAwardBlackoutByTypeID(long bucketAwardBlackoutID, long PlayerID);

        /// <summary>
        /// Gets the link types.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<LinkTypeInfo> getLinkTypes();

        /// <summary>
        /// Verifies the player linking.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="linkedplayerID">The linkedplayer identifier.</param>
        /// <param name="PlayerLinkType">Type of the player link.</param>
        /// <returns></returns>
        [OperationContract]
        List<string> VerifyPlayerLinking(long playerID, long linkedplayerID, long PlayerLinkType);

        /// <summary>
        /// Gets the ad group entry adjustment limits.
        /// </summary>
        /// <param name="agGroupIds">The ag group ids.</param>
        /// <returns></returns>
        [OperationContract]
        decimal GetADGroupEntryAdjustmentLimits(string agGroupIds);

        /// <summary>
        /// Gets the player running balances.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<Ati.Buckets.Models.BO.RunningBalance> GetPlayerRunningBalances(short bucketViewId, long playerId, DateTimeOffset? fromDTO, DateTimeOffset? toDTO, int userId);

        [OperationContract]
        List<Ati.Buckets.Models.BO.RunningBalanceDetail> GetPlayerRunningBalanceDetails(short bucketViewId, long playerId, DateTime gamingDate, int userId);
        /// <summary>
        /// Gets the cash back earning history.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<CashBackEarning> GetCashBackEarningHistory(long PlayerId);

        #region Issue Comp
        /// <summary>
        /// Gets the type of the outlet.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.TypeInfo> GetOutletType(long ID = 0);

        /// <summary>
        /// Gets the type of the comp items by outlet.
        /// </summary>
        /// <param name="CompTypeId">The comp type identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns></returns>
        [OperationContract]
        List<CompItemInfo> GetCompItemsByOutletType(long CompTypeId, string ADGroupList);

        /// <summary>
        /// Validates the user for issue comp.
        /// </summary>
        /// <param name="OutletId">The outlet identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns></returns>
        [OperationContract]
        List<OutletInfo> ValidateUserForIssueComp(long OutletId, string ADGroupList);

        /// <summary>
        /// Inserts the comp details audit.
        /// </summary>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="dtGamingDate">The dt gaming date.</param>
        /// <param name="dtActualDateTime">The dt actual date time.</param>
        /// <param name="strPlayerCompID">The string player comp identifier.</param>
        /// <param name="strAccountID">The string account identifier.</param>
        /// <param name="decPlayerCompBalance">The decimal player comp balance.</param>
        /// <param name="strCompItemId">The string comp item identifier.</param>
        /// <param name="strCompName">Name of the string comp.</param>
        /// <param name="strCompDesc">The string comp desc.</param>
        /// <param name="decCompQuantity">The decimal comp quantity.</param>
        /// <param name="decCompGross">The decimal comp gross.</param>
        /// <param name="decCompAmount">The decimal comp amount.</param>
        /// <param name="strCompAutoRedeem">The string comp automatic redeem.</param>
        /// <param name="strCompStatus">The string comp status.</param>
        /// <returns></returns>
        [OperationContract]
        bool InsertCompDetailsAUDIT(long lnPlayerId, DateTime dtGamingDate, DateTime dtActualDateTime, string strPlayerCompID, string strAccountID, decimal decPlayerCompBalance, string strCompItemId, string strCompName, string strCompDesc, decimal decCompQuantity, decimal decCompGross, decimal decCompAmount, string strCompAutoRedeem, string strCompStatus);

        /// <summary>
        /// Inserts the comp issuance log.
        /// </summary>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <param name="lnPropertyID">The ln property identifier.</param>
        /// <param name="lnCompdetailID">The ln compdetail identifier.</param>
        /// <param name="strIssuedBy">The string issued by.</param>
        /// <param name="strIssuedIP">The string issued ip.</param>
        /// <param name="strSupervisor">The string supervisor.</param>
        /// <param name="strSupervisorComments">The string supervisor comments.</param>
        /// <returns></returns>
        [OperationContract]
        int InsertCompIssuanceLog(long lnPlayerID, long lnPropertyID, long lnCompdetailID, string strIssuedBy, string strIssuedIP, string strSupervisor, string strSupervisorComments);

        /// <summary>
        /// Inserts the comp exception log.
        /// </summary>
        /// <param name="lnCompDetailID">The ln comp detail identifier.</param>
        /// <param name="lnReasonCodeID">The ln reason code identifier.</param>
        /// <param name="strExceptionLog">The string exception log.</param>
        /// <param name="strCreatedBy">The string created by.</param>
        /// <returns></returns>
        [OperationContract]
        int InsertCompExceptionLog(long lnCompDetailID, long lnReasonCodeID, string strExceptionLog, string strCreatedBy);

        /// <summary>
        /// Inserts the comp details.
        /// </summary>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <param name="lnCompTransID">The ln comp trans identifier.</param>
        /// <param name="lnOutletID">The ln outlet identifier.</param>
        /// <param name="lnCompItemID">The ln comp item identifier.</param>
        /// <param name="decCompAmount">The decimal comp amount.</param>
        /// <param name="decCompGross">The decimal comp gross.</param>
        /// <param name="intCompQuantity">The int comp quantity.</param>
        /// <param name="strCompStatus">The string comp status.</param>
        /// <param name="dtTransactionDate">The dt transaction date.</param>
        /// <param name="dtGamingDate">The dt gaming date.</param>
        /// <param name="strCompDesc">The string comp desc.</param>
        /// <param name="strTransStation">The string trans station.</param>
        /// <param name="decPlayerCompBalance">The decimal player comp balance.</param>
        /// <param name="strCreatedBy">The string created by.</param>
        /// <param name="dtCreateddate">The dt createddate.</param>
        /// <param name="strTransEmployee">The string trans employee.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet InsertCompDetails(long lnPlayerId, long lnPropId, long lnCompTransID, long lnOutletID, long lnCompItemID, decimal decCompAmount, decimal decCompGross, int intCompQuantity, string strCompStatus, DateTime dtTransactionDate, DateTime dtGamingDate, string strCompDesc, string strTransStation, decimal decPlayerCompBalance, string strCreatedBy, DateTime dtCreateddate, string strTransEmployee, long adGroupId);

        /// <summary>
        /// Gets the comp details by identifier.
        /// </summary>
        /// <param name="lnCompDetailId">The ln comp detail identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetCompDetailsById(long lnCompDetailId);


        /// <summary>
        /// Gets the comp issue details.
        /// </summary>
        /// <param name="CompDetailid">The comp detailid.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetCompIssueDetails(long CompDetailid);

        /// <summary>
        /// Gets the forms.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.TypeInfo> GetForms(long ID = 0);

        /// <summary>
        /// Inserts the overriding log.
        /// </summary>
        /// <param name="strIPAddress">The string ip address.</param>
        /// <param name="strComments">The string comments.</param>
        /// <param name="strSupervisorLogin">The string supervisor login.</param>
        /// <param name="strLoginUserName">Name of the string login user.</param>
        /// <param name="strNewValue">The string new value.</param>
        /// <param name="StrOriginalValue">The string original value.</param>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <param name="lnPropertyID">The ln property identifier.</param>
        /// <param name="lnOverrideTypeId">The ln override type identifier.</param>
        /// <param name="StrCreatedBy">The string created by.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="passwordUsed">The password used.</param>
        /// <returns></returns>
        [OperationContract]
        int InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue, string StrOriginalValue, long lnPlayerID, long lnPropertyID, OverRideType lnOverrideTypeId, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed);

        /// <summary>
        /// Validates the property configuration.
        /// </summary>
        /// <param name="StrPropertyList">The string property list.</param>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="StrConfigCode">The string configuration code.</param>
        /// <returns></returns>
        [OperationContract]
        bool ValidatePropertyConfig(string StrPropertyList, long lnPlayerId, string StrConfigCode);

        #endregion

        /// <summary>
        /// Inserts the player optins.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="optinTypeId">The optin type identifier.</param>
        /// <param name="flag">if set to <c>true</c> [flag].</param>
        /// <returns></returns>
        [OperationContract]
        bool InsertPlayerOptins(string universalPlayerId, int optinTypeId, bool flag);

        /// <summary>
        /// Gets the player optin types.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerOptin> GetPlayerOptinTypes(long playerId);

        /// <summary>
        /// Gets the earning table ratings by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<EarningRatingTableDetail> GetEarningTableRatingsById(long iRatingId);

        /// <summary>
        /// Gets the earning slot rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<EarningRatingSlotDetail> GetEarningSlotRatingById(long iRatingId);

        /// <summary>
        /// Gets the earning retail rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<EarningRetailRatingDetail> GetEarningRetailRatingById(long iRatingId);



        /// <summary>
        /// Redeems the offer.
        /// </summary>
        /// <param name="playerofferId">The playeroffer identifier.</param>
        /// <param name="redemptionAmount">The redemption amount.</param>
        /// <param name="redeemedBy">The redeemed by.</param>
        /// <param name="OutletId">The outlet identifier.</param>
        /// <param name="RedeemPropertyID">The redeem property identifier.</param>
        /// <param name="overrideBy">The override by.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <param name="isDapOverride">The is dap override.</param>
        /// <returns></returns>
        [OperationContract]
        long RedeemOffer(long playerofferId, decimal redemptionAmount, string redeemedBy, long? OutletId, long RedeemPropertyID, string overrideBy = null, long? playerId = null, long? propertyId = null, long? reasonCodeId = null, string source = null, long? sourcePropertyID = null, string authorizerID = null, bool? isDapOverride = false);

        /// <summary>
        /// Assigneds the offer by barcode.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="_lnPropId">The ln property identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        [OperationContract]
        AssignedOffer AssignedOfferByBarcode(string barCode, long PlayerID, string UserID, long _lnPropId, string propertyIDs, bool hasAssignPrivateOfferPermission);

        /// <summary>
        /// Gets the offer reason.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<OfferReasonCode> GetOfferReason();

        /// <summary>
        /// Gets the name of the offer printer.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        string GetOfferPrinterName();

        /// <summary>
        /// Gets the transaction type identifier.
        /// </summary>
        /// <param name="transactionTypeName">Name of the transaction type.</param>
        /// <returns></returns>
        [OperationContract]
        long GetTransactionTypeId(string transactionTypeName);

        //[OperationContract]
        //long GetBucketIDByBucketTypename(string BucketTypeName);

        /// <summary>
        /// Gets the theo earning reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> GetTheoEarningReasonCodes(long OverrideTypeId);

        /// <summary>
        /// Adjusts the status points theo calculate.
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns></returns>
        [OperationContract]
        bool adjustStatusPointsTheoCalc(StatusPointInfo objStatus);

        /// <summary>
        /// Adjusts the cashback points theo calculate.
        /// </summary>
        /// <param name="objCashbackPoint">The object cashback point.</param>
        /// <returns></returns>
        [OperationContract]
        bool adjustCashbackPointsTheoCalc(CashbackPointInfo objCashbackPoint);

        /// <summary>
        /// Redeems the comp.
        /// </summary>
        /// <param name="CompDetailID">The comp detail identifier.</param>
        /// <param name="CompAmount">The comp amount.</param>
        /// <param name="CompGross">The comp gross.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="CompStatus">The comp status.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        /// 

        [OperationContract]
        bool RedeemComp1(int bucketViewId, long playerId, long userId, long transactionId, decimal CompAmount, long PropertyID, ref string errorMessage);


        [OperationContract]
        bool RedeemComp(long CompDetailID, decimal CompAmount, decimal CompGross, string UpdatedBy, string CompStatus, long PropertyID);

        /// <summary>
        /// Voids the comp.
        /// </summary>
        /// <param name="CompDetailID">The comp detail identifier.</param>
        /// <param name="CompStatus">The comp status.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="CompType">Type of the comp.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="Comments">The comments.</param>
        /// <param name="ReasonCodeID">The reason code identifier.</param>
        /// <returns></returns>        
        [OperationContract]
        bool EBVoidComp(int bucketViewId, decimal compValue, long PlayerId, long PropertyId, long transactionId, long SessionUserId, string Comments, long? ReasonCodeID, ref string errorMessage);

        [OperationContract]
        bool RecoverIdVerified(long playerId);
        [OperationContract]
        bool UpdateIdVerificationStatus(bool idVerified, long playerId, long logedInUser);

        [OperationContract]
        bool VoidComp(long CompDetailID, string CompStatus, string UpdatedBy, string CompType, long PlayerId, long PropertyId, string Comments, long? ReasonCodeID);

        /// <summary>
        /// Gets the void comp reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ReasonCodeInfo> GetVoidCompReasonCodes(long OverrideTypeId);

        /// <summary>
        /// Updates the pending earning status.
        /// </summary>
        /// <param name="playerlID">The playerl identifier.</param>
        /// <param name="earningTypeID">The earning type identifier.</param>
        /// <param name="earningID">The earning identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="updatedby">The updatedby.</param>
        /// <returns></returns>
        [OperationContract]
        bool UpdatePendingEarningStatus(long pendingEarningId, string status, int userId, long propertyId, long interfaceID);

        /// <summary>
        /// Gets the player pending earning.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> GetPlayerPendingEarning(long playerId, int bucketViewId, long? propertyId, int? transactionInitiatorId, DateTime? fromDate, DateTime? toDate, int sessionUserId);

        [OperationContract]
        List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> GetPlayerOverflowEarning(long playerId, int bucketViewId, long? propertyId, int? transactionInitiatorId, DateTime? fromDate, DateTime? toDate, int sessionUserId);

        [OperationContract]
        List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> GetPlayerPendingEarningTransactions(long playerId, int bucketViewId, long? propertyId, int sessionUserId, DateTime gamingDate);

        [OperationContract]
        List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> GetPlayerOverflowEarningTransactions(long playerId, int bucketViewId, int sessionUserId, DateTime gamingDate, long? propertyId);

        [OperationContract]
        List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> GetPlayerEarnings(long playerId, int bucketViewId, long? propertyId, long? ruleId, int? transactionInitiatorId, DateTime? fromGamingDate, DateTime? toGamingDate, int sessionUserId);

        [OperationContract]
        List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> GetPlayerEarningTransactions(long playerId, int bucketViewId, int sessionUserId, DateTime gamingDate, long? propertyId);
        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DateTime usp_UC_X_Property_CurrentDatetime(long propertyID);

        /// <summary>
        /// Gets the player contact information.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        ContactInformatio GetPlayerContactInfo(string universalPlayerId, long PlayerId);

        /// <summary>
        /// Gets the incomplete profile flags.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<IncompleteProfileFlags> GetIncompleteProfileFlags(long PlayerID);

        /// <summary>
        /// Checks the do not contact flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        bool CheckDoNotContactFlag(long PlayerID);

        /// <summary>
        /// Checks the deceased flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        bool CheckDeceasedFlag(long PlayerID);

        /// <summary>
        /// Determines whether [is temporary player] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is temporary player] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsTempPlayer(long PlayerID);

        /// <summary>
        /// Buckets the conversion get by bucket property.
        /// </summary>
        /// <param name="BucketTypeID">The bucket type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet BucketConversion_GetByBucketProperty(long BucketTypeID, long PropertyID);

        /// <summary>
        /// Earnings the overflow reassign.
        /// </summary>
        /// <param name="EarningOverflowID">The earning overflow identifier.</param>
        /// <param name="BucketConversionID">The bucket conversion identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <returns></returns>
        [OperationContract]
        long EarningOverflow_Reassign(long EarningOverflowID, long BucketConversionID, string UserName);

        /// <summary>
        /// Earnings the overflow reinstate.
        /// </summary>
        /// <param name="EarningOverflowID">The earning overflow identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <returns></returns>
        [OperationContract]
        string EarningOverflow_ReinstateOrReassign(long playerId, Ati.Buckets.Models.Messages.Request.EarningRequestMessage earningRequestMessage, long? sessionUserId);

        [OperationContract]
        string PendingEarning_Activate(long playerId, List<Ati.Buckets.Models.Messages.Request.PendingEarningActivateRequestMessage> earningRequestMessage, long? sessionUserId);
        [OperationContract]
        void UpdateEarningStatus(long earningOverflowId, bool active, long? bucketConversionId, int userId, long propertyId);

        /// <summary>
        /// Gets the overflow earning detail get by identifier.
        /// </summary>
        /// <param name="detailId">The detail identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<OveflowEarningsDet> GetOverflowEarningDetailGetById(long detailId);

        /// <summary>
        /// Gets the ha lo connection string.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        string GetLoyaltyConnectionString();

        /// <summary>
        /// Gets the player tier information.
        /// </summary>
        /// <param name="strUniversalPlayerId">The string universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerInfo> GetPlayerTierInfo(string strUniversalPlayerId);

        /// <summary>
        /// Checks the player daily print limit.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="IsReIssue">if set to <c>true</c> [is re issue].</param>
        /// <returns></returns>
        [OperationContract]
        int CheckPlayerDailyPrintLimit(long PlayerId, long PropertyId, bool IsReIssue = false);

        /// <summary>
        /// Gets the system messages.
        /// </summary>
        /// <param name="MessageConfigID">The message configuration identifier.</param>
        /// <returns></returns>
        [OperationContract]
        string GetSystemMessages(long MessageConfigID);

        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerAddress> getPlayerAddress(string str_UniversalPlayerID);

        /// <summary>
        /// Gets all email.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerEmail> GetAllEmail(string str_UniversalPlayerID);

        /// <summary>
        /// Gets the player phone.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerPhone> getPlayerPhone(string str_UniversalPlayerID);

        /// <summary>
        /// Gets the player social.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ContactSocial> getPlayerSocial(long PlayerID);

        /// <summary>
        /// Gets the player SMS.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ContactSMS> getPlayerSMS(long PlayerID);

        /// <summary>
        /// Gets the address type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="AddressTypeID">The address type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.AddressType> GetAddressTypeList(long? propertyId, long? AddressTypeID);

        /// <summary>
        /// Gets the country code list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="CountryCodeId">The country code identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.CountryCode> GetCountryCodeList(long? propertyId, long? CountryCodeId, string countryCode = "");

        /// <summary>
        /// Gets the email type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="EmailTypeID">The email type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.EmailType> GetEmailTypeList(long? propertyId, long? EmailTypeID);

        /// <summary>
        /// Gets the phone type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="phoneTypeID">The phone type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PhoneType> GetPhoneTypeList(long? propertyId, long? phoneTypeID);

        /// <summary>
        /// Gets the social type list.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<SocialType> GetSocialTypeList();

        /// <summary>
        /// Gets the SMS type list.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<SmsType> GetSMSTypeList();

        /// <summary>
        /// Updates the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdateContactInformationAddress(PlayerAddress address, bool enableContactVerification);

        /// <summary>
        /// Inserts the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertContactInformationAddress(PlayerAddress address, bool enableContactVerification);

        /// <summary>
        /// Updates the contact information email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdateContactInformationEmail(PlayerEmail email, bool enableContactVerification);

        /// <summary>
        /// Inserts the contact information email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertContactInformationEmail(PlayerEmail email, bool enableContactVerification);

        /// <summary>
        /// Updates the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdatePlayerPhone(PlayerPhone phone);

        /// <summary>
        /// Inserts the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertPlayerPhone(PlayerPhone phone);

        /// <summary>
        /// Updates the contact information social.
        /// </summary>
        /// <param name="ContactSocial">The contact social.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdateContactInfoSocial(ContactSocial ContactSocial);

        /// <summary>
        /// Inserts the contact information social.
        /// </summary>
        /// <param name="ContactSocial">The contact social.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertContactInfoSocial(ContactSocial ContactSocial);

        /// <summary>
        /// Updates the contact information SMS.
        /// </summary>
        /// <param name="ContactSMS">The contact SMS.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdateContactInfoSMS(ContactSMS ContactSMS);

        /// <summary>
        /// Inserts the contact information SMS.
        /// </summary>
        /// <param name="ContactSMS">The contact SMS.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertContactInfoSMS(ContactSMS ContactSMS);

        /// <summary>
        /// Gets the player status flags list.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <returns></returns>
        [OperationContract]
        List<FlagType> GetPlayerStatusFlagsList(long playerid);
        [OperationContract]

        List<Models.BO.Flag.PlayerFlag> GetPlayerFlags(long playerid);

        /// <summary>
        /// Updates the player status flags.
        /// </summary>
        /// <param name="playerStatusFlag">The player status flag.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdatePlayerStatusFlags(PlayerStatusFlags playerStatusFlag);

        /// <summary>
        /// Get the player flag details.
        /// </summary>
        /// <param name="playerStatusFlag">The player status flag.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetPlayerFlagsDetail(long playerid, int flagTypeId, bool fetchHistory);

        /// <summary>
        /// Prs the get entry activation fail message.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="promoId">The promo identifier.</param>
        /// <param name="ticketCount">The ticket count.</param>
        /// <returns></returns>
        [OperationContract]
        string pr_GetEntryActivationFailMessage(string universalPlayerId, long promoId, int ticketCount);

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        [OperationContract]
        List<PreferenceProperty> ADGroupUserPropertyAccess(string groupList);

        /// <summary>
        /// Gets all active property.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<PreferenceProperty> GetAllActiveProperty();

        /// <summary>
        /// Gets the category by property identifier.
        /// </summary>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PreferenceCategory> GetCategoryByPropertyID(long? PropertyId);

        /// <summary>
        /// Gets the preference entry by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetPreferenceEntryByKey(long ID);

        /// <summary>
        /// Gets the by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetByKey(long ID);

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PreferenceCategoryID">The preference category identifier.</param>
        /// <param name="GroupList">The group list.</param>
        /// <param name="User">The user.</param>
        /// <param name="ADGroup">if set to <c>true</c> [ad group].</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetActive(long PlayerID, long? PropertyID, long? PreferenceCategoryID, string GroupList, string User, bool ADGroup = false);

        /// <summary>
        /// Gets the preference entry by preference.
        /// </summary>
        /// <param name="PreferenceID">The preference identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetPreferenceEntryByPreference(long PreferenceID);

        /// <summary>
        /// Updates the preference entry.
        /// </summary>
        /// <param name="Preferencesentry">The preferencesentry.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdatePreferenceEntry(CurrentPreferenceDetails Preferencesentry);

        /// <summary>
        /// Updates the preference.
        /// </summary>
        /// <param name="Preference">The preference.</param>
        /// <param name="PreferenceCategoryID">The preference category identifier.</param>
        /// <param name="isOriginal">if set to <c>true</c> [is original].</param>
        /// <returns></returns>
        [OperationContract]
        long Update_Preference(CurrentPreferenceDetails Preference, long? PreferenceCategoryID, bool isOriginal);

        /// <summary>
        /// Inserts the preference entry.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertPreferenceEntry(CurrentPreferenceDetails entity);

        /// <summary>
        /// Creates the preference.
        /// </summary>
        /// <param name="preferenceEntity">The preference entity.</param>
        /// <param name="User">The user.</param>
        /// <param name="Preference">The preference.</param>
        /// <returns></returns>
        [OperationContract]
        long Create_Preference(PreferenceEntity preferenceEntity, string User, string Preference);

        #region ENROLL Player

        /// <summary>
        /// Reads the spider configuration.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        bool ReadSpiderConfig();

        #region DropDown / Comman
        /// <summary>
        /// Gets the identification type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetIdentificationTypeList(long? propertyId);

        /// <summary>
        /// Gets the suffix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetSuffixList(long? propertyId);

        /// <summary>
        /// Gets the prefix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetPrefixList(long? propertyId);

        /// <summary>
        /// Gets the enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetEnrollmentTypeList(bool active, long? propertyId, long? enrollmentTypeId);
        /// <summary>
        /// Gets the enrollment defaults list.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        DataSet GetEnrollmentDefaultList();
        /// <summary>
        /// Gets the type of the gender.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.TypeInfo> GetGenderType();

        /// <summary>
        /// Gets the next univeral player identifier.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        string GetNextUniveralPlayerId();

        /// <summary>
        /// Gets the state code list.
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetStateCodeList(long? countryCodeId = null, string stateCode = "");

        /// <summary>
        /// Gets the nationality list.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        DataSet GetNationalityList();

        #endregion
        #region Player Identity
        /// <summary>
        /// Updates the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdatePlayer(PlayerEnrollmentInfo playerInfo);

        /// <summary>
        /// Inserts the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        EnrollmentSpyder InsertPlayer(PlayerEnrollmentInfo playerInfo, out string universalPlayerId);

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        PlayerEnrollmentInfo GetPlayerInfo(long playerId);
        #endregion

        #region Address
        /// <summary>
        /// Deletes the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        [OperationContract]
        long DeleteAddress(PlayerAddress address);

        /// <summary>
        /// Updates the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdateAddress(PlayerAddress address, bool enableContactVerification);

        /// <summary>
        /// Inserts the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertAddress(PlayerAddress address, bool enableContactVerification);

        /// <summary>
        /// Gets the address.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerAddressId">The player address identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerAddress> GetAddress(long playerId, long? playerAddressId);

        #endregion

        #region Identification
        /// <summary>
        /// Deletes the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        [OperationContract]
        long DeleteIdentification(PlayerIdentification identity);
        /// <summary>
        /// Inserts the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertIdentification(PlayerIdentification identity);
        /// <summary>
        /// Updates the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdateIdentification(PlayerIdentification identity);
        /// <summary>
        /// Gets the identification.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerIdentificationId">The player identification identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerIdentification> GetIdentification(long playerId, long? playerIdentificationId);

        #endregion

        #region Email
        /// <summary>
        /// Deletes the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        [OperationContract]
        long DeleteEmail(PlayerEmail email);

        /// <summary>
        /// Updates the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdateEmail(PlayerEmail email, bool enableContactVerification);

        /// <summary>
        /// Inserts the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertEmail(PlayerEmail email, bool enableContactVerification);

        /// <summary>
        /// Gets the email.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerEmailId">The player email identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerEmail> GetEmail(long playerId, long? playerEmailId);

        #endregion

        #region Telephone
        /// <summary>
        /// Deletes the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns></returns>
        [OperationContract]
        long DeletePhone(PlayerPhone phone);

        /// <summary>
        /// Updates the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns></returns>
        [OperationContract]
        long UpdatePhone(PlayerPhone phone);

        /// <summary>
        /// Inserts the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertPhone(PlayerPhone phone);

        /// <summary>
        /// Gets the phone.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerPhoneId">The player phone identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PlayerPhone> GetPhone(long playerId, long? playerPhoneId);

        #endregion

        #region SMS
        /// <summary>
        /// Deletes the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns></returns>
        [OperationContract]
        long DeleteSms(ContactSMS contactSms);

        /// <summary>
        /// Updates the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns></returns>
        [OperationContract]
        int UpdateSms(ContactSMS contactSms);

        /// <summary>
        /// Inserts the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns></returns>
        [OperationContract]
        int InsertSms(ContactSMS contactSms);

        /// <summary>
        /// Gets the SMS.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerSmsid">The player smsid.</param>
        /// <returns></returns>
        [OperationContract]
        List<ContactSMS> GetSms(long playerId, long? playerSmsid);

        #endregion

        #region Social Information
        /// <summary>
        /// Deletes the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns></returns>
        [OperationContract]
        long DeleteSocial(ContactSocial contactSocial);
        /// <summary>
        /// Updates the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns></returns>
        [OperationContract]
        int UpdateSocial(ContactSocial contactSocial);
        /// <summary>
        /// Inserts the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns></returns>
        [OperationContract]
        int InsertSocial(ContactSocial contactSocial);

        /// <summary>
        /// Gets the social.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerSocialId">The player social identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ContactSocial> GetSocial(long playerId, long? playerSocialId);

        #endregion

        #region Player PIN
        /// <summary>
        /// Inses the upd pin.
        /// </summary>
        /// <param name="pinInfo">The pin information.</param>
        /// <returns></returns>
        [OperationContract]
        long InsUpdPin(EnrollPlayerPin pinInfo);

        /// <summary>
        /// Gets the encryption key.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        string getEncryptionKey();

        /// <summary>
        /// Adds the pin.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="EncryptionKey">The encryption key.</param>
        /// <param name="DefaultProprtyId">The default proprty identifier.</param>
        /// <param name="Pin">The pin.</param>
        /// <param name="UserHostAddress">The user host address.</param>
        /// <param name="LoginName">Name of the login.</param>
        /// <returns></returns>
        [OperationContract]
        bool AddPin(long PlayerId, string EncryptionKey, long DefaultProprtyId, string Pin, string UserHostAddress, string LoginName);
        #endregion

        #region Duplicate Account
        /// <summary>
        /// Gets the duplicate account.
        /// </summary>
        /// <param name="firstName">The first name.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="birthDate">The birth date.</param>
        /// <param name="gender">The gender.</param>
        /// <param name="city">The city.</param>
        /// <param name="state">The state.</param>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetDuplicateAccount(string firstName, string lastName, DateTime? birthDate, string gender, string city, string state, string address, string identificationType, string identificationId);

        /// <summary>
        /// Gets the duplicate account detail.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetDuplicateAccountDetail(long playerId);

        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetPropertyPlay(long playerId);
        #endregion

        #region Status
        /// <summary>
        /// Gets the contact type status.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        DataSet GetContactTypeStatus();
        #endregion

        #region Get Required Field
        /// <summary>
        /// Gets the enrollment required field.
        /// </summary>
        /// <param name="EnrollmentTypeID">The enrollment type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        EnrollmentTypeCriteria GetEnrollmentRequiredField(long? EnrollmentTypeID);
        /// <summary>
        /// Gets the other criteria.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        OtherCriteria GetOtherCriteria();
        /// <summary>
        /// Gets the identification fields.
        /// </summary>
        /// <param name="IdentificationMasterID">The identification master identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<IdentificationTypeField> GetIdentificationFields(long IdentificationMasterID);
        /// <summary>
        /// Gets the enrollment exception.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<EnrollmentException> GetEnrollmentException();

        #endregion Get Required Field

        #region GetIdentificationDetails and flags
        /// <summary>
        /// Gets the indentification validation check.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetIndentificationValidationCheck(long playerId);
        /// <summary>
        /// Checks the temporary account.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        bool CheckTempAccount(long PlayerID);
        /// <summary>
        /// Checks the temporary address flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        bool CheckTempAddressFlag(long PlayerID);

        #endregion
        #endregion

        /// <summary>
        /// Gets the scan data by key.
        /// </summary>
        /// <param name="ScanDataKey">The scan data key.</param>
        /// <param name="propertyId">The scan data key.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetScanDataByKey(string ScanDataKey, long propertyId);

        /// <summary>
        /// Determines whether [is time frame overlap] [the specified player identifier].
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerAddrId">The player addr identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        ///   <c>true</c> if [is time frame overlap] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsTimeFrameOverlap(long playerId, long playerAddrId, DateTime startDate, DateTime endDate);

        /// <summary>
        /// Gets the maximum name of the lengthfor player first and last.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<string> GetMaxLengthforPlayerFirstAndLastName();

        /// <summary>
        /// Gets the secondary user authorization configuration.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        bool GetSecondaryUserAuthorizationConfig();

        #region SideCarAutoUpdater
        /// <summary>
        /// Gets the current version.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        GetCurrentVersionResponse GetCurrentVersion();

        /// <summary>
        /// Sets the client version.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        [OperationContract]
        SetClientVersionResponse SetClientVersion(SetClientVersionRequest request);
        #endregion

        #region EventBlocks

        /// <summary>
        /// Gets the event blocks.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns></returns>
        [OperationContract]
        List<EventBlocks> GetEventBlocks(long playerid, string statusList);
        /// <summary>
        /// Gets the event schedule.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="ADUserGroup">The ad user group.</param>
        /// <returns></returns>
        [OperationContract]
        List<EventSchedule> GetEventSchedule(long playerid, String ADUserGroup);
        /// <summary>
        /// Gets the event schedule by event.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="eventid">The eventid.</param>
        /// <param name="BlockAllocationID">The block allocation identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<EventSchedule> GetEventScheduleByEvent(long playerid, long eventid, long BlockAllocationID);
        /// <summary>
        /// Gets the guest list.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="blockAllocationId">The block allocation identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<GuestList> GetGuestList(long playerid, long eventId, long blockAllocationId);
        /// <summary>
        /// Gets the block allocation status.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<BlockAllocationStatus> GetBlockAllocationStatus();
        /// <summary>
        /// Gets the event shedule block.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<EventSheduleBlock> GetEventSheduleBlock(long eventId);
        /// <summary>
        /// Inserts the block allocation.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="EventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="allocationStatusIDInsertBlockAllocation">The allocation status identifier insert block allocation.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertBlockAllocation(long playerid, long EventScheduleBlockID, long allocationStatusIDInsertBlockAllocation, int allocationCount, string CreatedBy, long defaultPropertyID);
        /// <summary>
        /// Inserts the block allocation guest.
        /// </summary>
        /// <param name="playeid">The playeid.</param>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertBlockAllocationGuest(long playeid, long BlockallocationID, string CreatedBy);
        /// <summary>
        /// Gets the event block count.
        /// </summary>
        /// <param name="evenScheduleBlocktId">The even schedule blockt identifier.</param>
        /// <returns></returns>
        [OperationContract]
        EventBlockCount GetEventBlockCount(long evenScheduleBlocktId);
        /// <summary>
        /// Updates the block allocation.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        decimal UpdateBlockAllocation(long blockallocationId, long allocationStatusId, int allocationCount, string updatedBy, long? transactionId = null);

        /// <summary>
        /// Deletes the block allocation guest.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <returns></returns>
        [OperationContract]
        long DeleteBlockAllocationGuest(long BlockallocationID);
        #endregion

        /// <summary>
        /// Gets the scheduled tours by player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="ActiveStatus">The active status.</param>
        /// <returns></returns>
        [OperationContract]
        List<Tour> GetScheduledToursByPlayerId(long PlayerID, bool? ActiveStatus = null);

        /// <summary>
        /// Gets the property dap plan.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetPropertyDapPlan(long playerId);

        /// <summary>
        /// Gets the property da pby player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<PropertyDAPPlayerPlans> GetPropertyDAPbyPlayerID(long playerId);


        /// <summary>
        /// Gets the user transaction log.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="CorpPropCode">The corp property code.</param>
        /// <param name="FromDate">From date.</param>
        /// <param name="ToDate">To date.</param>
        /// <param name="TranID">The tran identifier.</param>
        /// <returns></returns>
        [OperationContract]
        ObservableCollection<PlayerTransactionLogs> getUserTransactionLog(string UserID = null, string CorpPropCode = null, DateTime? FromDate = null, DateTime? ToDate = null, long? TranID = null);

        /// <summary>
        /// Gets the transaction log user identifier.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<PlayerTransactionLogs> getTransactionLogUserID();

        /// <summary>
        /// Gets the player transaction log.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="TranID">The tran identifier.</param>
        /// <returns></returns>
        [OperationContract]
        ObservableCollection<PlayerTransactionLogs> getPlayerTransactionLog(long PlayerID, long? TranID = null);

        /// <summary>
        /// Gets the configuration details by configuration value.
        /// </summary>
        /// <param name="StrCode">The string code.</param>
        /// <returns></returns>
        [OperationContract]
        string GetConfigDetailsByConfigValue(string StrCode);
        /// <summary>
        /// Gets the configuration details list by identifier.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<ConfigDetailValues> GetConfigDetailsListById(long configID);

        /// <summary>
        /// Inserts the card track data.
        /// </summary>
        /// <param name="TrackData">The track data.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="strlogin">The strlogin.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertCardTrackData(string TrackData, long playerID, string strlogin);

        /// <summary>
        /// Gets the universal player by encore identifier.
        /// </summary>
        /// <param name="EncoreID">The encore identifier.</param>
        /// <returns></returns>
        [OperationContract]
        string GetUniversalPlayerByEncoreID(string EncoreID);
        /// <summary>
        /// Checks the duplicate encore identifier.
        /// </summary>
        /// <param name="EncoreID">The encore identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="CardString">The card string.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet CheckDuplicateEncoreID(string EncoreID, long PlayerID, string CardString);

        /// <summary>
        /// Gets the player comp base balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        decimal GetPlayerCompBaseBalance(long playerID);
        /// <summary>
        /// Gets the player comp bonus balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        decimal GetPlayerCompBonusBalance(long playerID);
        /// <summary>
        /// Gets the player comp promo balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        decimal GetPlayerCompPromoBalance(long playerID);
        /// <summary>
        /// Gets the player cash back point base balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        decimal GetPlayerCashBackPointBaseBalance(long playerID);
        /// <summary>
        /// Gets the player cash back point bonus balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        decimal GetPlayerCashBackPointBonusBalance(long playerID);
        /// <summary>
        /// Gets the player cash back point promo balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        decimal GetPlayerCashBackPointPromoBalance(long playerID);

        /// <summary>
        /// Gets the buckets.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        List<BucketDisplayName> GetBuckets();

        /// <summary>
        /// Gets the default Expiration date for Promo's adjustment transaction.
        /// </summary>
        /// <param name="adjustmentDate">The adjustment date.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        ExpirationRule getDefaultPromoExpirationDate(DateTime? adjustmentDate, long propertyID);

        /// <summary>
        /// Determines whether [is player promotion balance freeze] [the specified player identifier].
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player promotion balance freeze] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsPlayerPromotionBalanceFreeze(long playerId);


        /// <summary>
        /// Gets the frozen bucket balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="bucketType">Type of the bucket.</param>
        /// <returns></returns>
        [OperationContract]
        List<BucketBalanceDataStore> GetFrozenBucketBalance(long playerID, BucketType bucketType);

        /// <summary>
        /// Uns the freeze bucket balance.
        /// </summary>
        /// <param name="frozenBucketBalanceList">The frozen bucket balance list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="propertyId">The property identifier.</param>
        [OperationContract]
        void UnFreezeBucketBalance(List<BucketBalanceDataStore> frozenBucketBalanceList, string updatedBy, long propertyId);

        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        [OperationContract]
        void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogout = false);

        /// <summary>
        /// Validates the comp detail identifier.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <param name="playerid">The playerid.</param>
        /// <param name="propertyid">The propertyid.</param>
        /// <param name="compDetailid">The comp detailid.</param>
        /// <param name="accountId">The account identifier.</param>
        /// <param name="checkForCashback">if set to <c>true</c> [check for cashback].</param>
        /// <returns></returns>
        [OperationContract]
        bool ValidateCompDetailID(long? transactionId, long playerid, long propertyid, long compDetailid, string accountId, bool checkForCashback = true);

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
        [OperationContract]
        bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag, string Comments);

        /// <summary>
        /// Search for configurations
        /// </summary>
        /// <param name="searchCriteria">The search criteria.</param>
        /// <returns></returns>
        [OperationContract]
        List<LoyaltyConfiguration> SearchConfiguration(LoyaltyConfiguration searchCriteria);

        /// <summary>
        /// Adds the remove deaceased flag.
        /// </summary>
        /// <param name="isPlayerDeceased">if set to <c>true</c> [is player deceased].</param>
        [OperationContract]
        DataSet AddRemoveDeaceasedFlag(long playerId, bool isPlayerDeceased, string userId);

        /// <summary>
        /// Gets the outlets.
        /// </summary>
        /// <param name="outletId">The outlet identifier.</param>
        /// <param name="outletName">Name of the outlet.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <returns></returns>
        [OperationContract]
        List<OutletInfo> GetOutlets(long outletId, string outletName, bool active);

        [OperationContract]
        bool IsAccountDigitConversionEnabled();

        [OperationContract]
        string ConvertFromNineDigitPlayerID(string strUnivPlayerId);

        [OperationContract]
        List<EventSheduleBlock> GetEventBlockDetails(long playerId);

        [OperationContract]
        List<EventSheduleBlock> GetEventBlockDetail(long eventScheduleBlockId);

        [OperationContract]
        bool IsPlayerCheckedIn(long playerID, string groupList);

        [OperationContract]
        bool IsPlayerInHouse(long playerID, long propertyID);

        [OperationContract]
        bool GetPlayer_ValidatePlayerFlagType(long playerID, PlayerFlagType flagType);

        /// <summary>
        /// Gets all properties.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PropertyName">Name of the property.</param>
        /// <param name="PropertyDesc">The property desc.</param>
        /// <param name="Active">The active.</param>
        /// <param name="RegionID">The region identifier.</param>
        /// <param name="CorpProp">The corp property.</param>
        /// <param name="CorpPropMsg">The corp property MSG.</param>
        /// <param name="CalcTierPoints">The calculate tier points.</param>
        /// <param name="CalcComps">The calculate comps.</param>
        /// <param name="CalcPoints">The calculate points.</param>
        /// <param name="IncludeFreePlay">The include free play.</param>
        /// <param name="TimeZone">The time zone.</param>
        /// <param name="TimeZoneDiff">The time zone difference.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="UpdatedDate">The updated date.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="DayLightSavingEnabled">The day light saving enabled.</param>
        /// <param name="CompOnDAP">The comp on dap.</param>
        /// <returns></returns>
        [OperationContract]
        List<UC_X_Property> GetAllProperties(long? PropertyID = null, string PropertyName = null, string PropertyDesc = null, bool? Active = null, long? RegionID = null, string CorpProp = null, string CorpPropMsg = null, bool? CalcTierPoints = null, bool? CalcComps = null, bool? CalcPoints = null, bool? IncludeFreePlay = null, string TimeZone = null, int? TimeZoneDiff = null, string CreatedBy = null, DateTime? CreatedDate = null, DateTime? UpdatedDate = null, string UpdatedBy = null, bool? DayLightSavingEnabled = null, bool? CompOnDAP = null);

        /// <summary>
        /// Gets the name of the active properties by.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="propList">The property list.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetActivePropertiesByName(string name = null, string propList = null);

        /// <summary>
        /// Gets the earning hotel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<EarningHotelRating> GetEarningHotelRatingById(long iRatingId);

        /// <summary>
        /// Gets the earning parimutuel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<EarningParimutuelRating> GetEarningParimutuelRatingById(long iRatingId);

        [OperationContract]
        List<EarningRatingOtherDetail> GetEarningOtherRatingById(long iRatingId);

        /// <summary>
        /// Gets the player pin.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="encryptionKey">The encryption key.</param>
        /// <returns></returns>
        [OperationContract]
        ATI.Loyalty.PlayerPin.PlayerPin GetPlayerPin(long playerID, string encryptionKey);

        /// <summary>
        /// Gets the pin change configuration.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        long getPinChangeConfiguration();

        /// <summary>
        /// Processes the pin create update universe.
        /// </summary>
        /// <param name="str_PlayerCode">The string player code.</param>
        /// <param name="str_PropertyIDCode">The string property identifier code.</param>
        /// <param name="str_PlayerPIN">The string player pin.</param>
        /// <param name="str_CreatedUpdatedBy">The string created updated by.</param>
        /// <param name="str_sourcePropertyID">The string source property identifier.</param>
        /// <param name="str_userId">The string user identifier.</param>
        /// <param name="str_authorizerID">The string authorizer identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet ProcessPINCreateUpdateUniverse(string str_PlayerCode, string str_PropertyIDCode,
           string str_PlayerPIN, string str_CreatedUpdatedBy, long str_sourcePropertyID, string str_userId, string str_authorizerID);

        /// <summary>
        /// Gets the patron logix mod configuration.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        int getPatronLogixModConfig();

        [OperationContract]
        int getBadPinvaidateLimit();

        /// <summary>
        /// Gets the type.
        /// </summary>
        /// <param name="str_TransactionType">Type of the string transaction.</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.TypeInfo> GetType(string str_TransactionType);

        /// <summary>
        /// Gets the universe property code.
        /// </summary>
        /// <param name="IsUniverse">if set to <c>true</c> [is universe].</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.TypeInfo> GetUniversePropCode(bool IsUniverse);

        /// <summary>
        /// Transactions the insert.
        /// </summary>
        /// <param name="ln_MessageID">The ln message identifier.</param>
        /// <param name="ln_PropertyID">The ln property identifier.</param>
        /// <param name="ln_PlayerID">The ln player identifier.</param>
        /// <param name="int_PlayerMod">The int player mod.</param>
        /// <param name="str_MessageVersion">The string message version.</param>
        /// <param name="str_TransactionType">Type of the string transaction.</param>
        /// <param name="str_CreatedBy">The string created by.</param>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <param name="str_PropertyCode">The string property code.</param>
        /// <param name="int_Priority">The int priority.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet TransactionInsert(long ln_MessageID, long ln_PropertyID, long ln_PlayerID,
            int int_PlayerMod, string str_MessageVersion, string str_TransactionType,
            string str_CreatedBy, string str_UniversalPlayerID, string str_PropertyCode, int int_Priority);

        /// <summary>
        /// Transactions the control insert.
        /// </summary>
        /// <param name="ln_TransactionID">The ln transaction identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet TransactionControlInsert(long ln_TransactionID);

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetPropertyByPropID(long lnPropId);

        /// <summary>
        /// Enrolls the foreign player.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="pushEnrollmentPropertyID">The push enrollment property identifier.</param>
        /// <param name="userID">The user identifier.</param>
        [OperationContract]
        void EnrollForeignPlayer(long playerID, string universalPlayerID, long pushEnrollmentPropertyID, long userID);

        /// <summary>
        /// Determines whether [is player pin locked] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player pin locked] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsPlayerPinLocked(long playerID);

        [OperationContract]
        List<Ati.Buckets.Models.BO.BalanceExpiration> IsPlayerBucketBalanceExceptionApplied(long PlayerID);
        /// <summary>
        /// Gets the property configuration.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        [OperationContract]
        List<UC_X_ConfigPropDetail> GetPropertyConfig(string configCode, long propertyId);

        [OperationContract]
        KioskUrl GetKioskUrl(string userName, string domainName);

        [OperationContract]
        void UpdateBadPinCount(long pinID, string universalPlayerID, string updatedBy, int badPinCount, long propertyID, string source, string userID);

        /// <summary>
        /// Validate player pin repeat process
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="playerPIN"></param>
        /// <returns></returns>
        [OperationContract]
        bool ProcessPINRepeatValidate(long playerID, string playerPIN);

        [OperationContract]
        bool PublishRequestToOutbound(List<UC_ST_OutboundTransaction> data, long? SessionUserId);
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adGroups = "", long patronId = 0);

        [OperationContract]
        long AssignExclusionToPatron(ATI.Loyalty.Lite.Entity.ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate);

        /// <summary>
        /// Gets the patron exclusions.
        /// </summary>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="userGroup">The user group.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="isIncludeRestrictedList">if set to <c>true</c> [is include restricted list].</param>
        /// <returns></returns>
        [OperationContract]
        List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetPatronExclusions(long patronId, DateTimeOffset currentDate, string userGroup, bool active = true, bool isIncludeRestrictedList = false);
        [OperationContract]
        /// <summary>
        /// Gets the player archival activity.
        /// </summary>
        DataTable GetPlayerArchivalActivity(long playerId);
        [OperationContract]
        /// <summary>
        /// Insert into player archiving details mass upload
        /// </summary> 
        DataSet InsertIntoPlayerArchivingDetailsMassUpload(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId);
        [OperationContract]
        /// <summary>
        /// Update the player archiving details stop status code
        /// </summary> 
        bool UpdatePlayerArchivingDetailsStopStatusCode(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId, DataTable propertiesGamingDates = null);
        [OperationContract]
        /// <summary>
        /// Update a player as "Not Archived".
        /// </summary>
        bool UpdateNotArchivePlayer(PlayerUnArchive unArchive);
        [OperationContract]
        /// <summary>
        /// Get login details.
        /// </summary>
        UserLoginDataStore GetLoginDetails(string domain, string userName);

        /// <summary>
        /// Gets the player archival last activity date.
        /// </summary>
        [OperationContract]
        DataTable GetArchivalLastActivity(long playerId, long defaultPropertyId);

        [OperationContract]
        List<PlayerExclusionFlagStatus> GetPatronExclusionStatus(long patronId, DateTimeOffset currentDate);

        /// <summary>
        /// Gets Player Profitability Data
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="propertyIdCsv"></param>
        /// <param name="currentPropertyDateTime"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="truncationLength"></param>
        /// <param name="userId"></param>
        /// <param name="adGroupIds"></param>
        /// <param name="isLinkedPlayerDetailNeeded"></param>
        /// <returns></returns>
        [OperationContract]
        PlayerProfitabilityData GetPlayerProfitabilityData(long playerId, string propertyIdCsv, DateTime currentPropertyDateTime, DateTime startDate, DateTime? endDate, int truncationLength, int userId, List<long> adGroupIds, bool isLinkedPlayerDetailNeeded = false);

        /// <summary>
        /// Gets the player restriction.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="hasDapOverridePermission">if set to <c>true</c> [has dap override permission].</param>
        /// <returns></returns>
        [OperationContract]
        PlayerRestriction GetPlayerRestriction(long propertyId, string universalPlayerId, Restrictions restriction, bool hasDapOverridePermission = false);

        /// <summary>
        /// Resolves the restriction from rating type identifier.
        /// </summary>
        /// <param name="ratingTypeId">The rating type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        Restrictions ResolveRestrictionFromRatingTypeId(long ratingTypeId);

        [OperationContract]
        Restrictions ResolveRestrictionFromTransactionInitiator(string transactionType);

        /// <summary>
        /// Clears the player restriction cache.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        [OperationContract]
        bool ClearPlayerRestrictionCache(long propertyId, string universalPlayerId);

        [OperationContract]
        /// <summary>
        /// Synchronizes the player after enrollment.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="sourceProperty">The source property.</param>
        void SyncPlayerAfterEnrollment(long playerID, string universalPlayerID, long propertyId, long userId, string transEmployee, long? sourceProperty = null);

        [OperationContract]
        List<UC_X_Config> LoadAllConfiguration();
        [OperationContract]
        UserLoginDataStore GetUserLoginDetail(string domain, string userName);
        [OperationContract]
        string DeletePlayerPromoOffer(long? sessionUserId, long offerId);
        [OperationContract]
        string AddPlayerOffer(long? sessionUserId, long offerId, long propertyId, bool hasDapOverridePermission);
        [OperationContract]
        List<EbBucketStore.BucketInfo> GetAllExtendedBuckets(long? sessionUserId);
        [OperationContract]
        List<EbBucketStore.Currencies> GetBucketCurrencies(long? sessionUserId);
        [OperationContract]
        List<EbBucketView.BucketViewInfo> GetAllBucketViews(long? sessionUserId);
        [OperationContract]
        EbBucketStore.BucketLookup GetBucketLookUps(long? sessionUserId);

        [OperationContract]
        string PostAdjustment(long? sessionUserId, Transactions.AdjustmentRequestMessage adjustmentRequestMessage);

        [OperationContract]
        string PostPromoAdjustment(long? sessionUserId, Transactions.PromoAdjustmentRequestMessage adjustmentRequestMessage);

        [OperationContract]
        IEnumerable<BucketViewAdGroup> GetAllBucketViewAdGroup(long? adGroupId);

        [OperationContract]
        List<Ati.Buckets.Models.BO.PlayerCompTransaction> PlayerTransaction(long? sessionUserId, long playerId, PlayerTransactionSearchOption playerTransactionSearch);

        [OperationContract]
        List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail> PlayerTransactionDetail(long transactionId, long sessionUserId);

        [OperationContract]
        List<ExclusionPlanName> GetExclusionPlanNames(long? playerId = null, long? statusCodeId = null);

        [OperationContract]
        int ApplyExceptions(Ati.Buckets.Models.BO.BalanceExpiration balanceExpiration);

        [OperationContract]
        int getInterfaceId(string interfaceName);

        [OperationContract]
        List<Outlet> GetEBOutlets(long sessionUserId);

        [OperationContract]
        ADCompLimitsList GetCompLimits(long? sessionUserId, long adGroupId);

        [OperationContract]
        List<CompItem> GetCompItems(long? sessionUserId);

        [OperationContract]
        List<AllBucketLimits> GetAllBucketLimits(long? sessionUserId);

        [OperationContract]
        List<DcompBalance> GetDcompBalance(long? sessionUserId, long playerId, string propertyIds, string bucketViewIds);

        [OperationContract]
        List<ADGroup> GetCompLimitsForPlayer(long playerId, List<long> adGroupIDs, int bucketViewId, DateTime gamingDate,
            long userId);

        [OperationContract]
        IEnumerable<BucketBalanceInfo> GetAllBucketBalanceInfo(long? sessionUserId, long playerId, bool isFreePlayUniversalOnly = false, long defaultPropertyId = 0);

        [OperationContract]
        Tuple<bool, string> IssueCompToPlayer(long? sessionUserId, CompIssueInfo compIssueInfo, ref string compNumber, ref long transactionId);

        [OperationContract]
        DateTime GetPropertyGamingDate(long propertyId, DateTimeOffset dto);

        /// <summary>
        /// GetAll NonUniverseProperties with GamingDate
        /// </summary>
        /// <param name="excludeChildAndNonCasino"></param>
        /// <returns></returns>
        [OperationContract]
        DataTable GetAllNonUniversePropertiesGamingDate(bool excludeChildAndNonCasino = false);

        [OperationContract]
        DateTime ConvertedPropertyDateTimeByPropertyId(DateTime dateTime, long propertyId);

        [OperationContract]
        List<ActiveDirectoryGroupInfo> GetActiveDirectoryGroups();

        [OperationContract]
        Tuple<bool, string> RedeemComps(long? sessionUserId, CompIssueReversal compIssueReversal);

        [OperationContract]
        (bool, string, long) VoidComps(long? sessionUserId, long playerId, List<CompIssueReversal> compIssueReversal);

        [OperationContract]
        List<TransactionTypes> GetTransactionInitiators();

        [OperationContract]
        List<SharedEntity.Rule> GetRules(bool? activeFlag, bool? editableFlag, bool? viewableFlag, int pageSize, int pageIndex);

        [OperationContract]
        List<PlayerEarnings> GetPlayerTierPointEarnings(long? sessionUserId, long playerId, PlayerEarningSearchOption filters);

        [OperationContract]
        List<PlayerEarningTransactions> GetPlayerEarningTransactionDetails(long? sessionUserId, long playerId, PlayerEarningDetailSearchOption filters);

        [OperationContract]
        List<Ati.Buckets.Models.BO.PlayerPromoTransactions> GetPlayerPromoTransactions(long playerId, long UpdatedBy, PlayerPromoTransactionSearchOption playerPromoTransactionSearchOption);

        [OperationContract]
        List<Ati.Buckets.Models.BO.PlayerPromoTransactionDetail> GetPlayerPromoTransactionDetail(long transactionId, long UpdatedBy);

        [OperationContract]
        List<BucketViewInfo> GetBucketViews(long UpdatedBy);

        [OperationContract]
        List<PopupProperty> GetBucketBalancePopupProperties();

        [OperationContract]
        DateTime GetPropertyDateTime(long propertyId);

        [OperationContract]
        List<BucketViewPropertyBucketBalance> GetAllBucketViewBalanceByProperty(long playerId, long propertyId, long? sessionUserId);
        [OperationContract]
        List<BucketViewAdGroup> GetAllBucketViewAdGroups(List<long> adGroupIds, bool isForceReload = false);

        [OperationContract]
        DataSet GetPlayerEarnedTodayBalance(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission);

        [OperationContract]
        List<PlayerBucketBalanceInfo> GetPlayerBucketBalances(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission);
        [OperationContract]
        List<string> GetPlayerFlagNames(long playerId);

        [OperationContract]
        long GetUserTransactionLogTypeId(string userTransactionLogType);

        [OperationContract]
        void AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetail, string userId);

        [OperationContract]
        IEnumerable<BoTransaction.PlayerFrozenBucket> GetPlayerFrozenBuckets(long playerId, long? sessionUserId);

        [OperationContract]
        long UnFreezePlayerFrozenBuckets(long playerId, List<BoTransaction.PlayerFrozenBucket> frozenBuckets, long? sessionUserId);

        [OperationContract]
        IEnumerable<BoTransaction.GroupFrozenBucket> GetPlayerFrozenGroups(long playerId, long? sessionUserId);

        [OperationContract]
        long UnFreezePlayerFrozenGroups(long playerId, List<BoTransaction.GroupFrozenBucket> frozenGroups, long? sessionUserId);

        [OperationContract]
        long PublishMessageForRedeemption(PointInfo redeemRequestMessage, long? sessionUserId, out string message);

        [OperationContract]
        string GetPropertyTimeZoneInfo(long propertyId);

        [OperationContract]
        void ProcessTierEvaluation(long playerId, long propertyId, int bucketId, bool isDemoteOnRecalc);

        [OperationContract]
        void PublishMessageToOutbound(DataSet ds, long? sessionUserId);

        [OperationContract]
        int ImageToDatabase(long playerID, byte[] playerImage, byte[] IDimage);

        [OperationContract]
        List<UC_PL_Card> GetPlayerCardsByPlayerId(long playerId);

        [OperationContract]
        string GenerateNewOCR(long playerId);

        [OperationContract]
        List<PlayerCardSeeds> PlayerCardSeedsGetAll(long playerId);
        [OperationContract]
        UC_PL_Player GetUniversalIdFromMagneticCardSwipeNumber(string cardSwipe);

        [OperationContract]
        long GetContactStatusId(ContactStatusTypeEnum contactStatus);

        [OperationContract]
        DataSet AssignSameOffertoMultiplePatron(PatronOffer offer);
        [OperationContract]
        DataSet RemoveOfferFromMultiPlePlayers(long? offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId);

        [OperationContract]
        DateTimeOffset? GetPropertyTimeZoneDate(string timeZone, DateTime dateTime);

        [OperationContract]
        List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool active);

        [OperationContract]
        IEnumerable<ContactVerificationResponse> GetSugguestedContactsFromAPI(int sessionUserId, List<VerificationQueryParams> verificationQuery);

        [OperationContract]
        List<ContactVerificationStatus> GetContactVerificationStatus();

        [OperationContract]
        bool AddPlayersToGroup(int groupMasterId, List<Patron> patrons, out string message, long sessionUserId, string source = "");

        [OperationContract]
        bool DeletePlayerFromGroup(int groupMasterId, string playerIds, long sessionUserId, out string errorMessage, string source = "");

        [OperationContract]
        long PostPublisherMessage(GroupBenefitsAssignmentRemovalRequest data, string routingKey, string messageType, long sessionUserId);

        [OperationContract]
        List<Group> GetGroups(GroupFilter groupFilter, long sessionUserId);

        [OperationContract]
        List<GroupType> GetGroupTypes(GroupTypeFilter groupTypeFilter, long sessionUserId);

        [OperationContract]
        PlayerValid IsPlayerValid(long? PlayerId, string UniversalPlayerId);

        [OperationContract]
        (long, decimal) GetTransactionToVoid(long? GroupTransactionID, long? EBTransactionID);
        [OperationContract]
        List<BucketBalanceExpiration> GetBucketBalanceExpirationByPlayerId(long playerId);

    }
}
