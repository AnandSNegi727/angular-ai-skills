using HA.Common.Authentication;
using HA.Common.Shared.Entities;
using HA.HALo.Common.Shared;
using OasisLoyalty.UniMergeService.Shared.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using static OasisLoyalty.UniMergeService.Shared.Enums.Enums;

namespace OasisLoyalty.UniMergeService.Shared.Interfaces
{
    /// <summary>
    /// IUniMergeServiceDAL Interface.
    /// </summary>
    public interface IUniMergeServiceDAL
    {
        int CommandTimeout { get; }
        /// <summary>
        /// Logs to database.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        void LogToDatabase(string message, MessageType messageType, long? transactionId = default(long?));

        /// <summary>
        /// Gets the display name of the bucket.
        /// </summary>
        /// <returns></returns>
        DisplayNames GetBucketDisplayName();
        /// <summary>
        /// Merges the stop code.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergeStopCode(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID);
        /// <summary>
        /// Merges the tier points.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergeTierPoints(long mergeActionID, long playerId,long universalPropertyId, long mergeDetailID, bool demoteFlag = false);
        /// <summary>
        /// Merges the player information.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergePlayerInfo(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID);
        /// <summary>
        /// Merger Player Extended buckets balances 
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <returns></returns>
        bool MergePlayerEBBuckets(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string loggedInUser, long mergeDetailID);
        /// <summary>
        /// Merges the play.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergePlay(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID);
        /// <summary>
        /// Merges the achievers.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergeAchievers(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID);
        /// <summary>
        /// Merges the status.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergeStatus(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID);
        /// <summary>
        /// Rebuilds the trips.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <returns></returns>
        bool RebuildTrips(long mergeActionID, long mergeDetailID, long survivorPlayerId, long victimPlayerID, string User);
        /// <summary>
        /// Merges the player hosts.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergePlayerHosts(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID);
        /// <summary>
        /// Gets the player host count.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        int GetPlayerHostCount(long playerId);
       
        /// <summary>
        /// Gets the merge player information.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        long GetMergePlayerInfo(string playerId);
        /// <summary>
        /// Gets the inquiry status.
        /// </summary>
        /// <param name="propertyList">The property list.</param>
        /// <param name="enquirySessionId">The enquiry session identifier.</param>
        /// <param name="action">The action.</param>
        /// <returns></returns>
        DataSet GetInquiryStatus(string propertyList, long enquirySessionId, string action);
        /// <summary>
        /// Gets the player details to merge.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        DataSet GetPlayerDetailsToMerge(long playerId);
        /// <summary>
        /// Checks the merge status.
        /// </summary>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <returns></returns>
        long CheckMergeStatus(long victimId, long SurvivorId);
        /// <summary>
        /// Gets the property to merge.
        /// </summary>
        /// <param name="l_VictimId">The l victim identifier.</param>
        /// <param name="l_SurvivorId">The l survivor identifier.</param>
        /// <returns></returns>
        DataSet GetPropertyToMerge(long l_VictimId, long l_SurvivorId);
        /// <summary>
        /// Inserts the merge session values.
        /// </summary>
        /// <param name="mergeStatus">The merge status.</param>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="survivorId">The survivor identifier.</param>
        /// <param name="strUserId">The string user identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="createdDateTimeOffset">The created date time offset.</param>
        /// <param name="massMergeID">The mass merge identifier.</param>
        /// <param name="applicationID">The application identifier.</param>
        /// <returns></returns>
        long InsertMergeSessionValues(string mergeStatus, long victimId, long survivorId, string strUserId, long propertyId, DateTimeOffset createdDateTimeOffset, long massMergeID, long applicationID, long? mergeEnquirySessionID);
        /// <summary>
        /// Merges the outbound.
        /// </summary>
        /// <param name="MergeActionID">The merge action identifier.</param>
        /// <param name="mergeEnquirySessionId">The merge enquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="action">The action.</param>
        /// <param name="propertyId">The property identifier.</param>
        void MergeOutbound(long MergeActionID, long mergeEnquirySessionId, long survivorPlayerId, long victimPlayerId, char action, long propertyId);
        /// <summary>
        /// Updates the merge enquiry session status.
        /// </summary>
        void UpdateMergeEnquirySessionStatus();
        /// <summary>
        /// Inserts the merge inquiry action.
        /// </summary>
        /// <param name="mergeEnquirySessionId">The merge enquiry session identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="action">The action.</param>
        /// <param name="status">The status.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="victimStatus">The victim status.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="survivorStatus">The survivor status.</param>
        void InsertMergeInquiryAction(long mergeEnquirySessionId, long propertyId, char action, char status, long victimPlayerId, char victimStatus, long survivorPlayerId, char survivorStatus);
        /// <summary>
        /// Gets the universal property identifier.
        /// </summary>
        /// <returns></returns>
        long GetUniversalPropertyId();
 
