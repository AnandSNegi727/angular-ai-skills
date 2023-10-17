using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Transactions;
using Ati.Buckets.Models.BO.Transactions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Authentication.Factory;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.DAL;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Flag;
using ATI.Loyalty.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using ATI.Loyalty.Utility;
using Microsoft.Practices.EnterpriseLibrary.Data;
using static ATI.Loyalty.UniMergeService.Shared.Enums.Enums;

namespace OasisLoyalty.UniMergeService.DAL
{
    /// <summary>
    /// UniMerge Service DAL
    /// </summary>
    /// <seealso cref="OasisLoyalty.UniMergeService.Shared.Interfaces.IUniMergeServiceDAL" />
    public class UniMergeServiceDAL : IUniMergeServiceDAL
    {
        #region PrivateConstants       
        private const string LOYALTY_DB = "LoyaltyDB";
        private const string PROPERTYID_PARAM = "@PropertyID";
        private const string USERID = "@userId";
        private const string OVERRIDELOG_LOGINRESULT = "AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult";
        private const string APPLICATIONNAME_PARAM = "@applicationName";
        private const string ISLOGOFF_PARAM = "@IsLogoff";
        private const string RESULT_PARAM = "@result";
        private const string IPADDRESS_PARAM = "@ipAddress";
        private const string OVERRIDELOG_INSERT_PROC = "dbo.USP_UC_L_OverrideLog_LoginResult";
        private const string MERGE_ENQUIRY_SESSION_ID = "@MergeEnquirySessionID";
        private const string SURVIVOR_PLAYER_ID = "@SurvivorPlayerID";
        private const string VICTIM_PLAYER_ID = "@VictimPlayerID";
        private const string PROPERTY_ID = "@PropertyID";
        private const string TRANSACTION_ID = "@TransactionID";
        private const string LEDGER_ID = "LedgerID";
        private const string BUCKET_OWNER_PLAYER_ID = "BucketOwnerPlayerID";
        private const string BUCKET_ID = "BucketID";
        private const string AMOUNT = "Amount";
        private const string PROP_GROUP_ID = "PropertyGroupID";
        private const string OLD_SAURON = "OldSauron";
        private const string NEW_SAURON = "NewSauron";
        private const string SALT = "Salt";
        private const string BUCKET_BALANCE_ID = "@BucketBalanceID";
        private const string UPDATED_UTC_DATE_TIME = "@UpdatedUTCDateTime";
        private const string UPDATED_BY = "@UpdatedBy";
        private const string FROZEN = "@Frozen";
        private const string PARAM_TRANSACTION_TYPE = "@TransactionType";
        private const string TRANSACTION_UTC_DATE_TIME = "@TransactionUTCDateTime";
        private const string PARAM_GAMING_DATE = "@GamingDate";
        private const string TRANS_EMPLOYEE = "@TransEmployee";
        private const string TRANSACTION_PLAYER_ID = "@TransactionPlayerID";
        private const string PARAM_BUCKET_OWNER_PLAYER_ID = "@BucketOwnerPlayerID";
        private const string PARAM_TRANSACTION_PROPERTY_ID = "@TransactionPropertyID";
        private const string TRANSACTIONS_TVP = "@Transactions";
        private const string PARAM_APPLICATION_ID = "@ApplicationID";
        private const int WITHDRAW_TRANSACTION_TYPE = 5;
        private const int TIER_BONUS_ADJUSTMENT_TRANSACTION_TYPE = 18;
        private const int TIER_BONUS_VOID_TRANSACTION_TYPE = 19;
        private const string UNI_MERGE = "UniMerge";
        private const string TXT_VICTIM_PLAYER_ID = "VictimPlayerID";
        private const string TXT_BALANCE = "Balance";
        private const string TXT_VICTIM_BUCKET_BALANCE = "VictimBucketBalance";
        private const string TXT_BUCKET_BALANCE_ID = "BucketBalanceID";
        private const string TXT_VICTIM_SAURON = "VictimSauron";
        private const string TXT_VICTIM_SALT = "VictimSalt";
        private const string TXT_LAST_TRANS_DATE_TIME = "LastTransDatetime";
        private const string TXT_TRANSACTION_TYPE = "TransactionType";
        private const string TXT_GAMING_DATE = "GamingDate";
        private const string TXT_PROPERTY_ID = "PropertyID";
        private const string TXT_TRANS_EMPLOYEE = "TransEmployee";
        private const string TXT_MACHINE_ID = "MachineID";
        private const string TXT_MACHINE_NUMBER = "MachineNumber";
        private const string TXT_LOCATION = "Location";
        private const string TXT_EXPIRATION_DATE_TIME = "ExpirationUTCDatetime";
        private const string TXT_OFFER_ID = "OfferID";
        private const string TXT_AWARD_ID = "AwardID";
        private const string TXT_TOUR_ID = "TourID";
        private const string TXT_SET_EXPIRATION_DATE = "SetExpirationDate";
        private const string TXT_HOURS_TO_EXPIRE = "NoOfHoursToExpire";
        private const string TXT_SURVIVOR_PLAYER_ID = "SurvivorPlayerID";
        private const string TXT_SURVIVOR_SAURON = "SurvivorSauron";
        private const string TXT_SURVIVOR_SALT = "SurvivorSalt";
        private const string TXT_SURVIVOR_BUCKET_BALANCE = "SurvivorBucketBalance";
        private const string TXT_SURVIVOR_RUNNING_BALANCE = "SurvivorRunningBalance";
        private const string TRANS_STATION = "@TransStation";
        private const string SOURCE_TRANSACTION_ID = "SourceTransactionID";
        private const string BUCKETTYPENAME = "BucketTypeName";
        private const string NAME = "Name";
        private const string SHOWBUCKET = "showbucket";
        private const string TIER_POINTS = "Tier Points";
        private const string COMPS = "Comps";
        private const string CASHBACK_POINTS = "Cashback Points";
        private const string CHOICE_CREDITS = "Choice Credits";
        private const string DEFERRED_CASHBACK = "Deferred Cashback";
        private const string Loyalty_GIFT_POINTS = "Loyalty Gift Points";
        private const string PROMO = "Promo";
        private const string TRANS_ID = "@TransID";
        private const string SURVIVOR = "@Survivor";
        private const string VICTIM = "@Victim";
        private const string PROPERTY_ID_IN = "@PropertyIDin";
        private const string PLAYERID = "@playerID";
        private const string PLAYER_EXISTANCE = "@PlayerExistance";
        private const string PROPERTY_LIST = "@PropertyList";
        private const string ACTION = "@Action";
        private const string PLAYER_SURVIVOR_ID = "@PlayerSurvivorID";
        private const string VICTIM_STATUS = "@VictimStatus";
        private const string SURVIVOR_STATUS = "@SurvivorStatus";
        private const string STATUS = "@Status";
        private const string IS_UNIVERSE = "@IsUniverse";
        private const string OUTBOUND_TRANSACTION_ID = "@OutboundTransactionID";
        private const string CREATED_BY = "@CreatedBy";
        private const string PLAYER_ID = "@PlayerID";
        private const string PARAM_OLD_SAURON = "@OldSauron";
        private const string PARAM_SALT = "@Salt";
        private const string PARAM_BUCKET_ID = "@BucketId";
        private const string PARAM_AMOUNT = "@Amount";
        private const string PARAM_EXPIRATION_DATE_TIME = "@ExpirationUTCDatetime";
        private const string PARAM_NEW_SAURON = "@NewSauron";
        private const string PARAM_PROPERTY_GROUP_ID = "@PropertyGroupID";
        private const string PARAM_OFFER_ID = "@OfferID";
        private const string PARAM_AWARD_ID = "@AwardID";
        private const string PARAM_TOUR_ID = "@TourID";
        private const string PARAM_SET_EXPIRATION_DATE = "@SetExpirationDate";
        private const string PARAM_HOURS_TO_EXPIRE = "@NoOfHoursToExpire";
        private const string Reason_Comment = "@ReasonComment";
        private const string Active = "@Active";
        private const string Enrollment_Type_ID = "@EnrollmentTypeID";
        private const string EXTERNAL_FLAG_TYPE = "@ExternalFlagType";
        private const string EXTERNAL_FLAG = "@ExternalFlag";
        private const string EXTERNAL_FLAG_VALUE = "@ExternalFlagValue";
        private const string AUTHORIZER_ID = "authorizerID";
        private const string USER_ID = "userId";
        private const string UNIMERGE_MERGE_DAL = "Unimerge.DAL";
        private const string UNIMERGE_SERVICE = "Unimerge Service";
        private const string UserGroupList = "@UserGroupList";
        private const string GET_BUCKET_DISPLAY_NAME = "GetBucketDisplayName";
        private const string MERGE_STOP_CODE = "MergeStopCode";
        private const string MERGE_TIER_POINTS = "MergeTierPoints";
        private const string MERGE_PLAYER_INFO = "MergePlayerInfo";
        private const string MERGE_PLAYER_BUCKETS = "MergePlayerBuckets";
        private const string MERGE_COMP_POINTS = "MergeCompPoints";
        private const string MERGE_PLAY = "MergePlay";
        private const string MERGE_PROMOTIONS = "MergePromotions";
        private const string MERGE_ACHIEVERS = "MergeAchievers";
        private const string MERGE_STATUS = "MergeStatus";
        private const string REBUILD_TRIPS = "RebuildTrips";
        private const string MERGE_PLAYER_HOSTS = "MergePlayerHosts";
        private const string REPROCESSPLAYERRUNNINGBALANCES = "ReprocessPlayerRunningBalances";
        private const string REPROCESSPLAYERRUNNINGBALANCESAWARDOFFERS = "ReprocessPlayerRunningBalancesAwardOffers";
        private const string GET_PLAYER_HOST_COUNT = "GetplayerHostCount";
        private const string MERGE_PLAYER_PROMO_BALANCES = "MergePlayerPromoBalances";
        private const string GET_PLAYER_MERGE_INFO = "GetMergePlayerInfo";
        private const string GET_INQUIRY_STATUS = "GetInquiryStatus";
        private const string GET_PLAYER_DETAILS_TO_MERGE = "GetPlayerDetailsToMerge";
        private const string CHECK_MERGE_STATUS = "CheckMergeStatus";
        private const string GET_PROPERTY_TO_MERGE = "GetPropertyToMerge";
        private const string INSERT_MERGE_SESSION_VALUES = "InsertMergeSessionValues";
        private const string MERGE_OUTBOUND = "MergeOutbound";
        private const string INSERT_MERGE_INQUIRY_ACTION = "InsertMergeInquiryAction";
        private const string GET_UNIVERSAL_PROPERTY_ID = "GetUniversalPropertyID";
        private const string USER_DEFAULT_PROPERTY_ID = "@userDefaultPropertyID";
        private const string PROP_ID = "PropertyId";
        private const string AUTHORISE_USER = "Authorise user";
        private const string AD_GROUP_USER_PROPERTY_ACCESS = "ADGroupUserPropertyAccess";
        private const string OVERRIDE_LOGIN_RESULT = "OverrideLogLoginResult";
        private const string GET_OUTBOUND_INQUIRY_STATUS = "GetOutboundInquiryStatus";
        private const string PLAYER_DECEASED = "PlayerDeceased";
        private const string PLAYER_TIER_EXPIRED = "PlayerTierExpired";
        private const string HOST_VALIDATIONS = "HostValidations";
        private const string MERGE_VALIDATE = "MergeValidate";
        private const string MERGE_OFFERS = "MergeOffers";
        private const string INSERT_MERGE_FAILED = "InsertMergeFailed";
        private const string FREEZE_BUCKET_BALANCE = "FreezeBucketBalance";
        private const string MERGE_HISTORY = "MergeHistory";
        private const string WITHDRAW_BUCKET_BALANCE = "WithdrawBucketBalance";
        private const string ADJUST_BUCKET_BALANCE = "AdjustBucketBalance";
        private const string GET_ENROLLMENT_TYPE_LIST = "GetEnrollmentTypeList";
        private const string GET_PLAYER_EXTERNAL_FLAGS = "GetPlayerExternalFlags";
        private const string USP_UC_PL_EXTERNAL_FLAGS_ADD = "USP_UC_PL_ExternalFlags_Add";
        private const string GET_PROPERTY_BY_PROP_ID = "GetPropertyByPropID";
        private const string USP_UC_PL_EXTERNAL_FLAGS_GET = "USP_UC_PL_ExternalFlags_Get";
        private const string GET_PLAYER_ADDRESS = "GetPlayerAddress";
        private const string READ_PLAYER_ADDRESS = "ReadPlayerAddress";
        private const string PLAYER_ADDRESS_ID = "PlayerAddrID";
        private const string ADDRESS1 = "Address1";
        private const string ADDRESS2 = "Address2";
        private const string ADDRESS3 = "Address3";
        private const string CITY = "City";
        private const string ZIP_CODE = "ZipCode";
        private const string ZIP_PLUS_FOUR = "ZipPlusFour";
        private const string COUNTRY_CODE_ID = "CountryCodeID";
        private const string COUNTRY_CODE_ID1 = "CountryCodeID1";
        private const string STATE_CODE = "StateCode";
        private const string ADDRESS_TYPE = "AddressType";
        private const string ADDRESS_TYPE_ID = "AddressTypeID";
        private const string PREFFERED = "Preferred";
        private const string ACTIVE = "Active";
        private const string GLOBAL_PREFERENCE = "GlobalPrefrence";
        private const string OPT_IN = "OptIn";
        private const string BAD_ADDRESS = "BadAddress";
        private const string STATE_CODE_ID = "stateCodeID";
        private const string VALID_FROM = "ValidFrom";
        private const string VALID_TO = "ValidTo";
        private const string LOG_TYPE = "@LogType";
        private const string SOURCE_TYPE = "@SourceType";
        private const string LOG_MESSAGE = "@LogMessage";
        private const string LOG_DATE_TIME = "@LogDateTime";
        private const string ADD_UPDATE_USER_LOGIN = "AddUpdateUserLogin";
        private const string LOAD_DOMAINS = "LoadDomains";
        private const string TXT_ONE = "1";
        private const string SERVICE_NAME = "@ServiceName";
        private const string CONFIG_VALUE_1 = "ConfigValue1";
        private const string CONFIG_VALUE_3 = "ConfigValue3";
        private const string CONFIG_VALUE_4 = "ConfigValue4";
        private const string CONFIG_VALUE_5 = "ConfigValue5";
        private const string CONFIG_VALUE_6 = "ConfigValue6";
        private const string GET_SERVICE_CONFIG_VALUES = "GetServiceConfigValues";
        private const string TOP = "@Top";
        private const string PENDING = "Pending";
        private const string TXT_PROPERTY_NAME = "PropertyName";
        private const string GET_PROPERTY_LIST = "GetPropertyListForForeignEnrollment";
        private const string PROPERTY_NAME = "PropertyName";
        private const string LONG_STATUS = "@LongStatus";
        private const string TRANSACTION_DATE_OFFSET = "@TransactionDateTimeOffset";
        private const string AT_MERGE_STATUS = "@MergeStatus";
        private const string TXT_A = "A";
        private const string MERGE_ACTION_ID = "@MergeActionID";
        private const string INSERT_UPDATE_MERGE_ACTION = "InsertUpdateMergeAction";
        private const string UNIVERSALPLAYERID = "UniversalPlayerID";
        private const string GET_UNIVERSAL_PLAYER_ID = "GetUniversalPlayerID";
        private const string CONFIG_CODE = "@ConfigCode";
        private const string GET_CONFIG_DETAILS_BY_CONFIG_CODE = "GetConfigDetailsByConfigCode";
        private const string MERGE_INQUIRY_SESSION_ID = "@MergeInquirySessionID";
        private const string Mass_Merge_ID = "@MassMergeID";
        private const string Created_DateTime_Offset = "@CreatedDateTimeOffset";
        private const string MANUAL_RETRY_COUNT = "@ManualRetryCount";
        private const string PROPERTY_IMAGE = "PropertyImage";
        private const string LAST_PLAYED_DATE = "LastPlayedDate";
        private const string MASS_MERGE_ID = "@MassMergeID";
        private const string REASON_COMMENT = "@ReasonComment";
        private const string GET_MERGE_SESSION_HISTORY = "GetMergeSessionHistory";
        private const string MASS_MERGE_TYPE = "@MassMergeType";
        private const string MERGE_STATUS_ID = "@MergeStatusID";
        private const string CREATED_DATE_TO = "@CreatedDateTo";
        private const string CREATED_DATE_FROM = "@CreatedDateFrom";
        private const string MERGE_EVENT_BLOCK = "MergeEventBlock";
        private const string MERGE_TRANSPORTATION_MANAGEMENT = "MergeTransportationManagement";
        private const string FILTER = "DefaultFlag = 1";
        private const string PARAM_REPROCESSFORUNIVERSALPLAYERID = "@ReprocessForUniversalPlayerID";
        private const string GroupMasterID = "GroupMasterID";