        /// <summary>
        /// Authorizes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="groupList">The group list.</param>
        /// <param name="permissions">The permissions.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <returns></returns>
        bool AuthorizeUser(string userId, string password, string domain, out string groupList, out List<string> permissions, out long defaultProperty,out bool isRestrictTransaction);

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        DataSet ADGroupUserPropertyAccess(string groupList);

        /// <summary>
        /// Gets the out bound inquiry status.
        /// </summary>
        /// <param name="OutboundTransactionIDs">The outbound transaction i ds.</param>
        /// <returns></returns>
        DataSet GetOutBoundInquiryStatus(string OutboundTransactionIDs);

        /// <summary>
        /// Players the deceased.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        bool PlayerDeceased(long playerID);
        
        /// <summary>
        /// Players the tier expired.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        bool PlayerTierExpired(long playerID);

        /// <summary>
        /// Hosts the validations.
        /// </summary>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <returns></returns>
        bool HostValidations(long survivorPlayerID, long victimPlayerID);

        /// <summary>
        /// Merges the validate.
        /// </summary>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        string MergeValidate(long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string createdBy);

        /// <summary>
        /// Merges the offers.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergeOffers(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId);

        /// <summary>
        /// Inserts the merge failed.
        /// </summary>
        /// <param name="mergeactionID">The mergeaction identifier.</param>
        /// <param name="transactionDateTimeOffset">The transaction date time offset.</param>
        /// <param name="reasonComment">The reason comment.</param>
        /// <param name="OutboundTransactionID">The outbound transaction identifier.</param>
        void InsertMergeFailed(long mergeactionID, DateTimeOffset transactionDateTimeOffset, string reasonComment, long? OutboundTransactionID = null);

        /// <summary>
        /// Gets the promo transaction data table.
        /// </summary>
        /// <param name="promoDetails">The promo details.</param>
        /// <returns></returns>
        DataTable GetPromoTransactionDataTable(List<MergePromoDetail> promoDetails);

        /// <summary>
        /// Freezes the bucket balance.
        /// </summary>
        /// <param name="bucketBalanceID">The bucket balance identifier.</param>
        /// <param name="frozenTime">The frozen time.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="updatedUTCDateTime">The updated UTC date time.</param>
        /// <param name="updatedBy">The updated by.</param>
        void FreezeBucketBalance(long bucketBalanceID, DateTime frozenTime, long propertyID, DateTime updatedUTCDateTime, string updatedBy);

        /// <summary>
        /// Overrides the log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        void OverrideLogLoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress);

        /// <summary>
        /// Merges the history.
        /// </summary>
        /// <returns></returns>
        List<MergeHistory> MergeHistory();

        /// <summary>
        /// Adjusts the bucket balance.
        /// </summary>
        /// <param name="promoDetail">The promo detail.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="mergeActionID">The merge action identifier.</param>
        void AdjustBucketBalance(MergePromoDetail promoDetail, long mergeInquirySessionId, long mergeActionID);

        /// <summary>
        /// Gets the enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns></returns>
        DataSet GetEnrollmentTypeList(bool active, long? PropertyID, long? enrollmentTypeId);

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="flagType">Type of the flag.</param>
        /// <returns></returns>
        DataSet GetPlayerExternalFlags(long playerId, string flagType);

        /// <summary>
        /// Usps the uc pl external flags add.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="externalFlagType">Type of the external flag.</param>
        /// <param name="externalFlag">The external flag.</param>
        /// <param name="externalFlagValue">The external flag value.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        long USP_UC_PL_ExternalFlags_Add(long playerID, long propertyId, string externalFlagType, string externalFlag, string externalFlagValue, string userId, string authorizerID);

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        DataSet GetPropertyByPropID(long lnPropId);