        #endregion

        #region SP constants names
        private const string USP_UC_L_ERRORLOG_INSERT = "dbo.usp_UC_L_ErrorLog_Insert";
        private const string USP_UC_X_BUCKETDISPLAYNAME_GET = "usp_UC_X_BucketDisplayName_Get";
        private const string USP_UC_PL_PLAYERMERGE_STOPCODE = "usp_UC_PL_PlayerMerge_StopCode";
        private const string USP_UC_PL_PLAYERMERGE_PERSONALINFO = "usp_UC_PL_PlayerMerge_PersonalInfo";
        private const string MRG_USP_UC_PL_PLAYERMERGE_BUCKETS = "dbo.usp_UC_PL_PlayerMerge_Buckets";
        private const string USP_UC_PL_PLAYERMERGE_COMPPOINTS = "usp_UC_PL_PlayerMerge_CompPoints";
        private const string USP_UC_PL_PLAYERMERGE_PLAY = "usp_UC_PL_playerMerge_Play";
        private const string USP_UC_PL_PLAYERMERGE_PROMOTIONS = "usp_UC_PL_PlayerMerge_Promotions";
        private const string USP_UC_PL_PLAYERMERGE_ACHIEVERS = "dbo.usp_UC_PL_PlayerMerge_Achievers";
        private const string USP_UC_PL_PLAYERMERGE_STATUS = "usp_UC_PL_playerMerge_Status";
        private const string USP_UTIL_TRIPHISTORY_RECALC = "dbo.usp_UTIL_TripHistory_Recalc2";
        private const string MRG_USP_UC_PL_PLAYERMERGE_HOST = "dbo.usp_UC_PL_PlayerMerge_Host";
        private const string USP_UC_PL_PLAYERHOSTS_COUNT_GET = "usp_UC_PL_PlayerHosts_Count_Get";
        private const string USP_UC_PL_PROMOMERGEPLAYERAMOUNTTOUSE_GET = "dbo.usp_UC_PL_PromoMergePlayerAmountToUse_Get";
        private const string USP_UC_PL_PLAYER_EXISTS = "dbo.USP_UC_PL_Player_Exists";
        private const string UC_PL_MERGEACTION_CHECKSTATUSINQUIRYMERGERECORDS = "UC_PL_MergeAction_CheckStatusInquiryMergeRecords";
        private const string USP_UC_X_MERGEDETAILS_GET = "USP_UC_X_MergeDetails_Get";
        private const string USP_UC_PL_CHECKMERGESTATUS = "USP_UC_PL_CheckMergeStatus";
        private const string USP_UC_PL_PROPERTYMERGEQUICK_GET = "USP_UC_PL_PropertyMergeQuick_Get";
        private const string USP_UC_PL_MERGEENQUIRY_INSERT = "usp_UC_PL_MergeEnquirySession_mrg";
        private const string UC_PL_MERGE_OUTBOUND = "dbo.UC_PL_Merge_Outbound";
        private const string UC_PL_MERGEACTION_INSERTINQUIRYMERGERECORDS = "dbo.UC_PL_MergeAction_InsertInquiryMergeRecords";
        private const string USP_UC_X_HOST_GETFIRST = "usp_UC_X_Host_GetFirst";
        private const string USP_UC_ST_OutboundTransactionControl_Get = "USP_UC_ST_OutboundTransactionControl_Get";
        private const string USP_UC_PL_Player_CheckDeceasedFlag = "USP_UC_PL_Player_CheckDeceasedFlag";
        private const string USP_UC_PL_PropertyDap_Get = "USP_UC_PL_PropertyDap_Get";
        private const string USP_UC_PL_Tier_GetFirst = "usp_UC_PL_Tier_GetFirst";
        private const string USP_UC_PL_PlayerHost_MergeConflict = "USP_UC_PL_PlayerHost_MergeConflict";
        private const string USP_UC_PL_PlayerMerge_MergeFailed = "usp_UC_PL_PlayerMerge_MergeFailed";
        private const string USP_UC_PL_PlayerMerge_Offers = "usp_UC_PL_PlayerMerge_Offers";
        private const string USP_UC_PL_MergeAction_Get = "usp_UC_PL_MergeAction_Get";
        private const string USP_UC_PL_BucketBalances_Update = "usp_UC_PL_BucketBalances_Update";
        private const string USP_UC_PL_BucketTransactionUsage_Insert = "dbo.usp_UC_PL_BucketTransactionUsage_Insert";
        private const string USP_UC_PL_BucketTransactionSource_Insert = "dbo.usp_UC_PL_BucketTransactionSource_Insert";
        private const string USP_UC_X_EnrollmentType_Get = "USP_UC_X_EnrollmentType_Get";
        private const string USP_UC_PL_ExternalFlags_GetByType = "USP_UC_PL_ExternalFlags_GetByType";
        private const string UC_PL_ExternalFlags_Add = "dbo.USP_UC_PL_ExternalFlags_Add";
        private const string USP_UC_X_Property_GetByKey = "dbo.usp_UC_X_Property_GetByKey";
        private const string UC_PL_ExternalFlags_Get = "dbo.USP_UC_PL_ExternalFlags_Get";
        private const string USP_UC_PL_Address_Get = "dbo.USP_UC_PL_Address_Get";
        private const string USP_UC_PL_MergeFailed_Insert = "dbo.usp_UC_PL_MergeFailed_Insert";
        private const string USP_UC_X_ADGROUP_USERPROPACCESS = "USP_UC_X_ADGROUP_USERPROPACCESS";
        private const string USP_UC_X_GETCONFIGBYSERVICENAME = "USP_UC_X_GetConfigByServiceName";
        private const string USP_UC_PL_MERGEACTION_GET = "usp_UC_PL_MergeAction_Get";
        private const string USP_UC_PL_MERGEACTIONSFORSESSION_SEL = "USP_UC_PL_MergeActionsForSession_sel";
        private const string USP_UC_PL_MERGEACTION_MRG = "usp_UC_PL_MergeAction_mrg";
        private const string USP_UC_PL_PLAYER_GETBYKEY = "usp_UC_PL_Player_GetByKey";
        private const string USP_UC_X_CONFIG_GET = "dbo.USP_UC_X_Config_Get";
        private const string USP_UC_PL_MERGEACTIONFOREIGNPROCESSED_GET = "dbo.usp_UC_PL_MergeActionForeignProcessed_Get";
        private const string USP_UC_PL_MERGEENQUIRYSESSIONLOCALPROCESSED_GET = "dbo.usp_UC_PL_MergeEnquirySessionLocalProcessed_Get";
        private const string USP_UC_PL_MERGEENQUIRYSESSION_NEXTMASSMERGEID_GET = "usp_UC_PL_MergeEnquirySessionNextMassMergeID_Get";
        private const string USP_UC_PL_MERGEENQUIRYSESSION_GET = "usp_UC_PL_MergeEnquirySession_Get";
        private const string USP_UC_PL_MERGEENQUIRYSESSIONUSERS_GET = "usp_UC_PL_MergeEnquirySessionUsers_Get";
        private const string USP_UC_PL_PROPERTIESTOSENDSTOPCODE_GET = "dbo.usp_UC_PL_PropertiesToSendStopCode_Get";
        private const string USP_UC_PL_STOP_MODIFY_ATI_OUTBOUND = "dbo.usp_UC_PL_Stop_Modify_ATI_OutBound";
        private const string STATUS_CODE = "@StatusCode";
        private const string STOP_EFFECTIVE = "@stopEffective";
        private const string STOP_ACTIVE = "@stopActive";
        private const string CREATED_DATE = "@CreatedDate";
        private const string USP_UC_PL_MERGEENQUIRYSESSIONSTOPCODE_GET = "dbo.usp_UC_PL_MergeEnquirySessionStopCode_Get";
        private const string USP_UC_PL_PLAYERMERGE_EVENTBLOCK = "dbo.usp_UC_PL_PlayerMerge_EventBlock";
        private const string USP_UC_PL_PLAYERMERGE_TRANSPORTATIONMANAGEMENT = "dbo.usp_UC_PL_PlayerMerge_TransportationManagement";
        private const string USP_UCPLPlayerMerge_Transactions = "dbo.usp_PlayerMergeTransactions_mrg";
        private const string EB_USP_PlayerBuckets_INS = "[EB].[usp_PlayersBuckets_mrg]";
        private const string USP_TIERPROMOTEDEMOTE_MRG = "dbo.usp_TierPromoteDemote_mrg";
        private const string VictimPlayerID = "@VictimPlayerID";
        private const string SurvivorPlayerID = "@SurvivorPlayerID";
        private const string PARAM_PLAYERBCUKETSAURONS = "@PlayersBucketSaurons";
        private const string PARM_USER_ID = "@UserID";
        private const string SOURCE = "@Source";
        private const string EXPIRED_BALANCE = "@ExpiredBalance";
        private const string DEMOTE_ON_RECAL_FLAG = "@DemoteOnRecalFlag";
        private const string EXPIRATION_DATE_TIME = "@ExpirationDateTime";
        private const string USP_PLAYERVALID_SEL = "dbo.usp_PlayerValid_sel";
        private const string UNMERGEPLAYEREBBUCKETS = "UnMergePlayerEBBuckets";
        private string USP_UCPLUNPlayerMerge_Transactions = "usp_PlayerUnmergeTransactionsRatings_mrg";
        private const string USP_MERGEERRORFLAG_MRG = "dbo.usp_UC_PL_MergeErrorFlag_mrg";
        private const string UNHANDLEDEXCEPTION_ERRORMESSAGE = "System Error encountered. Kindly refer logs for details.";
        private const string ISSUCCESS = "@IsSuccess";
        private const string USER = "@User";
        private const string USP_PLAYERWALLETFLAGVALIDATE_SEL = "dbo.usp_PlayerWalletFlagValidate_sel";
        private const string USP_UC_PLAYERLINK_GET = "dbo.usp_uc_Playerlink_get";
        private const string WALLETFLAGVALUE = "@WalletFlagValue";
        private const string PLAYERWALLETACCOUNTEXISTS = "PlayerWalletAccountExists";
        private const string GETLINKEDPLAYERACCOUNTS = "GetLinkedPlayerAccounts";
        private const string USP_RUNNINGBALANCESPLAYERPROPERTYREPROCESS_INS = "EB.usp_RunningBalancesPlayerPropertyReprocess_ins";
        private const string USP_RUNNINGBALANCESAWARDOFFERREPROCESS_INS = "EB.usp_RunningBalancesAwardOfferReprocess_ins";
        private const string USP_GROUPSWHEREPLAYERISREDEEMER_SEL = "Player.usp_GroupsWherePlayerIsRedeemer_sel";
        private const string USP_GROUPFROZENBUCKETS_SEL = "Groups.usp_GroupFrozenBuckets_sel";
        #endregion
        public int CommandTimeout { get { return Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY; } }
        #region IUniMergeServiceDAL Methods     
        /// <summary>
        /// Logs to database.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        public void LogToDatabase(string message, MessageType messageType, long? transactionId = default(long?))
        {
            string formatedMessage = $"Transaction Id : {transactionId}, Message : {message}";
            switch (messageType)
            {
                case MessageType.Error:
                    ErrorLog(UNIMERGE_MERGE_DAL, formatedMessage);
                    break;
                case MessageType.Info:
                    InfoLog(UNIMERGE_MERGE_DAL, formatedMessage);
                    break;
                case MessageType.Log:
                    DebugLog(UNIMERGE_MERGE_DAL, formatedMessage);
                    break;
                default:
                    DebugLog(UNIMERGE_MERGE_DAL, formatedMessage);
                    break;

            }
        }

        /// <summary>
        /// Gets the display name of the bucket.
        /// </summary>
        /// <returns></returns>
        public DisplayNames GetBucketDisplayName()
        {
            DisplayNames bucketNames = new DisplayNames();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_BUCKETDISPLAYNAME_GET);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        string strBucketTypeName = DataParser.GetSafeString(dataReader, BUCKETTYPENAME, string.Empty);
                        string strDisplayName = DataParser.GetSafeString(dataReader, NAME, strBucketTypeName);
                        bool showBucket = DataParser.GetSafeBool(dataReader, SHOWBUCKET, false);
                        switch (strBucketTypeName)
                        {
                            case TIER_POINTS:
                                bucketNames.TierPoints = strDisplayName;
                                bucketNames.ShowTierPoints = showBucket;
                                break;
                            case COMPS:
                                bucketNames.Comps = strDisplayName;
                                bucketNames.ShowComps = showBucket;
                                break;
                            case CASHBACK_POINTS:
                                bucketNames.CashbackPoints = strDisplayName;
                                bucketNames.ShowCashbackPoints = showBucket;
                                break;
                            case CHOICE_CREDITS:
                                bucketNames.ChoiceCredits = strDisplayName;
                                bucketNames.ShowChoiceCredits = showBucket;
                                break;
                            case DEFERRED_CASHBACK:
                                bucketNames.DeferredCashback = strDisplayName;
                                bucketNames.ShowDeferredCashback = showBucket;
                                break;
                            case Loyalty_GIFT_POINTS:
                                bucketNames.InventoryCash = strDisplayName;
                                bucketNames.ShowInventoryCash = showBucket;
                                break;
                            case PROMO:
                                bucketNames.Promo = strDisplayName;
                                bucketNames.ShowPromo = showBucket;
                                break;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                ErrorLog(GET_BUCKET_DISPLAY_NAME, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            ConfigInfo Config = Get("TierDisplayName");
            bucketNames.Tier = Config.TierDisplayName;

            return bucketNames;
        }

        /// <summary>
        /// Merges the stop code.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeStopCode(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_STOPCODE))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANSACTION_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;

                        InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergeStopCode", "Success");
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergeStopCode", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_STOP_CODE, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }

            return result;
        }