        /// <summary>
        /// Usps the uc pl external flags get.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="destinationPropertyID">The destination property identifier.</param>
        /// <returns></returns>
        List<ExternalPlayerFlag> USP_UC_PL_ExternalFlags_Get(long playerID, long destinationPropertyID);

        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        List<PlayerAddress> GetPlayerAddress(long playerId);

        /// <summary>
        /// Adds the update user login.
        /// </summary>
        /// <param name="domain">The domain.</param>
        /// <param name="userName">Name of the user.</param>
        void AddUpdateUserLogin(string domain, string userName);

        /// <summary>
        /// Loads the domains.
        /// </summary>
        /// <returns></returns>
        List<DomainInfo> LoadDomains();

        /// <summary>
        /// Gets the service configuration values.
        /// </summary>
        /// <param name="serviceName">Name of the service.</param>
        /// <returns></returns>
        ServiceConfig GetServiceConfigValues(string serviceName);

        /// <summary>
        /// Gets all active transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        IDataReader GetAllActiveTransactions(int count, long? propertyID, char? action, long? mergeEnquirySessionID, long? mergeActionID, string status = null);

        /// <summary>
        /// Gets the property list for foreign enrollment.
        /// </summary>
        /// <param name="mergeInquirySessionID">The merge inquiry session identifier.</param>
        /// <returns></returns>
        List<PropertyInfo> GetPropertyListForForeignEnrollment(long mergeInquirySessionID);

        /// <summary>
        /// Inserts the update merge action.
        /// </summary>
        /// <param name="transactionDetail">The transaction detail.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        long InsertUpdateMergeAction(MergeTransactionDetail transactionDetail, long propertyID);

        /// <summary>
        /// Updates the merge action status.
        /// </summary>
        /// <param name="mergeActionId">The merge action identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateMergeActionStatus(long mergeActionId, string status, string reasonComment);
        /// <summary>
        /// Gets the configuration details by configuration code.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <returns></returns>
        string GetConfigDetailsByConfigCode(string configCode);

        /// <summary>
        /// Gets the universal player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        string GetUniversalPlayerID(long PlayerID);

        /// <summary>
        /// Gets all completed foreign enrollment transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        IDataReader GetAllCompletedForeignEnrollmentTransactions(int count);

        /// <summary>
        /// Gets all completed property merge transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        IDataReader GetAllCompletedPropertyMergeTransactions(int count);

        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        string GetPropPlay(long playerId);

        /// <summary>
        /// Gets the player image.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="imageType">Type of the image.</param>
        /// <returns></returns>
        byte[] GetPlayerImage(long playerId, string imageType);

        /// <summary>
        /// Errors the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        void ErrorLog(string logType, string sourceType, string logMessage);

        /// <summary>
        /// Gets the specified string configuration code.
        /// </summary>
        /// <param name="strConfigCode">The string configuration code.</param>
        /// <returns></returns>
        ConfigInfo Get(string strConfigCode);

        /// <summary>
        /// Inserts the update merge detail.
        /// </summary>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="transactionDateTimeOffset">The transaction date time offset.</param>
        /// <param name="referenceEntity">The reference entity.</param>
        /// <param name="mergeStatus">The merge status.</param>
        /// <param name="referenceID">The reference identifier.</param>
        /// <returns></returns>
        long InsertUpdateMergeDetail(long mergeDetailID, long mergeActionID, DateTimeOffset transactionDateTimeOffset, string referenceEntity, string mergeStatus, long? referenceID = null);

        /// <summary>
        /// Gets the merge detail.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <returns></returns>
        List<MergeTransactionDetail> GetMergeDetail(long mergeEnquirySessionID, long? mergeActionID);
       

        /// <summary>
        /// Inserts the merge failed for validation.
        /// </summary>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="survivorId">The survivor identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="reason">The reason.</param>
        /// <param name="massMergeID">The mass merge identifier.</param>
        /// <param name="applicationID">The application identifier.</param>
        void InsertMergeFailedForValidation(long victimId, long survivorId, string userId, long propertyId, string reason, long massMergeID, long applicationID, string mergeAction = "", long? mergeSessionId = null);
        /// <summary>
        /// Gets the permissions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="password">The password.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <returns></returns>
        List<string> GetPermissions(string userId, string domain, string password, bool isRestrictTransaction);