        /// <summary>
        /// Merges the tier points.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeTierPoints(long mergeActionID, long playerId, long universalPropertyId, long mergeDetailID, bool demoteFlag = false)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_TIERPROMOTEDEMOTE_MRG))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
                        db.AddInParameter(dbCommand, BUCKET_ID, DbType.Int64, null); // Handled in DB
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, (ApplicationVariables.UserDefaultProperty > 0) ? ApplicationVariables.UserDefaultProperty : universalPropertyId);
                        db.AddInParameter(dbCommand, SOURCE, DbType.String, UNI_MERGE);
                        db.AddInParameter(dbCommand, DEMOTE_ON_RECAL_FLAG, DbType.Boolean, demoteFlag);
                        db.AddInParameter(dbCommand, EXPIRATION_DATE_TIME, DbType.DateTime, null);
                        db.AddInParameter(dbCommand, EXPIRED_BALANCE, DbType.Decimal, null);
                        db.ExecuteScalar(dbCommand);
                        result = true;
                        InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergeTierPoints", "Success");
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergeTierPoints", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_TIER_POINTS, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }
            return result;
        }

        /// <summary>
        /// Merges the player information.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergePlayerInfo(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_PERSONALINFO))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, "@MergeActionID", DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANS_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                        InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlayerInfo", "Success");
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlayerInfo", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_PLAYER_INFO, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }

            return result;
        }



        /// <summary>
        /// Merge Player Extended Bucket Balances
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId"></param>
        /// <param name="survivorPlayerId"></param>
        /// <param name="victimPlayerId"></param>
        /// <param name="universalPropertyId"></param>
        /// <param name="transactionId"></param>
        /// <param name="loggedInUser"></param>
        /// <param name="mergeDetailID"></param>
        /// <returns></returns>
        public bool MergePlayerEBBuckets(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string loggedInUser, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            DataSet dsTransactions = new DataSet();
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UCPLPlayerMerge_Transactions))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;
                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        dsTransactions = db.ExecuteDataSet(dbCommand);
                    }

                    using (DbCommand dbCommand = db.GetStoredProcCommand(EB_USP_PlayerBuckets_INS))
                    {
                        DataTable dtSaltSauron = TVPPlayerBucketSauron(dsTransactions.Tables[0]);
                        database.AddInParameter(dbCommand, PARM_USER_ID, SqlDbType.Int, ApplicationVariables.UserId);
                        database.AddInParameter(dbCommand, PARAM_PLAYERBCUKETSAURONS, SqlDbType.Structured, dtSaltSauron);
                        db.ExecuteNonQuery(dbCommand);
                    }
                    scope.Complete();
                    result = true;
                }
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlayerBuckets", "Success");
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlayerBuckets", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_PLAYER_BUCKETS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return result;
        }

        private DataTable TVPPlayerBucketSauron(DataTable dtTransactions)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PlayerID", typeof(long));
            dt.Columns.Add("BucketID", typeof(long));
            dt.Columns.Add("Salt", typeof(long));
            dt.Columns.Add("Sauron", typeof(byte[]));
            dt.Columns.Add("UserID", typeof(int));
            dt.Columns.Add("OldSalt", typeof(long));
            dt.Columns.Add("OldSauron", typeof(byte[]));

            for (int i = 0; i < dtTransactions.Rows.Count; i++)
            {
                DataRow dr = dt.NewRow();
                long salt;
                byte[] sauron;
                byte[] oldSauron = null;
                long playerId = Convert.ToInt64(dtTransactions.Rows[i]["PlayerID"]);
                decimal balance = Convert.ToDecimal(dtTransactions.Rows[i]["TotalBucketBalance"]);
                long bucketId = Convert.ToInt32(dtTransactions.Rows[i]["BucketID"]);
                long oldSalt = string.IsNullOrEmpty(dtTransactions.Rows[i]["OldSalt"].ToString()) ? 0 : Convert.ToInt64(dtTransactions.Rows[i]["OldSalt"]);
                if (!string.IsNullOrEmpty(dtTransactions.Rows[i]["OldSauron"].ToString()))
                {
                    oldSauron = (byte[])dtTransactions.Rows[i]["OldSauron"];
                }
                CreateNewCheckSUM(bucketId, playerId, balance, out salt, out sauron);
                dr["PlayerID"] = playerId;
                dr["BucketID"] = bucketId;
                dr["Salt"] = salt;
                dr["Sauron"] = sauron;
                dr["UserID"] = DBNull.Value;
                dr["OldSalt"] = oldSalt;
                dr["OldSauron"] = oldSauron;
                dt.Rows.Add(dr);
            }
            return dt;

        }
        private void CreateNewCheckSUM(long bucketId, long playerId, decimal balance, out long salt, out byte[] sauron)
        {
            salt = DateTime.Now.Ticks;
            sauron = ChecksumUtilHelper.CreateCheckSum(bucketId, 0, playerId, 0, salt, balance);
        }


        /// <summary>
        /// Merges the comp points.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeCompPoints(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_COMPPOINTS))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANS_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                        InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergeCompPoints", "Success");
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergeCompPoints", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_COMP_POINTS, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }

            return result;
        }

        /// <summary>
        /// Merges the play.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergePlay(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_PLAY))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, SurvivorPlayerID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VictimPlayerID, DbType.Int64, victimPlayerId);
                        db.ExecuteScalar(dbCommand);
                        result = true;
                        InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlay", "Success");
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlay", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_PLAY, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }


            return result;
        }

        /// <summary>
        /// Merges the promotions.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergePromotions(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_PROMOTIONS))
                    {
                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANS_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_PROMOTIONS, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }
            return result;
        }

        /// <summary>
        /// Merges the achievers.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeAchievers(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_ACHIEVERS))
                    {
                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANSACTION_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_ACHIEVERS, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }
            return result;
        }

        /// <summary>
        /// Merges the status.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeStatus(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_STATUS))
                    {
                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANSACTION_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_STATUS, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }
            return result;
        }

        /// <summary>
        /// Rebuilds the trips.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <returns></returns>
        public bool RebuildTrips(long mergeActionID, long mergeDetailID, long playerId, string user)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UTIL_TRIPHISTORY_RECALC);
            dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@User", DbType.String, user);

            try
            {
                db.ExecuteScalar(dbCommand);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, REBUILD_TRIPS, "Success");
                return true;
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, REBUILD_TRIPS, "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(REBUILD_TRIPS, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Merges the player hosts.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergePlayerHosts(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(MRG_USP_UC_PL_PLAYERMERGE_HOST))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, "@MergeActionID", DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANSACTION_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                        InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlayerHost", "Success");
                    }
                    scope.Complete();
                }
            }

            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "MergePlayerHost", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(MERGE_PLAYER_HOSTS, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }

            return result;
        }

        /// <summary>
        /// Gets the player host count.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public int GetPlayerHostCount(long playerId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERHOSTS_COUNT_GET))
            {
                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);

                try
                {
                    return Convert.ToInt32(db.ExecuteScalar(dbCommand));
                }
                catch (Exception ex)
                {
                    ErrorLog(GET_PLAYER_HOST_COUNT, UNIMERGE_MERGE_DAL, ex.ToString());
                }
            }

            return 0;
        }

        /// <summary>
        /// Gets the merge player information.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public long GetMergePlayerInfo(string playerId)
        {
            long returnvalue = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYER_EXISTS);

            db.AddInParameter(dbCommand, PLAYER_ID, DbType.String, playerId);
            var playerexists = new SqlParameter(PLAYER_EXISTANCE, 0);


            dbCommand.Parameters.Add(playerexists);
            playerexists.Direction = ParameterDirection.Output;

            try
            {
                db.ExecuteNonQuery(dbCommand);
                returnvalue = Convert.ToInt64(dbCommand.Parameters[PLAYER_EXISTANCE].Value);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PLAYER_MERGE_INFO, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return returnvalue;
        }

        /// <summary>
        /// Gets the inquiry status.
        /// </summary>
        /// <param name="propertyList">The property list.</param>
        /// <param name="enquirySessionId">The enquiry session identifier.</param>
        /// <param name="action">The action.</param>
        /// <returns></returns>
        public DataSet GetInquiryStatus(string propertyList, long enquirySessionId, string action)
        {
            DataSet dsInquiryStatus = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(UC_PL_MERGEACTION_CHECKSTATUSINQUIRYMERGERECORDS);

            db.AddInParameter(dbCommand, PROPERTY_LIST, DbType.String, propertyList);
            db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, enquirySessionId);
            db.AddInParameter(dbCommand, ACTION, DbType.String, action);

            try
            {
                dsInquiryStatus = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_INQUIRY_STATUS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return dsInquiryStatus;
        }

        /// <summary>
        /// Gets the player details to merge.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerDetailsToMerge(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(LOYALTY_DB);
            var dbCommand = db.GetStoredProcCommand(USP_UC_X_MERGEDETAILS_GET);


            try
            {
                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PLAYER_DETAILS_TO_MERGE, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return ds;
        }

        /// <summary>
        /// Checks the merge status.
        /// </summary>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <returns></returns>
        public long CheckMergeStatus(long victimId, long SurvivorId)
        {
            long returnvalue = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_CHECKMERGESTATUS);

            db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimId);
            db.AddInParameter(dbCommand, PLAYER_SURVIVOR_ID, DbType.Int64, SurvivorId);
            var survivorId = new SqlParameter(SURVIVOR_PLAYER_ID, 0);
            dbCommand.Parameters.Add(survivorId);
            survivorId.Direction = ParameterDirection.Output;

            try
            {
                db.ExecuteNonQuery(dbCommand);
                returnvalue = Convert.ToInt64(dbCommand.Parameters[SURVIVOR_PLAYER_ID].Value);
            }
            catch (Exception ex)
            {
                ErrorLog(CHECK_MERGE_STATUS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return returnvalue;
        }

        /// <summary>
        /// Gets the property to merge.
        /// </summary>
        /// <param name="l_VictimId">The l victim identifier.</param>
        /// <param name="l_SurvivorId">The l survivor identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyToMerge(long l_VictimId, long l_SurvivorId)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PROPERTYMERGEQUICK_GET);

            if (l_VictimId != 0)
            {
                db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, l_VictimId);
            }
            if (l_SurvivorId != 0)
            {
                db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, l_SurvivorId);
            }
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PROPERTY_TO_MERGE, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return dsProperty;
        }

        /// <summary>
        /// Inserts the merge session values.
        /// </summary>
        /// <param name="mergeStatus">The merge status.</param>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="survivorId">The survivor identifier.</param>
        /// <param name="strUserId">The string user identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="createdDatetimeOffset">The created datetime offset.</param>
        /// <param name="massMergeID">The mass merge identifier.</param>
        /// <param name="applicationID">The application identifier.</param>
        /// <returns></returns>
        public long InsertMergeSessionValues(string mergeStatus, long victimId, long survivorId, string strUserId, long propertyId, DateTimeOffset createdDatetimeOffset, long massMergeID, long applicationID, long? mergeEnquirySessionID)
        {
            long returnvalue = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEENQUIRY_INSERT))
                    {
                        if (mergeEnquirySessionID.HasValue && mergeEnquirySessionID > 0)
                        {
                            db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeEnquirySessionID);
                        }
                        else
                        {
                            db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64);
                            dbCommand.Parameters[MERGE_ENQUIRY_SESSION_ID].Direction = ParameterDirection.Output;
                        }

                        db.AddInParameter(dbCommand, AT_MERGE_STATUS, DbType.String, mergeStatus);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorId);
                        db.AddInParameter(dbCommand, CREATED_BY, DbType.String, strUserId);
                        db.AddInParameter(dbCommand, USER_DEFAULT_PROPERTY_ID, DbType.Int64, propertyId);
                        db.AddInParameter(dbCommand, Created_DateTime_Offset, DbType.DateTimeOffset, createdDatetimeOffset);
                        if (massMergeID != 0)
                            db.AddInParameter(dbCommand, Mass_Merge_ID, DbType.Int64, massMergeID);
                        db.AddInParameter(dbCommand, PARAM_APPLICATION_ID, DbType.Int64, applicationID);
                        db.ExecuteNonQuery(dbCommand);
                        returnvalue = Convert.ToInt64(dbCommand.Parameters[MERGE_ENQUIRY_SESSION_ID].Value);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(INSERT_MERGE_SESSION_VALUES, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return returnvalue;
        }

        /// <summary>
        /// Merges the outbound.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeEnquirySessionId">The merge enquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="action">The action.</param>
        /// <param name="propertyId">The property identifier.</param>
        public void MergeOutbound(long mergeActionID, long mergeEnquirySessionId, long survivorPlayerId, long victimPlayerId, char action, long propertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(UC_PL_MERGE_OUTBOUND);

            db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
            db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeEnquirySessionId);
            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, survivorPlayerId);
            db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
            db.AddInParameter(dbCommand, ACTION, DbType.StringFixedLength, action);
            db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, propertyId);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(MERGE_OUTBOUND, UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        /// <summary>
        /// Updates the merge enquiry session status.
        /// </summary>
        public void UpdateMergeEnquirySessionStatus()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_MergeEnquirySessionUpdateStatus_mrg");
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog("UpdateMergeEnquirySessionStatus", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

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
        public void InsertMergeInquiryAction(long mergeEnquirySessionId, long propertyId, char action, char status, long victimPlayerId, char victimStatus, long survivorPlayerId, char survivorStatus)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(UC_PL_MERGEACTION_INSERTINQUIRYMERGERECORDS);

            db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeEnquirySessionId);
            db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, ACTION, DbType.String, action);
            db.AddInParameter(dbCommand, STATUS, DbType.String, status);
            db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
            db.AddInParameter(dbCommand, VICTIM_STATUS, DbType.String, victimStatus);
            db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
            db.AddInParameter(dbCommand, SURVIVOR_STATUS, DbType.String, survivorStatus);

            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(INSERT_MERGE_INQUIRY_ACTION, UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        /// <summary>
        /// Gets the universal property identifier.
        /// </summary>
        /// <returns></returns>
        public long GetUniversalPropertyId()
        {
            long retValue = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_HOST_GETFIRST);
            db.AddInParameter(dbCommand, IS_UNIVERSE, DbType.Boolean, true);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        retValue = DataParser.GetSafeLong(dataReader, PROP_ID, 0);
                    }
                    else
                    {
                        retValue = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(GET_UNIVERSAL_PROPERTY_ID, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return retValue;
        }


        /// <summary>
        /// Authorizes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="groupList">The group list.</param>
        /// <param name="permissions"></param>
        /// <param name="defaultProperty"></param>
        /// <param name="isRestrictTransaction"></param>
        /// <returns></returns>
        public bool AuthorizeUser(string userId, string password, string domain, out string groupList, out List<string> permissions, out long defaultProperty, out bool isRestrictTransaction)
        {
            LoggingManager.WriteInfo($"Call {nameof(AuthorizeUser)}");
            bool authorized = false;
            string adsgroup = string.Empty;
            permissions = new List<string>();
            defaultProperty = 0;
            isRestrictTransaction = false;

            try
            {
                string connString = ConfigurationManager.ConnectionStrings[LOYALTY_DB].ConnectionString;

                ADSHelperFactory adsHelperFactory = new ADSHelperFactory(connString);
                PermissionListFactory permissionsFactory = new PermissionListFactory(connString);

                var adsHelper = adsHelperFactory.Create(domain);

                var groups = adsHelper.GetADUserGroup(userId, password);

                if (groups.Count > 0)
                {
                    for (int i = 0; i < groups.Count; i++)
                    {
                        adsgroup += groups[i].GroupName;
                        adsgroup += ",";
                    }

                    // Get default Property
                    DataSet dsProperty = this.ADGroupUserPropertyAccess(adsgroup);
                    DataView dv = dsProperty.Tables[0].DefaultView;
                    dv.RowFilter = FILTER;
                    defaultProperty = Convert.ToInt64(dv.Table.Rows.Count > 0 ? dv[0][0] : dsProperty.Tables[0].Rows[0][0]);

                    // Get Network Subnet Based Default Property
                    defaultProperty = this.ValidateDefaultProperty(defaultProperty, out isRestrictTransaction);

                    // get Permissions
                    permissions = permissionsFactory.GetPermissions(groups, isRestrictTransaction);
                    if (permissions != null)
                    {
                        //Does the user have merge permissions.
                        authorized = permissions.Contains("MERGEACTION");
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
                ErrorLog(AUTHORISE_USER, UNIMERGE_MERGE_DAL, ex.ToString());
                authorized = false;
            }

            groupList = adsgroup;

            return authorized;
        }

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public DataSet ADGroupUserPropertyAccess(string groupList)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = null;
            DataSet DSProperty = new DataSet();
            dbCommand = db.GetStoredProcCommand(USP_UC_X_ADGROUP_USERPROPACCESS);
            db.AddInParameter(dbCommand, UserGroupList, DbType.String, groupList);

            try
            {
                DSProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(AD_GROUP_USER_PROPERTY_ACCESS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return DSProperty;
        }

        /// <summary>
        /// Overrides the log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        public void OverrideLogLoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(OVERRIDELOG_INSERT_PROC);
            try
            {
                db.AddInParameter(dbCommand, USERID, DbType.String, userId);
                db.AddInParameter(dbCommand, APPLICATIONNAME_PARAM, DbType.String, applicationName);
                db.AddInParameter(dbCommand, RESULT_PARAM, DbType.String, result);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, IPADDRESS_PARAM, DbType.String, ipAddress);
                db.AddInParameter(dbCommand, ISLOGOFF_PARAM, DbType.Boolean, isLogoff);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(OVERRIDE_LOGIN_RESULT, UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        /// <summary>
        /// Gets the out bound inquiry status.
        /// </summary>
        /// <param name="OutboundTransactionIDs">The outbound transaction i ds.</param>
        /// <returns></returns>
        public DataSet GetOutBoundInquiryStatus(string OutboundTransactionIDs)
        {
            DataSet dsInquiryStatus = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_ST_OutboundTransactionControl_Get);

            db.AddInParameter(dbCommand, OUTBOUND_TRANSACTION_ID, DbType.String, OutboundTransactionIDs);
            try
            {
                dsInquiryStatus = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_OUTBOUND_INQUIRY_STATUS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return dsInquiryStatus;
        }

        /// <summary>
        /// Players the deceased.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerDeceased(long playerID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_Player_CheckDeceasedFlag);
            if (playerID != 0)
                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerID);

            try
            {
                var reader = db.ExecuteReader(dbCommand);
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLog(PLAYER_DECEASED, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Players the tier expired.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerTierExpired(long playerID)
        {
            bool result = true;
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_Tier_GetFirst);

            if (playerID != 0)
                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        var expDate = ds.Tables[0].Rows[0]["ExpirationDate"];
                        if (expDate != null && (expDate == DBNull.Value || Convert.ToDateTime(expDate) >= DateTime.Now.Date))
                        {
                            result = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(PLAYER_TIER_EXPIRED, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Hosts the validations.
        /// </summary>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <returns></returns>
        public bool HostValidations(long survivorPlayerID, long victimPlayerID)
        {
            bool result = false;
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PlayerHost_MergeConflict);

            db.AddInParameter(dbCommand, "@SurvirorPlayerID", DbType.Int64, survivorPlayerID);
            db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Rows[0]["RESULT"].ToString() == "1")
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(HOST_VALIDATIONS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Merges the validate.
        /// </summary>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public string MergeValidate(long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string createdBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PlayerMerge_MergeFailed);
            string returnvalue = string.Empty;
            var ds = new DataSet();

            db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
            db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
            db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
            db.AddInParameter(dbCommand, TRANSACTION_ID, DbType.Int64, transactionId);

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(MERGE_VALIDATE, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            if (ds != null && ds.Tables.Count > 0)
            {
                returnvalue = Convert.ToString(ds.Tables[0].Rows[0]["Result"]);
            }
            return returnvalue;
        }

        /// <summary>
        /// Merges the offers.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeOffers(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PlayerMerge_Offers);

            db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
            db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
            db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
            db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
            db.AddInParameter(dbCommand, TRANS_ID, DbType.Int64, transactionId);

            try
            {
                db.ExecuteScalar(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLog(MERGE_OFFERS, UNIMERGE_MERGE_DAL, ex.ToString());
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                return false;
            }
        }

        /// <summary>
        /// Reprocesses the player running balances.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorUniversalPlayerId">The survivor universal player identifier.</param>
        /// <param name="victimUniversalPlayerId">The victim universal player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <returns></returns>
        public bool ReprocessPlayerRunningBalances(long mergeActionID, string survivorUniversalPlayerId, string victimUniversalPlayerId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            DataSet dsTransactions = new DataSet();
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_RUNNINGBALANCESPLAYERPROPERTYREPROCESS_INS))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;
                        db.AddInParameter(dbCommand, PARAM_REPROCESSFORUNIVERSALPLAYERID, DbType.String, $"{survivorUniversalPlayerId},{victimUniversalPlayerId}");
                        dsTransactions = db.ExecuteDataSet(dbCommand);
                    }
                    scope.Complete();
                    result = true;
                }
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, REPROCESSPLAYERRUNNINGBALANCES, "Success");
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, REPROCESSPLAYERRUNNINGBALANCES, "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(REPROCESSPLAYERRUNNINGBALANCES, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return result;
        }


        /// <summary>
        /// Reprocesses the player running balances award offers.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="survivorUniversalPlayerId">The survivor universal player identifier.</param>
        /// <param name="victimUniversalPlayerId">The victim universal player identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <returns></returns>
        public bool ReprocessPlayerRunningBalancesAwardOffers(long mergeActionID, string survivorUniversalPlayerId, string victimUniversalPlayerId, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            DataSet dsTransactions = new DataSet();
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_RUNNINGBALANCESAWARDOFFERREPROCESS_INS))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;
                        db.AddInParameter(dbCommand, PARAM_REPROCESSFORUNIVERSALPLAYERID, DbType.String, $"{survivorUniversalPlayerId},{victimUniversalPlayerId}");
                        dsTransactions = db.ExecuteDataSet(dbCommand);
                    }
                    scope.Complete();
                    result = true;
                }
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, REPROCESSPLAYERRUNNINGBALANCESAWARDOFFERS, "Success");
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, REPROCESSPLAYERRUNNINGBALANCESAWARDOFFERS, "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(REPROCESSPLAYERRUNNINGBALANCESAWARDOFFERS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Inserts the merge failed.
        /// </summary>
        /// <param name="mergeactionID"></param>
        /// <param name="transactionDateTimeOffset"></param>
        /// <param name="reasonComment">The reason comment.</param>
        /// <param name="OutboundTransactionID"></param>
        public void InsertMergeFailed(long mergeactionID, DateTimeOffset transactionDateTimeOffset, string reasonComment, long? OutboundTransactionID = null)
        {
            // To do remove 
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MergeFailed_Insert);

            db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeactionID);
            db.AddInParameter(dbCommand, TRANSACTION_DATE_OFFSET, DbType.DateTimeOffset, transactionDateTimeOffset);
            db.AddInParameter(dbCommand, Reason_Comment, DbType.String, reasonComment);
            db.AddInParameter(dbCommand, OUTBOUND_TRANSACTION_ID, DbType.Int64, OutboundTransactionID);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(INSERT_MERGE_FAILED, UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        /// <summary>
        /// Gets the promo transaction data table.
        /// </summary>
        /// <param name="promoDetails">The promo details.</param>
        /// <returns></returns>
        public DataTable GetPromoTransactionDataTable(List<MergePromoDetail> promoDetails)
        {
            DataTable promoDataTable = new DataTable();
            promoDataTable.Columns.Add(new DataColumn(LEDGER_ID, typeof(long)));
            promoDataTable.Columns.Add(new DataColumn(BUCKET_OWNER_PLAYER_ID, typeof(long)));
            promoDataTable.Columns.Add(new DataColumn(BUCKET_ID, typeof(long)));
            promoDataTable.Columns.Add(new DataColumn(AMOUNT, typeof(decimal)));
            promoDataTable.Columns.Add(new DataColumn(PROP_GROUP_ID, typeof(long)));
            promoDataTable.Columns.Add(new DataColumn(OLD_SAURON, typeof(byte[])));
            promoDataTable.Columns.Add(new DataColumn(NEW_SAURON, typeof(byte[])));
            promoDataTable.Columns.Add(new DataColumn(SALT, typeof(long)));

            foreach (MergePromoDetail promoDetail in promoDetails)
            {
                promoDataTable.Rows.Add(promoDetail.SourceTransactionId, promoDetail.VictimPlayerId, promoDetail.BucketId, promoDetail.Balance,
                                    promoDetail.PropertyGroupId, promoDetail.VictimSouron, promoDetail.NewVictimSouron, promoDetail.VictimSalt);
            }

            return promoDataTable;
        }

        /// <summary>
        /// Freezes the bucket balance.
        /// </summary>
        /// <param name="bucketBalanceID">The bucket balance identifier.</param>
        /// <param name="frozenTime">The frozen time.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="updatedUTCDateTime">The updated UTC date time.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void FreezeBucketBalance(long bucketBalanceID, DateTime frozenTime, long propertyID, DateTime updatedUTCDateTime, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_BucketBalances_Update);

            db.AddInParameter(dbCommand, BUCKET_BALANCE_ID, DbType.Int64, bucketBalanceID);
            db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, propertyID);
            db.AddInParameter(dbCommand, UPDATED_UTC_DATE_TIME, DbType.DateTime2, updatedUTCDateTime);
            db.AddInParameter(dbCommand, UPDATED_BY, DbType.String, updatedBy);
            db.AddInParameter(dbCommand, FROZEN, DbType.DateTime2, frozenTime);

            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(FREEZE_BUCKET_BALANCE, UNIMERGE_MERGE_DAL, ex.ToString());
            }

        }

        /// <summary>
        /// Gets the merge promo detail list.
        /// </summary>
        /// <param name="ds">The ds.</param>
        /// <returns></returns>
        private List<MergePromoDetail> GetMergePromoDetailList(DataSet ds)
        {
            List<MergePromoDetail> promoDetails = new List<MergePromoDetail>();

            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    MergePromoDetail detail = new MergePromoDetail();
                    detail.SourceTransactionId = Convert.ToInt64(row[SOURCE_TRANSACTION_ID]);
                    detail.VictimPlayerId = Convert.ToInt64(row[TXT_VICTIM_PLAYER_ID]);
                    detail.BucketId = Convert.ToInt64(row[BUCKET_ID]);
                    detail.Balance = Convert.ToDecimal(row[TXT_BALANCE]);
                    detail.VictimBucketBalance = Convert.ToDecimal(row[TXT_VICTIM_BUCKET_BALANCE]);
                    detail.BucketBalanceId = Convert.ToInt64(row[TXT_BUCKET_BALANCE_ID]);
                    detail.PropertyGroupId = Convert.ToInt64(row[PROP_GROUP_ID]);
                    detail.VictimSouron = (byte[])row[TXT_VICTIM_SAURON];
                    detail.VictimSalt = Convert.ToInt64(row[TXT_VICTIM_SALT]);
                    detail.LastTransactionDateTime = Convert.ToDateTime(row[TXT_LAST_TRANS_DATE_TIME]);
                    detail.TransactionType = Convert.ToInt64(row[TXT_TRANSACTION_TYPE]);
                    detail.GamingDate = Convert.ToDateTime(row[TXT_GAMING_DATE]);
                    detail.PropertyId = Convert.ToInt64(row[TXT_PROPERTY_ID]);
                    detail.TransEmployee = row[TXT_TRANS_EMPLOYEE] == DBNull.Value ? String.Empty : Convert.ToString(row[TXT_TRANS_EMPLOYEE]);
                    detail.MachineId = row[TXT_MACHINE_ID] == DBNull.Value ? 0 : Convert.ToInt32(row[TXT_MACHINE_ID]);
                    detail.MachineNumber = row[TXT_MACHINE_NUMBER] == DBNull.Value ? String.Empty : Convert.ToString(row[TXT_MACHINE_NUMBER]);
                    detail.Location = row[TXT_LOCATION] == DBNull.Value ? String.Empty : Convert.ToString(row[TXT_LOCATION]);

                    if (row[TXT_EXPIRATION_DATE_TIME] != DBNull.Value)
                    {
                        detail.ExpirationUTCDateTime = Convert.ToDateTime(row[TXT_EXPIRATION_DATE_TIME]);
                    }

                    detail.OfferId = row[TXT_OFFER_ID] == DBNull.Value ? 0 : Convert.ToInt64(row[TXT_OFFER_ID]);
                    detail.AwardId = row[TXT_AWARD_ID] == DBNull.Value ? 0 : Convert.ToInt64(row[TXT_AWARD_ID]);
                    detail.TourId = row[TXT_TOUR_ID] == DBNull.Value ? 0 : Convert.ToInt64(row[TXT_TOUR_ID]);
                    detail.SetExpirationDate = row[TXT_SET_EXPIRATION_DATE] == DBNull.Value ? false : Convert.ToBoolean(row[TXT_SET_EXPIRATION_DATE]);
                    detail.NoOfHoursToExpire = row[TXT_HOURS_TO_EXPIRE] == DBNull.Value ? 0 : Convert.ToInt32(row[TXT_HOURS_TO_EXPIRE]);
                    detail.SurvivorPlayerId = Convert.ToInt64(row[TXT_SURVIVOR_PLAYER_ID]);
                    detail.SurvivorSauron = row[TXT_SURVIVOR_SAURON] == DBNull.Value ? null : (byte[])row[TXT_SURVIVOR_SAURON];
                    detail.SurvivorSalt = row[TXT_SURVIVOR_SALT] == DBNull.Value ? 0 : Convert.ToInt64(row[TXT_SURVIVOR_SALT]);
                    detail.SurvivorBucketBalance = row[TXT_SURVIVOR_BUCKET_BALANCE] == DBNull.Value ? 0 : Convert.ToDecimal(row[TXT_SURVIVOR_BUCKET_BALANCE]);
                    detail.SurvivorRunningBalance = row[TXT_SURVIVOR_RUNNING_BALANCE] == DBNull.Value ? 0 : Convert.ToDecimal(row[TXT_SURVIVOR_RUNNING_BALANCE]);

                    promoDetails.Add(detail);
                }
            }

            return promoDetails;
        }

        /// <summary>
        /// Merges the history.
        /// </summary>
        /// <returns></returns>
        public List<MergeHistory> MergeHistory()
        {
            var objList = new List<MergeHistory>();
            try
            {
                var ds = new DataSet();
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MergeAction_Get);

                db.AddInParameter(dbCommand, ACTION, DbType.String, "M");

                try
                {
                    ds = db.ExecuteDataSet(dbCommand);
                }
                catch (Exception ex)
                {
                    ErrorLog(MERGE_HISTORY, UNIMERGE_MERGE_DAL, ex.ToString());
                }

                if (ds != null && ds.Tables.Count > 0)
                {
                    objList.AddRange(from DataRow item in ds.Tables[0].Rows
                                     select new MergeHistory
                                     {
                                         MergeEnquirySessionId = Convert.ToInt64(item["MergeEnquirySessionId"]),
                                         TransactionDate = Convert.ToDateTime(item["TransactionDateTime"])
                                     });
                }
            }
            catch (Exception ex)
            {
                ErrorLog(MERGE_HISTORY, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return objList;
        }

        /// <summary>
        /// Adjusts the bucket balance.
        /// </summary>
        /// <param name="promoDetail">The promo detail.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="mergeActionID"></param>
        public void AdjustBucketBalance(MergePromoDetail promoDetail, long mergeInquirySessionId, long mergeActionID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_BucketTransactionSource_Insert);

            db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
            db.AddInParameter(dbCommand, TRANSACTION_UTC_DATE_TIME, DbType.DateTime2, promoDetail.LastTransactionDateTime);
            db.AddInParameter(dbCommand, PARAM_GAMING_DATE, DbType.Date, promoDetail.GamingDate);
            db.AddInParameter(dbCommand, TRANS_EMPLOYEE, DbType.String, promoDetail.TransEmployee);
            db.AddInParameter(dbCommand, TRANS_STATION, DbType.String, promoDetail.TransStation);
            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, promoDetail.SurvivorPlayerId);
            db.AddInParameter(dbCommand, PARAM_BUCKET_OWNER_PLAYER_ID, DbType.Int64, promoDetail.SurvivorPlayerId);
            db.AddInParameter(dbCommand, PARAM_TRANSACTION_PROPERTY_ID, DbType.Int64, promoDetail.PropertyId);
            db.AddInParameter(dbCommand, PARAM_OLD_SAURON, DbType.Binary, promoDetail.SurvivorSauron);
            db.AddInParameter(dbCommand, PARAM_SALT, DbType.Int64, promoDetail.SurvivorSalt);
            db.AddInParameter(dbCommand, PARAM_TRANSACTION_TYPE, DbType.Int16, promoDetail.TransactionType);
            db.AddInParameter(dbCommand, PARAM_BUCKET_ID, DbType.Int64, promoDetail.BucketId);
            db.AddInParameter(dbCommand, PARAM_AMOUNT, DbType.Decimal, Math.Abs(promoDetail.Balance));
            db.AddInParameter(dbCommand, PARAM_EXPIRATION_DATE_TIME, DbType.DateTime2, promoDetail.ExpirationUTCDateTime);
            db.AddInParameter(dbCommand, PARAM_NEW_SAURON, DbType.Binary, promoDetail.SurvivorNewSauron);
            db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
            db.AddInParameter(dbCommand, PARAM_PROPERTY_GROUP_ID, DbType.Int64, promoDetail.PropertyGroupId);
            db.AddInParameter(dbCommand, PARAM_APPLICATION_ID, DbType.Int16, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

            if (promoDetail.OfferId != 0)
            {
                db.AddInParameter(dbCommand, PARAM_OFFER_ID, DbType.Int64, promoDetail.OfferId);
            }

            if (promoDetail.AwardId != 0)
            {
                db.AddInParameter(dbCommand, PARAM_AWARD_ID, DbType.Int64, promoDetail.AwardId);
            }

            if (promoDetail.TourId != 0)
            {
                db.AddInParameter(dbCommand, PARAM_TOUR_ID, DbType.Int64, promoDetail.TourId);
            }

            db.AddInParameter(dbCommand, PARAM_SET_EXPIRATION_DATE, DbType.Boolean, promoDetail.SetExpirationDate);
            db.AddInParameter(dbCommand, PARAM_HOURS_TO_EXPIRE, DbType.Int64, promoDetail.NoOfHoursToExpire);
            try
            {
                db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(ADJUST_BUCKET_BALANCE, UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        /// <summary>
        /// Gets the enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns></returns>
        public DataSet GetEnrollmentTypeList(bool active, long? PropertyID, long? enrollmentTypeId)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_EnrollmentType_Get);
            db.AddInParameter(dbCommand, Active, DbType.Boolean, active);
            db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, PropertyID);
            db.AddInParameter(dbCommand, Enrollment_Type_ID, DbType.Int64, enrollmentTypeId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_ENROLLMENT_TYPE_LIST, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return ds;
        }

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="flagType">Type of the flag.</param>
        /// <returns></returns>
        public DataSet GetPlayerExternalFlags(long playerId, string flagType)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_ExternalFlags_GetByType);
                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, EXTERNAL_FLAG_TYPE, DbType.String, flagType);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PLAYER_EXTERNAL_FLAGS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return ds;
        }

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
        public long USP_UC_PL_ExternalFlags_Add(long playerID, long propertyId, string externalFlagType, string externalFlag, string externalFlagValue, string userId, string authorizerID)
        {
            long Success = 1;
            try
            {

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(UC_PL_ExternalFlags_Add);

                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerID);
                db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, EXTERNAL_FLAG_TYPE, DbType.String, externalFlagType);
                db.AddInParameter(dbCommand, EXTERNAL_FLAG, DbType.String, externalFlag);
                db.AddInParameter(dbCommand, EXTERNAL_FLAG_VALUE, DbType.String, externalFlagValue);
                db.AddInParameter(dbCommand, USER_ID, DbType.AnsiString, userId);
                db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, authorizerID);

                Success = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLog(USP_UC_PL_EXTERNAL_FLAGS_ADD, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return Success;
        }

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyByPropID(long lnPropId)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_Property_GetByKey);

            if (lnPropId != 0)
                db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, lnPropId);

            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PROPERTY_BY_PROP_ID, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return dsProperty;
        }

        /// <summary>
        /// Usps the uc pl external flags get.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="destinationPropertyID">The destination property identifier.</param>
        /// <returns></returns>
        public List<ExternalPlayerFlag> USP_UC_PL_ExternalFlags_Get(long playerID, long destinationPropertyID)
        {
            var flags = new List<ExternalPlayerFlag>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(UC_PL_ExternalFlags_Get);

                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerID);
                db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, destinationPropertyID);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var flag = new ExternalPlayerFlag();
                        flag.ExternalFlagType = reader.GetString(0);
                        flag.ExternalFlag = reader.GetString(1);
                        flag.ExternalFlagValue = reader.GetString(2);

                        flags.Add(flag);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(USP_UC_PL_EXTERNAL_FLAGS_GET, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return flags;
        }

        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<PlayerAddress> GetPlayerAddress(long playerId)
        {
            List<PlayerAddress> lstObjPlayerInfo = new List<PlayerAddress>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_Address_Get);

            if (playerId > 0)
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerAddress(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PLAYER_ADDRESS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// Reads the player address.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private List<PlayerAddress> ReadPlayerAddress(IDataReader dataReader)
        {
            List<PlayerAddress> lstPlayerAddressInfo = new List<PlayerAddress>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        PlayerAddress objPlayerAddressInfo = new PlayerAddress();
                        objPlayerAddressInfo.ID = DataParser.GetSafeLong(dataReader, PLAYER_ADDRESS_ID, 0);
                        objPlayerAddressInfo.Address1 = DataParser.GetSafeString(dataReader, ADDRESS1, string.Empty);
                        objPlayerAddressInfo.Address2 = DataParser.GetSafeString(dataReader, ADDRESS2, string.Empty);
                        objPlayerAddressInfo.Address3 = DataParser.GetSafeString(dataReader, ADDRESS3, string.Empty);
                        objPlayerAddressInfo.City = DataParser.GetSafeString(dataReader, CITY, string.Empty);
                        objPlayerAddressInfo.ZipCode = DataParser.GetSafeString(dataReader, ZIP_CODE, string.Empty);
                        objPlayerAddressInfo.ZipPlusFour = DataParser.GetSafeString(dataReader, ZIP_PLUS_FOUR, string.Empty);
                        objPlayerAddressInfo.CountryCode = DataParser.GetSafeString(dataReader, COUNTRY_CODE_ID, string.Empty);
                        objPlayerAddressInfo.CountryCodeID = DataParser.GetSafeLong(dataReader, COUNTRY_CODE_ID1, 0);
                        objPlayerAddressInfo.StateCode = DataParser.GetSafeString(dataReader, STATE_CODE, string.Empty);
                        objPlayerAddressInfo.AddressType = DataParser.GetSafeString(dataReader, ADDRESS_TYPE, string.Empty);
                        objPlayerAddressInfo.AddressTypeID = DataParser.GetSafeLong(dataReader, ADDRESS_TYPE_ID, 0);
                        objPlayerAddressInfo.Primary = DataParser.GetSafeBool(dataReader, PREFFERED, false);
                        objPlayerAddressInfo.Active = DataParser.GetSafeBool(dataReader, ACTIVE, false);
                        objPlayerAddressInfo.GlobalPrefrence = DataParser.GetSafeBool(dataReader, GLOBAL_PREFERENCE, false);
                        objPlayerAddressInfo.Preferred = DataParser.GetSafeBool(dataReader, PREFFERED, false);
                        objPlayerAddressInfo.OptIn = DataParser.GetSafeBool(dataReader, OPT_IN, false);
                        objPlayerAddressInfo.Bad = DataParser.GetSafeBool(dataReader, BAD_ADDRESS, false);
                        objPlayerAddressInfo.StateCodeID = DataParser.GetSafeLong(dataReader, STATE_CODE_ID, 0);
                        objPlayerAddressInfo.TempAddressStartDateTime = DataParser.GetSafeDateTime(dataReader,
                            VALID_FROM, DateTime.MinValue);
                        objPlayerAddressInfo.TempAddressEndDateTime = DataParser.GetSafeDateTime(dataReader,
                            VALID_TO, DateTime.MinValue);
                        objPlayerAddressInfo.IsTempAddress = (DataParser.GetSafeDateTime(dataReader,
                            VALID_FROM, DateTime.MinValue) != DateTime.MinValue);
                        if (objPlayerAddressInfo.Active)
                            lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(READ_PLAYER_ADDRESS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return lstPlayerAddressInfo;
        }

        /// <summary>
        /// Errors the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        public void ErrorLog(string logType, string sourceType, string logMessage)
        {
            LoggingManager.WriteError($"{logType} | {sourceType} | {logMessage}");
        }

        /// <summary>
        /// Errors the log.
        /// </summary>        
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        public void ErrorLog(string sourceType, string logMessage)
        {
            LoggingManager.WriteError($"{sourceType} | {logMessage}");
        }

        /// <summary>
        /// Debug log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        public void DebugLog(string logType, string sourceType, string logMessage)
        {
            LoggingManager.WriteDebug($"{logType} | {sourceType} | {logMessage}");
        }

        /// <summary>
        /// Debug log.
        /// </summary>        
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        public void DebugLog(string sourceType, string logMessage)
        {
            LoggingManager.WriteDebug($"{sourceType} | {logMessage}");
        }

        /// <summary>
        /// Info log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        public void InfoLog(string logType, string sourceType, string logMessage)
        {
            LoggingManager.WriteInfo($"{logType} | {sourceType} | {logMessage}");
        }

        /// <summary>
        /// Info log.
        /// </summary>        
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        public void InfoLog(string sourceType, string logMessage)
        {
            LoggingManager.WriteInfo($"{sourceType} | {logMessage}");
        }

        /// <summary>
        /// Adds the update user login.
        /// </summary>
        /// <param name="domain">The domain.</param>
        /// <param name="userName">Name of the user.</param>
        public void AddUpdateUserLogin(string domain, string userName)
        {
            try
            {
                IUserLoginDAL userLoginDAL = new UserLoginDAL(LOYALTY_DB);
                List<UserLoginDataStore> userLogins = new List<UserLoginDataStore>();
                UserLoginDataStore userLogin = new UserLoginDataStore();
                userLogin.Domain = domain;
                userLogin.UserName = userName;
                userLogins.Add(userLogin);
                userLoginDAL.AddUpdateUserLogin(userLogins);
            }
            catch (Exception ex)
            {
                ErrorLog(ADD_UPDATE_USER_LOGIN, UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        /// <summary>
        /// Loads the domains.
        /// </summary>
        /// <returns></returns>
        public List<DomainInfo> LoadDomains()
        {
            LoggingManager.WriteInfo($"call {nameof(LoadDomains)}");
            List<DomainInfo> lstDomainInfo = new List<DomainInfo>();
            try
            {
                string connString = ConfigurationManager.ConnectionStrings[LOYALTY_DB].ConnectionString;

                var domainFactory = new ATI.Loyalty.Common.Authentication.Factory.DomainListFactory(connString);

                lstDomainInfo = domainFactory.Get();
            }
            catch (Exception ex)
            {
                ErrorLog("LoadDomains", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            LoggingManager.WriteInfo($"Executed {nameof(LoadDomains)}");
            return lstDomainInfo;
        }

        /// <summary>
        /// Safes the bool.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public bool SafeBool(string obj)
        {
            if (String.IsNullOrEmpty(obj))
            {
                return false;
            }
            else
            {
                var bstr = obj.Trim().ToUpper();
                if (bstr == TXT_ONE)
                    return true;
                else
                    return false;
            }
        }

        /// <summary>
        /// Gets the service configuration values.
        /// </summary>
        /// <param name="serviceName">Name of the service.</param>
        /// <returns></returns>
        public ServiceConfig GetServiceConfigValues(string serviceName)
        {
            ServiceConfig serviceConfig = new ServiceConfig();
            DataSet ds = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_GETCONFIGBYSERVICENAME);

            db.AddInParameter(dbCommand, SERVICE_NAME, DbType.String, serviceName);
            db.AddInParameter(dbCommand, Active, DbType.Boolean, true);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            serviceConfig.Name = DataParser.GetSafeString(dataReader, CONFIG_VALUE_1, string.Empty);
                            serviceConfig.Delay = Convert.ToInt32(DataParser.GetSafeString(dataReader, CONFIG_VALUE_6, "0"));
                            serviceConfig.ItemCount = Convert.ToInt32(DataParser.GetSafeString(dataReader, CONFIG_VALUE_5, "0"));
                            serviceConfig.PlayerModStart = Convert.ToInt32(DataParser.GetSafeString(dataReader, CONFIG_VALUE_3, "0"));
                            serviceConfig.PlayerModEnd = Convert.ToInt32(DataParser.GetSafeString(dataReader, CONFIG_VALUE_4, "0"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(GET_SERVICE_CONFIG_VALUES, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return serviceConfig;
        }

        /// <summary>
        /// Gets all active transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        public IDataReader GetAllActiveTransactions(int count, long? propertyID, char? action, long? mergeEnquirySessionID, long? mergeActionID, string status = null)
        {
            IDataReader dataReader = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEACTION_GET);

            if (mergeActionID != null)
            {
                db.AddInParameter(dbCommand, "@MergeActionID", DbType.Int64, mergeActionID);
            }
            db.AddInParameter(dbCommand, TOP, DbType.Int64, count);
            db.AddInParameter(dbCommand, STATUS, DbType.String, status);
            db.AddInParameter(dbCommand, "@Action", DbType.AnsiStringFixedLength, action);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);

            if (mergeEnquirySessionID != null)
            {
                db.AddInParameter(dbCommand, "@MergeEnquirySessionID", DbType.Int64, mergeEnquirySessionID);
            }

            try
            {
                dataReader = db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PLAYER_ADDRESS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return dataReader;
        }

        /// <summary>
        /// Gets the property list for foreign enrollment.
        /// </summary>
        /// <param name="mergeInquirySessionID">The merge inquiry session identifier.</param>
        /// <returns></returns>
        public List<PropertyInfo> GetPropertyListForForeignEnrollment(long mergeInquirySessionID)
        {
            List<PropertyInfo> lstPropInfo = new List<PropertyInfo>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEACTIONSFORSESSION_SEL);

            db.AddInParameter(dbCommand, MERGE_INQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            PropertyInfo propinfo = new PropertyInfo();
                            propinfo.PropertyName = DataParser.GetSafeString(dataReader, TXT_PROPERTY_NAME, string.Empty);
                            propinfo.PropertyId = DataParser.GetSafeLong(dataReader, TXT_PROPERTY_ID, 0);
                            if (dataReader[PROPERTY_IMAGE] != DBNull.Value)
                                propinfo.PropertyImageBytes = (byte[])dataReader[PROPERTY_IMAGE];
                            propinfo.LastPlayedDate = DataParser.GetSafeDateTime(dataReader, LAST_PLAYED_DATE, DateTime.MinValue);
                            propinfo.PropertyStatus = $"last played {String.Format("{0:M/d/yy}", propinfo.LastPlayedDate)}";
                            lstPropInfo.Add(propinfo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetPropertyListForForeignEnrollment", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return lstPropInfo;
        }

        /// <summary>
        /// Inserts the update merge action.
        /// </summary>
        /// <param name="transactionDetail">The transaction detail.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public long InsertUpdateMergeAction(MergeTransactionDetail transactionDetail, long propertyID)
        {
            long result = -1;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEACTION_MRG);

                if (transactionDetail.MergeActionId != 0)
                {
                    db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, transactionDetail.MergeActionId);
                }
                else
                {
                    db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64);
                    dbCommand.Parameters[MERGE_ACTION_ID].Direction = ParameterDirection.Output;
                }

                if (transactionDetail.MergeEnquirySessionId != 0)
                {
                    db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, transactionDetail.MergeEnquirySessionId);
                }

                db.AddInParameter(dbCommand, ACTION, DbType.String, transactionDetail.Action);
                db.AddInParameter(dbCommand, AT_MERGE_STATUS, DbType.String, transactionDetail.Status);
                db.AddInParameter(dbCommand, OUTBOUND_TRANSACTION_ID, DbType.String, transactionDetail.OutboundTransactionId);
                db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, propertyID == 0 ? (object)null : propertyID);
                db.AddInParameter(dbCommand, LONG_STATUS, DbType.String, transactionDetail.LongStatus);
                db.AddInParameter(dbCommand, Reason_Comment, DbType.String, transactionDetail.ReasonComment);
                db.AddInParameter(dbCommand, TRANSACTION_DATE_OFFSET, DbType.DateTimeOffset, DateTimeOffset.Now);
                db.AddInParameter(dbCommand, MANUAL_RETRY_COUNT, DbType.Byte, transactionDetail.ManualRetryCount > 0 ? transactionDetail.ManualRetryCount : (object)null);

                db.ExecuteNonQuery(dbCommand);
                result = Convert.ToInt64(dbCommand.Parameters[MERGE_ACTION_ID].Value);
            }
            catch (Exception ex)
            {
                ErrorLog(INSERT_UPDATE_MERGE_ACTION, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Updates the merge action status.
        /// </summary>
        /// <param name="mergeActionId">The merge action identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateMergeActionStatus(long mergeActionId, string status, string reasonComment)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEACTION_MRG);
                db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionId);
                db.AddInParameter(dbCommand, AT_MERGE_STATUS, DbType.String, status);
                db.AddInParameter(dbCommand, TRANSACTION_DATE_OFFSET, DbType.DateTimeOffset, DateTimeOffset.Now);
                db.AddInParameter(dbCommand, REASON_COMMENT, DbType.String, reasonComment);
                db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog("UpdateMergeActionStatus", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        /// <summary>
        /// Gets the configuration details by configuration code.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <returns></returns>
        public string GetConfigDetailsByConfigCode(string configCode)
        {
            string Result = string.Empty;
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand Dbcmd = db.GetStoredProcCommand(USP_UC_X_CONFIG_GET);
            db.AddInParameter(Dbcmd, CONFIG_CODE, DbType.String, configCode);
            try
            {
                ds = db.ExecuteDataSet(Dbcmd);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Result = ds.Tables[0].Rows[0][CONFIG_VALUE_1].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLog(GET_CONFIG_DETAILS_BY_CONFIG_CODE, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return Result;
        }

        /// <summary>
        /// Gets the universal player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public string GetUniversalPlayerID(long PlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYER_GETBYKEY);
            db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, PlayerID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return (string)ds.Tables[0].Rows[0][UNIVERSALPLAYERID];
                }
            }
            catch (Exception ex)
            {
                ErrorLog(GET_UNIVERSAL_PLAYER_ID, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets all completed foreign enrollment transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        public IDataReader GetAllCompletedForeignEnrollmentTransactions(int count)
        {
            IDataReader dataReader = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEACTIONFOREIGNPROCESSED_GET);

            db.AddInParameter(dbCommand, TOP, DbType.Int64, count);

            try
            {
                dataReader = db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PLAYER_ADDRESS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return dataReader;
        }

        /// <summary>
        /// Gets all completed property merge transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <returns></returns>
        public IDataReader GetAllCompletedPropertyMergeTransactions(int count)
        {
            IDataReader dataReader = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEENQUIRYSESSIONLOCALPROCESSED_GET);

            db.AddInParameter(dbCommand, TOP, DbType.Int64, count);

            try
            {
                dataReader = db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog(GET_PLAYER_ADDRESS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return dataReader;
        }

        public IDataReader GetAllCompletedStopCodeTransactions(int count)
        {
            IDataReader dataReader = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEENQUIRYSESSIONSTOPCODE_GET);

            db.AddInParameter(dbCommand, TOP, DbType.Int64, count);

            try
            {
                dataReader = db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog("GetAllCompletedStopCodeTransactions", UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return dataReader;
        }

        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public string GetPropPlay(long playerId)
        {
            string properties = string.Empty;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_QuickMergePropPlay_Get");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        properties = properties + DataParser.GetSafeString(dataReader, "PropertyName", string.Empty) + ", ";
                    }

                    if (!string.IsNullOrEmpty(properties))
                    {
                        properties = properties.Substring(0, properties.Length - 2);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetPropPlay", "UniMerge.PropertyDAL", ex.ToString());
            }

            return properties;
        }

        /// <summary>
        /// Gets the player image.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="imageType">Type of the image.</param>
        /// <returns></returns>
        public byte[] GetPlayerImage(long playerId, string imageType)
        {
            byte[] playerImage = null;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_UC_X_Patronimages_Get");

            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@ImageType", DbType.String, imageType);

            try
            {
                IDataReader dbRead = db.ExecuteReader(dbCommand);
                if (dbRead.Read())
                {
                    if (imageType == "P" && dbRead["PlayerImage"] != DBNull.Value)
                        playerImage = (byte[])dbRead["PlayerImage"];
                    else
                        if (dbRead["IDImage"] != DBNull.Value)
                        playerImage = (byte[])dbRead["IDImage"];
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetPlayerImage", "UniMerge.PlayerDAL", ex.ToString());
            }

            return playerImage;
        }

        /// <summary>
        /// Gets the specified string configuration code.
        /// </summary>
        /// <param name="strConfigCode">The string configuration code.</param>
        /// <returns></returns>
        public ConfigInfo Get(string strConfigCode)
        {
            ConfigInfo objInfo = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

            if (string.IsNullOrEmpty(strConfigCode) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, strConfigCode);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objInfo = ReaderToList(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLog("Get", "UniMerge.ConfigDAL", ex.ToString());
            }
            return objInfo;
        }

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
        public long InsertUpdateMergeDetail(long mergeDetailID, long mergeActionID, DateTimeOffset transactionDateTimeOffset, string referenceEntity, string mergeStatus, long? referenceID = null)
        {
            long result = -1;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_MergeDetail_mrg");

                if (mergeDetailID != 0)
                {
                    db.AddInParameter(dbCommand, "@MergeDetailID", DbType.Int64, mergeDetailID);
                }
                db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                db.AddInParameter(dbCommand, TRANSACTION_DATE_OFFSET, DbType.DateTimeOffset, transactionDateTimeOffset);
                db.AddInParameter(dbCommand, "@ReferenceEntity", DbType.String, referenceEntity);
                db.AddInParameter(dbCommand, "@ReferenceID", DbType.Int64, referenceID);
                db.AddInParameter(dbCommand, "@MergeStatus", DbType.String, mergeStatus);

                result = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLog("InsertUpdateMergeDetail", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the merge detail.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <returns></returns>
        public List<MergeTransactionDetail> GetMergeDetail(long mergeEnquirySessionID, long? mergeActionID)
        {
            List<MergeTransactionDetail> lstMrgTransactionDetail = new List<MergeTransactionDetail>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_MergeDetail_Get");

            if (mergeActionID != null)
            {
                db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
            }
            db.AddInParameter(dbCommand, "@MergeEnquirySessionID", DbType.Int64, mergeEnquirySessionID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            MergeTransactionDetail mrgTransaction = new MergeTransactionDetail();

                            mrgTransaction.MergeDetailID = DataParser.GetSafeLong(dataReader, "MergeDetailID", 0);
                            mrgTransaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, "SurvivorPlayerID", 0);
                            mrgTransaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, "VictimPlayerID", 0);
                            mrgTransaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, "MergeEnquirySessionID", 0);
                            mrgTransaction.MergeActionId = DataParser.GetSafeLong(dataReader, "MergeActionID", 0);
                            mrgTransaction.ReferenceEntity = DataParser.GetSafeString(dataReader, "ReferenceEntity", string.Empty);
                            mrgTransaction.ReferenceID = DataParser.GetSafeLong(dataReader, "ReferenceID", 0);
                            mrgTransaction.OutboundTransactionId = DataParser.GetSafeLong(dataReader, "OutboundTransactionID", 0);
                            mrgTransaction.Status = DataParser.GetSafeString(dataReader, "MergeStatus", string.Empty);
                            mrgTransaction.TransactionDateTime = GetSafeDateTimeOffset(dataReader, "TransactionDateTimeOffset", DateTimeOffset.MaxValue);
                            mrgTransaction.ManualRetryCount = DataParser.GetSafeByte(dataReader, "ManualRetryCount", 0);

                            lstMrgTransactionDetail.Add(mrgTransaction);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetMergeDetail", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return lstMrgTransactionDetail;
        }



        /// <summary>
        /// Inserts the merge failed for validation.
        /// </summary>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="survivorId">The survivor identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="reason">The reason.</param>
        /// <param name="massMergeID"></param>
        /// <param name="applicationID"></param>
        public void InsertMergeFailedForValidation(long victimId, long survivorId, string userId, long propertyId, string reason, long massMergeID, long applicationID, string mergeAction = "", long? mergeSessionId = null)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    if (mergeAction != "I")
                        mergeSessionId = InsertMergeSessionValues("Failed", victimId, survivorId, userId, propertyId, DateTimeOffset.Now, massMergeID, applicationID, null);

                    if (mergeSessionId.HasValue && mergeSessionId.Value > 0)
                    {
                        long mergeActionId = InsertUpdateMergeAction(new MergeTransactionDetail()
                        {
                            Action = (string.IsNullOrWhiteSpace(mergeAction)) ? "B" : mergeAction,
                            MergeEnquirySessionId = mergeSessionId.Value,
                            SurvivorPlayerId = survivorId,
                            VictimPlayerId = victimId,
                            Status = string.IsNullOrWhiteSpace(reason) || reason.Equals("success", StringComparison.InvariantCultureIgnoreCase) ? "Success" : "Failed",
                            ReasonComment = string.IsNullOrWhiteSpace(reason) ? "Success" : reason
                        },
                        propertyId);
                        InsertMergeFailed(mergeActionId, DateTimeOffset.Now, reason);
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLog("InsertMergeFailedForValidation", "UnimergeDAL", ex.ToString());
            }
        }

        /// <summary>
        /// Gets the permissions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="password">The password.</param>
        /// <param name="isRestrictTransaction"></param>
        /// <returns></returns>
        public List<string> GetPermissions(string userId, string domain, string password, bool isRestrictTransaction)
        {
            List<string> lstPermissions = new List<string>();
            string adsgroup = string.Empty;
            try
            {
                string connString = ConfigurationManager.ConnectionStrings[LOYALTY_DB].ConnectionString;

                ADSHelperFactory adsHelperFactory = new ADSHelperFactory(connString);
                PermissionListFactory permissionsFactory = new PermissionListFactory(connString);

                var adsHelper = adsHelperFactory.Create(domain);

                var groups = adsHelper.GetADUserGroup(userId, password);

                if (groups.Count > 0)
                {
                    for (int i = 0; i < groups.Count; i++)
                    {
                        adsgroup += groups[i].GroupName;
                        adsgroup += ",";
                    }

                    var permissions = permissionsFactory.GetPermissions(groups, isRestrictTransaction);

                    if (permissions != null && permissions.Any())
                    {
                        lstPermissions = permissions;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetPermissions", UNIMERGE_MERGE_DAL, ex.ToString());

            }

            return lstPermissions;
        }

        /// <summary>
        /// Gets the mass merge identifier.
        /// </summary>
        /// <returns></returns>
        public long GetMassMergeID(int massMergeID)
        {
            long result = -1;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEENQUIRYSESSION_NEXTMASSMERGEID_GET);

                if (massMergeID != 0)
                {
                    db.AddInParameter(dbCommand, MASS_MERGE_ID, DbType.Int64, massMergeID);
                }
                else
                {
                    db.AddInParameter(dbCommand, MASS_MERGE_ID, DbType.Int64);
                    dbCommand.Parameters[MASS_MERGE_ID].Direction = ParameterDirection.Output;
                }
                db.ExecuteNonQuery(dbCommand);
                result = Convert.ToInt64(dbCommand.Parameters[MASS_MERGE_ID].Value);
            }
            catch (Exception ex)
            {
                ErrorLog("GetMassMergeID", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return result;
        }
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
        public List<MergeEnquiryHistory> GetMergeSessionHistory(long? mergeEnquirySessionID, long? victimPlayerID,
            long? survivorPlayerID, string createdBy, DateTimeOffset? createdDateFrom, DateTimeOffset? createdDateTo,
            DataTable mergeStatusID, int mergeType, out long totalRecordCount, long? top = 50, long? skip = 0)
        {
            totalRecordCount = 0;
            List<MergeEnquiryHistory> lstMergeEnquiryHistory = new List<MergeEnquiryHistory>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);

            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEENQUIRYSESSION_GET);

            if (mergeEnquirySessionID != null)
            {
                database.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeEnquirySessionID);
            }
            database.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerID);
            database.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerID);
            database.AddInParameter(dbCommand, CREATED_BY, DbType.String, createdBy);
            database.AddInParameter(dbCommand, CREATED_DATE_FROM, DbType.DateTimeOffset, createdDateFrom);
            database.AddInParameter(dbCommand, CREATED_DATE_TO, DbType.DateTimeOffset, createdDateTo);
            database.AddInParameter(dbCommand, "@MergeStatusIDList", SqlDbType.Structured, mergeStatusID);
            database.AddInParameter(dbCommand, MASS_MERGE_TYPE, DbType.Int32, mergeType);
            if (top.HasValue)
                database.AddInParameter(dbCommand, "@Top", DbType.Int32, top);
            if (skip.HasValue)
                database.AddInParameter(dbCommand, "@Skip", DbType.Int32, skip);
            database.AddOutParameter(dbCommand, "@TotalRecords", DbType.Int64, 10);

            try
            {
                using (IDataReader dataReader = database.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            MergeEnquiryHistory mergeEnquiryHistory = new MergeEnquiryHistory();
                            mergeEnquiryHistory.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, "MergeEnquirySessionID", 0);
                            mergeEnquiryHistory.Status = DataParser.GetSafeString(dataReader, "MergeStatus", string.Empty);
                            mergeEnquiryHistory.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, "SurvivorPlayerID", 0);
                            mergeEnquiryHistory.SurvivorPlayerUniversalId = DataParser.GetSafeString(dataReader, "SurvivorPlayerUniversalID", string.Empty);
                            mergeEnquiryHistory.TransactionDateTime = GetSafeDateTimeOffset(dataReader, "CreatedDate", DateTimeOffset.Now);
                            mergeEnquiryHistory.UserName = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                            mergeEnquiryHistory.VictimPlayerId = DataParser.GetSafeLong(dataReader, "VictimPlayerID", 0);
                            mergeEnquiryHistory.VictimPlayerUniversalId = DataParser.GetSafeString(dataReader, "VictimPlayerUniversalID", string.Empty);
                            mergeEnquiryHistory.MassMergeId = DataParser.GetSafeInt(dataReader, "MassMergeID", 0);
                            lstMergeEnquiryHistory.Add(mergeEnquiryHistory);
                        }
                    }
                }
                totalRecordCount = (long)database.GetParameterValue(dbCommand, "@TotalRecords");
            }
            catch (Exception ex)
            {
                ErrorLog(GET_MERGE_SESSION_HISTORY, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return lstMergeEnquiryHistory;
        }

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <returns></returns>
        public List<string> GetUserList()
        {
            List<string> lstusers = new List<string>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_MERGEENQUIRYSESSIONUSERS_GET);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            string user = string.Empty;
                            user = DataParser.GetSafeString(dataReader, "UniqueUser", string.Empty);
                            lstusers.Add(user);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetUserList", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return lstusers;
        }

        /// <summary>
        /// Gets the stop code property list.
        /// </summary>
        /// <param name="mergeEnquirySessionId">The merge enquiry session identifier.</param>
        /// <returns></returns>
        public List<long> GetStopCodePropertyList(long mergeEnquirySessionId)
        {
            List<long> properties = new List<long>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PROPERTIESTOSENDSTOPCODE_GET);

            db.AddInParameter(dbCommand, "@MergeEnquirySessionID", DbType.Int64, mergeEnquirySessionId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            properties.Add(DataParser.GetSafeLong(dataReader, TXT_PROPERTY_ID, 0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetStopCodePropertyList", UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return properties;
        }

        /// <summary>
        /// Inserts the stop code for property.
        /// </summary>
        /// <param name="detail">The detail.</param>
        /// <param name="statusCode">The status code.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public long InsertStopCodeForProperty(MergeTransactionDetail detail, string statusCode, string createdBy)
        {
            long outboundId = -1;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(LOYALTY_DB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_STOP_MODIFY_ATI_OUTBOUND);

                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, detail.VictimPlayerId);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, detail.PropertyId);
                db.AddInParameter(dbCommand, STATUS_CODE, DbType.String, statusCode);
                db.AddInParameter(dbCommand, STOP_EFFECTIVE, DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, STOP_ACTIVE, DbType.Boolean, true);
                db.AddInParameter(dbCommand, CREATED_BY, DbType.String, createdBy);
                db.AddInParameter(dbCommand, CREATED_DATE, DbType.DateTime, DateTime.Now);

                outboundId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLog("InsertStopCodeForProperty", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return outboundId;

        }

        /// <summary>
        /// Merges the event block.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeEventBlock(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_EVENTBLOCK))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANSACTION_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLog(MERGE_EVENT_BLOCK, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }
            return result;
        }


        /// <summary>
        /// Merges the transportation management.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeTransportationManagement(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYERMERGE_TRANSPORTATIONMANAGEMENT))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, mergeActionID);
                        db.AddInParameter(dbCommand, MERGE_ENQUIRY_SESSION_ID, DbType.Int64, mergeInquirySessionId);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, universalPropertyId);
                        db.AddInParameter(dbCommand, TRANS_ID, DbType.Int64, transactionId);

                        db.ExecuteScalar(dbCommand);
                        result = true;
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLog(MERGE_TRANSPORTATION_MANAGEMENT, UNIMERGE_MERGE_DAL, ex.ToString());
                return false;
            }
            return result;
        }

        #region Unmerge
        public void UnMergeAchievers(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnMerge_Achievers"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                        db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, transactionID);

                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnmergeAchievers", "Success");
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnmergeAchievers", "Failed");
                ErrorLog("Unmerge_Achievers", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        public void UnMergeBuckets(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmerge_Buckets"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                        db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, transactionID);

                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnmergeBuckets", "Success");
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnmergeBuckets", "Failed");
                ErrorLog("Unmerge_Buckets", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }
        public bool UnMergePlayerEBBuckets(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId,
            long universalPropertyId, long transactionId, string loggedInUser, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            DataSet dsTransactions = new DataSet();
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UCPLUNPlayerMerge_Transactions))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;
                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, universalPropertyId);
                        dsTransactions = db.ExecuteDataSet(dbCommand);
                    }

                    using (DbCommand dbCommand = db.GetStoredProcCommand(EB_USP_PlayerBuckets_INS))
                    {
                        DataTable dtSaltSauron = TVPPlayerBucketSauron(dsTransactions.Tables[0]);
                        database.AddInParameter(dbCommand, PARM_USER_ID, SqlDbType.Int, ApplicationVariables.UserId);
                        database.AddInParameter(dbCommand, PARAM_PLAYERBCUKETSAURONS, SqlDbType.Structured, dtSaltSauron);
                        db.ExecuteNonQuery(dbCommand);
                    }
                    scope.Complete();
                    result = true;
                }
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePlayerBuckets", "Success");
            }
            catch (Exception ex)
            {
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePlayerBuckets", "Failed");
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                ErrorLog(UNMERGEPLAYEREBBUCKETS, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return result;
        }
        public void UnMergeCompPoints(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmerge_CompPoints"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                        db.AddInParameter(dbCommand, "@TransID", DbType.Int64, transactionID);

                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergeCompPoints", "Success");
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergeCompPoints", "Failed");
                ErrorLog("Unmerge_Comps", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        public bool UnMergePersonalInfo(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmerge_PersonalInfo"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                        db.AddInParameter(dbCommand, "@TransID", DbType.Int64, transactionID);

                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePersonalInfo", "Success");
                    result = true;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                result = false;
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePersonalInfo", "Failed");
                ErrorLog("Unmerge_PersonalInfo", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return result;
        }

        public void UnMergePromotions(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmerge_Promotions"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                        db.AddInParameter(dbCommand, "@TransID", DbType.Int64, transactionID);

                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePromotions", "Success");
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePromotions", "Failed");
                ErrorLog("Unmerge_Promotions", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        public void UnMergeTierPoints(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnMerge_TierPoints"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;

                        db.AddInParameter(dbCommand, MERGE_ACTION_ID, DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                        db.AddInParameter(dbCommand, "@TransID", DbType.Int64, transactionID);

                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergeTierPoints", "Success");
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergeTierPoints", "Failed");
                ErrorLog("Unmerge_TierPoints", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        public void UnMergePromo(long universeMergeActionID, long survivorPlayerId, long victimPlayerId, long mergeActionID, long mergeDetailID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Promo_UnMerge"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePromo", "Success");
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergePromo", "Failed");
                ErrorLog("Unmerge_Promo", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        public void UnMergeRatingTrips(long universeMergeActionID, long survivorPlayerId, long victimPlayerId, long mergeActionID, long mergeDetailID, long propertyID, long transactionID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmerge_RatingsTrips"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;
                        db.AddInParameter(dbCommand, "@MergeActionID", DbType.Int64, universeMergeActionID);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                        db.AddInParameter(dbCommand, "@TransID", DbType.Int64, transactionID);
                        db.AddInParameter(dbCommand, SURVIVOR_PLAYER_ID, DbType.Int64, survivorPlayerId);
                        db.AddInParameter(dbCommand, VICTIM_PLAYER_ID, DbType.Int64, victimPlayerId);
                        db.ExecuteScalar(dbCommand);
                    }
                    InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergeRatingTrips", "Success");
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                InsertMergeFailed(mergeActionID, DateTimeOffset.Now, UNHANDLEDEXCEPTION_ERRORMESSAGE);
                InsertUpdateMergeDetail(mergeDetailID, mergeActionID, DateTimeOffset.Now, "UnMergeRatingTrips", "Failed");
                ErrorLog("Unmerge_RatingTrips", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        public DataSet GetAllActiveProperties()
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetActive");
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }

            catch (Exception ex)
            {
                ErrorLog("GetAllActiveProperties", UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return dsProperty;
        }


        public IDataReader GetAllCompletedPropertyUnMergeTransactions(int count)
        {
            IDataReader dataReader = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmergeLocalProcessed_Get");

            db.AddInParameter(dbCommand, TOP, DbType.Int64, count);

            try
            {
                dataReader = db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLog("GetAllCompletedPropertyUnMergeTransactions", UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return dataReader;
        }

        public string GetVictimIDFromSurvivorID(long survivorPlayerID)
        {
            string victimPlayerID = string.Empty;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmergeVictimBySurvivor_get");

            db.AddInParameter(dbCommand, "@SurvivorPlayerID", DbType.Int64, survivorPlayerID);
            var playerexists = new SqlParameter("@VictimUniversalPlayerID", string.Empty);


            dbCommand.Parameters.Add(playerexists);
            playerexists.Size = 12;
            playerexists.Direction = ParameterDirection.Output;

            try
            {
                db.ExecuteScalar(dbCommand);
                victimPlayerID = Convert.ToString(dbCommand.Parameters["@VictimUniversalPlayerID"].Value);
            }
            catch (Exception ex)
            {
                ErrorLog("GetVictimIDFromSurvivorID", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return victimPlayerID;
        }

        public string UnMergeValidate(long survivorPlayerID)
        {
            string errorMessage = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerUnmerge_Validation");

            db.AddInParameter(dbCommand, "@SurvivorPlayerID", DbType.Int64, survivorPlayerID);
            var errorMessageExists = new SqlParameter("@ValidationResult", string.Empty);


            dbCommand.Parameters.Add(errorMessageExists);
            errorMessageExists.Size = 256;
            errorMessageExists.Direction = ParameterDirection.Output;

            try
            {
                db.ExecuteScalar(dbCommand);
                errorMessage = Convert.ToString(dbCommand.Parameters["@ValidationResult"].Value);
            }
            catch (Exception ex)
            {
                ErrorLog("UnMergeValidate", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return errorMessage;
        }

        public void SaveBalanceLogAfterMerge(long mergeEnquirySessionID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_BalanceLogAfterMergeUnmerge_Insert"))
                    {
                        dbCommand.CommandTimeout = Properties.Settings.Default.USP_UC_PL_PLAYERMERGE_PLAY;
                        db.AddInParameter(dbCommand, "@MergeEnquirySessionID", DbType.Int64, mergeEnquirySessionID);
                        db.ExecuteScalar(dbCommand);
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLog("SaveBalanceLogAfterMerge", UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }
        #endregion

        /// <summary>
        /// Readers to list.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private ConfigInfo ReaderToList(IDataReader dataReader)
        {
            var objInfo = new ConfigInfo();
            string value = string.Empty;
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        string strConfigCode = DataParser.GetSafeString(dataReader, "ConfigCode", string.Empty);

                        if (strConfigCode.ToUpper() == "UNIVERSALMERGEONLY")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            objInfo.UniversalMergeOnly = (value.ToUpper() == "Y");
                        }
                        if (strConfigCode.ToUpper() == "MERGEINQUIRYDURATION")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            objInfo.MergeInquiryDuration = Convert.ToInt32(value);
                        }
                        if (strConfigCode.ToUpper() == "MERGESCREENTIMER")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            objInfo.MergeScreenExpireTime = Convert.ToInt32(value);
                        }
                        if (strConfigCode.ToUpper() == "TIERDISPLAYNAME")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            objInfo.TierDisplayName = value;
                        }
                        if (strConfigCode.ToUpper() == "ACCOUNT_DIGIT_CONVERSION")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            objInfo.AccountDigitConversion = (value.ToUpper() == "Y");
                        }
                        if (strConfigCode.ToUpper() == "QUICKMERGEFAILMESSAGE")
                        {
                            objInfo.SurvivorPlayerNotFound = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            objInfo.VictimPlayerNotFound = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                        }
                        if (strConfigCode.ToUpper() == "MAXIMUMMANUALRETRYFORUNIMERGE")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            objInfo.MaximumManualRetryCount = Convert.ToInt64(value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog("ReaderToList", "UniMerge.ConfigDAL", ex.ToString());
            }
            return objInfo;
        }

        /// <summary>
        /// Gets the safe date time offset.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="strField">The string field.</param>
        /// <param name="dtmDefaultValue">The DTM default value.</param>
        /// <returns></returns>
        private DateTimeOffset GetSafeDateTimeOffset(IDataReader reader, string strField, DateTimeOffset dtmDefaultValue)
        {
            if (((reader == null) || (strField == null)) || (strField.Length == 0))
            {
                return dtmDefaultValue;
            }
            try
            {
                DateTimeOffset.TryParse(Convert.ToString(reader[strField]), out dtmDefaultValue);
            }
            catch (Exception ex)
            {
                ErrorLog("GetSafeDateTimeOffset", "UnimergeDAL", ex.ToString());
                return dtmDefaultValue;
            }

            return dtmDefaultValue;
        }

        public string ConvertFromNineDigitPlayerID(string universalPlayerId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ConvertFromNineDigitPlayerID");

            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerId);
            try
            {
                universalPlayerId = string.Empty;
                universalPlayerId = Convert.ToString(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLog("ConvertFromNineDigitPlayerID", "UniMerge.PlayerDAL", ex.Message);
            }

            return universalPlayerId;
        }

        /// <summary>
        /// Validates the default property.
        /// </summary>
        /// <param name="userGroupDefaultProperty">The user group default property.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <returns></returns>
        public long ValidateDefaultProperty(long userGroupDefaultProperty, out bool isRestrictTransaction)
        {
            IConfigurationBLL configBll = new ConfigurationBLL();
            NetworkSubnetBLL networkSubnetObj = new NetworkSubnetBLL(configBll);

            // Get client IP address from Request
            string ip = GetClientIpAddressAtWcfServer();
            long finalPropertyId = networkSubnetObj.ValidateDefaultProperty(userGroupDefaultProperty, out isRestrictTransaction, ip);
            return finalPropertyId;
        }

        /// <summary>
        /// Gets the client ip address at WCF server.
        /// </summary>
        /// <returns></returns>
        public static string GetClientIpAddressAtWcfServer()
        {
            OperationContext context = OperationContext.Current;
            MessageProperties prop = context.IncomingMessageProperties;
            System.ServiceModel.Channels.RemoteEndpointMessageProperty endpoint = prop[System.ServiceModel.Channels.RemoteEndpointMessageProperty.Name] as System.ServiceModel.Channels.RemoteEndpointMessageProperty;
            return endpoint.Address == "::1" ? Convert.ToString(IPAddress.Loopback) : endpoint.Address;
        }

        /// <summary>
        /// Get player is valid or not
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public PlayerValid GetValidPlayer(long playerId)
        {
            PlayerValid player = new PlayerValid();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);

            try
            {
                using (DbCommand dbCommand = db.GetStoredProcCommand(USP_PLAYERVALID_SEL))
                {
                    db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                    db.AddOutParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, 20);
                    db.AddOutParameter(dbCommand, "@DAP", DbType.Boolean, 1);
                    db.AddOutParameter(dbCommand, "@Deceased", DbType.Boolean, 1);
                    db.AddOutParameter(dbCommand, "@Merged", DbType.Boolean, 1);
                    db.AddOutParameter(dbCommand, "@Archived", DbType.Boolean, 1);
                    db.ExecuteNonQuery(dbCommand);

                    if (!(dbCommand.Parameters["@PlayerID"].Value is DBNull))
                        player.PlayerId = Convert.ToInt64(dbCommand.Parameters["@PlayerID"].Value);

                    if (!(dbCommand.Parameters["@UniversalPlayerID"].Value is DBNull))
                        player.UniversalPlayerId = Convert.ToString(dbCommand.Parameters["@UniversalPlayerID"].Value);

                    if (!(dbCommand.Parameters["@DAP"].Value is DBNull))
                        player.Dap = Convert.ToBoolean(dbCommand.Parameters["@DAP"].Value);


                    if (!(dbCommand.Parameters["@Deceased"].Value is DBNull))
                        player.Deceased = Convert.ToBoolean(dbCommand.Parameters["@Deceased"].Value);

                    if (!(dbCommand.Parameters["@Merged"].Value is DBNull))
                        player.Merged = Convert.ToBoolean(dbCommand.Parameters["@Merged"].Value);

                    if (!(dbCommand.Parameters["@Archived"].Value is DBNull))
                        player.Archived = Convert.ToBoolean(dbCommand.Parameters["@Archived"].Value);
                }
            }
            catch (Exception ex)
            {
                ErrorLog("GetValidPlayer", UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return player;
        }

        public UC_X_Config LoadConfigurationByName(string configurationName)
        {
            IPennUnivDBDB _objPennUnivDBDB = new PennUnivDBDB();
            UC_X_Config config = _objPennUnivDBDB.usp_UC_X_Config_GetFirst(null, configurationName);
            return config;
        }

        public List<UC_X_ConfigDetail> LoadConfigurationDetailsByConfigurationName(string configurationName)
        {
            IPennUnivDBDB _objPennUnivDBDB = new PennUnivDBDB();
            List<UC_X_ConfigDetail> configList = null;
            UC_X_Config config = LoadConfigurationByName(configurationName);
            if (config != null)
            {
                configList = _objPennUnivDBDB.usp_UC_X_ConfigDetail_GetAll(null, config.ConfigID);
            }
            return configList;
        }
        public void MergeErrorFlag_Mrg(long playerId, bool isSuccess, string user)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_MERGEERRORFLAG_MRG))
                    {

                        db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);
                        db.AddInParameter(dbCommand, ISSUCCESS, DbType.Boolean, isSuccess);
                        db.AddInParameter(dbCommand, USER, DbType.String, user);
                        db.ExecuteScalar(dbCommand);
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLog(USP_MERGEERRORFLAG_MRG, UNIMERGE_MERGE_DAL, ex.ToString());
            }
        }

        public bool PlayerWalletAccountExists(long playerId)
        {
            bool returnvalue = false;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_PLAYERWALLETFLAGVALIDATE_SEL);

            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
            var walletFlagValueParam = new SqlParameter(WALLETFLAGVALUE, DbType.Binary);

            dbCommand.Parameters.Add(walletFlagValueParam);
            walletFlagValueParam.Direction = ParameterDirection.Output;

            try
            {
                db.ExecuteNonQuery(dbCommand);
                returnvalue = Convert.ToInt64(dbCommand.Parameters[WALLETFLAGVALUE].Value) > 0 ? true : false;
            }
            catch (Exception ex)
            {
                ErrorLog(PLAYERWALLETACCOUNTEXISTS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return returnvalue;
        }

        /// <summary>
        /// Retrieves the list of player id's which are linked to the passed in player id
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive the linked players</param>
        /// <returns>list of player ids which are linked to the passed in player</returns>
        public List<long> GetLinkedPlayerAccounts(long playerId)
        {
            var linkedPlayerIDs = new List<long>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PLAYERLINK_GET);

            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
            try
            {
                var ds = db.ExecuteDataSet(dbCommand);
                linkedPlayerIDs = ds?.Tables[0]?.AsEnumerable().Select(x => x.Field<long>("PlayerId")).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog(GETLINKEDPLAYERACCOUNTS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return linkedPlayerIDs;
        }

        /// <summary>
        /// Retrieves the list of player flag types corresponding to the passed in player id
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive the linked players</param>
        /// <returns>list of player ids which are linked to the passed in player</returns>
        public List<string> GetPlayerFlagTypes(long playerId)
        {
            var playerFlags = new List<string>();
            try
            {
                var _playerFlagDAL = new PlayerFlagDAL();
                playerFlags = _playerFlagDAL.GetPlayerFlagTypes(playerId);
            }
            catch (Exception ex)
            {
                ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, UNIMERGE_MERGE_DAL, ex.Message);
            }
            return playerFlags;
        }

        public List<PlayerPropertyFlag> GetPlayerFlagAttributes(long playerId, string flagType)
        {
            var playerFlagAttributes = new List<PlayerPropertyFlag>();
            try
            {
                var _playerFlagDAL = new PlayerFlagDAL();
                playerFlagAttributes = _playerFlagDAL.GetPlayerFlagAttributes(playerId, flagType);
            }
            catch (Exception ex)
            {
                ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, UNIMERGE_MERGE_DAL, ex.Message);
            }
            return playerFlagAttributes;
        }

        /// <summary>
        /// Get Groups Where Player Is Redeemer
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public List<int> GetGroupsWherePlayerIsRedeemer(long playerId)
        {
            var groupIds = new List<int>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_GROUPSWHEREPLAYERISREDEEMER_SEL);

            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            groupIds.Add(DataParser.GetSafeInt(dataReader, GroupMasterID, 0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, UNIMERGE_MERGE_DAL, ex.ToString());
            }

            return groupIds;
        }

        /// <summary>
        /// Get Group's Frozen Buckets
        /// </summary>
        /// <param name="groupMasterIds"></param>
        /// <returns></returns>
        public List<GroupFrozenBucket> GetGroupFrozenBuckets(List<int> groupMasterIds)
        {
            var lstGroupFrozenBucket = new List<GroupFrozenBucket>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(LOYALTY_DB);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);

            DbCommand dbCommand = db.GetStoredProcCommand(USP_GROUPFROZENBUCKETS_SEL);
            DataTable dtGroupMasterIDs = new DataTable { TableName = "GroupMasterIDs" };
            dtGroupMasterIDs.Columns.Add(new DataColumn("GroupMasterID", typeof(int)));
            foreach(int groupId in groupMasterIds)
            {
                dtGroupMasterIDs.Rows.Add(groupId);
            }
            database.AddInParameter(dbCommand, "@tGroupMasterID", SqlDbType.Structured, dtGroupMasterIDs);
            try
            {
                using (IDataReader dataReader = database.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            var groupFrozenBucket = new GroupFrozenBucket();
                            groupFrozenBucket.GroupMasterID = DataParser.GetSafeInt(dataReader, "GroupMasterID", 0);
                            lstGroupFrozenBucket.Add(groupFrozenBucket);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            return lstGroupFrozenBucket;
        }

        #endregion
    }
}