        /// <summary>
        /// Gets the mass merge identifier.
        /// </summary>
        /// <param name="massMergeID">The mass merge identifier.</param>
        /// <returns></returns>
        long GetMassMergeID(int massMergeID);

        /// <summary>
        /// Gets the merge session history.
        /// </summary>
        /// <param name="mergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="createdDateFrom">The created date from.</param>
        /// <param name="createdDateTo">The created date to.</param>
        /// <param name="mergeStatusID">The merge status identifier.</param>
        /// <param name="mergeType">Type of the merge.</param>
        /// <returns></returns>
        List<MergeEnquiryHistory> GetMergeSessionHistory(long? mergeEnquirySessionID, long? victimPlayerID, long? survivorPlayerID, 
            string createdBy, DateTimeOffset? createdDateFrom, DateTimeOffset? createdDateTo, DataTable mergeStatusID, int mergeType,
            out long totalRecordCount, long? top = 50, long? skip = 0);

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <returns></returns>
        List<string> GetUserList();

        /// <summary>
        /// Gets the stop code property list.
        /// </summary>
        /// <param name="mergeEnquirySessionId">The merge enquiry session identifier.</param>
        /// <returns></returns>
        List<long> GetStopCodePropertyList(long mergeEnquirySessionId);

        /// <summary>
        /// Inserts the stop code for property.
        /// </summary>
        /// <param name="detail">The detail.</param>
        /// <param name="statusCode">The status code.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        long InsertStopCodeForProperty(MergeTransactionDetail detail, string statusCode, string createdBy);

        /// <summary>
        /// Gets all completed stop code transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        IDataReader GetAllCompletedStopCodeTransactions(int count);
        /// <summary>
        /// Merges the event block.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergeEventBlock(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId);

        /// <summary>
        /// Merges the transportation management.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        bool MergeTransportationManagement(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId);
        /// <summary>
        /// Converts from nine digit player identifier.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        string ConvertFromNineDigitPlayerID(string universalPlayerId);
        /// <summary>
        /// Uns the merge achievers.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        void UnMergeAchievers(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID);
        /// <summary>
        /// Uns the merge buckets.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        void UnMergeBuckets(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID);
        bool UnMergePlayerEBBuckets(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string loggedInUser, long mergeDetailID);
        /// <summary>
        /// Uns the merge comp points.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        void UnMergeCompPoints(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID);
        /// <summary>
        /// Uns the merge personal information.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        bool UnMergePersonalInfo(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID);
        /// <summary>
        /// Uns the merge promotions.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        void UnMergePromotions(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID);
        /// <summary>
        /// Uns the merge tier points.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        void UnMergeTierPoints(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID);
        /// <summary>
        /// Uns the merge promo.
        /// </summary>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        void UnMergePromo(long universeMergeActionID, long survivorPlayerId, long victimPlayerId, long mergeActionID, long mergeDetailID);
        /// <summary>
        /// Uns the merge rating trips.
        /// </summary>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        void UnMergeRatingTrips(long universeMergeActionID, long survivorPlayerId, long victimPlayerId, long mergeActionID, long mergeDetailID, long propertyID, long transactionID);
        /// <summary>
        /// Gets all active properties.
        /// </summary>
        /// <returns></returns>
        DataSet GetAllActiveProperties();
        /// <summary>
        /// Gets all completed property un merge transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        IDataReader GetAllCompletedPropertyUnMergeTransactions(int count);
        /// <summary>
        /// Gets the victim identifier from survivor identifier.
        /// </summary>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <returns></returns>
        string GetVictimIDFromSurvivorID(long survivorPlayerID);

        /// <summary>
        /// Uns the merge validate.
        /// </summary>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <returns></returns>
        string UnMergeValidate(long survivorPlayerID);

        /// <summary>
        /// Validates the default property.
        /// </summary>
        /// <param name="userGroupDefaultProperty">The user group default property.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <returns></returns>
        long ValidateDefaultProperty(long userGroupDefaultProperty, out bool isRestrictTransaction);

        void SaveBalanceLogAfterMerge(long mergeEnquirySessionID);

        PlayerValid GetValidPlayer(long playerId);
        UC_X_Config LoadConfigurationByName(string configurationName);
        List<UC_X_ConfigDetail> LoadConfigurationDetailsByConfigurationName(string configurationName);
        void MergeErrorFlag_Mrg(long playerId, bool isSuccess, string user);
    }
}
